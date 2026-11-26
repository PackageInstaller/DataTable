local this = class("pageHeroGradeDetail", G_UIPageBase)
local _wordsTpl = L_GameTpl:getWordsTpl()
local _heroGradeTpl = L_GameTpl:getHeroGradeTpl()
local _heroTpl = L_GameTpl:getHeroTpl()
local _rewardGamepadKey = "GamepadUI_R3"

function this.bind()
  return {
    skillDescribe = "",
    skillTitle = "",
    breakBtn = false,
    gradeItem = L_Const.ModuleInfo.CellIconBag,
    go_item = false,
    btnRoot = true,
    go_active = false,
    go_inactive = false,
    list_rewards = {
      moduleName = "modulePages/cellIconCircle"
    },
    go_rewards = true,
    go_gapRewards = false,
    go_gapCellIcon = false,
    go_gapBoth = false
  }
end

function this.methods()
  return {
    onClick_breakBtn = function(self)
      if self.isPreview then
        return
      end
      if self.skillIndex - self.heroStar == 1 then
      else
        L_FlyMsgManager:showNormalMsg(_wordsTpl:getTplById("notice_hero_lifeUnlock"))
        return
      end
      if self.upStar then
      else
        L_FlyMsgManager:showNormalMsg(_wordsTpl:getTplById("notice_common_lackItem"))
        return
      end
      if L_BattleDataManager:checkPlayerBattle() then
        L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.HeroStarUpgrade))
        return
      end
      AzurWorld.heroMgr:ReqGradeUpHero(self.heroGuid, function(errCode, data)
        if errCode == L_Const.errorCode.ErrCodeSucc then
          AzurWorld.RedDotMgr:MarkDirty(string.format("HeroGrade_%s", self.heroGuid))
          local heroGradeTpl = _heroGradeTpl:getTplByHeroIdAndGrade(self.heroConfigId)[self.skillIndex]
          local rwdOrderList = _heroGradeTpl:getRwd(heroGradeTpl)
          local rwdTable = {}
          for i = 0, data.rewards.Count - 1 do
            table.insert(rwdTable, {
              itemid = data.rewards[i].itemid,
              itemtype = data.rewards[i].itemtype,
              itemnum = data.rewards[i].itemnum
            })
          end
          local rwd = L_DataUtil.parseRewardConfig(rwdTable, true, true, rwdOrderList)
          self.bind.breakBtn = false
          if self.onUpgradeSuccess then
            self.onUpgradeSuccess(self.skillIndex, rwd, self.bind.skillDescribe, self.bind.skillTitle)
          else
            L_UI:close("pageHeroGradeDetail")
          end
        end
      end)
    end,
    onClick_closeDetail = function(self)
      self:setDetailState(false)
    end,
    onClick_Left = function(self)
      self.bindComponents.anim_detail:Stop()
      self.bindComponents.anim_detail:Play("anim_pageHeroGrade_go_detail_L")
      L_TimerManager:newOrResetTimer(self, "play_L", function()
        local maxGrade = self.gradeCount or 6
        local newIndex = self.skillIndex - 1
        if newIndex < 1 then
          newIndex = maxGrade
        end
        self:switchDetail(newIndex)
      end, 0.1)
    end,
    onClick_Right = function(self)
      self.bindComponents.anim_detail:Stop()
      self.bindComponents.anim_detail:Play("anim_pageHeroGrade_go_detail_R")
      L_TimerManager:newOrResetTimer(self, "play_R", function()
        local maxGrade = self.gradeCount or 6
        local newIndex = self.skillIndex + 1
        if maxGrade < newIndex then
          newIndex = 1
        end
        self:switchDetail(newIndex)
      end, 0.1)
    end
  }
end

function this:preOpen(options)
  self.blendDefinition.useBlurBackground = true
  self.heroGuid = options.heroGuid
  self.heroConfigId = options.heroConfigId
  self.heroStar = options.heroStar
  self.skillIndex = options.index
  self.gradeCount = options.gradeCount
  self.isPreview = options.isPreview
  self.onUpgradeSuccess = options.onUpgradeSuccess
  self:skillDetails(self.heroStar < options.index, options.skill, options.index, options.attr, options.rwd)
