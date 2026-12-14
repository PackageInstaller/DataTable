local UIAnimationController = CS.Z1Client.UIAnimationController
local T_UIExport = typeof(CS.FrameWork.UIExport)
local SummonedAwakerView, Super = NewClass("SummonedAwakerView", BaseView)
SummonedAwakerView.uiResCls = UI_Summon_Popup_Total_ShowResource

function SummonedAwakerView:ctor(result, poolId)
  Super.ctor(self)
  self._result = result
  self._poolId = poolId
  UIManager.Instance:CloseByUrl(Urls.SummonResultPanel)
  CameraManager:SetUICameraModel(true)
end

function SummonedAwakerView:OnBuildView()
end

function SummonedAwakerView:RegisterNotifications()
end

function SummonedAwakerView:RegisterEvents()
  local soundID = CommonDefine.SummonSoundID.ShowResult
  if soundID then
    AudioManager.Instance:PostSoundEvent(soundID)
  end
  local showSSRBg = self._result.highestQuality == CommonDefine.CommonQuality.Orange
  self.ui.Image_Enter:SetActive(showSSRBg)
  self.ui.Image_Ordinary:SetActive(not showSSRBg)
  self._closeBtn = self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    SummonUiUtils.isQuickSummon = false
    self:Close()
  end)
  self:_SortAndDisplayItems()
  self:_CreateShareBtnCom()
  self:_BindCurrencyGroup()
  self:_BindSummonAgain()
  self:_BindExtrraItemInfo()
end

function SummonedAwakerView:OnEnterView()
  Super.OnEnterView(self)
end

function SummonedAwakerView:OnExitView()
  CameraManager:SetUICameraModel(false)
  Super.OnExitView(self)
end

function SummonedAwakerView:_SortAndDisplayItems()
  local firstGainMap = {}
  for index, item in ipairs(self._result.itemList) do
    item._orignIndex = index
    if item.firstGain then
      firstGainMap[item.tid] = item.firstGain
    end
  end
  table.sort(self._result.itemList, function(a, b)
    local aCfg = DT.Item[a.tid]
    local bCfg = DT.Item[b.tid]
    local aWeight = CommonDefine.QualitySortValueTable[aCfg.Quality]
    local bWeight = CommonDefine.QualitySortValueTable[bCfg.Quality]
    if aWeight ~= bWeight then
      return aWeight > bWeight
    end
    if firstGainMap[a.tid] ~= firstGainMap[b.tid] then
      return firstGainMap[a.tid]
    end
    if aCfg.BaseSortID ~= bCfg.BaseSortID then
      return aCfg.BaseSortID < bCfg.BaseSortID
    end
    if ItemDataUtils.GetItemType(a.tid) == cd.ItemType.Weapon and ItemDataUtils.GetItemType(b.tid) == cd.ItemType.Weapon then
      local aRef, bRef = a.autoRefineInfo, b.autoRefineInfo
      if aRef and bRef then
        local al, bl = aRef.targetLevel or 0, bRef.targetLevel or 0
        if al ~= bl then
          return al < bl
        end
      elseif aRef or bRef then
        return not aRef
      end
    end
    return a._orignIndex < b._orignIndex
  end)
  do
    local seenWeaponTid = {}
    for _, summonResultItem in ipairs(self._result.itemList) do
      if ItemDataUtils.GetItemType(summonResultItem.tid) == cd.ItemType.Weapon then
        local tid = summonResultItem.tid
        if seenWeaponTid[tid] then
          summonResultItem.displayAutoRefineInfo = summonResultItem.autoRefineInfo or {targetLevel = 1}
        else
          seenWeaponTid[tid] = true
          summonResultItem.displayAutoRefineInfo = nil
        end
      end
    end
  end
  do
    local seenAwakerTid = {}
    for _, summonResultItem in ipairs(self._result.itemList) do
      local cfg = DT.Item[summonResultItem.tid]
      if cfg and (cfg.Type == cd.ItemType.AwakerItem or cfg.Type == CommonDefine.ItemType.Awaker) then
        local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(summonResultItem.tid) or summonResultItem.tid
        if seenAwakerTid[awakerTid] then
          summonResultItem.displayAwakerClip = true
        else
          seenAwakerTid[awakerTid] = true
          summonResultItem.displayAwakerClip = nil
        end
      end
    end
  end
  self._itemList = {}
  for i = 1, 5 do
    local itemData = self._result.itemList[i]
    if itemData then
      local comp = self:AddViewComponent(self.ui["UI_Summon_Item_Total_Show0" .. i], SummonedAwakerItem, itemData, self._result.awakerFragmentCount_2)
      table.insert(self._itemList, comp)
    end
  end
  local fxDelayTime = CommonDefine.SummonFXTime.QualityFXAppearTime
  local fxTimeSpan = CommonDefine.SummonFXTime.QualityFXTimeSpan
  for _, item in ipairs(self._itemList) do
    if item:NeedShowFX() then
      item:ShowFX(fxDelayTime)
      fxDelayTime = fxDelayTime + fxTimeSpan
    end
  end
  local clipDelayTime = fxDelayTime
  if clipDelayTime > CommonDefine.SummonFXTime.QualityFXAppearTime then
    clipDelayTime = clipDelayTime - fxTimeSpan
  else
    clipDelayTime = clipDelayTime - CommonDefine.SummonFXTime.QualityFXAppearTime
  end
  clipDelayTime = clipDelayTime + CommonDefine.SummonFXTime.AwakerClipAppearTime
  local clipTimeSpan = CommonDefine.SummonFXTime.AwakerClipTimeSpan
  for _, item in ipairs(self._itemList) do
    if item:NeedShowClip() then
      item:ShowClip(clipDelayTime)
      clipDelayTime = clipDelayTime + clipTimeSpan
    end
  end
  local animName
  if self._result.highestQuality == CommonDefine.CommonQuality.Purple then
    animName = "UI_Summon_Popup_Total_Show_SR_Open"
  elseif self._result.highestQuality == CommonDefine.CommonQuality.Orange then
    animName = "UI_Summon_Popup_Total_Show_SSR_Open"
  end
  if animName then
    local animController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
    animController:PlayMultiState(animName, System.fn(self, self._AniCallBack), 1, false)
  end
