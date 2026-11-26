local this = class("moduleAccessoryShowSoulEssence", G_UIModuleBase)
local _soulessenceTpl = L_GameTpl:getSoulessenceTpl()
local _soulessenceRankTpl = L_GameTpl:getSoulessenceRankTpl()
local quality_color = {
  [L_Const.quality.n_] = "#A0AEB7",
  [L_Const.quality.n] = "#27AE89",
  [L_Const.quality.r] = "#3AB3FF",
  [L_Const.quality.sr] = "#A264FF",
  [L_Const.quality.ssr] = "#FFBF35"
}

function this.bind()
  return {
    soulessenceNullActive = false,
    soulessencPossessActive = false,
    txt_currLv = "",
    color_soulessence = C_Color(1, 1, 1, 1),
    txt_maxLv = "",
    txt_dec_e = "",
    go_star = false,
    go_selected = false,
    go_model = false,
    modelPath = ""
  }
end

function this.methods()
  return {
    onClick_addSoulessence = function(self)
      if self.parent:showCurrentProperty() then
        return
      end
      self._showSpiritFunc(self.spiritGuid, self.heroGuid)
    end,
    onClick_maxBtn = function(self)
      if self.bOpenPageCD == false then
        return
      end
      self.bOpenPageCD = false
      self.timer = Timer.once(2, function()
        self.bOpenPageCD = true
      end, self)
      if self.bind.soulessencPossessActive then
        if self.trialSpiritData then
          L_UI:open("pageSoulEssenceInfo", {
            id = self.trialSpiritData.soulEssenceId,
            isPreview = true
          })
          return
        end
        local spTpl = L_GameTpl:getSoulessenceTpl()
        local serverData = C_SoulEssenceMgr:getsoulessenceItem(self.spiritGuid)
        local tpl = spTpl:getTplById(serverData.soulEssenceId)
        local cgPath = spTpl:getCgPath(tpl)
        L_UI:open("pageSoulEssenceInfo", {
          id = serverData.soulEssenceId,
          isPreview = self.isPreview
        })
      end
    end,
    onClick_viewSpiritBg = function(self)
      self._showSpiritFunc(self.spiritGuid, self.heroGuid)
    end,
    onClick_viewSpiritBg_Gamepad = function(self)
      if C_InputManager.IsEnableGamePad and self.methods.onClick_viewSpiritBg then
        self.methods.onClick_viewSpiritBg(self)
      end
    end,
    onClick_viewSpiritBg_empty_Gamepad = function(self)
      if C_InputManager.IsEnableGamePad and self.methods.onClick_viewSpiritBg then
        self.methods.onClick_viewSpiritBg(self)
      end
    end,
    onPointEnter_viewSoulessenceBg = function(self)
      L_AudioUtil.playSound("Play_SFX_System_UI_Inventory_HoverIn")
    end,
    onPointExit_viewSoulessenceBg = function(self)
      L_AudioUtil.playSound("Play_SFX_System_UI_Inventory_HoverOut")
    end,
    onSelected_btn_add = function(self)
      self.bindComponents.bg:OnPointerEnter()
    end,
    onDeselected_btn_add = function(self)
      self.bindComponents.bg:OnPointerExit()
    end,
    onSelected_btn_soulessenceModel = function(self)
      self.bindComponents.bg:OnPointerEnter()
    end,
    onDeselected_btn_soulessenceModel = function(self)
      self.bindComponents.bg:OnPointerExit()
    end
  }
end

function this:switchSpiritInitModule(data)
  self:initModule(data)
  L_AudioUtil.playSound("Play_SFX_System_UI_Inventory_ItemEquipped")
  if data.spiritGuid ~= 0 then
    self:PlayVoice()
  end
end

function this:PlayVoice()
  if self.bInVoiceCD then
    return
  end
  self.bInVoiceCD = true
  local configId = L_HeroStore:getHeroConfigId(L_HeroStore:getHero(self.heroGuid))
  L_HeroVoiceManager:playHeroVoice("Play_VO_System_" .. configId .. "_ChangeEquip")
  self:newOrResetTimer("voiceCD", function()
    self.bInVoiceCD = false
  end, L_GameTpl:getGameConstTpl():getData("CHARACTER_CHANGEEQUIP_VOICE_CD", L_Const.GameTplType.int))
end

function this:initModule(data)
  data = data or {
    spiritGuid = self.spiritGuid,
    heroGuid = self.heroGuid,
    isPreview = self.isPreview
  }
  local oldHeroGuid = self.heroGuid
  if data.heroGuid ~= nil then
    self.heroGuid = data.heroGuid
  end
  if data.spiritGuid ~= nil then
    self.spiritGuid = data.spiritGuid
  end
  if data.isPreview ~= nil then
    self.isPreview = data.isPreview
  else
    self.isPreview = false
  end
  self.trialSpiritData = data.trialSpiritData
  if self.heroGuid and self.isPreview == false then
    if self._redDotKey then
      AzurWorld.RedDotMgr:UnBindRedDotRenderer(self._redDotKey)
      self._redDotKey = nil
    end
    self._redDotKey = string.format("HeroSoulEssence_%s", self.heroGuid)
    AzurWorld.RedDotMgr:RefreshRedDot(self._redDotKey)
    AzurWorld.RedDotMgr:BindRedDotRenderer(self._redDotKey, self.bindComponents.reddotNormal.gameObject)
  else
    if self._redDotKey then
      AzurWorld.RedDotMgr:UnBindRedDotRenderer(self._redDotKey)
      self._redDotKey = nil
    end
    self.bindComponents.reddotNormal.gameObject:SetActive(false)
  end
  if data.spiritGuid == nil then
    return
  end
  local hasSpirit = self.trialSpiritData ~= nil or not math.isEmpty(self.spiritGuid)
  self.bind.soulessenceNullActive = not hasSpirit
  self.bind.soulessencPossessActive = hasSpirit
  self.bind.go_star = hasSpirit
  self.bOpenPageCD = true
  self:initSpiritPossess()
