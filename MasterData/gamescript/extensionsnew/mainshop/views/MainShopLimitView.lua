local Vector2 = CS.UnityEngine.Vector2
local MainShopLimitView, Super = System.NewClass("MainShopLimitView", BaseView)
MainShopLimitView.uiResCls = UI_Recharge_Panel_GiftBagResource

function MainShopLimitView:ctor(giftList, gotoIndex, closeCb)
  Super.ctor(self)
  self.giftList = giftList
  self._showIndex = gotoIndex or 1
  if not self.giftList[self._showIndex] then
    self._showIndex = 1
  end
  self.closeCb = closeCb
  self.taskIdList = {}
  self.dotObjList = {}
  self._itemComps = {}
end

function MainShopLimitView:OnEnterView()
  Super.OnEnterView(self)
  self:CreateGiftTableView()
  self:_RefreshDetail()
  self:_RefreshBtns()
  self:ClearStaleLimitGiftPopUpClientData()
end

function MainShopLimitView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.OnLimitGiftReward, System.fn(self, self.OnLimitGiftReward))
  self:BindEvent(EventMgr.Instance.CloseUIPanel, System.fn(self, self.OnRewardPanelClose))
  self:BindEvent(EventMgr.Instance.OnActivityDataSynced, System.fn(self, self._OnActivityDataSynced))
end

function MainShopLimitView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click_UP, System.fn(self, self.OnClickUp))
  self:AddButtonClickListener(self.ui.Btn_Click_Down, System.fn(self, self.OnClickDown))
end

function MainShopLimitView:OnExitView()
  self:_ClearTimer()
  self:StopConfigLoopVideo()
  if self.closeCb then
    self.closeCb()
  end
  Super.OnExitView(self)
end

function MainShopLimitView:_RefreshDetail()
  self:SetIndex(self._showIndex)
  self:_RefreshDotGroup()
  local isFirstTimeLimitedSale = self.activityCfg.ActivityType == ActivityDefine.ActivityType.FirstTimeLimitedSale
  self:SetActive(self.ui.Time, not isFirstTimeLimitedSale)
  self:SetActive(self.ui.Group_NormalGiftbag, not isFirstTimeLimitedSale)
  self:SetActive(self.ui.Group_SpecialGiftBag, isFirstTimeLimitedSale)
  if isFirstTimeLimitedSale then
    self:_SetFirstTimeLimitedSale()
  else
    self.needReOffset = false
    self.giftTableView:ReloadData()
    self.giftTableView:SetOffset(self:GetFirstRewardOffset(), false)
    self:BindTimer(0.05, 0, nil, function()
      self.giftTableView:SetOffset(self:GetFirstRewardOffset(), false)
    end)
  end
  self:SetText(self.ui.Text_Title, self.activityCfg.ActivityName)
  self:SetText(self.ui.Text_Tip_Awaker, self.activityCfg.ActivityPlot)
  self:SetText(self.ui.Text_Tip_Chapter, self.activityCfg.ActivityPlot)
  self:_BindActivityTimer()
  self:_BindPortraitComp()
  self:SetCanvasGroup(self.ui.Image_Bg_Awaker, self.activityCfg.ShowAwaker ~= nil and 1 or 0)
  self:SetActive(self.ui.Image_Bg_Chapter, self.activityCfg.ShowAwaker == nil)
  if self.activityCfg.ActivityPicture then
    self:SetImage(self.ui.Image_Bg_Chapter, self.activityCfg.ActivityPicture)
  end
  self:_RefreshDotGroup()
end

function MainShopLimitView:_RefreshBtns()
  local showArrow = #self.giftList > 1
  self:SetActive(self.ui.Group_UP, showArrow)
  self:SetActive(self.ui.Group_Down, showArrow)
  local hasLeftReward = false
  for i = 1, self._showIndex - 1 do
    if ActivityDataUtils.IsHaveLimitTimeReward(self.giftList[i].activityTid) then
      hasLeftReward = true
      break
    end
  end
  self:SetActive(self.ui.Image_RedDotLeft, hasLeftReward)
  local hasRightReward = false
  for i = self._showIndex + 1, #self.giftList do
    if ActivityDataUtils.IsHaveLimitTimeReward(self.giftList[i].activityTid) then
      hasRightReward = true
      break
    end
  end
  self:SetActive(self.ui.Image_RedDotRight, hasRightReward)
end

