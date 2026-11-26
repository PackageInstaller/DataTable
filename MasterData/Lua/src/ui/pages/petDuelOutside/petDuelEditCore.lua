local this = {}
local _kiBoDuelTpl = L_GameTpl:getKiboDuelTpl()
local _heroInterimTpl = L_GameTpl:getHeroInterimTpl()
local _gameConstTpl = L_GameTpl:getGameConstTpl()
local MaxFormationNum = _gameConstTpl:getData("KIBO_DUEL_ARENA_MODE_FORMATION_NUM", L_Const.GameTplType.int)
local FORMATION_TYPE_KIBO_DUEL_ARENA = 6
local FormationTypeEnum = {
  PREPARE = "prepare",
  PREVIEW = "preview",
  EDIT = "edit"
}
local PET_DUEL_TIP_AREA = "Tip"

function this:checkCanEditFormation()
  if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_duel_block_formation"))
    return false
  end
  return true
end

function this:initSortFilterModule()
  self._isPetBoxMode = true
  if self._petSortFilter ~= nil and self.selectFormationSlotId ~= nil and self._lastEditFormationIndex == self.selectFormationSlotId then
    return
  end
  self._lastEditFormationIndex = self.selectFormationSlotId
  self._petSortFilter = L_SortFilterManager:createSortFilter(L_SystemConst.enum.formationCommonPet, function()
    self:initPetList()
    self:refreshLeftPetGrid()
  end, function()
    self:initPetList()
    self:refreshLeftPetGrid()
  end)
  self._petSortFilter:bindModule(self.modules.module_sortFilter)
end

function this:initPetList()
  if self._petSortFilter ~= nil then
    self._isPetBoxMode = self._petSortFilter.filterKeyDic[L_SortFilterConst.FilterType.Element] == nil and self._petSortFilter.filterKeyDic[L_SortFilterConst.FilterType.QiBoGrade] == nil
  else
    self._isPetBoxMode = true
  end
  self.bind.toggle_isOnFilter = not self._isPetBoxMode
  self.bind.active_btnPetGridLeft = self._isPetBoxMode
  self.bind.active_btnPetGridRight = self._isPetBoxMode
  if not self._isPetBoxMode then
    local allPet = L_PetStore:getPetList()
    self._petTotalDataList = {}
    for i, pet in pairs(allPet) do
      table.insert(self._petTotalDataList, {
        itemType = L_Const.resType.pet,
        itemId = pet.id,
        guid = pet.guid,
        groupId = 0
      })
    end
    self._petSortFilter:sortFilterList(self._petTotalDataList)
  end
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
end

function this:initPropertyModule()
  self._petPropertyModule = nil
  self._onPointEnterPetCellHandler = handler(self, self.onPointEnterPetCell)
  self._onPointExitPetCellHandler = handler(self, self.onPointExitPetCell)
end

function this:_ensurePetPropertyModule()
  if not self._petPropertyModule then
    self.bind.module_formationPetPropertyName = "moduleFormationPetProperty"
    self._petPropertyModule = self.modules.module_formationPetProperty.moduleFormationPetProperty
    local rectBg = self._petPropertyModule.bindComponents.rect_bg
    rectBg.pivot = C_Vector2(rectBg.pivot.x, 1)
    self._petPropertyModule:openDetailBtn()
    self._petPropertyModule:setKiboFormationState()
    self._petPropertyModule.forceDetailExpandRight = true
  end
  return self._petPropertyModule
end

function this:initPlayerFormation()
  if self.gameMode == L_PetConst.PetDuelGameType.Battle then
    self.modules.module_kiboDuelArenaNum:setActive(false)
    self:initFormationData()
    self.selectFormationSlotId = L_PetDuelStore:getCurPetDuelFormationSlot()
  elseif self.gameMode == L_PetConst.PetDuelGameType.Arena then
    self:initFormationData(true)
    self.modules.module_kiboDuelArenaNum:setActive(true)
    self.bind.active_btnCancelEdit = false
    self.selectFormationSlotId = L_PetDuelStore:getCurPetDuelArenaFormationSlot()
  end
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot or self.selectFormationSlotId < 1 or self.selectFormationSlotId > MaxFormationNum then
    self.selectFormationSlotId = 1
  end
  if self.levelId then
    if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      self:initTrialFormation(L_Const.kiBoDuelBlockSlot)
    elseif _kiBoDuelTpl:isKiboLock(self.levelId) then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      if self.gameMode == L_PetConst.PetDuelGameType.Battle then
        self:refreshLockFormationInfo(L_Const.kiBoDuelBlockSlot)
      elseif self.gameMode == L_PetConst.PetDuelGameType.Arena then
        self:refreshLockArenaFormationInfo(L_Const.kiBoDuelBlockSlot)
      end
    elseif L_PetDuelStore:getIsTrailPetLevel() then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      self:refreshEmptyFormationInfo(L_Const.kiBoDuelBlockSlot)
    end
  end
  self:applyFormationSlot()
  self.bind.leftBtnActive = self.selectFormationSlotId ~= L_Const.kiBoDuelBlockSlot
  self.bind.rightBtnActive = self.selectFormationSlotId ~= L_Const.kiBoDuelBlockSlot
  self:initModulePetBoxFilter()
  self:repeatCheck()
  self.selectSlotId = 1
  self.selectHeroGuid = -1
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot then
    self.bind.txt_curFormationName = L_WordsTpl:getValue("residual_code_pagepetduelformationnew_02")
  else
    self.bind.txt_curFormationName = L_WordsTpl:getValue("residual_code_pagepetduelformationnew_03", {
      [0] = self.selectFormationSlotId
    })
  end
end

