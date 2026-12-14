local DiamondChargeItemTid = DT.GetConstant("DiamondChargeItemTid")
local DiamondItemTid = DT.GetConstant("DiamondItemTid")
local AddClipToPlay = AnimatorUtils.AddClipToPlay
local MidJumpBtnPosX = -137
local MidJumpBtnPosY = -304
local JUMPBTNNUM = 8
local _FirstResumonAlerted = false
local SummonPoolType = CommonDefine.SummonPoolType
local ItemType = CommonDefine.ItemType
local UIAnimationController = CS.Z1Client.UIAnimationController
local Vector2 = CS.UnityEngine.Vector2
local TypeImage = typeof(CS.UnityEngine.UI.Image)
local T_ScrollRect = typeof(CS.UnityEngine.UI.ScrollRect)
local IsResourceLoaded = CS.Z1Client.LuaCSharpUtil.IsResourceLoaded
local SummonView, Super = NewClass("SummonView", BaseView)
SummonView.uiResCls = UI_Summon_Panel_MainResource

function SummonView:ctor(poolId, isMainBanner)
  Super.ctor(self)
  self._poolId = poolId
  self._isMainBanner = isMainBanner
  self._poolIntoModelDict = {}
  self._clipsToPlay = ""
  self._showPoolList = nil
  self._wishAwakerPoolCfg = nil
end

function SummonView:OnBuildView()
  self._uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  self._rebrushAnimController = self.ui.UI_Summon_Vx_Refurbish_01:GetComponent(typeof(UIAnimationController))
  self._model = SummonPanelModel.Instance
end

function SummonView:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnSummonPoolIdChanged, self._OnPoolIdChanged, self)
  self:RegisterLocalNotify(NotifyId.OnSummonPoolListChanged, self._OnPoolListChanged, self)
  self:RegisterLocalNotify(NotifyId.OnSummonLeftTimeChanged, self._OnLeftTimeChanged, self)
end

function SummonView:RegisterEvents()
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
  end)
  self:AddButtonClickListener(self.ui.Btn_Prob, System.fn(self, self._OnClickProb))
  self:AddButtonClickListener(self.ui.Btn_Exchange, System.fn(self, self._OnClickExchange))
  self:_BindZ1Button(self.ui.Btn_Awaker_Once, self._OnClickOnceSummon, self._GetOnceBtnType, function()
    return LT.Text("Summon_DrawOnce_Btn")
  end, function()
    return false
  end)
  self:_BindZ1Button(self.ui.Btn_Awaker_Ten, self._OnClickTenSummon, self._GetTenBtnType, function()
    return LT.Text("Summon_DrawTenTimes_Btn")
  end, function()
    return RedPointDataUtils.IsShowPoolCurrencyEnough(self._model:GetCurPoolId())
  end)
  self:_BindZ1Button(self.ui.Btn_Awaker_Daily, self._OnClickDailySummon, self._GetDailyBtnType, function()
    return LT.Text("Summon_DrawOnce_Btn")
  end)
  self:_BindZ1Button(self.ui.Btn_Choose, self._OnClickChoose, function()
    return CommonDefine.BtnType.High
  end, function()
    return LT.Text("SummonSelectAwakeBtnTips")
  end, function()
    return RedPointDataUtils.IsShowPoolCurrencyEnough(self._model:GetCurPoolId())
  end)
  self:_BindZ1Button(self.ui.Btn_Realms, self._OnClickRealms)
  self:_BindZ1Button(self.ui.Btn_Trial, self._OnClickTrial)
  self:_InitPoolListView()
  self:BindEvent(EventMgr.Instance.OnChooseUpAwaker, System.fn(self, self._OnChooseUpAwakerChanged))
  self:BindEvent(EventMgr.Instance.OnSummonPoolClosed, System.fn(self, self._OnSummonPoolClosed))
  self:BindEvent(EventMgr.Instance.OnLuckyBagSummon, System.fn(self, self._OnLuckyBagSummon))
  self:BindEvent(EventMgr.Instance.OnSummonRefresh, System.fn(self, self._OnSummonRefresh))
  self:BindEvent(EventMgr.Instance.OnChooseWishAwaker, System.fn(self, self._OnChooseWishAwaker))
  SummonPanel_CategorySelect.OnBind(self)
  self:BindEvent(EventMgr.Instance.OpenFullScreenPanel, function()
    self:SetActive(self.ui.UI_Summon_Vx_Refurbish_01, false)
  end)
  self:BindEvent(EventMgr.Instance.ClosePanelEvent, function(url)
    if not IsNil(self.ui.uiNode) and url ~= self.url then
      self:_RefreshBindDailySummon()
      self:_RefreshPoolListScrollLock()
    end
  end)
  self:BindEvent(EventMgr.Instance.OpenUIPanel, function()
    if not IsNil(self.ui.uiNode) then
      if self._scrollLockTimer then
        self:StopTimer(self._scrollLockTimer)
      end
      self._scrollLockTimer = self:BindTimer(0.1, 0, nil, function()
        self._scrollLockTimer = nil
        self:_RefreshPoolListScrollLock()
      end)
    end
  end)
end

function SummonView:OnEnterView()
  Super.OnEnterView(self)
  self._model:SetMainBanner(self._isMainBanner)
  self._isPlayingAnim = nil
  self._bgLoadingPath = nil
  self._bgIsLoading = nil
  self._basemapLoadToken = nil
  self._pendingAnimPlay = nil
  self:_InitDefaultPoolId()
  self:_ClearPoolRedHint(self._model:GetPoolTidList())
  self:_RefreshCashPoolItemEnoughFlag(self._model:GetCurPoolId())
  self:_RefreshAll()
  self:PlayAnimation(true, false)
  self:_InitRedDot()
  self:_StartTimer()
  SummonUiUtils.isQuickSummon = false
end

function SummonView:OnExitView()
  Super.OnExitView(self)
  self:_StopTimer()
end