end

function SummonedAwakerView:_BindExtrraItemInfo()
  local itemList = self._result.itemList
  if not itemList then
    self.ui.Item_Side_Tip_1:SetActive(false)
    return
  end
  local extraItemInfoList = {}
  local extraItemTidInfoMap = {}
  local poolCfg = self._poolId and SummonDataUtils.GetSummonConfig(self._poolId) or nil
  if not poolCfg then
    self.ui.Item_Side_Tip_1:SetActive(false)
    return
  end
  if poolCfg.TenTimesBonus and poolCfg.TenTimesBonus[1] then
    extraItemTidInfoMap[poolCfg.TenTimesBonus[1]] = {
      itemTid = poolCfg.TenTimesBonus[1],
      count = 0
    }
    table.insert(extraItemInfoList, extraItemTidInfoMap[poolCfg.TenTimesBonus[1]])
  end
  extraItemTidInfoMap[cd.CurrencyType.SummonGiftMoney] = {
    itemTid = cd.CurrencyType.SummonGiftMoney,
    count = 0
  }
  table.insert(extraItemInfoList, extraItemTidInfoMap[cd.CurrencyType.SummonGiftMoney])
  for _, itemData in ipairs(itemList) do
    local extraItems = itemData.extraItems
    if extraItems and table.next(extraItems) then
      for _, extra in ipairs(extraItems) do
        if extra.changedNum and extraItemTidInfoMap[extra.tid] then
          local extraItemInfo = extraItemTidInfoMap[extra.tid]
          extraItemInfo.count = extraItemInfo.count + extra.changedNum
        end
      end
    end
  end
  local zeroCount = 0
  for i, extraItemInfo in ipairs(extraItemInfoList) do
    if extraItemInfo.count > 0 then
      local gameObj = self.ui["Item_Side_Tip_Extra" .. i - zeroCount]
      gameObj:SetActive(true)
      local extraItemComp = self:AddViewComponent(gameObj, SummonResultExtraItemInfo)
      local itemCfg = DT.Item[extraItemInfo.itemTid]
      extraItemComp:DisplayItem(itemCfg, extraItemInfo.count, "Summon")
    else
      local gameObj = self.ui["Item_Side_Tip_Extra" .. i]
      gameObj:SetActive(false)
      zeroCount = zeroCount + 1
    end
  end
  local totalGameObjCount = 2
  for index = #extraItemInfoList + 1, totalGameObjCount do
    local gameObj = self.ui["Item_Side_Tip_Extra" .. index]
    gameObj:SetActive(false)
  end
