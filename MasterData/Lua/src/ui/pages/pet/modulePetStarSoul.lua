local this = class("modulePetStarSoul", G_UIModuleBase)
local _petTpl = L_GameTpl:getPetTpl()
local _petStarSoulTpl = L_GameTpl:getPetStarSoulTpl()
local StageImgPath = "UI/Atlas/HeroTalentRankNum/tex_role_talent_bg_numA0%s.png"
local MAXSTAGE = 5

function this.bind()
  return {
    isActive = true,
    txtConditionTip = "",
    imgLv = "",
    imgLv2 = "",
    txtStage2 = "",
    txtStage = "",
    conditionActive = false,
    btnUpgrade = L_Const.ModuleInfo.ModuleBtn,
    btnGoUpgrade = L_Const.ModuleInfo.ModuleBtn,
    petStageList = {
      moduleName = "pages/Pet/cellPetStageItem"
    },
    petStageNodeList = {
      moduleName = "pages/Pet/cellPetStageItem"
    },
    modulePetAttrUp = {
      moduleName = "pages/Pet/modulePetAttrUp"
    },
    modulePetSkillUp = {
      moduleName = "pages/Pet/modulePetSkillUp"
    },
    module_cellPixel = {
      moduleName = "Pages/Pet/cellPetStarSoul"
    },
    costList = L_Const.ModuleInfo.CellIconBag,
    costActive = true,
    stageActive = true,
    stageNodeActive = true,
    btnUpgradeActive = true,
    btnGoUpgradeActive = false,
    topActive = true,
    bottomActive = true,
    maxlvActive = false,
    baseInfoActive = false,
    specialActive = false,
    groupBottomActive = true,
    previewActive = false,
    preBtnActive = false,
    nextBtnActive = false,
    skillActive = false,
    attrActive = false,
    lineActive = false,
    active_fullStage = false,
    cellPetStage4 = nil,
    cellPetStage5 = nil,
    cellPetStage2 = nil,
    cellPetStage1 = nil,
    cellPetStage3 = nil,
    cellPetStage2_1 = nil,
    cellPetStage1_1 = nil,
    cellPetStage3_1 = nil,
    cellPetStage4_1 = nil,
    cellPetStage5_1 = nil,
    rect_cellDecline_1 = nil,
    rect_cellDecline_2 = nil,
    rot_cellDecline_1 = nil,
    rot_cellDecline_2 = nil,
    active_cellDecline_1 = nil,
    active_cellDecline_2 = nil,
    active_cellDecline_3 = nil,
    singleStageActive = false,
    fxActive = false,
    fxMaxLvActive = false,
    fxUnMaxLvActive = false,
    fxStarUpActive = false,
    fxLevelupActive = false
  }
end

function this.methods()
  return {}
end

function this:open()
  self.isPlayAniming = false
  self._bgLoopStage = nil
  self._pixelIconModule = self.modules.module_pixelIcon
  self._onBagNumChangeHandle = handler(self, self.refreshItemCost)
  C_BagEvent.instance:Listen(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshStarSoul, self.onRefreshStarSoul, self)
  self._costPoolInited = false
end

function this:close()
  C_BagEvent.instance:Cancel(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshStarSoul, self.onRefreshStarSoul)
  self._starSoulUpgrading = nil
  self._costPoolInited = false
  self.petGuid = nil
  self:clearTimer()
end

function this:refreshSubMobule(starSoulTpl)
  local oldSkillActive = self.bind.skillActive
  if not self.isMaxLv then
    if self.isSkillUpgrade then
      self.modules.modulePetSkillUp:setShowPetGuid(self.petGuid)
      self.modules.modulePetSkillUp:refreshUI(false, self.isMaxLv)
      self.bind.skillActive = true
      self.bind.attrActive = false
    else
      local nextStarSoulTpl = _petStarSoulTpl:getNextTpl(starSoulTpl)
      self.modules.modulePetAttrUp:setShowPetGuid(self.petGuid)
      self.modules.modulePetAttrUp:refreshUI(nextStarSoulTpl, self.isMaxLv)
      self.bind.skillActive = false
      self.bind.attrActive = true
    end
  else
    self.modules.modulePetSkillUp:setShowPetGuid(self.petGuid)
    self.modules.modulePetSkillUp:refreshUI(false, self.isMaxLv)
    local nextStarSoulTpl = _petStarSoulTpl:getNextTpl(starSoulTpl)
    self.modules.modulePetAttrUp:setShowPetGuid(self.petGuid)
    self.modules.modulePetAttrUp:refreshUI(nextStarSoulTpl, self.isMaxLv)
    self.bind.skillActive = true
    self.bind.attrActive = true
  end
  self:refreshScrollViewRect()
  if oldSkillActive and not self.bind.skillActive then
    self:refreshNavigationArea()
  end