function MainShopLimitView:_RefreshDotGroup()
  if not (self.ui and self.ui.Dark) or not self.ui.Group_Dot then
    return
  end
  local giftNum = 0
  for idx, _ in ipairs(self.giftList) do
    giftNum = giftNum + 1
    local dotObj = self.dotObjList[idx]
    if not dotObj or IsNil(dotObj) then
      dotObj = self:Instantiate(self.ui.Dark, self.ui.Group_Dot.transform)
      self.dotObjList[idx] = dotObj
    end
    dotObj:SetActive(#self.giftList > 1)
    local brightGo = CS.Framework.GameObjectUtil.FindChildByPath(dotObj, "Bright")
    if brightGo then
      brightGo:SetActive(self._showIndex == idx)
    end
  end
  if giftNum < #self.dotObjList then
    for idx = giftNum + 1, #self.dotObjList do
      local dotObj = self.dotObjList[idx]
      if dotObj and not IsNil(dotObj) then
        dotObj:SetActive(false)
      end
    end
  end
end

function MainShopLimitView:OnClickUp()
  if self._showIndex <= 1 then
    self._showIndex = #self.giftList
  else
    self._showIndex = self._showIndex - 1
  end
  self:_RefreshDetail()
  self:_RefreshBtns()
end

function MainShopLimitView:OnClickDown()
  if self._showIndex >= #self.giftList then
    self._showIndex = 1
  else
    self._showIndex = self._showIndex + 1
  end
  self:_RefreshDetail()
  self:_RefreshBtns()
end

function MainShopLimitView:SetIndex(index)
  local activityData = self.giftList[index]
  self.activityData = activityData
  self.activityTid = activityData.activityTid
  self.activityCfg = DT.Activity[self.activityTid]
  self.taskIdList = table.clone(self.activityCfg.ActivityPara1)
end

function MainShopLimitView:OnLimitGiftReward()
  self.needReOffset = true
end

function MainShopLimitView:OnRewardPanelClose(panelUrl)
  if panelUrl == Urls.ShowRewardPanel and self.needReOffset then
    local offset = self.giftTableView:GetOffset()
    local maxOffset = self.giftTableView:GetMaxOffset()
    local delta = self.ui.UI_Recharge_Item_GiftBag.transform.sizeDelta.y
    if delta < math.abs(maxOffset - offset) then
      self.giftTableView:SetOffset(offset + delta, true)
    end
  end
end

function MainShopLimitView:_OnActivityDataSynced(syncData)
  if not self.activityTid or not self.activityCfg then
    return
  end
  if self.activityCfg.ActivityType ~= ActivityDefine.ActivityType.FirstTimeLimitedSale then
    return
  end
  if not syncData or not syncData[self.activityTid] then
    return
  end
  self:_RefreshFirstTimeLimitedSaleState()
end

function MainShopLimitView:_RefreshFirstTimeLimitedSaleState()
  if not self.activityTid or not self.ui then
    return
  end
  local activityData = ActivityDataUtils.GetActivityData(self.activityTid)
  local isNotReceived = activityData and 0 == activityData.base.hideTs
  self:SetActive(self.ui.Btn_BuySpecialGiftBag, isNotReceived)
  self:SetActive(self.ui.Group_GotSpecialGift, not isNotReceived)
end

function MainShopLimitView:ClearStaleLimitGiftPopUpClientData()
  local subTable = ClientDataUtils.GetSubTable(cd.ClientDataMainKey.LimitGiftPopUp)
  if not subTable or next(subTable) == nil then
    return
  end
  local toRemove = {}
  for subKey in pairs(subTable) do
    local actId = tonumber(subKey)
    if actId and not ActivityDataUtils.IsActivityOpen(actId) then
      table.insert(toRemove, subKey)
    end
  end
  if #toRemove > 0 then
    ClientDataUtils.DelSubKeys(cd.ClientDataMainKey.LimitGiftPopUp, toRemove, true)
  end
end

function MainShopLimitView:GetFirstRewardOffset()
  local rewardIndex = 1
  for index, taskId in ipairs(self.taskIdList) do
    if not TaskDataUtils.TaskFinshAndGetedAward(taskId) then
      rewardIndex = index
      break
    end
  end
  local centerIndex = 2
  if 1 == rewardIndex or rewardIndex == centerIndex then
    return 0
  end
  local offset = (rewardIndex - centerIndex) * self.ui.UI_Recharge_Item_GiftBag.transform.sizeDelta.y
  return offset
end

function MainShopLimitView:CreateGiftTableView()
  local baseGameObj = self.ui.UI_Recharge_Item_GiftBag
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self._itemComps = {}
  self.giftTableView = self:CreateTableview(self.ui.ScrollView, function()
    return #self.taskIdList
  end, function(view, idx)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(baseGameObj)
    local gameObj = cell.gameObject
    if self._itemComps[gameObj] then
      self._itemComps[gameObj].binder:teardown()
    end
    local taskId = self.taskIdList[idx]
    local preTaskId = self.taskIdList[idx - 1]
    local nextTaskId = self.taskIdList[idx + 1]
    self._itemComps[gameObj] = self.binder:BindComponent(LimitTimeGiftItem(gameObj, self.activityTid, taskId, preTaskId, nextTaskId))
    return cell
  end, function(view, index)
    return itemW, itemH
  end, function()
    self._itemComps = nil
  end)
end

function MainShopLimitView:_SetFirstTimeLimitedSale()
  local shopItemId = self.activityCfg.ActivityPara1[1]
  local shopItemCfg = DT.Shop[shopItemId]
  assert(shopItemCfg, string.format("shop id %s not found", shopItemId))
  local chargeGroup = shopItemCfg.Price[1]
  local chargeId = ShopDataUtils.GetChargeIdByChargeGroup(chargeGroup, true)
  local chargeCfg = chargeId and ShopDataUtils.GetChargeCfgById(chargeId)
  assert(chargeCfg, string.format("charge id %s not found", chargeId))
  local itemGetMap = chargeCfg.ItemGet
  local itemGetList = {}
  for itemTid, itemCount in pairs(itemGetMap) do
    table.insert(itemGetList, {itemTid = itemTid, itemCount = itemCount})
  end
  table.sort(itemGetList, function(a, b)
    return a.itemTid < b.itemTid
  end)
  self:SetActive(self.ui.UI_Common_Item_WuPin_Type2, false)
  local rewardConTransform = self.ui.RewardCon.transform
  for i = rewardConTransform.childCount - 1, 0, -1 do
    local child = rewardConTransform:GetChild(i)
    if child.gameObject ~= self.ui.UI_Common_Item_WuPin_Type2 then
      self:RemoveViewComponentOnce(child.gameObject, CompPublicIconItemType2)
      CS.UnityEngine.Object.Destroy(child.gameObject)
    end
  end
  for _, itemData in ipairs(itemGetList) do
    local rewardGo = self:Instantiate(self.ui.UI_Common_Item_WuPin_Type2, self.ui.RewardCon.transform)
    rewardGo:SetActive(true)
    self:AddViewComponentOnce(rewardGo, CompPublicIconItemType2, itemData)
  end
  self:SetText(self.ui.Text_C_Desc, self.activityCfg.ActivityPlot)
  self:SetText(self.ui.Text_GiftBagPrice, ShopDataUtils.GetChargePriceStr(chargeId))
  self:AddButtonClickListener(self.ui.Btn_BuySpecialGiftBag, function()
    SdkMgr.Instance:Pay(chargeCfg.PayCode, chargeCfg.ID)
  end)
  self:SetText(self.ui.Text_GotSpecialGift, LT.Text("TextAlreadyReceived"))
  self:_RefreshFirstTimeLimitedSaleState()
end

function MainShopLimitView:_BindActivityTimer()
  if not (self.activityData and self.ui) or not self.ui.Text_Time then
    Logger.Warn("_BindActivityTimer wrong activityData:%s Text_Time:%s", self.activityData, self.ui and self.ui.Text_Time)
    return
  end
  self:_ClearTimer()
  local timeType = ActivityDataUtils.GetTimeType(self.activityData.activityTid)
  if timeType == ActivityDefine.ActivityTimeType.Permanent then
    self:SetText(self.ui.Text_Time, LT.Text("ActivityTimePermanent"))
    return
  end
  local leftTime = ActivityDataUtils.GetLeftTime(self.activityData) or 0
  if leftTime <= 0 then
    if self.activityData.endTime > 0 and self.activityData.endTime < TimeUtils.GetServerTime() then
      self:SetText(self.ui.Text_Time, LT.Text("ActivityTimeExpired"))
    end
    return
  end
  self:SetText(self.ui.Text_Time, TimeUtils.ActivityCountDownFormat(leftTime))
  self:SetText(self.ui.Text_SpecialBagTime, TimeUtils.format(leftTime, CommonDefine.TimeParseType.hms))
  self._activityTimer = self:BindTimer(1, -1, function()
    leftTime = leftTime - 1
    if leftTime <= 0 then
      self:_ClearTimer()
      self:Close()
      return
    end
    self:SetText(self.ui.Text_Time, TimeUtils.ActivityCountDownFormat(leftTime))
    self:SetText(self.ui.Text_SpecialBagTime, TimeUtils.format(leftTime, CommonDefine.TimeParseType.hms))
  end, function()
    self:SetText(self.ui.Text_Time, LT.Text("ActivityTimeExpired"))
    self:SetText(self.ui.Text_SpecialBagTime, LT.Text("ActivityTimeExpired"))
    self:_ClearTimer()
    self:Close()
  end)
end

function MainShopLimitView:_ClearTimer()
  if self._activityTimer then
    TimerManager.Instance:StopTimer(self._activityTimer)
    self._activityTimer = nil
  end
end

function MainShopLimitView:_BindPortraitComp()
  if not (self.activityTid and self.ui) or not self.ui.Image_Awaker then
    return
  end
  local config = ActivityDataUtils.GetConfig(self.activityTid)
  if not config or not config.ShowAwaker then
    return
  end
  local awakerTid = config.ShowAwaker
  if not self.awakerPortraitComp then
    local portraitAlign = CommonDefine.PortraitAlign.Center
    self.awakerPortraitComp = self.binder:BindComponent(AwakerPortraitComp(self.ui.Image_Awaker, awakerTid, nil, nil, portraitAlign))
  else
    self.awakerPortraitComp:ChangeAwakerTid(awakerTid)
  end
end

function MainShopLimitView:Show()
  if self.ui and self.ui.uiNode then
    self.ui.uiNode.transform.anchoredPosition = Vector2.zero
  end
  if self.ui.Text_Title then
    StrUtils.SetPreferedWidthFontSize(self.ui.Text_Title, nil, 800)
  end
  if self.ui.Text_Diary then
    StrUtils.SetPreferedWidthFontSize(self.ui.Text_Diary, nil, 800)
  end
end

function MainShopLimitView:Hide()
  if self.ui and self.ui.uiNode then
    self.ui.uiNode.transform.anchoredPosition = Vector2(9999, 9999)
  end
end

function MainShopLimitView:OnOpenAnim(callback)
  self:TryPlayConfigLoopVideo()
  self:Show()
  if callback then
    callback()
  end
end

function MainShopLimitView:OnCloseAnim(callback)
  self:StopConfigLoopVideo()
  self:Hide()
  if callback then
    callback()
  end
end

function MainShopLimitView:_GetActivityLoopVideoPath()
  local activityDefine = self.activityDefine or ActivityDataUtils.GetActivityCompInfoByTid(self.activityTid)
  return activityDefine and activityDefine.openVideoPath or nil
end

function MainShopLimitView:_GetVideoPlayerNodes()
  if not self.ui or not self.ui.uiNode then
    return nil, nil
  end
  local activityDefine = self.activityDefine or ActivityDataUtils.GetActivityCompInfoByTid(self.activityTid)
  local defaultDefine = ActivityDefine.DefaultCompClsInfo
  local nodeName = activityDefine and activityDefine.videoPlayerNodeName or defaultDefine.videoPlayerNodeName or "VideoPlayer"
  local bakNodeName = activityDefine and activityDefine.videoPlayerBakNodeName or defaultDefine.videoPlayerBakNodeName or "VideoPlayerBak"
  local mediaNode = self.ui[nodeName]
  if not mediaNode then
    return nil, nil
  end
  return mediaNode, self.ui[bakNodeName]
end

function MainShopLimitView:TryPlayConfigLoopVideo()
  local videoPath = self:_GetActivityLoopVideoPath()
  if string.isempty(videoPath) then
    return false
  end
  if self._loopVideoPath == videoPath and self._loopVideoPlayer then
    return true
  end
  local mediaNode, bakMediaNode = self:_GetVideoPlayerNodes()
  if not mediaNode then
    return false
  end
  self:StopConfigLoopVideo()
  self._loopVideoPath = videoPath
  self._loopVideoPlayer = GameVideoPlayer(mediaNode, bakMediaNode)
  self._loopVideoPlayer:SetLooping(true)
  
  function self._loopVideoPlayer.preparedCallback(success)
    if success and self._loopVideoPlayer then
      self._loopVideoPlayer:Play()
    end
  end
  
  self._loopVideoPlayer:OpenMedia(videoPath)
  return true
end

function MainShopLimitView:StopConfigLoopVideo()
  self._loopVideoPath = nil
  if self._loopVideoPlayer then
    self._loopVideoPlayer:Dispose()
    self._loopVideoPlayer = nil
  end
end

return MainShopLimitView
