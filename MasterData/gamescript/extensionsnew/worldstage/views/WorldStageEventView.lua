local TextMeshProUGUI = CS.TMPro.TextMeshProUGUI
local typeof = _ENV.typeof
local TMPTypewriter = CS.TMPTypewriter
local Vector2 = CS.UnityEngine.Vector2
local TextAlignmentOptions = CS.TMPro.TextAlignmentOptions
local gearSoundMap = {
  [CommonDefine.GearItemType.Beacon] = {
    "EXPLORE_FOGCRYSTAL_TAKEEFFECT",
    "Play_Explore_Vfx_MistDispel"
  }
}
local OptionCfgFallbackList = {
  "RelicConfig",
  "EnchantConfig",
  "Skill"
}
local WorldStageEventView, Super = NewClass("WorldStageEventView", BaseView)
WorldStageEventView.uiResCls = UI_Dbgcopy_Popup_Event_NewResource

function WorldStageEventView:ctor(gearData, _, callBack, tearDown)
  Super.ctor(self)
  self._gearData = gearData
  self._callFunc = callBack
  self._tearDown = tearDown
  self._optionUIObjList = {}
  self._nodeType2PostSoundMap = {
    [DT.GetConstant("RelicKeyMapNodeType")] = "Play_Explore_Popup_Getkey"
  }
  self._banClick = false
  self._visible = true
  self._validOptions = {}
  self._eventId = nil
  self._textTitle = ""
  self._textDesc = ""
  self._imageBG = ""
  self._musicEvt = ""
end

function WorldStageEventView:OnBuildView()
  self:LoadAllLangFont(self.ui.Text_Desc)
  self:_InitOptionUI()
  self:_InitData()
  self:_MountCommonPopupTips()
end

function WorldStageEventView:RegisterEvents()
  self:_RegisterOptionEvents()
  self:AddButtonClickListener(self.ui.Btn_Block_Window, function()
    self:_ToggleVisible()
  end)
end

function WorldStageEventView:OnEnterView()
  Super.OnEnterView(self)
  self:_PostOpenSound()
  self:_BindEyeBtn()
  WorldStageUtils.BindCommonBtnVibesMVC(self, self.ui.UI_Common_Btn_Vibes, self._gearData and self._gearData.uid)
end

function WorldStageEventView:OnExitView()
  Super.OnExitView(self)
  FrameWaiter.RemoveWaiter(self._frameWaiter)
  if self._tearDown then
    self._tearDown()
  end
end

function WorldStageEventView:SetCallFunc(callBack)
  self._callFunc = callBack
end

function WorldStageEventView:RefreshDataByEventData(eventData)
  local eventId = eventData.data.eventId
  self._eventId = eventId
  self._gearData = eventData
  local eventCfg = DT.Event[eventId] or {}
  self._textTitle = eventCfg.Name or ""
  self._textDesc = eventCfg.Desc or ""
  self._imageBG = eventCfg.Bg or ""
  self._musicEvt = eventCfg.Music or ""
  self._banClick = false
  self:_RefreshValidOptions(eventId, eventData.data.option or {})
  Logger.Debug("EventOptionData:", table.tostring(self._gearData.data))
  for optionIndex = 1, cd.UINodeOptionNum do
    self:_SetOption(eventData, self._validOptions, optionIndex)
  end
  self:_SetOptionItems()
  self:_AdaptTextViewHeight()
  self:_RefreshEventInfo()
end

function WorldStageEventView:OnReqBack(index)
end

function WorldStageEventView:Close()
  Logger.Info("WorldStageEventView.Close>>>>>>", debug.traceback())
  Super.Close(self)
end

function WorldStageEventView:_InitOptionUI()
  local uiOptionNum = CommonDefine.UINodeOptionNum
  for optionIndex = 1, uiOptionNum do
    local optionItem = self.ui["Item_Event_" .. optionIndex]
    local optionUI = self._optionUIObjList[optionIndex]
    if nil == optionUI then
      optionUI = UI_Dbgcopy_Item_Event_Choice_NewResource(optionItem)
      optionUI.Image_Mask:SetActive(false)
      self._optionUIObjList[optionIndex] = optionUI
    end
  end