function this:initFormationDataOnly()
  if self.gameMode == L_PetConst.PetDuelGameType.Battle then
    self:initFormationData()
    self.selectFormationSlotId = L_PetDuelStore:getCurPetDuelFormationSlot()
  else
    self:initFormationData(true)
    self.selectFormationSlotId = L_PetDuelStore:getCurPetDuelArenaFormationSlot()
  end
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot or self.selectFormationSlotId < 1 or self.selectFormationSlotId > MaxFormationNum then
    self.selectFormationSlotId = 1
  end
  if self.levelId then
    if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      self:initTrialFormation(L_Const.kiBoDuelBlockSlot)
    elseif _kiBoDuelTpl:isKiboLock(self.levelId) then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      if self.gameMode == L_PetConst.PetDuelGameType.Battle then
        self:refreshLockFormationInfo(L_Const.kiBoDuelBlockSlot)
      else
        self:refreshLockArenaFormationInfo(L_Const.kiBoDuelBlockSlot)
      end
    elseif L_PetDuelStore:getIsTrailPetLevel() then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      self:refreshEmptyFormationInfo(L_Const.kiBoDuelBlockSlot)
    end
  end
  self:applyFormationSlot()
  self:repeatCheck()
  self.selectSlotId = 1
  self.selectHeroGuid = -1
end

function this:refreshCurSlotFormationInfo(selectSlotId)
  self.selectSlotId = selectSlotId or 1
  self.selectHeroGuid = -1
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot then
    self.bind.txt_curFormationName = L_WordsTpl:getValue("residual_code_pagepetduelformationnew_02")
  else
    self.bind.txt_curFormationName = L_WordsTpl:getValue("residual_code_pagepetduelformationnew_03", {
      [0] = self.selectFormationSlotId
    })
  end
  self:refreshPlayerFormationInfo()
  self:refreshHeroShow(false)
end

function this:initFormationData(isArena)
  self.curFormationPetData = {}
  self.curFormationHeroData = {}
  self.curFormationSkillData = {}
  for slotId = 1, MaxFormationNum do
    local petUids = {}
    local srcPetGuids = isArena and L_PetDuelStore:getPetDuelArenaFormationPetGuids(slotId) or L_PetDuelStore:getPetDuelFormationPetGuids(slotId)
    for _, v in ipairs(srcPetGuids) do
      table.insert(petUids, {
        is_trial = v.is_trial,
        id = v.id
      })
    end
    self.curFormationPetData[slotId] = petUids
    self.curFormationHeroData[slotId] = isArena and L_PetDuelStore:getPetDuelArenaFormationHeroGuid(slotId) or L_PetDuelStore:getPetDuelFormationHeroGuid(slotId)
    local skills = {}
    local srcSkills = isArena and L_PetDuelStore:getPetDuelArenaFormationHeroSkills(slotId) or L_PetDuelStore:getPetDuelFormationHeroSkills(slotId)
    for _, v in ipairs(srcSkills) do
      table.insert(skills, table.clone(v))
    end
    self.curFormationSkillData[slotId] = skills
  end
end

function this:revertArenaFormationSlotData(slot)
  local petUids = {}
  for _, v in ipairs(L_PetDuelStore:getPetDuelArenaFormationPetGuids(slot)) do
    table.insert(petUids, {
      is_trial = v.is_trial,
      id = v.id
    })
  end
  self.curFormationPetData[slot] = petUids
  self:refreshPlayerFormationInfo()
end

function this:initTrialFormation(slotId)
  local tpl = _kiBoDuelTpl:getTplById(self.levelId)
  if not tpl then
    errorf("kiBoDuelCfg is nil, levelId: " .. tostring(self.levelId))
    return
  end
  local petUids = {}
  local trialPets = _kiBoDuelTpl:getKiboList(tpl)
  for _, v in ipairs(trialPets) do
    table.insert(petUids, {is_trial = true, id = v})
  end
  if #trialPets < 8 then
    for i = 1, 8 - #trialPets do
      table.insert(petUids, {is_trial = false, id = 0})
    end
  end
  self.curFormationPetData[slotId] = petUids
  local trialRole = _kiBoDuelTpl:getTrialRole(tpl)
  local heroConfigId = L_GameUtil.getDefaultHeroId(L_PlayerStore:getSex())
  if not math.isEmpty(trialRole) then
    local trialRoleTpl = _heroInterimTpl:getTplById(trialRole)
    heroConfigId = _heroInterimTpl:getHeroId(trialRoleTpl)
  end
  self.curFormationHeroData[slotId] = heroConfigId
  local skills = {}
  for _, v in ipairs(_kiBoDuelTpl:getSkillList(tpl)) do
    table.insert(skills, table.clone(v))
  end
  self.curFormationSkillData[slotId] = skills
end

function this:initBlockFormation(slotId)
  local petUids = {}
  for _, v in ipairs(L_PetDuelStore:getPetDuelFormationPetGuids(slotId)) do
    table.insert(petUids, {
      is_trial = v.is_trial,
      id = v.id
    })
  end
  self.curFormationPetData[slotId] = petUids
  self.curFormationHeroData[slotId] = L_PetDuelStore:getPetDuelFormationHeroGuid(slotId)
  local skills = {}
  for _, v in ipairs(L_PetDuelStore:getPetDuelFormationHeroSkills(slotId)) do
    table.insert(skills, table.clone(v))
  end
  self.curFormationSkillData[slotId] = skills
end

function this:initModulePetBoxFilter()
  self.modules.modulePetBoxFilter:initPetBoxFilterModule(L_PetConst.PetBoxFilterEnums.PetDuel, function(selectBoxIndex)
    self:onRspPetBoxSelectCallBack(selectBoxIndex)
  end)
end

function this:setInitialArenaFormation()
  local skillInfos = self.levelId and L_PetDuelStore:getDefaultSkillInfos(self.levelId) or {}
  local slot = self.selectFormationSlotId
  local groupInfo = L_PetDuelStore:getPetDuelArenaFormationGroupInfo(slot)
  local index = groupInfo and groupInfo.lockSlot or 0
  L_PetDuelStore:req_setPetDuelArenaFormation(slot, L_PetDuelStore:getPetDuelArenaFormationPetGuids(slot), L_HeroStore:getDefaultHeroGuid(), skillInfos, self.levelId, index)
end

