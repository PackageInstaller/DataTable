local QuickAccountComp, Super = System.NewComponent("QuickAccountComp")
local GameObject = CS.UnityEngine.GameObject
local Vector2 = CS.UnityEngine.Vector2
local Vector3 = CS.UnityEngine.Vector3
local Color = CS.UnityEngine.Color
local T_RectTransform = typeof(CS.UnityEngine.RectTransform)
local T_Image = typeof(CS.UnityEngine.UI.Image)
local T_Button = typeof(CS.UnityEngine.UI.Button)
local T_TMP_Text = typeof(CS.TMPro.TMP_Text)
local T_TMP_UGUI = typeof(CS.TMPro.TextMeshProUGUI)
local HorizontalAlignmentOptions = CS.TMPro.HorizontalAlignmentOptions
local VerticalAlignmentOptions = CS.TMPro.VerticalAlignmentOptions
local BtnSize = 52
local BtnGap = 10
local BtnText = "▼"

function QuickAccountComp:ctor(serverBtnGo)
  Super.ctor(self)
  self._serverBtnGo = serverBtnGo
  self._btnGo = nil
end

function QuickAccountComp:OnBind(binder)
  self.binder = binder
  if IsNil(self._serverBtnGo) then
    return
  end
  self:_EnsureButton()
  if IsNil(self._btnGo) then
    return
  end
  self.binder:BindToVisible(self._btnGo, function()
    return LoginAccountListController.Instance:IsFeatureEnabled()
  end)
  self.binder:BindButtonClick(self._btnGo, function()
    LoginAccountListController.Instance:OpenAccountList()
  end)
end

function QuickAccountComp:_EnsureButton()
  if self._btnGo and not IsNil(self._btnGo) then
    return
  end
  local serverBtn = self._serverBtnGo
  local go = GameObject("Btn_AccountList")
  go.layer = serverBtn.layer
  local rt = go:AddComponent(T_RectTransform)
  go.transform:SetParent(serverBtn.transform, false)
  rt = go:GetComponent(T_RectTransform) or rt
  if not rt then
    Logger.Error("[QuickAccountComp] 缺少 RectTransform")
    GameObject.Destroy(go)
    return
  end
  rt.anchorMin = Vector2(1, 0.5)
  rt.anchorMax = Vector2(1, 0.5)
  rt.pivot = Vector2(0.5, 0.5)
  rt.localScale = Vector3.one
  rt.sizeDelta = Vector2(BtnSize, BtnSize)
  rt.anchoredPosition = Vector2(BtnSize * 0.5 + BtnGap, 0)
  local bg = go:AddComponent(T_Image)
  bg.color = Color(0.18, 0.22, 0.3, 0.98)
  local iconGo = GameObject("Icon")
  iconGo.layer = go.layer
  local iconRt = iconGo:AddComponent(T_RectTransform)
  iconGo.transform:SetParent(go.transform, false)
  iconRt = iconGo:GetComponent(T_RectTransform) or iconRt
  if iconRt then
    iconRt.anchorMin = Vector2.zero
    iconRt.anchorMax = Vector2.one
    iconRt.offsetMin = Vector2.zero
    iconRt.offsetMax = Vector2.zero
  end
  local iconText = iconGo:AddComponent(T_TMP_UGUI)
  if not iconText then
    Logger.Error("[QuickAccountComp] 创建 TMP 失败")
    GameObject.Destroy(go)
    return
  end
  local font = self:_GetFont()
  if font then
    iconText.font = font
  end
  iconText.fontSize = 28
  iconText.horizontalAlignment = HorizontalAlignmentOptions.Center
  iconText.verticalAlignment = VerticalAlignmentOptions.Middle
  iconText.color = Color(1, 1, 1, 1)
  iconText.raycastTarget = false
  iconText.text = BtnText
  local btn = go:AddComponent(T_Button)
  btn.transition = CS.UnityEngine.UI.Selectable.Transition.None
  btn.targetGraphic = bg
  go.transform:SetAsLastSibling()
  go:SetActive(true)
  self._btnGo = go
end

function QuickAccountComp:_GetFont()
  local serverBtn = self._serverBtnGo
  if serverBtn and not IsNil(serverBtn) then
    local root = serverBtn.transform.root
    if root then
      local tmpText = root:GetComponentInChildren(T_TMP_Text, true)
      if tmpText and tmpText.font then
        return tmpText.font
      end
    end
  end
  return CS.TMPro.TMP_Settings.defaultFontAsset
end

function QuickAccountComp:OnUnbind()
  if self._btnGo and not IsNil(self._btnGo) then
    GameObject.Destroy(self._btnGo)
  end
  self._btnGo = nil
  self._serverBtnGo = nil
  Super.OnUnbind(self)
end

return QuickAccountComp
