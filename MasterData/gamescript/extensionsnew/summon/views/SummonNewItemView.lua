local CommonQuality = CommonDefine.CommonQuality
local UIAnimationController = CS.Z1Client.UIAnimationController
local SummonNewItemView, Super = NewClass("SummonNewItemView", BaseView)
SummonNewItemView.uiResCls = UI_Summon_Popup_ShowResource

function SummonNewItemView:ctor(itemTid, itemType, transItems, animData, closeCb)
  Super.ctor(self)
  self._itemTid = itemTid
  self._type = itemType
  self._transItems = transItems or {}
  self._haveShowNum = 0
  self._animData = animData
  self._haveSkipBegin = animData and animData.skipBeginAnim or nil
  self._isSpecialAwakerTid = animData and animData.isSpecialAwakerTid
  self._closeCb = closeCb
  self._beginAnimDone = false
  self._lastAnimDone = false
  self._lastAnimHaveShow = false
end

function SummonNewItemView:OnBuildView()
  self._uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
end

function SummonNewItemView:RegisterNotifications()
end

function SummonNewItemView:RegisterEvents()
  AudioManager.Instance:PostSoundEvent("Set_State_Aa_Interface_Awaker_Get")
  self:AddButtonClickListener(self.ui.Btn_Skip, function()
    self:Close()
  end)
  self.ui.Btn_Click:SetActive(false)
  self:BindEvent(EventMgr.Instance.SummonGainItemCbSet, function(cb)
    self:SetCallback(cb)
  end)
  self._itemDetails = {
    [CommonQuality.White] = self:AddViewComponent(self.ui.Item_N, SummonResultItemDetailR),
    [CommonQuality.Blue] = self:AddViewComponent(self.ui.Item_R, SummonResultItemDetailR),
    [CommonQuality.Purple] = self:AddViewComponent(self.ui.Item_SR, SummonResultItemDetailSR),
    [CommonQuality.Orange] = self:AddViewComponent(self.ui.Item_SSR, SummonResultItemDetailSSR),
    [CommonQuality.UR] = self:AddViewComponent(self.ui.Item_SSR, SummonResultItemDetailSSR)
  }
  self:_HideAllItemDetails()
  self:_CreateShareBtnCom()
end

function SummonNewItemView:OnEnterView()
  Super.OnEnterView(self)
  if not self._animData then
    self:ShowNext()
  else
    self:_ShowItem()
  end
end

function SummonNewItemView:OnExitView()
  Super.OnExitView(self)
end

function SummonNewItemView:_ShowItem()
  if not self._itemTid or self._animData then
    self._animData = nil
    self:ShowNext()
    return
  end
  self:SetShareBtnShow(false)
  local tid = self._itemTid
  local itemType = self._type
  local extraItems = self._transItems or {}
  if extraItems.tid then
    extraItems = {extraItems}
    self._transItems = extraItems
  end
  for _, extraItem in ipairs(extraItems) do
    extraItem.changedNum = extraItem.num
  end
  self:_HideAllItemDetails()
  if itemType == CommonDefine.SummonItemType.Awaker then
    local awakerTid = self._isSpecialAwakerTid and tid or ItemDataUtils.GetAwakerTidByItemTid(tid)
    local awakerCfg = DT.AwakerConfig[awakerTid]
    local itemDetail = self._itemDetails[awakerCfg.Quality]
    itemDetail.ui.uiNode:SetActive(true)
    itemDetail:DisplayAwaker(awakerTid, extraItems, nil, function()
      self:SetItemHaveShow()
      self:ShowNext()
    end)
    self:_PlaySound(awakerCfg.Quality)
  elseif itemType == CommonDefine.SummonItemType.Weapon then
    if PopTipsManager.Instance.weaponLock[tid] then
      self:SetItemHaveShow()
      self:ShowNext()
    else
      PopTipsManager.Instance:UpdateWeaponLock(tid, true)
      local summonItem = {
        tid = tid,
        count = 1,
        isNew = true,
        extraItems = extraItems
      }
      local itemCfg = ItemDataUtils.GetItemConfig(tid)
      local itemDetail = self._itemDetails[itemCfg.Quality]
      itemDetail.ui.uiNode:SetActive(true)
      itemDetail:Display(summonItem, nil, function()
        self:SetItemHaveShow()
        self:ShowNext()
      end)
      self:_PlaySound(itemCfg.Quality)
    end
  elseif itemType == CommonDefine.SummonItemType.Skin then
    local itemCfg = ItemDataUtils.GetItemConfig(tid)
    local itemDetail = self._itemDetails[itemCfg.Quality]
    itemDetail.ui.uiNode:SetActive(true)
    itemDetail:DisplaySkin(tid, extraItems, nil, function()
      self:SetItemHaveShow()
      self:ShowNext()
    end)
    self:_PlaySound(itemCfg.Quality)
    self:BindTimer(0.1, 0, nil, function()
      self:_PlaySkinSound()
    end)
    self:SetShareBtnShow(true)
  end
