local UIAnimationController = CS.Z1Client.UIAnimationController
local CompRelicBattleSceneItemComponent, Super = NewViewComponent("CompRelicBattleSceneItemComponent")

function CompRelicBattleSceneItemComponent:ctor(uiNode, view, relic, relicTipPos, index)
  Super.ctor(self, uiNode, view)
  self.ui = UIBaseResource(uiNode)
  self.relicTipPos = relicTipPos
  self.relic = relic
  self.index = index
  if relic then
    self.relic.tid = relic.tid or relic.relicTid
    self.relic.relicTid = self.relic.tid
    self.relicConfig = DT.RelicConfig[self.relic.tid]
  end
  self._isInBattle = bg.IsInBattle()
  self._relicTipsUiRes = nil
end

function CompRelicBattleSceneItemComponent:OnEnterComponent()
  if not self.relic or not self.relic.tid then
    self:SetEmptyState()
    return
  end
  self:_RefreshAll()
end

function CompRelicBattleSceneItemComponent:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.OnRelicAdd, System.fn(self, self.OnRelicAdd))
  self:BindEvent(EventMgr.Instance.OnRelicEffect, System.fn(self, self.OnRelicEffect))
end

function CompRelicBattleSceneItemComponent:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self.OpenRelicDetailPanel))
end

function CompRelicBattleSceneItemComponent:_RefreshAll()
  local relicConfig = self.relicConfig or DT.RelicConfig[self.relic.tid]
  self:SetImage(self.ui.Image_Icon, relicConfig.Icon)
  self:SetImage(self.ui.Image_Icon_Grey, relicConfig.Icon)
  self.ui.Btn_Click:SetActive(true)
  self:_RefreshLightState()
  self:_RefreshGreyState()
end

function CompRelicBattleSceneItemComponent:_RefreshLightState()
  local layerStateId = self.relicConfig.LayerStateId
  if self._isInBattle and layerStateId then
    local state = self:GetBattleState(layerStateId)
    if not state then
      self:SetText(self.ui.Text_Count, "")
      self:SetActive(self.ui.Text_Count, false)
      self:SetActive(self.ui.Image_Di, false)
      self:SetActive(self.ui.Image_Effect, false)
      self:BindTimer(0.1, 0, nil, System.fn(self, self._RefreshLightState))
      return
    end
  end
  self:SetActive(self.ui.Text_Count, true)
  local layer = self:GetStateLayer(layerStateId)
  if layer and layer > 0 then
    self:SetText(self.ui.Text_Count, layer)
  else
    self:SetText(self.ui.Text_Count, "")
  end
  local purifyIcon = RelicCfgUtils.GetRelicBgImage(self.relic.tid)
  self:SetActive(self.ui.Image_Purify, nil ~= purifyIcon)
  if purifyIcon then
    self:SetImage(self.ui.Image_Purify, purifyIcon)
  end
  local showDi = false
  if layerStateId then
    showDi = self:GetStateLayer(layerStateId) > 0
  end
  self:SetActive(self.ui.Image_Di, showDi)
  local showEffect = false
  if not self:GetIsGrey() and layerStateId then
    showEffect = self:GetIsLight()
  end
  self:SetActive(self.ui.Image_Effect, showEffect)
end

function CompRelicBattleSceneItemComponent:_RefreshGreyState()
  local GreyCond = self.relicConfig.GreyCond
  local stateId = self.relicConfig.State1 and self.relicConfig.State1[1]
  if self._isInBattle and stateId and GreyCond then
    local state = self:GetBattleState(stateId)
    if not state then
      self:_SetGreyState(false)
      self:BindTimer(0.1, 0, nil, System.fn(self, self._RefreshGreyState))
      return
    end
  end
  self:_SetGreyState(self:GetIsGrey())
end

function CompRelicBattleSceneItemComponent:_SetGreyState(isGrey)
  self:SetActive(self.ui.Image_Black_Mask, isGrey)
  self:SetActive(self.ui.Image_Icon, not isGrey)
  self:SetActive(self.ui.Image_Icon_Grey, isGrey)
end

function CompRelicBattleSceneItemComponent:OnRelicAdd(tid)
  local match = self.relic and tid == self.relic.tid
  if match then
    self:_RefreshAll()
    self:ShowTriggerEffect()
  end
end

function CompRelicBattleSceneItemComponent:OnRelicEffect(tid)
  local match = self.relic and tid == self.relic.tid
  if match then
    self:_RefreshAll()
    self:ShowTriggerEffect()
  end
end