end

function SummonedAwakerView:_BindCurrencyGroup()
  local coinList = DT.Constant.SummonPanelCurrencies.Data
  self:AddViewComponent(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, coinList)
end

function SummonedAwakerView:_BindSummonAgain()
  local poolCfg = SummonDataUtils.GetSummonConfig(self._poolId)
  if poolCfg.Type == cd.SummonPoolType.NewbiePool then
    self:_BindFirstResummon()
  else
    self:_BindNormalSummonAgain()
  end
end

function SummonedAwakerView:_BindFirstResummon()
  self.ui.Btn_Awaker_Ten:SetActive(false)
  self.ui.Text_Multi_Tips:SetActive(false)
  self:_RefreshFirstResummonBtns(true)
  self:AddButtonClickListener(self.ui.Btn_Again, function()
    SummonController.Instance:ReqMultiSummon(CommonDefine.MultiSummonTimes, function()
      self:Close()
    end)
  end)
  self:AddButtonClickListener(self.ui.Btn_Confirm, function()
    Alert.Show(300002, nil, function()
      SummonDataUtils.ReqConfirmSummonResult(self._poolId, function(data)
      end)
      ClientDataUtils.SetData(cd.ClientDataMainKey.Client, cd.ClientSubKey.FirstResummon, 1)
      self:_RefreshFirstResummonBtns(true)
      self:CheckShowShare()
    end)
  end)
end

function SummonedAwakerView:_RefreshFirstResummonBtns(playBackAnim)
  local isFirstResummon = SummonDataUtils.IsFirstResummon(self._poolId)
  self.ui.Btn_Again:SetActive(isFirstResummon)
  self.ui.Btn_Confirm:SetActive(isFirstResummon)
  self.ui.UI_Common_Btn_Back3:SetActive(not isFirstResummon)
  if not isFirstResummon and playBackAnim then
    self:_PlayBackBtnExportAnim()
  end
end

function SummonedAwakerView:_PlayBackBtnExportAnim()
  local btnGo = self.ui.UI_Common_Btn_Back3
  if IsNil(btnGo) then
    return
  end
  local uiExportList = btnGo:GetComponentsInChildren(T_UIExport, false)
  for i = 0, uiExportList.Length - 1 do
    local uiExport = uiExportList[i]
    if uiExport and uiExport.animController and uiExport.openAnim then
      uiExport.animController:PlayState(uiExport.openAnim.name)
    end
  end
end

