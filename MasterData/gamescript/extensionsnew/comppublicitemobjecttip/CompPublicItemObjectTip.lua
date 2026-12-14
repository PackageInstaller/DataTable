local RectTransform = CS.UnityEngine.RectTransform
local CompPublicItemObjectTip, Super = NewViewComponent("CompPublicItemObjectTip")

function CompPublicItemObjectTip:ctor(uiNode, view, maskNode, data)
  Super.ctor(self, uiNode, view)
  self.ui = Item_Public_Object_TipResource(uiNode)
  self.data = data
  self.maskNode = maskNode
  self.transform = self.ui.uiNode.transform
  self.gainTipTrans = self.ui.Goods_Gain_Tips.transform
end

function CompPublicItemObjectTip:RegisterEvents()
  self:BindEvent(EventMgr.Instance.TouchBeginEvent, function()
    self:OnMaskClicked()
  end)
end

function CompPublicItemObjectTip:OnEnterComponent()
  self:SetActive(self.ui.Image_Text, false)
  self:SetActive(self.ui.Image_Bg, not self.data.isEnergy)
  self:SetActive(self.ui.Image_Quality, not self.data.isMonster)
  if self.data.isMonster then
    self:_RefreshMonsterView()
  end
  if self.data.isItem then
    self:_RefreshItemView()
  end
  if self.data.isEnergy then
    self:_RefreshEnergyView()
  end
  if self.data.itemType then
    self:_RefreshStageItemView()
  end
  self:_RefreshLayout()
end

function CompPublicItemObjectTip:_RefreshMonsterView()
  local config = CopyDataUtils.GetMonsterConfig(self.data.configId)
  local name = LT.Text(config.MonsterName)
  local desc = LT.Text(config.Desc or "你没配描述")
  local iconPath = config.MiniIcon
  self:SetImage(self.ui.Icon_Article, iconPath or "")
  self:SetActive(self.ui.Text_Level, true)
  local path = ""
  local str = ""
  local titleImagePath = ""
  if config.MonsterClass == CommonDefine.MonsterClass.Boss then
    path = DT.Constant.BattleHard_Boss.Data[1]
    str = "Battle_Boss_Tips"
    titleImagePath = "UIResources/AtlasSource/UI_Common_Image2/UI_Common_Image_Text_leader1.png"
  end
  if config.MonsterClass == CommonDefine.MonsterClass.Elite then
    path = DT.Constant.BattleHard_Elite.Data[1]
    str = "Battle_Elite_Tips"
    titleImagePath = "UIResources/AtlasSource/UI_Common_Image2/UI_Common_Image_Text_leader2.png"
  end
  if config.MonsterClass == CommonDefine.MonsterClass.Common then
    path = DT.Constant.BattleHard_Common.Data[1]
    str = ""
    titleImagePath = ""
  end
  if "" ~= titleImagePath then
    self:SetActive(self.ui.Image_Text, true)
    self:SetImage(self.ui.Image_Text, titleImagePath)
  end
  self:SetImage(self.ui.Image_Bg, path)
  self:SetText(self.ui.Text_Level, string.format("<color=#%s>%s</color>", "D71B1B", LT.Text(str)))
  self:SetText(self.ui.Text_Title, name)
  self:SetText(self.ui.Text_Desc_1, desc)
  self:SetActive(self.ui.Text_Desc_2, false)
  self:SetActive(self.ui.Text_Count, false)
  self:SetActive(self.ui.Goods_Gain_Tips, false)
end

function CompPublicItemObjectTip:_RefreshItemView()
  local config = ItemDataUtils.GetItemConfig(self.data.configId)
  local itemAttrCfg = DT.ItemQuality[config.Quality]
  self:SetImage(self.ui.Image_Bg, itemAttrCfg.ItemQualityColor)
  self:SetActive(self.ui.Text_Level, false)
  local color = DT.ItemQuality[config.Quality].ItemNameColor
  local nameStr = string.format("<color=#%s>%s</color>", color, LT.Text(config.Name))
  self:SetText(self.ui.Text_Title, nameStr)
  local desc = ItemDataUtils.GetItemDesc(self.data.configId)
  local iconPath = ItemDataUtils.GetItemIcon(self.data.configId)
  self:SetImage(self.ui.Icon_Article, iconPath)
  self:SetImage(self.ui.Image_Quality, ItemDataUtils.GetQualityFramePath(self.data.configId))
  self:SetText(self.ui.Text_Desc_1, desc)
  self:SetActive(self.ui.Text_Count, ItemDataUtils.GetItemByTid(self.data.configId) ~= nil)
  self:SetText(self.ui.Text_Count, LT.Textf("Shop_Now_Num_Goods_Str", ItemDataUtils.GetItemNum(self.data.configId)))
  self:SetActive(self.ui.Text_Desc_2, self.data.configId == CommonDefine.CurrencyType.Ticket)
  if self.data.configId == CommonDefine.CurrencyType.Ticket then
    self.restoreLeftTime = PlayerDataUtils.GetTicketRestoreLeftTime()
    self:SetTicketCounterText()
    self:BindTimer(1, -1, function()
      self.restoreLeftTime = self.restoreLeftTime - 1
      if self.restoreLeftTime < 0 then
        self.restoreLeftTime = 0
      end
      local ticketNum = PlayerDataUtils.GetTicketNum()
      self:SetText(self.ui.Text_Count, LT.Textf("Shop_Now_Num_Goods_Str", ticketNum))
      self:SetTicketCounterText()
    end)
  end
  if self.data.showGetApproach and config.Gets then
    self:SetActive(self.ui.Goods_Gain_Tips, true)
    self.binder:BindComponent(ItemPublicGetApproachPanel(self.ui.Goods_Gain_Tips, self.data.configId, System.fn(self, self.OnMaskClicked)))
  else
    self:SetActive(self.ui.Goods_Gain_Tips, false)
  end
