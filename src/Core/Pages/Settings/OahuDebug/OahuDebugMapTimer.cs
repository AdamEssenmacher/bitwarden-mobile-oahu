#if DEBUG
using System.Diagnostics;
using Microsoft.Maui.Dispatching;

namespace Bit.App.Pages.OahuDebug
{
    // Step 10 (G51, #1427): how long one FromCollection re-map takes and how often it runs.
    // BW_OAHU_MAPTIME / bwOahuMapTime = 1: time the vault list's row mapper. A pass starts at the first mapper call of a
    // main-thread work item and ends when that work item returns (a posted callback), so it includes the adapter's row
    // comparison and anything else in the same work item (an upper bound). Logs a summary every 5 s as OAHUDEBUG maptime.
    internal static class OahuDebugMapTimer
    {
        private static readonly bool Enabled = OahuDebugRoute.Option("BW_OAHU_MAPTIME", "bwOahuMapTime") == "1";

        public static Func<TItem, TItem?, TRow> Wrap<TItem, TRow>(Func<TItem, TItem?, TRow> map, Func<string?> title)
        {
            if (!Enabled)
            {
                return map;
            }
            var state = new State(title);
            return (item, header) =>
            {
                state.BeginCall();
                var t0 = Stopwatch.GetTimestamp();
                var row = map(item, header);
                state.EndCall(Stopwatch.GetTimestamp() - t0);
                return row;
            };
        }

        private sealed class State
        {
            private readonly Func<string?> _title;
            private bool _inPass;
            private long _passStart, _passRows;
            private int _passes;
            private long _rows, _mapTicks, _passTicksTotal, _passTicksMax, _calls;
            private long _windowStart = Stopwatch.GetTimestamp();

            public State(Func<string?> title) => _title = title;

            public void BeginCall()
            {
                if (_inPass)
                {
                    return;
                }
                _inPass = true;
                _passStart = Stopwatch.GetTimestamp();
                _passRows = 0;
                // Dispatcher.Dispatch posts (MainThread.BeginInvokeOnMainThread runs inline on the main thread).
                Dispatcher.GetForCurrentThread()!.Dispatch(EndPass);
            }

            public void EndCall(long ticks)
            {
                _mapTicks += ticks;
                _passRows++;
                _calls++;
            }

            private void EndPass()
            {
                var ticks = Stopwatch.GetTimestamp() - _passStart;
                _inPass = false;
                _passes++;
                _rows += _passRows;
                _passTicksTotal += ticks;
                _passTicksMax = Math.Max(_passTicksMax, ticks);
                var now = Stopwatch.GetTimestamp();
                var window = (now - _windowStart) / (double)Stopwatch.Frequency;
                if (window < 5)
                {
                    return;
                }
                static double Ms(long t) => t * 1000.0 / Stopwatch.Frequency;
                Console.WriteLine($"OAHUDEBUG maptime '{_title()}' window={window:F1}s passes={_passes} " +
                    $"passes/s={_passes / window:F2} rows/pass={_rows / (double)_passes:F0} " +
                    $"map ms/pass={Ms(_mapTicks) / _passes:F2} pass ms mean={Ms(_passTicksTotal) / _passes:F2} " +
                    $"max={Ms(_passTicksMax):F2} map calls/s={_calls / window:F0} map ms/s={Ms(_mapTicks) / window:F2}");
                _windowStart = now;
                _passes = 0;
                _rows = _mapTicks = _passTicksTotal = _passTicksMax = _calls = 0;
            }
        }
    }
}
#endif
