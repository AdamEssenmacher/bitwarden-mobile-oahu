// swift-tools-version:6.0
import PackageDescription

let package = Package(
    name: "OahuScreens",
    platforms: [.iOS("17.0")],
    products: [.library(name: "OahuScreens", type: .dynamic, targets: ["OahuScreens"])],
    dependencies: [.package(path: "../../../../../../../oahu-feed/swift/0.1.0-preview.t20261128172811.ge7191834/OahuRuntime")],
    targets: [.target(name: "OahuScreens", dependencies: [
        .product(name: "OahuRuntime", package: "OahuRuntime"),
    ], resources: [
        // Bitwarden's icon font (a copy of src/Core/Resources/Fonts/bwi-font.ttf), registered by BitwardenIcons.swift.
        .process("Resources"),
    ])]
)
