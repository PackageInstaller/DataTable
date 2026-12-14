local TYPEOF_HorizontalLayoutGroup = typeof(CS.UnityEngine.UI.HorizontalLayoutGroup)
local WorldStageSelectSingleCardView, Super = NewClass("WorldStageSelectSingleCardView", BaseView)
WorldStageSelectSingleCardView.uiResCls = UI_Dbgcopy_Panel_Select_vibesResource
local MaxCardCount = 5

function WorldStageSelectSingleCardView:ctor(cards, extraProperties)
  Super.ctor(self)
  self.cards = cards or {}
  self.extraProperties = extraProperties or {}
  self.selectCardUid = 0
  self.cardComps = {}
  self.lastSelectItem = nil
end

function WorldStageSelectSingleCardView:OnBuildView()
  self:_InitCardListView()
end

function WorldStageSelectSingleCardView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self._OnClickConfirm))
  self:BindEvent(EventMgr.Instance.CSSendEvent, System.fn(self, self._OnCSEvent))
end

function WorldStageSelectSingleCardView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.UI_Common_Item_Btn_2:SetActive(true)
  WorldStageUtils.BindCommonBtnVibesMVC(self, self.ui.UI_Common_Btn_Vibes)
  self.ui.ScrollView_Card:SetActive(false)
  self:_RefreshAll()
end

function WorldStageSelectSingleCardView:OnExitView()
  Super.OnExitView(self)
end

function WorldStageSelectSingleCardView:_RefreshAll()
  self:_RefreshTitle()
  self:_RefreshConfirmButton()
end

function WorldStageSelectSingleCardView:_RefreshTitle()
  local titleKey = self.extraProperties.title or "ResonanceSelectCard"
  self:SetText(self.ui.Text_Desc, LT.Text(titleKey))
end

function WorldStageSelectSingleCardView:_RefreshConfirmButton()
  local hasSelected = 0 ~= self.selectCardUid
  local btnState = hasSelected and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, btnState)
  local confirmText = self.extraProperties.confirmText or LT.Text("Common_Button_Confirm")
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, confirmText)
end

function WorldStageSelectSingleCardView:_InitCardListView()
  self.cardComps = {}
  self:_SetLayoutEnabled(true)
  for index = 1, MaxCardCount do
    local cardUINode = self.ui["Card_" .. index]
    local data = self.cards[index]
    if cardUINode then
      cardUINode:SetActive(nil ~= data)
    end
    if data and cardUINode then
      local itemData = {
        runeTid = nil,
        cardUid = data.uid,
        cardTid = data.configId
      }
      local comp = self:AddViewComponent(cardUINode, CompWorldStageCardSelectItem, itemData, System.fn(self, self._OnCardClick))
      comp:EnableEnchantShow(false)
      self.cardComps[index] = comp
    end
  end
  if #self.cards < MaxCardCount then
    self.ui.Content.transform.anchoredPosition = CS.UnityEngine.Vector2(-170, 0)
  else
    self.ui.Content.transform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
  end
end

function WorldStageSelectSingleCardView:_OnCardClick(item, data)
  self:_SetLayoutEnabled(false)
  self.selectCardUid = data.cardUid
  if self.lastSelectItem then
    self.lastSelectItem:EnableSelectShow(false)
  end
  item:EnableSelectShow(true)
  self.lastSelectItem = item
  self:_RefreshConfirmButton()
end

function WorldStageSelectSingleCardView:_OnClickConfirm()
  if 0 == self.selectCardUid then
    Logger.Info("没有选择卡牌")
    return
  end
  if self.extraProperties.callback then
    self.extraProperties.callback(self.selectCardUid)
  end
  self:Close()
end

function WorldStageSelectSingleCardView:_SetLayoutEnabled(isEnable)
  local layoutGroup = self.ui.Content:GetComponent(TYPEOF_HorizontalLayoutGroup)
  if layoutGroup then
    layoutGroup.enabled = isEnable
  end
end

function WorldStageSelectSingleCardView:_OnCSEvent(eventName, _)
  if "OnStartGrabScreen" ~= eventName then
    return
  end
  self.ui.ScrollView_Card:SetActive(true)
end

return WorldStageSelectSingleCardView
