require("UI.FacilityBarrackPanel.Content.UIChangeSkin.UIBarrackChangeSkinSlot")
require("UI.FacilityBarrackPanel.FacilityBarrackGlobal")
UIBarrackChangeSkinPanel = class("UIBarrackChangeSkinPanel", UIBasePanel)

function UIBarrackChangeSkinPanel:ctor(csPanel)
  self.super.ctor(self, csPanel)
  csPanel.Is3DPanel = true
  csPanel.UsePool = false
end

function UIBarrackChangeSkinPanel:OnInit(root, data, behaviorId)
  self.ui = UIUtils.GetUIBindTable(root)
  self:SetRoot(root)
  self.isOnclickBack = false
  self.ui.arrow = UIUtils.GetUIBindTable(self.ui.mUIContainer_Arrow)
  self.ui.arrow.mainLuaBinding:AddInputButtonBind(CS.GameInput.PrimaryAction.Gamepad_LB, self.ui.arrow.mPs_LeftHint)
  self.ui.arrow.mainLuaBinding:AddInputButtonBind(CS.GameInput.PrimaryAction.Gamepad_RB, self.ui.arrow.mPs_RightHint)
  self.ui.mainLuaBinding:AddInputButtonBindWithCallback(CS.GameInput.PrimaryAction.Gamepad_R3, self.ui.mTrans_VisualPs, function()
    self:OnClickVisual(true)
  end)
  self.mCSPanel.TopResourceBar.UITopResourceBar:AddDefaultGamepadBind()
  CS.UIWeaponGlobal.ReleaseWeaponModel()
  CS.UIBarrackModelManager.Instance:ShowBarrackObjWithLayer(true)
  setactiveCrossPlatform(self.ui.mBtn_BtnBuy.transform.parent, true)
  setactiveCrossPlatform(self.ui.mBtn_BtnGotoGet.transform.parent, true)
  setactiveCrossPlatform(self.ui.mBtn_BtnChange.transform.parent, true)
  setactive(self.ui.mTrans_TextTips_Top.gameObject, true)
  setactive(self.ui.mTrans_TextTips_Bottom.gameObject, false)
  
  function self.ui.mVirtualList.itemProvider()
    return self:slotProvider()
  end
  
  function self.ui.mVirtualList.itemRenderer(index, renderData)
    self:slotRenderer(index, renderData)
  end
  
  self.ui.mVirtualList:SetConstraintCount(1)
  
  function self.onEndDrag(eventData)
    local value = self.ui.mVirtualList.horizontalNormalizedPosition
    if value < 0 then
      value = 0
    elseif 1 < value then
      value = 1
    end
    local index = math.floor(value * self.ui.mVirtualList.content.sizeDelta.x / (self.ui.mLayoutGroup.spacing.x + self.ui.mVirtualList.paddingWidth) + 0.5) + 1
    self:onClickSlot(index)
  end
  
  self.ui.mVirtualList:AddOnEndDrag(self.onEndDrag)
  setactivewithcheck(self.ui.mAnimator_ViewingMode, false)
  self.ui.mCanvasGroup_GrpRight.blocksRaycasts = true
  local id
  self.mShowClothes = nil
  self.mStoreId = nil
  self.isJumpUI = nil
  local isVisual = BarrackHelper.InteractManager:GetVisualState()
  if isVisual then
    BarrackHelper.InteractManager:SetVisualState(false)
  end
  CSCSFacilityBarrackGlobal.CurSkinShowContentType = CSFacilityBarrackGlobal.ShowContentType.UIChrOverview
  if data and behaviorId ~= 0 then
    id = data[0]
    if data.Length > 1 then
      CSFacilityBarrackGlobal.CurSkinShowContentType = data[1]
    end
    if data.Length > 2 then
      self.mShowClothes = data[2]
    end
    if data.Length > 3 then
      self.mStoreId = data[3]
    end
    self.isJumpUI = true
  else
    id = data
  end
  self.gunCmdData = NetCmdTeamData:GetGunByID(id)
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIBpClothes then
    self.slotTable = self:initBpSlot()
    self.curSlotIndex = 1
    self.gunCmdData = NetCmdTeamData:GetLockGunData(id, true)
  elseif CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIClothesPreview then
    self.gunCmdData = NetCmdTeamData:GetLockGunData(id, true)
    self.slotTable = self:initAllSlot()
    self.curSlotIndex = 1
  else
    if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIShopClothes and self.gunCmdData == nil then
      self.gunCmdData = NetCmdTeamData:GetLockGunData(id, true)
    end
    self.slotTable = self:initAllSlot()
    if self.mShowClothes ~= nil then
      self.curSlotIndex = self:getSkinSlotIndex()
    else
      self.curSlotIndex = self:getEquippedSkinSlotIndex()
    end
  end
  if 0 >= self.curSlotIndex then
    self.curSlotIndex = 1
  end
  setactive(self.ui.mTrans_Currency, true)
  self.isClickedHome = false
  
  function self.OnBuyCreditCoin()
    self:UpdatePayTypeButton()
  end
  
  function self.OnCloseCommonReceivePanel()
    local toppanel = UISystem:GetTopPanelUI()
    if toppanel ~= nil and toppanel.UIDefine.UIType == UIDef.UIBarrackChangeSkinPanel and self.ui ~= nil then
      if self.mTempClothesData ~= nil then
        self:playChangeClothesAnim(self.mTempClothesData)
      end
      self:refreshGrpBtn()
      self:refreshGunDesc()
      if CSFacilityBarrackGlobal.CurSkinShowContentType ~= CSFacilityBarrackGlobal.ShowContentType.UIShopClothes then
        self.mTempSlot:PlayUnlockingAnim()
      end
    end
  end
  
  function self.OnBuyGoodsSuccess()
    self:RefreshRecommendGoods()
  end
  
  MessageSys:AddListener(UIEvent.OnCloseCommonReceivePanel, self.OnCloseCommonReceivePanel)
  MessageSys:AddListener(UIEvent.OnBuyCreditCoin, self.OnBuyCreditCoin)
  MessageSys:AddListener(UIEvent.BuySuccess, self.OnBuyGoodsSuccess)
  FacilityBarrackGlobal.HideEffectNum(false)
  setactiveCrossPlatform(self.ui.mTrans_VisualPs, false)
  self:AddBtnClickListener()
end

function UIBarrackChangeSkinPanel:AddBtnClickListener()
  UIUtils.AddBtnClickListener(self.ui.mBtn_BtnBack.gameObject, function()
    self:onClickBack()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_BtnHome.gameObject, function()
    self:onClickHome()
  end)
  UIUtils.AddBtnClickListener(self.ui.arrow.mBtn_PreGun.gameObject, function()
    self:onClickLeftSkinArrow()
  end)
  UIUtils.AddBtnClickListener(self.ui.arrow.mBtn_NextGun.gameObject, function()
    self:onClickRightSkinArrow()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Item.gameObject, function()
    self:onClickItem()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_GrpConsume.gameObject, function()
    self:onClickConsume()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_BtnGotoGet.gameObject, function()
    self:onClickGotoGet()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_BtnChange.gameObject, function()
    self:onClickChangeClothes()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_JumpToBargainActivity.gameObject, function()
    self:onClickGotoGet()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_SkinInfo.gameObject, function()
    local curSlot = self:getCurSlot()
    local clothesData = curSlot:GetClothesData()
    UIManager.OpenUIByParam(UIDef.UIChrSkinDescriptionDialog, CS.UIChrSkinDescriptionDialog.Param(clothesData, CS.UIChrSkinDescriptionDialog.TargetType.Origin))
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Part.gameObject, function()
    local curSlot = self:getCurSlot()
    local clothesData = curSlot:GetClothesData()
    UIManager.OpenUIByParam(UIDef.UIChrSkinDescriptionDialog, CS.UIChrSkinDescriptionDialog.Param(clothesData, CS.UIChrSkinDescriptionDialog.TargetType.RepalceableModel))
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Part_Action.gameObject, function()
    local curSlot = self:getCurSlot()
    local clothesData = curSlot:GetClothesData()
    local uiParams = CS.UIStoreAppearancePartChangePanel.Param(self.gunCmdData, clothesData, BarrackHelper.ModelMgr.curModel, CS.ReplaceableModel.ModelType.Fight)
    uiParams.showRelativeGoods = true
    UIManager.RemoveUI(CS.GF2.UI.enumUIPanel.UIStoreAppearancePartChangePanel)
    UIManager.OpenUIByParam(CS.GF2.UI.enumUIPanel.UIStoreAppearancePartChangePanel, uiParams)
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_BtnBuy.gameObject, function()
    self:onClickBuy()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_ExitVisual_TL.gameObject, function()
    self:OnClickVisual(false)
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_ExitVisual_TR.gameObject, function()
    self:OnClickVisual(false)
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_ExitVisual_BL.gameObject, function()
    self:OnClickVisual(false)
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_ExitVisual_BR.gameObject, function()
    self:OnClickVisual(false)
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Appearance.gameObject, function()
    self:onClickAppearance()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_GrpDorm.gameObject, function()
    self:onClickDorm()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_GrpVideo.gameObject, function()
    self:onClickVideo()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Archives.gameObject, function()
    self:onClickArchives()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Money.gameObject, function()
    self:onClickCostSwitch()
  end)
  UIUtils.AddBtnClickListener(self.ui.mBtn_Cost.gameObject, function()
    self:onClickCostSwitch()
  end)
