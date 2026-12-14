local GameObject = CS.UnityEngine.GameObject
local Vector2 = CS.UnityEngine.Vector2
local Vector3 = CS.UnityEngine.Vector3
local Color = CS.UnityEngine.Color
local RectTransform = CS.UnityEngine.RectTransform
local TextAnchor = CS.UnityEngine.TextAnchor
local T_RectTransform = typeof(RectTransform)
local T_Image = typeof(CS.UnityEngine.UI.Image)
local T_Button = typeof(CS.UnityEngine.UI.Button)
local T_TMP_Text = typeof(CS.TMPro.TextMeshProUGUI)
local T_ScrollRect = typeof(CS.UnityEngine.UI.ScrollRect)
local T_Mask = typeof(CS.UnityEngine.UI.Mask)
local T_ContentSizeFitter = typeof(CS.UnityEngine.UI.ContentSizeFitter)
local T_VerticalLayoutGroup = typeof(CS.UnityEngine.UI.VerticalLayoutGroup)
local T_LayoutElement = typeof(CS.UnityEngine.UI.LayoutElement)
local T_TMP_InputField = typeof(CS.TMPro.TMP_InputField)
local T_RectMask2D = typeof(CS.UnityEngine.UI.RectMask2D)
local HorizontalAlignmentOptions = CS.TMPro.HorizontalAlignmentOptions
local VerticalAlignmentOptions = CS.TMPro.VerticalAlignmentOptions
local TextOverflowModes = CS.TMPro.TextOverflowModes
local COMMON_FONT_ASSET = "LangRes/COM/UI/UI_Font/UI_Text_SYSY_COM.asset"
local PANEL_WIDTH = 920
local PANEL_HEIGHT = 560
local ITEM_HEIGHT = 56
local TabLocal = "local"
local TabCloud = "cloud"
local LoginAccountListView, Super = System.NewClass("LoginAccountListView", BaseView)
LoginAccountListView.uiResCls = UI_EmptyPanelResource

function LoginAccountListView:ctor()
  Super.ctor(self)
  self.model = LoginAccountListModel.Instance
  self.controller = LoginAccountListController.Instance
  self._runtimeGos = {}
  self._activeTab = TabLocal
end

function LoginAccountListView:OnBuildView()
  Super.OnBuildView(self)
  self:_BuildRuntimeUI()
end

function LoginAccountListView:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnLoginAccountListChanged, self._RefreshAll, self)
end

function LoginAccountListView:RegisterEvents()
end

function LoginAccountListView:OnEnterView()
  Super.OnEnterView(self)
  self.controller:InitAccountList()
  self:_RefreshAll()
end

function LoginAccountListView:OnExitView()
  self:_DestroyRuntimeUI()
  if self.gameObject and not IsNil(self.gameObject) then
    self.gameObject:SetActive(false)
  end
  Super.OnExitView(self)
end

function LoginAccountListView:_GetFontAsset()
  if self._fontAsset ~= nil then
    return self._fontAsset
  end
  self._fontAsset = self:LoadAsset(COMMON_FONT_ASSET)
  if not self._fontAsset then
    self._fontAsset = CS.TMPro.TMP_Settings.defaultFontAsset
  end
  return self._fontAsset
end

function LoginAccountListView:_ApplyTmpAlign(label, hAlign, vAlign)
  if not label then
    return
  end
  label.horizontalAlignment = hAlign
  label.verticalAlignment = vAlign
end

function LoginAccountListView:_CreateGo(name, parent)
  local go = GameObject(name)
  local parentTf = parent
  if nil ~= parent and nil ~= parent.transform then
    parentTf = parent.transform
  end
  if nil ~= parent and nil ~= parent.gameObject then
    go.layer = parent.gameObject.layer
  end
  local rt = go:GetComponent(T_RectTransform)
  rt = rt or go:AddComponent(T_RectTransform)
  go.transform:SetParent(parentTf, false)
  rt = go:GetComponent(T_RectTransform) or rt
  if not rt then
    Logger.Error("[LoginAccountListView] 无法创建 RectTransform:", name)
  end
  return go
end

function LoginAccountListView:_GetRect(go)
  if not go then
    return nil
  end
  return go:GetComponent(T_RectTransform)