end

function WorldStageEventView:_RegisterOptionEvents()
  for optionIndex = 1, CommonDefine.UINodeOptionNum do
    local optionUI = self._optionUIObjList[optionIndex]
    if optionUI then
      self:AddButtonClickListener(optionUI.Btn_View, function()
        self:_ShowOptionDisplayPanel(optionIndex)
      end)
      self:AddButtonClickListener(optionUI.Content, System.bind(self._OnClickOption, self, optionIndex))
    end
  end
end

function WorldStageEventView:_InitData()
  self._eventId = nil
  if self._gearData and self._gearData.data then
    self._eventId = self._gearData.data.eventId
  end
  self._validOptions = {}
  if self._eventId then
    self:RefreshDataByEventData(self._gearData)
  end
end

function WorldStageEventView:_MountCommonPopupTips()
  local commonPopupTipsData = {
    sizeType = CommonDefine.PopupTipsType.L,
    textTitleCN = self._textTitle,
    clickFunc = nil
  }
  self:AddViewComponent(self.ui.UI_Common_Popup_Tips_L, UICompCommonPopupTips, commonPopupTipsData)
end

function WorldStageEventView:_RefreshEventInfo()
  self:SetText(self.ui.Text_Desc, LT.Text(self._textDesc))
  self:SetImage(self.ui.Image_D_Event, self._imageBG)
  self.ui.Image_D_Event:SetActive(self._imageBG ~= "")
  if self._musicEvt and "" ~= self._musicEvt then
    AudioManager.Instance:PostSoundEvent(self._musicEvt)
  end
end

function WorldStageEventView:_RefreshValidOptions(eventId, options)
  self._validOptions = {}
  local eventCfg = DT.Event[eventId] or {}
  local checkKey = "ChoiceDesc"
  for optionIndex = 1, CommonDefine.MaxNodeOptionNum do
    local optionData = table.clone(options[optionIndex] or {})
    if not optionData.isHide and eventCfg[checkKey .. optionIndex] then
      optionData.realIndex = optionIndex
      table.insert(self._validOptions, optionData)
    end
  end
end

function WorldStageEventView:_SetOption(eventData, options, optionIndex)
  if not options or not options[optionIndex] then
    return
  end
  local eventId = eventData.data.eventId
  local optionData = options and options[optionIndex] or {}
  local eventCfg = DT.Event[eventId] or {}
  local realIndex = optionData.realIndex or optionIndex
  optionData.optionArgs = {}
  local optionDesc = LT.Text(eventCfg["ChoiceDesc" .. realIndex]) or ""
  local maxReplaceArgsCount = 5
  for matchStr in string.gmatch(optionDesc, "%[ExDesc%d+%]") do
    local text = ""
    if optionData.exDescs and optionData.exDescs[matchStr] then
      text = LT.Text(optionData.exDescs[matchStr])
    end
    optionDesc = string.gsub(optionDesc, "%[ExDesc%d+%]", text, 1)
  end
  for i = 1, maxReplaceArgsCount do
    if string.find(optionDesc, "Arg" .. i) then
      optionDesc = string.replace(optionDesc, "Arg" .. i, math.abs(math.ceil(optionData["Arg" .. i] or 0)))
      local parsedDesc, cfgName, cfgId = self:_ParseOptionText(optionDesc)
      optionDesc = parsedDesc
      if cfgName and cfgId then
        table.insert(optionData.optionArgs, {cfgName = cfgName, cfgId = cfgId})
      end
    end
  end
  optionData.optionDesc = optionDesc or ""
end

