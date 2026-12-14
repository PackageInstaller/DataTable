local UICompTrinketChoiseForSuitPlan, Super = NewViewComponent("UICompTrinketChoiseForSuitPlan", UICompChoosedTrinketListBase)

function UICompTrinketChoiseForSuitPlan:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Team_Item_Suit_BookmarkResource(uiNode)
  self.showBoundTrinketCellTag = true
end

function UICompTrinketChoiseForSuitPlan:OnBuildComponent()
  Super.OnBuildComponent(self)
  self:SetText(self.ui.Text_Title, LT.Text("TrinketSuitEditTitle"))
end

function UICompTrinketChoiseForSuitPlan:GetFilterTrinksList()
  return EditTrinketSuitPlanModel.Instance:GetFilterTrinksList()
end

function UICompTrinketChoiseForSuitPlan:OnClickTrinketPartType(partType)
  EditTrinketSuitPlanModel.Instance:SetCurEditingPartType(partType)
end

function UICompTrinketChoiseForSuitPlan:IsTrinketChoosing(uid)
  return EditTrinketSuitPlanModel.Instance:GetCurEditingChoosingTrinketUid() == uid
end

function UICompTrinketChoiseForSuitPlan:ChooseTrinket(uid)
  EditTrinketSuitPlanModel.Instance:SetCurEditingChoosingTrinketUid(uid)
end

function UICompTrinketChoiseForSuitPlan:GetTrinketOwnerTid(uid)
  return 0
end

function UICompTrinketChoiseForSuitPlan:GetCurPartType()
  return EditTrinketSuitPlanModel.Instance:GetCurEditingPartType()
end

function UICompTrinketChoiseForSuitPlan:GetModel()
  return EditTrinketSuitPlanModel.Instance
end

function UICompTrinketChoiseForSuitPlan:IsTrinketInOtherPlan(uid)
  return EditTrinketSuitPlanModel.Instance:IsTrinketInOtherPlan(uid)
end

return UICompTrinketChoiseForSuitPlan