function SummonedAwakerView:_BindNormalSummonAgain()
  self.ui.Btn_Again:SetActive(false)
  self.ui.UI_Common_Btn_Back3:SetActive(true)
  self.ui.Btn_Confirm:SetActive(false)
  self.ui.Text_Multi_Tips:SetActive(true)
  local visible = SummonDataUtils.IsLeftSummonTimes(self._poolId)
  self.ui.Btn_Awaker_Ten:SetActive(visible)
  if visible then
    self:SetButtonInteractable(self.ui.Btn_Awaker_Ten, false)
    local SHOW_RESUMMON_BTN_TIME = DT.GetConstant("SummonCD")
    self._resummonTimer = self:BindTimer(SHOW_RESUMMON_BTN_TIME, 0, nil, function()
      if self.ui and self.ui.Btn_Awaker_Ten then
        self:SetButtonInteractable(self.ui.Btn_Awaker_Ten, true)
      end
    end)
  end
  local costTid, costCount = SummonDataUtils.Get10TimesPrice(self._poolId)
  self:SetImage(self.ui.Image_Awaker_Icon_2, ItemDataUtils.GetSmallIcon(costTid))
  self:SetText(self.ui.Text_Awaker_Ten, ItemNumUtils.GetStr(costCount or 5))
  self:SetText(self.ui.Text_ReSummon, LT.Text("Summon_DrawTenTimes_Btn"))
  local poolCfg = SummonDataUtils.GetSummonConfig(self._poolId)
  local poolData = SummonDataUtils.GetPoolData(self._poolId)
  if poolCfg.Type == CommonDefine.SummonPoolType.OpenServerPool then
    self:SetText(self.ui.Text_Multi_Tips, LT.Textf("Summon_Times_Left", poolData and poolData.summonTimes or 0))
  else
    self:SetText(self.ui.Text_Multi_Tips, "")
  end
  self:AddButtonClickListener(self.ui.Btn_Awaker_Ten, function()
    if not SummonDataUtils.GetPoolData(self._poolId) then
      return
    end
    local noLeftSummonTimes = not SummonDataUtils.IsLeftSummonTimes(self._poolId)
    if noLeftSummonTimes then
      return
    end
    SummonController.Instance:ReqMultiSummon(CommonDefine.MultiSummonTimes, function()
      self:Close()
    end, self._poolId)
  end)
  if SummonDataUtils.IsLeftSummonTimes(self._poolId) then
    self:SetButtonState(self.ui.Btn_Awaker_Ten, CommonDefine.BtnType.High)
  else
    self:SetButtonState(self.ui.Btn_Awaker_Ten, CommonDefine.BtnType.Unclickable)
  end
  self:SetToggle(self.ui.Toggle_ReSummon, SummonUiUtils.isQuickSummon)
  self:AddToggleValueChangeListener(self.ui.Toggle_ReSummon, function(isOn)
    SummonUiUtils.isQuickSummon = isOn
  end)
end

function SummonedAwakerView:_AniCallBack()
  self:CheckShowShare()
  if SummonDataUtils.IsFirstResummon(self._poolId) then
    local guideAvgId = DT.GetConstant("ResummonFreeChancesAvg")
    AvgStoryManager.Instance:PlayStoryOnce(guideAvgId)
  end
end

function SummonedAwakerView:CheckShowShare()
  if self._shareCom then
    local bShow = not SummonDataUtils.IsFirstResummon(self._poolId)
    self._shareCom:SetVisible(bShow)
  end
end

function SummonedAwakerView:SetVisibleAboutShare(bShow)
  self.ui.UI_Common_Btn_Back3:SetActive(bShow)
  self._shareCom:SetVisible(bShow)
  for _, item in ipairs(self._itemList) do
    item:HideText_Label(bShow)
  end
end

function SummonedAwakerView:ShowSharePanel()
  self:SetVisibleAboutShare(false)
  
  local function afterCall()
    self:SetVisibleAboutShare(true)
  end
  
  local tid1, tid2 = self:_SelectShareSummonItems()
  if not tid1 then
    return
  end
  SdkMgr.Instance:GetShare():OpenShareSummonPanel(tid1, tid2, afterCall, self._poolId)
end

