local CompWorldStageCardSelectItem, Super = NewViewComponent("CompWorldStageCardSelectItem")

function CompWorldStageCardSelectItem:ctor(uiNode, view, data, callback)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Dbgcopy_Item_Select_CardResource(uiNode)
  self.data = data
  self.callback = callback
  if self.data.runeTid then
    self.runeCfg = DT.EnchantConfig[self.data.runeTid]
  end
  self.qualityToBg = {
    White = "UIResources/UIBigImages/UI_Large/UI_Card_Image_Enchant_Ordinary.png",
    Orange = "UIResources/UIBigImages/UI_Large/UI_Card_Image_Enchant_Advanced.png",
    Red = "UIResources/UIBigImages/UI_Large/UI_Card_Image_Enchant_Corrupt.png"
  }
  self.isBanBtnClick = false
  self.isShowSelect = false
  self.isInvalid = false
  self.touchBeginX = nil
  self.touchBeginY = nil
  self.hasMoved = false
end

function CompWorldStageCardSelectItem:OnEnterComponent()
  self.runeTipItem = CardKeyWordItem_New_DoubleResource(self.ui.CardKeyWordItem_New_Double)
  self.binder:CheckUpdatePanelResource(self.ui.CardKeyWordItem_New_Double, DataCenter.gameData.CurrTextLanguage)
  if self.imageRuneIcon and self.ui.Image_Rune then
    self:SetImage(self.ui.Image_Rune, self.imageRuneIcon)
  end
  self.ui.Btn_Selected:SetActive(self.isShowSelect)
  self.cardRectTransform = self.ui.uiNode:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local cardTid
  local cardData = self.data.cardUid and CardDataUtils.GetCardInfo(self.data.cardUid)
  if self.data.cardTid and 0 ~= self.data.cardTid then
    cardTid = self.data.cardTid
  elseif self.data.cardUid and cardData then
    cardTid = cardData.configId
  end
  if not cardTid then
    self.ui.uiNode:SetActive(false)
    self.isInvalid = true
    return
  end
  self.ui.uiNode:SetActive(true)
  self.cardComp = self:AddViewComponent(self.ui.Item_Card_Base, CompCardBaseComponent, self.data.cardUid, cardTid, nil, cardData and cardData.cost)
  self.cardComp:EnableRuneList(self.data.runeTid)
  if self.cardComp.ui.Btn_Mask then
    self.cardComp.ui.Btn_Mask:SetActive(false)
  end
  local comp = GetLuaComp(self.cardComp.ui.Text_Desc, AutoAdaptionText)
  if comp then
    comp:SetBtn(self.ui.Btn_Click)
  end
  if self.runeCfg then
    self:BindRuneKeyWord()
  else
    self:BindCardKeyWord()
  end
  self:_InitUIBothSidesUI()
end

function CompWorldStageCardSelectItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self.OnBtnClick))
  self:BindEvent(EventMgr.Instance.TouchBeginEvent, System.fn(self, self.OnTouchBegin))
  self:BindEvent(EventMgr.Instance.TouchMoveEvent, System.fn(self, self.OnTouchMove))
  self:BindEvent(EventMgr.Instance.TouchEndEvent, System.fn(self, self.OnTouchEnd))
end

function CompWorldStageCardSelectItem:BindRuneKeyWord()
  local runeEffectDescGroup = CardDataUtils.GetRuneEffectDescGroup(self.runeCfg)
  self.effectDescGroup = {runeEffectDescGroup}
  local exParam = {
    closeCallback = function()
      self:SetKeyWordVisible(false)
    end
  }
  local comp = self:AddViewComponent(self.ui.CardKeyWordItem_New_Double, CommonKeyWordDescGroupItem, self.ui.CardKeyWordItem_New_Double, {}, self.effectDescGroup, nil, exParam)
  self.isHaveKeyWord = not comp.isHide
end

function CompWorldStageCardSelectItem:BindCardKeyWord()
  local cardComp = self.cardComp
  self.effectDescGroup = CardDataUtils.GetCardEffectGroupList(cardComp.configId, cardComp.uid, cardComp.cardLv)
  local exParam = {
    awakerData = self.awakerData or CardDataUtils.GetCardOwner(cardComp.uid),
    skillLevel = cardComp.cardLv
  }
  local comp = self:AddViewComponent(self.ui.CardKeyWordItem_New_Double, CommonKeyWordDescGroupItem, {
    cardComp:GetCardDesc()
  }, self.effectDescGroup, nil, exParam)
  self.isHaveKeyWord = not comp.isHide
