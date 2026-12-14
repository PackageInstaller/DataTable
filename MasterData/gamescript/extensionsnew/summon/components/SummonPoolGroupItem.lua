local UIAnimationController = CS.Z1Client.UIAnimationController
local GameObject = CS.UnityEngine.GameObject
local SummonPoolGroupItem, Super = NewViewComponent("SummonPoolGroupItem")
local SummonGroupItem, Super2

function SummonPoolGroupItem:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_MixPoolGroupResource(uiNode)
  self.poolGroupItemGoList = {}
  self.pool2GroupItemGoList = {}
end

function SummonPoolGroupItem:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnSummonPoolIdChanged, self._OnPoolIdChanged, self)
  self:RegisterLocalNotify(NotifyId.OnSummonPoolListChanged, self._OnPoolListChanged, self)
  self:BindEvent(EventMgr.Instance.OnSummonRefresh, System.fn(self, self._OnSummonRefresh))
end

function SummonPoolGroupItem:OnEnterComponent()
  self.uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  self:CollectExistGroupItems()
  self:RefreshGroupItems()
end

function SummonPoolGroupItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonPoolGroupItem:CollectExistGroupItems()
  local templateGo = self.ui.Item_MixPool
  local templateName = templateGo.name
  local parentList = {
    self.ui.Group_Pool,
    self.ui.Group_Pool2
  }
  for _, parentGo in ipairs(parentList) do
    local parentTf = parentGo.transform
    local targetList = parentGo == self.ui.Group_Pool and self.poolGroupItemGoList or self.pool2GroupItemGoList
    for i = 0, parentTf.childCount - 1 do
      local childGo = parentTf:GetChild(i).gameObject
      if childGo ~= templateGo and 1 == string.find(childGo.name, templateName, 1, true) then
        table.insert(targetList, childGo)
      end
    end
  end
end

function SummonPoolGroupItem:_OnPoolIdChanged()
  local allList = {
    self.poolGroupItemGoList,
    self.pool2GroupItemGoList
  }
  for _, list in ipairs(allList) do
    for i = 1, #list do
      local comp = self:GetViewComponent(list[i], SummonGroupItem)
      if comp then
        comp:RefreshSelectState()
      end
    end
  end
end

function SummonPoolGroupItem:_OnPoolListChanged()
  self:RefreshGroupItems()
end

function SummonPoolGroupItem:_OnSummonRefresh()
  local allList = {
    self.poolGroupItemGoList,
    self.pool2GroupItemGoList
  }
  for _, list in ipairs(allList) do
    for i = 1, #list do
      if list[i].activeSelf then
        local comp = self:GetViewComponent(list[i], SummonGroupItem)
        if comp then
          comp:RefreshShow()
        end
      end
    end
  end
end

