local ONE_PAGE_MAX_SHOW_NUM = 4
local itemTypeMap = {
  [CommonDefine.DropType.Relic] = CommonDefine.ItemType.Relic,
  [CommonDefine.DropType.Enchant] = CommonDefine.ItemType.Rune
}
local WorldStageGetAwardTip, Super = NewClass("WorldStageGetAwardTip", BaseView)
WorldStageGetAwardTip.uiResCls = UI_Dbgcopy_Popup_Get_Article_NewResource

function WorldStageGetAwardTip:ctor(data, callBack)
  Super.ctor(self)
  self.awardGroup = data.items
  self.callBack = callBack
  self:PlaySound()
end

function WorldStageGetAwardTip:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Comfirm, System.fn(self, self.Close))
end

function WorldStageGetAwardTip:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshAwardGroup()
  self:SetText(self.ui.Text_Title, LT.Text("AwardNodeGetItemTitle"))
  self:SetButtonState(self.ui.Btn_Comfirm, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Comfirm, LT.Text("AwardNodeGetItemButton"))
  self:SetActive(self.ui.Text_Alert, false)
  local stageData = WorldStageManager.Instance:GetCurStageData()
  if stageData and table.contains(DT.GetOriginalConstant("PrologueSettingButtonBlock", {}), stageData.stageId) and not stageData.isPrize then
    self:BindTimer(0.03, 0, nil, function()
      self:SetActive(self.ui.Text_Alert, true)
      self:SetText(self.ui.Text_Alert, LT.Text("MainLines_DiamondMapNodeTips"))
    end)
  end
end

function WorldStageGetAwardTip:ChangeItemTid(inputTid)
  local specialItem = {
    PhiloStone = CommonDefine.CurrencyType.CopiesMoney
  }
  return specialItem[inputTid] or inputTid
end

function WorldStageGetAwardTip:Close()
  Super.Close(self)
  if self.callBack then
    self.callBack()
    self.callBack = nil
  end
end

function WorldStageGetAwardTip:_RefreshAwardGroup()
  local awardLen = #self.awardGroup
  self:SetActive(self.ui.ScrollView, awardLen > ONE_PAGE_MAX_SHOW_NUM)
  self:SetActive(self.ui.Award_Group, awardLen <= ONE_PAGE_MAX_SHOW_NUM)
  if awardLen > ONE_PAGE_MAX_SHOW_NUM then
    self:_InitScrollViewAwardList()
  else
    for index = 1, ONE_PAGE_MAX_SHOW_NUM do
      local obj = self.ui["UI_Dbgcopy_Item_Select_Reward_" .. index]
      local awardData = self.awardGroup[index]
      self:SetActive(obj, nil ~= awardData)
      if awardData then
        self:AddViewComponent(obj, WorldStageAwardItem, self:_GetAwardItemData(awardData))
      end
    end
  end
end

function WorldStageGetAwardTip:_InitScrollViewAwardList()
  local cellPrefab = self.ui.UI_Dbgcopy_Item_Select_Reward_1
  local cellRT = cellPrefab:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._awardListView = self:CreateTableview(self.ui.ScrollView, function()
    return #self.awardGroup
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(cellPrefab)
    local awardData = self.awardGroup[index]
    self:AddViewComponent(cell.gameObject, WorldStageAwardItem, self:_GetAwardItemData(awardData))
    return cell
  end, function()
    return cellW, cellH
  end)
  self._awardListView:ReloadData()
end

function WorldStageGetAwardTip:_GetAwardItemData(awardData)
  local dropType = awardData.type
  local itemType = itemTypeMap[dropType] or nil
  local tid = self:ChangeItemTid(awardData.tid)
  local num = awardData.num
  
  local function textNameFunc()
    local rst
    if tid == CommonDefine.CurrencyType.CopiesMoney then
      rst = string.format("%s+%s", LT.Text("PhiloStone"), num)
      return rst
    end
    local textTab = self:_GetTextTab(itemType, tid)
    if num > 1 then
      rst = string.format("%s+%s", LT.Text(textTab.Name), num)
    else
      rst = textTab.Name
    end
    return rst
  end
  
  local function textDescFunc()
    local rst = LT.Text("PhiloStone_Desc")
    if tid ~= CommonDefine.CurrencyType.CopiesMoney then
      local textTab = self:_GetTextTab(itemType, tid)
      rst = textTab.Desc
    end
    return rst
  end
  
  return {
    tid = tid,
    num = num,
    itemType = itemType,
    textNameFunc = textNameFunc,
    textDescFunc = textDescFunc
  }
end

function WorldStageGetAwardTip:PlaySound()
  for _, awardData in pairs(self.awardGroup) do
    local dropType = awardData.type
    local itemType = itemTypeMap[dropType]
    local tid = self:ChangeItemTid(awardData.tid)
    if tid ~= CommonDefine.CurrencyType.CopiesMoney and itemType ~= CommonDefine.ItemType.Relic then
      AudioManager.Instance:PostSoundEvent("INGAME_GET_ITEM")
    end
    if tid ~= CommonDefine.CurrencyType.CopiesMoney and itemType ~= CommonDefine.ItemType.Relic and itemType ~= CommonDefine.ItemType.Rune then
      local isResonanceParticle = ItemDataUtils.IsResonanceParticle(tid)
      if isResonanceParticle then
        AudioManager.Instance:PostSoundEvent("EXPLORE_RESONANCEHEART_PLAYERGET")
      elseif tid == DT.GetConstant("DiamondItemTid") then
        AudioManager.Instance:PostSoundEvent("EXPLORE_SILVERCORE_PLAYERGET")
      end
    end
  end
end

function WorldStageGetAwardTip:_GetTextTab(itemType, tid)
  local textTab = {}
  if itemType == CommonDefine.ItemType.Relic then
    local cfg = DT.RelicConfig[tid]
    textTab.Name = cfg.Name
    textTab.Desc = RelicDataUtils.GetRelicDesc(tid)
  elseif itemType == CommonDefine.ItemType.Rune then
    local cfg = DT.EnchantConfig[tid]
    textTab.Name = cfg.Name
    textTab.Desc = SkillUtils.GetEnchantDesc(tid)
  else
    local cfg = DT.Item[tid]
    textTab.Name = cfg.Name
    textTab.Desc = cfg.Desc
  end
  return textTab
end

return WorldStageGetAwardTip