end

function CompPublicItemObjectTip:_RefreshEnergyView()
  self:SetImage(self.ui.Icon_Article, ItemDataUtils.GetItemIcon(self.data.configId))
  local config = ItemDataUtils.GetItemConfig(self.data.configId)
  local color = DT.ItemQuality[config.Quality].ItemNameColor
  local nameStr = string.format("<color=#%s>%s</color>", color, LT.Text(config.Name))
  self:SetText(self.ui.Text_Title, nameStr)
  self:SetImage(self.ui.Image_Quality, ItemDataUtils.GetQualityFramePath(self.data.configId))
  local desc = ItemDataUtils.GetItemDesc(self.data.configId)
  self:SetText(self.ui.Text_Desc_1, desc)
  self:SetActive(self.ui.Text_Desc_2, true)
  self:SetActive(self.ui.Text_Count, true)
  self:SetActive(self.ui.Text_Level, false)
  self:SetActive(self.ui.Goods_Gain_Tips, false)
  self.restoreLeftTime = PlayerDataUtils.GetEnergyRestoreLeftTime()
  self:SetEnergyCounterText()
  self:BindTimer(1, -1, function()
    self.restoreLeftTime = self.restoreLeftTime - 1
    if self.restoreLeftTime < 0 then
      self.restoreLeftTime = 0
    end
    local energyNum = PlayerDataUtils.GetEnergy()
    self:SetText(self.ui.Text_Count, LT.Textf("Shop_Now_Num_Goods_Str", energyNum))
    self:SetEnergyCounterText()
  end)
end

function CompPublicItemObjectTip:_RefreshStageItemView()
  if self.data.itemType == CommonDefine.ItemType.CopiesItem then
    self:_RefreshCopiesItemView()
  elseif self.data.itemType == CommonDefine.ItemType.Relic then
    self:_RefreshRelicView()
  elseif self.data.itemType == CommonDefine.ItemType.Rune then
    self:_RefreshRuneView()
  end
end

function CompPublicItemObjectTip:_RefreshCopiesItemView()
  if self.data.configId ~= CommonDefine.CurrencyType.CopiesMoney then
    return
  end
  local copiesMoneyData = DT.GetOriginalConstant("PhiloStone")
  self:SetImage(self.ui.Image_Bg, "UIResources/AtlasSource/2_Icon/ToolQuality/UI_Tool_Quality_Nil.png")
  self:SetText(self.ui.Text_Title, LT.Text("PhiloStone"))
  self:SetImage(self.ui.Icon_Article, copiesMoneyData[2])
  self:SetText(self.ui.Text_Desc_1, LT.Text("PhiloStone_Desc"))
  self:SetActive(self.ui.Image_Quality, false)
  self:SetActive(self.ui.Text_Desc_2, false)
  self:SetActive(self.ui.Text_Level, false)
  self:SetActive(self.ui.Text_Count, false)
  self:SetActive(self.ui.Goods_Gain_Tips, false)
end

function CompPublicItemObjectTip:_RefreshRelicView()
  local config = DT.RelicConfig[self.data.configId]
  local itemAttrCfg = DT.ItemQuality[config.Quality]
  self:SetImage(self.ui.Image_Bg, itemAttrCfg.ItemQualityColor)
  local color = DT.ItemQuality[config.Quality].ItemNameColor
  local nameStr = string.format("<color=#%s>%s</color>", color, LT.Text(config.Name))
  self:SetActive(self.ui.Image_Quality, false)
  self:SetText(self.ui.Text_Title, nameStr)
  local desc = RelicDataUtils.GetRelicDesc(self.data.configId)
  local iconPath = config.SmallIcon
  self:SetImage(self.ui.Icon_Article, iconPath)
  self:SetText(self.ui.Text_Desc_1, desc)
  self:SetText(self.ui.Text_Count, LT.Textf("Shop_Now_Num_Goods_Str", ItemDataUtils.GetItemNum(self.data.configId)))
  self:SetActive(self.ui.Text_Count, false)
  self:SetActive(self.ui.Text_Desc_2, false)
  self:SetActive(self.ui.Text_Level, false)
  self:SetActive(self.ui.Goods_Gain_Tips, false)
