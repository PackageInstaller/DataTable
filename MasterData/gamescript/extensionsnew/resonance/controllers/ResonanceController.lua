local ResonanceController = NewClass("ResonanceController", BaseController)

function ResonanceController:OnInit()
end

function ResonanceController:OnReset()
end

function ResonanceController:OnOpenResonanceResetConfirmView(resonanceGroupId)
  UIManager.Instance:Reopen(Urls.ResonanceResetConfirmPanel, resonanceGroupId)
end

function ResonanceController:ReqUpgradeResonance(tid, callback)
  ResonanceDataUtils.ReqUpgradeResonance(tid, callback)
end

function ResonanceController:ReqResetResonance(resonanceGroupId, callback)
  ResonanceDataUtils.ReqResetResonance(resonanceGroupId, callback)
end

return ResonanceController
