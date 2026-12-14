local WorldStageUtils = {}

function WorldStageUtils.BindCommonBtnVibesMVVM(binder, uiNode, gearUid)
  local gearType = WorldStageManager.Instance:GetCurTriggeredGearType()
  local curGearData = WorldStageManager.Instance:GetCurTriggerGearData()
  local gearConfig = curGearData and DT.MapNode[curGearData.tid]
  local resonanceGroupName = gearConfig and gearConfig.ResonanceHint
  
  local function doBindCommonBtnVibes()
    local activeResonanceList = ResonanceDataUtils.GetActiveResonanceList(WorldStageManager.Instance.curGroupId)
    binder:BindToVisible(uiNode, function()
      if not ResonanceDataUtils.IsMapNodeTypeRelateToResonance(gearType) then
        return false
      end
      if resonanceGroupName then
        return true
      end
      if not gearType or 0 == #activeResonanceList then
        return false
      end
      local gear = gearUid and WorldStageManager.Instance:GetGearObj(gearUid)
      if gear and gear:GetIsChoas() then
        return false
      end
      return ResonanceDataUtils.IsMapNodeTypeRelateToResonance(gearType)
    end)
  end
  
  local resonanceGroupId = ResonanceDataUtils.GetReonanceGroupIdByStageGroupId(WorldStageManager.Instance.curGroupId)
  ResonanceDataUtils.ReqResonanceData(resonanceGroupId, doBindCommonBtnVibes)
  binder:BindUIBehavior(uiNode, function()
    UIManager.Instance:Reopen(Urls.CopyStageResonanceDetailPanel, resonanceGroupName)
  end, LT.Text("ResonanceRelateToEvent"))
  doBindCommonBtnVibes()
end

function WorldStageUtils.BindCommonBtnVibesMVC(view, uiNode, gearUid)
  local gearType = WorldStageManager.Instance:GetCurTriggeredGearType()
  local curGearData = WorldStageManager.Instance:GetCurTriggerGearData()
  local gearConfig = curGearData and DT.MapNode[curGearData.tid]
  local resonanceGroupName = gearConfig and gearConfig.ResonanceHint
  
  local function refreshVisibility()
    if IsNil(uiNode) then
      return
    end
    local activeResonanceList = ResonanceDataUtils.GetActiveResonanceList(WorldStageManager.Instance.curGroupId)
    local visible = false
    if ResonanceDataUtils.IsMapNodeTypeRelateToResonance(gearType) then
      if resonanceGroupName then
        visible = true
      elseif gearType and #activeResonanceList > 0 then
        local gear = gearUid and WorldStageManager.Instance:GetGearObj(gearUid)
        if not gear or not gear:GetIsChoas() then
          visible = true
        end
      end
    end
    uiNode:SetActive(visible)
  end
  
  local resonanceGroupId = ResonanceDataUtils.GetReonanceGroupIdByStageGroupId(WorldStageManager.Instance.curGroupId)
  ResonanceDataUtils.ReqResonanceData(resonanceGroupId, refreshVisibility)
  local ui = UI_Common_Btn_VibesResource(uiNode)
  view:AddButtonClickListener(ui.Btn_Click, function()
    UIManager.Instance:Reopen(Urls.CopyStageResonanceDetailPanel, resonanceGroupName)
  end)
  view:SetText(ui.Text_Effect, LT.Text("ResonanceRelateToEvent"))
  view:RegisterNotify(NotifyId.OnResonanceDataChanged, refreshVisibility, view)
  refreshVisibility()
end

return WorldStageUtils
