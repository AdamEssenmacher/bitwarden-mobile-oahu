#nullable enable
using Bit.App.Contracts;
using Bit.Core.Models.View;
using Bit.Core.Resources.Localization;
using Oahu;

namespace Bit.App.Pages
{
    // Step 7, the D25 trial (docs/oahu/07-retest.md): the identity fields and the URI rows as child contracts with their
    // own view models, mounted by this view model and drawn by the parent screen at the mount ids it publishes in
    // Sections (OAHU contracts.md, "Splitting a large screen into sections"). The section view models read and write
    // the same CipherView and the same Uris collection as the flat members, so Save is unchanged. Without
    // MountSections (BW_OAHU_SECTIONS unset) Sections stays (0, 0) and the parent draws the flat members.
    public partial class CipherAddEditPageViewModel
    {
        // Step 9 (#1048): OahuView mounts the sections and releases them (OahuView.ConfigureSections, maui.md
        // "Sections inside a hosted screen"); the view model only holds the section view models and an ID source each.
        private readonly StateSource<long> _identityMountId = new(0);
        private readonly StateSource<long> _uriMountId = new(0);
        private IOahuState<CipherAddEditSections>? _sections;
        private IdentitySectionViewModel? _identitySection;
        private UriSectionViewModel? _uriSection;

        IOahuState<CipherAddEditSections> ICipherAddEditViewModel.Sections =>
            _sections ??= OahuState.Derive(_identityMountId, _uriMountId, (i, u) => new CipherAddEditSections(i, u));

        /// <summary>For OahuView.ConfigureSections: mounts the identity and URI sections before the parent opens.</summary>
        public void ConfigureSections(Oahu.Maui.OahuViewSections sections)
        {
            _identitySection ??= new IdentitySectionViewModel(this);
            _uriSection ??= new UriSectionViewModel(this);
            sections.Mount<IIdentitySectionViewModel>(_identitySection, _identityMountId);
            sections.Mount<IUriSectionViewModel>(_uriSection, _uriMountId);
        }

        /// <summary>The URI section's rows, refreshed wherever the flat rows are (LoginUriView raises nothing).</summary>
        internal void RefreshSectionUris() => _uriSection?.Rows.Refresh();

        private sealed class IdentitySectionViewModel : IIdentitySectionViewModel
        {
            private readonly CipherAddEditPageViewModel _page;

            public IdentitySectionViewModel(CipherAddEditPageViewModel page)
            {
                _page = page;
                Copy = new StateSource<IdentitySectionCopy>(new IdentitySectionCopy(
                    AppResources.Title, page.IdentityTitleOptions.Select(o => o.Key).ToList(),
                    AppResources.FirstName, AppResources.MiddleName, AppResources.LastName, AppResources.Username,
                    AppResources.Company, AppResources.SSN, AppResources.PassportNumber, AppResources.LicenseNumber,
                    AppResources.Email, AppResources.Phone, AppResources.Address1, AppResources.Address2,
                    AppResources.Address3, AppResources.CityTown, AppResources.StateProvince,
                    AppResources.ZipPostalCode, AppResources.Country));
                Title = OahuEditable.FromProperty(page, nameof(IdentityTitleSelectedIndex),
                    () => page.IdentityTitleSelectedIndex, v => page.IdentityTitleSelectedIndex = v);
                FirstName = Text(nameof(FirstName), i => i.FirstName, (i, v) => i.FirstName = v);
                MiddleName = Text(nameof(MiddleName), i => i.MiddleName, (i, v) => i.MiddleName = v);
                LastName = Text(nameof(LastName), i => i.LastName, (i, v) => i.LastName = v);
                Username = Text(nameof(Username), i => i.Username, (i, v) => i.Username = v);
                Company = Text(nameof(Company), i => i.Company, (i, v) => i.Company = v);
                Ssn = Text(nameof(Ssn), i => i.SSN, (i, v) => i.SSN = v);
                PassportNumber = Text(nameof(PassportNumber), i => i.PassportNumber, (i, v) => i.PassportNumber = v);
                LicenseNumber = Text(nameof(LicenseNumber), i => i.LicenseNumber, (i, v) => i.LicenseNumber = v);
                Email = Text(nameof(Email), i => i.Email, (i, v) => i.Email = v);
                Phone = Text(nameof(Phone), i => i.Phone, (i, v) => i.Phone = v);
                Address1 = Text(nameof(Address1), i => i.Address1, (i, v) => i.Address1 = v);
                Address2 = Text(nameof(Address2), i => i.Address2, (i, v) => i.Address2 = v);
                Address3 = Text(nameof(Address3), i => i.Address3, (i, v) => i.Address3 = v);
                City = Text(nameof(City), i => i.City, (i, v) => i.City = v);
                State = Text(nameof(State), i => i.State, (i, v) => i.State = v);
                PostalCode = Text(nameof(PostalCode), i => i.PostalCode, (i, v) => i.PostalCode = v);
                Country = Text(nameof(Country), i => i.Country, (i, v) => i.Country = v);
            }