end

function CompPublicItemObjectTip:_RefreshRuneView()
  local config = DT.EnchantConfig[self.data.configId]
  local itemAttrCfg = DT.ItemQuality[config.Quality]
  self:SetImage(self.ui.Image_Bg, itemAttrCfg.ItemQualityColor)
  local color = DT.ItemQuality[config.Quality].ItemNameColor
  local nameStr = string.format("<color=#%s>%s</color>", color, LT.Text(config.Name))
  self:SetActive(self.ui.Image_Quality, false)
  self:SetText(self.ui.Text_Title, nameStr)
  local desc = SkillUtils.GetEnchantDesc(self.data.configId)
  local iconPath = config.SmallIcon
  self:SetImage(self.ui.Icon_Article, iconPath)
  self:SetText(self.ui.Text_Desc_1, desc)
  self:SetText(self.ui.Text_Count, LT.Textf("Shop_Now_Num_Goods_Str", ItemDataUtils.GetItemNum(self.data.configId)))
  self:SetActive(self.ui.Text_Count, false)
  self:SetActive(self.ui.Text_Desc_2, false)
  self:SetActive(self.ui.Text_Level, false)
  self:SetActive(self.ui.Goods_Gain_Tips, false)
end

function CompPublicItemObjectTip:_RefreshLayout()
  local groupTipRT = self.ui.Group_Tip:GetComponent(typeof(RectTransform))
  local oriHeight = groupTipRT.sizeDelta.y
  UIAdaptationUtils.RefreshGoHeightByTMPHeight(groupTipRT, self:GetTextComp(self.ui.Text_Desc_1), oriHeight)
  if self.data.autoAdjustPos then
    TipsGenerateUtils.AdjustPosition(self.data.rootGameObject, self.ui.uiNode)
  end
end

function CompPublicItemObjectTip:SetTicketCounterText()
  local showStr = self:GetCounterStr()
  self:SetText(self.ui.Text_Desc_2, showStr)
end

function CompPublicItemObjectTip:SetEnergyCounterText()
  local showStr = self:GetEnergyCounterStr()
  self:SetText(self.ui.Text_Desc_2, showStr)
end

function CompPublicItemObjectTip:GetCounterStr()
  local showStr = ""
  local restoreMaxNum = PlayerDataUtils.GetMaxTicketRestoreNum()
  if restoreMaxNum <= 0 or restoreMaxNum <= PlayerDataUtils.GetTicketNum() then
    showStr = LT.Text("Ticket_Revert_Time_Tips")
    return showStr
  end
  if not self.restoreLeftTime or type(self.restoreLeftTime) ~= "number" then
    return showStr
  end
  if self.restoreLeftTime <= 0 then
    return showStr
  end
  local showTime = TimeUtils.format(self.restoreLeftTime, CommonDefine.TimeParseType.hms)
  showStr = LT.Textf("Ticket_Countdown_Str", showTime)
  return showStr
end

function CompPublicItemObjectTip:GetEnergyCounterStr()
  local showStr = ""
  local level = DataCenter.playerData.DRole.level
  local restoreMaxNum = PlayerDataUtils.GetEnergyNaturalRecoverLimit(level)
  if restoreMaxNum <= 0 or restoreMaxNum <= PlayerDataUtils.GetEnergy() then
    showStr = LT.Text("Function_Use_Desc_Energy")
    return showStr
  end
  if not self.restoreLeftTime or type(self.restoreLeftTime) ~= "number" then
    return showStr
  end
  if self.restoreLeftTime <= 0 then
    return showStr
  end
  local showTime = TimeUtils.format(self.restoreLeftTime, CommonDefine.TimeParseType.hms)
  showStr = LT.Textf("Function_Use_Desc_Energy_2", showTime)
  return showStr
end

function CompPublicItemObjectTip:SetCount(count)
  self:SetText(self.ui.Text_Count, LT.Textf("Shop_Now_Num_Goods_Str", count))
end

function CompPublicItemObjectTip:OnMaskClicked()
  if self.view then
    self.view:RemoveViewComponentOnce(self.ui.uiNode, CompPublicItemObjectTip)
  end
end

function CompPublicItemObjectTip:OnExitComponent()
  if self._itemObjectTipUiRes then
    PoolManager.Instance:FreeItemUI(self._itemObjectTipUiRes)
    self._itemObjectTipUiRes = nil
  end
  Super.OnExitComponent(self)
end

return CompPublicItemObjectTip
