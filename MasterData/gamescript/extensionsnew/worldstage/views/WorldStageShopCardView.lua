local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local WorldStageShopCardView, Super = NewClass("WorldStageShopCardView", BaseView)
WorldStageShopCardView.uiResCls = UI_Dbgcopy_Panel_StoreResource

function WorldStageShopCardView:ctor(showCards, uniqInfo, confirmCallback, runeTid)
  Super.ctor(self)
  self.showCards = self:_FilterUnexistCard(showCards)
  self.uniqInfo = uniqInfo or {}
  self.confirmCallback = confirmCallback
  self.runeTid = runeTid
  self.selectedCards = {}
  self.cardComps = {}
  self.selectNum = 1
  self.minNum = 1
end

function WorldStageShopCardView:OnBuildView()
  self:_InitCardListView()
end

function WorldStageShopCardView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.SelectedCard, System.fn(self, self._OnSelectedCard))
end

function WorldStageShopCardView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Closure, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self._OnClickConfirm))
end

function WorldStageShopCardView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.UI_Common_Item_Btn_2:SetActive(true)
  self.ui.UI_Common_Item_Btn_2.transform.anchoredPosition = CS.UnityEngine.Vector2(620, -338)
  self:_RefreshAll()
end

function WorldStageShopCardView:_RefreshAll()
  self:_RefreshTitle()
  self:_RefreshSellUI()
  self:_RefreshEnchantInfo()
  self:_RefreshConfirmButton()
  self:_RefreshCardSelectShow()
end

function WorldStageShopCardView:_RefreshTitle()
  local title = self.uniqInfo.title or ""
  self:SetText(self.ui.Text_Title, title)
end

function WorldStageShopCardView:_RefreshSellUI()
  if self.uniqInfo.cardSelectPanelType ~= CommonDefine.CardSelectPanelType.sellCard then
    return
  end
  self.ui.Text_Sell_Tips:SetActive(true)
  self:SetText(self.ui.Text_Sell_Tips, LT.Text("CellCardHint"))
  local sellPriceText = self:_GetSellPriceText()
  self:SetText(self.ui.Text_Sell_Price, sellPriceText)
end

function WorldStageShopCardView:_RefreshEnchantInfo()
  local hasRune = self.runeTid ~= nil
  self.ui.Image_Icon:SetActive(hasRune)
  if not hasRune then
    self:SetText(self.ui.Text_Effect, "")
    self:SetText(self.ui.Text_Enchant, "")
    return
  end
  local enchantCfg = DT.EnchantConfig[self.runeTid]
  self:SetImage(self.ui.Image_Icon, enchantCfg and enchantCfg.SmallIcon or "")
  local effect = enchantCfg and enchantCfg.Name or ""
  self:SetText(self.ui.Text_Effect, effect)
  local enchantDesc = SkillUtils.GetEnchantDesc(self.runeTid)
  self:SetText(self.ui.Text_Enchant, enchantDesc)
end

function WorldStageShopCardView:_RefreshConfirmButton()
  local hasSelected = #self.selectedCards >= self.minNum
  local btnState = hasSelected and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, btnState)
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, LT.Text("Common_Button_Confirm"))
end

function WorldStageShopCardView:_RefreshCardSelectShow()
  for _, cardComp in pairs(self.cardComps) do
    if cardComp then
      local uid = cardComp.uid
      cardComp:SetSelectShow(SystemUtils.Contain(self.selectedCards, uid))
    end
  end
end

function WorldStageShopCardView:_InitCardListView()
  local cellRT = self.ui.Item_Card_Base:GetComponent(TYPEOF_RectTransform)
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._cardTableView = self:CreateTableview(self.ui.ScrollView_Card, function()
    return #self.showCards
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.Item_Card_Base)
    self:_BindCardCell(cell.gameObject, index)
    return cell
  end, function()
    return cellW, cellH
  end)
  self._cardTableView:ReloadData()
end

function WorldStageShopCardView:_BindCardCell(gameObject, index)
  local info = self.showCards[index]
  local uid = info.uid
  local card = CardDataUtils.GetCardInfo(uid)
  if not card then
    return
  end
  local configId = card.configId
  local selected = SystemUtils.Contain(self.selectedCards, uid)
  self:RemoveViewComponentOnce(gameObject, CompCardBaseComponent)
  local cardComp = self:AddViewComponent(gameObject, CompCardBaseComponent, uid, configId, selected, card.cost, nil)
  self.cardComps[gameObject] = cardComp
  cardComp:SetSelectFunc()
  cardComp:SetSelectShow(selected)
end

function WorldStageShopCardView:_OnSelectedCard(selected, uid)
  Logger.Debug(string.format("uid:%d, selected:%s", uid, tostring(selected)))
  if selected then
    self:_OnCardSelect(uid)
  else
    self:_OnCardDeselect(uid)
  end
end

function WorldStageShopCardView:_OnCardSelect(uid)
  if self.selectNum <= 0 then
    return
  end
  if 1 == self.selectNum and 1 == #self.selectedCards then
    self:_OnCardDeselect(self.selectedCards[1])
  end
  if #self.selectedCards < self.selectNum then
    table.insert(self.selectedCards, uid)
  else
    local desc = LT.Textf(DT.TipsType[10168].Desc, self.selectNum)
    Alert.Show(10168, nil, nil, nil, desc)
  end
  self:_RefreshAfterSelectChange()
end

function WorldStageShopCardView:_OnCardDeselect(uid)
  for index, value in ipairs(self.selectedCards) do
    if value == uid then
      table.remove(self.selectedCards, index)
      break
    end
  end
  self:_RefreshAfterSelectChange()
end

function WorldStageShopCardView:_RefreshAfterSelectChange()
  self:_RefreshCardSelectShow()
  self:_RefreshConfirmButton()
  self:_RefreshSellUI()
end

function WorldStageShopCardView:_OnClickConfirm()
  if #self.selectedCards < self.minNum then
    local tipKey = self.runeTid and "EnchantmentAwardUncheck" or "Card_Select_Tips1"
    Alert.ShowStr(LT.Text(tipKey))
    return
  end
  if self.confirmCallback then
    self.confirmCallback(self.selectedCards[1])
  end
  self:Close()
end

function WorldStageShopCardView:_GetSellPriceText()
  if 0 == #self.selectedCards then
    return ""
  end
  local price = 0
  for _, uid in ipairs(self.selectedCards) do
    local card = self:_GetCard(uid) or {}
    price = price + (card.price or 0)
  end
  return string.format("%s +%s", LT.Text("PhiloStone"), price)
end

function WorldStageShopCardView:_GetCard(uid)
  for _, card in ipairs(self.showCards) do
    if card.uid == uid then
      return card
    end
  end
end

function WorldStageShopCardView:_FilterUnexistCard(cards)
  local existCards = {}
  for _, card in ipairs(cards or {}) do
    if CardDataUtils.GetCardInfo(card.uid) then
      table.insert(existCards, card)
    end
  end
  return existCards
end

return WorldStageShopCardView