end

function UIBarrackChangeSkinPanel:OnShowStart()
  local isPlayAnim = CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIShopClothes
  self:refresh(isPlayAnim)
  self:scrollToCurSlotIndex(false)
end

function UIBarrackChangeSkinPanel:OnShowFinish()
  self.isOnclickBack = false
  UISystem.BarrackCharacterCameraCtrl:SetEnterLookAtFinishedCallback(function()
    self:EnterVisual()
    gfdebug("UIBarrackChangeSkinPanel EnterVisual")
  end)
  UISystem.BarrackCharacterCameraCtrl:SetExitLookAtFinishedCallback(function()
    self:ExitVisual()
    gfdebug("UIBarrackChangeSkinPanel ExitVisual")
  end)
  
  function self.updateOrient(message)
    self:UpdateOrient(message)
  end
  
  MessageSys:AddListener(CS.GF2.Message.FacilityBarrackModelEvent.CameraOrient, self.updateOrient)
  BarrackHelper.InteractManager:AddListener()
  
  function self.OnBarrackBtnBackVisual()
    self:OnClickVisual(false)
  end
  
  MessageSys:AddListener(UIEvent.OnBarrackBtnBackVisual, self.OnBarrackBtnBackVisual)
  FacilityBarrackGlobal.SetVisualOnClick(function()
    self:OnClickVisual(true)
  end)
  FacilityBarrackGlobal.HideEffectNum(true)
  setactiveCrossPlatform(self.ui.mTrans_VisualPs, true)
end

function UIBarrackChangeSkinPanel:OnBackFrom()
  FacilityBarrackGlobal:SwitchCameraPos(BarrackCameraStand.Base, false)
  BarrackHelper.InteractManager:AddListener()
  SceneSys:SwitchVisible(EnumSceneType.Barrack)
  self:refreshGrpBtn()
  self:refresh(false)
  self:refreshGunDesc()
  self:refreshSwitchArrow()
  self:refreshSwitchSkinArrow()
end

function UIBarrackChangeSkinPanel:OnHide()
  UISystem.BarrackCharacterCameraCtrl:SetEnterLookAtFinishedCallback(nil)
  UISystem.BarrackCharacterCameraCtrl:SetExitLookAtFinishedCallback(nil)
  if self.updateOrient ~= nil then
    MessageSys:RemoveListener(CS.GF2.Message.FacilityBarrackModelEvent.CameraOrient, self.updateOrient)
    self.updateOrient = nil
  end
  BarrackHelper.InteractManager:RemoveListener()
  MessageSys:RemoveListener(UIEvent.OnBarrackBtnBackVisual, self.OnBarrackBtnBackVisual)
  FacilityBarrackGlobal.SetVisualOnClick(nil)
  FacilityBarrackGlobal.HideEffectNum(false)
  setactiveCrossPlatform(self.ui.mTrans_VisualPs, false)
end

function UIBarrackChangeSkinPanel:OnRecover()
  local gunId = BarrackHelper.ModelMgr.GunStcDataId
end

function UIBarrackChangeSkinPanel:OnClose()
  BarrackHelper.ModelMgr:RevertClothes(self.gunCmdData.id)
  BarrackHelper.ModelMgr:DestroyChangeClothesEffect()
  MessageSys:RemoveListener(UIEvent.OnCloseCommonReceivePanel, self.OnCloseCommonReceivePanel)
  MessageSys:RemoveListener(UIEvent.OnBuyCreditCoin, self.OnBuyCreditCoin)
  MessageSys:RemoveListener(UIEvent.BuySuccess, self.OnBuyGoodsSuccess)
  if self.discountTicket ~= nil then
    self.discountTicket:OnRelease()
    self.ui.mScrollChild_DiscountTicket:RecycleChild(self.discountTicket.uiRoot)
    self.discountTicket = nil
  end
  if self.discountItem ~= nil then
    self.discountItem:OnRelease()
    self.discountItem = nil
    self.ui.mScrollChild_Giftpack:RecycleAllChild()
  end
  if self.recommendItems ~= nil then
    for i, item in ipairs(self.recommendItems) do
      item:OnRelease()
    end
    self.recommendItems = nil
    self.ui.mScrollChild_Gacha:RecycleAllChild()
    self.ui.mScrollChild_ExchangeStore:RecycleAllChild()
  end
  self.gunCmdData = nil
  self.isClickedHome = nil
  self.curSlotIndex = nil
  self.payType = nil
  self:ReleaseCtrlTable(self.slotTable, false)
  self.slotTable = nil
  self.isJumpUI = nil
end

function UIBarrackChangeSkinPanel:OnRelease()
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIClothesPreview then
    SceneSys:SwitchVisible(EnumSceneType.HallScene)
  end
  if CSFacilityBarrackGlobal.CurSkinShowContentType ~= CSFacilityBarrackGlobal.ShowContentType.UIChrOverview then
    BarrackHelper.ModelMgr:RevertClothes()
    gfdebug("[Barrack] \233\157\158\230\149\180\229\164\135\229\174\164\232\191\155\229\133\165\231\154\132\232\175\149\231\169\191  \229\133\179\233\151\173\231\149\140\233\157\162\230\151\182\232\166\129\229\133\168\233\131\168\232\191\152\229\142\159\229\155\158\229\142\187 RevertClothes")
    local isOpen = UISystem:PanelIsOpen(UIDef.UIChrPowerUpPanel)
    if not isOpen then
      CS.UIBarrackModelManager.Instance:ResetGunStcDataId()
      gfdebug("[Barrack] \233\157\158\230\149\180\229\164\135\229\174\164\232\191\155\229\133\165\231\154\132\232\175\149\231\169\191  \229\133\179\233\151\173\231\149\140\233\157\162\230\151\182\232\166\129\229\133\168\233\131\168\232\191\152\229\142\159\229\155\158\229\142\187 ResetGunStcDataId")
    end
  else
    BarrackHelper.ModelMgr:RevertGunModel()
    gfdebug("[Barrack] \230\149\180\229\164\135\229\174\164\232\191\155\229\133\165\231\154\132\232\175\149\231\169\191  \232\191\152\229\142\159\229\136\176\229\189\147\229\137\141\228\186\186\229\189\162\231\154\132\233\187\152\232\174\164\231\154\174\232\130\164")
  end
  self.ui.mVirtualList:RemoveOnEndDrag(self.onEndDrag)
  self.gunCmdData = nil
  self.ui = nil
  self.super.OnRelease(self)
end

function UIBarrackChangeSkinPanel:OnCameraStart()
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIChrOverview then
    return 0.01
  end
  return 0
end