end

function SummonNewItemView:_PlaySound(quality)
  local soundID = CommonDefine.SummonSoundID.ShowItemDetail[quality]
  if soundID then
    AudioManager.Instance:PostSoundEvent(soundID)
  end
end

function SummonNewItemView:_PlaySkinSound()
end

function SummonNewItemView:_HideAllItemDetails()
  for _, itemDetail in pairs(self._itemDetails) do
    itemDetail.ui.uiNode:SetActive(false)
  end
end

function SummonNewItemView:SetItemHaveShow()
  local gainShowList = SummonDataUtils.GetSummonGainShowList()
  if gainShowList[1] then
    gainShowList[1].haveShow = true
  else
    self._lastAnimHaveShow = true
  end
end

function SummonNewItemView:ShowNext()
  if self._animData then
    return
  end
  local gainShowList = SummonDataUtils.GetSummonGainShowList()
  local info = gainShowList[1]
  if not info and self._lastAnimDone == false then
    self._lastAnimDone = true
    info = self._info or {}
    info.haveShow = self._lastAnimHaveShow
  end
  if info then
    if false == self._beginAnimDone then
      self._beginAnimDone = true
      table.remove(gainShowList, 1)
      self._itemTid = info.configId
      self._type = info.type
      self._transItems = info.transItems
      self._haveShowNum = self._haveShowNum + 1
      self._info = info
      self:_ShowItem()
      return
    end
    if not info.haveShow then
      info.haveShow = true
    elseif true == info.haveShow then
      table.remove(gainShowList, 1)
      if self._lastAnimDone == false then
        self._itemTid = info.configId
        self._type = info.type
        self._transItems = info.transItems
        self._haveShowNum = self._haveShowNum + 1
        self._info = info
        self:_ShowItem()
      else
        self:Close()
      end
    end
  else
    self:Close()
  end
end

function SummonNewItemView:_CreateShareBtnCom()
  if SteamSdk.Instance:IsSteam() or ApplicationUtils.IsWindowsOrEditor() then
    self.ui.Btn_Share:SetActive(false)
    return
  end
  local showShare = self._type == CommonDefine.SummonItemType.Awaker or self._type == CommonDefine.SummonItemType.Weapon
  if self._animData and self._animData.forbidShare then
    showShare = false
  end
  self.ui.Btn_Share:SetActive(showShare)
  if showShare then
    self._shareCom = self:AddViewComponent(self.ui.Btn_Share, UICompShareBtnCom, System.fn(self, self.ShowSharePanel), "Image_Across")
  end
end

function SummonNewItemView:ShowSharePanel()
  self:SetObjsVisibleInShare(true)
  
  local function afterCall()
    self:SetObjsVisibleInShare(false)
  end
  
  local tid = self._itemTid
  UIManager.Instance:SetTempPanelLayer(Urls.ShareSummonView, self.panelCfg.layer)
  SdkMgr.Instance:GetShare():OpenShareSummonPanel(tid, nil, afterCall, nil)
end

function SummonNewItemView:SetShareBtnShow(bShow)
  if self._shareCom then
    self._shareCom:SetVisible(bShow)
  end
end

function SummonNewItemView:SetObjsVisibleInShare(isInShare)
  self:SetShareBtnShow(not isInShare)
  self.ui.Btn_Skip:SetActive(not isInShare)
end

function SummonNewItemView:Close()
  if self._closeCb then
    self._closeCb()
  end
  self._closeCb = nil
  if SummonNewItemView.closeCb then
    SummonNewItemView.closeCb()
    SummonNewItemView.closeCb = nil
  end
  PopTipsManager.Instance:UpdateWeaponLock(self._itemTid)
  Super.Close(self)
  SummonDataUtils.SetSummonGainShowList({})
  local WorldStageManager = require("Managers.WorldStage.WorldStageManager")
  WorldStageManager.Instance:ReplayBGM()
  EventMgr.Instance.CheckShowRewardEvent:Dispatch()
end

function SummonNewItemView:SetCallback(cb)
  self._closeCb = cb
end

return SummonNewItemView
