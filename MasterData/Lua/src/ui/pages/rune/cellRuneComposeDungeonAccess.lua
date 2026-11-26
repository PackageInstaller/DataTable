local this = class("cellRuneComposeDungeonAccess", G_UIModuleBase)
local _dungeonEntrustTpl = L_GameTpl:getDungeonEntrustTpl()
local _dungeonMaterialTpl = L_GameTpl:getDungeonMaterialTpl()
local _dungeonEntrustTypeTpl = L_GameTpl:getDungeonEntrustTypeTpl()
local _commonJumpTpl = L_GameTpl:getCommonJumpTpl()

local function getJumpConditionTips(systemId)
  local jumpCfg = _commonJumpTpl:getTplById(systemId)
  local conditions = jumpCfg and _commonJumpTpl:getCondition(jumpCfg) or {}
  if table.isEmpty(conditions) then
    return ""
  end
  for _, condition in ipairs(conditions) do
    local csList = CS.System.Collections.Generic.List(CS.System.Int32)()
    for _, value in ipairs(condition) do
      csList:Add(value)
    end
    local condId = AzurWorld.ConditionMgr:CreateCond(csList, nil)
    local isComplete = AzurWorld.ConditionMgr:CheckCond(condId)
    if not isComplete then
      local condObj = AzurWorld.ConditionMgr:GetCond(condId)
      local tips = condObj and condObj:ShowMsg() or ""
      AzurWorld.ConditionMgr:Free(condId)
      return tips
    end
    AzurWorld.ConditionMgr:Free(condId)
  end
  return ""
end

local StarIconEnum = {
  [3] = "UI/Page/EntrustTask/tex_dungeonentrust_icon_wz06",
  [2] = "UI/Page/EntrustTask/tex_dungeonentrust_icon_wz05",
  [1] = "UI/Page/EntrustTask/tex_dungeonentrust_icon_wz04",
  [0] = "UI/Page/EntrustTask/tex_dungeonentrust_icon_wz07"
}

function this.bind()
  return {
    txt_name = "",
    txt_lockName = "",
    txt_level = "",
    img_icon = "",
    go_img_icon = false,
    go_lock_icon = false,
    go_lock_name = false,
    go_unlock_name = true,
    enabled_gamepad_btn = false
  }
end

function this.methods()
  return {
    onClick = function(self)
      if self:GetSourceLuaPageOptions("notShowAccess") then
        L_FlyMsgManager:showNormalMsgByKey("common_jump_ban_tips")
        return
      end
      print("========================跳转")
      self:emit("onClick", {
        entrustType = L_Const.EntrustTypeEnum.AreaEntrust,
        dungeonType = self.bind.dungeonType or "entrust",
        runeId = self.bind.runeId,
        itemId = self.bind.itemId,
        selectId = self.bind.dungeonId,
        systemId = self.bind.systemId,
        needTargetNum = self.bind.needTargetNum
      })
    end,
    onClick_Gamepad = function(self)
      if C_InputManager.IsEnableGamePad then
        self.methods.onClick(self)
      end
    end,
    onSelect_Gamepad = function(self)
      self:emit("onSelect_Gamepad", self)
    end
  }
end

function this:open()
  self.onControlSchemeChangeHandler = self.onControlSchemeChangeHandler or handler(self, self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.onControlSchemeChangeHandler)
  self:onControlSchemeChange()
end

function this:close()
  if self.onControlSchemeChangeHandler then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.onControlSchemeChangeHandler)
    self.onControlSchemeChangeHandler = nil
  end
end

function this:onControlSchemeChange()
  self.bind.enabled_gamepad_btn = C_InputManager.IsEnableGamePad
end

function this:refresh()
  local dungeonId = self.bind.dungeonId
  local dungeonType = self.bind.dungeonType or "entrust"
  local name = ""
  local recLv = 0
  local strTips = ""
  if dungeonType == "material" then
    local matCfg = _dungeonMaterialTpl:getTplById(dungeonId)
    if matCfg then
      name = _dungeonMaterialTpl:getName(matCfg)
      recLv = _dungeonMaterialTpl:getRecommendLevel(matCfg)
      local unlockCond = _dungeonMaterialTpl:getUnlock(matCfg)
      local isComplete = true
      local failCondId
      for _, cond in ipairs(unlockCond) do
        local csList = CS.System.Collections.Generic.List(CS.System.Int32)()
        for _, v in ipairs(cond) do
          csList:Add(v)
        end
        local condId = AzurWorld.ConditionMgr:CreateCond(csList, nil)
        if not AzurWorld.ConditionMgr:CheckCond(condId) then
          isComplete = false
          failCondId = condId
          break
        end
      end
      if not isComplete then
        local condObj = AzurWorld.ConditionMgr:GetCond(failCondId)
        strTips = condObj and condObj:ShowMsg() or ""
      end
    end
    if self.bind.systemId and not AzurWorld.JumpMgr:CheckJumpFuncOpen(self.bind.systemId) then
      local jumpTips = getJumpConditionTips(self.bind.systemId)
      if not string.isEmpty(jumpTips) then
        strTips = jumpTips
      end
    end
  else
    name = _dungeonEntrustTpl:getName(_dungeonEntrustTpl:getTplById(dungeonId))
    recLv = _dungeonEntrustTpl:getRecommendLevel(_dungeonEntrustTpl:getTplById(dungeonId))
    local isComplete2, tips = C_EntrustStore.GetStore():checkEntrustLevelUnlock(dungeonId)
    local tpl = _dungeonEntrustTypeTpl:getTplById(L_Const.EntrustTypeEnum.AreaEntrust)
    local unlockId = _dungeonEntrustTypeTpl:getSystemUnLockId(tpl)
    if not string.isEmpty(tips) then
      strTips = tips
    else
      strTips = C_IntegrateMgr.SystemUnlockModule:getSystemUnlockConditionDesc(unlockId)
    end
  end
  self.bind.txt_name = name
  self.bind.txt_lockName = name
  local starNum = C_EntrustStore.GetStore():getEntrustLevelStar(dungeonId)
  self.bind.img_icon = StarIconEnum[starNum]
  if self.bind.bUnlock then
    self.bind.txt_level = L_WordsTpl:getValue("residual_code_cellrunecomposedungeonaccess_01") .. recLv
  else
    self.bind.txt_level = strTips
  end
  self.bind.go_lock_icon = not self.bind.bUnlock
  self.bind.go_lock_name = not self.bind.bUnlock
  self.bind.go_unlock_icon = self.bind.bUnlock
  self.bind.go_unlock_name = self.bind.bUnlock
  self.bind.go_img_icon = self.bind.bUnlock
  self.bind.go_lock_icon = not self.bind.bUnlock
end

return this
