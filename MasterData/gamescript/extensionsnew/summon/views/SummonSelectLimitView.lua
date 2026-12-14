local SummonSelectLimitView, Super = NewClass("SummonSelectLimitView", BaseView)
SummonSelectLimitView.uiResCls = UI_Summon_Popup_SelectLimitResource

function SummonSelectLimitView:ctor(viewData)
  Super.ctor(self)
  self._viewData = viewData
  self._poolTid = viewData.poolTid
  self._confirmFunc = viewData.confirmFunc
  self._maxSelect = viewData.maxSelect or 1
  self._miniSelect = viewData.miniSelect or 1
  self._awakerItemTidList = viewData.awakerItemTidList or {}
end

function SummonSelectLimitView:OnBuildView()
end

function SummonSelectLimitView:RegisterNotifications()
end

function SummonSelectLimitView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Choose_1, System.fn(self, self._OnClickChooseSlot, 1))
  self:AddButtonClickListener(self.ui.Btn_Choose_2, System.fn(self, self._OnClickChooseSlot, 2))
  self:AddButtonClickListener(self.ui.Btn_Choose_3, System.fn(self, self._OnClickChooseSlot, 3))
  self:AddButtonClickListener(self.ui.Btn_Choose_4, System.fn(self, self._OnClickChooseSlot, 4))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._OnClickConfirm))
  self:SetButtonState(self.ui.Btn_Confirm, CommonDefine.BtnType.High)
  self:BindEvent(EventMgr.Instance.OnChooseWishAwaker, System.fn(self, self._OnChooseWishAwaker))
end

function SummonSelectLimitView:OnEnterView()
  Super.OnEnterView(self)
  CameraManager:SetUICameraModel(true)
  self:_RefreshView()
end

function SummonSelectLimitView:OnExitView()
  CameraManager:SetUICameraModel(false)
  Super.OnExitView(self)
end

function SummonSelectLimitView:_OnChooseWishAwaker()
  self:Close()
end

function SummonSelectLimitView:_OnClickChooseSlot(_)
  UIManager.Instance:Reopen(Urls.SummonOptionalLimitPanel, self._viewData)
end

function SummonSelectLimitView:_OnClickConfirm()
  UIManager.Instance:Reopen(Urls.SummonOptionalLimitPanel, self._viewData)
end

function SummonSelectLimitView:_RefreshView()
  self:_RefreshDesc()
end

function SummonSelectLimitView:_RefreshDesc()
  local poolCfg = SummonDataUtils.GetSummonConfig(self._poolTid)
  local poolType = poolCfg and poolCfg.Type
  local descKey = "SummonType_" .. poolType .. "SelectPanelDesc"
  local descText = LT.Text(descKey)
  self:SetText(self.ui.Text_Desc, descText)
end

return SummonSelectLimitView