function this:setInitialFormation()
  local skillInfos = L_PetDuelStore:getDefaultSkillInfos(self.levelId)
  local info = L_PetDuelStore:getPetDuelFormationGroupInfo(L_PetDuelStore:getCurPetDuelFormationSlot())
  local index = info.lockSlot
  L_PetDuelStore:req_setPetDuelFormation(L_PetDuelStore:getCurPetDuelFormationSlot(), L_PetDuelStore:getPetDuelFormationPetGuids(), L_HeroStore:getDefaultHeroGuid(), skillInfos, self.levelId, index)
end

function this:refreshLockArenaFormationInfo(slotId)
  local curHeroGuid = L_PetDuelStore:getPetDuelArenaFormationHeroGuid(slotId)
  if curHeroGuid <= 0 and not self.isFailureJumpFormationLocked then
    self:setInitialArenaFormation()
  end
  local petUids = {}
  for _, v in ipairs(L_PetDuelStore:getPetDuelArenaFormationPetGuids(slotId)) do
    table.insert(petUids, {
      is_trial = v.is_trial,
      id = v.id
    })
  end
  self.curFormationPetData[slotId] = petUids
  self.curFormationHeroData[slotId] = L_PetDuelStore:getPetDuelArenaFormationHeroGuid(slotId)
end

function this:refreshLockFormationInfo(slotId)
  local curHeroGuid = L_PetDuelStore:getCurPetDuelFormationHeroGuid()
  if curHeroGuid <= 0 then
    self:setInitialFormation()
  end
  local petUids = {}
  for _, v in ipairs(L_PetDuelStore:getPetDuelFormationPetGuids(slotId)) do
    table.insert(petUids, {
      is_trial = v.is_trial,
      id = v.id
    })
  end
  self.curFormationPetData[slotId] = petUids
  local tpl = _kiBoDuelTpl:getTplById(self.levelId)
  local trialRole = _kiBoDuelTpl:getTrialRole(tpl)
  local heroConfigId = L_GameUtil.getDefaultHeroId(L_PlayerStore:getSex())
  heroConfigId = L_HeroStore:getDefaultHeroGuid()
  if not math.isEmpty(trialRole) then
    local trialRoleTpl = _heroInterimTpl:getTplById(trialRole)
    heroConfigId = _heroInterimTpl:getHeroId(trialRoleTpl)
  end
  self.curFormationHeroData[slotId] = heroConfigId
  local skills = {}
  for _, v in ipairs(L_PetDuelStore:getPetDuelFormationHeroSkills(slotId)) do
    table.insert(skills, table.clone(v))
  end
  self.curFormationSkillData[slotId] = skills
end

function this:refreshEmptyFormationInfo(slotId)
  local petUids = {}
  for i = 1, 8 do
    table.insert(petUids, {is_trial = false, id = 0})
  end
  self.curFormationPetData[slotId] = petUids
  local heroConfigId = L_HeroStore:getDefaultHeroGuid()
  self.curFormationHeroData[slotId] = heroConfigId
  self.curFormationSkillData[slotId] = L_PetDuelStore:getDefaultSkillInfos(self.levelId)
  self:saveFormationInfoNew()
end

function this:onRspPetBoxSelectCallBack(selectBoxIndex)
  self.selectPetBoxIndex = selectBoxIndex
  self:refreshLeftPetGrid()
  if self._petBoxGridInited and not self.bind.active_leftPetEmptyTip then
    self.bind.int_petGridFocusItemIndex = 1
  end
end

function this:refreshPetCostNum()
  if self.gameMode ~= L_PetConst.PetDuelGameType.Arena then
    return
  end
  local arenaNumModule = self.modules and self.modules.module_kiboDuelArenaNum
  if not arenaNumModule then
    return
  end
  local num = L_PetDuelStore:calKiboDuelFormationCost(self.curFormationPetData[self.selectFormationSlotId])
  local maxNum = _gameConstTpl:getData("KIBO_DUEL_ARENA_MODE_COST_LIMIT", L_Const.GameTplType.int)
  local ret = num > maxNum
  local curNum = arenaNumModule:getCurNum() or 0
  if maxNum >= curNum and ret then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_08"))
  end
  arenaNumModule:setCurNum(num)
  self.bind.active_savePetEdit = not ret
  self.bind.active_savePetEditGrey = ret
  self.bind.txt_savePetEditTip = L_WordsTpl:getValue("ui_kiboDuel_08")
end

function this:refreshPlayerCardBack()
  local curFormationPetGuids = self.curFormationPetData[self.selectFormationSlotId]
  for i, v in ipairs(self.modules.list_playerPetFormation) do
    local module = v
    module:refreshBackImg_Out(curFormationPetGuids[i].id)
  end
end

function this:getPlayerFormationPetList()
  local petItems = self._formationPetItemsPool
  if not petItems then
    petItems = {}
    for i = 1, 8 do
      petItems[i] = {}
    end
    self._formationPetItemsPool = petItems
  end
  local curFormationPetGuids = self.curFormationPetData[self.selectFormationSlotId]
  self:refreshPetCostNum()
  for i = 1, #curFormationPetGuids do
    local info = curFormationPetGuids[i]
    local isOwn = false
    if L_PetStore.isOwnPet then
      isOwn = L_PetStore:isOwnPet(info.id)
    else
      isOwn = L_PetStore:getPetItem(info.id) ~= nil
    end
    if info.id > 0 and not info.is_trial and not isOwn then
      info.id = 0
    end
  end
  local curNameList = L_PetDuelStore:getPetName(curFormationPetGuids)
  local curRepeatParamList = L_PetDuelStore:getRepeatPetParam(curFormationPetGuids)
  for i = 1, 8 do
    local info = curFormationPetGuids[i]
    local item = petItems[i]
    item.slotId = i
    item.selectSlotId = self.selectSlotId
    item.petGuid = info.id
    item.is_trial = info.is_trial
    item.isForbidden = not L_PetDuelStore:checkPetValid(info, self.levelId) or curRepeatParamList[i] and self.gameMode == L_PetConst.PetDuelGameType.Arena and _gameConstTpl:getData("KIBO_DUEL_PVP_SAME_CARD", L_Const.GameTplType.int) == 0
    item.petName = curNameList[i]
  end
  return petItems
end