            public IOahuState<IdentitySectionCopy> Copy { get; }
            public IOahuEditable<int> Title { get; }
            public IOahuEditable<string> FirstName { get; }
            public IOahuEditable<string> MiddleName { get; }
            public IOahuEditable<string> LastName { get; }
            public IOahuEditable<string> Username { get; }
            public IOahuEditable<string> Company { get; }
            public IOahuEditable<string> Ssn { get; }
            public IOahuEditable<string> PassportNumber { get; }
            public IOahuEditable<string> LicenseNumber { get; }
            public IOahuEditable<string> Email { get; }
            public IOahuEditable<string> Phone { get; }
            public IOahuEditable<string> Address1 { get; }
            public IOahuEditable<string> Address2 { get; }
            public IOahuEditable<string> Address3 { get; }
            public IOahuEditable<string> City { get; }
            public IOahuEditable<string> State { get; }
            public IOahuEditable<string> PostalCode { get; }
            public IOahuEditable<string> Country { get; }
            // Each field watches the page's "Cipher" notification, as the flat editables do, and writes one string.
            private PropertyEditable<string> Text(string member, Func<IdentityView, string?> get,
                Action<IdentityView, string> set) =>
                OahuEditable.FromProperty(_page, nameof(Cipher), () => _page.Cipher?.Identity is { } i
                    ? get(i) ?? string.Empty
                    : string.Empty, v =>
                {
#if DEBUG
                    _page.OahuDebugEditCount("Identity." + member);
#endif
                    if (_page.Cipher?.Identity is { } i && (get(i) ?? string.Empty) != v)
                    {
                        set(i, v);
                    }
                });
        }

        private sealed class UriSectionViewModel : IUriSectionViewModel
        {
            private readonly CipherAddEditPageViewModel _page;
            private readonly EventSource<string> _focus = new();

            public UriSectionViewModel(CipherAddEditPageViewModel page)
            {
                _page = page;
                Copy = new StateSource<UriSectionCopy>(new UriSectionCopy(
                    AppResources.URIs, AppResources.URI, AppResources.NewUri, AppResources.Options));
                Locked = new StateSource<bool>(page.IsFromFido2Framework);
                Rows = OahuKeyedList.FromCollection(page.Uris, (LoginUriView uri) => new EditUriRow(
                    OahuKeys.Identity(uri), uri.Uri ?? string.Empty,
                    uri.Match == null ? null : page._matchDetectionOptions.FirstOrDefault(o => o.Key == uri.Match).Value));
            }

            public IOahuState<UriSectionCopy> Copy { get; }
            public IOahuState<bool> Locked { get; }
            public CollectionKeyedList<EditUriRow> Rows { get; }
            public IOahuKeyedList<EditUriRow> Uris => Rows;
            public IOahuEvents<string> FocusRow => _focus;

            public void RequestFocus(string key) => _focus.Publish(key);

            public void AddUri()
            {
                _page.AddUri();
                if (_page.Uris.LastOrDefault() is { } added)
                {
                    RequestFocus(OahuKeys.Identity(added));
                }
            }

            public void SetUriText(RowText edit)
            {
#if DEBUG
                _page.OahuDebugEditCount("UriSection.SetUriText");
#endif
                if (Rows.TryGetItem<LoginUriView>(edit.Key, out var uri))
                {
                    uri.Uri = edit.Text;
                    Rows.Refresh();
                }
            }

            public Task UriOptions(string key)
            {
                if (Rows.TryGetItem<LoginUriView>(key, out var uri))
                {
                    _page.UriOptions(uri);
                }
                return Task.CompletedTask;
            }
        }
    }
}
