local UICommonBtnVibes, Super = System.NewComponent("UICommonBtnVibes")

function UICommonBtnVibes:ctor(uiNode, btnFunc, btnText)
  Super.ctor(self)
  self.ui = UI_Common_Btn_VibesResource(uiNode)
  self.btnFunc = btnFunc
  self.btnText = Vue.ref(btnText)
end

function UICommonBtnVibes:OnBind(binder)
  binder:onDestroy(function()
    self.btnFunc = nil
  end)
  binder:BindButtonClick(self.ui.Btn_Click, function()
    if self.btnFunc then
      self.btnFunc()
    end
  end)
  binder:BindToText(self.ui.Text_Effect, function()
    return LT.Text(self.btnText.value, true)
  end)
end

return UICommonBtnVibes