function this:getTeachPlayerFormationPetList()
  local petItems = self._teachPetItemsPool
  if not petItems then
    petItems = {}
    for i = 1, 8 do
      petItems[i] = {}
    end
    self._teachPetItemsPool = petItems
  end
  local cfg = _kiBoDuelTpl:getTplById(self.levelId)
  local trialPetCfgIds = _kiBoDuelTpl:getKiboList(cfg)
  local count = #trialPetCfgIds
  for i = 1, 8 do
    local item = petItems[i]
    item.isForbidden = false
    item.slot = i
    item.trialPetCfgId = i <= count and trialPetCfgIds[i] or nil
    item.petGuid = 0
    item.isTeachMode = true
  end
  return petItems
end

function this:refreshPlayerFormationInfo()
  local petItems
  if self.mode == L_PetConst.PetDuelFormationType.Teach then
    petItems = self:getTeachPlayerFormationPetList()
  else
    petItems = self:getPlayerFormationPetList()
  end
  if self.isFormationPage then
    self:stampFormationItemMode(petItems, FormationTypeEnum.EDIT)
    L_ProfilerUtil.BeginSample("refreshPlayerFormationInfo.listFormation_refresh")
    local forceFormation = self._lastFormationPage == false
    self:refreshFixedCellList(self.bind.list_playerPetFormation, petItems, forceFormation)
    L_ProfilerUtil.EndSample()
  elseif not self.isSubFormation then
    self:stampFormationItemMode(petItems, FormationTypeEnum.PREPARE)
    L_ProfilerUtil.BeginSample("refreshPlayerFormationInfo.listMain_refresh")
    local forcePrepare = self._lastFormationPage == true
    self:refreshFixedCellList(self.bind.list_playerPetMain, petItems, forcePrepare)
    L_ProfilerUtil.EndSample()
  end
  self._lastFormationPage = self.isFormationPage
end

function this:refreshFixedCellList(bindList, items, forceRebuild)
  if not forceRebuild then
    local currentCount = #bindList
    local itemCount = #items
    if currentCount == itemCount then
      for i = 1, itemCount do
        bindList:change(i, items[i])
      end
      return
    end
  end
  bindList:clear()
  bindList:insert_array(items)
end

function this:stampFormationItemMode(petItems, formationType)
  local cellMode, callback, callback_remove, onSelectedCallback, pointEnterCallback, pointExitCallback
  if formationType == FormationTypeEnum.PREPARE then
    cellMode = L_PetConst.PetDuelEntranceCellMode.PrepareSelf
    callback = self._onClick_prepareFormation
    callback_remove = false
    onSelectedCallback = false
    pointEnterCallback = false
    pointExitCallback = false
  else
    cellMode = L_PetConst.PetDuelEntranceCellMode.FormationSlot
    callback = self._onClick_editFormation
    callback_remove = self._onClick_removeFromFormation
    onSelectedCallback = self._onSelected_formationPet or false
    pointEnterCallback = self._onPointEnterPetCellHandler
    pointExitCallback = self._onPointExitPetCellHandler
  end
  for i = 1, #petItems do
    local item = petItems[i]
    item.cellMode = cellMode
    item.callback = callback
    item.callback_remove = callback_remove
    item.onSelectedCallback = onSelectedCallback
    item.pointEnterCallback = pointEnterCallback
    item.pointExitCallback = pointExitCallback
  end
end

function this:changePetFormation(dstPetUid, isTrial)
  local dstSlot = self:getPetSlot(dstPetUid, isTrial)
  if _kiBoDuelTpl:isKiboLock(self.levelId) then
    local info = L_PetDuelStore:getPetDuelArenaFormationGroupInfo(L_PetDuelStore:getCurPetDuelArenaFormationSlot())
    if info ~= nil and self.selectSlotId <= info.lockSlot then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_duel_cannt_formation"))
      return
    end
    if 0 < dstSlot and info ~= nil and dstSlot <= info.lockSlot then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_duel_cannt_formation"))
      return
    end
  end
  local curSelectUid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
  local curSelectIsTrial = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].is_trial
  self.isBlankSlot = curSelectUid <= 0
  self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id = dstPetUid
  self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].is_trial = isTrial
  if 0 < dstSlot then
    self.curFormationPetData[self.selectFormationSlotId][dstSlot].id = curSelectUid
    self.curFormationPetData[self.selectFormationSlotId][dstSlot].is_trial = curSelectIsTrial
  end
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_Qibo_SelectUp")
  self:_refreshFormationListUI()
end

function this:changePetFormationFromDrag(fromPetGuid, fromSlotId, fromIsTrial, toPetSlotId)
  if _kiBoDuelTpl:isKiboLock(self.levelId) then
    local info = L_PetDuelStore:getPetDuelArenaFormationGroupInfo(L_PetDuelStore:getCurPetDuelArenaFormationSlot())
    if info ~= nil and toPetSlotId <= info.lockSlot then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_duel_cannt_formation"))
      return
    end
    if 0 < fromSlotId and info ~= nil and fromSlotId <= info.lockSlot then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_duel_cannt_formation"))
      return
    end
  end
  local toPetUid = self.curFormationPetData[self.selectFormationSlotId][toPetSlotId].id
  local toPetIsTrial = self.curFormationPetData[self.selectFormationSlotId][toPetSlotId].is_trial
  local curPetSlotId = self:getPetSlot(fromPetGuid, fromIsTrial)
  self.isBlankSlot = toPetUid <= 0
  self.curFormationPetData[self.selectFormationSlotId][toPetSlotId].id = fromPetGuid
  self.curFormationPetData[self.selectFormationSlotId][toPetSlotId].is_trial = fromIsTrial
  if 0 < curPetSlotId then
    self.curFormationPetData[self.selectFormationSlotId][curPetSlotId].id = toPetUid
    self.curFormationPetData[self.selectFormationSlotId][curPetSlotId].is_trial = toPetIsTrial
  end
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_Qibo_SelectUp")
  self:_refreshFormationListUI()
end