end

function LoginAccountListView:_DestroyGo(go)
  if IsNil(go) then
    return
  end
  go:SetActive(false)
  go.transform:SetParent(nil, false)
  GameObject.Destroy(go)
end

function LoginAccountListView:_Track(go)
  table.insert(self._runtimeGos, go)
  return go
end

function LoginAccountListView:_DestroyRuntimeUI()
  if self._runtimeGos then
    for i = #self._runtimeGos, 1, -1 do
      self:_DestroyGo(self._runtimeGos[i])
      self._runtimeGos[i] = nil
    end
  end
  self._runtimeGos = {}
  self._listContent = nil
  self._listScrollRect = nil
  self._localTabBtn = nil
  self._cloudTabBtn = nil
  self._localTabBg = nil
  self._cloudTabBg = nil
  self._tipText = nil
  self._searchInput = nil
  self._fontAsset = nil
end

function LoginAccountListView:_StretchFull(rt)
  if not rt then
    return
  end
  rt.anchorMin = Vector2.zero
  rt.anchorMax = Vector2.one
  rt.offsetMin = Vector2.zero
  rt.offsetMax = Vector2.zero
  rt.localScale = Vector3.one
end

function LoginAccountListView:_CreateLabel(parent, name, text, fontSize)
  local go = self:_CreateGo(name, parent)
  local rt = self:_GetRect(go)
  if rt then
    self:_StretchFull(rt)
  end
  local label = go:AddComponent(T_TMP_Text)
  if not label then
    Logger.Error("[LoginAccountListView] AddComponent TextMeshProUGUI 失败:", name)
    return nil
  end
  local font = self:_GetFontAsset()
  if font then
    label.font = font
  end
  label.fontSize = fontSize
  label.color = Color.white
  label.enableWordWrapping = false
  label.overflowMode = TextOverflowModes.Overflow
  label.raycastTarget = false
  label.text = text or ""
  return label
end

function LoginAccountListView:_BuildRuntimeUI()
  local root = self.ui.uiNode
  local rootRt = self:_GetRect(root)
  if rootRt then
    self:_StretchFull(rootRt)
  end
  local maskGo = self:_CreateGo("AccountList_Mask", root.transform)
  self:_StretchFull(self:_GetRect(maskGo))
  local maskImg = maskGo:AddComponent(T_Image)
  maskImg.color = Color(0, 0, 0, 0.55)
  maskImg.raycastTarget = true
  maskGo:AddComponent(T_Button)
  self:AddButtonClickListener(maskGo, function()
    self.controller:CloseAccountList()
  end)
  self:_Track(maskGo)
  local panelGo = self:_CreateGo("AccountList_Panel", root.transform)
  local panelRt = self:_GetRect(panelGo)
  if panelRt then
    panelRt.anchorMin = Vector2(0.5, 0.5)
    panelRt.anchorMax = Vector2(0.5, 0.5)
    panelRt.pivot = Vector2(0.5, 0.5)
    panelRt.sizeDelta = Vector2(PANEL_WIDTH, PANEL_HEIGHT)
    panelRt.anchoredPosition = Vector2.zero
  end
  local panelImg = panelGo:AddComponent(T_Image)
  panelImg.color = Color(0.08, 0.1, 0.14, 0.96)
  panelImg.raycastTarget = true
  self:_Track(panelGo)
  local titleGo = self:_CreateGo("Title", panelGo.transform)
  local titleRt = self:_GetRect(titleGo)
  if titleRt then
    titleRt.anchorMin = Vector2(0, 1)
    titleRt.anchorMax = Vector2(1, 1)
    titleRt.pivot = Vector2(0.5, 1)
    titleRt.sizeDelta = Vector2(0, 56)
    titleRt.anchoredPosition = Vector2(0, -8)
  end
  local titleText = titleGo:AddComponent(T_TMP_Text)
  local titleFont = self:_GetFontAsset()
  if titleFont then
    titleText.font = titleFont
  end
  titleText.fontSize = 28
  self:_ApplyTmpAlign(titleText, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle)
  titleText.color = Color.white
  titleText.text = "账号列表"
  titleText.raycastTarget = false
  local closeGo = self:_CreateGo("Btn_Close", panelGo.transform)
  local closeRt = self:_GetRect(closeGo)
  if closeRt then
    closeRt.anchorMin = Vector2(1, 1)
    closeRt.anchorMax = Vector2(1, 1)
    closeRt.pivot = Vector2(1, 1)
    closeRt.sizeDelta = Vector2(64, 48)
    closeRt.anchoredPosition = Vector2(-8, -8)
  end
  local closeImg = closeGo:AddComponent(T_Image)
  closeImg.color = Color(1, 1, 1, 0.08)
  closeGo:AddComponent(T_Button)
  local closeText = self:_CreateLabel(closeGo, "Text", "×", 30)
  if closeText then
    self:_ApplyTmpAlign(closeText, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle)
  end
  self:AddButtonClickListener(closeGo, function()
    self.controller:CloseAccountList()
  end)
  self:_BuildSearchBar(panelGo.transform)
  self:_BuildTabBar(panelGo.transform)
  self._listContent = self:_BuildListArea(panelGo.transform)
  local tipGo = self:_CreateGo("Tip", panelGo.transform)
  local tipRt = self:_GetRect(tipGo)
  if tipRt then
    tipRt.anchorMin = Vector2(0, 0)
    tipRt.anchorMax = Vector2(1, 0)
    tipRt.pivot = Vector2(0.5, 0)
    tipRt.sizeDelta = Vector2(-24, 36)
    tipRt.anchoredPosition = Vector2(0, 8)
  end
  local tipText = tipGo:AddComponent(T_TMP_Text)
  local tipFont = self:_GetFontAsset()
  if tipFont then
    tipText.font = tipFont
  end
  tipText.fontSize = 18
  self:_ApplyTmpAlign(tipText, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle)
  tipText.color = Color(0.75, 0.8, 0.85, 1)
  tipText.raycastTarget = false
  self._tipText = tipText