end

function this:refreshScrollViewRect()
  if L_DeviceTpl:getIsMobile() then
    local rectScrollView = self.bindComponents.rectScrollView
    if not rectScrollView then
      return
    end
    if self.bind.skillActive and self.bind.attrActive then
      local pos = rectScrollView.anchoredPosition
      rectScrollView.anchoredPosition = C_Vector2(pos.x, 105.5)
      local size = rectScrollView.sizeDelta
      rectScrollView.sizeDelta = C_Vector2(size.x, 385)
    else
      local pos = rectScrollView.anchoredPosition
      rectScrollView.anchoredPosition = C_Vector2(pos.x, 160)
      local size = rectScrollView.sizeDelta
      rectScrollView.sizeDelta = C_Vector2(size.x, 274)
    end
  end
end

function this:setShowPetGuid(petGuid)
  if petGuid ~= nil and self.petGuid ~= petGuid then
    self.bindComponents.animation:Play("anim_modulePetStarSoul_show")
  end
  self.petGuid = petGuid
  self.bind.fxStarUpActive = false
  self.bind.fxLevelupActive = false
  self.modules.module_cellPixel:setPetDataContent(petGuid)
end

function this:checkPetCanFeed()
  local serverData = L_PetStore:getPetItem(self.petGuid)
  return serverData ~= nil and not serverData:getPetAbilityLimited()
end

function this:SetJumpCall(callBack)
  self.jumpCall = callBack
end

