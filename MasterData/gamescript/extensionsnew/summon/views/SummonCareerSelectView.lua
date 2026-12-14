local SummonCareerSelectView, Super = NewClass("SummonCareerSelectView", BaseView)
SummonCareerSelectView.uiResCls = UI_Summon_Popup_RealmsResource
local MAXSHOWNUM = 4

function SummonCareerSelectView:ctor()
  Super.ctor(self)
  self._curSelectSummonId = SummonDataUtils.GetSelectCareer()
end

function SummonCareerSelectView:OnBuildView()
end

function SummonCareerSelectView:RegisterNotifications()
end

function SummonCareerSelectView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._OnClickConfirm))
  self:SetButtonState(self.ui.Btn_Confirm, self:_OnConfirmBtnState())
  self:SetButtonText(self.ui.Btn_Confirm, LT.Text("UniversalConfirmButton"))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnClickClose))
  self:SetButtonState(self.ui.Btn_Cancel, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Cancel, LT.Text("UniversalCancelButton"))
  self:_RefreshView()
end

function SummonCareerSelectView:OnEnterView()
  Super.OnEnterView(self)
end

function SummonCareerSelectView:OnExitView()
  Super.OnExitView(self)
end

function SummonCareerSelectView:_OnClickConfirm()
  SummonDataUtils.ReqChooseCareer(self._curSelectSummonId, function()
    SummonPanelModel.Instance:SetCurPoolId(self._curSelectSummonId)
    SummonPanelModel.Instance:SetPoolTidList(self:_GetPoolTidList(self._curSelectSummonId))
    self:Close()
  end)
end

function SummonCareerSelectView:_GetPoolTidList(poolId)
  local showList = SummonDataUtils.GetShowPoolList()
  for _, showData in ipairs(showList) do
    if table.contains(showData.poolTidList, poolId) then
      return showData.poolTidList
    end
  end
  return {poolId}
end

function SummonCareerSelectView:_OnClickClose()
  self:Close()
end

function SummonCareerSelectView:_OnConfirmBtnState()
  return CommonDefine.BtnType.High
end

function SummonCareerSelectView:_RefreshView()
  local effectGroup = {
    self.ui.Choose_Hundun,
    self.ui.Choose_Shenhai,
    self.ui.Choose_Xuerou,
    self.ui.Choose_Chaowei
  }
  local showCareerList = SummonPanelModel.Instance:GetShowCareerList()
  for i = 1, MAXSHOWNUM do
    local obj = self.ui["Group_" .. i]
    local summonId = showCareerList[i]
    if summonId then
      local function selectedFunc()
        return summonId == self._curSelectSummonId
      end
      
      local function effectedFunc()
        return summonId == SummonDataUtils.GetSelectCareer()
      end
      
      local itemData = {
        summonId = summonId,
        schoolId = DT.Summon[summonId].ShowSchool,
        selectedFunc = selectedFunc,
        effectedFunc = effectedFunc,
        clickCb = function()
          self._curSelectSummonId = summonId
          self:_RefreshView()
        end
      }
      self:AddViewComponent(obj, SummonCareerSelectItem, itemData, effectGroup[i])
    end
    obj:SetActive(nil ~= summonId)
  end
end

return SummonCareerSelectView