end

function LoginAccountListView:_BuildSearchBar(parent)
  local searchGo = self:_CreateGo("SearchBar", parent)
  local searchRt = self:_GetRect(searchGo)
  if searchRt then
    searchRt.anchorMin = Vector2(0, 1)
    searchRt.anchorMax = Vector2(1, 1)
    searchRt.pivot = Vector2(0.5, 1)
    searchRt.sizeDelta = Vector2(-48, 44)
    searchRt.anchoredPosition = Vector2(0, -64)
  end
  local searchBg = searchGo:AddComponent(T_Image)
  searchBg.color = Color(1, 1, 1, 0.08)
  local areaGo = self:_CreateGo("TextArea", searchGo.transform)
  local areaRt = self:_GetRect(areaGo)
  if areaRt then
    areaRt.anchorMin = Vector2.zero
    areaRt.anchorMax = Vector2.one
    areaRt.offsetMin = Vector2(12, 4)
    areaRt.offsetMax = Vector2(-12, -4)
  end
  areaGo:AddComponent(T_RectMask2D)
  local placeholderGo = self:_CreateGo("Placeholder", areaGo.transform)
  local placeholderRt = self:_GetRect(placeholderGo)
  if placeholderRt then
    self:_StretchFull(placeholderRt)
  end
  local placeholder = placeholderGo:AddComponent(T_TMP_Text)
  local font = self:_GetFontAsset()
  if font then
    placeholder.font = font
  end
  placeholder.fontSize = 20
  placeholder.color = Color(0.55, 0.6, 0.65, 1)
  placeholder.text = "搜索账号 / 服务器 / 说明"
  placeholder.raycastTarget = false
  self:_ApplyTmpAlign(placeholder, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle)
  local textGo = self:_CreateGo("Text", areaGo.transform)
  local textRt = self:_GetRect(textGo)
  if textRt then
    self:_StretchFull(textRt)
  end
  local textComp = textGo:AddComponent(T_TMP_Text)
  if font then
    textComp.font = font
  end
  textComp.fontSize = 20
  textComp.color = Color.white
  textComp.raycastTarget = false
  self:_ApplyTmpAlign(textComp, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle)
  local input = searchGo:AddComponent(T_TMP_InputField)
  input.textViewport = areaRt
  input.textComponent = textComp
  input.placeholder = placeholder
  input.fontAsset = font
  input.pointSize = 20
  input.caretColor = Color.white
  input.selectionColor = Color(0.3, 0.5, 0.8, 0.45)
  self._searchInput = input
  self:AddInputValueChangeListener(searchGo, function(str)
    self.controller:SetSearchKeyword(str)
  end)