function this:_refreshFormationListUI()
  self:refreshPetCostNum()
  local curFormationPetGuids = self.curFormationPetData[self.selectFormationSlotId]
  local curNameList = L_PetDuelStore:getPetName(curFormationPetGuids)
  local curRepeatParamList = L_PetDuelStore:getRepeatPetParam(curFormationPetGuids)
  local isFound = false
  for i = self.selectSlotId, 8 do
    if curFormationPetGuids[i].id <= 0 and self.isBlankSlot then
      self.selectSlotId = i
      isFound = true
      break
    end
  end
  if not isFound then
    for i = 1, self.selectSlotId do
      if curFormationPetGuids[i].id <= 0 and self.isBlankSlot then
        self.selectSlotId = i
        break
      end
    end
  end
  local scratch = self._scratchFormation
  if not scratch then
    scratch = {}
    self._scratchFormation = scratch
  end
  for i = 1, #self.bind.list_playerPetFormation do
    local isForbidden = not L_PetDuelStore:checkPetValid(curFormationPetGuids[i], self.levelId) or curRepeatParamList[i] and self.gameMode == L_PetConst.PetDuelGameType.Arena and _gameConstTpl:getData("KIBO_DUEL_PVP_SAME_CARD", L_Const.GameTplType.int) == 0
    scratch.selectSlotId = self.selectSlotId
    scratch.petGuid = curFormationPetGuids[i].id
    scratch.is_trial = curFormationPetGuids[i].is_trial
    scratch.isForbidden = isForbidden
    scratch.petName = curNameList[i]
    self.bind.list_playerPetFormation:change(i, scratch)
  end
  if self._refreshRightBottomCutsGroup then
    self:_refreshRightBottomCutsGroup()
  end
end

function this:refreshLeftPetGridLit()
  local petList = self:getCurPetList()
  local scratch = self._scratchGridLit
  if not scratch then
    scratch = {}
    self._scratchGridLit = scratch
  end
  for i, v in ipairs(petList) do
    scratch.petGuid = v.id
    scratch.is_trial = v.is_trial
    scratch.slotId = self:getPetSlot(v.id, v.is_trial)
    scratch.selectSlotId = self.selectSlotId
    self.bind.leftPetGrid:change(i, scratch)
  end
  if self._refreshLeftBottomCutsGroup then
    self:_refreshLeftBottomCutsGroup()
  end
end

function this:refreshLeftPetGrid()
  if self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId] == nil then
    return
  end
  self:refreshPetCostNum()
  local curSelectPetGuid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
  local isTrial = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].is_trial
  local petList = self:getCurPetList()
  local petCount = #petList
  self.bind.active_leftList_Tips = 0 < petCount
  self.bind.active_leftList_GridPet = 0 < petCount
  self.bind.active_leftPetEmptyTip = petCount < 1
  if self._refreshLeftBottomCutsGroup then
    self:_refreshLeftBottomCutsGroup(false)
  end
  if curSelectPetGuid <= 0 and petCount < 1 then
    return
  end
  local petItems = self._petItemsPool
  if not petItems then
    petItems = {}
    self._petItemsPool = petItems
  end
  for i = petCount + 1, #petItems do
    petItems[i] = nil
  end
  for i, v in ipairs(petList) do
    local item = petItems[i]
    if not item then
      item = {}
      petItems[i] = item
    end
    item.petGuid = v.id
    item.is_trial = v.is_trial
    item.slotId = self:getPetSlot(v.id, v.is_trial)
    item.selectSlotId = self.selectSlotId
    item.callback = self._onClick_select
    item.callback_remove = self._onClick_remove
    item.onSelectedCallback = self._onSelected_leftPet or false
    item.pointEnterCallback = self._onPointEnterPetCellHandler
    item.pointExitCallback = self._onPointExitPetCellHandler
    item.cellMode = L_PetConst.PetDuelEntranceCellMode.FormationPetPool
    item.isForbidden = not L_PetDuelStore:checkPetValid(v, self.levelId)
  end
  L_ProfilerUtil.BeginSample("refreshLeftPetGrid.listInsert")
  self.bind.leftPetGrid:clear()
  self.bind.leftPetGrid:insert_array(petItems)
  L_ProfilerUtil.EndSample()
end

function this:getPetSlot(id, isTrial)
  if id <= 0 then
    return -1
  end
  for index, info in ipairs(self.curFormationPetData[self.selectFormationSlotId]) do
    if id == info.id and not info.is_trial == not isTrial then
      return index
    end
  end
  return -1
end

function this:getCurPetList()
  local petList = {}
  if self.levelType == L_Const.kiBoDuelLevelType.system or self.levelType == L_Const.kiBoDuelLevelType.mix then
    local systemKiBoList = _kiBoDuelTpl:getKiboList(self.kiBoDuelCfg)
    for i = 1, #systemKiBoList do
      table.insert(petList, {
        is_trial = true,
        id = systemKiBoList[i]
      })
    end
  end
  if self._isPetBoxMode then
    local petBoxList = L_PetStore:getPetBoxList(self.selectPetBoxIndex)
    if not table.isEmpty(petBoxList) then
      for _, v in ipairs(petBoxList) do
        if 0 < v then
          local pet = L_PetStore:getPetItem(v)
          if not table.isEmpty(pet) then
            table.insert(petList, {is_trial = false, id = v})
          end
        end
      end
    end
  elseif not table.isEmpty(self._petTotalDataList) then
    for _, v in pairs(self._petTotalDataList) do
      if 0 < v.guid then
        local pet = L_PetStore:getPetItem(v.guid)
        if not table.isEmpty(pet) then
          table.insert(petList, {
            is_trial = false,
            id = v.guid
          })
        end
      end
    end
  end
  return petList
end

function this:applyFormationSlot()
  if self.gameMode == L_PetConst.PetDuelGameType.Battle then
    if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
      return
    end
    L_PetDuelStore:req_setPetCurDuelFormation(self.selectFormationSlotId)
  elseif self.gameMode == L_PetConst.PetDuelGameType.Arena then
    if AzurWorld.formationMgr:GetFormation(FORMATION_TYPE_KIBO_DUEL_ARENA, self.selectFormationSlotId) == nil then
      if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot then
        self:saveFormationInfoNew()
      else
        self:setInitialArenaFormation()
      end
    end
    L_PetDuelStore:req_setPetCurDuelArenaFormation(self.selectFormationSlotId)
  end