function SummonPoolGroupItem:RefreshGroupItems()
  self:HideAllGroupItem()
  local poolTidList = SummonPanelModel.Instance:GetPoolTidList()
  if not poolTidList or 1 == #poolTidList then
    return
  end
  if not SummonDataUtils.CheckPoolListItemIsShow(poolTidList) then
    return
  end
  local firstPoolTid = poolTidList[1]
  if not SummonCfgUtils.GetCfg(firstPoolTid) then
    return
  end
  local curPoolId = SummonPanelModel.Instance:GetCurPoolId()
  local parentGo = self:GetParentGroupGoObj(curPoolId)
  self:CreateNewGroupItemGameObj(parentGo, #poolTidList)
  local groupItemGoList = parentGo == self.ui.Group_Pool and self.poolGroupItemGoList or self.pool2GroupItemGoList
  for index = 1, #poolTidList do
    self:BindPoolGroupItem(groupItemGoList[index], poolTidList[index])
  end
end

function SummonPoolGroupItem:BindPoolGroupItem(gameObj, poolTid)
  local clickFunc = System.fn(self, self.OnClickPoolTid)
  local subKey
  if SummonDataUtils.IsLuckyBagPool(poolTid) then
    subKey = cd.ClientSubKey.TimeLimitedLuckyBagGroupFirstOpen_ .. poolTid
  end
  local comp = self:GetViewComponent(gameObj, SummonGroupItem)
  if comp then
    comp:UpdatePoolTid(poolTid, subKey)
  else
    self:AddViewComponentOnce(gameObj, SummonGroupItem, poolTid, clickFunc, subKey)
  end
end

function SummonPoolGroupItem:OnClickPoolTid(poolTid)
  if poolTid == SummonPanelModel.Instance:GetCurPoolId() then
    return
  end
  SummonPanelModel.Instance:SetCurPoolId(poolTid)
  local poolTidList = SummonPanelModel.Instance:GetPoolTidList()
  if poolTidList and #poolTidList > 1 then
    SummonDataUtils.SetLastSelectedGroupPoolTid(poolTidList, poolTid)
  end
end

function SummonPoolGroupItem:GetParentGroupGoObj(poolTid)
  local poolCfg = SummonDataUtils.GetCfg(poolTid)
  local poolType = poolCfg.Type
  local group1Type = {
    cd.SummonPoolType.MixPool,
    cd.SummonPoolType.LuckyBag,
    cd.SummonPoolType.TripleLuckyBag
  }
  if table.contains(group1Type, poolType) then
    return self.ui.Group_Pool
  else
    return self.ui.Group_Pool2
  end
end

function SummonPoolGroupItem:HideAllGroupItem()
  local allList = {
    self.poolGroupItemGoList,
    self.pool2GroupItemGoList
  }
  for _, list in ipairs(allList) do
    for i = 1, #list do
      list[i]:SetActive(false)
    end
  end
end

function SummonPoolGroupItem:CreateNewGroupItemGameObj(parentGo, groupCount)
  local targetList = parentGo == self.ui.Group_Pool and self.poolGroupItemGoList or self.pool2GroupItemGoList
  local parentTf = parentGo.transform
  local cnt = #targetList
  for _ = cnt + 1, groupCount do
    local gameObj = GameObject.Instantiate(self.ui.Item_MixPool, parentTf)
    table.insert(targetList, gameObj)
  end
  local isHideAll = groupCount <= 1
  for i = 1, #targetList do
    local gameObj = targetList[i]
    if isHideAll then
      gameObj:SetActive(false)
    else
      gameObj:SetActive(groupCount >= i)
    end
  end
end

function SummonPoolGroupItem:GetPoolTidByIndex(index)
  return SummonPanelModel.Instance.poolTidList[index]
end

SummonGroupItem, Super2 = NewViewComponent("SummonGroupItem")

function SummonGroupItem:ctor(gameObj, view, poolTid, clickFunc, subKey)
  Super2.ctor(self, gameObj, view)
  self.ui = UI_Summon_Item_MixPoolResource(gameObj)
  self.poolTid = poolTid
  self.poolCfg = SummonDataUtils.GetCfg(poolTid)
  self.clickFunc = clickFunc
  self.subKey = subKey or nil
end

function SummonGroupItem:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnSummonLuckyBagHintChanged, self._OnLuckyBagHintChanged, self)
end

function SummonGroupItem:OnEnterComponent()
  self:RefreshShow()
end

function SummonGroupItem:_OnLuckyBagHintChanged()
  if SummonDataUtils.IsLuckyBagPool(self.poolTid) then
    self:SetActive(self.ui.UI_Common_Item_Hint, 0 ~= ClientDataUtils.GetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, self.subKey))
  end
end

function SummonGroupItem:UpdatePoolTid(poolTid, subKey)
  self.poolTid = poolTid
  self.poolCfg = SummonDataUtils.GetCfg(poolTid)
  self.subKey = subKey or nil
  self:RefreshShow()
end

