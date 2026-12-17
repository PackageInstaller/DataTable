local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      Order = 1,
      CharaId = 101,
      LOC_Name = FLocText("DesktopCardBGCfgClient", "1_LOC_Name", ""),
      ImgBG = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/ASMRBg/T_ASMR_Bg_Nana_01.T_ASMR_Bg_Nana_01")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      Order = 2,
      CharaId = 101,
      LOC_Name = FLocText("DesktopCardBGCfgClient", "2_LOC_Name", ""),
      ImgBG = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/ASMRBg/T_ASMR_Bg_Prome_01.T_ASMR_Bg_Prome_01")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      Order = 3,
      CharaId = 102,
      LOC_Name = FLocText("DesktopCardBGCfgClient", "3_LOC_Name", ""),
      ImgBG = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/ASMRBg/T_ASMR_Bg_Nana_01.T_ASMR_Bg_Nana_01")
    }
  }
}
