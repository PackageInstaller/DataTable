local this = class("settingAdapter_pc", require(L_R.store .. "setting.adapter.settingAdapter"))

function this:ctor()
  C_InputManager.InitializePCMode()
end

return this
