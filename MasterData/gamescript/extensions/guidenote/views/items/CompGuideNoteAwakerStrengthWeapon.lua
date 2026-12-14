local CompGuideNoteAwakerStrengthWeapon, Super = NewViewComponent("CompGuideNoteAwakerStrengthWeapon")

function CompGuideNoteAwakerStrengthWeapon:ctor(uiNode, view, groupData)
  Super.ctor(self, uiNode, view)
  self.ui = UIBaseResource(uiNode)
  self._groupData = groupData
  self._weaponIconComp = nil
end

function CompGuideNoteAwakerStrengthWeapon:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Goto, System.fn(self, self._OnClickGoto))
end

function CompGuideNoteAwakerStrengthWeapon:OnEnterComponent()
  self:_RefreshByGroup(self._groupData)
end

function CompGuideNoteAwakerStrengthWeapon:OnRefreshComponent(groupData)
  self._groupData = groupData
  self:_RefreshByGroup(groupData)
end

function CompGuideNoteAwakerStrengthWeapon:_OnClickGoto()
  local itemList = self._groupData and self._groupData.itemList or {}
  local item = itemList[1]
  if not (item and item.tid) or 0 == item.tid then
    return
  end
  if item.isSrWeapon then
    local awakerTid = self._groupData and self._groupData.awakerTid
    local activityTid = ActivityDataUtils.GetOpenActivityTidByTaskAwardItemTid(item.tid) or awakerTid and ActivityDataUtils.GetOpenAwakerTopicActivityTid(awakerTid) or nil
    if activityTid then
      FuncJumpManager.Instance:JumpToActivityMainPanel(activityTid)
      return
    end
  end
  local shopSource = MainShopDataUtils.GetExchangeShopSourceByItemTid(item.tid)
  if shopSource then
    self:_JumpToExchangeShop(shopSource)
    return
  end
  local poolTid = SummonDataUtils.GetWeaponOpenSummonPool(item.tid)
  if poolTid then
    local _, unlocked = PlayerDataUtils.IsFeatureUnlock(CommonDefine.FeatureId.DrawCard, 0)
    if not unlocked then
      PlayerDataUtils.AlertLockedTips(CommonDefine.FeatureId.DrawCard, 0)
      return
    end
    UIManager.Instance:Reopen(Urls.SummonPanel, poolTid)
    return
  end
  local getsId = ItemDataUtils.GetItemGets(item.tid)[1]
  if not getsId then
    return
  end
  FuncJumpManager.Instance:JumpFunc(getsId, item.tid)
end

function CompGuideNoteAwakerStrengthWeapon:_JumpToExchangeShop(shopSource)
  local _, unlocked = PlayerDataUtils.IsFeatureUnlock(CommonDefine.FeatureId.Shop, 0)
  if not unlocked then
    PlayerDataUtils.AlertLockedTips(CommonDefine.FeatureId.Shop, 0)
    return
  end
  if shopSource.isLocked and not self:_IsOwnItemUnlockShop(shopSource.shopTid) then
    Alert.ShowStr(MainShopDataUtils.GetLockShopStr(shopSource.shopTid))
    return
  end
  UIManager.Instance:Reopen(Urls.MainShopView, MainShopDataUtils.GetShopTabType(shopSource.shopTypeId))
end

function CompGuideNoteAwakerStrengthWeapon:_IsOwnItemUnlockShop(shopTid)
  local goodsConfig = shopTid and DT.Shop[shopTid] or nil
  if not goodsConfig or goodsConfig.UnlockCondType ~= CommonDefine.ShopUnlockType.HaveSpecificItem then
    return false
  end
  local para = goodsConfig.UnlockCondPara
  local soldItemTid = goodsConfig.Item and goodsConfig.Item[1]
  if not (para and soldItemTid) or nil == para[2] then
    return false
  end
  return tonumber(para[2]) == tonumber(soldItemTid)
end

function CompGuideNoteAwakerStrengthWeapon:_RefreshByGroup(groupData)
  self:SetActive(self.ui.Text_Rec, false)
  local itemList = groupData and groupData.itemList or {}
  local item = itemList[1] or nil
  self:_RefreshWeaponIcon(item)
  self:_RefreshWeaponName(item)
  self:_RefreshGotoButton(item)
end

function CompGuideNoteAwakerStrengthWeapon:_RefreshWeaponIcon(item)
  if self._weaponIconComp and self._weaponIconComp.binder then
    self._weaponIconComp.binder:teardown()
  end
  self._weaponIconComp = nil
  local slotGo = self.ui.UI_Common_Item_WuPin_Type2
  local hasItem = item and item.tid and 0 ~= item.tid
  slotGo:SetActive(true == hasItem)
  if not hasItem then
    self:SetActive(self.ui.Text_NotHave, false)
    return
  end
  local isOwned = true == item.isOwned
  self:SetActive(self.ui.Text_NotHave, not isOwned)
  self:SetText(self.ui.Text_NotHave, LT.Text("NotOwned"))
  local itemData = {
    itemTid = item.tid,
    itemCount = 0,
    isPreview = true,
    icon = item.icon
  }
  self._weaponIconComp = self.binder:BindComponent(CommonIconItemType2(slotGo, itemData))
end

