local WorldStageBattleCardView, Super = NewClass("WorldStageBattleCardView", BaseView)
WorldStageBattleCardView.uiResCls = UI_Common_Popup_Card_ListResource
local TYPEOF_Z1Button = typeof(CS.Z1Client.Z1Button)
local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)

function WorldStageBattleCardView:ctor(params, maskClickClose)
  Super.ctor(self)
  self._maskClickClose = maskClickClose
  local TYPE_WEIGHT = {
    Card_Strike = 4,
    Card_Defend = 3,
    Card_Skill = 2,
    Card_Awake = 1
  }
  
  local function getCardTypeWeight(card)
    local cardTypes = card.GetType and card:GetType() or (DT.Skill[card.configId] or {}).Type
    if type(cardTypes) ~= "table" then
      cardTypes = {cardTypes}
    end
    for _, cardType in ipairs(cardTypes) do
      if TYPE_WEIGHT[cardType] then
        return TYPE_WEIGHT[cardType]
      end
    end
    return 0
  end
  
  local function sortFunc(a, b)
    local awakerA = (DT.Skill[a.configId] or {}).AwakerID or 0
    local awakerB = (DT.Skill[b.configId] or {}).AwakerID or 0
    if awakerA ~= awakerB then
      return awakerA < awakerB
    end
    local weightA = getCardTypeWeight(a)
    local weightB = getCardTypeWeight(b)
    if weightA ~= weightB then
      return weightA > weightB
    end
    return a.configId > b.configId
  end
  
  local drawCards = params.drawCards
  if not CardDataUtils.GetRealOrderShowCard() then
    drawCards = {}
    for _, card in ipairs(params.drawCards or {}) do
      table.insert(drawCards, card)
    end
    if params.needOrder then
      table.sort(drawCards, sortFunc)
    end
  end
  self._drawCards = drawCards or {}
  self._isEnableDrop = params.dropCards ~= nil
  local dropCards = params.dropCards
  if not CardDataUtils.GetRealOrderShowCard() then
    dropCards = {}
    for _, card in ipairs(params.dropCards or {}) do
      table.insert(dropCards, card)
    end
    if params.needOrder then
      table.sort(dropCards, sortFunc)
    end
  end
  self._dropCards = dropCards or {}
  self.title = params.title
  self.iconType = params.iconType
  self._showDrawCard = true
  self._showAbandonCard = false
  self._dropListCreated = false
end

function WorldStageBattleCardView:OnBuildView()
  self:_InitDrawCardListView()
end

function WorldStageBattleCardView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_DrawCard, System.fn(self, self._OnClickDrawCard))
  self:AddButtonClickListener(self.ui.Btn_AbandonCard, System.fn(self, self._OnClickAbandonCard))
  self:AddButtonClickListener(self.ui.Btn_Close, System.fn(self, self.Close))
  if self._maskClickClose then
    self:AddButtonClickListener(self.ui.Btn_Mask, function()
      self:Close()
    end)
  end
end

function WorldStageBattleCardView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.ScrollView_DrawCard:SetActive(true)
  self.ui.ScrollView_AbandonCard:SetActive(false)
  self:_RefreshNoCardTip()
  self.ui.Btn_AbandonCard:SetActive(self._isEnableDrop)
  self.ui.Line:SetActive(self._isEnableDrop)
  CS.Framework.UIUtilTool.RefreshLayout(self.ui.UI_Common_Toggle_01)
  self:_RefreshCardCount()
  self:_UpdateTabSelection()
end

function WorldStageBattleCardView:_OnClickDrawCard()
  self._showDrawCard = true
  self._showAbandonCard = false
  self.ui.ScrollView_DrawCard:SetActive(true)
  self.ui.ScrollView_AbandonCard:SetActive(false)
  self:_UpdateTabSelection()
  self:_RefreshNoCardTip()
end

function WorldStageBattleCardView:_OnClickAbandonCard()
  self._showDrawCard = false
  self._showAbandonCard = true
  self.ui.ScrollView_DrawCard:SetActive(false)
  self.ui.ScrollView_AbandonCard:SetActive(true)
  if not self._dropListCreated then
    self:_InitDropCardListView()
    self._dropListCreated = true
  end
  self:_UpdateTabSelection()
  self:_RefreshNoCardTip()
