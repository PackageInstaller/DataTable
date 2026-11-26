local this = class("modulePetNewGeneInfo", G_UIModuleBase)
local _petFeedItemTpl = L_GameTpl:getPetFeedItemTpl()
local _petDnaTpl = L_GameTpl:getDnaTpl()
local _petDnaTypeTpl = L_GameTpl:getPetDnaTypeTpl()
local _skillLevelTpl = L_GameTpl:getSkillLevelTpl()
local _skillTpl = L_GameTpl:getSkillTpl()
local _skillSubLogicTpl = L_GameTpl:getSkillsubLogicTpl()
local moduleGeneTipPath = "UI/Pages/PetBox/modulePetBoxGeneTip.prefab"
local moduleGeneTipLuaPath = "ui.pages.pet.new.modulePetBoxGeneTip"
local GENE_TIPS_ROW_COUNT = 2

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {useTipBubble = false}
  self.hideNewTag = false
  self.previewNewTagOnly = false
  self.previewGeneFxPlayedCount = 0
end

function this.bind()
  return {
    geneSkillList = {
      moduleName = "pages/pet/new/cellPetNewGene"
    },
    active_tip = false,
    list_tipGeneList = {
      moduleName = "pages/pet/new/cellPetTipsGene"
    },
    size_scrollGene = C_Vector2(728, 700),
    size_tipBoard = C_Vector2(750, 853),
    go_newDown = false,
    tog_Detail = nil
  }
end

function this.methods()
  return {
    geneSkillList = {
      onClick_Choose = function(self, data)
        if self.chooseGeneCallback then
          self.chooseGeneCallback(data)
          return
        end
        self:showGeneTip()
      end
    },
    onClick_geneArea = function(self)
      self:showGeneTip()
    end,
    onClick_close = function(self)
      self.bind.active_tip = false
    end,
    onScroll_geneList = function(self)
      self:updateScrollNew()
      self:rebindVisibleUnboundGeneCells()
    end,
    onValueChanged_Detail = function(self, isOn)
      self:showDetail(isOn)
      self:refreshSizeDelta()
      L_PetStore:setShowPetSkillDetail(isOn)
      if self.bindComponents.toggleAnimation then
        self.bindComponents.toggleAnimation:PlayMapChangeAnimation()
      end
      self:fixContentPos()
    end,
    onClick_geneArea_Pad = function(self)
      if C_InputManager.IsEnableGamePad then
        self.methods.onClick_geneArea(self)
      end
    end
  }
end

function this:open()
end

function this:fixContentPos()
  if self.bindComponents.tip_content then
    local pos = self.bindComponents.tip_content.anchoredPosition
    pos.y = 0
    self.bindComponents.tip_content.anchoredPosition = pos
  end
end

function this:hide()
  self.bind.active_tip = false
end

function this:updateScrollNew()
  if self.hideNewTag then
    self.bind.go_newDown = false
    return
  end
  local haveNewUp, haveNewBottom = false
  local showMinIndex = math.maxinteger
  local showMaxIndex = math.mininteger
  for i, v in ipairs(self.modules.list_tipGeneList) do
    if not v.bind.empty then
      if v.isBind then
        showMinIndex = math.min(showMinIndex, v.bind.index)
        showMaxIndex = math.max(showMaxIndex, v.bind.index)
      elseif showMinIndex > v.bind.index then
        haveNewUp = true
      elseif showMaxIndex < v.bind.index then
        haveNewBottom = true
      end
    end
  end
  self.bind.go_newDown = haveNewBottom
end

function this:showGeneTip()
  if self.data.useTipBubble then
    if self.bindComponents.rect_nodeTip == nil then
      C_MJLog.LogError("[modulePetNewGeneInfo]rect_nodeTip Binding lost")
      return
    end
    if L_UI:checkPageOpen("pageTipBubble") then
      L_UI:close("pageTipBubble")
      return
    end
    local tipData = {
      moduleGeneTipPath,
      moduleGeneTipLuaPath,
      self.pet,
      self.bindComponents.rect_nodeTip.transform,
      0,
      true,
      1,
      C_Vector2(10, 10),
      C_Vector2(-18.0, -25.7),
      nil,
      false,
      nil,
      {0},
      true
    }
    tipData.ignoreScrollClose = true
    L_UI:open("pageTipBubble", {data = tipData})
  else
    self:showTip()
  end