function SummonView:_InitDefaultPoolId()
  local numId = self._poolId
  local isMainBanner = self._isMainBanner
  
  local function GetDefaultPoolTidList(nId)
    if not nId then
      return {}
    end
    local showList = SummonDataUtils.GetShowPoolList()
    for _, showData in ipairs(showList) do
      if table.contains(showData.poolTidList, nId) then
        return showData.poolTidList
      end
    end
    return {}
  end
  
  local function GetDefaultPoolId(nId)
    local defaultPoolId = nId
    local poolList = SummonDataUtils.GetSortedPoolList()
    assert(#poolList > 0, "没有卡池开启")
    if nil == defaultPoolId or not SummonDataUtils.IsSummonPoolOpen(defaultPoolId) then
      defaultPoolId = poolList[1].tid
    end
    if defaultPoolId and not table.findvalue(poolList, defaultPoolId, "tid") then
      local curCfg = SummonDataUtils.GetSummonConfig(defaultPoolId)
      local isFind = false
      for _, poolData in ipairs(poolList) do
        local poolCfg = SummonDataUtils.GetSummonConfig(poolData.tid)
        if curCfg.Type == poolCfg.Type then
          defaultPoolId = poolData.tid
          isFind = true
          break
        end
      end
      if not isFind then
        defaultPoolId = poolList[1].tid
      end
    end
    local groupTids = GetDefaultPoolTidList(defaultPoolId)
    if #groupTids > 1 then
      local lastSelectedGroupPoolTid = SummonDataUtils.GetDefaultPoolTidByGroup(groupTids)
      if not nId or isMainBanner then
        defaultPoolId = lastSelectedGroupPoolTid
      else
        SummonDataUtils.SetLastSelectedGroupPoolTid(groupTids, nId)
      end
    end
    return defaultPoolId
  end
  
  local poolId = GetDefaultPoolId(numId, isMainBanner)
  self._model:SetCurPoolId(poolId)
  self._model:SetPoolTidList(GetDefaultPoolTidList(poolId))
end

function SummonView:_InitPoolListView()
  self._showPoolList = SummonDataUtils.GetShowPoolList()
  self._poolTableView = self:CreateTableview(self.ui.ScrollView_Summon_Toggle, function()
    return #self._showPoolList
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(self.ui.UI_Summon_Item_List)
    local showData = self._showPoolList[index]
    
    local function clickFunc(clickedPoolId)
      self:_ClearPoolRedHint(showData.poolTidList)
      if clickedPoolId == self._model:GetCurPoolId() then
        return
      end
      self._model:SetCurPoolId(clickedPoolId)
      self._model:SetPoolTidList(showData.poolTidList or {})
      self:_RefreshRemainingTimes()
    end
    
    self:AddViewComponentOnce(cell.gameObject, SummonListItem, showData, clickFunc)
    return cell
  end, function(_, _)
    return 200, 80
  end)
  self._poolTableView:ReloadData()
end

function SummonView:_RefreshPoolListView()
  self._showPoolList = SummonDataUtils.GetShowPoolList()
  if self._poolTableView then
    self._poolTableView:ReloadData()
  end
end

function SummonView:_RefreshPoolListScrollLock()
  if IsNil(self.ui.ScrollView_Summon_Toggle) then
    return
  end
  local scrollRect = self.ui.ScrollView_Summon_Toggle:GetComponent(T_ScrollRect)
  if IsNil(scrollRect) then
    return
  end
  scrollRect.enabled = not NewbieGuideManager.Instance:IsInGuidePanel()
end

function SummonView:_StartTimer()
  self._timer = self:BindTimer(1, -1, System.fn(self, self._TimerTick))
end

function SummonView:_StopTimer()
  if self._timer then
    self:StopTimer(self._timer)
    self._timer = nil
  end
end

function SummonView:_TimerTick()
  local curPoolId = self._model:GetCurPoolId()
  local poolData = SummonDataUtils.GetPoolData(curPoolId)
  if nil == poolData then
    self:_RefreshPoolListView()
    self:_ResetPoolSelect()
    return
  end
  if nil ~= poolData.endTime then
    local timeStr = ""
    local leftTime = poolData.endTime - TimeUtils.GetServerTime()
    if leftTime > 0 then
      local d, h, m = math.floor(leftTime / 3600 / 24), math.floor(leftTime / 3600 % 24), math.floor(leftTime % 3600 / 60)
      timeStr = LT.Textf("剩余时间：\n%s", string.format("%02d天%02d时%02d分", d, h, m))
    end
    self._model:SetLeftTimeText(timeStr)
  end
  if nil ~= poolData.summonTimes and poolData.summonTimes > 0 then
    self._model:SetLeftTimeText(LT.Textf("Summon_Times_Left", poolData.summonTimes))
  end
  self:_RefreshRemainingTimes()
  self:_TryAutoSummonForChargedPool()
  self:_RefreshSummonBtnStates()
end

function SummonView:_OnPoolIdChanged(poolId)
  self:_RefreshCashPoolItemEnoughFlag(poolId)
  self:_RefreshAll()
  self:_OnChooseUpAwakerEvent()
  self:PlayAnimation(false, true)
end

function SummonView:_OnPoolListChanged(list)
end

function SummonView:_OnLeftTimeChanged(timeStr)
  self:SetText(self.ui.Text_Time, LT.Text(timeStr))
end

function SummonView:_RefreshAll()
  local curPoolId = self._model:GetCurPoolId()
  local poolCfg = SummonDataUtils.GetSummonConfig(curPoolId)
  local poolData = SummonDataUtils.GetPoolData(curPoolId)
  if not poolCfg or not poolData then
    return
  end
  self:_RefreshShow(poolCfg)
  self:_RefreshDifficultShow(poolCfg.ShowSchool)
  self:_RefreshBeginPool(poolCfg, poolData)
  self:_RefreshOnceSummonBtn()
  self:_RefreshBindCost()
  self:_RefreshBindJumpButton()
  self:_RefreshBindText()
  self:_RefreshBindVisible()
  self:_RefreshBindDailySummon()
  self:_RefreshBindLuckyBag()
  self:_RefreshBindPoolGroup()
  self:_RefreshBindGiftTask()
  self:_RefreshBindMultiAwakerWeapon()
  self:_RefreshBindSpecialChooseUp()
  self:_RefreshBindCurrencyGroup()
  self:_RefreshBindWeaponPreview()
  self:_RefreshBindSummonItemDesc()
  self:_RefreshRemainingTimes()
  self:_RefreshWishAwaker()
  self:_RefreshSummonBtnStates()
  self:_RefreshNewbieGuide(poolCfg)
  self:_InitRedDot()
end

function SummonView:_RefreshShow(poolCfg)
  self.ui.Image_Line_Role1:SetActive(poolCfg.Type ~= SummonPoolType.LimitWeapon)
  self.ui.Image_Line_Cards_1:SetActive(poolCfg.Type == SummonPoolType.LimitWeapon)
  self.ui.Image_Line_Cards_2:SetActive(poolCfg.Type == SummonPoolType.LimitWeapon)
  self:SetImage(self.ui.Image_D_Bg, poolCfg.Image)
  self:SetText(self.ui.Text_Bg_Label, poolCfg.Name)
  self:SetText(self.ui.Text_Bg_Name, poolCfg.Title)
  self:_AjustTextCompSize(poolCfg)
  self:_BindFirstResummon(poolCfg)
  self:_BindTenBtnDesc(poolCfg)
  local desc1 = poolCfg.Desc
  local awakerTid = SummonDataUtils.GetChooseUpSSRAwakerTid(poolCfg.Type, poolCfg.ID)
  if poolCfg.Type == CommonDefine.SummonPoolType.ChooseUp then
    local shoolTid = AwakerCfgUtils.GetCfgField("School", awakerTid)
    local shoolColor = SummonUiUtils.GetSummonColorBySchool(shoolTid)
    desc1 = LT.Textf(desc1, shoolColor)
  end
  if SummonDataUtils.IsCategorySelectPool(poolCfg.ID) then
    desc1 = SummonPanel_CategorySelect.GetCategorySelectDesc(self, poolCfg.ID, desc1)
  elseif SummonDataUtils.IsWishPool(poolCfg.ID) then
    desc1 = self:_GetWishAwakerDesc(poolCfg.ID, desc1)
  end
  self:SetText(self.ui.Text_Desc_1, desc1)
  local hasDesc1 = nil ~= desc1 and "" ~= desc1
  self:SetActive(self.ui.Text_Desc_1, hasDesc1)
  self.ui.Group_School_Intro:SetActive(nil ~= poolCfg.ShowSchool)
  self:SetText(self.ui.Text_Recommend, poolCfg.Name)
  local poolBgImage = SummonDataUtils.GetBgImage(poolCfg.ID) or CommonRes.TransparentImage
  self:_SetBgImageSafe(poolBgImage)
  self:_SetBasemapImageSafe(poolCfg.BaseMap)
  local isCareerSelectPool = table.contains(DT.Constant.SummonCareerSelectList.Data, poolCfg.ID)
  self.ui.Image_Light:SetActive(isCareerSelectPool)
  if isCareerSelectPool then
    local schoolConfig = SummonDataUtils.GetSummonShowSchoolConfig(poolCfg.ID)
    if schoolConfig then
      self:SetImage(self.ui.Image_Realms, schoolConfig.Icon)
      self:SetImage(self.ui.Image_Light, schoolConfig.SummonLightPic)
    end
  end
end

function SummonView:_RefreshDifficultShow(poolSchool)
  if poolSchool then
    local schoolConfig = DT.SchoolConfig[poolSchool]
    if schoolConfig then
      self:SetImage(self.ui.Image_School_Icon, schoolConfig.Icon)
      self:SetText(self.ui.Text_School_Intro, LT.Text(schoolConfig.SchoolFeature))
      local difficulty = schoolConfig.Difficulty or 0
      local starStr = "★"
      local showStarStr = ""
      for _ = 1, difficulty do
        showStarStr = showStarStr .. starStr
      end
      self:SetText(self.ui.Text_Difficult, showStarStr)
    end
  end
end

function SummonView:_RefreshBeginPool(poolCfg, poolData)
  if poolCfg.Type ~= SummonPoolType.Begin then
    if poolData.summonTimes ~= nil and poolData.summonTimes > 0 then
      self._model:SetLeftTimeText(LT.Textf("Summon_Times_Left", poolData.summonTimes))
    elseif nil ~= poolData.endTime then
      local leftTime = 0
      if poolCfg.Type ~= SummonPoolType.NormalWeapon then
        local endTime = poolData.endTime
        leftTime = endTime - TimeUtils.GetServerTime()
      end
      if leftTime > 0 then
        local d, h, m = math.floor(leftTime / 3600 / 24), math.floor(leftTime / 3600 % 24), math.floor(leftTime % 3600 / 60)
        self._model:SetLeftTimeText(LT.Textf("SummonCountdown", string.format("%02d天%02d时%02d分", d, h, m)))
      else
        self._model:SetLeftTimeText("")
      end
    else
      self._model:SetLeftTimeText("")
    end
  else
    self._model:SetLeftTimeText("")
  end
  self:_WishAwakerBeginPoolShow(poolCfg, poolData)
  SummonPanel_CategorySelect.BeginPoolShow(self, nil, poolCfg, poolData)
end

function SummonView:_RefreshBindCost()
  local poolId = self._model:GetCurPoolId()
  if 0 == poolId then
    return
  end
  local poolCfg = SummonDataUtils.GetSummonConfig(poolId)
  local poolData = SummonDataUtils.GetPoolData(poolId)
  if not poolCfg or not poolData then
    return
  end
  local costItemId, costItemNum = SummonDataUtils.GetSummonCostInfo(poolId)
  local isFreeSummon = SummonDataUtils.IsSummonPoolHaveFree(poolId) > 0
  self:SetText(self.ui.Text_Awaker_Once, ItemNumUtils.GetStr(costItemNum))
  if SummonCfgUtils.IsCashDirectPurchasePool(poolId) then
    local noLeftSummonTimes = not SummonDataUtils.IsLeftSummonTimes(self._model:GetCurPoolId())
    if not noLeftSummonTimes and self:_HasCashPoolEnoughItem(self._model:GetCurPoolId()) then
      self.ui.Image_Awaker_Icon:SetActive(false)
      self.ui.Text_Name:SetActive(false)
      self:SetText(self.ui.Text_Awaker_Ten, "")
    else
      self.ui.Text_Name:SetActive(true)
      local _, priceStr = SummonCfgUtils.GetCashDirectPurchaseChargeInfo(poolId)
      self.ui.Image_Awaker_Icon:SetActive(false)
      self:SetText(self.ui.Text_Awaker_Ten, priceStr or "")
    end
  else
    self.ui.Text_Name:SetActive(true)
    local tenTimesPrice = costItemNum * CommonDefine.MultiSummonTimes
    if poolCfg.TenTimesConsumeTicket ~= nil then
      tenTimesPrice = poolCfg.TenTimesConsumeTicket[2]
    end
    self:SetImage(self.ui.Image_Awaker_Icon, ItemDataUtils.GetSmallIcon(costItemId))
    self.ui.Image_Awaker_Icon:SetActive(true)
    if self._model:IsTenSummonDiscount() then
      local colorCode = DT.ColorConfig.UXScore.Light
      tenTimesPrice = string.format("<color=%s>%s</color>", colorCode, ItemNumUtils.GetStr(tenTimesPrice))
      self:SetText(self.ui.Text_Awaker_Ten, tenTimesPrice)
    else
      self:SetText(self.ui.Text_Awaker_Ten, ItemNumUtils.GetStr(tenTimesPrice))
    end
  end
  local isFirstResummon = SummonDataUtils.IsFirstResummon(poolCfg.ID)
  self.ui.Group_Cost_Ten:SetActive(not isFirstResummon and not isFreeSummon)
  self.ui.Text_FreeTen:SetActive(isFirstResummon or isFreeSummon)
  local isCashDirectPurchase = SummonCfgUtils.IsCashDirectPurchasePool(poolId)
  self.ui.Image_Awaker_Icon_2:SetActive(not isCashDirectPurchase)
  if not isCashDirectPurchase then
    local tenCostTid = SummonDataUtils.Get10TimesPrice(poolId)
    if tenCostTid > 0 then
      self:SetImage(self.ui.Image_Awaker_Icon_2, ItemDataUtils.GetSmallIcon(tenCostTid))
    end
  end
  if not SummonCfgUtils.IsCashDirectPurchasePool(poolId) and poolCfg.TenTimesConsumeTicket then
    local oldPrice = CommonDefine.MultiSummonTimes * costItemNum
    local discountedPrice = poolCfg.TenTimesConsumeTicket[2]
    if oldPrice > discountedPrice then
      self:SetText(self.ui.Text_Origin_Price, tostring(oldPrice))
      local discountedOff = math.floor((discountedPrice - oldPrice) / oldPrice * 100)
      self:SetText(self.ui.Text_Price_Off, tostring(discountedOff) .. "%")
    end
  else
    self:SetText(self.ui.Text_Origin_Price, "")
    self:SetText(self.ui.Text_Price_Off, "")
  end
end

function SummonView:_RefreshBindJumpButton()
  local curPoolId = self._model:GetCurPoolId()
  if 0 == curPoolId then
    return
  end
  local summonCfg = self._model:GetPoolCfg()
  if not table.next(summonCfg) then
    return
  end
  for i = 1, JUMPBTNNUM do
    local btnObj = self.ui["UI_Summon_Btn_Jump_" .. i]
    btnObj:SetActive(false)
  end
  local btnPosList = summonCfg.DetailBtnPos
  local btnTidList = summonCfg.DetailItem or {}
  if not (summonCfg and btnPosList) or not btnTidList then
    return
  end
  if self._model:GetChooseItemTid() then
    btnTidList = {
      self._model:GetChooseItemTid()
    }
    btnPosList = {
      {MidJumpBtnPosX, MidJumpBtnPosY}
    }
  end
  local btnNum = #btnTidList
  for i = 1, JUMPBTNNUM do
    local btnObj = self.ui["UI_Summon_Btn_Jump_" .. i]
    btnObj:SetActive(i <= btnNum)
    if i <= btnNum then
      local itemID = btnTidList[i]
      local itemCfg = DT.Item[itemID]
      if itemCfg.Type == ItemType.Weapon then
        self:_InitWeaponJumpBtn(btnObj, itemID, btnPosList, i, summonCfg)
      else
        self:_InitAwakerJumpBtn(btnObj, itemID, btnPosList, i, summonCfg)
      end
    end
  end
end

function SummonView:_InitWeaponJumpBtn(btnObj, itemID, btnPosList, idx, summonCfg)
  SummonUiUtils.RefreshWeaponJumpButtonInfo(self, btnObj, 1 == summonCfg.HideDetailBtn, itemID)
  self:_SetButtonLocation(btnObj, btnPosList[idx][1], btnPosList[idx][2])
end

function SummonView:_InitAwakerJumpBtn(btnObj, itemID, btnPosList, idx, summonCfg)
  local awakerTid = DT.Item[itemID].SpParam[1]
  SummonUiUtils.RefreshAwakerJumpButtonInfo(self, btnObj, 1 == summonCfg.HideDetailBtn, awakerTid)
  self:_SetButtonLocation(btnObj, btnPosList[idx][1], btnPosList[idx][2])
end

function SummonView:_SetButtonLocation(btnObj, x, y)
  local btnRect = btnObj:GetComponent(typeof(CS.UnityEngine.RectTransform))
  if not btnRect then
    return
  end
  btnRect.localPosition = CS.UnityEngine.Vector3(x, y, 0)
end

function SummonView:_RefreshBindText()
  self:SetText(self.ui.Text_Time, LT.Text(self._model:GetLeftTimeText()))
  if self:_IsNormalAwakerPool() then
    self:SetText(self.ui.Text_Hint, LT.Text("Summon_SelectSchool_Tips"))
  elseif self:_IsNormalWeaponPool() then
    self:SetText(self.ui.Text_Hint, LT.Text("Summon_SelectWeapon_Tips"))
  else
    self:SetText(self.ui.Text_Hint, "")
  end
  self:SetText(self.ui.Text_Free, LT.Text("Summon_Free"))
  self:SetText(self.ui.Text_Trial, LT.Text("SummonTrial"))
  if self:_IsNormalAwakerPool() then
    self:SetText(self.ui.Text_Realms, LT.Text("Summon_SelectSchool"))
  elseif self:_IsNormalWeaponPool() then
    self:SetText(self.ui.Text_Realms, LT.Text("Summon_SelectWeapon"))
  else
    self:SetText(self.ui.Text_Realms, "")
  end
  local curPoolId = self._model:GetCurPoolId()
  local poolConfig = SummonDataUtils.GetSummonConfig(curPoolId)
  local rst = ""
  if poolConfig then
    if poolConfig.Type == CommonDefine.SummonPoolType.ChooseUp then
      local awakerTid = SummonDataUtils.GetChooseUpSSRAwakerTid(poolConfig.Type, curPoolId)
      if awakerTid then
        local shoolTid = AwakerCfgUtils.GetCfgField("School", awakerTid)
        local schoolColor = SummonUiUtils.GetSummonColorBySchool(shoolTid)
        rst = LT.Textf(poolConfig.ShortDesc, schoolColor, AwakerDataUtils.GetSchoolName(shoolTid))
      else
        rst = LT.Text("GoldenWeekSummonDesc2")
      end
    elseif poolConfig.ShortDesc then
      local poolData = SummonDataUtils.GetPoolData(curPoolId)
      local leftTimes = poolData.leftSummonSSRNum
      if leftTimes then
        rst = LT.Textf(poolConfig.ShortDesc, leftTimes)
      end
    end
  end
  self:SetText(self.ui.Text_Desc_2, rst)
  self.ui.Text_Desc_2:SetActive("" ~= rst)
end

function SummonView:_RefreshBindVisible()
  self.ui.Btn_Choose:SetActive(self:_IsChooseUpAwakerPool() and not SummonDataUtils.GetChooseUpSSRItemTid(self._model:GetPoolCfg().Type, self._model:GetCurPoolId()))
  self.ui.Btn_Awaker_Ten:SetActive(not SummonDataUtils.NeedSelectBeforeSummon(self._model:GetCurPoolId()) and (not self:_IsChooseUpAwakerPool() or SummonDataUtils.GetChooseUpSSRItemTid(self._model:GetPoolCfg().Type, self._model:GetCurPoolId())))
  local isNormalPool = self:_IsNormalAwakerPool() or self:_IsNormalWeaponPool()
  self.ui.Btn_Realms:SetActive(isNormalPool)
  self.ui.Btn_Trial.transform.anchoredPosition = CS.UnityEngine.Vector2(isNormalPool and 207 or 57, -3.1)
  self.ui.Btn_Trial:SetActive(self:IsAwakerPool())
  local showSelectAwaker = self:_IsNormalAwakerPool() and RedPointDataUtils.GetRedPointState(RedPointDataUtils.RedType.DrawCardChooseCareer)
  local showSelectWeapon = self:_IsNormalWeaponPool() and not SummonDataUtils.GetChooseUpMapByType(CommonDefine.SummonPoolType.NormalWeapon)
  self.ui.Image_Hint:SetActive(showSelectAwaker or showSelectWeapon)
  self.ui.Group_Discount:SetActive(self._model:IsTenSummonDiscount())
  self.ui.UI_Common_Item_Hint:SetActive(false)
end

function SummonView:_RefreshBindDailySummon()
  local curPoolId = self._model:GetCurPoolId()
  local haveDiscountCfg = SummonDataUtils.CheckDiscountSummon(curPoolId)
  local playerStatsType = SummonDataUtils.GetPlayerStatsTypeByPoolId(curPoolId)
  local dailySummonTimes = PlayerDataUtils.GetStatsDataByKeyType(CommonDefine.PlayerStatsKey.daily, playerStatsType)
  local needSelectBeforeSummon = SummonDataUtils.NeedSelectBeforeSummon(curPoolId)
  local needShowDailySummonBtn = haveDiscountCfg and 0 == dailySummonTimes and not needSelectBeforeSummon
  self:SetActive(self.ui.Btn_Awaker_Daily, needShowDailySummonBtn)
  self:SetActive(self.ui.Image_Gradient, needShowDailySummonBtn)
  self:SetActive(self.ui.Text_Additional, needShowDailySummonBtn)
  self:SetActive(self.ui.Text_Additional_Str, needShowDailySummonBtn)
  self:SetActive(self.ui.Image_Additional_Icon, needShowDailySummonBtn)
  self:SetActive(self.ui.UI_Summon_Vx_Refurbish_01, needShowDailySummonBtn)
  if needShowDailySummonBtn and self._rebrushAnimController and not IsNil(self._rebrushAnimController) then
    self._rebrushAnimController:PlayState("UI_Summon_Vx_Refurbish_01")
  end
  local costItemId, _ = SummonDataUtils.GetSummonDiscountCostInfo(curPoolId)
  self:SetImage(self.ui.Image_Btn_Awaker_Daily, costItemId and DT.Item[costItemId] and DT.Item[costItemId].Icon)
  self:SetText(self.ui.Text_Daily, LT.Text("SummonDailyDiscount"))
  self.ui.Text_Daily:SetActive(false)
  local _, costNum = SummonDataUtils.GetSummonDiscountCostInfo(curPoolId)
  self:SetText(self.ui.Text_Awaker_Daily, costNum and LT.Text(ItemNumUtils.GetStr(costNum)) or "")
  local extraInfoParam = DT.GetOriginalConstant("SummonDiscountExtraAward")
  SummonUiUtils.RefreshAdditionalReward(self, self.ui.Text_Additional, self.ui.Image_Additional_Icon, extraInfoParam[1], extraInfoParam[2])
  self:SetText(self.ui.Text_Additional_Str, LT.Text("ExtraGift"))
end

function SummonView:_RefreshNewbieGuide(poolCfg)
  if poolCfg.Type == SummonPoolType.NewbiePool then
    NewbieGuideManager.Instance:RegisterNewbieGo("GuideGo_SummonFiveBtn", self.ui.Btn_Awaker_Ten, Urls.SummonPanel)
  else
    NewbieGuideManager.Instance:UnregisterNewbieGo("GuideGo_SummonFiveBtn")
  end
end

function SummonView:_RefreshBindLuckyBag()
  local curPoolId = self._model:GetCurPoolId()
  local isLuckyBag = SummonDataUtils.IsLuckyBagPool(curPoolId)
  self:SetActive(self.ui.UI_Summon_Panel_LuckyBag, isLuckyBag)
  if isLuckyBag then
    self:AddViewComponentOnce(self.ui.UI_Summon_Panel_LuckyBag, SummonLuckyBag, curPoolId)
  end
end

function SummonView:_RefreshBindPoolGroup()
  self:AddViewComponentOnce(self.ui.UI_Summon_MixPoolGroup, SummonPoolGroupItem)
end

function SummonView:_RefreshBindGiftTask()
  local curPoolId = self._model:GetCurPoolId()
  local skinTaskInfo = ActivityCfgUtils.GetSummonSkinTaskInfo(curPoolId)
  self:AddViewComponentOnce(self.ui.UI_Summon_GiftTask, UICompActivitySkinTaskItem, skinTaskInfo)
end

function SummonView:_RefreshBindMultiAwakerWeapon()
  local curPoolId = self._model:GetCurPoolId()
  local poolType = SummonCfgUtils.GetCfgField("Type", curPoolId)
  local isMultiAwakerWeapon = poolType == CommonDefine.SummonPoolType.MultiAwakerWeapon
  self:SetActive(self.ui.UI_Summon_Panel_AwakerWeapon, isMultiAwakerWeapon)
  if isMultiAwakerWeapon then
    local viewData = {poolId = curPoolId, showNum = 3}
    self:AddViewComponentOnce(self.ui.UI_Summon_Panel_AwakerWeapon, SummonMultiAwakerWeaponComp, viewData)
  end
end

function SummonView:_RefreshBindSpecialChooseUp()
  local curPoolId = self._model:GetCurPoolId()
  if self:IsPoolSpecial(curPoolId) and not self:_NeedShowAwakerWeaponGroup() then
    self:AddViewComponentOnce(self.ui.bg, SummonLuckyBag, curPoolId)
  end
end

function SummonView:_RefreshBindCurrencyGroup()
  local curPoolId = self._model:GetCurPoolId()
  local targetCurrencyList = {DiamondChargeItemTid, DiamondItemTid}
  local costItemTidList = SummonCfgUtils.GetPoolCostItemTidList(curPoolId)
  for _, costItemTid in ipairs(costItemTidList) do
    table.insert(targetCurrencyList, 1, costItemTid)
  end
  self:AddViewComponentOnce(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, targetCurrencyList)
end

function SummonView:_RefreshBindWeaponPreview()
  local poolCfg = self._model:GetPoolCfg()
  if not table.next(poolCfg) then
    return
  end
  local poolShowItemTids = poolCfg.DetailItem or {}
  if self._model:GetChooseItemTid() then
    poolShowItemTids = {
      self._model:GetChooseItemTid()
    }
  end
  local isContainsWeapon = ItemDataUtils.CheckItemTidsContainType(poolShowItemTids, CommonDefine.ItemType.Weapon)
  local isShowSingleWeapon = isContainsWeapon and table.next(poolShowItemTids) and 1 == #poolShowItemTids
  local isShowMultiAwakerWeapon = poolCfg.Type == CommonDefine.SummonPoolType.MultiAwakerWeapon
  local bgVisible = poolCfg.BackgroundImage and not isShowSingleWeapon or isShowMultiAwakerWeapon
  self.ui.bg:SetActive(bgVisible)
  self.ui.bg:GetComponent(TypeImage).enabled = not isShowMultiAwakerWeapon
  if not bgVisible then
    self._bgLoadingPath = nil
    self._bgIsLoading = nil
    self:SetImageSync(self.ui.bg, CommonRes.TransparentImage)
    self:_TryPlayPendingAnim()
  end
  self.ui.Image_Decorate:SetActive(false)
  self.ui.Image_Weapon_Large:SetActive(isShowSingleWeapon)
  if isShowSingleWeapon then
    local showWeaponTid = poolShowItemTids[1]
    local showWeaponCfg = DT.Item[showWeaponTid]
    if not showWeaponCfg then
      return
    end
    local showSchoolId = poolCfg.ShowSchool
    if showSchoolId then
      local schoolCfg = DT.SchoolConfig[showSchoolId]
      local summonWeaponFrame = schoolCfg and schoolCfg.SummonWeaponFrame
      if summonWeaponFrame then
        self:SetImage(self.ui.Image_Decorate, summonWeaponFrame)
        self.ui.Image_Decorate:SetActive(true)
      end
    end
    local weaponSpIcon = showWeaponCfg.SpIcon
    if weaponSpIcon then
      self:AddViewComponentOnce(self.ui.Image_Weapon_Large, UICompAwakerWeaponPrefab, weaponSpIcon, 0.7, function(weaponGO)
        if self.ui and self.ui.Image_Quality then
          local imageQualityCopy = CS.UnityEngine.GameObject.Instantiate(self.ui.Image_Quality, self.ui.Image_Quality.transform.position, self.ui.Image_Quality.transform.rotation, weaponGO.transform)
          imageQualityCopy:SetActive(true)
          imageQualityCopy.transform.localScale = CS.UnityEngine.Vector3(1.47, 1.47, 1.47)
        end
      end)
    end
  end
end

function SummonView:_RefreshBindSummonItemDesc()
  local selectWeaponTid = SummonDataUtils.GetChooseUpMapByType(self._model:GetPoolCfg().Type)
  local weaponTid = selectWeaponTid
  if not weaponTid then
    local poolConfig = SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId())
    if poolConfig then
      local DetailItem = poolConfig.DetailItem or {}
      local onlyOne = 1 == #DetailItem
      if onlyOne then
        weaponTid = DetailItem[1]
      else
        weaponTid = 0
      end
    else
      weaponTid = 0
    end
  end
  local itemCfg = ItemDataUtils.GetItemConfig(weaponTid) or {}
  self.ui.stroyDesc:SetActive(0 ~= weaponTid)
  self.ui.Group_RecAwaker:SetActive(itemCfg.RecommendedAwaker)
  local detailAwakerCfg = itemCfg.SubType == cd.ItemSubType.Awaker and itemCfg.SpParam and AwakerDataUtils.GetAwakerConfig(itemCfg.SpParam[1]) or nil
  self:SetText(self.ui.Text_Stroy, detailAwakerCfg and detailAwakerCfg.Introduction or itemCfg.Desc)
  if itemCfg.RecommendedAwaker then
    self:_SetRecommendAwaker(itemCfg.RecommendedAwaker)
    self.ui.StoryView.transform.sizeDelta = Vector2(426, 180)
  else
    self.ui.StoryView.transform.sizeDelta = Vector2(426, 260)
  end