end

function this:saveFormationInfoNew(isChangeHero)
  if self.gameMode == L_PetConst.PetDuelGameType.Battle then
    if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
      return
    end
    local info = L_PetDuelStore:getPetDuelFormationGroupInfo(self.selectFormationSlotId)
    local index = info.lockSlot
    L_PetDuelStore:req_setPetDuelFormation(self.selectFormationSlotId, self.curFormationPetData[self.selectFormationSlotId], self.curFormationHeroData[self.selectFormationSlotId], self.curFormationSkillData[self.selectFormationSlotId], self.levelId, index)
    C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(handler(self, self.escHandle))
  elseif self.gameMode == L_PetConst.PetDuelGameType.Arena then
    if not isChangeHero or self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot then
      local groupInfo = L_PetDuelStore:getPetDuelArenaFormationGroupInfo(self.selectFormationSlotId)
      local index = groupInfo.lockSlot
      L_PetDuelStore:req_setPetDuelArenaFormation(self.selectFormationSlotId, self.curFormationPetData[self.selectFormationSlotId], self.curFormationHeroData[self.selectFormationSlotId], self.curFormationSkillData[self.selectFormationSlotId], self.levelId, index)
    else
      if self.curFormationHeroData[self.selectFormationSlotId] == L_PetDuelStore:getPetDuelArenaFormationHeroGuid(self.selectFormationSlotId) then
        return
      end
      for slotId = 1, MaxFormationNum do
        self.curFormationHeroData[slotId] = self.curFormationHeroData[self.selectFormationSlotId]
        L_PetDuelStore:req_setPetDuelArenaFormation(slotId, self.curFormationPetData[slotId], self.curFormationHeroData[slotId], self.curFormationSkillData[slotId], self.levelId, 0)
      end
    end
  end
end

function this:checkSlotCanEdit(slot)
  local info = L_PetDuelStore:getPetDuelArenaFormationGroupInfo(L_PetDuelStore:getCurPetDuelArenaFormationSlot())
  if info ~= nil and slot <= info.lockSlot and 0 < slot then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_duel_cannt_formation"))
    return false
  end
  return true
end

function this:onBtnCancelFormation(slotId)
  if not self:checkCanEditFormation() then
    return
  end
  if _kiBoDuelTpl:isKiboLock(self.levelId) and not self:checkSlotCanEdit(slotId) then
    return
  end
  self.selectSlotId = slotId
  self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id = 0
  self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].is_trial = false
  self:refreshPetCostNum()
  local curFormationPetGuids = self.curFormationPetData[self.selectFormationSlotId]
  local curNameList = L_PetDuelStore:getPetName(curFormationPetGuids)
  local curRepeatParamList = L_PetDuelStore:getRepeatPetParam(curFormationPetGuids)
  for i = 1, #self.bind.list_playerPetFormation do
    local isForbidden = not L_PetDuelStore:checkPetValid(curFormationPetGuids[i], self.levelId) or curRepeatParamList[i] and self.gameMode == L_PetConst.PetDuelGameType.Arena and _gameConstTpl:getData("KIBO_DUEL_PVP_SAME_CARD", L_Const.GameTplType.int) == 0
    self.bind.list_playerPetFormation:change(i, {
      selectSlotId = self.selectSlotId,
      petGuid = curFormationPetGuids[i].id,
      is_trial = curFormationPetGuids[i].is_trial,
      isForbidden = isForbidden,
      petName = curNameList[i]
    })
  end
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_Qibo_SelectDown")
  self:refreshLeftPetGridLit()
  if self._onGamepadFormationSlotCleared then
    self:_onGamepadFormationSlotCleared()
  end
end

function this:onBtnChangeFormation(index)
  if self.isPlayingAnimation then
    return
  end
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot then
    return
  end
  
  local function switchFormation()
    self.bindComponents.CardListRootAnim:Stop()
    self.bindComponents.CardListRootAnim:Play("anim_PetDuelMain_CardListRoot_switch")
    self.bind.active_blockClickWhenAnimation = true
    if self.selectFormationSlotId + index < 1 then
      self.selectFormationSlotId = MaxFormationNum
    elseif self.selectFormationSlotId + index > MaxFormationNum then
      self.selectFormationSlotId = 1
    else
      self.selectFormationSlotId = self.selectFormationSlotId + index
    end
    self:refreshPlayerCardBack()
    L_AudioUtil.playSound("Play_SFX_System_QiboBattle_04_SetupCard_Switch")
    Timer.once(0.066, function()
      self:repeatCheck()
      self:refreshCurSlotFormationInfo()
      if self._petPropertyModule then
        self._petPropertyModule:showModuleInfo(false)
      end
      self:refreshLeftPetGridLit()
      if self._onGamepadFormationSwitched then
        self:_onGamepadFormationSwitched()
      end
    end, self, self.gameObject)
    Timer.once(0.5, function()
      self.bindComponents.CardListRootAnim:Play("anim_PetDuelMain_CardListRoot_reset")
      self.bind.active_blockClickWhenAnimation = false
    end, self, self.gameObject)
  end
  
  if self.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkCostCondition(self.curFormationPetData[self.selectFormationSlotId]) then
    self:showCostConfirmTips(function()
      self:revertArenaFormationSlotData(self.selectFormationSlotId)
      switchFormation()
    end)
  else
    self:saveFormationInfoNew()
    switchFormation()
  end
end

function this:onBtnPageLeft()
  L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Switch")
  self.selectPetBoxIndex = self.selectPetBoxIndex - 1
  self.modules.modulePetBoxFilter:changeIndexOutside(self.selectPetBoxIndex)
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
end

function this:onBtnPageRight()
  L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Switch")
  self.selectPetBoxIndex = self.selectPetBoxIndex + 1
  self.modules.modulePetBoxFilter:changeIndexOutside(self.selectPetBoxIndex)
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
end

