local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 4,
  is_array = true,
  rows = {
    {
      Name = "100001",
      ID = 100001,
      CycleId = 0,
      OpenTime = {seconds = 1761940801},
      EndTime = {seconds = 1818100800},
      LOC_Name = FLocText("HotItemsCfgClient", "100001_LOC_Name", "启程礼包"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Shop/MonthlyPass/T_Shop_Image_MonthlyPass013.T_Shop_Image_MonthlyPass013"),
      LOC_Des = FLocText("HotItemsCfgClient", "100001_LOC_Des", "强烈推荐！超值折扣新人礼包"),
      bShowTabTip = 1,
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 903,
    TargetItemId = 1090304,
}]]
    },
    {
      Name = "100002",
      ID = 100002,
      CycleId = 0,
      OpenTime = {seconds = 1818100801},
      EndTime = {seconds = 1849723201},
      LOC_Name = FLocText("HotItemsCfgClient", "100002_LOC_Name", "【周期2】启程礼包"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Shop/MonthlyPass/T_Shop_Image_MonthlyPass013.T_Shop_Image_MonthlyPass013"),
      LOC_Des = FLocText("HotItemsCfgClient", "100002_LOC_Des", "【周期2】强烈推荐！超值折扣新人礼包"),
      bShowTabTip = 1,
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 903,
}]]
    },
    {
      Name = "200001",
      ID = 200001,
      CycleId = 0,
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      LOC_Name = FLocText("HotItemsCfgClient", "200001_LOC_Name", "「世界课题」材料通行证"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Shop/MonthlyPass/T_Shop_Image_MonthlyPass017.T_Shop_Image_MonthlyPass017"),
      LOC_Des = FLocText("HotItemsCfgClient", "200001_LOC_Des", "高性价比享海量养成道具"),
      bShowTabTip = 0,
      JumpKey = "ToBattlePass",
      JumpParamString = "{BattlePassType = 2}"
    },
    {
      Name = "300001",
      ID = 300001,
      CycleId = 0,
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      LOC_Name = FLocText("HotItemsCfgClient", "300001_LOC_Name", "寻海珍藏"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Shop/MonthlyPass/T_Shop_Image_MonthlyPass016.T_Shop_Image_MonthlyPass016"),
      LOC_Des = FLocText("HotItemsCfgClient", "300001_LOC_Des", "精选礼包贩售中"),
      bShowTabTip = 0,
      JumpKey = "ToShop",
      JumpParamString = [[
{
    ShopId = 903,
}]]
    }
  }
}