end

function SummonView:_SetRecommendAwaker(awakerTid)
  self:AddButtonClickListener(self.ui.Btn_RecAwaker_Click, function()
    local awakerBasePanelData = {}
    awakerBasePanelData.jumpPage = CommonDefine.AwakerPage.Detail
    awakerBasePanelData.specialAwakerList = {
      AwakerDataUtils.GetAwakerData(awakerTid)
    }
    UIManager.Instance:Reopen(Urls.AwakerBasePanel, awakerBasePanelData)
  end)
  self:SetImage(self.ui.Icon_RecAwaker, AwakerDataUtils.GetLittleIcon(awakerTid, true))
  local awakerCfg = AwakerDataUtils.GetAwakerConfig(awakerTid)
  self:SetImage(self.ui.Image_RecAwaker_Career, AwakerDataUtils.GetSchoolIcon(awakerCfg.School))
  self:SetImage(self.ui.Image_RecAwaker_Quality, ItemQualityCfgUtils.GetCfgField("ItemQualityColor", awakerCfg.Quality))
end

function SummonView:_OnClickProb()
  local curPoolId = self._model:GetCurPoolId()
  local schoolEn
  local poolType = self._model:GetPoolCfg().Type
  if poolType == cd.SummonPoolType.NormalAwaker or poolType == cd.SummonPoolType.LuckyBag then
    local showSchool = self._model:GetPoolCfg().ShowSchool
    schoolEn = showSchool and DT.SchoolConfig[showSchool].NameEn
  end
  self._model:SetIntroPoolId(curPoolId)
  self._model:SetIntroSchoolEn(schoolEn)
  SummonDataUtils.OpenIntroPanel()