end

function this:open()
  self._onRewardControlSchemeChange = handler(self, self.refreshRewardGamepadHint)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self._onRewardControlSchemeChange)
  self._rewardInputBinding = self.gameObject:GetComponent(typeof(C_UIInputActionBinding))
  if self._rewardInputBinding then
    self._rewardInputBinding:OnInitFinished("+", self._onRewardControlSchemeChange)
  end
  self:refreshRewardGamepadHint()
end

function this:close()
  if self._onRewardControlSchemeChange then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self._onRewardControlSchemeChange)
    if L_CommonUtil.isValid(self._rewardInputBinding) then
      self._rewardInputBinding:OnInitFinished("-", self._onRewardControlSchemeChange)
    end
    self._onRewardControlSchemeChange = nil
  end
  if self._rewardGamepadIconConfig then
    L_ShortCutManager:clearShortKeyFlag(self._rewardGamepadIconConfig)
    self._rewardGamepadIconConfig.bindObject = nil
    self._rewardDefaultArea.inputIconBindConfigs = self._rewardOriginalIconConfigs
    self._rewardGamepadIconConfig = nil
    self._rewardDefaultArea = nil
    self._rewardOriginalIconConfigs = nil
  end
  self._rewardInputBinding = nil
  L_ShortCutManager:clearShortKeyFlag(self)
  self.blendDefinition.useBlurBackground = false
  L_TimerManager:stopTimer(self, "play_L")
  L_TimerManager:stopTimer(self, "play_R")
  AzurWorld.IntegrateMgr.TopBarModule:SetTopBarVisible(true)
end

function this:setDetailState(show, immediate)
  if not show then
    L_UI:close("pageHeroGradeDetail")
  end
  L_AudioUtil.playSound("Play_SFX_System_UI_StringTuning_Activate" .. (show and "Open" or "Close"))
end

function this:switchDetail(index)
  self.skillIndex = index
  local heroGradeTpl = _heroGradeTpl:getTplByHeroIdAndGrade(self.heroConfigId)
  if not heroGradeTpl or not heroGradeTpl[index] then
    return
  end
  local gradeTpl = heroGradeTpl[index]
  self:skillDetails(index > self.heroStar, gradeTpl.mainSkill, index, gradeTpl.mainAttr, _heroGradeTpl:getRwd(gradeTpl))
end