function WorldStageEventView:_SetOptionItems()
  for optionIndex = 1, cd.UINodeOptionNum do
    local optionUI = self._optionUIObjList[optionIndex]
    local optionData = self._validOptions[optionIndex]
    optionUI.uiNode:SetActive(nil ~= optionData)
    self:SetText(optionUI.Text_Desc, LT.Text(optionData and optionData.optionDesc or ""))
    local optionArgs = optionData and optionData.optionArgs or {}
    optionUI.Btn_View:SetActive(#optionArgs > 0)
    local textTf = optionUI.Text_Desc:GetComponent(typeof(CS.UnityEngine.RectTransform))
    local contentTf = optionUI.Content:GetComponent(typeof(CS.UnityEngine.RectTransform))
    local size = textTf.sizeDelta.x
    StrUtils.SetPreferredHeight(optionUI.Text_Desc, 20)
    if textTf.sizeDelta.y > 120 then
      optionUI.Text_DescView:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect)).enabled = true
      contentTf.sizeDelta = textTf.sizeDelta
      textTf.anchoredPosition = Vector2(0, 0)
      textTf.sizeDelta = Vector2(size, 0)
      optionUI.Text_Desc:GetComponent(typeof(CS.TMPro.TMP_Text)).alignment = TextAlignmentOptions.TopLeft
      optionUI.Text_DescView:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect)).verticalNormalizedPosition = 1
    else
      contentTf.sizeDelta = Vector2(size, 100)
      textTf.sizeDelta = Vector2(size, 100)
      contentTf.anchoredPosition = Vector2(0.5 * size, -50)
      textTf.anchoredPosition = Vector2(0, -50)
      optionUI.Text_DescView:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect)).enabled = false
      optionUI.Text_Desc:GetComponent(typeof(CS.TMPro.TMP_Text)).alignment = TextAlignmentOptions.MidlineLeft
    end
    optionUI.Image_Mask:SetActive(optionData and false == optionData.isChoose)
  end
end

function WorldStageEventView:_ParseOptionText(content)
  local pattern = "%((%w+)%.(%d+)%)"
  local rawCfgName, cfgIdStr = string.match(content, pattern)
  local cfgId = tonumber(cfgIdStr)
  local cfgName = rawCfgName
  if rawCfgName and cfgId then
    cfgName, cfgId = self:_ResolveEventOptionCfgName(rawCfgName, cfgId)
    local cfg = DT[cfgName] and DT[cfgName][cfgId]
    local itemName = cfg and LT.Text(cfg.Name) or ""
    local itemNamePattern = "<[^:]+:(.-)>"
    local rawName = string.match(itemName, itemNamePattern)
    content = string.replace(content, "(" .. rawCfgName .. "." .. cfgIdStr .. ")", rawName or itemName, true)
  end
  return content, cfgName, cfgId
end

function WorldStageEventView:_ShowOptionDisplayPanel(optionIndex)
  local optionData = self._validOptions[optionIndex]
  local optionArgs = optionData and optionData.optionArgs or {}
  local firstArg = optionArgs[1]
  if not firstArg then
    return
  end
  for _, arg in ipairs(optionArgs) do
    local resName, resId = self:_ResolveEventOptionCfgName(arg.cfgName, arg.cfgId)
    arg.cfgName = resName
    arg.cfgId = resId
  end
  local optionDisplayList = {}
  for index, arg in ipairs(optionArgs) do
    optionDisplayList[arg.cfgName] = optionDisplayList[arg.cfgName] or {
      showIdx = index,
      content = {},
      cfgName = arg.cfgName
    }
    table.insert(optionDisplayList[arg.cfgName].content, optionArgs[index])
  end
  table.sort(optionDisplayList, function(a, b)
    return a.showIdx < b.showIdx
  end)
  local finalList = {}
  local showIdx = 0
  for _, data in pairs(optionDisplayList) do
    showIdx = showIdx + 1
    finalList[showIdx] = data
  end
  UIManager.Instance:Reopen(Urls.WorldStageEventOptionView, finalList)
end

function WorldStageEventView:_OnClickOption(index)
  local option = self._validOptions[index]
  if option and option.isChoose == false then
    local eventCfg = DT.Event[self._eventId] or {}
    if eventCfg["Tips" .. index] then
      Alert.ShowStr(eventCfg["Tips" .. index])
    else
      Alert.Show(10714)
    end
    return
  end
  if self._banClick then
    return
  end
  self._banClick = true
  self:BindTimer(1, 0, nil, function()
    self._banClick = false
  end)
  if self._callFunc then
    self:_PostEventSound()
    self._callFunc(option.realIndex, self._eventId, System.fn(self, self.OnReqBack))
  end
end