end

function LoginAccountListView:_BuildTabBar(parent)
  local tabBarGo = self:_CreateGo("TabBar", parent)
  local tabBarRt = self:_GetRect(tabBarGo)
  if tabBarRt then
    tabBarRt.anchorMin = Vector2(0, 1)
    tabBarRt.anchorMax = Vector2(1, 1)
    tabBarRt.pivot = Vector2(0.5, 1)
    tabBarRt.sizeDelta = Vector2(-48, 44)
    tabBarRt.anchoredPosition = Vector2(0, -116)
  end
  self._localTabBtn, self._localTabBg = self:_CreateTabButton(tabBarGo.transform, "Tab_Local", "本地账号", -1)
  self._cloudTabBtn, self._cloudTabBg = self:_CreateTabButton(tabBarGo.transform, "Tab_Cloud", "云账号", 1)
  self:AddButtonClickListener(self._localTabBtn, function()
    self:_SwitchTab(TabLocal)
  end)
  self:AddButtonClickListener(self._cloudTabBtn, function()
    self:_SwitchTab(TabCloud)
  end)
  self:_RefreshTabVisual()
end

function LoginAccountListView:_CreateTabButton(parent, name, label, side)
  local btnGo = self:_CreateGo(name, parent)
  local btnRt = self:_GetRect(btnGo)
  if btnRt then
    if side < 0 then
      btnRt.anchorMin = Vector2(0, 0)
      btnRt.anchorMax = Vector2(0.5, 1)
      btnRt.offsetMin = Vector2(0, 0)
      btnRt.offsetMax = Vector2(-4, 0)
    else
      btnRt.anchorMin = Vector2(0.5, 0)
      btnRt.anchorMax = Vector2(1, 1)
      btnRt.offsetMin = Vector2(4, 0)
      btnRt.offsetMax = Vector2(0, 0)
    end
  end
  local bg = btnGo:AddComponent(T_Image)
  bg.color = Color(1, 1, 1, 0.08)
  btnGo:AddComponent(T_Button)
  local text = self:_CreateLabel(btnGo, "Text", label, 22)
  self:_ApplyTmpAlign(text, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle)
  return btnGo, bg
end

function LoginAccountListView:_BuildListArea(parent)
  local listGo = self:_CreateGo("ListArea", parent)
  local listRt = self:_GetRect(listGo)
  if listRt then
    listRt.anchorMin = Vector2(0, 0)
    listRt.anchorMax = Vector2(1, 1)
    listRt.offsetMin = Vector2(24, 48)
    listRt.offsetMax = Vector2(-24, -168)
  end
  local scrollGo = self:_CreateGo("Scroll", listGo.transform)
  local scrollRt = self:_GetRect(scrollGo)
  if scrollRt then
    self:_StretchFull(scrollRt)
  end
  local scrollImg = scrollGo:AddComponent(T_Image)
  scrollImg.color = Color(1, 1, 1, 0.04)
  scrollImg.raycastTarget = true
  scrollGo:AddComponent(T_Mask).showMaskGraphic = false
  local scrollRect = scrollGo:AddComponent(T_ScrollRect)
  scrollRect.horizontal = false
  scrollRect.vertical = true
  scrollRect.movementType = CS.UnityEngine.UI.ScrollRect.MovementType.Clamped
  scrollRect.scrollSensitivity = CommonDefine.ScrollSensitivity
  self._listScrollRect = scrollRect
  local contentGo = self:_CreateGo("Content", scrollGo.transform)
  local contentRt = self:_GetRect(contentGo)
  if contentRt then
    contentRt.anchorMin = Vector2(0, 1)
    contentRt.anchorMax = Vector2(1, 1)
    contentRt.pivot = Vector2(0.5, 1)
    contentRt.anchoredPosition = Vector2.zero
    contentRt.sizeDelta = Vector2(0, 0)
  end
  local vlg = contentGo:AddComponent(T_VerticalLayoutGroup)
  vlg.childAlignment = TextAnchor.UpperCenter
  vlg.childControlHeight = true
  vlg.childControlWidth = true
  vlg.childForceExpandHeight = false
  vlg.childForceExpandWidth = true
  vlg.spacing = 6
  vlg.padding = CS.UnityEngine.RectOffset(6, 6, 6, 6)
  local fitter = contentGo:AddComponent(T_ContentSizeFitter)
  fitter.verticalFit = CS.UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize
  fitter.horizontalFit = CS.UnityEngine.UI.ContentSizeFitter.FitMode.Unconstrained
  scrollRect.content = contentRt
  scrollRect.viewport = scrollRt
  return contentGo.transform
