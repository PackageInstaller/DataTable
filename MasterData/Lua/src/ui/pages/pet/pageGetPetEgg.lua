local page = class("pageGetPetEgg", G_UIPageBase)
local petEggTpl = L_GameTpl:getPetEggTpl()
local wordsTpl = L_GameTpl:getWordsTpl()

function page:ctor(...)
  page.super.ctor(self, ...)
  self.data = {
    info = nil,
    onSkipAll = nil,
    closeBack = nil
  }
end

function page.bind()
  return {
    egg_Icon = "",
    egg_name = "",
    lockPetImage = "Page/Common/tex_common_icon_lock02",
    lockPetImageColor = CS.UnityEngine.Color(1, 1, 1, 0.3),
    active_btn_skip = false,
    active_txt_close = true
  }
end

function page.methods()
  return {
    onClick_close = function(self)
      L_UI:close(self.pageName)
    end,
    onClick_skip = function(self)
      if self.data.onSkipAll then
        self.data.onSkipAll()
        L_UI:close(self.pageName)
      end
    end,
    onClick_lockPetEggFunction = function(self)
    end
  }
end

function page:preOpen(options)
  page.super.preOpen(self, options)
  self.data.info = options
  self.data.onSkipAll = options.onSkipAll
  if options.callback ~= nil then
    self.data.closeBack = options.callback
  end
  self:initPage()
end

function page:close(options)
  page.super.close(self, options)
  L_PetStore:call(L_PetStore.event.closeGetPetEgg)
  self:disposeRecoverTimer()
  local closeBack = self.data.closeBack
  if closeBack ~= nil then
    self.data.closeBack = nil
    closeBack()
  end
end

function page:initPage()
  local eggTpl = petEggTpl:getTplById(self.data.info.configId)
  local name = petEggTpl:getName(eggTpl)
  local icon = petEggTpl:getEggImgLong(eggTpl)
  self.bind.egg_Icon = icon
  self.bind.egg_name = name
  self:checkShowSkipButton()
  self:checkSkipTxtObj()
  self:playShakeAudio()
end

function page:playShakeAudio()
  self.shakeTimer = Timer.new(function()
    L_AudioUtil.playSound("Play_SFX_System_HUD_General_Reward_Egg_Shake")
  end, 2, -1, false)
  self.shakeTimer:start()
end

function page:disposeRecoverTimer()
  if self.shakeTimer ~= nil then
    Timer.remove(self.shakeTimer)
  end
  self.shakeTimer = nil
end

function page:checkShowSkipButton()
  self.bind.active_btn_skip = C_RewardMgr.HasMorePetEgg()
end

function page:checkSkipTxtObj()
  self.bind.active_txt_close = not C_InputManager.IsEnableGamePad
end

return page