function this:onPointEnterPetCell(cell)
  if not L_DeviceTpl:getIsPc() then
    return
  end
  if cell.bind.is_trial then
    return
  end
  self:showPetProperty(cell:getRaycastGo(), cell.bind.petGuid)
end

function this:onPointExitPetCell(cell)
  if not L_DeviceTpl:getIsPc() then
    return
  end
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
end

function this:configTouch(operator)
  self.onUITouchHandle = self.onUITouchHandle or L_CommonUtil.handle(self.onUI_touchHandle, self)
  self.onUIClickHandle = self.onUIClickHandle or L_CommonUtil.handle(self.onUI_clickHandle, self)
  self.onUIDragHandle = self.onUIDragHandle or L_CommonUtil.handle(self.onUI_dragHandle, self)
  self.onUIDragEndHandle = self.onUIDragEndHandle or L_CommonUtil.handle(self.onUI_dragEndHandle, self)
  C_ScreenTouch.OnUI_LongTapStart(operator, self.onUITouchHandle)
  C_ScreenTouch.OnUI_LongTapEnd(operator, self.onUIClickHandle)
  C_ScreenTouch.OnUI_Drag(operator, self.onUIDragHandle)
  C_ScreenTouch.OnUI_DragEnd(operator, self.onUIDragEndHandle)
end

function this:getHoldInfo(go)
  for i, v in ipairs(self.modules.list_playerPetFormation) do
    local module = v
    if module:getRaycastGo() == go then
      return module.bind.petGuid, module.bind.is_trial, module.bind.slotId, module.bind.cellMode
    end
  end
  for i, v in ipairs(self.modules.leftPetGrid) do
    local module = v
    if module:getRaycastGo() == go then
      return module.bind.petGuid, module.bind.is_trial, module.bind.slotId, module.bind.cellMode
    end
  end
end

function this:onUI_clickHandle(gesture)
  if not self.isBind or not self.bindComponents then
    return
  end
  if not math.isEmpty(self.bindComponents.rect_drag) then
    self:onUI_dragEndHandle(gesture)
  end
  return
end

function this:onUI_touchHandle(gesture)
  if not self.isBind or not self.bindComponents then
    return
  end
  if self.bindComponents.rect_drag.gameObject.activeSelf == true then
    return
  end
  if not self.bind.active_petEdit then
    return
  end
  if not self:checkCanEditFormation() then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  local go = gesture.go
  self.fingerId = gesture.fingerId
  local holdGuid, holdIsTrial, holdSlotId, holdCellMode = self:getHoldInfo(go)
  if math.isEmpty(holdGuid) then
    return
  end
  local touchPos = L_Vector3.screenToLocalInRectangle(self.bindComponents.rect_content, gesture.position)
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Click_Hold")
  L_FlyMsgManager:startLongPress(gesture, 0.3, function()
    if not self:checkSlotCanEdit(holdSlotId) then
      return
    end
    self.isDrag = true
    self._holdGuid, self._holdIsTrial, self._holdSlotId, self._holdCellMode = holdGuid, holdIsTrial, holdSlotId, holdCellMode
    L_Vector3.setAnchored(self.bindComponents.rect_drag, touchPos)
    self:showDragImg(true, holdGuid, holdIsTrial, holdGuid)
  end)
end

function this:onUI_dragHandle(gesture)
  if not self.isBind or not self.bindComponents then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  local touchPos = L_Vector3.screenToLocalInRectangle(self.bindComponents.rect_content, gesture.position)
  L_Vector3.setAnchored(self.bindComponents.rect_drag, touchPos)
end

function this:onUI_dragEndHandle(gesture)
  if not self.isBind or not self.bindComponents then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  if gesture.fingerId ~= self.fingerId then
    return
  end
  local go = gesture:GetCurrentFirstPickedUIElement()
  if not math.isEmpty(self._holdGuid) and go ~= nil then
    local holdGuid, holdIsTrail, holdSlotId, holdCellMode = self:getHoldInfo(go)
    if holdGuid == self._holdGuid or holdSlotId == self._holdSlotId then
      self:endDrag()
      return
    end
    if math.isEmpty(holdSlotId) then
      self:endDrag()
      return
    end
    if holdCellMode == L_PetConst.PetDuelEntranceCellMode.FormationPetPool then
      self:endDrag()
      return
    end
    if self._holdSlotId <= 0 and self.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkKiboRepeat(self._holdIsTrial, self._holdGuid, holdSlotId, self.curFormationPetData[self.selectFormationSlotId]) then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_11"))
      self:endDrag()
      return
    end
    self:handleDragEffect(self._holdGuid, self._holdSlotId, self._holdIsTrial, holdGuid, holdSlotId)
    self:endDrag()
  else
    self:endDrag()
  end
end

function this:showDragImg(isShow, holdGuid, holdIsTrial, holdSlotId)
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  if isShow then
    if self._petPropertyModule then
      self._petPropertyModule:showModuleInfo(false)
    end
    self.bindComponents.rect_drag.gameObject:ActiveTrans(true)
    self:changeDragCardInfo(holdGuid, holdIsTrial)
    self.bindComponents.scroll_petGrid.enabled = false
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_PickUp")
    for i, module in ipairs(self.modules.list_playerPetFormation) do
      if module.bind.petGuid == holdGuid and module.isBind then
        module:setIsDragging(true, true)
      else
        module:setIsDragging(true, false)
      end
    end
    for i, module in ipairs(self.modules.leftPetGrid) do
      if module.isBind then
        if module.bind.petGuid == holdGuid then
          module:setIsDragging(true, true)
        else
          module:setIsDragging(true, false)
        end
      end
    end
  else
    self:endDrag()
  end
end

function this:changeDragCardInfo(_petGuid, _isTrial)
  if 0 < _petGuid then
    local isForbidden = not L_PetDuelStore:checkPetValid({id = _petGuid, is_trial = _isTrial}, self.levelId)
    isForbidden = false
    self.modules.module_DragKiboCard:initData({
      petGuid = _petGuid,
      is_trial = _isTrial,
      slotId = self:getPetSlot(_petGuid, _isTrial),
      cellMode = L_PetConst.PetDuelEntranceCellMode.FormationSlot,
      isForbidden = isForbidden
    })
  end
