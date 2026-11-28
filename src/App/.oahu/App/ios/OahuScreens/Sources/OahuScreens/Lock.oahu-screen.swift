import OahuRuntime
import SwiftUI

/// The lock page's content, hosted in the MAUI LockPage: the master password or PIN field with show/hide, the locked
/// and logged-in-as text, the biometric button and Unlock. The page keeps its title, the account avatar and switcher,
/// the log out item or options menu, the loading overlay and every dialog.
public struct LockScreen: View {
    @Bindable var model: LockModel
    @FocusState private var secretFocused: Bool
    @State private var secretSelection = 0..<0   // step 9 (#960): the cursor, in UTF-16 offsets

    public init(model: LockModel) {
        self.model = model
    }

    public var body: some View {
        let copy = model.copy
        let layout = model.layout
        let palette = model.palette
        Form {
            if layout.showSecretEntry {
                Section {
                    HStack {
                        secretField(layout: layout, copy: copy)
                        Button { model.toggleShowSecret() } label: {
                            Glyph(glyph: layout.showSecret ? BitwardenIcons.eyeSlash : BitwardenIcons.eye,
                                  color: palette.primaryColor)
                        }
                        .buttonStyle(.borderless)
                        .accessibilityLabel(copy.toggleVisibility)
                        .accessibilityHint(layout.showSecret ? copy.secretShownHint : copy.secretHiddenHint)
                        .accessibilityIdentifier(layout.pinEnabled ? "PinVisibilityToggle" : "PasswordVisibilityToggle")
                    }
                } header: {
                    Text(layout.pinEnabled ? copy.pin : copy.masterPassword)
                } footer: {
                    VStack(alignment: .leading, spacing: 10) {
                        Text(layout.lockedVerifyText)
                        Text(layout.loggedInAsText).accessibilityIdentifier("LoggedInAsLabel")
                    }
                }
            } else {
                Section {
                } footer: {
                    VStack(alignment: .leading, spacing: 10) {
                        Text(layout.lockedVerifyText)
                        Text(layout.loggedInAsText).accessibilityIdentifier("LoggedInAsLabel")
                    }
                }
            }
            Section {
                if layout.biometricInvalidated {
                    Text(copy.biometricInvalidated)
                        .font(.footnote.bold())
                        .foregroundStyle(palette.dangerColor)
                }
                if let biometric = layout.biometricButton {
                    Button(biometric) { model.useBiometrics() }
                        .frame(maxWidth: .infinity)
                        .accessibilityIdentifier("BiometricUnlockButton")
                }
                if layout.showSecretEntry {
                    Button {
                        model.submit()
                    } label: {
                        Text(copy.unlock).bold().frame(maxWidth: .infinity)
                    }
                    .buttonStyle(.borderedProminent)
                    .listRowInsets(EdgeInsets())
                    .accessibilityIdentifier("UnlockVaultButton")
                }
            }
            .listRowBackground(Color.clear)
        }
        .scrollContentBackground(.hidden)
        .background(palette.backgroundColor)
        .environment(\.colorScheme, palette.colorScheme)
        .tint(palette.primaryColor)
        .task {
            // One-shot focus requests from C# (on appearing, after show/hide, after a biometric fallback), with the
            // cursor where the view model asks (MAUI: CursorPosition). Step 9 (#960): OahuTextField's selection:.
            for await request in model.focusSecret.stream() {
                if let cursor = request.cursor {
                    secretSelection = cursor..<cursor
                }
                secretFocused = true
            }
        }
    }

    @ViewBuilder
    private func secretField(layout: LockLayout, copy: LockCopy) -> some View {
        let label = layout.pinEnabled ? copy.pin : copy.masterPassword
        let text = layout.pinEnabled ? $model.pin : $model.masterPassword
        if ProcessInfo.processInfo.environment["BW_OAHU_OLDSECURE"] == "1" {
            // Steps 4-6: SwiftUI has no secure toggle on one field, so the eye swaps a SecureField for a TextField and
            // C# asks for focus again (TogglePassword's FocusSecretEntry).
            Group {
                if layout.showSecret {
                    TextField(label, text: text)
                } else {
                    SecureField(label, text: text)
                }
            }
            .focused($secretFocused)
            .font(.system(.body, design: .monospaced))
            .keyboardType(layout.pinEnabled ? .numberPad : .default)
            .textContentType(layout.pinEnabled ? nil : .password)
            .autocorrectionDisabled()
            .textInputAutocapitalization(.never)
            .submitLabel(.go)
            .onSubmit { model.submit() }
            .accessibilityIdentifier(layout.pinEnabled ? "PinEntry" : "MasterPasswordEntry")
        } else {
            // Step 7: OahuTextField's secure mode (#982) keeps one field across show/hide; .focused() reaches the
            // UIKit field (#1050). Step 9: selection: places the cursor (#960).
            OahuTextField(
                label,
                text: layout.pinEnabled ? $model.pinTextInput : $model.masterPasswordTextInput,
                keyboard: .init(
                    keyboardType: layout.pinEnabled ? .numberPad : .default,
                    autocapitalizationType: .none,
                    autocorrectionType: .no,
                    textContentType: layout.pinEnabled ? nil : .password,
                    returnKeyType: .go),
                isSecure: !layout.showSecret,
                selection: $secretSelection
            ) { _ in model.submit() }
            .focused($secretFocused)
            .font(.system(.body, design: .monospaced))
            .accessibilityIdentifier(layout.pinEnabled ? "PinEntry" : "MasterPasswordEntry")
        }
    }
}