function SummonGroupItem:RefreshShow()
  local isLuckyBagPool = SummonDataUtils.IsLuckyBagPool(self.poolTid)
  local isTripleLuckyBagPool = SummonCfgUtils.IsTripleLuckyBagPool(self.poolTid)
  local poolIcon, poolIconSuffix = self:GetPoolIcon()
  if isLuckyBagPool or isTripleLuckyBagPool then
    self:SetActive(self.ui.Group_Pool, true)
    self:SetActive(self.ui.Group_Weapon, false)
    self:SetActive(self.ui.Group_Awaker, false)
    self:SetActive(self.ui.Image_Pool, poolIcon)
    self:SetImage(self.ui.Image_Pool, poolIcon)
    self:SetActive(self.ui.Group_Got, SummonDataUtils.CheckPoolIsSummonOut(self.poolTid))
  else
    self:SetActive(self.ui.Group_Pool, false)
    self:SetActive(self.ui.Group_Awaker, true)
    self:SetActive(self.ui.Image_Awaker, self:GetAwakerHead())
    self:SetImage(self.ui.Image_Awaker, self:GetAwakerHead())
    self:SetActive(self.ui.Image_Weapon, self:GetWeaponIcon())
    self:SetImage(self.ui.Image_Weapon, self:GetWeaponIcon())
    self:SetActive(self.ui.Group_Weapon, self:GetWeaponIcon())
    self:SetActive(self.ui.Group_Got, false)
  end
  self:SetActive(self.ui.Image_PoolSuffix, poolIconSuffix)
  self:SetImage(self.ui.Image_PoolSuffix, poolIconSuffix)
  self:RefreshSelectState()
  self:AddButtonClickListener(self.ui.Btn_Click, function()
    if self.clickFunc then
      if self.subKey then
        ClientDataUtils.SetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, self.subKey, 0)
        self:SetActive(self.ui.UI_Common_Item_Hint, false)
        self:Notify(NotifyId.OnSummonLuckyBagHintChanged)
      end
      self.clickFunc(self.poolTid)
    end
  end)
  self:AddRedPoint(self.ui.Com_RedDot, RedDotDefine.DynamicRedDotID.SummonPoolGroupItemRed, {
    poolTid = self.poolTid
  })
  if not isLuckyBagPool then
    self:SetActive(self.ui.UI_Common_Item_Hint, false)
  else
    self:SetActive(self.ui.UI_Common_Item_Hint, 0 ~= ClientDataUtils.GetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, self.subKey))
  end
  if isLuckyBagPool then
    self:SetText(self.ui.Text_C_Recommend, LT.Text("LuckyBagRedDotText"))
  end
end

function SummonGroupItem:RefreshSelectState()
  local curPoolId = SummonPanelModel.Instance:GetCurPoolId()
  self:SetActive(self.ui.Image_Select, self.poolTid == curPoolId)
end

function SummonGroupItem:GetDetailItemTid()
  local detailItems = self.poolCfg.DetailItem or {}
  return detailItems[1]
end

function SummonGroupItem:GetPoolIcon()
  local poolGroupImage = self.poolCfg.PoolGroupImage
  if poolGroupImage and string.contains(poolGroupImage, ";") then
    local picList = string.split(poolGroupImage, ";")
    return picList[1], picList[2]
  else
    return poolGroupImage, nil
  end
end

function SummonGroupItem:GetAwakerHead()
  local detailItemTid = self:GetDetailItemTid()
  local itemCfg = ItemDataUtils.GetItemConfig(detailItemTid) or {}
  if itemCfg.Type == cd.ItemType.AwakerItem and itemCfg.SpParam and itemCfg.SpParam[1] then
    return AwakerDataUtils.GetAwakerDefaultBust(itemCfg.SpParam[1])
  end
end

function SummonGroupItem:GetWeaponIcon()
  local detailItemTid = self:GetDetailItemTid()
  local itemType = detailItemTid and ItemDataUtils.GetItemConfigByField("Type", detailItemTid)
  if itemType == cd.ItemType.Weapon then
    return ItemDataUtils.GetSpIcon(detailItemTid)
  end
end

return SummonPoolGroupItem