end

function this:handleDragEffect(fromGuid, fromSlotId, fromIsTrial, toGuid, toSlotId)
  self:changePetFormationFromDrag(fromGuid, fromSlotId, fromIsTrial, toSlotId)
  self:refreshLeftPetGridLit()
  L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Drop")
end

function this:endDrag()
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  if not self.isDrag then
    return
  end
  self._holdGuid, self._holdSlotId, self._holdIsTrial, self._holdCellMode, self.fingerId = nil, nil, nil, nil, nil
  self.isDrag = false
  if not math.isEmpty(self.bindComponents.rect_drag) then
    self.bindComponents.rect_drag.gameObject:ActiveTrans(false)
  end
  self.bindComponents.scroll_petGrid.enabled = true
  for i, module in ipairs(self.modules.list_playerPetFormation) do
    if module.isBind then
      module:setIsDragging(false, false)
    end
  end
  for i, module in ipairs(self.modules.leftPetGrid) do
    if module.isBind then
      module:setIsDragging(false, false)
    end
  end
  self:killAutoDragTimer()
end

function this:createAutoDragTimer(index)
  self:killAutoDragTimer()
  local value = index == 1 and 1 or -1
  self.autoDragTimer = Timer.repeated(1.1, function()
    self:clearFilter()
    self.bind.snapToItemIndex = self.realIndex + value
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Switch")
  end, self)
end

function this:killAutoDragTimer()
  if self.autoDragTimer then
    Timer.remove(self.autoDragTimer)
    self.autoDragTimer = nil
  end
end

function this:showPetProperty(go, guid)
  local mod = self:_ensurePetPropertyModule()
  mod:HideBattleSkillDetail()
  mod:HidePetSkillTagInfo()
  mod:showModuleInfo(true, guid, true)
  mod.bind.arrowActive = false
  if self._refreshRightBottomCutsGroup then
    self:_refreshRightBottomCutsGroup()
  end
  if self._refreshLeftBottomCutsGroup then
    self:_refreshLeftBottomCutsGroup()
  end
end

function this:onClosePetBox()
  self:refreshLeftPetGrid()
  self:initModulePetBoxFilter()
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
  for i, module in ipairs(self.modules.list_playerPetFormation) do
    module:refreshView()
  end
  self:repeatCheck()
  self:refreshCurSlotFormationInfo()
end

function this:repeatCheck()
  local bRepeat = false
  local curRepeatParamList = L_PetDuelStore:getRepeatPetParam(self.curFormationPetData[self.selectFormationSlotId])
  local noSameCard = self.gameMode == L_PetConst.PetDuelGameType.Arena and _gameConstTpl:getData("KIBO_DUEL_PVP_SAME_CARD", L_Const.GameTplType.int) == 0
  if noSameCard then
    for i = 1, 8 do
      if curRepeatParamList[i] then
        bRepeat = true
        self.curFormationPetData[self.selectFormationSlotId][i] = {is_trial = false, id = 0}
      end
    end
  end
  return bRepeat
end

function this:getValidPetNum(petIds)
  if not petIds then
    return 0
  end
  local num = 0
  for _, v in ipairs(petIds) do
    if 0 < v.id then
      num = num + 1
    end
  end
  return num
end

function this:checkSkillUsable()
  local curSkillInfo = self.curFormationSkillData[self.selectFormationSlotId]
  for _, v in ipairs(curSkillInfo) do
    if not L_PetDuelStore:checkSkillCanUse(self.levelId, v.skill_id) then
      L_FlyMsgManager:showNormalMsgByKey("notice_pagePetPrepareDuel_04")
      return false
    end
  end
  return true
end

function this:showCostConfirmTips(confimCallback, closeCallback)
  local data = {
    txtTitle = L_WordsTpl:getValue("ui_kiboDuel_09"),
    txtContent = L_WordsTpl:getValue("ui_kiboDuel_10"),
    closeCallback = function()
      if closeCallback ~= nil then
        closeCallback()
      end
    end,
    confirmCallback = function()
      if confimCallback ~= nil then
        confimCallback()
      end
    end
  }
  L_GameUtil.showCommonTip(data)
end

function this:handleSaveConfirm(closeCallBack)
  local saveSlot = self.selectFormationSlotId
  local isSame = L_PetDuelStore:checkArenaFormationChange(saveSlot, self.curFormationPetData[self.selectFormationSlotId], self.curFormationHeroData[self.selectFormationSlotId], self.curFormationSkillData[self.selectFormationSlotId])
  if isSame then
    self:onEditFormation(false, true)
    return false
  else
    local data = {
      txtContent = L_WordsTpl:getValue("notice_option_secondconfirm"),
      txtCancel = L_WordsTpl:getValue("ui_kibo_duel_giveup"),
      txtConfirm = L_WordsTpl:getValue("ui_kibo_duel_save"),
      closeCallback = function()
        if closeCallBack ~= nil then
          closeCallBack()
        end
      end,
      confirmCallback = function()
        self:onEditFormation(false)
      end,
      cancelCallback = function()
        local petUids = {}
        if self.gameMode == L_PetConst.PetDuelGameType.Arena then
          for _, v in ipairs(L_PetDuelStore:getPetDuelArenaFormationPetGuids(self.selectFormationSlotId)) do
            table.insert(petUids, {
              is_trial = v.is_trial,
              id = v.id
            })
          end
        elseif self.gameMode == L_PetConst.PetDuelGameType.Battle then
          for _, v in ipairs(L_PetDuelStore:getPetDuelFormationPetGuids(self.selectFormationSlotId)) do
            table.insert(petUids, {
              is_trial = v.is_trial,
              id = v.id
            })
          end
        end
        self.curFormationPetData[self.selectFormationSlotId] = petUids
        self:refreshPlayerFormationInfo()
        self:onEditFormation(false, true)
      end
    }
    L_GameUtil.showCommonTip(data)
    return true
  end
end

return this
