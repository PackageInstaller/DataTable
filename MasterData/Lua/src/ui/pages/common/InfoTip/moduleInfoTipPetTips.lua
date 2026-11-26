local this = class("moduleInfoTipPetTips", G_UIModuleBase)

function this.bind()
  return {
    module_petGeneFruit = {
      moduleName = "pages/pet/new/cellPetTipsGene"
    }
  }
end

function this.methods()
  return {}
end

function this:setData(itemId)
  self.modules.module_petGeneFruit:setData(itemId)
end

return this
