local this = class("settingAdapter_mobile", require(L_R.store .. "setting.adapter.settingAdapter"))

function this:ctor()
  C_InputManager.InitializeMobileMode()
end

return this