function UIBarrackChangeSkinPanel:OnCameraBack()
  if self.isOnclickBack then
    return 0.01
  else
    return 0
  end
end

function UIBarrackChangeSkinPanel:refresh(needGunClothesAnim)
  self.ui.mVirtualList.numItems = #self.slotTable
  self.ui.mVirtualList:Refresh()
  self:refreshModel(needGunClothesAnim)
  self:refreshGrpBtn()
  self:refreshGunDesc()
  self:refreshSwitchArrow()
  self:refreshSwitchSkinArrow()
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIShopClothes then
    self.ui.mText_Title.text = TableData.GetHintById(260039)
    self:RefreshRecommendGoods()
  elseif CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIClothesPreview then
    self.ui.mText_Title.text = TableData.GetHintById(260039)
    self:UpdateClothesPreview()
  else
    self.ui.mText_Title.text = TableData.GetHintById(230006)
    self:RefreshRecommendGoods()
  end
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIBpClothes then
    self:UpdateBpClothes()
    self.ui.mText_Title.text = TableData.GetHintById(260039)
  end
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
end

function UIBarrackChangeSkinPanel:initAllSlot()
  local tempSlotTable = {}
  local tempTable = CSList2LuaTable(NetCmdGunClothesData:GetGunCostumeReplace(self.gunCmdData.id))
  table.sort(tempTable, function(l, r)
    local skinCountL = NetCmdIllustrationData:GetCountByTypeAndItemId(tonumber(GlobalConfig.ItemType.Costume), l)
    local skinCountR = NetCmdIllustrationData:GetCountByTypeAndItemId(tonumber(GlobalConfig.ItemType.Costume), r)
    local clothesDataL = TableDataBase.listClothesDatas:GetDataById(l)
    local clothesDataR = TableDataBase.listClothesDatas:GetDataById(r)
    if skinCountL ~= skinCountR then
      return skinCountL > skinCountR
    else
      return clothesDataL.order < clothesDataR.order
    end
  end)
  local curBPId = NetCmdBattlePassData:GetCurOrRecentBpId()
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIClothesPreview then
    local d = TableDataBase.listClothesDatas:GetDataById(self.mShowClothes)
    local skinCount = NetCmdIllustrationData:GetCountByTypeAndItemId(tonumber(GlobalConfig.ItemType.Costume), tonumber(self.mShowClothes))
    local isExistStore = false
    if d.unlock_type == 3 then
      local storeId = tonumber(d.unlock_arg)
      local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
      if storeData ~= nil then
        isExistStore = storeData.IsShowTime
      end
    end
    if d.display_config > 0 or d.display_config == 0 and (isExistStore or 0 < skinCount) then
      local bpID
      if d.display_config == 2 then
        bpID = curBPId
      end
      if bpID == nil or bpID >= d.display_arg then
        local slot = UIBarrackChangeSkinSlot.New()
        slot:SetData(self.gunCmdData, d, 1)
        slot:AddBtnClickListener(function(tempIndex)
          self:onClickSlot(tempIndex)
        end)
        table.insert(tempSlotTable, slot)
      end
    end
  else
    local index = 1
    for i, clothesId in ipairs(tempTable) do
      local d = TableDataBase.listClothesDatas:GetDataById(clothesId)
      local skinCount = NetCmdIllustrationData:GetCountByTypeAndItemId(tonumber(GlobalConfig.ItemType.Costume), tonumber(clothesId))
      local isExistStore = false
      if d.unlock_type == 3 or d.unlock_type == 7 then
        local storeId = tonumber(d.unlock_arg)
        local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
        if storeData ~= nil then
          isExistStore = storeData.IsShowTime
        end
      end
      if d.display_config > 0 or d.display_config == 0 and (isExistStore or 0 < skinCount) then
        local bpID
        if d.display_config == 2 then
          bpID = curBPId
        end
        if bpID == nil or bpID >= d.display_arg then
          local slot = UIBarrackChangeSkinSlot.New()
          slot:SetData(self.gunCmdData, d, index)
          slot:AddBtnClickListener(function(tempIndex)
            self:onClickSlot(tempIndex)
          end)
          table.insert(tempSlotTable, slot)
          index = index + 1
        end
      end
    end
  end
  return tempSlotTable
end

function UIBarrackChangeSkinPanel:initBpSlot()
  local tempSlotTable = {}
  if self.mShowClothes == nil then
    return
  end
  local d = TableDataBase.listClothesDatas:GetDataById(self.mShowClothes)
  local skinCount = NetCmdIllustrationData:GetCountByTypeAndItemId(tonumber(GlobalConfig.ItemType.Costume), tonumber(self.mShowClothes))
  local isExistStore = false
  if d.unlock_type == 3 then
    local storeId = tonumber(d.unlock_arg)
    local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
    if storeData ~= nil then
      isExistStore = storeData.IsShowTime
    end
  end
  if d.display_config > 0 or d.display_config == 0 and (isExistStore or 0 < skinCount) then
    local bpID
    if bpID == nil or bpID >= d.display_arg then
      local slot = UIBarrackChangeSkinSlot.New()
      slot:SetData(self.gunCmdData, d, 1)
      table.insert(tempSlotTable, slot)
    end
  end
  return tempSlotTable
end

function UIBarrackChangeSkinPanel:initShopShowSlot()
  local tempSlotTable = {}
  if self.mShowClothes == nil then
    return
  end
  local d = TableDataBase.listClothesDatas:GetDataById(self.mShowClothes)
  local skinCount = NetCmdIllustrationData:GetCountByTypeAndItemId(tonumber(GlobalConfig.ItemType.Costume), tonumber(self.mShowClothes))
  local isExistStore = false
  if d.unlock_type == 3 then
    local storeId = tonumber(d.unlock_arg)
    local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
    if storeData ~= nil then
      isExistStore = storeData.IsShowTime
    end
  end
  if d.display_config > 0 or d.display_config == 0 and (isExistStore or 0 < skinCount) then
    local bpID
    if bpID == nil or bpID >= d.display_arg then
      local slot = UIBarrackChangeSkinSlot.New()
      slot:SetData(self.gunCmdData, d, 1)
      table.insert(tempSlotTable, slot)
    end
  end
  return tempSlotTable
end

function UIBarrackChangeSkinPanel:UpdateBpClothes()
  setactive(self.ui.mTrans_BPToGet, false)
  setactive(self.ui.mTrans_BpLocked.transform, false)
  setactive(self.ui.mTrans_BPHasReceied, false)
  setactive(self.ui.mBtn_Receive.transform.parent, false)
  setactive(self.ui.mTrans_Buy, false)
  setactive(self.ui.mTrans_Switch, false)
  setactiveCrossPlatform(self.ui.mBtn_BtnChange, false)
  setactiveCrossPlatform(self.ui.mBtn_Part_Action, false)
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIBpClothes then
    setactivewithcheck(self.ui.mTrans_Bp, true)
    setactivewithcheck(self.ui.mTrans_Skin, false)
    setactive(self.ui.mTrans_RedText, false)
    setactive(self.ui.mTrans_Currency, false)
    local status = NetCmdBattlePassData.BattlePassStatus
    local isBuyBp = status == CS.ProtoObject.BattlepassType.AdvanceTwo or status == CS.ProtoObject.BattlepassType.AdvanceOne
    local isFullBpLevel = NetCmdBattlePassData.BattlePassLevel == NetCmdBattlePassData.CurSeason.max_level
    setactive(self.ui.mTrans_BPToGet, isBuyBp and not isFullBpLevel)
    setactive(self.ui.mTrans_BpLocked.transform, not isBuyBp)
    local isMaxRewardGet = NetCmdBattlePassData.IsMaxRewardGet
    setactive(self.ui.mTrans_BPHasReceied, isFullBpLevel and isMaxRewardGet)
    setactive(self.ui.mBtn_Receive.transform.parent, isFullBpLevel and not isMaxRewardGet and isBuyBp)
    setactive(self.ui.mBtn_Receive, isFullBpLevel and not isMaxRewardGet and isBuyBp)
    UIUtils.GetButtonListener(self.ui.mBtn_Receive.gameObject).onClick = function()
      NetCmdBattlePassData:SendGetBattlepassReward(NetCmdBattlePassData.BattlePassStatus, NetCmdBattlePassData.CurSeason.MaxLevel, CS.ProtoCsmsg.BpRewardGetType.GetTypeNone, function(ret)
        if ret == ErrorCodeSuc then
          MessageSys:SendMessage(UIEvent.BpGetReward, nil)
          UISystem:OpenCommonReceivePanel()
          self:UpdateBpClothes()
        end
      end)
    end
  end
