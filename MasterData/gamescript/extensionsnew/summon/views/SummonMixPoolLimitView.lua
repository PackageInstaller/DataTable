local SummonMixPoolLimitView, Super = NewClass("SummonMixPoolLimitView", BaseView)
SummonMixPoolLimitView.uiResCls = UI_Summon_Popup_MixPoolLimitResource

function SummonMixPoolLimitView:ctor(viewData)
  Super.ctor(self)
  self._viewData = viewData or {}
  self._poolTid = self._viewData.poolTid
  self._slotItemList = {}
end

function SummonMixPoolLimitView:OnBuildView()
end

function SummonMixPoolLimitView:RegisterNotifications()
end

function SummonMixPoolLimitView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Change, System.fn(self, self._OnClickChange))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._OnClickConfirm))
  self:BindEvent(EventMgr.Instance.OnCategorySelectDraftChanged, System.fn(self, self._OnDraftChanged))
  self:BindEvent(EventMgr.Instance.OnChooseCategorySelectAwaker, System.fn(self, self._OnChooseConfirm))
end

function SummonMixPoolLimitView:OnEnterView()
  Super.OnEnterView(self)
  CameraManager:SetUICameraModel(true)
  self:_RefreshView()
end

function SummonMixPoolLimitView:OnExitView()
  Super.OnExitView(self)
  SummonCategorySelectController.Instance:OnDiscardDraft(self._poolTid)
  CameraManager:SetUICameraModel(false)
end

function SummonMixPoolLimitView:Close(...)
  SummonCategorySelectController.Instance:OnDiscardDraft(self._poolTid)
  Super.Close(self, ...)
end

function SummonMixPoolLimitView:_OnDraftChanged(poolId)
  if poolId and poolId ~= self._poolTid then
    return
  end
  self:_RefreshView()
end

function SummonMixPoolLimitView:_OnChooseConfirm(summonId, _)
  if summonId and summonId ~= self._poolTid then
    return
  end
  self:Close()
end

function SummonMixPoolLimitView:_GetModel()
  return SummonCategorySelectModel.Instance
end

function SummonMixPoolLimitView:_GetSelectNum()
  return SummonCategorySelectDataUtils.GetSelectNum(self._poolTid)
end

function SummonMixPoolLimitView:_IsFull()
  local model = self:_GetModel()
  return model:GetDraftSelectedCount() >= self:_GetSelectNum() and self:_GetSelectNum() > 0
end

function SummonMixPoolLimitView:_ShouldShowChangeBtn()
  local model = self:_GetModel()
  return not model:IsLocked() and model:GetDraftSelectedCount() > 0
end

function SummonMixPoolLimitView:_GetChangeBtnType()
  if self:_ShouldShowChangeBtn() then
    return CommonDefine.BtnType.High
  end
  return CommonDefine.BtnType.Unclickable
end

function SummonMixPoolLimitView:_GetConfirmBtnType()
  return CommonDefine.BtnType.High
end

function SummonMixPoolLimitView:_GetConfirmBtnText()
  if self:_IsFull() then
    return LT.Text("SummonType_17FinishSelect")
  end
  return LT.Text("SummonSelectAwakeBtnTips")
end

function SummonMixPoolLimitView:_RefreshChangeBtn()
  local showChangeBtn = self:_ShouldShowChangeBtn()
  self:SetActive(self.ui.Btn_Change, showChangeBtn)
  if showChangeBtn then
    self:SetButtonState(self.ui.Btn_Change, self:_GetChangeBtnType())
  end
  if self.ui.Btn_Confirm then
    local parentRt = self.ui.Btn_Confirm.transform.parent
    if parentRt then
      CS.UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(parentRt)
    end
  end
end

function SummonMixPoolLimitView:_RefreshView()
  if self._isRefreshing then
    return
  end
  self._isRefreshing = true
  local model = self:_GetModel()
  if model:GetPoolId() ~= self._poolTid then
    SummonCategorySelectController.Instance:OnInitDraft(self._poolTid)
  end
  self:SetText(self.ui.Text_Desc, LT.Text("SummonType_17SelectPanelDesc"))
  self:_RefreshSlotItems()
  self:_RefreshChangeBtn()
  self:SetButtonState(self.ui.Btn_Confirm, self:_GetConfirmBtnType())
  self:SetButtonText(self.ui.Btn_Confirm, self:_GetConfirmBtnText())
  self._isRefreshing = false
end

function SummonMixPoolLimitView:_RefreshSlotItems()
  local selectNum = self:_GetSelectNum()
  local itemGo = self.ui.UI_Summon_Item_MixPoolLimit
  if not itemGo then
    return
  end
  self:SetActive(itemGo, false)
  local model = self:_GetModel()
  for slot = 1, selectNum do
    local item = self._slotItemList[slot]
    if not item then
      local gameObj = self:Instantiate(itemGo, itemGo.transform.parent)
      self:SetActive(gameObj, true)
      item = self:AddViewComponent(gameObj, SummonMixPoolLimitItemComp, self._poolTid, slot, System.fn(self, self._OnClickSlot))
      self._slotItemList[slot] = item
    else
      self:SetActive(item.ui.uiNode, true)
    end
    item:UpdateItemTid(model:GetDraftItemTid(slot))
  end
  for slot = selectNum + 1, #self._slotItemList do
    local item = self._slotItemList[slot]
    if item then
      self:SetActive(item.ui.uiNode, false)
    end
  end
end

function SummonMixPoolLimitView:_OnClickSlot(slot)
  SummonCategorySelectController.Instance:OnOpenCategoryList(slot)
end

function SummonMixPoolLimitView:_OnClickChange()
  if not self:_ShouldShowChangeBtn() then
    return
  end
  SummonCategorySelectController.Instance:OnResetDraft()
end

function SummonMixPoolLimitView:_OnClickConfirm()
  if not self:_IsFull() then
    local emptySlot = self:_GetModel():GetFirstEmptySlot()
    if emptySlot then
      self:_OnClickSlot(emptySlot)
    end
    return
  end
  local canConfirm, errKey = self:_GetModel():CanConfirm()
  if not canConfirm then
    Logger.Error("SummonMixPoolLimitView confirm failed:" .. tostring(errKey))
    return
  end
  local tipsTypeTid = "SummonType_17SelectConfirm"
  local tipsTypeCfg = DT.TipsType[tipsTypeTid]
  if not tipsTypeCfg then
    SummonCategorySelectController.Instance:OnConfirmSelect()
    return
  end
  local nameList = self:_GetDraftAwakerNames()
  local desc = LT.Textf(tipsTypeCfg.Desc, table.unpack(nameList))
  Alert.Show(tipsTypeTid, nil, System.fn(self, self._DoConfirm), nil, desc)
end

function SummonMixPoolLimitView:_DoConfirm()
  SummonCategorySelectController.Instance:OnConfirmSelect()
end

function SummonMixPoolLimitView:_GetDraftAwakerNames()
  return SummonCategorySelectDataUtils.GetDraftAwakerNames(self._poolTid, self:_GetModel():CopyDraftSlotMap())
end

return SummonMixPoolLimitView
