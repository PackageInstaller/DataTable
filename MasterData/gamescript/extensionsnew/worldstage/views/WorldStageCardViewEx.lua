local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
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

local function getAwakerId(card)
  if card.awaker and 0 ~= card.awaker then
    return card.awaker
  end
  return (DT.Skill[card.configId] or {}).AwakerID or 0
end

local function cardsSortFunc(a, b)
  local awakerA = getAwakerId(a)
  local awakerB = getAwakerId(b)
  if awakerA ~= awakerB then
    return awakerA < awakerB
  end
  local weightA = getCardTypeWeight(a)
  local weightB = getCardTypeWeight(b)
  if weightA ~= weightB then
    return weightA > weightB
  end
  local timeStampA = a.timeStamp or 0
  local timeStampB = b.timeStamp or 0
  if timeStampA ~= timeStampB then
    return timeStampA > timeStampB
  end
  return a.configId > b.configId
end

local WorldStageCardViewEx, Super = NewClass("WorldStageCardViewEx", BaseView)
WorldStageCardViewEx.uiResCls = UI_Card_Panel_DiscardResource

function WorldStageCardViewEx:ctor(params)
  Super.ctor(self)
  self.title = params.title
  self.drawCards = self:_GetDrawCards(params)
  AudioManager.Instance:PostSoundEvent("EXPLORE_DECK_POP")
end

function WorldStageCardViewEx:OnBuildView()
  self:_InitCardListView()
end

function WorldStageCardViewEx:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Closure, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
end

function WorldStageCardViewEx:OnEnterView()
  Super.OnEnterView(self)
  self:SetText(self.ui.Text_Title, self.title)
end

function WorldStageCardViewEx:_InitCardListView()
  local cellRT = self.ui.Item_Card_Base:GetComponent(TYPEOF_RectTransform)
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._cardComps = {}
  self._cardTableView = self:CreateTableview(self.ui.ScrollView_Card, function()
    return #self.drawCards
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.Item_Card_Base)
    self:_BindCardCell(cell.gameObject, index)
    return cell
  end, function()
    return cellW, cellH
  end)
  self._cardTableView:ReloadData()
end

function WorldStageCardViewEx:_BindCardCell(gameObject, index)
  local card = self.drawCards[index]
  local uid = card.uid
  local configId = card.configId
  local battleDesc
  local cost = card.cost
  if bg.IsInBattle() and card.GetCardDescription then
    battleDesc = card:GetCardDescription()
    cost = card:GetCost()
  end
  self:RemoveViewComponentOnce(gameObject, CompCardBaseComponent)
  local cardComp = self:AddViewComponent(gameObject, CompCardBaseComponent, uid, configId, false, cost, battleDesc, nil, nil, card.level)
  self._cardComps[gameObject] = cardComp
  cardComp:SetSkipAutoKeywordTips(true)
  cardComp:SetClickCallback(function()
    local panelData = {
      cardUid = uid,
      cardTid = configId,
      imageBgHideFlag = false,
      cardDesc = battleDesc,
      cost = cost,
      cardLevel = card.level
    }
    UIManager.Instance:Reopen(Urls.CardFeatureInfoPanel, panelData)
  end)
  if card.lock then
    cardComp:SetAblCardLock(true)
  else
    cardComp:SetAblCardLock(false)
  end
end

function WorldStageCardViewEx:_GetDrawCards(params)
  local drawCards = params.drawCards
  if not CardDataUtils.GetRealOrderShowCard() then
    drawCards = {}
    for _, card in ipairs(params.drawCards or {}) do
      if not card.lock then
        table.insert(drawCards, card)
      end
    end
    if params.needOrder then
      table.sort(drawCards, cardsSortFunc)
    end
  end
  return drawCards or {}
end

return WorldStageCardViewEx
