local this = class("pagePetReleaseConfirm", G_UIPageBase)
local propertyPath = "UI/Pages/Formation/moduleFormationPetProperty.prefab"
local propetyLuaPath = "UI/pages/formation/formationModule/moduleFormationPetProperty"
local petTpl = L_GameTpl:getPetTpl()
local tipsNormal = L_WordsTpl:getValue("ui_kibo_release_tips")
local tipsSpecial = L_WordsTpl:getValue("ui_kibo_release_tips_special")
local hasSpecial = false

function this.bind()
  return {
    tipboard = L_Const.ModuleInfo.ModuleCommonTip,
    toggle_petListAlignLeft = false,
    petList = {
      moduleName = "pages/pet/cellPixelPet"
    },
    petScrollList = {
      moduleName = "pages/pet/cellPixelPet"
    },
    rewardList = L_Const.ModuleInfo.CellIconBag,
    rewardsListActive = true,
    emptyTipActive = false,
    txtReleaseTip = ""
  }
end

function this.methods()
  return {
    tipboard = {
      onClick_confirm = function(self)
        self:dealConfirmRelease()
      end,
      onClick_cancel = function(self)
        L_UI:close(self.pageName)
        if self.options.cancelCallback then
          self.options.cancelCallback()
        end
      end,
      onClick_close = function(self)
        L_UI:close(self.pageName)
        if self.options.cancelCallback then
          self.options.cancelCallback()
        end
      end,
      onClick_bg = function(self)
        L_UI:close(self.pageName)
        if self.options.cancelCallback then
          self.options.cancelCallback()
        end
      end
    }
  }
end

function this:dealConfirmRelease()
  if self.options.skipRelease then
    L_UI:close(self.pageName)
    if self.options.confirmCallback then
      self.options.confirmCallback()
    end
    return
  end
  self:reqPetRelease()
end

function this:reqPetRelease()
  local data = {
    pet_list = self.options.pets
  }
  self.closeReleaseMode = true
  local needCloseGetPet = self:checkCloseGetPet(data)
  if self.options.pets and table.containsValue(self.options.pets, L_PetReleaseManager.getLastSelectedPetId()) then
    L_PetReleaseManager.resetLastSelected()
  end
  L_PetStore:req_removePet(data, function()
    L_PetReleaseManager:setIsReleaseMode(false)
    L_UI:close(self.pageName)
    if self.options.confirmCallback then
      self.options.confirmCallback()
    end
    if needCloseGetPet and not self:keepGetPetUntilLeaveBox() then
      L_UI:close("pageGetPet")
    end
  end)
end

function this:checkCloseGetPet(data)
  local curGetPetGuid = L_PetManager.curGetPetGuid
  local petList = data.pet_list
  for i = 1, #petList do
    if petList[i] == curGetPetGuid then
      return true
    end
  end
  return false
end

function this:keepGetPetUntilLeaveBox()
  local getPetPage = L_UI:getPage("pageGetPet")
  if getPetPage == nil or not getPetPage._jumpedToPetBox then
    return false
  end
  return L_UI:getPage("pagePetBox") ~= nil
end

function this:preOpen(options)
  L_PetReleaseManager:setIsReleaseMode(false, true)
  self.options = options
  table.sort(self.options.pets, function(a, b)
    local petA = L_PetStore:getPetItem(a)
    local petB = L_PetStore:getPetItem(b)
    return petA.box_id < petB.box_id
  end)
  self:initPage()
end

function this:open()
  self.closeReleaseMode = false
end

function this:close()
  if not self.closeReleaseMode and not self.options.quickRelease then
    L_PetReleaseManager:setIsReleaseMode(true, true)
  end
end

function this:initPage()
  local moduleTip = self.modules.tipboard
  moduleTip:initModule({
    txtTitle = self.options.title or L_WordsTpl:getValue("ui_pet_release_confirm_title")
  })
  if self.options.releaseTip then
    self.bind.txtReleaseTip = self.options.releaseTip
  end
  self.currentChooseGuid = self.options.pets[1]
  self:initPetList()
  self:initRewardList()
end

function this:initRewardList()
  self.rewards = L_PetReleaseManager:calculateReleaseRewards(self.options.pets)
  self.bind.rewardList:clear()
  self.bind.rewardList:insert_array(self.rewards)
  self.bind.rewardsListActive = #self.rewards > 0
  self.bind.emptyTipActive = #self.rewards == 0
end

function this:initPetList()
  if not self.isBind then
    return
  end
  local lst = {}
  hasSpecial = false
  for i = 1, #self.options.pets do
    local cell = {}
    local guid = self.options.pets[i]
    cell.guid = guid
    cell.itemType = L_Const.resType.pet
    cell.filterType = L_PetConst.filterPetBox.grade
    cell.choice = false
    cell.disableClick = true
    table.insert(lst, cell)
    self:checkHasSpecial(guid)
  end
  self.bind.petList:clear()
  self.bind.petScrollList:clear()
  if #self.options.pets > 8 then
    self.bind.petScrollList:insert_array(lst)
    self.bind.toggle_petListAlignLeft = true
  else
    self.bind.petList:insert_array(lst)
    self.bind.toggle_petListAlignLeft = false
  end
  self.bind.txtReleaseTip = hasSpecial and tipsSpecial or tipsNormal
end

function this:checkHasSpecial(guid)
  if hasSpecial then
    return
  end
  local targetPet = L_PetStore:getPetItem(guid)
  local tpl = petTpl:getTplById(targetPet.id)
  if tpl and petTpl:getIsSpecial(tpl) then
    hasSpecial = true
  end
end

return this