end

function WorldStageBattleCardView:_UpdateTabSelection()
  local drawBtnComp = self.ui.Btn_DrawCard:GetComponent(TYPEOF_Z1Button)
  if drawBtnComp then
    drawBtnComp.IsChosen = self._showDrawCard
  end
  local abandonBtnComp = self.ui.Btn_AbandonCard:GetComponent(TYPEOF_Z1Button)
  if abandonBtnComp then
    abandonBtnComp.IsChosen = self._showAbandonCard
  end
end

function WorldStageBattleCardView:_RefreshCardCount()
  local unlockNum = 0
  for _, card in ipairs(self._drawCards) do
    if not card.showUnLock then
      unlockNum = unlockNum + 1
    end
  end
  self:SetText(self.ui.Text_DrawCard_1, LT.Textf("Battle_DrawCardGroup_Str", unlockNum))
  self:SetText(self.ui.Text_DrawCard_2, LT.Textf("Battle_DrawCardGroup_Str", unlockNum))
  local dropNum = #self._dropCards
  self:SetText(self.ui.Text_AbandonCard_1, LT.Textf("Battle_DisCardGroup_Str", dropNum))
  self:SetText(self.ui.Text_AbandonCard_2, LT.Textf("Battle_DisCardGroup_Str", dropNum))
end

function WorldStageBattleCardView:_RefreshNoCardTip()
  local showTip = false
  if self._showDrawCard and 0 == #(self._drawCards or {}) then
    showTip = true
  end
  if self._showAbandonCard and 0 == #(self._dropCards or {}) then
    showTip = true
  end
  self.ui.Group_Null_Black:SetActive(showTip)
end

function WorldStageBattleCardView:_InitDrawCardListView()
  local cellRT = self.ui.Item_Card_Base:GetComponent(TYPEOF_RectTransform)
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._drawCardComps = {}
  self._drawCardTableView = self:CreateTableview(self.ui.ScrollView_DrawCard, function()
    return #self._drawCards
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.Item_Card_Base)
    self:_BindCardCell(cell.gameObject, index, self._drawCards, true, self._drawCardComps)
    return cell
  end, function()
    return cellW, cellH
  end)
  self._drawCardTableView:ReloadData()
end

function WorldStageBattleCardView:_InitDropCardListView()
  local cellRT = self.ui.Item_Card_Base:GetComponent(TYPEOF_RectTransform)
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._dropCardComps = {}
  self._dropCardTableView = self:CreateTableview(self.ui.ScrollView_AbandonCard, function()
    return #self._dropCards
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.Item_Card_Base)
    self:_BindCardCell(cell.gameObject, index, self._dropCards, false, self._dropCardComps)
    return cell
  end, function()
    return cellW, cellH
  end)
  self._dropCardTableView:ReloadData()
end

function WorldStageBattleCardView:_BindCardCell(gameObject, index, cardList, isDrawPile, compsMap)
  local card = cardList[index]
  local uid = card.uid
  local configId = card.configId
  local battleDesc, cost
  local cardLevel = card.level
  if DataCenter.barrierData.InBattle then
    battleDesc = card:GetCardDescription()
    cost = card:GetCost()
  else
    cost = card.cost
  end
  self:RemoveViewComponentOnce(gameObject, CompCardBaseComponent)
  local cardComp = self:AddViewComponent(gameObject, CompCardBaseComponent, uid, configId, false, cost, battleDesc)
  compsMap[gameObject] = cardComp
  cardComp:SetSkipAutoKeywordTips(true)
  cardComp:SetClickCallback(function()
    local panelData = {
      cardUid = uid,
      cardTid = configId,
      imageBgHideFlag = false,
      cardDesc = battleDesc,
      cost = cost,
      cardLevel = cardLevel
    }
    UIManager.Instance:Reopen(Urls.CardFeatureInfoPanel, panelData)
  end)
  local isLocked = isDrawPile and card.lock or card.showUnLock
  cardComp:SetAblCardLock(isLocked)
end

return WorldStageBattleCardView