end

function LoginAccountListView:_SwitchTab(tab)
  if self._activeTab == tab then
    return
  end
  self._activeTab = tab
  self:_RefreshTabVisual()
  self:_RefreshList()
  if self._listScrollRect then
    self._listScrollRect.verticalNormalizedPosition = 1
  end
end

function LoginAccountListView:_RefreshTabVisual()
  local activeColor = Color(0.35, 0.55, 0.85, 0.95)
  local idleColor = Color(1, 1, 1, 0.08)
  if self._localTabBg then
    if self._activeTab == TabLocal then
      self._localTabBg.color = activeColor
    else
      self._localTabBg.color = idleColor
    end
  end
  if self._cloudTabBg then
    if self._activeTab == TabCloud then
      self._cloudTabBg.color = activeColor
    else
      self._cloudTabBg.color = idleColor
    end
  end
end

function LoginAccountListView:_ClearChildren(contentTrans)
  if not contentTrans then
    return
  end
  for i = contentTrans.childCount - 1, 0, -1 do
    self:_DestroyGo(contentTrans:GetChild(i).gameObject)
  end
end

function LoginAccountListView:_FormatRecordText(record)
  local account = record.account or ""
  local serverName = record.serverName or ""
  if "" == serverName and record.serverId ~= nil then
    serverName = tostring(record.serverId)
  end
  local note = record.note or ""
  local base
  if "" == serverName then
    base = account
  else
    base = account .. "  " .. serverName
  end
  if record.uploaded then
    base = base .. "  ✓已上传"
  end
  if "" ~= note then
    return base .. "  [" .. note .. "]"
  end
  return base
end

function LoginAccountListView:_CreateEmptyTip(parent, text)
  local go = self:_CreateGo("EmptyTip", parent)
  local le = go:AddComponent(T_LayoutElement)
  le.minHeight = 48
  le.preferredHeight = 48
  local uiText = self:_CreateLabel(go, "Text", text, 18)
  self:_ApplyTmpAlign(uiText, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle)
  uiText.color = Color(0.6, 0.65, 0.7, 1)
  return go
end

function LoginAccountListView:_CreateSideButton(parent, name, label, color, anchoredX, onClick)
  local btnGo = self:_CreateGo(name, parent)
  local btnRt = self:_GetRect(btnGo)
  if btnRt then
    btnRt.anchorMin = Vector2(1, 0.5)
    btnRt.anchorMax = Vector2(1, 0.5)
    btnRt.pivot = Vector2(1, 0.5)
    btnRt.sizeDelta = Vector2(44, 44)
    btnRt.anchoredPosition = Vector2(anchoredX, 0)
  end
  local btnImg = btnGo:AddComponent(T_Image)
  btnImg.color = color
  btnGo:AddComponent(T_Button)
  local btnText = self:_CreateLabel(btnGo, "Text", label, 22)
  self:_ApplyTmpAlign(btnText, HorizontalAlignmentOptions.Center, VerticalAlignmentOptions.Middle)
  self:AddButtonClickListener(btnGo, onClick)
  return btnGo
end

