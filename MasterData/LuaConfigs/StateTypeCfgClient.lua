local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Text = FLocText("StateTypeCfgClient", "1_LOC_Text", "勇气"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Account/T_Accout_Icon_Progressbar04.T_Accout_Icon_Progressbar04")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Text = FLocText("StateTypeCfgClient", "2_LOC_Text", "见识"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Account/T_Accout_Icon_Progressbar02.T_Accout_Icon_Progressbar02")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Text = FLocText("StateTypeCfgClient", "3_LOC_Text", "魅力"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Account/T_Accout_Icon_Progressbar03.T_Accout_Icon_Progressbar03")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Text = FLocText("StateTypeCfgClient", "4_LOC_Text", "亲和"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Account/T_Accout_Icon_Progressbar01.T_Accout_Icon_Progressbar01")
    }
  }
}