end

function SummonView:_OnClickExchange()
  local shopType = CommonDefine.MainShopTypeTag.AdvanceDC
  MainShopDataUtils.OnOpenShop(shopType, function()
    AudioManager.Instance:PostSoundEvent("SET_STATE_A_INTERFACE_AWAKING")
  end)
end

function SummonView:_OnClickOnceSummon()
  SummonController.Instance:ReqSingleSummon()
end

function SummonView:_OnClickTenSummon()
  local curPoolId = self._model:GetCurPoolId()
  if SummonCfgUtils.IsCashDirectPurchasePool(curPoolId) then
    if not self._model:CheckCanMultiSummon() then
      return
    end
    if SummonDataUtils.TryAutoSummonByItemCount(curPoolId) then
      return
    end
    SummonController.Instance:ReqCashDirectPurchase()
    return
  end
  if SummonDataUtils.IsFirstResummon(curPoolId) and not _FirstResumonAlerted then
    Alert.Show(300001, nil, function()
      _FirstResumonAlerted = true
      SummonController.Instance:ReqMultiSummon(CommonDefine.MultiSummonTimes)
    end)
    return
  end
  SummonController.Instance:ReqMultiSummon(CommonDefine.MultiSummonTimes)
end

function SummonView:_OnClickDailySummon()
  local discountCareer = SummonDataUtils.GetDiscountCareer()
  local curPoolCfg = SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId())
  if curPoolCfg.Type == CommonDefine.SummonPoolType.NormalAwaker and discountCareer ~= curPoolCfg.ShowSchool then
    return
  end
  if self._model:WeaponCntMaxCheck() then
    return
  end
  local poolId = self._model:GetCurPoolId()
  SummonDataUtils.SetSummonGainShowList({})
  local costItemId, costItemNum = SummonDataUtils.GetSummonDiscountCostInfo(poolId)
  local ownedNum = ItemDataUtils.GetItemNum(costItemId)
  if costItemNum > ownedNum then
    Alert.Show(10635, nil, function()
      ChargeController.Instance:OpenChargeView()
    end)
    return
  end
  if ItemDataUtils.IsPayMoneyType(costItemId) then
    Alert.ShowPayMoneyBuyConfirm(costItemNum, function()
      SummonController.Instance:ReqDailySummon(poolId)
    end)
  else
    SummonController.Instance:ReqDailySummon(poolId)
  end