function CompRelicBattleSceneItemComponent:GetStateLayer(stateId)
  if not stateId then
    return 0
  end
  if self._isInBattle then
    local state = self:GetBattleState(stateId)
    return state and state.layer or 0
  else
    return StateDataUtils.GetLayer(stateId) or 0
  end
end

function CompRelicBattleSceneItemComponent:GetBattleState(stateId)
  if not self._isInBattle or not bg.battleDataCenter then
    return nil
  end
  return bg.battleDataCenter:GetPlayerStateById(stateId)
end

function CompRelicBattleSceneItemComponent:SetEmptyState()
  self:SetActive(self.ui.Image_Icon, false)
  self:SetActive(self.ui.Image_Icon_Grey, false)
  self:SetActive(self.ui.Image_Black_Mask, false)
  self:SetActive(self.ui.Text_Count, false)
  self:SetActive(self.ui.Image_Di, false)
  self:SetActive(self.ui.Image_Effect, false)
  self:SetActive(self.ui.Image_Purify, false)
  self:SetActive(self.ui.Btn_Click, false)
end

function CompRelicBattleSceneItemComponent:GetIsGrey()
  if not (self.relicConfig and self.relic) or not self.relic.tid then
    return false
  end
  local GreyCond = self.relicConfig.GreyCond
  local stateId = self.relicConfig.State1 and self.relicConfig.State1[1]
  if GreyCond and stateId then
    local layer = self:GetStateLayer(stateId)
    if layer == GreyCond then
      return true
    end
  end
  return false
end

function CompRelicBattleSceneItemComponent:GetIsLight()
  local LightCond = self.relicConfig.LightCond
  if not LightCond then
    return false
  end
  local layerStateId = self.relicConfig.LayerStateId
  if not layerStateId then
    return false
  end
  local lightLayer = self:GetStateLayer(layerStateId) or 0
  if lightLayer <= 0 then
    return false
  end
  if type(LightCond) == "table" then
    for _, layer in ipairs(LightCond) do
      if layer == lightLayer then
        return true
      end
    end
  end
  return false
end

function CompRelicBattleSceneItemComponent:OpenRelicDetailPanel()
  print("--------------CompRelicBattleSceneItemComponent:OpenRelicDetailPanel ==== ", self.relic.tid)
  local parent = CS.UnityEngine.GameObject.Find("UIRoot/SafeArea/TipPopRoot")
  if self._relicTipsUiRes then
    self.view:RemoveViewComponentOnce(self._relicTipsUiRes.uiNode, CompPublicRelicTips)
    self._relicTipsUiRes = nil
  end
  local uiRes = PoolManager.Instance:GetItemUIResouce(UI_Common_Popup_Tips_6Resource)
  local uiNode = uiRes.uiNode
  UIManager.InitUIPos(parent, uiNode)
  CS.Framework.UIUtilTool.ClearAllTextInPrefab(uiNode)
  uiNode:SetActive(true)
  self._relicTipsUiRes = uiRes
  local data = {
    relicTid = self.relic.tid,
    stageId = DataCenter.playerData.DRole.level,
    isGrey = self:GetIsGrey()
  }
  local comp = self.view:AddViewComponentOnce(uiNode, CompPublicRelicTips, nil, data)
  comp._relicTipsUiRes = uiRes
end

function CompRelicBattleSceneItemComponent:OnExitComponent()
  if self._relicTipsUiRes then
    self.view:RemoveViewComponentOnce(self._relicTipsUiRes.uiNode, CompPublicRelicTips)
    self._relicTipsUiRes = nil
  end
  Super.OnExitComponent(self)
end

function CompRelicBattleSceneItemComponent:SetItemPosition(parentTransform)
  self.ui.uiNode.transform.pivot = parentTransform.pivot
  self.ui.uiNode.transform.position = parentTransform.position
end

function CompRelicBattleSceneItemComponent:ShowTriggerEffect()
  if not self.relic or not self.relic.tid then
    return
  end
  if self._isInTriggerEffect then
    return
  end
  self._isInTriggerEffect = true
  self:SetActive(self.ui.Light_Effect, true)
  local particle = self.ui.Light_Effect:GetComponent(typeof(CS.UnityEngine.ParticleSystem))
  particle:Play()
  self:BindTimer(0.8, 0, nil, function()
    self:SetActive(self.ui.Light_Effect, false)
    self._isInTriggerEffect = false
  end)
  local animCtrl = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  animCtrl:PlayState("Item_Battle_Dbg_Relic_Open")
end

return CompRelicBattleSceneItemComponent