end

function UIBarrackChangeSkinPanel:UpdateClothesPreview()
  if CSFacilityBarrackGlobal.CurSkinShowContentType ~= CSFacilityBarrackGlobal.ShowContentType.UIClothesPreview then
    return
  end
  setactivewithcheck(self.ui.mTrans_Buy, false)
  setactivewithcheck(self.ui.mTrans_Switch, false)
  setactivewithcheck(self.ui.mTrans_GreenText, false)
  setactivewithcheck(self.ui.mTrans_Have, NetCmdIllustrationData:CheckIndexDetailUnlock(13, self.mShowClothes))
  setactivewithcheck(self.ui.mTrans_RedText, false)
  setactiveCrossPlatform(self.ui.mBtn_BtnGotoGet, false)
  setactiveCrossPlatform(self.ui.mBtn_BtnChange, false)
  setactivewithcheck(self.ui.mBtn_Part_Action, false)
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  self.ui.mText_RedText.text = clothesData.unlock_description.str
end

function UIBarrackChangeSkinPanel:RefreshRecommendGoods()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  local clothesGoodsId = clothesData.unlock_arg
  if self.discountItem ~= nil then
    self.discountItem:OnRelease()
    self.discountItem = nil
    self.ui.mScrollChild_Giftpack:RecycleAllChild()
  end
  self.discountItem = CS.RecommendBannerHelper.GetGoodsRecommend(clothesGoodsId, self.ui.mScrollChild_Giftpack)
  setactive(self.ui.mScrollChild_Giftpack, self.discountItem ~= nil)
  setactive(self.ui.mScrollChild_Gacha, false)
  setactive(self.ui.mScrollChild_ExchangeStore, false)
  if self.recommendItems ~= nil then
    for i, item in ipairs(self.recommendItems) do
      item:OnRelease()
    end
    self.recommendItems = nil
    self.ui.mScrollChild_Gacha:RecycleAllChild()
    self.ui.mScrollChild_ExchangeStore:RecycleAllChild()
  end
  local recommendDatas = CS.RecommendBannerHelper.GetRecommendData(clothesGoodsId, 1)
  for i = 0, recommendDatas.Count - 1 do
    if self.recommendItems == nil then
      self.recommendItems = {}
    end
    local recommendData = recommendDatas[i]
    local item
    if recommendData.label_type == 2 then
      item = CS.UIBtn_StorePanelV2_SkinItem(self.ui.mScrollChild_Gacha:GetChild())
      setactive(self.ui.mScrollChild_Gacha, true)
    elseif recommendData.label_type == 3 then
      item = CS.UIBtn_StorePanelV2_StoreItem(self.ui.mScrollChild_ExchangeStore:GetChild())
      setactive(self.ui.mScrollChild_ExchangeStore, true)
    end
    if item ~= nil then
      item:SetData(recommendData)
      table.insert(self.recommendItems, item)
    end
  end
end

function UIBarrackChangeSkinPanel:SwitchDiscountShow(s)
  self.rmbPriceInfo.hasManualDiscount = s
  self.normalPriceInfo.hasManualDiscount = s
  self:UpdateClothesPriceInfo()
  self:UpdatePayTypeButton()
end

function UIBarrackChangeSkinPanel:UpdateGoodsStateInfo()
  local soldState = self.storeData:GetGoodsSoldState()
  if soldState == CS.GoodsSoldState.DiscountTicket then
    setactivewithcheck(self.ui.mScrollChild_DiscountTicket, true)
    if self.discountTicket == nil then
      self.discountTicket = CS.UIStoreComCouponItem(self.ui.mScrollChild_DiscountTicket:GetChild())
      self.discountTicket:SetSelectStateChangedCallback(function(s)
        self:SwitchDiscountShow(s)
      end)
    end
    self.discountTicket:SetData(self.storeData)
    self.discountTicket:SetSelect(true)
    self.rmbPriceInfo.hasManualDiscount = true
    self.normalPriceInfo.hasManualDiscount = true
  else
    self:SwitchDiscountShow(false)
    setactivewithcheck(self.ui.mScrollChild_DiscountTicket, false)
    if self.discountTicket ~= nil then
      self.discountTicket:SetData(null)
    end
  end
end

function UIBarrackChangeSkinPanel:UpdateClothesPriceInfo()
  self.ui.mText_Cost.text = self.normalPriceInfo.realPriceText
  self.ui.mText_Money.text = self.rmbPriceInfo.realDisplayPriceText
  if self.normalPriceInfo.hasDiscount then
    self.ui.mText_Cost.color = CS.UIStoreGlobal.DiscountPriceColor
  else
    self.ui.mText_Cost.color = ColorUtils.WhiteColor
  end
  if self.rmbPriceInfo.hasDiscount then
    self.ui.mText_Money.color = CS.UIStoreGlobal.DiscountPriceColor
  else
    self.ui.mText_Money.color = ColorUtils.WhiteColor
  end
  setactive(self.ui.mBtn_Money, self.rmbPriceInfo.isValid)
  IconUtils.GetItemIconSpriteAsync(self.normalPriceInfo.priceType, self.ui.mImage_Item)
  setactive(self.ui.mText_BeforeText, false)
  if self.normalPriceInfo.hasDiscount then
    setactive(self.ui.mText_BeforeText, true)
    self.ui.mText_BeforeText.text = self.normalPriceInfo.realPriceText
  end
end

function UIBarrackChangeSkinPanel:UpdatePayTypeButton()
  if self.payType == nil or self.storeData == nil then
    return
  end
  self.ui.mBtn_Money.interactable = self.payType ~= 0
  self.ui.mBtn_Cost.interactable = self.payType == 0
  setactive(self.ui.mTrans_Credit, self.payType ~= 0)
  if self.payType == 0 then
    self.ui.mAnimator_Money:SetTrigger("Disabled")
    self.ui.mAnimator_Cost:SetTrigger("Normal")
    setactive(self.ui.mText_BasePrice, self.rmbPriceInfo.hasDiscount)
    self.ui.mText_Price.text = self.rmbPriceInfo.realDisplayPriceText
    self.ui.mText_BasePrice.text = self.rmbPriceInfo.basePriceText
    self.ui.mText_Price.color = ColorUtils.BlackColor
  else
    self.ui.mAnimator_Money:SetTrigger("Normal")
    self.ui.mAnimator_Cost:SetTrigger("Disabled")
    setactive(self.ui.mText_BasePrice, self.normalPriceInfo.hasDiscount)
    self.ui.mText_Price.text = self.normalPriceInfo.realPriceText
    self.ui.mText_BasePrice.text = self.normalPriceInfo.basePriceText
    if NetCmdItemData:GetItemCount(self.normalPriceInfo.priceType) < self.normalPriceInfo.realPrice then
      self.ui.mText_Price.color = ColorUtils.RedColor
    else
      self.ui.mText_Price.color = ColorUtils.BlackColor
    end
  end
end

function UIBarrackChangeSkinPanel:onClickSlot(slotIndex)
  if not slotIndex then
    return
  end
  if self.curSlotIndex == slotIndex then
    self:scrollToCurSlotIndex(true)
    return
  end
  if slotIndex <= 0 or slotIndex > #self.slotTable then
    return
  end
  local prevSlotIndex = self.curSlotIndex
  self.curSlotIndex = slotIndex
  self:onSwitchedSelectSlotAfter(prevSlotIndex, self.curSlotIndex)
end