function CompGuideNoteAwakerStrengthWeapon:_RefreshWeaponName(item)
  self:SetText(self.ui.Text_Weapon_Name, item and item.name or "")
end

function CompGuideNoteAwakerStrengthWeapon:_RefreshGotoButton(item)
  local hasItem = item and 0 ~= item.tid
  local canJump = false
  if hasItem then
    if item.isSrWeapon then
      canJump = ActivityDataUtils.GetOpenActivityTidByTaskAwardItemTid(item.tid) ~= nil or self._groupData and self._groupData.awakerTid and nil ~= ActivityDataUtils.GetOpenAwakerTopicActivityTid(self._groupData.awakerTid)
    end
    canJump = canJump or nil ~= MainShopDataUtils.GetExchangeShopSourceByItemTid(item.tid) or nil ~= SummonDataUtils.GetWeaponOpenSummonPool(item.tid) or #ItemDataUtils.GetItemGets(item.tid) > 0
  end
  self:SetActive(self.ui.Btn_Goto, true == canJump)
  if canJump then
    self:SetButtonState(self.ui.Btn_Goto, CommonDefine.BtnType.High)
  end
end

local function _SplitRecommendListByQuality(recommendList)
  local ssrList = {}
  local srList = {}
  for _, tid in ipairs(recommendList or {}) do
    local cfg = ItemDataUtils.GetItemConfig(tid)
    local quality = cfg and cfg.Quality or nil
    if "Orange" == quality then
      table.insert(ssrList, tid)
    elseif "Purple" == quality then
      table.insert(srList, tid)
    end
  end
  return ssrList, srList
end

local function _PickOwnedOrFirst(list, startIdx, excludeTid)
  local fallback
  for i = startIdx, #list do
    local tid = list[i]
    if tid ~= excludeTid then
      fallback = fallback or tid
      if (ItemDataUtils.GetItemNum(tid) or 0) > 0 then
        return tid
      end
    end
  end
  return fallback
end

local function _BuildRecWeaponItem(tid)
  local cfg = ItemDataUtils.GetItemConfig(tid)
  return {
    tid = tid,
    name = ItemDataUtils.GetItemName(tid) or "",
    icon = cfg and cfg.Icon or nil,
    isOwned = (ItemDataUtils.GetItemNum(tid) or 0) > 0
  }
end

function CompGuideNoteAwakerStrengthWeapon.BuildRecommendWeaponGroups(awakerTid)
  local awakerCfg = DT.AwakerConfig and DT.AwakerConfig[awakerTid] or nil
  if not awakerCfg or not awakerCfg.RecommendWeapon then
    return {}
  end
  local ssrList, srList = _SplitRecommendListByQuality(awakerCfg.RecommendWeapon)
  if #ssrList <= 0 and #srList <= 0 then
    return {}
  end
  local slots = {}
  if ssrList[1] then
    table.insert(slots, {
      tid = ssrList[1]
    })
  end
  if #ssrList > 1 then
    local tid = _PickOwnedOrFirst(ssrList, 2, ssrList[1])
    if tid then
      table.insert(slots, {tid = tid})
    end
  end
  if srList[1] then
    table.insert(slots, {
      tid = srList[1],
      isSrWeapon = true
    })
  end
  if #srList > 1 then
    local tid = _PickOwnedOrFirst(srList, 2, srList[1])
    if tid then
      table.insert(slots, {tid = tid})
    end
  end
  local groups = {}
  for _, slot in ipairs(slots) do
    local cfg = ItemDataUtils.GetItemConfig(slot.tid)
    table.insert(groups, {
      awakerTid = awakerTid,
      itemList = {
        {
          tid = slot.tid,
          name = ItemDataUtils.GetItemName(slot.tid) or "",
          icon = cfg and cfg.Icon or nil,
          isOwned = (ItemDataUtils.GetItemNum(slot.tid) or 0) > 0,
          isSrWeapon = slot.isSrWeapon == true
        }
      },
      groupType = "WeaponRecommend"
    })
  end
  return groups
end

function CompGuideNoteAwakerStrengthWeapon.BuildHomeRecWeaponItems(awakerTid)
  local awakerCfg = DT.AwakerConfig and DT.AwakerConfig[awakerTid] or nil
  local recommendList = awakerCfg and awakerCfg.RecommendWeapon or nil
  if type(recommendList) ~= "table" or #recommendList <= 0 then
    return {}
  end
  local ssrWeaponTid = 0
  for _, tid in ipairs(recommendList) do
    local cfg = ItemDataUtils.GetItemConfig(tid)
    if cfg and cfg.Quality == "Orange" then
      ssrWeaponTid = tid
      break
    end
  end
  local items = {}
  if 0 ~= ssrWeaponTid then
    table.insert(items, _BuildRecWeaponItem(ssrWeaponTid))
  end
  local firstCandidate, ownedTid
  for _, tid in ipairs(recommendList) do
    if tid ~= ssrWeaponTid then
      firstCandidate = firstCandidate or tid
      if not ownedTid and (ItemDataUtils.GetItemNum(tid) or 0) > 0 then
        ownedTid = tid
        break
      end
    end
  end
  local secondTid = ownedTid or firstCandidate
  if secondTid then
    table.insert(items, _BuildRecWeaponItem(secondTid))
  end
  return items
end

return CompGuideNoteAwakerStrengthWeapon
