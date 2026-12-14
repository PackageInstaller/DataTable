local SummonCareerSelectItem, Super = NewViewComponent("SummonCareerSelectItem")
local STARMAXNUM = 5

function SummonCareerSelectItem:ctor(uiNode, view, data, selectedEffect)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Btn_RealmsResource(uiNode)
  self._schoolId = data.schoolId
  self._summonId = data.summonId
  self._clickCb = data.clickCb
  self._selectedFunc = data.selectedFunc
  self._effectedFunc = data.effectedFunc
  self._cfg = DT.SchoolConfig[self._schoolId]
  self._selectedEffect = selectedEffect
end

function SummonCareerSelectItem:OnEnterComponent()
  self:_RefreshView()
  self:AddButtonClickListener(self.ui.Btn_Click, self._clickCb)
end

function SummonCareerSelectItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonCareerSelectItem:_RefreshView()
  self:SetImage(self.ui.Image_Icon, self._cfg.Icon)
  self:SetText(self.ui.Text_Active_Name, self._cfg.Name)
  self:SetText(self.ui.Text_Active_Describe, self._cfg.SchoolFeature)
  local isSelected = self._selectedFunc and self._selectedFunc() or false
  self.ui.Image_Selected:SetActive(isSelected)
  if self._selectedEffect then
    self._selectedEffect:SetActive(isSelected)
  end
  local isEffected = self._effectedFunc and self._effectedFunc() or false
  self.ui.Image_TipsBG:SetActive(isEffected)
  self.ui.UI_Common_Item_Hint:SetActive(false)
  self:_RefreshHardStar()
end

function SummonCareerSelectItem:_RefreshHardStar()
  local starNum = self._cfg.Difficulty
  for i = 1, STARMAXNUM do
    self.ui["Image_Star_" .. i]:SetActive(i <= starNum)
  end
end

return SummonCareerSelectItem