end

function SummonView:_OnClickChoose()
  UIManager.Instance:Reopen(Urls.SummonUpAwakerWeaponPanel, self._model:GetCurPoolId())
end

function SummonView:_OnClickRealms()
  if self:_IsNormalAwakerPool() then
    SummonDataUtils.OpenCareerSelectPanel()
    RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.DrawCardChooseCareer, RedPointDataUtils.RedAttrType.Red)
  elseif self:_IsNormalWeaponPool() then
    local viewData = {
      tids = DropDataUtils.GetDropItemTids(DT.GetConstant("SelectSSRWeaponDropList")),
      confirmFunc = System.fn(self, self.ChangeSelectWeapon),
      selectTid = self._model:GetChooseItemTid()
    }
    PublicUIController.Instance:OnOpenSelectItemBaseView(viewData)
  end
end

function SummonView:_OnClickTrial()
  local isLimitAwaker = table.contains({
    cd.SummonPoolType.LimitAwaker,
    cd.SummonPoolType.TargetedAwakerWeapon
  }, self._model:GetPoolCfg().Type)
  local trialType = isLimitAwaker and cd.TrialType.Limit or cd.TrialType.Normal
  UIManager.Instance:Reopen(Urls.TaskMainView, CommonDefine.TaskPage.AwakerTrial, function()
    UIManager.Instance:Reopen(Urls.MainPanel)
    local panel = UIManager.Instance:GetWindow(Urls.FreeTrialView)
    local awakerTid = self:GetChooseUpTrialAwakerTid()
    panel:SetDefaultStageId(trialType, nil, awakerTid)
  end)
end

function SummonView:ChangeSelectWeapon(tid)
  SummonDataUtils.ReqChooseUpSSR(SummonPoolType.NormalWeapon, tid, function()
    self:_RefreshBindJumpButton()
    self:_RefreshBindVisible()
    self:_RefreshBindWeaponPreview()
    self:_RefreshBindSummonItemDesc()
    self:_AjustTextCompSize(SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId()))
    self:PlayAnimation(false, true)
  end)
end

function SummonView:_GetOnceBtnType()
  if self._model:CheckTargetedPoolNotSelect() then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.High
end

function SummonView:_GetTenBtnType()
  local targetPoolNotSelect = self._model:CheckTargetedPoolNotSelect()
  local noLeftSummonTimes = not SummonDataUtils.IsLeftSummonTimes(self._model:GetCurPoolId())
  if targetPoolNotSelect or noLeftSummonTimes then
    return CommonDefine.BtnType.Unclickable
  end
  if SummonCfgUtils.IsCashDirectPurchasePool(self._model:GetCurPoolId()) and self:_HasCashPoolEnoughItem(self._model:GetCurPoolId()) then
    return CommonDefine.BtnType.Normal
  end
  return CommonDefine.BtnType.High
end

function SummonView:_GetDailyBtnType()
  local curPoolCfg = self._model:GetPoolCfg()
  if not curPoolCfg or self._model:CheckTargetedPoolNotSelect() then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.High
end

function SummonView:_OnChooseUpAwakerChanged()
  self:_OnChooseUpAwakerEvent()
  self:_RefreshBindText()
  self:_RefreshBindVisible()
  self:_RefreshOnceSummonBtn()
  self:_AjustTextCompSize(SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId()))
  self:PlayAnimation(false, true)
end

function SummonView:_OnChooseUpAwakerEvent()
  local curPoolId = self._model:GetCurPoolId()
  local poolConfig = SummonDataUtils.GetSummonConfig(curPoolId)
  if not poolConfig then
    return
  end
  local poolTypeNeedShow = poolConfig.Type ~= CommonDefine.SummonPoolType.ChooseUp or not SummonDataUtils.GetChooseUpSSRItemTid(poolConfig.Type, curPoolId)
  CS.UnityEngine.GameObject.Destroy(self._baseMapObj)
  self._baseMapObj = nil
  if poolConfig.VXPrefab and poolTypeNeedShow then
    local prefab = self:LoadAsset(poolConfig.VXPrefab)
    self._baseMapObj = self:Instantiate(prefab, self.ui.Basemap.transform)
    self:_OnPoolVXFx(self._baseMapObj)
  end
  if not self:_NeedShowAwakerWeaponGroup(poolConfig.Type) then
    self.ui.Group_AwakerWeapon:SetActive(false)
    if self:IsPoolSpecial(curPoolId) then
      self.ui.bg.transform.anchoredPosition = CS.UnityEngine.Vector2(-40, 0)
    else
      self.ui.bg.transform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
    end
    self:_SetBgVisible(true)
  end
  if self:_NeedShowAwakerWeaponGroup(poolConfig.Type) then
    self.ui.Group_AwakerWeapon:SetActive(false)
    if self:IsPoolSpecial(curPoolId) then
      self.ui.bg.transform.anchoredPosition = CS.UnityEngine.Vector2(-40, 0)
    else
      self.ui.bg.transform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
    end
    self:_SetBgVisible(true)
    FrameWaiter.OnNextFrame(function()
      if self:_NeedShowAwakerWeaponGroup(poolConfig.Type) then
        self.ui.Group_AwakerWeapon:SetActive(true)
        if self:IsPoolSpecial(curPoolId) then
          self.ui.bg.transform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
          self:_SetBgVisible(false)
          self:BindTimer(0.1, 0, nil, function()
            if self.ui and not IsNil(self.ui.uiNode) and self:IsPoolSpecial(self._model:GetCurPoolId()) then
              self:_SetBgVisible(false)
            end
          end)
        end
        local portraitAlign = CommonDefine.PortraitAlign.Center
        local awakerTid = self:_GetShowAwakerTid()
        if awakerTid then
          self:AddViewComponentOnce(self.ui.AwakerCon, UICompAwakerPortrait, {
            awakerTid = awakerTid,
            isTestFace = false,
            portraitAlign = portraitAlign
          })
          SummonUiUtils.RefreshAwakerJumpButtonInfo(self, self.ui.UI_Summon_Btn_Jump_Awaker, false, awakerTid)
          local targetWeaponTid = self:_GetShowWeaponTid(awakerTid)
          if targetWeaponTid then
            local weaponSpIcon = ItemDataUtils.GetSpIcon(targetWeaponTid)
            self:AddViewComponentOnce(self.ui.WeaponCon, UICompAwakerWeaponPrefab, weaponSpIcon, 1)
            SummonUiUtils.RefreshWeaponJumpButtonInfo(self, self.ui.UI_Summon_Btn_Jump_Weapon, false, targetWeaponTid)
          end
        end
      end
    end, 2)
  end