function this:refreshUI(stage, ignoreStageList, skipStageAnim)
  if self._starSoulUpgrading then
    return
  end
  if stage and stage < 1 then
    return
  end
  if not self.petGuid then
    self.bind.isActive = false
    return
  end
  local pet = L_PetStore:getPetItem(self.petGuid)
  local selectStage = stage or pet.stage
  if not pet or not selectStage then
    self.bind.isActive = false
    return
  end
  self.petId = pet.petId
  local petTpl = _petTpl:getTplById(pet.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  self.isMaxLv = _petStarSoulTpl:isMaxStage(templateId, pet.stage, pet.node)
  self.maxStage, self.maxNode = _petStarSoulTpl:getActualMaxStageNode(templateId)
  if self.isMaxLv then
    self.curStage = self.maxStage
    self.curStageNode = self.maxNode
  else
    self.curStage = pet.stage
    self.curStageNode = pet.node
  end
  self.bind.fxActive = false
  local starSoulTpl = _petStarSoulTpl:getTplByStageNode(templateId, self.curStage, self.curStageNode)
  if not starSoulTpl or not petTpl then
    self.bind.isActive = false
    return
  end
  self.bind.isActive = true
  self.isSpecial = self.maxStage == 1
  self.bind.active_fullStage = self.isMaxLv
  self.bind.topActive = not self.isSpecial
  self.bind.lineActive = not self.isSpecial
  self.bind.baseInfoActive = not self.isSpecial
  self.bind.groupBottomActive = not self.isSpecial
  self.bind.specialActive = self.isSpecial
  self.bind.bottomActive = not self.isSpecial and not self.isMaxLv
  self.bind.maxlvActive = not self.isSpecial and self.isMaxLv
  self.bind.costActive = not self.isSpecial and not self.isMaxLv
  self.bind.btnUpgradeActive = not self.isSpecial and not self.isMaxLv
  self.bind.btnGoUpgradeActive = not self.isSpecial and not self.isMaxLv
  self.bind.conditionActive = not self.isSpecial and not self.isMaxLv
  if not skipStageAnim then
    self:refreshTopStage()
  end
  if not ignoreStageList then
    self:refreshStageList()
  end
  if not self.isSpecial then
    local unlockLevel = _petStarSoulTpl:getUnlockLevel(starSoulTpl)
    self.isAttachLevel = unlockLevel <= pet.lv
    if not self.isAttachLevel then
      self.bind.txtConditionTip = L_WordsTpl:getValue("ui_pet_soul_level_condition", {
        [0] = unlockLevel
      })
    end
    self.upgradeType = _petStarSoulTpl:getType(starSoulTpl)
    self.isSkillUpgrade = 0 < _petStarSoulTpl:getUpgradeSkillLv(starSoulTpl)
    self:refreshSubMobule(starSoulTpl)
    self:refreshItemCost()
    self:refreshBtnInfo()
    self:refreshNavigationArea()
  end
  if not skipStageAnim then
    self:playStageAnim(self.curStage)
  end
end

function this:refreshTopStage()
  self.bind.txtStage = string.format("%d/%d", self.curStage, self.maxStage)
  self.bind.imgLv = string.format(StageImgPath, tostring(self.curStage))
end

function this:refreshStageList(lockCurrent)
  self:refreshPetalList()
  self:refreshBallList(lockCurrent)
end

function this:refreshPetalList()
  local petTpl = _petTpl:getTplById(self.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  local nodeCnt = _petStarSoulTpl:getNodeCnt(templateId, self.curStage)
  local cellPetStages = {}
  for i = 1, MAXSTAGE do
    table.insert(cellPetStages, {
      lockActive = (i > self.curStage or i == self.curStage and nodeCnt > self.curStageNode) and not self.isSpecial,
      selectActive = i == self.curStage and self.curStageNode == nodeCnt and not self.isSpecial and not self.isMaxLv,
      unlockActive = i < self.curStage or self.isSpecial or self.isMaxLv,
      unlockFxActive = false,
      selectFxActive = false
    })
  end
  self.bind.petStageList:freshAll(cellPetStages)
end

function this:refreshBallList(lockCurrent, triggerFx)
  local petTpl = _petTpl:getTplById(self.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  local nodeCnt = _petStarSoulTpl:getNodeCnt(templateId, self.curStage)
  local cellPetStageNodes = {}
  self.bind.stageNodeActive = not self.isSpecial
  if not self.isSpecial then
    local curNode = self.curStageNode
    for i = 1, nodeCnt - 1 do
      if lockCurrent and i == curNode then
        cellPetStageNodes[i] = {
          lockActive = true,
          selectActive = false,
          unlockActive = false,
          selectFxActive = false,
          unlockFxActive = false
        }
      else
        cellPetStageNodes[i] = {
          lockActive = i > curNode,
          selectActive = i == curNode,
          unlockActive = i < curNode,
          selectFxActive = triggerFx and i == curNode or false,
          unlockFxActive = false
        }
      end
    end
    self.bind.petStageNodeList:freshAll(cellPetStageNodes)
    if self.bindComponents.listStatusCtrl then
      self.bindComponents.listStatusCtrl:ChangeStatus(math.max(nodeCnt - 2, 0))
    end
    if self.bindComponents.listLineCtrl then
      self.bindComponents.listLineCtrl:ChangeStatus(math.max(nodeCnt - 2, 0))
    end
  end
end

function this:onRefreshStarSoul(petGuid, isSucess)
  self._starSoulUpgrading = nil
  self.isPlayAniming = false
  if not isSucess or petGuid ~= self.petGuid or not self._oldStage then
    return
  end
  local pet = L_PetStore:getPetItem(petGuid)
  if not pet then
    return
  end
  local oldStage, oldNode = self._oldStage, self._oldNode
  self._oldStage, self._oldNode = nil, nil
  local newStage, newNode = pet.stage, pet.node
  local isStageUp = oldStage < newStage
  self:playUpgradeAnim(oldStage, newStage)
  self:playBottomAnim()
  local newGrade = L_PetStore:getPetGradeNew(petGuid)
  if self._oldGrade and newGrade and newGrade > self._oldGrade then
    self.modules.module_cellPixel:playRationUpAnim()
  end
  self.modules.modulePetSkillUp:playSkillOutAnim()
  self.modules.modulePetAttrUp:playAttrOutAnim()
  if isStageUp then
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboYuanMai_Stage_Upgrade")
  end
  self.isPlayAniming = true
  if isStageUp then
    local oldPetal = self.bind.petStageList:getItemCls(oldStage)
    if oldPetal then
      oldPetal:playUnlockAnim()
    end
  else
    local tplId = _petTpl:getStarsoulId(_petTpl:getTplById(self.petId))
    local nodeCnt = _petStarSoulTpl:getNodeCnt(tplId, newStage)
    if nodeCnt and newNode >= nodeCnt then
      local curPetal = self.bind.petStageList:getItemCls(newStage)
      if curPetal then
        curPetal:playSelectAnim()
      end
    end
  end
  self:stopTimer("animUpgrade")
  self:stopTimer("animStarStage")
  self:stopTimer("animStarBall1")
  self:stopTimer("animStarBall2")
  self:stopTimer("animStarGate")
  self:newOrResetTimer("animUpgrade", function()
    self:refreshUI(nil, true, true)
    if not isStageUp then
      L_AudioUtil.playSound("Play_SFX_System_UI_QiboYuanMai_Node_Activate")
    end
    if self.isMaxLv then
      self:playUpMaxLvAnim()
    end
    if self.bind.skillActive then
      self.modules.modulePetSkillUp:playSkillInAnim()
    end
    if self.bind.attrActive then
      self.modules.modulePetAttrUp:playAttrInAnim()
    end
  end, 0.264)
  if isStageUp then
    self:newOrResetTimer("animStarStage", function()
      self:refreshPetalList()
      self:refreshBallList(false, true)
      self:playStageAnim(newStage)
      self.bind.petStageList:change(oldStage, {unlockFxActive = true})
    end, 0.363)
    self:newOrResetTimer("animTopStage", function()
      self:refreshTopStage()
    end, 0.464)
  else
    self:newOrResetTimer("animStarBall1", function()
      local list = self.bind.petStageNodeList
      if list and list[oldNode] then
        list:change(oldNode, {
          lockActive = false,
          selectActive = false,
          unlockActive = true,
          unlockFxActive = true
        })
      end
    end, 0.25)
    self:newOrResetTimer("animStarBall2", function()
      local list = self.bind.petStageNodeList
      if list and list[newNode] then
        list:change(newNode, {
          lockActive = false,
          selectActive = true,
          unlockActive = false,
          selectFxActive = true
        })
      end
      self:refreshPetalList()
      self.bind.petStageList:change(newStage, {selectFxActive = true})
    end, 0.667)
  end
  local animGateDuration = isStageUp and 1.5 or 1.1
  self:newOrResetTimer("animStarGate", function()
    self.isPlayAniming = false
  end, animGateDuration)
end

function this:refreshItemCost()
  if self.isMaxLv then
    self:refreshUpgradeReddot()
    return
  end
  local petTpl = _petTpl:getTplById(self.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  local starSoulTpl = _petStarSoulTpl:getTplByStageNode(templateId, self.curStage, self.curStageNode)
  if not starSoulTpl or not petTpl then
    self:refreshUpgradeReddot()
    return
  end
  local itemListData = {}
  self.bind.costList:clear()
  self.isItemEnough = true
  local itemId = _petTpl:getStarsoulItem(petTpl)
  local itemNum = _petStarSoulTpl:getCostKiBoNum(starSoulTpl)
  if itemId and itemNum and 0 < itemNum then
    local curCnt = L_ItemTplManager:getItemNum(L_Const.resType.commonItem, itemId)
    local isEnough = itemNum <= curCnt
    if self.isItemEnough and not isEnough then
      self.isItemEnough = false
    end
    local color = isEnough and L_Const.colorHtml.white001 or L_Const.colorHtml.red003
    local itemNumTxt = L_GameUtil.fillColor(string.format("%d/%d", curCnt, itemNum), color)
    table.insert(itemListData, {
      itemType = L_Const.resType.commonItem,
      itemId = itemId,
      itemNumTxt = itemNumTxt
    })
  end
  local costItemList = L_DataUtil.parseRewardConfig(_petStarSoulTpl:getCost(starSoulTpl))
  if costItemList and not table.isEmpty(costItemList) then
    for _, reward in pairs(costItemList) do
      local curCnt = L_ItemTplManager:getItemNum(reward.itemType, reward.itemId)
      local isEnough = curCnt >= reward.itemNum
      if self.isItemEnough and not isEnough then
        self.isItemEnough = false
      end
      local color = isEnough and L_Const.colorHtml.white001 or L_Const.colorHtml.red003
      local costCntStr = L_GameUtil.itemShowNum(curCnt) .. "/" .. L_GameUtil.itemShowNum(reward.itemNum)
      local itemNumTxt = L_GameUtil.fillColor(costCntStr, color)
      table.insert(itemListData, {
        itemType = reward.itemType,
        itemId = reward.itemId,
        itemNumTxt = itemNumTxt
      })
    end
  end
  self.bind.costList:insert_array(itemListData)
  self:refreshUpgradeReddot()
end

function this:refreshBtnInfo()
  self.bind.conditionActive = not self.isAttachLevel and not self.isMaxLv
  self.bind.btnUpgradeActive = self.isAttachLevel and not self.isMaxLv
  self.bind.btnGoUpgradeActive = not self.isAttachLevel and not self.isMaxLv
  local btnName = ""
  if self.upgradeType == 1 then
    btnName = L_WordsTpl:getValue("ui_kibo_starsoul_upgrade")
  else
    btnName = L_WordsTpl:getValue("ui_kibo_starsoul_break")
  end
  self.modules.btnUpgrade:setData({
    txtName = btnName,
    callback = function()
      self:onClickUpgradeBtn()
    end
  })
  self.modules.btnGoUpgrade:setData({
    txtName = L_WordsTpl:getValue("ui_kibo_starsoul_goto_exp"),
    callback = function()
      self:onClickGoUpgrade()
    end
  })
  self:refreshUpgradeReddot()
end

function this:refreshUpgradeReddot()
  local btnModule = self.modules.btnUpgrade
  local go = btnModule and btnModule.gameObject
  if not L_CommonUtil.isValid(go) then
    return
  end
  local show = self.bind.btnUpgradeActive == true and L_PetStore:canUpgradeStarSoul(self.petGuid)
  L_ReddotManager:checkDynamicReddotChangeState(go, show)
end

function this:onClickUpgradeBtn()
  if not self.petGuid or not self.bind.isActive then
    return
  end
  if self.isPlayAniming then
    return
  end
  if not self:checkPetCanFeed() then
    L_FlyMsgManager:showNormalMsgByKey("notice_kibo_suppression_can_not_upgrade")
    return
  end
  if self.isItemEnough == false then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_soul_fruit_tips2"))
    return
  else
    local pet = L_PetStore:getPetItem(self.petGuid)
    self._oldStage = pet and pet.stage or 1
    self._oldNode = pet and pet.node or 1
    self._oldGrade = L_PetStore:getPetGradeNew(self.petGuid)
    self._starSoulUpgrading = true
    L_PetStore:req_StarSoulUpgrade(self.petGuid, self.isSkillUpgrade)
    self.bind.fxActive = false
  end
end

function this:onClickGoUpgrade()
  if self.isPlayAniming then
    return
  end
  if self.jumpCall then
    self.jumpCall()
  end
end

function this:playUpgradeAnim(oldStage, newStage)
  if oldStage ~= newStage then
    self.bind.fxStarUpActive = false
    self.bind.fxStarUpActive = true
  end
  if newStage > MAXSTAGE then
    return
  end
  if oldStage ~= newStage then
    local animName = string.format("anim_modulePetStarSoul_starupto%d", newStage)
    if self.bindComponents.animation then
      self.bindComponents.animation:Play(animName)
    end
    if self.bindComponents.topAnimation then
      self.bindComponents.topAnimation:Play("anim_modulePetStarSoul_levelup2")
    end
  else
    self.bind.fxLevelupActive = false
    self.bind.fxLevelupActive = true
  end
end

function this:playStageAnim(stage)
  self.bind.fxMaxLvActive = self.isMaxLv
  self.bind.fxUnMaxLvActive = not self.isMaxLv
  if self._bgLoopStage == stage then
    return
  end
  self._bgLoopStage = stage
  local aninIdx = math.min(math.max(stage - 1, 1), MAXSTAGE - 1)
  local animName = string.format("anim_modulePetStarSoul_bgloop%d", aninIdx)
  if self.bindComponents.stageAnimation then
    self.bindComponents.stageAnimation:Play(animName)
  end
end

function this:playBottomAnim()
  if self.bindComponents.bottomAnimation then
    self.bindComponents.bottomAnimation:Play("anim_modulePetStarSoul_attflash")
  end
end

function this:playUpMaxLvAnim()
  if self.bindComponents.maxAnimation then
    self.bindComponents.maxAnimation:Play("anim_modulePetStarSoul_maxlv")
  end
end

function this:refreshNavigationArea()
  local bindNav = self.bindComponents.UINavigationBinding
  if bindNav then
    bindNav:ResetCurrentArea()
    if self.bind.btnUpgradeActive then
      bindNav:SetSelectedIndex(3)
    end
    if self.bind.btnGoUpgradeActive then
      bindNav:SetSelectedIndex(4)
    end
  end
end

return this