end

function this:showTip()
  self.bind.active_tip = true
  self:refreshView()
  self:refreshTipGeneListIfNeeded()
  self.bind.tog_Detail = L_PetStore:isShowPetSkillDetail()
  if self.bind.tog_Detail == true then
    self:showDetail(true)
  end
  self:refreshSizeDelta()
end

function this:setUseTipBubble(_useTipBubble)
  self.data.useTipBubble = _useTipBubble
end

function this:setHideNewTag(hideNewTag)
  self.hideNewTag = hideNewTag == true
end

function this:setLockShiningGene(lockShiningGene)
  self.lockShiningGene = lockShiningGene == true
end

function this:setPreviewNewTagOnly(previewNewTagOnly)
  self.previewNewTagOnly = previewNewTagOnly == true
end

function this:padGeneTipListRow(geneList)
  local count = #geneList
  if count <= 0 then
    return geneList
  end
  local padCount = (GENE_TIPS_ROW_COUNT - count % GENE_TIPS_ROW_COUNT) % GENE_TIPS_ROW_COUNT
  for _ = 1, padCount do
    table.insert(geneList, {empty = true, content = false})
  end
  return geneList
end

local function patchGeneSkillPreview(owner, genelist)
  local list = owner.bind.geneSkillList
  local oldCount, newCount = #list, #genelist
  if oldCount == newCount or owner.gameObject == nil then
    return false
  end
  local listTrans = owner.gameObject.transform:Find("geneSkillList")
  local grid = listTrans and listTrans:GetComponent(typeof(CS.Lens.Framework.UI.LGridView))
  if grid == nil or grid.totalCount ~= oldCount then
    return false
  end
  if 0 < oldCount and (grid:GetItemByIndex(0) == nil or grid:GetItemByIndex(oldCount - 1) == nil) then
    return false
  end
  
  local function realCount(geneList)
    local count = 0
    for i = 1, #geneList do
      if geneList[i] == nil or geneList[i].isPreviewNewGene == true then
        break
      end
      count = i
    end
    return count
  end
  
  local kept = realCount(list)
  if kept ~= realCount(genelist) then
    return false
  end
  for i = 1, kept do
    local oldGene, newGene = list[i], genelist[i]
    if oldGene == nil or newGene == nil or oldGene.geneId ~= newGene.geneId or oldGene.genePos ~= newGene.genePos then
      return false
    end
  end
  for i = kept + 1, math.max(oldCount, newCount) do
    local oldGene, newGene = list[i], genelist[i]
    if oldGene and oldGene.isPreviewNewGene ~= true or newGene and newGene.isPreviewNewGene ~= true then
      return false
    end
  end
  local modules = list._modules[list._bindKey] or {}
  list._modules[list._bindKey] = modules
  
  local function removeAt(index)
    local cell = modules[index]
    if cell == nil or grid:GetItemByIndex(index - 1) == nil or not grid:RemoveItemByIndex(index - 1) then
      return false
    end
    table.remove(modules, index)
    table.remove(list, index)
    cell:_ensureUnbind()
    cell:_dispose()
    list:filter(nil, false)
    return true
  end
  
  local function stopOtherPreviewFx()
    for i = 1, #modules do
      local cell = modules[i]
      local bind = cell and cell.bind
      if bind and bind.isPreviewNewGene == true and bind.active_previewFx then
        local lanim = cell.gameObject and cell.gameObject:GetComponent(typeof(CS.LAnimation))
        if lanim then
          lanim:Stop()
        end
        bind.active_previewFx = false
      end
    end
  end
  
  local function insertAt(index, value)
    value.playPreviewFx = true
    local cell = list:createModule(value.moduleName or list.moduleName, value, list._bindMeth, list._uiInst)
    table.insert(list, index, value)
    local current = modules[index]
    modules[index] = cell
    for n = index + 1, #list do
      local nextCell = modules[n]
      modules[n] = current
      current = nextCell
    end
    list:filter(nil, false)
    local gridCount = grid.totalCount
    local added = grid:AddItemByIndex(index - 1, false)
    if added and gridCount < grid.totalCount then
      return true
    end
    table.remove(modules, index)
    table.remove(list, index)
    cell:_ensureUnbind()
    cell:_dispose()
    list:filter(nil, false)
    if gridCount < grid.totalCount then
      grid:RemoveItemByIndex(index - 1)
    end
    return false
  end
  
  local function stillNeeded(geneId, fromIndex)
    for n = fromIndex, #genelist do
      local gene = genelist[n]
      if gene and gene.geneId == geneId then
        return true
      end
    end
    return false
  end
  
  stopOtherPreviewFx()
  local oldIndex, newIndex = kept + 1, kept + 1
  while oldIndex <= #list and newIndex <= #genelist do
    local oldGene, newGene = list[oldIndex], genelist[newIndex]
    if oldGene.geneId == newGene.geneId then
      oldGene.index = newGene.index
      oldGene.genePos = newGene.genePos
      oldGene.selected = newGene.selected
      oldIndex = oldIndex + 1
      newIndex = newIndex + 1
    elseif stillNeeded(oldGene.geneId, newIndex + 1) then
      if not insertAt(oldIndex, newGene) then
        return false
      end
      oldIndex = oldIndex + 1
      newIndex = newIndex + 1
    elseif not removeAt(oldIndex) then
      return false
    end
  end
  while oldIndex <= #list do
    if not removeAt(oldIndex) then
      return false
    end
  end
  while newIndex <= #genelist do
    if not insertAt(oldIndex, genelist[newIndex]) then
      return false
    end
    oldIndex = oldIndex + 1
    newIndex = newIndex + 1
  end
  if grid.content ~= nil then
    Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(grid.content)
  end
  return true
