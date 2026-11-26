local this = class("cellActivitySurveyKibo", G_UIModuleBase)
local ColorNames = {
  "img_label_min",
  "img_label_max",
  "img_label_other"
}

function this.bind()
  return {
    image = "",
    num = "",
    isFinish = false,
    score = "",
    img_label_other = nil,
    img_label_min = nil,
    img_label_max = nil
  }
end

function this.methods()
  return {
    onClick = function(self)
      if not self.bind.id then
        return
      end
      C_MapManager:trackBoki(self.bind.id)
    end
  }
end

function this:open()
  if self.bindComponents.gb_pet_image then
    self.bindComponents.gb_pet_image.transform.localScale = self.bind.localScale
    self.bindComponents.gb_pet_image.transform.localPosition = self.bind.offsetPos
  end
  for index, compName in pairs(ColorNames) do
    local comName = ColorNames[index]
    self.bind[comName] = self.bind.colorIndex == index
  end
end

function this:show()
  if self.bind.isInit then
    local ani = "Unfinish"
    if self.bind.isFinish then
      ani = "Finish"
    end
    self.bindComponents.cellAni:Play(ani)
  else
    L_TimerManager:newOrResetTimer(self, "SimulateClick", function()
      if self.bindComponents then
        self.bindComponents.cellAni:Play("Unfinish")
        if self.bind.isFinish then
          self.bindComponents.cellAni:SetTrigger("finishin")
        end
      end
    end, 0.5)
  end
end

return this