end

function SummonView:_OnSummonPoolClosed()
  self:_LuckyBagClosed(self._model:GetCurPoolId())
  self:_RefreshPoolListView()
end

function SummonView:_OnLuckyBagSummon()
  local switched = self:_LuckyBagSummon(self._model:GetCurPoolId())
  if not switched then
    local curPoolId = self._model:GetCurPoolId()
    local isLuckyBagLike = SummonDataUtils.IsLuckyBagPool(curPoolId) or SummonCfgUtils.IsTripleLuckyBagPool(curPoolId)
    local isCurPoolOut = SummonDataUtils.GetPoolData(curPoolId) == nil or SummonDataUtils.CheckPoolIsSummonOut(curPoolId)
    if isLuckyBagLike and isCurPoolOut then
      self:_RefreshPoolListView()
      self:_ResetPoolSelect()
    end
  end
  if self._poolTableView then
    self._poolTableView:ReloadData()
  end
end

function SummonView:_OnSummonRefresh()
  self:_RefreshPoolListView()
end

function SummonView:_OnChooseWishAwaker(summonId, awakerTidList)
  if self._wishAwakerPoolCfg and self._wishAwakerPoolCfg.ID == summonId then
    self:_RefreshWishAwaker()
    self:_RefreshShow(self._wishAwakerPoolCfg)
    self:_RefreshOnceSummonBtn()
    self:_RefreshBindVisible()
    self:_RefreshBindDailySummon()
  end
end

function SummonView:PlayAnimation(isStart, isChange)
  if self._isPlayingAnim then
    return
  end
  if (isStart or isChange) and self._bgIsLoading then
    if not self._pendingAnimPlay then
      self._pendingAnimPlay = {isStart = isStart, isChange = isChange}
    end
    return
  end
  self._clipsToPlay = nil
  if isStart then
    self._clipsToPlay = AddClipToPlay(self._clipsToPlay, "UI_Summon_Panel_Main_Open")
  end
  if isChange then
    self._clipsToPlay = AddClipToPlay(self._clipsToPlay, "UI_Summon_Panel_Main_Change")
    local poolConfig = SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId())
    if self:_NeedShowAwakerWeaponGroup(poolConfig.Type) then
      self._clipsToPlay = AddClipToPlay(self._clipsToPlay, "UI_Summon_Panel_Main_Group_AwakerWeapon_Open")
    end
  end
  if not self._clipsToPlay then
    return
  end
  self._isPlayingAnim = true
  self:BindTimer(0.3, 0, nil, function()
    self._isPlayingAnim = false
  end)
  self._uiAnimController:ClearCompleteCb()
  self._uiAnimController:StopPlayableGraph()
  self._uiAnimController:PlayMultiState(self._clipsToPlay, function()
    self._uiAnimController:LoopPlayState("UI_Summon_Panel_Main_Working")
  end)
end

function SummonView:_OnPoolVXFx(fxGameObj)
  if IsNil(fxGameObj) then
    return
  end
  local uiAnimController = fxGameObj:GetComponent(typeof(UIAnimationController))
  if not uiAnimController then
    return
  end
  local clips = uiAnimController.animationInfoList
  if clips.Count >= 1 then
    uiAnimController:PlayState(clips[0].clip.name, function()
      if clips.Count >= 2 then
        uiAnimController:LoopPlayState(clips[1].clip.name, nil)
      end
    end)
  end
end

function SummonView:_SetBgVisible(bVisible)
  if not self.ui or IsNil(self.ui.uiNode) then
    return
  end
  self.ui.bg:SetActive(bVisible)
  local bgImg = self.ui.bg:GetComponent(TypeImage)
  if bgImg then
    local color = bgImg.color
    color.a = bVisible and 1 or 0
    bgImg.color = color
    if bVisible then
      self:_SetBgImageSafe(SummonDataUtils.GetBgImage(self._model:GetCurPoolId()) or CommonRes.TransparentImage)
    else
      self._bgLoadingPath = nil
      self._bgIsLoading = nil
      self:SetImageSync(self.ui.bg, CommonRes.TransparentImage)
      self:_TryPlayPendingAnim()
    end
  end
end

function SummonView:_SetBgImageSafe(bgPath)
  if not (bgPath and self.ui) or IsNil(self.ui.uiNode) then
    return
  end
  if IsResourceLoaded(bgPath) then
    self._bgLoadingPath = bgPath
    self._bgIsLoading = nil
    self:SetImageSync(self.ui.bg, bgPath)
    self:_TryPlayPendingAnim()
    return
  end
  if self._bgIsLoading and self._bgLoadingPath == bgPath then
    return
  end
  self._bgLoadingPath = bgPath
  self._bgIsLoading = true
  ResLoadMgr.LoadAssetAsync(bgPath, self, function(asset)
    if self._bgLoadingPath ~= bgPath then
      return
    end
    self._bgLoadingPath = nil
    self._bgIsLoading = nil
    if not self.ui or IsNil(self.ui.uiNode) then
      return
    end
    if not asset then
      self:_TryPlayPendingAnim()
      return
    end
    self:SetImageSync(self.ui.bg, bgPath)
    self:_TryPlayPendingAnim()
  end)
end

function SummonView:_TryPlayPendingAnim()
  if not self._pendingAnimPlay or self._bgIsLoading then
    return
  end
  local pending = self._pendingAnimPlay
  self._pendingAnimPlay = nil
  self:PlayAnimation(pending.isStart, pending.isChange)
end

function SummonView:_SetBasemapImageSafe(path)
  if not (path and "" ~= path and self.ui) or IsNil(self.ui.uiNode) then
    return
  end
  if IsResourceLoaded(path) then
    self._basemapLoadToken = path
    self:SetImageSync(self.ui.Basemap, path)
    return
  end
  if self._basemapLoadToken == path then
    return
  end
  self._basemapLoadToken = path
  ResLoadMgr.LoadAssetAsync(path, self, function(asset)
    if self._basemapLoadToken ~= path then
      return
    end
    self._basemapLoadToken = nil
    if not (asset and self.ui) or IsNil(self.ui.uiNode) then
      return
    end
    self:SetImageSync(self.ui.Basemap, path)
  end)
end

function SummonView:_RefreshRemainingTimes()
  if not self.ui or IsNil(self.ui.uiNode) then
    return
  end
  local poolData = SummonDataUtils.GetPoolData(self._model:GetCurPoolId())
  local poolCfg = SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId())
  local poolType = poolCfg.Type
  if nil == poolData or poolType == SummonPoolType.NormalWeapon then
    self.ui.Text_Remainder:SetActive(false)
    self.ui.Image_Remainder:SetActive(false)
    return
  end
  self.ui.Text_Remainder:SetActive(false)
  self.ui.Image_Remainder:SetActive(false)
  if nil ~= poolData and nil ~= poolData.endTime then
    local timeStr = ""
    if poolData and poolData.endTime then
      local leftTime = poolData.endTime - TimeUtils.GetServerTime()
      if leftTime > 0 then
        local d = math.floor(leftTime / 3600 / 24)
        if d > 0 then
          timeStr = TimeUtils.ActivityCountDownFormat(leftTime)
        else
          timeStr = LT.Textf("Summon_Time_Remain2", TimeUtils.format(leftTime, CommonDefine.TimeParseType.hms))
        end
      end
    end
    self.ui.Text_Remainder:SetActive(true)
    self.ui.Image_Remainder:SetActive(true)
    self:SetText(self.ui.Text_Remainder, timeStr)
    self.ui.Image_Time_Icon:SetActive(true)
  end
  if not table.contains({
    cd.SummonPoolType.LuckyBag,
    cd.SummonPoolType.TripleLuckyBag
  }, poolType) then
    self:_RefreshLuckyBagRemainingTimes()
  end
end

function SummonView:_RefreshLuckyBagRemainingTimes()
  local poolData = SummonDataUtils.GetPoolData(self._model:GetCurPoolId())
  if poolData.summonTimes ~= nil and poolData.summonTimes > 0 then
    local timeStr = LT.Textf("Summon_Times_Left", poolData.summonTimes)
    self.ui.Text_Remainder:SetActive(true)
    self.ui.Image_Remainder:SetActive(true)
    self:SetText(self.ui.Text_Remainder, timeStr)
    self.ui.Image_Time_Icon:SetActive(false)
  end
end

