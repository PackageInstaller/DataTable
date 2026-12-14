local MadnessDifficultTipsView, Super = NewClass("MadnessDifficultTipsView", HighDifficultTipsView)
MadnessDifficultTipsView.uiResCls = UI_High_Difficult_Tips_MadnessResource
MadnessDifficultTipsView.titleKey = "StageMadnessDifficultTipsTitle"
MadnessDifficultTipsView.contentKey = "StageMadnessDifficultTipsContent"
MadnessDifficultTipsView.closeClipName = "UI_Story_Panel_Difficulty_Madness_Close"

function MadnessDifficultTipsView:OnEnterView()
  Super.OnEnterView(self)
  self:SetText(self.ui.Text_Caption3_Title_VX1, LT.Text(self.titleKey))
  self:SetText(self.ui.Text_Caption3_Title_VX2, LT.Text(self.titleKey))
  self:SetText(self.ui.Text_Caption3_Title_VX3, LT.Text(self.titleKey))
  self:SetText(self.ui.Text_Caption3_Title_VX4, LT.Text(self.titleKey))
  self:SetText(self.ui.Text_Caption3_Title_VX5, LT.Text(self.titleKey))
end

return MadnessDifficultTipsView
