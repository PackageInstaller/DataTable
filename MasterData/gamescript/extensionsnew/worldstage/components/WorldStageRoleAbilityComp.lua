local T_Image = typeof(CS.UnityEngine.UI.Image)
local WorldStageRoleAbilityComp, Super = NewViewComponent("WorldStageRoleAbilityComp")

function WorldStageRoleAbilityComp:ctor(uiNode, view, awakerTid, stageRole, index, rootGo)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Dbgcopy_Item_Awaker_Head_NewResource(uiNode)
  self.awakerTid = awakerTid
  self.stageRole = stageRole
  self.abilityIndex = index
  self.rootGo = rootGo
  self.awakerInfoDataSource = WorldStageAwakerInfoDataSource(stageRole, awakerTid)
end

function WorldStageRoleAbilityComp:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:RefreshIcon()
  self:RefreshEnergy()
  self:SetScalers()
end

function WorldStageRoleAbilityComp:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self.ShowTips))
end

function WorldStageRoleAbilityComp:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainEnergyChanged, System.fn(self, self._OnEnergyChanged))
end

function WorldStageRoleAbilityComp:OnExitComponent()
  if self._energyFxTimer then
    self.view:StopTimer(self._energyFxTimer)
    self._energyFxTimer = nil
  end
  if self.circleScaler then
    self.circleScaler:Dispose()
    self.circleScaler = nil
  end
  Super.OnExitComponent(self)
end

function WorldStageRoleAbilityComp:RefreshIcon()
  local roleCfg = DT.AwakerConfig[self.awakerTid]
  if not roleCfg or not roleCfg.Item_LittleIcon then
    return
  end
  local littleIcon = AwakerDataUtils.GetLittleIcon(self.awakerTid, true)
  local awakerData = CopyAwakerDataUtils.GetBattleAwakerData(self.awakerTid) or AwakerDataUtils.GetAwakerData(self.awakerTid)
  local skinResNum = AwakerSkinUtils.GetSkinResNum(awakerData.curSkin)
  littleIcon = AwakerDataUtils.ReplaceSkinRes(littleIcon, self.awakerTid, skinResNum)
  self:SetImage(self.ui.Icon_Awaker, littleIcon)
end

function WorldStageRoleAbilityComp:RefreshEnergy()
  self:_RefreshEnergyFillAmount()
  self:_CheckPlayEnergySound()
end

function WorldStageRoleAbilityComp:_RefreshEnergyFillAmount()
  local roleAttrs = self.stageRole.roleAttrsList[self.awakerTid]
  if not roleAttrs then
    Logger.Info("WorldStageRoleAbilityComp:_RefreshEnergyFillAmount roleAttrs is nil")
    return
  end
  local energy = roleAttrs.ulti_energy or roleAttrs.ene_first or 0
  local params = {
    ulti_energy_max = roleAttrs.ulti_energy_max or 0,
    ulti_energy_cost_per = roleAttrs.ulti_energy_cost_per or 0,
    ulti_energy_cost_flat = roleAttrs.ulti_energy_cost_flat or 0,
    ulti_energy_max_per = roleAttrs.ulti_energy_max_per or 0
  }
  local energyNormalUltlSkillMax, needEnergySuperUtlSkillMax = BattleSkillUtils.CalcSkillManiacMax(params)
  local fillAmount = math.min(math.max(0, energy / energyNormalUltlSkillMax), 1)
  local fillAmountSuper = 0
  if energyNormalUltlSkillMax < needEnergySuperUtlSkillMax then
    fillAmountSuper = math.min(math.max(0, (energy - energyNormalUltlSkillMax) / (needEnergySuperUtlSkillMax - energyNormalUltlSkillMax)), 1)
  end
  local imgProgress = self.ui.Image_Skill:GetComponent(T_Image)
  local Image_Charge = self.ui.Image_Charge:GetComponent(T_Image)
  if imgProgress then
    imgProgress.fillAmount = fillAmount
  end
  if Image_Charge then
    Image_Charge.fillAmount = fillAmountSuper
  end
  self:_CheckPlayEnergyFX(self._lastFillAmount, fillAmount)
  self._lastFillAmount = fillAmount
end

function WorldStageRoleAbilityComp:_OnEnergyChanged()
  self:RefreshEnergy()
  self:SetScalers()
end

function WorldStageRoleAbilityComp:_CheckPlayEnergySound()
  local roleAttrs = self.stageRole.roleAttrsList[self.awakerTid]
  if not roleAttrs then
    return
  end
  local energy = roleAttrs.ulti_energy or roleAttrs.ene_first or 0
  if self._lastEnergy and energy == CommonDefine.UltiEnergyPerSkill and self._lastEnergy ~= energy then
    AudioManager.Instance:PostSoundEvent("FIGHT_EXSKILL_MAX_NOTICE")
  end
  self._lastEnergy = energy
end

function WorldStageRoleAbilityComp:_CheckPlayEnergyFX(progressOld, progressNew)
  if not progressOld or not progressNew then
    self:SetActive(self.ui.UI_Vx_UltiSkill_Activate05, false)
    self:SetActive(self.ui.UI_Vx_UltiSkill_Activate05, false)
    return
  end
  if progressOld < progressNew then
    self:SetActive(self.ui.UI_Vx_UltiSkill_Activate05, false)
    self:SetActive(self.ui.UI_Vx_UltiSkill_Activate05, true)
    if self._energyFxTimer then
      self.view:StopTimer(self._energyFxTimer)
    end
    self._energyFxTimer = self.view:BindTimer(0.5, 0, nil, function()
      self:SetActive(self.ui.UI_Vx_UltiSkill_Activate05, false)
      self._energyFxTimer = nil
    end)
  end
end

function WorldStageRoleAbilityComp:ShowTips()
  Logger.Info("点击角色技能按钮")
  local model = self.binder:createModel(AwakerInfoModel, self.awakerInfoDataSource)
  UIManager.Instance:Reopen(Urls.CopiesAwakerInfoPanelNew, model)
end

function WorldStageRoleAbilityComp:SetScalers()
  local roleAttrs = self.stageRole.roleAttrsList[self.awakerTid]
  if not roleAttrs then
    return
  end
  if not self.circleScaler then
    self.circleScaler = UICircularScaler(self.ui.Image_TickMarks, self.ui.CircularCenter, self.ui.CircularPoint)
  end
  local avgValue = DT.GetConstant("UltiSkillScaleEnergy")
  local ulti_energy_cost_per = roleAttrs.ulti_energy_cost_per or 0
  local ulti_energy_max = roleAttrs.ulti_energy_max or 0
  local ulti_energy_cost_flat = roleAttrs.ulti_energy_cost_flat or 0
  local maxValue = ulti_energy_max * (1 + ulti_energy_cost_per / 100) + ulti_energy_cost_flat
  self.circleScaler:Apply(avgValue, maxValue)
end

return WorldStageRoleAbilityComp