function SummonedAwakerView:_SelectShareSummonItems()
  local result = self._result
  if not (result and result.itemList) or 0 == #result.itemList then
    return nil, nil
  end
  local items = result.itemList
  local defaultTid1 = items[1] and items[1].tid or nil
  local defaultTid2 = items[2] and items[2].tid or nil
  local ssrQuality = CommonDefine.CommonQuality.Orange
  local ssrItems = {}
  for idx, item in ipairs(items) do
    local cfg = DT.Item[item.tid]
    if cfg and cfg.Quality == ssrQuality then
      item._shareIndex = idx
      table.insert(ssrItems, item)
    end
  end
  if 5 ~= #items or #ssrItems < 3 then
    return defaultTid1, defaultTid2
  end
  local weeklyRecRoleList = DT.GetOriginalConstant("WeeklyRecCommonRoleList")
  
  local function isRoleItem(cfg)
    return cfg.Type == cd.ItemType.AwakerItem or cfg.Type == CommonDefine.ItemType.Awaker
  end
  
  local function isWeaponItem(cfg)
    return cfg.Type == cd.ItemType.Weapon
  end
  
  local function isNonLimitedRole(roleTid)
    if not weeklyRecRoleList then
      return false
    end
    for _, v in ipairs(weeklyRecRoleList) do
      if v == roleTid then
        return true
      end
    end
    return false
  end
  
  local function isLimitedItem(itemData, cfg)
    if isRoleItem(cfg) then
      local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(itemData.tid)
      return not isNonLimitedRole(awakerTid)
    elseif isWeaponItem(cfg) then
      local recommendTid = cfg.RecommendedAwaker
      if not recommendTid then
        return true
      end
      return not isNonLimitedRole(recommendTid)
    end
    return true
  end
  
  local uniqueTidMap = {}
  local dedupList = {}
  for _, item in ipairs(ssrItems) do
    if not uniqueTidMap[item.tid] then
      uniqueTidMap[item.tid] = true
      table.insert(dedupList, item)
    end
  end
  local candidateList = ssrItems
  if #dedupList >= 2 then
    candidateList = dedupList
  end
  local scoredList = {}
  for _, item in ipairs(candidateList) do
    local cfg = DT.Item[item.tid]
    if cfg then
      local roleFlag = isRoleItem(cfg)
      local limitedFlag = isLimitedItem(item, cfg)
      table.insert(scoredList, {
        item = item,
        isLimited = limitedFlag,
        isRole = roleFlag,
        index = item._shareIndex or 0
      })
    end
  end
  if 0 == #scoredList then
    return defaultTid1, defaultTid2
  end
  table.sort(scoredList, function(a, b)
    if a.isLimited ~= b.isLimited then
      return a.isLimited and not b.isLimited
    end
    if a.isRole ~= b.isRole then
      return a.isRole and not b.isRole
    end
    return a.index < b.index
  end)
  local tid1 = scoredList[1] and scoredList[1].item.tid or defaultTid1
  local tid2 = scoredList[2] and scoredList[2].item.tid or defaultTid2
  return tid1, tid2
end

function SummonedAwakerView:_CreateShareBtnCom()
  if SteamSdk.Instance:IsSteam() or ApplicationUtils.IsWindowsOrEditor() then
    self.ui.Btn_Share:SetActive(false)
    return
  end
  local bShow = false
  local list = DT.GetOriginalConstant("ShareBtnStates")
  for _, summonItem in ipairs(self._result.itemList) do
    local itemCfg = DT.Item[summonItem.tid]
    for _, v in ipairs(list) do
      if v == itemCfg.Quality then
        bShow = true
        break
      end
    end
  end
  if bShow then
    self._shareCom = self:AddViewComponentOnce(self.ui.Btn_Share, UICompShareBtnCom, System.fn(self, self.ShowSharePanel), "Image_Bg")
  else
    self.ui.Btn_Share:SetActive(false)
  end
end

function SummonedAwakerView:OnClickClose()
  local poolCfg = SummonDataUtils.GetSummonConfig(self._poolId)
  if poolCfg.Type == CommonDefine.SummonPoolType.Begin then
    self:_OnBeginPoolClose()
  else
    self:Close()
  end
end

function SummonedAwakerView:_OnBeginPoolClose()
  local leftReSelectTimes = self._result.reSummonTimes or 0
  if leftReSelectTimes >= 0 then
    local function confirmResultFunc()
      SummonDataUtils.ReqConfirmSummonResult(self._poolId, function(data)
        DataCenter.summonData.deletePool = data.deletePool
        
        self:Close()
      end)
    end
    
    Alert.Show(20060, nil, confirmResultFunc, nil)
  end
end

function SummonedAwakerView:Close()
  self._closeBtn:PlayCloseAnim()
  Super.Close(self)
  AudioManager.Instance:PostSoundEvent("SET_STATE_A_INTERFACE_AWAKING")
  PopTipsManager.Instance:SetTutorialLock(false)
end

return SummonedAwakerView