function UIBarrackChangeSkinPanel:onSwitchedSelectSlotAfter(prevSlotIndex, curSlotIndex)
  self:refresh(true)
  self:scrollToCurSlotIndex(true)
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  if curSlot:IsUnlock() then
    NetCmdGunClothesData:SetPreviewedRecord(clothesData.id)
  end
end

function UIBarrackChangeSkinPanel:scrollToCurSlotIndex(isSmooth)
  self:scrollTo(self.curSlotIndex, isSmooth)
end

function UIBarrackChangeSkinPanel:scrollTo(index, isSmooth)
  if not index then
    return
  end
  local targetIndex = index - 1
  if targetIndex < 0 then
    targetIndex = 0
  end
  self.ui.mVirtualList:ScrollTo(targetIndex, isSmooth, nil, ScrollAlign.Start)
end

function UIBarrackChangeSkinPanel:getCurSlot()
  return self.slotTable[self.curSlotIndex]
end

function UIBarrackChangeSkinPanel:refreshModel(needGunClothesAnim)
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  FacilityBarrackGlobal.HideEffectNum(false)
  setactiveCrossPlatform(self.ui.mTrans_VisualPs, true)
  BarrackHelper.ModelMgr:ChangeClothes(self.gunCmdData, clothesData.id, function()
    BarrackHelper.ModelMgr.curModel:Show(true)
    FacilityBarrackGlobal.HideEffectNum(true)
    setactiveCrossPlatform(self.ui.mTrans_VisualPs, true)
    if not needGunClothesAnim then
      return
    end
    self:playChangeClothesAnim(clothesData)
    BarrackHelper.ModelMgr:PlayChangeClothesEffect()
  end)
end

function UIBarrackChangeSkinPanel:refreshGrpBtn()
  setactivewithcheck(self.ui.mBtn_Item, false)
  setactivewithcheck(self.ui.mBtn_BtnReceive, false)
  setactivewithcheck(self.ui.mTrans_Buy, false)
  setactivewithcheck(self.ui.mTrans_Switch, false)
  setactiveCrossPlatform(self.ui.mBtn_BtnGotoGet, false)
  setactiveCrossPlatform(self.ui.mBtn_BtnChange, false)
  setactivewithcheck(self.ui.mTrans_RedText, false)
  setactivewithcheck(self.ui.mTrans_GreenText, false)
  setactivewithcheck(self.ui.mTrans_Have, false)
  setactivewithcheck(self.ui.mTrans_Part_Action, false)
  setactivewithcheck(self.ui.mBtn_Part_Action, false)
  setactivewithcheck(self.ui.mTrans_BargainActivityInfo, false)
  setactivewithcheck(self.ui.mScrollChild_DiscountTicket, false)
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  setactivewithcheck(self.ui.mBtn_Appearance.transform.parent, clothesData.clothes_duty.Count > 0)
  setactivewithcheck(self.ui.mBtn_GrpDorm.transform.parent, not curSlot:IsUnlock() and clothesData.clothes_type ~= 1 and 0 < clothesData.can_view)
  setactivewithcheck(self.ui.mBtn_GrpVideo.transform.parent, clothesData.clothes_type ~= 1 and clothesData.rare >= 5)
  setactivewithcheck(self.ui.mBtn_Archives.transform.parent, self.isJumpUI ~= true)
  if NetCmdCostumePartsPlanData:HasCostumeParts(clothesData) then
    setactivewithcheck(self.ui.mTrans_Part_Action, true)
    setactivewithcheck(self.ui.mBtn_Part_Action, true)
    local isUnlock = curSlot:IsUnlock()
    local btnStartText = self.ui.mBtn_Part_Action.transform:Find("Root/GrpText/Text_Name"):GetComponent("Text")
    if isUnlock then
      btnStartText.text = TableData.GetHintById(520007)
    else
      btnStartText.text = TableData.GetHintById(520006)
    end
    setactivewithcheck(self.ui.mBtn_Part_Action.transform:Find("Root/Trans_RedPoint").transform, NetCmdCostumePartsPlanData:CheckSingleClothRedPoint(clothesData.id))
  end
  local isFocusEquipped = curSlot:GetClothesId() == self.gunCmdData.OriginCostume
  if isFocusEquipped then
    setactivewithcheck(self.ui.mTrans_GreenText, true)
    return
  end
  local isUnlock = curSlot:IsUnlock()
  local cmdData = NetCmdTeamData:GetGunByID(self.gunCmdData.id)
  if isUnlock then
    setactiveCrossPlatform(self.ui.mBtn_BtnChange, cmdData ~= nil)
    setactivewithcheck(self.ui.mTrans_Have, cmdData == nil)
  else
    self:ShowLockState(CS.ClothesUnlockDisplay.GetUnlockDisplayType(clothesData), clothesData)
  end
end

function UIBarrackChangeSkinPanel:ShowLockState(unlock_type, clothesData)
  local cmdData = NetCmdTeamData:GetGunByID(self.gunCmdData.id)
  if unlock_type == CS.ClothesUnlockDisplayType.DefaultUnlock then
    setactiveCrossPlatform(self.ui.mBtn_BtnChange, cmdData ~= nil)
    setactivewithcheck(self.ui.mTrans_Have, cmdData == nil)
  elseif unlock_type == CS.ClothesUnlockDisplayType.UnlockTips then
    self.ui.mText_RedText.text = clothesData.unlock_description.str
    setactivewithcheck(self.ui.mTrans_RedText, true)
  elseif unlock_type == CS.ClothesUnlockDisplayType.Purchase then
    local storeId = tonumber(clothesData.unlock_arg)
    self.storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
    if self.storeData == nil then
      return
    end
    self.rmbPriceInfo = self.storeData:GetMoneyPriceInfo()
    self.normalPriceInfo = self.storeData:GetNormalPriceInfo()
    self:UpdateGoodsStateInfo()
    self:UpdateClothesPriceInfo()
    if self.rmbPriceInfo.isValid then
      self.payType = self.payType or 0
    else
      self.payType = self.payType or self.storeData.price_type
    end
    self:UpdatePayTypeButton()
    setactivewithcheck(self.ui.mBtn_Item, true)
    setactivewithcheck(self.ui.mTrans_Buy, true)
    setactivewithcheck(self.ui.mTrans_Switch, true)
  elseif unlock_type == CS.ClothesUnlockDisplayType.JumpTo then
    setactiveCrossPlatform(self.ui.mBtn_BtnGotoGet, true)
  elseif unlock_type == CS.ClothesUnlockDisplayType.DefaultUnlock then
    self.ui.mText_RedText.text = clothesData.unlock_description.str
    setactivewithcheck(self.ui.mTrans_RedText, true)
  elseif unlock_type == CS.ClothesUnlockDisplayType.SkinBargainActivity then
    local storeId = tonumber(clothesData.unlock_arg)
    self.storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
    if not self.storeData then
      self:ShowLockState(2, clothesData)
    else
      local currentTime = CS.CGameTime.Instance:GetTimestamp()
      local goodConfig = CS.GF2.Data.TableDataBase.listStoreGoodDatas:GetDataById(storeId)
      if currentTime < goodConfig.jump_time or currentTime > goodConfig.jump_close_time then
        self:ShowLockState(3, clothesData)
      else
        local goodsId = clothesData.unlock_arg
        local realPrice = NetCmdOperationActivity_SkinBargainData:GetGoodsRealPrice(goodsId)
        local originPrice = NetCmdOperationActivity_SkinBargainData:GetGoodsOriginPrice(goodsId)
        setactivewithcheck(self.ui.mTrans_BargainActivityInfo, true)
        self.ui.mText_BargainPrice.text = FormatNum(realPrice)
        if realPrice < originPrice then
          self.ui.mText_BargainOriginPrice.text = FormatNum(originPrice)
          setactivewithcheck(self.ui.mText_BargainOriginPrice, true)
        else
          setactivewithcheck(self.ui.mText_BargainOriginPrice, false)
        end
      end
    end
  end
end

