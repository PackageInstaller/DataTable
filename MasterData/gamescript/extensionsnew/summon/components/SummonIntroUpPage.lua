local SummonIntroUpPage, Super = NewViewComponent("SummonIntroUpPage")

function SummonIntroUpPage:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Detail_TipResource(uiNode)
end

function SummonIntroUpPage:OnEnterComponent()
  self:_RefreshView()
end

function SummonIntroUpPage:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonIntroUpPage:_RefreshView()
  self:SetText(self.ui.Text_Up_Title, LT.Text("Summon_LongDesc_Text1"))
  local infoList = SummonPanelModel.Instance:GetUpPageInfoList()
  local selfRef = self
  if not self._tableView then
    self._tableView = self:CreateTableview(self.ui.ScrollView_Up_Awaker_SSR, function()
      return #infoList
    end, function(view, index)
      local cell = view:DequeueCell()
      cell = cell or view:AddChild(self.ui.UI_Summon_Item_Awaker_New)
      selfRef:AddViewComponent(cell.gameObject, SummonIntroUpPageItem, infoList[index])
      return cell
    end, function(_, _)
      return 200, 100
    end)
  end
  self._tableView:ReloadData()
end

return SummonIntroUpPage
