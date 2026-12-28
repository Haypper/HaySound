#!/bin/bash
set -e
cd "$(dirname "$0")"
SDK=$(xcrun --sdk iphoneos --show-sdk-path)
rm -rf Payload HaySound-v7-unsigned.ipa
mkdir -p Payload/HaySound.app
swiftc -parse-as-library -sdk "$SDK" -target arm64-apple-ios16.0 -O -framework SwiftUI -framework AVFoundation -framework MediaPlayer -framework WebKit -o Payload/HaySound.app/HaySound main.swift
ibtool --compile Payload/HaySound.app/LaunchScreen.storyboardc LaunchScreen.storyboard
cp Info.plist Payload/HaySound.app/Info.plist
cp AppIcon*.png Payload/HaySound.app/
printf 'APPL????' > Payload/HaySound.app/PkgInfo
zip -r HaySound-v7-unsigned.ipa Payload
ls -lh HaySound-v7-unsigned.ipa