function UIBarrackChangeSkinPanel:refreshGunDesc()
  if not self.gunCmdData then
    return
  end
  local curSlot = self:getCurSlot()
  if not curSlot then
    return
  end
  local clothesData = curSlot:GetClothesData()
  if not clothesData then
    return
  end
  self.ui.mText_ChrName.text = self.gunCmdData.gunData.name.str
  self.ui.mText_SkinName.text = clothesData.name.str
  self.ui.mImage_QualityLine.color = TableData.GetGlobalGun_Quality_Color2(clothesData.rare)
  self.ui.mText_SkinDesc.text = clothesData.description.str
  setactive(self.ui.mTrans_Several, clothesData.clothes_type == 1)
  setactive(self.ui.mTrans_All, clothesData.clothes_type == 2)
  setactive(self.ui.mTrans_Part, clothesData.IsReplaceParts == 1)
  setactive(self.ui.mTrans_Part, NetCmdCostumePartsPlanData:HasCostumeParts(clothesData))
end

function UIBarrackChangeSkinPanel:playChangeClothesAnim(clothesData)
  local gunGlobalConfigData = TableDataBase.listGunGlobalConfigDatas:GetDataById(clothesData.model_id)
  local barrackFormationData
  if self.gunCmdData:IsPrivateWeapon() then
    barrackFormationData = TableDataBase.listBarrackFormationDatas:GetDataById(gunGlobalConfigData.barrack_formation_exclusive)
  else
    local isEqualToPrivateWeaponModelType = self.gunCmdData:IsPrivateSameWeapon()
    if not isEqualToPrivateWeaponModelType then
      barrackFormationData = TableDataBase.listBarrackFormationDatas:GetDataById(gunGlobalConfigData.barrack_formation_normal01)
    else
      barrackFormationData = TableDataBase.listBarrackFormationDatas:GetDataById(gunGlobalConfigData.barrack_formation_normal02)
    end
  end
  if not barrackFormationData then
    return
  end
  BarrackHelper.InteractManager:StopTimeline(false)
  if #barrackFormationData.changeclothes > 0 then
    BarrackHelper.ModelMgr:ChangeChrAnim(CS.ChrAnimTriggerType.BarrackChangeClothes)
    BarrackHelper.ModelMgr.curModel:ShowEffect(false)
    BarrackHelper.ModelMgr.curModel:ShowEffect(true)
  else
    BarrackHelper.TimelineMgr:PlayTimeline(barrackFormationData.changeclothes_timeline)
  end
end

function UIBarrackChangeSkinPanel:refreshSwitchArrow()
  local gunCmdData = self:getValidGunCmdData(self.gunCmdData.id, true, 1, NetCmdTeamData.GunCount)
  setactivewithcheck(self.ui.mBtn_RightArrow, gunCmdData ~= nil)
  setactivewithcheck(self.ui.mBtn_LeftArrow, gunCmdData ~= nil)
end

