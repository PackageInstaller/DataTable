local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local WorldStageCardSelectView, Super = NewClass("WorldStageCardSelectView", BaseView)
WorldStageCardSelectView.uiResCls = UI_Dbgcopy_Panel_StoreResource

function WorldStageCardSelectView:ctor(cards, extraProperties)
  Super.ctor(self)
  self.cards = cards or {}
  self.extraProperties = extraProperties or {}
  self.totalCard = #self.cards
  self.selectedCards = {}
  self.cardItemList = {}
  self.selectNum = self.extraProperties.selectNum or 1
  self.minSelectNum = self.extraProperties.minSelectNum or 0
  if self.totalCard < self.selectNum then
    self.minSelectNum = 0
  end
  self.btnState = CommonDefine.BtnType.Unclickable
end

function WorldStageCardSelectView:OnBuildView()
  self:_InitCardListView()
end

function WorldStageCardSelectView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self._OnClickConfirm))
end

function WorldStageCardSelectView:OnEnterView()
  Super.OnEnterView(self)
  ProtoBase.RegisterDispatcher(self, "World", "OnSyncCard", System.fn(self, self._OnSyncCard))
  self.ui.Text_Remove:SetActive(false)
  self.ui.Image_Icon:SetActive(false)
  self.ui.Text_Enchant:SetActive(false)
  self.ui.Btn_Closure:SetActive(false)
  self.ui.UI_Common_Item_Btn_2:SetActive(true)
  self.ui.UI_Common_Item_Btn_2.transform.anchoredPosition = CS.UnityEngine.Vector2(620, -338)
  self:_RefreshAll()
end

function WorldStageCardSelectView:OnExitView()
  ProtoBase.UnRegisterDispatcher(self, "World", "OnSyncCard", System.fn(self, self._OnSyncCard))
  Super.OnExitView(self)
end

function WorldStageCardSelectView:_RefreshAll()
  self:_RefreshTitle()
  self:_RefreshTip()
  self:_RefreshConfirmButton()
  self:_RefreshCardSelectShow()
  if self._cardTableView then
    self._cardTableView:ReloadData()
  end
end

function WorldStageCardSelectView:_RefreshTitle()
  local desc = self.extraProperties.desc
  local title
  if desc then
    title = LT.Text(desc)
  else
    title = string.format(LT.Text("Battle_ChooseCardToHand"), tostring(self.selectNum))
  end
  self:SetText(self.ui.Text_Title, title)
end

function WorldStageCardSelectView:_RefreshTip()
  local tip = self.extraProperties.tip or ""
  self:SetText(self.ui.Text_Remove, tip)
end

function WorldStageCardSelectView:_RefreshConfirmButton()
  local hasSelected = #self.selectedCards >= self.minSelectNum or #self.selectedCards >= self.totalCard
  self.btnState = hasSelected and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, self.btnState)
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, LT.Text("Common_Button_Confirm"))
end

function WorldStageCardSelectView:_RefreshCardSelectShow()
  for _, cardComp in pairs(self.cardItemList) do
    if cardComp then
      local uid = cardComp.uid
      cardComp:SetSelectShow(SystemUtils.Contain(self.selectedCards, uid))
    end
  end
end

function WorldStageCardSelectView:_InitCardListView()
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

function WorldStageCardSelectView:_BindCardCell(gameObject, index)
  local card = self.cards[index]
  if not card then
    return
  end
  local uid = card.uid
  local configId = card.configId
  local selected = SystemUtils.Contain(self.selectedCards, uid)
  self:RemoveViewComponentOnce(gameObject, CompCardBaseComponent)
  local cardComp = self:AddViewComponent(gameObject, CompCardBaseComponent, uid, configId, selected, card.cost, nil)
  self.cardItemList[gameObject] = cardComp
  cardComp:SetClickCallback(System.bind(self._OnClickCard, self, uid, cardComp))
  cardComp:SetSelectShow(selected)
end

function WorldStageCardSelectView:_OnClickCard(cardUid, cardComp)
  if self.isBanBtnClick == true then
    Logger.Info("WorldStageCardSelectView BtnClicked")
    return
  end
  if SystemUtils.Contain(self.selectedCards, cardUid) then
    self:_OnCardDeselect(cardUid)
  else
    self:_OnCardSelect(cardUid)
  end
end

function WorldStageCardSelectView:_OnCardSelect(uid)
  if self.selectNum <= 0 then
    return
  end
  if 1 == self.selectNum and 1 == #self.selectedCards then
    self:_OnCardDeselect(self.selectedCards[1])
  end
  if #self.selectedCards < self.selectNum then
    table.insert(self.selectedCards, uid)
    self:_SetCardItemSelectShow(uid, true)
  else
    local desc = LT.Textf(DT.TipsType[10168].Desc, self.selectNum)
    Alert.Show(10168, nil, nil, nil, desc)
  end
  self:_EnableConfirmButton(#self.selectedCards >= self.selectNum or #self.selectedCards >= self.totalCard)
end

function WorldStageCardSelectView:_OnCardDeselect(uid)
  for index, value in ipairs(self.selectedCards) do
    if value == uid then
      table.remove(self.selectedCards, index)
      self:_SetCardItemSelectShow(uid, false)
      break
    end
  end
  self:_EnableConfirmButton(#self.selectedCards >= self.selectNum or #self.selectedCards >= self.totalCard)
end

function WorldStageCardSelectView:_SetCardItemSelectShow(uid, show)
  for _, cardComp in pairs(self.cardItemList) do
    if cardComp and cardComp.uid == uid then
      cardComp:SetSelectShow(show)
    end
  end
end

function WorldStageCardSelectView:_EnableConfirmButton(enabled)
  self:_RefreshConfirmButton()
end

function WorldStageCardSelectView:_OnClickConfirm()
  if #self.selectedCards < self.minSelectNum and #self.selectedCards < self.totalCard then
    Logger.Info("没有选择卡牌", #self.selectedCards, self.minSelectNum)
    return
  end
  if self.btnState == CommonDefine.BtnType.Unclickable then
    Logger.Info("按钮不可点")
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

function WorldStageCardSelectView:_OnSyncCard()
  self:BindTimer(0.05, 0, nil, function()
    local cards = self.cards
    for i = #cards, 1, -1 do
      local uid = cards[i].uid
      if not CardDataUtils.GetCardInfo(uid) then
        table.removeByValue(self.selectedCards, uid)
        table.remove(cards, i)
      end
    end
    self.totalCard = #cards
    if self._cardTableView then
      self._cardTableView:ReloadData()
    end
    self:_RefreshAfterSelectChange()
  end)
end

function WorldStageCardSelectView:_RefreshAfterSelectChange()
  self:_RefreshCardSelectShow()
  self:_RefreshConfirmButton()
end

return WorldStageCardSelectView
