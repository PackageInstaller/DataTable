local UICompShareBtnCom, Super = NewViewComponent("UICompShareBtnCom")

function UICompShareBtnCom:ctor(uiNode, view, btnCall, bubbleUiName)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Common_Btn_ShareResource(uiNode)
  self.uiRoot = uiNode
  self._btnCall = btnCall
  self.BubbleUi = self.ui[bubbleUiName]
end

function UICompShareBtnCom:OnEnterComponent()
  self:SetActive(self.ui.Image_Across, false)
  self:SetActive(self.ui.Image_Bg, false)
  local list = DT.GetOriginalConstant("ShareReward")
  local itemId = list[1]
  local cnt = list[2]
  self:SetImage(self.ui.Image_Icon, ItemDataUtils.GetItemIcon(itemId))
  self:SetText(self.ui.Text_Price, cnt)
  self:SetImage(self.ui.Image_Icon_1, ItemDataUtils.GetItemIcon(itemId))
  self:SetText(self.ui.Text_Price_Across, cnt)
  self:AddButtonClickListener(self.ui.Btn_Share, self._btnCall)
  self:BindEvent(EventMgr.Instance.OnShareRewardFinish, function()
    self:RefreshBubble()
  end)
  self:RefreshBubble()
end

function UICompShareBtnCom:OnExitComponent()
  Super.OnExitComponent(self)
end

function UICompShareBtnCom:RefreshBubble()
  self:SetActive(self.BubbleUi, self:IsFinish())
end

function UICompShareBtnCom:SetVisible(bVisible)
  self.uiRoot:SetActive(bVisible)
end

function UICompShareBtnCom:IsFinish()
  return not DataCenter.gameData.ShareRewardFinish
end

return UICompShareBtnCom
