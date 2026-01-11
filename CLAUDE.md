# PhysBone Editor

## 概要
VRCSDKのPhysBoneを複数同時に操作できるUnityエディター拡張。

## 技術スタック
- Unity 2022.3
- VRCSDK Avatars (VPM依存)

## ディレクトリ構成
```
com.halby24.physbone-editor/
├── package.json          # VPMパッケージ定義
├── Editor/               # エディター専用コード
│   └── *.asmdef
├── CLAUDE.md
└── .claude/
```

## VRCSDK参照
- PhysBoneは `VRC.SDK3.Dynamics.PhysBone.dll` として提供
- asmdefで `overrideReferences: true` + `precompiledReferences` で参照
- 主要クラス: `VRC.SDK3.Dynamics.PhysBone.VRCPhysBone`

## 開発時の注意
- エディター専用ツールのため `includePlatforms: ["Editor"]` を使用
- `VRCSDK3_AVATARS` シンボルでVRCSDK存在確認可能