end

function CompWorldStageCardSelectItem:_InitUIBothSidesUI()
  local leftUIGroup = {
    [self.ui.CardKeyWordItem_New_Double] = 0
  }
  local rightUIGroup = {
    [self.ui.CardKeyWordItem_New_Double] = 0
  }
  UIManager.Instance:InitBothSidesUIOriPos(leftUIGroup, rightUIGroup)
end

function CompWorldStageCardSelectItem:OnBtnClick()
  Logger.Info("BtnClicked.....")
  if self.isBanBtnClick == true then
    return
  end
  if self.isInvalid or not self.cardComp then
    return
  end
  local cardDesc = self.cardComp:GetCardDesc()
  if not CardDataUtils.CheckEffectDescGroupEmpty(self.effectDescGroup) or StrUtils.CheckDescContainKeywords(cardDesc) then
    local awakerData = CardDataUtils.GetCardOwner(self.data.cardUid)
    local exParam = {
      withoutMask = true,
      skillTid = self.cardComp.configId,
      skillLevel = self.cardComp.cardLv,
      awakerData = awakerData,
      effectDescGroupList = self.effectDescGroup,
      margin = -22,
      isBanMask = true,
      closeCallback = function()
        self:SetKeyWordVisible(false)
      end
    }
    UIManager.Instance:Reopen(Urls.CommonCardKeyWorldDescPanel, {cardDesc}, self.ui.uiNode, exParam)
  end
  if self.callback then
    self.callback(self, self.data)
  end
  self:_InitUIBothSidesUI()
end

function CompWorldStageCardSelectItem:EnableSelectShow(enable)
  self.isShowSelect = enable
  if self.ui and not IsNil(self.ui.Btn_Selected) then
    self.ui.Btn_Selected:SetActive(self.isShowSelect)
  end
end

function CompWorldStageCardSelectItem:SetKeyWordVisible(visible)
  if self.ui and not IsNil(self.ui.uiNode) then
    self.ui.CardKeyWordItem_New_Double:SetActive(visible and self.isHaveKeyWord)
  end
end

function CompWorldStageCardSelectItem:GetIsShow()
  return self.isShowSelect
end

function CompWorldStageCardSelectItem:EnableBtnClick(enable)
  self.isBanBtnClick = enable
end

function CompWorldStageCardSelectItem:EnableEnchantShow(enable)
  if self.ui.Btn_Enchant then
    self.ui.Btn_Enchant:SetActive(enable)
  end
end

function CompWorldStageCardSelectItem:OnTouchBegin(x, y, index, overUI)
  if not self.cardRectTransform then
    return
  end
  local screenPos = CS.UnityEngine.Vector2(x, y)
  local uiCamera = UIRootMgr.GetUICamera()
  local isInCard = CS.UnityEngine.RectTransformUtility.RectangleContainsScreenPoint(self.cardRectTransform, screenPos, uiCamera)
  if isInCard then
    self.touchBeginX = x
    self.touchBeginY = y
    self.hasMoved = false
  end
end

function CompWorldStageCardSelectItem:OnTouchMove(x, y, index, overUI)
  if self.touchBeginX and self.touchBeginY then
    local moveThreshold = 10
    local deltaX = math.abs(x - self.touchBeginX)
    local deltaY = math.abs(y - self.touchBeginY)
    if moveThreshold < deltaX or moveThreshold < deltaY then
      self.hasMoved = true
    end
  end
end

function CompWorldStageCardSelectItem:OnTouchEnd(x, y, index, overUI)
  if not self.touchBeginX or not self.touchBeginY then
    return
  end
  if not self.hasMoved and self.cardRectTransform then
    local screenPos = CS.UnityEngine.Vector2(x, y)
    local uiCamera = UIRootMgr.GetUICamera()
    local isInCard = CS.UnityEngine.RectTransformUtility.RectangleContainsScreenPoint(self.cardRectTransform, screenPos, uiCamera)
    if isInCard then
      self:OnBtnClick()
    end
  end
  self.touchBeginX = nil
  self.touchBeginY = nil
  self.hasMoved = false
end

return CompWorldStageCardSelectItem
