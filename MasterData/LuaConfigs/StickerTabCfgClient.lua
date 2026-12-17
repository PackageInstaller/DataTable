local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 2,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_TabName = FLocText("StickerTabCfgClient", "1_LOC_TabName", "普通"),
      TabSort = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/DrawBoard/T_Dynamic_DrawBoard_Icon01.T_Dynamic_DrawBoard_Icon01")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_TabName = FLocText("StickerTabCfgClient", "2_LOC_TabName", "炫彩"),
      TabSort = 2,
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/DrawBoard/T_Dynamic_DrawBoard_Icon03.T_Dynamic_DrawBoard_Icon03")
    }
  }
}
