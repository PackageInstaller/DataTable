local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local PVPTrainCardSelectView, Super = NewClass("PVPTrainCardSelectView", BaseView)
PVPTrainCardSelectView.uiResCls = UI_Dbgcopy_Panel_StoreResource

function PVPTrainCardSelectView:ctor(cards, extraProperties)
  Super.ctor(self)
  self.cards = cards or {}
  self.extraProperties = extraProperties or {}
  self.totalCard = #self.cards
  self.selectedCards = {}
  self.cardItemList = {}
  self.selectNum = self.extraProperties.selectNum or 1
  self.minNum = self.extraProperties.minNum or 0
  self.btnState = CommonDefine.BtnType.Unclickable
end

function PVPTrainCardSelectView:OnBuildView()
  self:_InitCardListView()
end

function PVPTrainCardSelectView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self._OnClickConfirm))
  self:AddButtonClickListener(self.ui.Btn_Closure, System.fn(self, self._OnClickClose))
end

function PVPTrainCardSelectView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.Text_Remove:SetActive(false)
  self.ui.Image_Icon:SetActive(false)
  self.ui.Text_Enchant:SetActive(false)
  self.ui.UI_Common_Item_Btn_2:SetActive(true)
  self:_RefreshAll()
end

function PVPTrainCardSelectView:OnExitView()
  Super.OnExitView(self)
end

function PVPTrainCardSelectView:_RefreshAll()
  self:_RefreshTitle()
  self:_RefreshTip()
  self:_RefreshConfirmButton()
  self:_RefreshCardSelectShow()
  if self._cardTableView then
    self._cardTableView:ReloadData()
  end
end

function PVPTrainCardSelectView:_RefreshTitle()
  local desc = self.extraProperties.desc
  local title
  if desc then
    title = LT.Text(desc)
  else
    title = string.format(LT.Text("Battle_ChooseCardToHand"), tostring(self.selectNum))
  end
  self:SetText(self.ui.Text_Title, title)
end

function PVPTrainCardSelectView:_RefreshTip()
  local tip = self.extraProperties.tip or ""
  self:SetText(self.ui.Text_Remove, tip)
end

function PVPTrainCardSelectView:_RefreshConfirmButton()
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, self.btnState)
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, LT.Text("Common_Button_Confirm"))
end

function PVPTrainCardSelectView:_RefreshCardSelectShow()
  for _, cardComp in pairs(self.cardItemList) do
    if cardComp then
      local tid = cardComp.configId.value
      cardComp:SetSelectShow(SystemUtils.Contain(self.selectedCards, tid))
    end
  end
end

function PVPTrainCardSelectView:_InitCardListView()
  local cellRT = self.ui.Item_Card_Base:GetComponent(TYPEOF_RectTransform)
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._cardTableView = self:CreateTableview(self.ui.ScrollView_Card, function()
    return #self.cards
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.Item_Card_Base)
    self:_BindCardCell(cell.gameObject, index)
    return cell
  end, function()
    return cellW, cellH
  end)
end

function PVPTrainCardSelectView:_BindCardCell(gameObject, index)
  local card = self.cards[index]
  if not card then
    return
  end
  local tid = card.tid
  local selected = SystemUtils.Contain(self.selectedCards, tid)
  local oldComp = self.cardItemList[gameObject]
  if oldComp then
    oldComp.binder:teardown()
  end
  local cardComp = self.binder:BindComponent(CardBaseComponent(gameObject, nil, tid, false, card.cost, nil))
  self.cardItemList[gameObject] = cardComp
  self:AddShortPressButtonListener(cardComp.ui.Btn_Mask, System.bind(self._OnClickCard, self, tid))
  cardComp:SetSelectShow(selected)
end

function PVPTrainCardSelectView:_OnClickCard(tid)
  if SystemUtils.Contain(self.selectedCards, tid) then
    for index, value in ipairs(self.selectedCards) do
      if value == tid then
        table.remove(self.selectedCards, index)
        break
      end
    end
  else
    table.insert(self.selectedCards, 1, tid)
    for i = #self.selectedCards, self.selectNum + 1, -1 do
      table.remove(self.selectedCards, i)
    end
  end
  self:_OnCardSelectChanged()
end

function PVPTrainCardSelectView:_OnCardSelectChanged()
  if self.selectNum <= 0 then
    return
  end
  self:_RefreshCardSelectShow()
  self:_EnableConfirmButton(#self.selectedCards >= self.selectNum)
end

function PVPTrainCardSelectView:_SetCardItemSelectShow(tid, show)
  for _, cardComp in pairs(self.cardItemList) do
    if cardComp and cardComp.configId.value == tid then
      cardComp:SetSelectShow(show)
    end
  end
end

function PVPTrainCardSelectView:_EnableConfirmButton(enabled)
  if enabled then
    self.btnState = CommonDefine.BtnType.High
  else
    self.btnState = CommonDefine.BtnType.Unclickable
  end
  self:_RefreshConfirmButton()
end

function PVPTrainCardSelectView:_OnClickConfirm()
  if #self.selectedCards < self.minNum or #self.selectedCards < self.selectNum then
    Logger.Info("没有选择卡牌", #self.selectedCards, self.minNum)
    return
  end
  if self.extraProperties.callback then
    self.extraProperties.callback(self.selectedCards)
  end
  if self.extraProperties.desc == "Card_Select_Copy_Tips1_Ruins" then
    AudioManager.Instance:PostSoundEvent("Play_SFX_UI_Enchant_Advanced_Card")
  end
  self:Close()
end

function PVPTrainCardSelectView:_OnClickClose()
  self:Close()
end

return PVPTrainCardSelectView