function WorldStageEventView:_PrintText(textObj, content)
  if nil == content or "" == content then
    return
  end
  self:SetText(textObj, content)
  local textComp = textObj:GetComponent(typeof(TextMeshProUGUI))
  local maxCharacterNum = textComp.textInfo.characterCount
  if 0 == maxCharacterNum then
    FrameWaiter.RemoveWaiter(self._frameWaiter)
    self._frameWaiter = FrameWaiter.OnNextFrame(function()
      self:_PrintText(textObj, content)
    end)
    return
  end
  local updateTime = 0.06
  local totalTime = 0.5
  local playSpeed = math.ceil(maxCharacterNum / math.floor(totalTime / updateTime))
  local compTMPTypewriter = TMPTypewriter.Get(textComp.gameObject)
  compTMPTypewriter.chAppearSpeed = updateTime
  compTMPTypewriter.chFadeInSpeed = 0.5
  compTMPTypewriter.chAppearPace = math.max(1, playSpeed)
  compTMPTypewriter:StartPrinting()
end

function WorldStageEventView:_AdaptTextViewHeight()
  local transform = self.ui.ScrollView:GetComponent(typeof(CS.UnityEngine.RectTransform))
  local optionNum = #self._validOptions
  if self.ui["Selection_Height_" .. optionNum] then
    local rt = self.ui["Selection_Height_" .. optionNum]:GetComponent(typeof(CS.UnityEngine.RectTransform))
    transform.sizeDelta = Vector2(transform.sizeDelta.x, rt.rect.height)
  end
end

function WorldStageEventView:_PostEventSound(opIdx)
  local nodeCfg = DT.MapNode[self._gearData.tid]
  local nodeTypeCfg = nodeCfg and nodeCfg.NodeType and DT.MapNodeType[nodeCfg.NodeType]
  if not nodeTypeCfg or not nodeTypeCfg.TypeEffect then
    return
  end
  local eventList = gearSoundMap[nodeTypeCfg.TypeEffect]
  if eventList then
    for _, event in ipairs(eventList) do
      AudioManager.Instance:PostSoundEvent(event)
    end
  end
end

function WorldStageEventView:_PostOpenSound()
  local soundEvent = self._nodeType2PostSoundMap[self._gearData.type]
  if soundEvent then
    AudioManager.Instance:PostSoundEvent(soundEvent)
  end
end

function WorldStageEventView:_BindEyeBtn()
  local eyeRes = Btn_Block_WindowResource(self.ui.Btn_Block_Window)
  self._eyeOpenIcon = eyeRes.Image_Open
  self._eyeCloseIcon = eyeRes.Image_Close
  self._eyeOpenIcon:SetActive(true)
  self._eyeCloseIcon:SetActive(false)
  self._visible = true
end

function WorldStageEventView:_ToggleVisible()
  self._visible = not self._visible
  self:_RefreshEyeVisible()
end

function WorldStageEventView:_RefreshEyeVisible()
  self._eyeOpenIcon:SetActive(self._visible)
  self._eyeCloseIcon:SetActive(not self._visible)
  local Vector3 = CS.UnityEngine.Vector3
  if self._visible then
    self.ui.UI_Common_Popup_Tips_L.transform.localPosition = Vector3(0, 0, 0)
  else
    self.ui.UI_Common_Popup_Tips_L.transform.localPosition = Vector3(0, 10000, 0)
  end
end

function WorldStageEventView:_ResolveEventOptionCfgName(cfgName, cfgId)
  if not cfgName or not cfgId then
    return cfgName, cfgId
  end
  local tbl = DT[cfgName]
  local cfg = tbl and tbl[cfgId]
  if cfg then
    return cfgName, cfgId
  end
  for _, name in ipairs(OptionCfgFallbackList) do
    if name ~= cfgName then
      local fallbackCfg = DT[name] and DT[name][cfgId]
      if fallbackCfg then
        Logger.Warn("WorldStageEventView.ResolveEventOptionCfgName fix cfgName %s -> %s, id=%s, eventId=%s", cfgName, name, tostring(cfgId), tostring(self._eventId))
        return name, cfgId
      end
    end
  end
  return cfgName, cfgId
end

return WorldStageEventView