function SummonView:_RefreshOnceSummonBtn()
  local poolCfg = SummonCfgUtils.GetCfg(self._model:GetCurPoolId())
  if not poolCfg then
    return
  end
  if SummonCfgUtils.IsCashDirectPurchasePool(poolCfg.ID) then
    self.ui.Btn_Awaker_Once:SetActive(false)
    return
  end
  local btnSummon1Visible = not table.contains(DT.GetOriginalConstant("OnceBtnHideSummonType"), poolCfg.Type)
  if self:_IsChooseUpAwakerPool() and not SummonDataUtils.GetChooseUpSSRItemTid(poolCfg.Type, poolCfg.ID) then
    btnSummon1Visible = false
  end
  local costItemInfo = SummonCfgUtils.GetPoolOneTimesConsumeItemInfo(poolCfg.ID)
  if not costItemInfo then
    btnSummon1Visible = false
  end
  if self:_IsChooseUpAwakerPool() and not SummonDataUtils.GetChooseUpSSRItemTid(poolCfg.Type, poolCfg.ID) then
    btnSummon1Visible = false
  end
  if SummonDataUtils.NeedSelectBeforeSummon(poolCfg.ID) then
    btnSummon1Visible = false
  end
  self.ui.Btn_Awaker_Once:SetActive(btnSummon1Visible)
end

function SummonView:_BindFirstResummon(poolCfg)
  self:SetText(self.ui.Text_FirstResummonTitle, LT.Text("SummonFirstTitle"))
  local isFirstResummon = SummonDataUtils.IsFirstResummon(poolCfg.ID)
  self.ui.Tag_FistLimit:SetActive(isFirstResummon)
  self.ui.Text_Awaker_TenFirst:SetActive(isFirstResummon)
  self:SetText(self.ui.Text_Awaker_TenFirst, ItemNumUtils.GetStr(CommonDefine.MultiSummonTimes))
  self:SetText(self.ui.Text_Awaker_TenFirstLine, "-")
end

function SummonView:_BindTenBtnDesc(poolCfg)
  local poolData = {
    poolCfgID = poolCfg.ID,
    poolType = poolCfg.Type,
    freeFiveTime = SummonDataUtils.IsSummonPoolHaveFree(poolCfg.ID)
  }
  local viewData = self:_GetTenBtnDescViewData(poolData)
  if not viewData then
    self.ui.Text_TenBtn_Desc:SetActive(false)
    return
  end
  self.ui.Text_TenBtn_Desc:SetActive(viewData.isActive)
  self:SetText(self.ui.Text_TenBtn_Desc, viewData.descText)
end

function SummonView:_GetTenBtnDescViewData(poolData)
  local poolTypeViewStrategy = {
    [CommonDefine.SummonPoolType.TripleLuckyBag] = {
      isActive = true,
      descText = LT.Text("TripleSummonReward")
    }
  }
  local strategy = poolTypeViewStrategy[poolData.poolType]
  if strategy then
    return strategy
  end
  local freeFiveTime = poolData.freeFiveTime
  return {
    isActive = freeFiveTime > 0,
    descText = LT.Textf("FiveFreePullsTips", freeFiveTime)
  }
end

function SummonView:_AjustTextCompSize(poolCfg)
  local textWidth = self:_NeedShowAwakerWeaponGroup(poolCfg.Type) and 538.1 or 603.5609
  local textHeight = 242
  local isLuckyBag = SummonDataUtils.IsLuckyBagPool(poolCfg.ID)
  if isLuckyBag then
    textWidth = 505
  end
  if poolCfg.Type == CommonDefine.SummonPoolType.NewbiePool then
    textHeight = 161
  end
  self.ui.Text_Type.transform.sizeDelta = Vector2(textWidth, textHeight)
  self:SetText(self.ui.Text_Type, self:_GetTextBgTypeStr(poolCfg))
end

function SummonView:_GetTextBgTypeStr(poolCfg)
  local probabilityUpDesc = poolCfg.ProbabilityUpDesc
  local showText = ""
  if self:_IsChooseUpAwakerPool() then
    local awakerTid = SummonDataUtils.GetChooseUpSSRAwakerTid(poolCfg.Type, poolCfg.ID)
    if awakerTid then
      local awakerName = AwakerCfgUtils.GetCfgField("Name", awakerTid) or ""
      local awakerSchool = AwakerCfgUtils.GetCfgField("School", awakerTid) or ""
      local weaponTid = AwakerCfgUtils.GetFirstRecommendWeapon(awakerTid)
      local weaponName = ItemDataUtils.GetItemName(weaponTid) or ""
      local showColor = SummonUiUtils.GetSummonColorBySchool(awakerSchool)
      return LT.Textf(probabilityUpDesc, showColor, LT.Text(awakerName), LT.Text(weaponName))
    end
    return LT.Text("GoldenWeekSummonDesc1")
  end
  if probabilityUpDesc then
    showText = LT.Text(probabilityUpDesc)
  end
  if poolCfg.PlaceholderDef then
    local showValGroup = self:_GetProbabilityUpFomatValGroup(poolCfg.PlaceholderDef, SummonDataUtils.GetPoolData(poolCfg.ID))
    showText = LT.Textf(probabilityUpDesc, table.unpack(showValGroup))
  end
  if self._model:GetChooseItemTid() then
    showText = LT.Textf("SummonProbabilityUpDescFormat", LT.Text(ItemDataUtils.GetItemName(self._model:GetChooseItemTid())))
  end
  if SummonDataUtils.IsCategorySelectPool(self._model:GetCurPoolId()) then
    showText = SummonPanel_CategorySelect.GetTypeDesc(self, self._model:GetCurPoolId(), showText)
  elseif SummonDataUtils.IsWishPool(self._model:GetCurPoolId()) then
    showText = self:_GetWishAwakerTypeDesc(self._model:GetCurPoolId(), showText)
  end
  return showText
end

function SummonView:_GetProbabilityUpFomatValGroup(placeholderDef, poolData)
  local rst = {}
  for _, type in pairs(placeholderDef) do
    if type == CommonDefine.ProbabilityUpDescFormatType.LeftTimes then
      table.insert(rst, poolData.leftSummonSSRNum)
    end
  end
  return rst
end

function SummonView:_IsChooseUpAwakerPool()
  return SummonDataUtils.CheckPoolType(self._model:GetCurPoolId(), CommonDefine.SummonPoolType.ChooseUp)
end

function SummonView:_IsNormalAwakerPool(poolTid)
  poolTid = poolTid or self._model:GetCurPoolId()
  return table.contains(SummonDataUtils.GetSelectCareerList(), poolTid)
end

function SummonView:_IsNormalWeaponPool(poolTid)
  poolTid = poolTid or self._model:GetCurPoolId()
  return SummonDataUtils.CheckPoolType(poolTid, CommonDefine.SummonPoolType.NormalWeapon)
end

function SummonView:_NeedShowAwakerWeaponGroup(poolType)
  poolType = poolType or self._model:GetPoolCfg().Type
  local isChooseUpAwakerPool = self:_IsChooseUpAwakerPool() and SummonDataUtils.GetChooseUpSSRItemTid(self._model:GetPoolCfg().Type, self._model:GetCurPoolId())
  local isAwakerWeaponPool = poolType == CommonDefine.SummonPoolType.AwakerWeapon
  local isTargetedAwakerWeaponPool = poolType == CommonDefine.SummonPoolType.TargetedAwakerWeapon
  return isChooseUpAwakerPool or isAwakerWeaponPool or isTargetedAwakerWeaponPool
end

function SummonView:IsAwakerPool(poolTid)
  poolTid = poolTid or self._model:GetCurPoolId()
  local poolCfg = SummonDataUtils.GetSummonConfig(poolTid)
  local type = poolCfg and poolCfg.Type
  return table.contains({
    CommonDefine.SummonPoolType.LimitAwaker,
    CommonDefine.SummonPoolType.NormalAwaker,
    CommonDefine.SummonPoolType.TargetedAwakerWeapon
  }, type)
end

function SummonView:IsPoolSpecial(poolTid)
  local SSRAwakerSpecialShowList = DT.Constant.SSRAwakerSpecialShow.Data or {}
  for _, specialTid in pairs(SSRAwakerSpecialShowList) do
    if specialTid == poolTid and DT.Summon[poolTid].Type == CommonDefine.SummonPoolType.ChooseUp then
      return true
    end
  end
  return false
end

function SummonView:GetChooseUpTrialAwakerTid()
  local poolCfg = SummonDataUtils.GetSummonConfig(self._model:GetCurPoolId())
  local type = poolCfg and poolCfg.Type
  if type == CommonDefine.SummonPoolType.LimitAwaker then
    local itemTid = poolCfg.DetailItem and poolCfg.DetailItem[1]
    return ItemDataUtils.GetAwakerTidByItemTid(itemTid)
  end
  if type == CommonDefine.SummonPoolType.TargetedAwakerWeapon then
    local summonShowInfo = SummonCfgUtils.GetTargetedAwakerWeaponSummonShowInfo(self._model:GetCurPoolId())
    return summonShowInfo and summonShowInfo.awakerTid
  end
end

function SummonView:_GetShowAwakerTid()
  if self._model:GetPoolCfg().Type == CommonDefine.SummonPoolType.AwakerWeapon then
    return SummonCfgUtils.GetShowAwakerTidByCorrectedAwardSSR(self._model:GetCurPoolId())
  elseif self._model:GetPoolCfg().Type == CommonDefine.SummonPoolType.TargetedAwakerWeapon then
    local showInfo = self:_GetPoolShowAwakerWeaponInfo()
    return showInfo and showInfo.awakerTid
  end
  return SummonDataUtils.GetChooseUpSSRAwakerTid(self._model:GetPoolCfg().Type, self._model:GetCurPoolId())
end