function LoginAccountListView:_CreateAccountItem(parent, record, isLocal, index)
  local go = self:_CreateGo(isLocal and "LocalItem_" .. index or "CloudItem_" .. index, parent)
  local le = go:AddComponent(T_LayoutElement)
  le.minHeight = ITEM_HEIGHT
  le.preferredHeight = ITEM_HEIGHT
  local bg = go:AddComponent(T_Image)
  bg.color = Color(1, 1, 1, 0.08)
  go:AddComponent(T_Button)
  self:AddButtonClickListener(go, function()
    self.controller:SelectAccountRecord(record)
  end)
  local rightPad = isLocal and 108 or 56
  local labelGo = self:_CreateGo("Label", go.transform)
  local labelRt = self:_GetRect(labelGo)
  if labelRt then
    labelRt.anchorMin = Vector2.zero
    labelRt.anchorMax = Vector2.one
    labelRt.offsetMin = Vector2(12, 0)
    labelRt.offsetMax = Vector2(-rightPad, 0)
  end
  local label = labelGo:AddComponent(T_TMP_Text)
  local font = self:_GetFontAsset()
  if font then
    label.font = font
  end
  label.fontSize = 20
  self:_ApplyTmpAlign(label, HorizontalAlignmentOptions.Left, VerticalAlignmentOptions.Middle)
  label.color = Color.white
  label.text = self:_FormatRecordText(record)
  label.enableWordWrapping = false
  label.overflowMode = TextOverflowModes.Ellipsis
  label.raycastTarget = false
  if isLocal then
    local uploadColor = record.uploaded and Color(0.3, 0.7, 0.4, 0.9) or Color(0.35, 0.55, 0.85, 0.9)
    self:_CreateSideButton(go, "Btn_Upload", "↑", uploadColor, -56, function()
      self.controller:BeginUploadAccountRecord(record)
    end)
    self:_CreateSideButton(go, "Btn_DeleteLocal", "×", Color(0.75, 0.3, 0.3, 0.9), -6, function()
      Alert.ShowStr("确认删除该本地记录？", function()
      end, function()
        self.controller:DeleteLocalAccountRecord(record)
      end)
    end)
  else
    self:_CreateSideButton(go, "Btn_DeleteCloud", "×", Color(0.75, 0.3, 0.3, 0.9), -6, function()
      Alert.ShowStr("确认从云端删除该账号？", function()
      end, function()
        self.controller:DeleteCloudAccountRecord(record)
      end)
    end)
  end
  return go
end

function LoginAccountListView:_RefreshAll()
  self:_RefreshTabVisual()
  self:_RefreshList()
  self:_RefreshTip()
end

function LoginAccountListView:_RefreshList()
  self:_ClearChildren(self._listContent)
  if self._activeTab == TabCloud then
    self:_FillCloudList()
  else
    self:_FillLocalList()
  end
end

function LoginAccountListView:_FillLocalList()
  local count = self.model:GetFilteredLocalAccountCount()
  if 0 == count then
    local keyword = self.model:GetSearchKeyword() or ""
    if "" ~= keyword then
      self:_CreateEmptyTip(self._listContent, "无匹配本地账号")
    else
      self:_CreateEmptyTip(self._listContent, "暂无本地账号")
    end
    return
  end
  for i = 1, count do
    local record = self.model:GetFilteredLocalAccountAt(i)
    self:_CreateAccountItem(self._listContent, record, true, i)
  end
end

function LoginAccountListView:_FillCloudList()
  local count = self.model:GetFilteredCloudAccountCount()
  if 0 == count then
    local keyword = self.model:GetSearchKeyword() or ""
    if "" ~= keyword then
      self:_CreateEmptyTip(self._listContent, "无匹配云账号")
    else
      self:_CreateEmptyTip(self._listContent, "暂无云账号")
    end
    return
  end
  for i = 1, count do
    local record = self.model:GetFilteredCloudAccountAt(i)
    self:_CreateAccountItem(self._listContent, record, false, i)
  end
end

function LoginAccountListView:_RefreshTip()
  if not self._tipText then
    return
  end
  local err = self.model:GetCloudLoadError()
  if self.model:IsUploading() then
    self._tipText.text = "正在上传..."
  elseif self.model:IsCloudLoading() then
    self._tipText.text = "正在拉取云列表..."
  elseif err then
    self._tipText.text = "云列表拉取失败（可用本地列表）: " .. tostring(err)
  else
    self._tipText.text = "标签切换本地/云；搜索过滤当前页；↑上传须≥4字说明；×可删；✓已上传；列表可滚动"
  end
end

return LoginAccountListView
