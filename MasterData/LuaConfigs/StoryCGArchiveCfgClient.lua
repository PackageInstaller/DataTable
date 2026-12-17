local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      StoryId = 9000001,
      Order = 1,
      LOC_Title = FLocText("StoryCGArchiveCfgClient", "1_LOC_Title", ""),
      LOC_Desc = FLocText("StoryCGArchiveCfgClient", "1_LOC_Desc", ""),
      Pictures = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Achievement/T_Achievement_Entrance_Bg.T_Achievement_Entrance_Bg"),
        FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Achievement/T_Achievement_Entrance_Bg1.T_Achievement_Entrance_Bg1")
      }
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      StoryId = 9000002,
      Order = 2,
      LOC_Title = FLocText("StoryCGArchiveCfgClient", "2_LOC_Title", ""),
      LOC_Desc = FLocText("StoryCGArchiveCfgClient", "2_LOC_Desc", ""),
      Pictures = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Achievement/T_Achievement_Image_Bg.T_Achievement_Image_Bg")
      }
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      StoryId = 9000040,
      Order = 1,
      LOC_Title = FLocText("StoryCGArchiveCfgClient", "3_LOC_Title", ""),
      LOC_Desc = FLocText("StoryCGArchiveCfgClient", "3_LOC_Desc", ""),
      Pictures = {
        FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Achievement/T_Achievement_Image_Bg.T_Achievement_Image_Bg")
      }
    }
  }
}
