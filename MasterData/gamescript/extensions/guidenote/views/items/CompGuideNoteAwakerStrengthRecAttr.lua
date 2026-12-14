local CompGuideNoteAwakerStrengthRecAttr, Super = NewViewComponent("CompGuideNoteAwakerStrengthRecAttr")

function CompGuideNoteAwakerStrengthRecAttr:ctor(uiNode, view, groupData)
  Super.ctor(self, uiNode, view)
  self.ui = UIBaseResource(uiNode)
  self._groupData = groupData
end

function CompGuideNoteAwakerStrengthRecAttr:OnEnterComponent()
  self:_RefreshByGroup(self._groupData)
end

function CompGuideNoteAwakerStrengthRecAttr:OnRefreshComponent(groupData)
  self._groupData = groupData
  self:_RefreshByGroup(groupData)
end

function CompGuideNoteAwakerStrengthRecAttr:_RefreshByGroup(groupData)
  local awakerTid = groupData and groupData.awakerTid or 0
  local attrTid = AwakerTrinketDataUtils.GetRecommendAttrTidList(awakerTid)[1]
  local name = attrTid and LT.Text(DT.ActorAttrType[attrTid].Text) or ""
  self:SetText(self.ui.Text_Rec_Attr, name)
  self:SetText(self.ui.Text_Rec_Attr_Title, LT.Text("GuideNote_Recommend_Attributes"))
  self:SetImage(self.ui.Image_Rec_Attr, DT.ActorAttrType[attrTid].Icon)
end

return CompGuideNoteAwakerStrengthRecAttr
