local this = class("modulePetRecommend", G_UIModuleBase)
local _heroTpl = L_GameTpl:getHeroTpl()
local _petSellTypeTpl = L_GameTpl:getFormationPetSellTpl()

function this.bind()
  return {
    recommendList = {
      moduleName = "modulePages/unit/cellPetRecommendType"
    },
    module_petFilterName = "",
    module_petFilter = {
      type = "toggleModule",
      modulePetFilter = {
        assetName = "UI/CommonModules/Unit/modulePetRecommendFilter",
        moduleName = "modulePages/unit/modulePetRecommendFilter"
      }
    },
    go_active = true,
    go_recommendListAcitve = true
  }
end

function this.methods()
  return {
    onClick_petFilter = function(self)
      self:petFilter()
      if self.SetBtnRecommendVisible then
        self:SetBtnRecommendVisible(true)
      end
    end,
    onClick_emptyClose = function(self)
      self:doClose()
    end
  }
end

function this:setActive(active)
  self.bind.go_active = active
end

function this:initModule(param)
  self:setActive(true)
  self.heroConfigId = param and param.configId
  self.SetBtnRecommendVisible = param and param.SetBtnRecommendVisible
  self._pageName = param and param.pageName
  self._openCallback = param and param.openCallback
  self._closeCallback = param and param.closeCallback
  self._filterOpenCallback = param and param.filterOpenCallback
  self._filterCloseCallback = param and param.filterCloseCallback
  self.bind.module_petFilterName = ""
  if not self.heroConfigId then
    return
  end
  local tpl = _heroTpl:getTplById(self.heroConfigId)
  if not tpl then
    return
  end
  local petTable = _heroTpl:getHeroRecommendPet(tpl)
  if not petTable then
    return
  end
  self.bind.go_recommendListAcitve = true
  local cellList = {}
  for type, petList in pairs(petTable) do
    local typeTpl = _petSellTypeTpl:getTplById(type)
    table.insert(cellList, {
      heroConfigId = self.heroConfigId,
      typeTitle = _petSellTypeTpl:getTypeName(typeTpl),
      type = type,
      petList = petList
    })
  end
  self.bind.recommendList:clear()
  self.bind.recommendList:insert_array(cellList)
  local inputBinding = self.bindComponents.UIInputActionBinding
  if inputBinding and self._pageName and not inputBinding.runtimePageName then
    inputBinding.runtimePageName = self._pageName
    inputBinding:OnModuleCreated()
  end
  local navigationBinding = self.bindComponents.UINavigationBinding
  if navigationBinding then
    if self._pageName and not navigationBinding.runtimePageName then
      navigationBinding.runtimePageName = self._pageName
      navigationBinding:OnModuleCreated()
    end
    navigationBinding:ResetCurrentArea()
  end
  if self._openCallback then
    self:_openCallback()
    self._openCallback = nil
  end
end

function this:petFilter()
  self.bind.module_petFilterName = "modulePetFilter"
  if self.modules.module_petFilter.modulePetFilter then
    self.modules.module_petFilter.modulePetFilter:initModule({
      configId = self.heroConfigId,
      pageName = self._pageName,
      openCallback = function()
        self:onFilterOpen()
      end,
      closeCallback = function()
        self:onFilterClose()
      end
    })
    if self.bind.onClickSelectPet then
      function self.modules.module_petFilter.modulePetFilter.bind.onClickSelectPet(cell, petGuid)
        self.bind:onClickSelectPet(petGuid)
      end
    end
    self.bind.go_recommendListAcitve = false
  end
end

function this:hide()
  if self._closeCallback then
    self:_closeCallback()
    self._closeCallback = nil
    self._openCallback = nil
    self._filterOpenCallback = nil
    self._filterCloseCallback = nil
  end
end

function this:doClose()
  self:setActive(false)
  if self.SetBtnRecommendVisible then
    self:SetBtnRecommendVisible(true)
  end
  if self:isFilterOpen() and self._filterCloseCallback then
    self._filterCloseCallback()
  end
  if self._closeCallback then
    self:_closeCallback()
    self._closeCallback = nil
    self._openCallback = nil
    self._filterOpenCallback = nil
    self._filterCloseCallback = nil
  end
end

function this:isFilterOpen()
  return self.bind.module_petFilterName ~= ""
end

function this:isOpen()
  return self.bind.go_active
end

function this:closeFilter()
  self.bind.module_petFilterName = ""
  self.bind.go_recommendListAcitve = true
end

function this:onFilterOpen()
  if self._filterOpenCallback then
    self._filterOpenCallback()
  end
end

function this:onFilterClose()
  if self._filterCloseCallback then
    self._filterCloseCallback()
  end
end

return this