end

local function geneShowsMutationTag(gene)
  if gene == nil or math.isEmpty(gene.petId) then
    return false
  end
  local petItem = L_PetStore:getPetItem(gene.petId)
  if petItem == nil or not petItem:hasMutationGene() then
    return false
  end
  local mutationInfo = petItem:getMutationInfo()
  return mutationInfo ~= nil and mutationInfo.pos == gene.genePos
end

local function rebindVisibleUnboundGeneCell(owner, index)
  local cells = owner.modules and owner.modules.geneSkillList
  local cell = cells and cells[index]
  if cell == nil or cell.isBind or owner.gameObject == nil then
    return
  end
  local listTrans = owner.gameObject.transform:Find("geneSkillList")
  local grid = listTrans and listTrans:GetComponent(typeof(CS.Lens.Framework.UI.LGridView))
  local totalCount = grid and grid.totalCount or 0
  if grid == nil or index > totalCount then
    return
  end
  local item = grid:GetItemByIndex(index - 1)
  if item == nil or item.gameObject == nil then
    return
  end
  local binding = item.gameObject:GetComponent(typeof(CS.Lens.Framework.UI.UIBinding))
  if binding ~= nil then
    owner.bind.geneSkillList:toBind(index, binding)
  end
end

function this:rebindVisibleUnboundGeneCells()
  local cells = self.modules and self.modules.geneSkillList
  if cells == nil or self.gameObject == nil then
    return
  end
  local listTrans = self.gameObject.transform:Find("geneSkillList")
  local grid = listTrans and listTrans:GetComponent(typeof(CS.Lens.Framework.UI.LGridView))
  if grid == nil then
    return
  end
  local count = math.min(#self.bind.geneSkillList, grid.totalCount)
  for i = 1, count do
    local cell = cells[i]
    if cell ~= nil and not cell.isBind then
      local item = grid:GetItemByIndex(i - 1)
      local binding = item and item.gameObject:GetComponent(typeof(CS.Lens.Framework.UI.UIBinding))
      if binding ~= nil then
        self.bind.geneSkillList:toBind(i, binding)
      end
    end
  end
end

function this:refreshGeneSkillList(genelist)
  if patchGeneSkillPreview(self, genelist) then
    return
  end
  local list = self.bind.geneSkillList
  local oldCount = #list
  local newCount = #genelist
  if oldCount == newCount and 0 < oldCount then
    for i = 1, newCount do
      local oldGene = list[i]
      local newGene = genelist[i]
      local mutationTagDirty = oldGene.active_mutationTag == true ~= geneShowsMutationTag(newGene)
      if oldGene.geneId ~= newGene.geneId or oldGene.petId ~= newGene.petId or oldGene.isPreviewNewGene ~= newGene.isPreviewNewGene or mutationTagDirty then
        list:change(i, newGene)
        if mutationTagDirty then
          rebindVisibleUnboundGeneCell(self, i)
        end
      else
        oldGene.index = newGene.index
        oldGene.genePos = newGene.genePos
        oldGene.selected = newGene.selected
      end
    end
    return
  end
  local cells = self.modules.geneSkillList
  local keep = math.min(oldCount, newCount)
  for i = 1, keep do
    local cell = cells[i]
    if cell and cell.isBind then
      cell:unBindFromArray()
    end
  end
  list:freshAll(genelist)
end

function this:refreshView()
  if table.isEmpty(self.pet) then
    return
  end
  self:fixContentPos()
  local genelist = L_PetStore:getPetSkills(self.pet, true, true, false)
  local genelist2 = L_PetStore:getPetSkills(self.pet, true, true, false)
  table.sort(genelist, function(a, b)
    return a.genePos < b.genePos
  end)
  self:appendPreviewGeneList(genelist)
  for k, gene in ipairs(genelist) do
    gene.index = k
    gene.selected = false
    gene.active_previewFx = false
    gene.playPreviewFx = gene.playPreviewFx == true
    gene.isPreviewNewGene = gene.isPreviewNewGene == true
    gene.lockShiningGene = false
    if self.lockShiningGene == true and not gene.isPreviewNewGene then
      local geneRarity = gene.rarity or gene.dnaRarity
      gene.lockShiningGene = geneRarity ~= nil and geneRarity == L_PetStore:getShiningPetDnaRarity()
    end
    if self.hideNewTag then
      gene.hideNewTag = true
      gene.active_newTag = false
    elseif self.previewNewTagOnly and not gene.isPreviewNewGene then
      gene.hideNewTag = true
      gene.active_newTag = false
    else
      gene.hideNewTag = false
      gene.active_newTag = gene.active_newTag == true
    end
  end
  table.sort(genelist2, function(a, b)
    return a.genePos < b.genePos
  end)
  self:appendPreviewGeneList(genelist2)
  for k, gene in ipairs(genelist2) do
    gene.index = k
  end
  self.geneData = genelist
  self:refreshGeneSkillList(genelist)
  self._tipGeneList = genelist2
  self._tipGeneListDirty = true
  self:refreshTipGeneListIfNeeded()
  self.previewGeneFxPlayedCount = #(self.preUseGeneFruitInfoList or {})
end

function this:refreshTipGeneListIfNeeded()
  if not self.bind.active_tip or not self._tipGeneListDirty then
    return
  end
  self._tipGeneListDirty = false
  self.bind.list_tipGeneList:clear()
  if table.isEmpty(self._tipGeneList) then
    return
  end
  self:padGeneTipListRow(self._tipGeneList)
  self.bind.list_tipGeneList:insert_array(self._tipGeneList)
end

function this:setGuid(guid)
  self.pet = L_PetStore:getPetItem(guid)
  self.previewGeneFxPlayedCount = 0
  if self.bind.active_tip == true then
    self:showTip()
  else
    self:refreshView()
  end
end

function this:setPreUseGeneFruitInfoList(preUseGeneFruitInfoList)
  local newList = preUseGeneFruitInfoList or {}
  local wasEmpty = table.isEmpty(self.preUseGeneFruitInfoList)
  self.preUseGeneFruitInfoList = newList
  local previewCount = #newList
  if previewCount <= 0 then
    self.previewGeneFxPlayedCount = 0
  elseif previewCount < (self.previewGeneFxPlayedCount or 0) then
    self.previewGeneFxPlayedCount = previewCount
  end
  if wasEmpty and table.isEmpty(newList) then
    return
  end
  self:refreshView()
end

function this:clearPreviewData()
  self.preUseGeneFruitInfoList = {}
  self.previewGeneFxPlayedCount = 0
end

function this:setChooseGeneCallback(callback)
  self.chooseGeneCallback = callback
end

function this:appendPreviewGeneList(geneList)
  if table.isEmpty(self.preUseGeneFruitInfoList) then
    return
  end
  local maxGenePos = 0
  for _, gene in ipairs(geneList) do
    maxGenePos = math.max(maxGenePos, gene.genePos or 0)
  end
  local playedPreviewFxCount = self.previewGeneFxPlayedCount or 0
  local previewIndex = 0
  for _, preUseGeneFruitInfo in ipairs(self.preUseGeneFruitInfoList) do
    previewIndex = previewIndex + 1
    local previewGene = self:getPreviewGeneData(preUseGeneFruitInfo.itemId, maxGenePos + 1)
    if previewGene then
      previewGene.playPreviewFx = playedPreviewFxCount < previewIndex
      table.insert(geneList, previewGene)
      maxGenePos = maxGenePos + 1
    end
  end
end

function this:getPreviewGeneData(itemId, genePos)
  local petFeedItemTpl = _petFeedItemTpl:getTplById(itemId)
  if not petFeedItemTpl then
    return
  end
  local geneId = _petFeedItemTpl:getDnaParam(petFeedItemTpl)
  local skillLevelTpl = _skillLevelTpl:getTplByIdAndLevel(geneId, 1)
  if not skillLevelTpl then
    return
  end
  local skillGroupId = tonumber(_skillLevelTpl:getSkillGroupId(skillLevelTpl))
  local skillTpl = _skillTpl:getTplById(skillGroupId)
  local dnaTpl = _petDnaTpl:getTplById(skillGroupId)
  local dnaType = _petDnaTpl:getDnaType(dnaTpl)
  local dnaTypeTpl = _petDnaTypeTpl:getTplById(dnaType)
  local skillPowerType = _skillLevelTpl:getSkillPowerType(skillLevelTpl)
  return {
    index = geneId,
    geneId = geneId,
    skillLv = "Lv.1",
    skillLevelShow = true,
    levelLabel = false,
    itemIcon = _skillTpl:getIcon(skillTpl),
    describe = _skillLevelTpl:getSkillDescribe(skillLevelTpl),
    skillName = _skillTpl:getName(skillTpl),
    starLv = 1,
    rarity = _petDnaTpl:getRarity(dnaTpl),
    genePos = genePos,
    show_lockBg = false,
    petId = self.pet.guid,
    dnaType = dnaType,
    dnaTypeName = _petDnaTypeTpl:getName(dnaTypeTpl),
    dnaTypeIcon = _petDnaTypeTpl:getIcon(dnaTypeTpl),
    skillLevelTpl = skillLevelTpl,
    skillPowerName = _skillLevelTpl:getSkillPowerName(skillLevelTpl),
    skillPower = _skillLevelTpl:getSkillPower(skillLevelTpl),
    name = skillPowerType,
    selected = true,
    active_newTag = true,
    isPreviewNewGene = true
  }
end

function this:refreshGeneSelectState(data)
  for i = 1, #self.bind.geneSkillList do
    if table.isEmpty(data) then
      self.bind.geneSkillList:change(i, {selected = false})
    elseif i == data.index then
      self.bind.geneSkillList:change(i, {selected = true})
    else
      self.bind.geneSkillList:change(i, {selected = false})
    end
  end
end

function this:refreshSizeDelta()
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(self.bindComponents.geneList)
  self.bind.size_tipBoard = C_Vector2(750, math.min(self.bindComponents.geneList.sizeDelta.y, 700) + 86)
  self.bind.size_scrollGene = C_Vector2(728, math.min(self.bindComponents.geneList.sizeDelta.y, 700))
  self.bindComponents.scrollView_content.enabled = self.bindComponents.geneList.sizeDelta.y > 700
end

function this:showDetail(isOn)
  for i, v in pairs(self.modules.list_tipGeneList) do
    if not v.bind.empty then
      v:showDetail(isOn)
    end
  end
end

return this