function UIBarrackChangeSkinPanel:refreshSwitchSkinArrow()
  setactiveCrossPlatform(self.ui.arrow.mBtn_PreGun, self.curSlotIndex > 1)
  setactiveCrossPlatform(self.ui.arrow.mBtn_NextGun, self.curSlotIndex < #self.slotTable)
end

function UIBarrackChangeSkinPanel:onClickLeftSkinArrow()
  local targetSlotIndex = self.curSlotIndex - 1
  self:onClickSlot(targetSlotIndex)
end

function UIBarrackChangeSkinPanel:onClickRightSkinArrow()
  local targetSlotIndex = self.curSlotIndex + 1
  self:onClickSlot(targetSlotIndex)
end

function UIBarrackChangeSkinPanel:onClickLeftArrow()
  if NetCmdTeamData.GunCount <= 1 then
    return
  end
  local gunCmdData = self:getValidGunCmdData(self.gunCmdData.id, false, 1, NetCmdTeamData.GunCount)
  if not gunCmdData or gunCmdData.GunId == self.gunCmdData.id then
    return
  end
  self.ui.mAnimator:SetTrigger("Previous")
  FacilityBarrackGlobal.SetNeedBarrackEntrance(false)
  BarrackHelper.ModelMgr:SwitchGunModel(gunCmdData, function()
    self:onSwitchedModel()
  end)
  self.ui.mVirtualList.numItems = 0
  self:OnInit(nil, gunCmdData.GunId)
  self:refresh(false)
  self:scrollToCurSlotIndex(false)
end

function UIBarrackChangeSkinPanel:onClickRightArrow()
  if NetCmdTeamData.GunCount <= 1 then
    return
  end
  local gunCmdData = self:getValidGunCmdData(self.gunCmdData.id, true, 1, NetCmdTeamData.GunCount)
  if not gunCmdData or gunCmdData.GunId == self.gunCmdData.id then
    return
  end
  self.ui.mAnimator:SetTrigger("Next")
  FacilityBarrackGlobal.SetNeedBarrackEntrance(false)
  BarrackHelper.ModelMgr:SwitchGunModel(gunCmdData, function()
    self:onSwitchedModel()
  end)
  self.ui.mVirtualList.numItems = 0
  self:OnInit(nil, gunCmdData.GunId)
  self:refresh(false)
  self:scrollToCurSlotIndex(false)
end

function UIBarrackChangeSkinPanel:onSwitchedModel()
  BarrackHelper.ModelMgr.curModel:Show(true)
  BarrackHelper.ModelMgr:ChangeChrAnim("BarrackIdle")
  BarrackHelper.ModelMgr:PlayChangeGunEffect()
end

function UIBarrackChangeSkinPanel:getValidGunCmdData(gunId, isNext, itorCount, allGunCount)
  if allGunCount < itorCount then
    return nil
  end
  local gunCmdData = NetCmdTeamData:GetOtherGunById(gunId, isNext)
  if gunCmdData.id == gunId then
    return nil
  end
  return gunCmdData
end

function UIBarrackChangeSkinPanel:EnterVisual()
  self.isEnterVisual = true
  UISystem.BarrackCharacterCameraCtrl:AttachChrTouchCtrlEvents()
  setactivewithcheck(UISystem.UITouchPad, true)
  setactivewithcheck(self.ui.mTrans_ActionPs, false)
  MessageSys:SendMessage(UIEvent.OnBarrackEnterVisual, nil)
end

function UIBarrackChangeSkinPanel:ExitVisual()
  self.isEnterVisual = false
  UISystem.BarrackCharacterCameraCtrl:DetachChrTouchCtrlEvents()
  setactivewithcheck(self.ui.mTrans_ActionPs, true)
  setactivewithcheck(UISystem.UITouchPad, false)
  BarrackHelper.InteractManager:OnVisualCameraChanged(false)
  self.ui.mCanvasGroup_GrpRight.blocksRaycasts = true
  FacilityBarrackGlobal.HideEffectNum(true)
  setactiveCrossPlatform(self.ui.mTrans_VisualPs, true)
  MessageSys:SendMessage(UIEvent.OnBarrackExitVisual, nil)
end

function UIBarrackChangeSkinPanel:OnClickVisual(enable)
  if enable == self.isViewingMode then
    return
  end
  if not enable and (BarrackHelper.InteractManager:IsPlaying() or not UISystem.BarrackCharacterCameraCtrl:IsInteractiveCameraBlendFinished()) then
    local str = TableData.GetHintById(102274)
    CS.PopupMessageManager.PopupString(str)
    return
  end
  MessageSys:SendMessage(UIEvent.OnBarrackClickVisual, enable)
  self.isViewingMode = enable
  BarrackHelper.InteractManager:SetVisualState(enable)
  local touchPad = UISystem.UITouchPad
  if enable then
    function touchPad.PointerDownHandler(eventData)
      BarrackHelper.InteractManager:PlayTouchEffect(eventData)
    end
    
    FacilityBarrackGlobal.HideEffectNum()
    setactiveCrossPlatform(self.ui.mTrans_VisualPs, false)
    UISystem.BarrackCharacterCameraCtrl:EnterLookAt()
    BarrackHelper.InteractManager:OnVisualCameraChanged(true)
    self.ui.mCanvasGroup_GrpRight.blocksRaycasts = false
  else
    touchPad.PointerDownHandler = nil
    UISystem.BarrackCharacterCameraCtrl:ExitLookAt()
  end
  setactivewithcheck(self.ui.mAnimator_ViewingMode, self.isViewingMode)
  setactivewithcheck(self.ui.mTrans_TextTips_Top.gameObject, true)
  if self.isViewingMode then
    self.ui.mAnimator:SetTrigger("FadeOut")
    self.ui.mAnimator_ViewingMode:SetTrigger("FadeIn")
  else
    self.ui.mAnimator:SetTrigger("FadeIn")
    self.ui.mAnimator_ViewingMode:SetTrigger("FadeOut")
  end
end

function UIBarrackChangeSkinPanel:onClickAppearance()
  local storeData
  local curSlot = self:getCurSlot()
  if curSlot == nil then
    return
  end
  local clothesData = curSlot:GetClothesData()
  local storeId = tonumber(clothesData.unlock_arg)
  storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
  if storeData == nil then
    return
  end
  CS.UIStoreGlobal.OpenSkinAppearance(storeData)
end

function UIBarrackChangeSkinPanel:onClickDorm()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  NetCmdLoungeData:JumpDormSkinPreview(clothesData.gun, clothesData.id)
end

function UIBarrackChangeSkinPanel:onClickVideo()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  local gunData = TableDataBase.listGunDatas:GetDataById(self.gunCmdData.id)
  if gunData == nil then
    return
  end
  CS.CloseUpPerformanceManager.Instance:TimelinePlay(clothesData.id, gunData.weapon_default)
end

function UIBarrackChangeSkinPanel:onClickArchives()
  if self.gunCmdData == nil then
    return
  end
  local param = CS.UIArchivesCenterChrPanelV2.Param()
  param.startIndex = 0
  param.startTab = CS.UIArchivesCenterChrPanelV2.TabType.SkinInfo
  param.datas:Add(self.gunCmdData.CharacterData)
  UIManager.OpenUIByParam(UIDef.ArchivesCenterChrPanelV2, param)
end

function UIBarrackChangeSkinPanel:onClickCostSwitch()
  if self.payType == nil then
    return
  end
  if self.payType == 0 then
    self.payType = self.normalPriceInfo.priceType
  else
    self.payType = 0
  end
  self:UpdatePayTypeButton()
end

function UIBarrackChangeSkinPanel:OnEscClick()
  self:onClickBack()
end

function UIBarrackChangeSkinPanel:slotProvider()
  local skinCardTemplate = self.ui.mScrollListChild_SkinCard.childItem
  local slotTrans = UIUtils.InstantiateByTemplate(skinCardTemplate, self.ui.mScrollListChild_SkinCard.transform)
  slotTrans.position = vectorone * 1000
  local renderDataItem = RenderDataItem()
  renderDataItem.renderItem = slotTrans.gameObject
  renderDataItem.data = nil
  return renderDataItem
end

function UIBarrackChangeSkinPanel:slotRenderer(index, renderData)
  local slot = self.slotTable[index + 1]
  local go = renderData.renderItem
  slot:SetRoot(go.transform)
  slot:SetInteractable(slot:GetIndex() ~= self.curSlotIndex)
  slot:SetSelect(slot:GetClothesId() == self.gunCmdData.costume)
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIBpClothes or CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIShopClothes then
    slot:PlayUnlockingAnim()
    slot:RefreshInfo()
  else
    slot:Refresh()
  end
end

function UIBarrackChangeSkinPanel:getSkinSlotIndex()
  for i, slot in ipairs(self.slotTable) do
    if slot:GetClothesId() == self.mShowClothes then
      return slot:GetIndex()
    end
  end
  return -1
end

function UIBarrackChangeSkinPanel:getEquippedSkinSlotIndex()
  for i, slot in ipairs(self.slotTable) do
    if slot:GetClothesId() == self.gunCmdData.costume then
      return slot:GetIndex()
    end
  end
  return -1
end

function UIBarrackChangeSkinPanel:onClickChangeClothes()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  NetCmdGunClothesData:SendChangeCostumeCmd(self.gunCmdData.id, clothesData.id, function(ret)
    if ret ~= ErrorCodeSuc then
      return
    end
    local text = TableData.GetHintById(230009)
    PopupMessageManager.PopupPositiveString(text)
    self:refresh(false)
  end)
end

function UIBarrackChangeSkinPanel:onClickGotoGet()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  local jumpId = tonumber(clothesData.unlock_arg2)
  UISystem:JumpByID(jumpId)
end

function UIBarrackChangeSkinPanel:onClickBuy()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  self.mTempClothesData = clothesData
  local storeId = tonumber(clothesData.unlock_arg)
  local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
  if not storeData then
    return
  end
  if CS.StoreGoodsJumpCondition.NeedJump(storeId) and storeData:GetStoreGoodData().related_type == 2 then
    local itemConfig = TableDataBase.listItemDatas:GetDataById(storeData:GetStoreGoodData().related_id)
    CS.MessageBox.ShowDoubleButton(TableData.GetHintById(279050), TableData.GetHintById(279051, CS.Utage.ColorUtil.AddColorTag(itemConfig.name.str, TableData.GetGlobalGun_Quality_Color2(itemConfig.rank))), function(_)
      UISystem:JumpByID(storeData.ActivityJumpId)
    end, function(_)
      NetCmdStoreData:CheckShowPush(storeData, function()
        if self.payType == 0 then
          NetCmdStoreData:SendShopManualOrder(storeData.id, function(ret)
            if ret ~= ErrorCodeSuc then
              return
            end
            CS.UIStoreGlobal.GetSkinShow(clothesData.id)
          end, self.rmbPriceInfo)
          return
        else
          local param = CS.UIStoreChrSkinBuyDialog.Param(clothesData.id, self.payType)
          param.priceInfo = self.normalPriceInfo
          UIManager.OpenUIByParam(UIDef.UIStoreChrSkinBuyDialog, param)
        end
      end)
    end, function(_)
    end, TableData.GetHintById(279053), TableData.GetHintById(279052))
    return
  end
  if self.discountTicket ~= nil and self.discountTicket.GoodsData ~= nil and self.discountTicket.GoodsData.id == storeId and storeData:IsGoodsInSoldState(CS.GoodsSoldState.DiscountTicket) == false then
    CS.MessageBox.ShowMidBtn(TableData.GetHintById(208), TableData.GetHintById(106314), function(_)
      self:UpdateGoodsStateInfo()
    end)
    return
  end
  NetCmdStoreData:CheckShowPush(storeData, function()
    if self.payType == 0 then
      NetCmdStoreData:SendShopManualOrder(storeData.id, function(ret)
        if ret ~= ErrorCodeSuc then
          return
        end
        CS.UIStoreGlobal.GetSkinShow(clothesData.id)
      end, self.rmbPriceInfo)
      return
    else
      local param = CS.UIStoreChrSkinBuyDialog.Param(clothesData.id, self.payType)
      param.priceInfo = self.normalPriceInfo
      UIManager.OpenUIByParam(UIDef.UIStoreChrSkinBuyDialog, param)
    end
  end)
end

function UIBarrackChangeSkinPanel:ToBuy()
  local curSlot = self:getCurSlot()
  self.mTempSlot = curSlot
  local clothesData = curSlot:GetClothesData()
  self.mTempClothesData = clothesData
  local storeId = tonumber(clothesData.unlock_arg)
  local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
  if not storeData then
    return
  end
  if self.payType == nil then
    return
  end
  if self.payType == 0 then
    NetCmdStoreData:SendShopManualOrder(storeData.id, function(ret)
      if ret ~= ErrorCodeSuc then
        return
      end
      UISystem:OpenCommonReceivePanel()
    end, self.rmbPriceInfo)
    return
  end
  local haveNum = NetCmdItemData:GetItemCount(self.payType)
  local title = TableData.GetHintById(230010)
  local gunName = self.gunCmdData.TabGunData.FirstName.str
  local clothesName = clothesData.name.str
  local gunRank = self.gunCmdData.TabGunData.rank
  local clothesRank = clothesData.Rare
  local gunColorHex = "#" .. CS.Utage.ColorUtil.ToColorString(TableData.GetGlobalGun_Quality_Color2(gunRank))
  local clothesColorHex = "#" .. CS.Utage.ColorUtil.ToColorString(TableData.GetGlobalGun_Quality_Color2(clothesRank))
  local clothesTypeStr = clothesData.clothes_type == 1 and TableData.GetHintById(230012) or TableData.GetHintById(230011)
  local clothesTypeNotice = clothesData.clothes_type == 1 and TableData.GetHintById(230015) or TableData.GetHintById(230016)
  local content = TableData.GetHintById(230007, gunColorHex, gunName, clothesColorHex, clothesName, clothesTypeStr, clothesTypeNotice)
  content = CS.LuaUIUtils.String_Replace(content, "\\n", "\n")
  local param = {
    title = title,
    contentText = content,
    customData = TableDataBase.listStoreGoodDatas:GetDataById(storeId),
    isDouble = true,
    dialogType = 3,
    confirmCallback = function()
      if haveNum < tonumber(storeData.price) then
        UIManager.CloseUI(UIDef.UIComDoubleCheckDialog)
        CS.UIStoreGlobal.OpenChargeWithDiff(tonumber(storeData.price) - haveNum)
      else
        UIManager.CloseUI(UIDef.UIComDoubleCheckDialog)
        NetCmdStoreData:SendStoreBuy(storeId, 1, function(ret)
          if ret ~= ErrorCodeSuc then
            return
          end
          UISystem:OpenCommonReceivePanel()
        end)
      end
    end
  }
  UIManager.OpenUIByParam(UIDef.UIComDoubleCheckDialog, param)
end

function UIBarrackChangeSkinPanel:ToShopBuy()
  if not self.mStoreId then
    return
  end
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  self.mTempSlot = curSlot
  local storeId = self.mStoreId
  local storeData = NetCmdStoreData:GetStoreGoodsById(storeId)
  if not storeData then
    return
  end
  if self.payType == nil then
    return
  end
  if self.payType == 0 then
    NetCmdStoreData:SendShopManualOrder(storeData.id, function(ret)
      if ret ~= ErrorCodeSuc then
        return
      end
      UISystem:OpenCommonReceivePanel()
    end, self.rmbPriceInfo)
    return
  end
  local haveNum = NetCmdItemData:GetItemCount(self.payType)
  self.mTempClothesData = clothesData
  local title = TableData.GetHintById(230010)
  local gunName = self.gunCmdData.TabGunData.FirstName.str
  local clothesName = clothesData.name.str
  local gunRank = self.gunCmdData.TabGunData.rank
  local clothesRank = clothesData.Rare
  local gunColorHex = "#" .. CS.Utage.ColorUtil.ToColorString(TableData.GetGlobalGun_Quality_Color2(gunRank))
  local clothesColorHex = "#" .. CS.Utage.ColorUtil.ToColorString(TableData.GetGlobalGun_Quality_Color2(clothesRank))
  local clothesTypeStr = clothesData.clothes_type == 1 and TableData.GetHintById(230012) or TableData.GetHintById(230011)
  local clothesTypeNotice = clothesData.clothes_type == 1 and TableData.GetHintById(230015) or TableData.GetHintById(230016)
  local content = TableData.GetHintById(230007, gunColorHex, gunName, clothesColorHex, clothesName, clothesTypeStr, clothesTypeNotice)
  content = CS.LuaUIUtils.String_Replace(content, "\\n", "\n")
  local param = {
    title = title,
    contentText = content,
    customData = TableDataBase.listStoreGoodDatas:GetDataById(storeId),
    isDouble = true,
    dialogType = 3,
    confirmCallback = function()
      if haveNum < tonumber(storeData.price) then
        UIManager.CloseUI(UIDef.UIComDoubleCheckDialog)
        CS.UIStoreGlobal.OpenChargeWithDiff(tonumber(storeData.price) - haveNum)
      else
        UIManager.CloseUI(UIDef.UIComDoubleCheckDialog)
        NetCmdStoreData:SendStoreBuy(storeId, 1, function(ret)
          if ret ~= ErrorCodeSuc then
            return
          end
          UISystem:OpenCommonReceivePanel()
        end)
      end
    end
  }
  UIManager.OpenUIByParam(UIDef.UIComDoubleCheckDialog, param)
end

function UIBarrackChangeSkinPanel:onClickConsume()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  local storeId = tonumber(clothesData.unlock_arg)
  local storeHistory = NetCmdStoreData:GetGoodsHistoryById(storeId)
  if not storeHistory then
    local storeData = TableDataBase.listStoreGoodDatas:GetDataById(storeId)
    if not storeData then
      return
    end
    local itemData = TableDataBase.listItemDatas:GetDataById(storeData.price_type)
    TipsPanelHelper.OpenUITipsPanel(itemData, storeData.price, true)
  end
end

function UIBarrackChangeSkinPanel:onClickItem()
  local curSlot = self:getCurSlot()
  local clothesData = curSlot:GetClothesData()
  local storeId = tonumber(clothesData.unlock_arg)
  local storeHistory = NetCmdStoreData:GetGoodsHistoryById(storeId)
  if not storeHistory then
    local storeData = TableDataBase.listStoreGoodDatas:GetDataById(storeId)
    if not storeData then
      return
    end
    local itemData = TableDataBase.listItemDatas:GetDataById(storeData.price_type)
    TipsPanelHelper.OpenUITipsPanel(itemData, storeData.price, true)
  end
end

function UIBarrackChangeSkinPanel:onClickBack()
  if self.isViewingMode then
    self:OnClickVisual(false)
    return
  end
  if self.isEnterVisual then
    gfdebug("\231\155\184\230\156\186\232\191\152\230\178\161\230\156\137\231\167\187\229\138\168\231\187\147\230\157\159, \228\184\141\229\143\175\228\187\165\232\167\166\229\143\145Esc")
    return
  end
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIChrOverview then
    BarrackHelper.ModelMgr:RevertClothes(self.gunCmdData.id)
  end
  self.isOnclickBack = true
  UIManager.CloseUI(self.mCSPanel)
end

function UIBarrackChangeSkinPanel:onClickHome()
  if CSFacilityBarrackGlobal.CurSkinShowContentType == CSFacilityBarrackGlobal.ShowContentType.UIChrOverview then
    BarrackHelper.ModelMgr:RevertClothes()
  end
  self.isClickedHome = true
  UISystem:JumpToMainPanel()
end

function UIBarrackChangeSkinPanel:UpdateOrient(message)
  setactive(self.ui.mBtn_ExitVisual_TL.transform.parent.gameObject, false)
  setactive(self.ui.mBtn_ExitVisual_TR.transform.parent.gameObject, false)
  setactive(self.ui.mBtn_ExitVisual_BL.transform.parent.gameObject, false)
  setactive(self.ui.mBtn_ExitVisual_BR.transform.parent.gameObject, false)
  setactive(self.ui.mTrans_TextTips_Top.gameObject, false)
  setactive(self.ui.mTrans_TextTips_Bottom.gameObject, false)
  local orientation = tonumber(message.Content)
  MessageSys:SendMessage(UIEvent.OnBarrackkVisualUpdateOrient, orientation)
  if orientation == 0 then
    setactive(self.ui.mBtn_ExitVisual_TL.transform.parent.gameObject, true)
    setactive(self.ui.mTrans_TextTips_Top.gameObject, true)
  elseif orientation == -1 then
    setactive(self.ui.mBtn_ExitVisual_BL.transform.parent.gameObject, true)
  elseif orientation == 1 then
    setactive(self.ui.mBtn_ExitVisual_TR.transform.parent.gameObject, true)
  elseif orientation == 2 then
    setactive(self.ui.mBtn_ExitVisual_BR.transform.parent.gameObject, true)
    setactive(self.ui.mTrans_TextTips_Bottom.gameObject, true)
  end
end