function SummonView:_GetShowWeaponTid(awakerTid)
  if self._model:GetPoolCfg().Type == CommonDefine.SummonPoolType.AwakerWeapon then
    return SummonCfgUtils.GetShowWeaponTidByCorrectedAwardSSR(self._model:GetCurPoolId())
  elseif self._model:GetPoolCfg().Type == CommonDefine.SummonPoolType.TargetedAwakerWeapon then
    local showInfo = self:_GetPoolShowAwakerWeaponInfo()
    return showInfo and showInfo.weaponTid
  end
  return AwakerCfgUtils.GetFirstRecommendWeapon(awakerTid)
end

function SummonView:_GetPoolShowAwakerWeaponInfo()
  if self._model:GetPoolCfg().Type == CommonDefine.SummonPoolType.TargetedAwakerWeapon then
    return SummonCfgUtils.GetTargetedAwakerWeaponSummonShowInfo(self._model:GetCurPoolId())
  end
  return nil
end

function SummonView:_RefreshCashPoolItemEnoughFlag(poolId)
  self._cashPoolItemEnoughMap = self._cashPoolItemEnoughMap or {}
  if not poolId or poolId <= 0 then
    return
  end
  if not SummonCfgUtils.IsCashDirectPurchasePool(poolId) then
    return
  end
  local targetCostItemTid, targetCostItemNum = SummonDataUtils.Get10TimesPrice(poolId)
  local ownedNum = ItemDataUtils.GetItemNum(targetCostItemTid)
  self._cashPoolItemEnoughMap[poolId] = ownedNum > 0 and targetCostItemNum <= ownedNum
end

function SummonView:_HasCashPoolEnoughItem(poolId)
  return self._cashPoolItemEnoughMap and self._cashPoolItemEnoughMap[poolId] == true
end

function SummonView:_TryAutoSummonForChargedPool()
  local curPoolId = self._model:GetCurPoolId()
  if not SummonCfgUtils.IsCashDirectPurchasePool(curPoolId) then
    return
  end
  if not self._model:HasChargedPool(curPoolId) then
    return
  end
  if not SummonDataUtils.IsLeftSummonTimes(curPoolId) then
    return
  end
  local result = SummonDataUtils.TryAutoSummonByItemCount(curPoolId)
  if result then
    self._model:SetChargedPool(curPoolId, nil)
  end
end

function SummonView:_LuckyBagClosed(curPoolId)
  if SummonDataUtils.IsLuckyBagPool(curPoolId) then
    self._model:SetPoolTidList({})
  elseif self._showPoolList and self._showPoolList[1] then
    self._model:SetPoolTidList(self._showPoolList[1].poolTidList)
  end
end

function SummonView:_LuckyBagSummon(curPoolId)
  local poolCfg = SummonDataUtils.GetSummonConfig(curPoolId)
  self._showPoolList = SummonDataUtils.GetShowPoolList()
  local showLuckyBag = false
  for i = 1, #self._showPoolList do
    if self._showPoolList[i].poolGroupId and self._showPoolList[i].poolGroupId == poolCfg.PoolGroup and SummonDataUtils.CheckPoolListItemIsShow(self._showPoolList[i].poolTidList) then
      showLuckyBag = true
      break
    end
  end
  if not showLuckyBag then
    return false
  end
  local poolTidList = self._model:GetPoolTidList()
  for i = 1, #poolTidList do
    local poolTid = poolTidList[i]
    local subKey = cd.ClientSubKey.TimeLimitedLuckyBagGroupFirstOpen_ .. poolTid
    if not SummonDataUtils.CheckPoolIsSummonOut(poolTid) then
      ClientDataUtils.SetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, subKey, 0)
      self._model:SetCurPoolId(poolTid)
      self._model:SetPoolTidList(self._model:GetPoolTidList() or {})
      self:_RefreshRemainingTimes()
      return true
    elseif ClientDataUtils.GetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, subKey, 1) then
      ClientDataUtils.SetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, subKey, 0)
    end
  end
  return false
end

function SummonView:_ResetPoolSelect()
  local poolList = SummonDataUtils.GetSortedPoolList()
  if SummonDataUtils.GetSummonPoolNum(poolList) > 0 then
    local targetPoolTid = poolList[1].tid
    self._model:SetCurPoolId(targetPoolTid)
    for _, showPoolData in pairs(self._showPoolList) do
      if table.contains(showPoolData.poolTidList, targetPoolTid) then
        self._model:SetPoolTidList(showPoolData.poolTidList)
      end
    end
  else
    self._model:SetCurPoolId(0)
    self._model:SetPoolTidList({})
  end
end

function SummonView:_RefreshWishAwaker()
  if not self._wishAwakerPoolCfg or self._wishAwakerPoolCfg.Type ~= CommonDefine.SummonPoolType.WishPool then
    if self._wishAwakerComp then
      self:RemoveViewComponentOnce(self.ui.UI_Summon_Panel_SelectLimit, SummonWishAwakerComp)
      self._wishAwakerComp = nil
    end
    if not self._categorySelectComp then
      self:SetActive(self.ui.UI_Summon_Panel_SelectLimit, false)
    end
    return
  end
  if not self._wishAwakerComp then
    self:SetActive(self.ui.UI_Summon_Panel_SelectLimit, true)
    self._wishAwakerComp = self:AddViewComponent(self.ui.UI_Summon_Panel_SelectLimit, SummonWishAwakerComp, self._wishAwakerPoolCfg)
  else
    self._wishAwakerComp._poolCfg = self._wishAwakerPoolCfg
    self._wishAwakerComp:Refresh()
  end
  self._wishAwakerComp:Show()
end

function SummonView:_WishAwakerBeginPoolShow(poolCfg, poolData)
  self._wishAwakerPoolCfg = poolCfg
  self:_RefreshWishAwaker()
end

function SummonView:_GetWishAwakerDesc(poolId, desc1)
  if SummonDataUtils.GetId2SummonData(poolId) ~= nil then
    return desc1
  end
  return LT.Text("SummonType_14SummonDesc2")
end

function SummonView:_GetWishAwakerTypeDesc(poolId, showText)
  if SummonDataUtils.GetId2SummonData(poolId) ~= nil then
    return showText
  end
  local selectNum = SummonDataUtils.GetWishAwakerSelectNum(poolId)
  return LT.Textf("SummonType_14SummonDesc1", selectNum)
end

function SummonView:Close()
  self._closeWithoutAnim = true
  self:_PlayCloseAnim()
  if self._poolGroupItem and not IsNil(self._poolGroupItem.ui.uiNode) then
    self._poolGroupItem.ui.uiNode:SetActive(false)
  end
  UIManager.Instance:ReShowBehindPanel(self)
  self._uiAnimController:ClearCompleteCb()
  self._uiAnimController:StopPlayableGraph()
  self._uiAnimController:PlayState("UI_Summon_Panel_Main_End", function()
    Super.Close(self)
  end)
end

function SummonView:_PlayCloseAnim()
end

function SummonView:_BindZ1Button(btnObj, clickFunc, stateFunc, textFunc, redFunc)
  self:AddButtonClickListener(btnObj, function()
    if clickFunc then
      clickFunc(self)
    end
  end)
  if textFunc then
    self:SetButtonText(btnObj, textFunc())
  end
  self._btnStateFuncs = self._btnStateFuncs or {}
  self._btnRedFuncs = self._btnRedFuncs or {}
  self._btnStateFuncs[btnObj] = stateFunc
  self._btnRedFuncs[btnObj] = redFunc
end

function SummonView:_RefreshSummonBtnStates()
  for btnObj, stateFunc in pairs(self._btnStateFuncs or {}) do
    if stateFunc then
      self:SetButtonState(btnObj, stateFunc(self))
    end
  end
end

function SummonView:_InitRedDot()
  self:AddRedPoint(self.ui.Com_RedDot_Realms, RedDotDefine.DynamicRedDotID.SummonRealmsEntry, {
    poolId = self._model:GetCurPoolId()
  })
  for btnObj, redFunc in pairs(self._btnRedFuncs or {}) do
    if redFunc then
      self:SetButtonRedPoint(btnObj, redFunc)
    end
  end
end

function SummonView:RemovePoolRedData(poolId)
  if SummonDataUtils.CheckDiscountSummon(poolId) then
    local redType = SummonDataUtils.GetRedTypeByPoolId(poolId)
    RedPointDataUtils.ReqRemoveData(redType, RedPointDataUtils.RedAttrType.IsNew)
  end
  RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.SummonUpPoolRed, RedPointDataUtils.RedAttrType.IsNew, poolId)
  if poolId == DT.GetConstant("SchoolSummonInitShow") or table.contains(DT.Constant.SummonCareerSelectList.Data, poolId) then
    for _, val in pairs(DT.Constant.SummonCareerSelectList.Data) do
      RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.SummonUpPoolRed, RedPointDataUtils.RedAttrType.IsNew, val)
    end
    RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.SummonUpPoolRed, RedPointDataUtils.RedAttrType.IsNew, DT.GetConstant("SchoolSummonInitShow"))
  end
end

function SummonView:_ClearPoolRedHint(poolTidList)
  for _, tid in ipairs(poolTidList or {}) do
    self:RemovePoolRedData(tid)
    if SummonDataUtils.IsLuckyBagPool(tid) then
      ClientDataUtils.SetData(cd.ClientDataMainKey.TimeLimitedLuckyBagGroupFirstOpen, cd.ClientSubKey.TimeLimitedLuckyBagGroupFirstOpen_ .. tid, 0)
    end
  end
  self:Notify(NotifyId.OnSummonLuckyBagHintChanged)
end

return SummonView