end

function this:onGetShowSpiritFunc(func)
  self._showSpiritFunc = func
end

function this:initSpiritPossess()
  local hasSpirit = self.trialSpiritData ~= nil or not math.isEmpty(self.spiritGuid)
  if hasSpirit then
    local spiritItem = self.trialSpiritData or C_SoulEssenceMgr:getsoulessenceItem(self.spiritGuid)
    if spiritItem == nil then
      self:releaseAsset()
      return
    end
    self.soulEssenceItem = spiritItem
    self.bind.go_star = true
    local starPath = string.format("UI/Texture/AccessoryRank/tex_equipment_bg_lzstar%d.png", spiritItem.star - 1)
    self.bindComponents.img_star:LoadSprite(starPath, false)
    local soulEssenceCfg = _soulessenceTpl:getTplById(spiritItem.soulEssenceId)
    local rarity = _soulessenceTpl:getRarity(soulEssenceCfg)
    self.bind.txt_currLv = L_GameUtil.fillColor(tostring(spiritItem.level), quality_color[rarity])
    local _, color = C_ColorUtility.TryParseHtmlString(quality_color[rarity])
    self.bind.color_soulessence = color
    if self.trialSpiritData then
      self.bind.txt_maxLv = L_GameUtil.fillColor(tostring(spiritItem.level), quality_color[rarity])
    else
      self.bind.txt_maxLv = L_GameUtil.fillColor(tostring(self:getSpiritMaxLevel(spiritItem)), quality_color[rarity])
    end
    self.bind.txt_dec_e = L_GameUtil.fillColor("LEVEL", quality_color[rarity])
    if soulEssenceCfg then
      local modelPath = _soulessenceTpl:getUIPath(soulEssenceCfg)
      if self.curPath ~= modelPath then
        self.curPath = modelPath
        self.bind.go_model = true
        self.bind.modelPath = modelPath
      end
      self:applySoulEssencePrefabPlatformStyle()
    end
    self:refreshRedDot()
  else
    self:releaseAsset()
  end
end

function this:getSpiritMaxLevel(spiritItem)
  if self.trialSpiritData then
    local rankTpl = _soulessenceRankTpl:getTplByIdAndRank(spiritItem.soulEssenceId, spiritItem.rank or spiritItem.star or 1)
    return rankTpl and _soulessenceRankTpl:getRankLevelLimit(rankTpl) or spiritItem.level
  end
  return C_SoulEssenceMgr:getMaxLevelByGuid(self.spiritGuid)
end

function this:initStarList(starNum)
  if not self.isBind then
    return
  end
  local stars = {}
  for i = 1, starNum do
    table.insert(stars, {})
  end
  self.bind.list_star:clear()
  self.bind.list_star:insert_array(stars)
end

function this:refreshRedDot()
  if self.soulEssenceItem and self.isPreview == false then
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("SoulEssencePageHeroStory_%s", self.soulEssenceItem.soulEssenceId), self.bindComponents.reddotNormal_btn_max.gameObject)
  else
    self.bindComponents.reddotNormal_btn_max.gameObject:SetActive(false)
  end
end

function this:open()
  self.bInVoiceCD = false
  if L_DeviceTpl:getIsMobile() then
    C_UIMgr.pushPopUIRTStack(false)
  else
    C_UIMgr.pushPopUIRTStack(true)
  end
  self.topUICount = 0
end

function this:show()
end

function this:hide()
end

function this:close()
  if self._redDotKey then
    AzurWorld.RedDotMgr:UnBindRedDotRenderer(self._redDotKey)
    self._redDotKey = nil
  end
  self.topUI = nil
  self:releaseAsset()
  C_UIMgr.popUIRTStack()
end

function this:releaseAsset()
  if self.curPath and self.curPath ~= "" then
    self.curPath = ""
    self.bind.modelPath = ""
    C_SoulEssenceMovieHelper.ReleaseSoulEssencePrefabRefResource(self.modelTrans)
    self.modelTrans = nil
  end
end

function this:applySoulEssencePrefabPlatformStyle()
  if not self.isBind or self.bindComponents == nil then
    return
  end
  local modelComp = self.bindComponents.soulEssenceModel
  local modelTransRoot = self.bindComponents.soulEssenceModelTrans
  if modelComp == nil or modelTransRoot == nil then
    return
  end
  
  local function doApply()
    if not self.isBind or modelTransRoot.childCount <= 0 then
      return
    end
    self.modelTrans = modelTransRoot:GetChild(modelTransRoot.childCount - 1)
    if self.modelTrans then
      C_SoulEssenceMovieHelper.SetSoulEssencePrefabPlatformStyle(self.modelTrans, L_DeviceTpl:getIsMobile())
      self.bind.go_model = true
    end
  end
  
  modelComp.loadCallBack = doApply
  if modelTransRoot.childCount > 0 then
    doApply()
  end
end

return this