function this:skillDetails(bool, skills, index, attrs, rwd)
  self:setDetailState(true)
  self.bind.skillDescribe = ""
  if self._rewardGamepadIconConfig then
    L_ShortCutManager:clearShortKeyFlag(self._rewardGamepadIconConfig)
    self._rewardGamepadIconConfig.bindObject = nil
  end
  self.bind.list_rewards:clear()
  local reward = L_DataUtil.parseRewardConfig(rwd)
  self.bind.list_rewards:insert_array(reward)
  for _, v in pairs(self.modules.list_rewards) do
    v:setClaimedState(self.heroStar >= self.skillIndex)
  end
  local hasRewards = reward and 0 < #reward
  local hasItem = self.heroStar < self.skillIndex
  self.bind.go_gapBoth = false
  self.bind.go_gapRewards = false
  self.bind.go_gapCellIcon = false
  if not hasRewards and not hasItem then
    self.bind.go_gapBoth = true
  elseif not hasRewards then
    self.bind.go_gapRewards = true
  elseif not hasItem then
    self.bind.go_gapCellIcon = true
  end
  self.bind.go_rewards = hasRewards
  self:refreshRewardGamepadHint()
  self.bindComponents.img_grade:LoadSprite("Assets/ResourcesAssets/UI/Texture/HeroGrade/tex_hero_grade_icon_0" .. index .. "_illustration.png", false)
  local heroGradeTpl = _heroGradeTpl:getTplByHeroIdAndGrade(self.heroConfigId)[index]
  local desc = _heroGradeTpl:getDesc(heroGradeTpl)
  local descParams = {}
  local battleInfoTpl = L_GameTpl:getBattleInfoTpl()
  for i = 1, #attrs do
    local attr = attrs[i]
    if #attr == 2 then
      local attrName = battleInfoTpl:getName(battleInfoTpl:getTplById(attr[1]))
      descParams[(i - 1) * 2] = attrName
      descParams[(i - 1) * 2 + 1] = battleInfoTpl:getShowTxt(attr[1], attr[2])
    else
      C_MJLog.LogError("属性配置错误,长度不为2")
    end
  end
  self.bind.skillTitle = _heroGradeTpl:getTitle(heroGradeTpl)
  self.bind.skillDescribe = L_Lang:fmt(desc, descParams)
  bool = self.heroStar ~= self.skillIndex - 1
  self.bind.go_item = hasItem
  if self.isPreview then
    bool = true
    self.bind.btnRoot = false
    self.bind.go_item = false
  end
  self.bind.go_active = self.heroStar >= self.skillIndex
  self.bind.go_inactive = self.heroStar < self.skillIndex - 1
  if bool then
    self.bind.breakBtn = false
  else
    self.bind.breakBtn = true
  end
  local heroTpl = _heroTpl:getTplById(self.heroConfigId)
  if heroTpl and self.heroStar < #heroTpl.gradeUpItem then
    local gradeUpItem = heroTpl.gradeUpItem[self.heroStar + 1]
    if #gradeUpItem == 2 then
      local itemId = gradeUpItem[1]
      local itemNum = gradeUpItem[2]
      local txt
      if 1 <= C_BagMgr:getItemNumByItemId(itemId) then
        txt = string.format("%s/%s", C_BagMgr:getItemNumByItemId(itemId), gradeUpItem[2])
        self.upStar = true
      else
        txt = string.format("<color=#fc2b2c>%s</color>/%s", C_BagMgr:getItemNumByItemId(itemId), itemNum)
        self.upStar = false
      end
      local cellIcon = self.modules.gradeItem
      cellIcon:setGeneralContent(L_Const.resType.commonItem, itemId, {itemNumTxt = txt})
    else
      C_MJLog.LogError("消耗长度不为2，hero表id:" .. self.heroConfigId)
    end
  end
end

function this:refreshRewardGamepadHint()
  local firstReward = self.modules.list_rewards[1]
  if not (firstReward and firstReward.isBind) or not L_CommonUtil.isValid(firstReward.gameObject) then
    return
  end
  if not self._rewardGamepadIconConfig then
    if not L_CommonUtil.isValid(self._rewardInputBinding) then
      return
    end
    local defaultArea = self._rewardInputBinding:FindAreaByName(C_UIInputActionBinding.DEFAULT_AREA_NAME)
    if not defaultArea then
      return
    end
    local config = C_UIInputActionBinding.InputIconBindConfig()
    config.inputKeyTypeName = "EGamepadUI_R3"
    config.anchorType = CS.Lens.Gameplay.UI.EAnchorType.Left
    config.offset = C_Vector3(-10, 0, 0)
    config.scale = 1
    local originalConfigs = defaultArea.inputIconBindConfigs
    local count = originalConfigs and originalConfigs.Length or 0
    local configs = CS.System.Array.CreateInstance(typeof(C_UIInputActionBinding.InputIconBindConfig), count + 1)
    for i = 0, count - 1 do
      configs:SetValue(originalConfigs[i], i)
    end
    configs:SetValue(config, count)
    self._rewardDefaultArea = defaultArea
    self._rewardOriginalIconConfigs = originalConfigs
    self._rewardGamepadIconConfig = config
    defaultArea.inputIconBindConfigs = configs
  end
  local config = self._rewardGamepadIconConfig
  config.bindObject = C_InputManager.IsEnableGamePad and firstReward.gameObject or nil
  if not C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME) then
    return
  end
  if not C_InputManager.IsEnableGamePad then
    L_ShortCutManager:setShortKeyActive(config, _rewardGamepadKey, false)
    return
  end
  L_ShortCutManager:addShortKeyFlag(config, _rewardGamepadKey, L_Const.AnchorType.Left, firstReward.gameObject.transform, L_Vector3.new(-10, 0, 0), 1)
  L_ShortCutManager:setShortKeyActive(config, _rewardGamepadKey, true)
end

return this
