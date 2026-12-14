local WorldStageDisplayPanel, Super = System.NewClass("WorldStageDisplayPanel", UIBasePanel)
WorldStageDisplayPanel.uiResCls = UI_Dbgcopy_Popup_DisplayResource

function WorldStageDisplayPanel:ctor(itemType, itemTid)
  Super.ctor(self)
  self.itemType = itemType
  self.itemTid = itemTid
end

function WorldStageDisplayPanel:OnBind(binder)
  local displayModel = binder:createModel(WorldStageDisplayModel, self.itemType, self.itemTid)
  binder:BindToText(self.ui.Text_Special, function()
    return displayModel:GetSpecialDesc()
  end)
  binder:BindToText(self.ui.Text_Introduce, function()
    return displayModel:GetDescription()
  end)
  StrUtils.SetPreferredHeight(self.ui.Text_Special)
  StrUtils.SetPreferredHeight(self.ui.Text_Introduce)
  binder:BindToText(self.ui.Text_Enchantment, function()
    return displayModel:GetSubName()
  end)
  binder:BindToText(self.ui.Text_Title, function()
    return displayModel:GetName()
  end)
  binder:BindToImage(self.ui.Image_Icon, function()
    return displayModel:GetDisplayIcon()
  end)
  binder:BindButtonClick(self.ui.Btn_Mask, System.fn(self, self.Close))
end

return WorldStageDisplayPanel
