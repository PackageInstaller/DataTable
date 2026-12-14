local UI_Story_Portrait_TestPanel, Super = System.NewClass("UI_Story_Portrait_TestPanel", UIBasePanel)
UI_Story_Portrait_TestPanel.uiResCls = UI_Story_Portrait_TestResource

function UI_Story_Portrait_TestPanel:ctor()
  Super.ctor(self)
  self.portraitNo = Vue.ref(nil)
  self.roleType = Vue.ref(nil)
  self.expression = Vue.ref(nil)
end

function UI_Story_Portrait_TestPanel:OnBind(binder)
  self.binder = binder
  local avgUI = UI_Story_Panel_MainResource(self.ui.UI_Story_Panel_Main)
  self.avgUI = avgUI
  avgUI.VideoPlayer1:SetActive(false)
  avgUI.VideoPlayer2:SetActive(false)
  avgUI.Group_Caption2:SetActive(false)
  local avgId = table.next(DT.AvgDialog)
  self.avgModel = self.binder:createModel(AvgDialogModel, avgId, 1)
  self.roleComp = AvgDialogRoleComp(avgUI, self.binder, self.avgModel)
  self.roleComp:Awake()
  binder:BindChildPanel(Urls.SimpleListView, self.ui.Simple_List_Panel, self:GetAvgNewPortraits(), function(data)
    self.portraitNo.value = data.resId
    self.expression.value = nil
    self:SetPortrait()
  end, true)
  binder:BindToImageSync(self.ui.Image_Awaker_Icon, System.fn(self, self.GetAvgEmoj))
  binder:BindButtonClick(self.ui.Image_Click, function()
    if not self.portraitNo.value then
      return
    end
    local faceMap = PortraitUtils.GetFaceMap(self.portraitNo.value)
    local faceList = table.keys(faceMap)
    if #faceList > 0 then
      self.expression.value = faceList[math.random(1, #faceList + 1)]
      self.avgModel:SetTestEmoj(self.expression.value)
      self:SetTalkRole()
    end
  end)
  binder:BindButtonClick(self.ui.Btn_Hide, function()
    self.ui.Simple_List_Panel:SetActive(not self.ui.Simple_List_Panel.activeSelf)
  end)
  binder:BindButtonClick(self.ui.Btn_Close, function()
    self:Close()
  end)
  binder:BindToText(self.ui.Text_EmojName, function()
    return self.expression.value
  end)
  binder:BindButtonClick(self.ui.Btn_Normal, System.bind(self.SetRoleType, self, CommonDefine.AvgRoleType.Normal))
  binder:BindButtonClick(self.ui.Btn_Vertical, System.bind(self.SetRoleType, self, CommonDefine.AvgRoleType.Vertical))
  binder:BindButtonClick(self.ui.Btn_Horizontal, System.bind(self.SetRoleType, self, CommonDefine.AvgRoleType.Horizontal))
end

function UI_Story_Portrait_TestPanel:SetRoleType(roleType)
  self.roleType.value = roleType
  self:SetPortrait()
end

function UI_Story_Portrait_TestPanel:SetPortrait()
  if not self.portraitNo.value then
    return
  end
  self.avgModel:SetTestRoleId(self.portraitNo.value, self.roleType.value, self.expression.value)
  self.roleComp:SetRoleList()
  self.roleComp:DoEnterDialog()
  self:SetTalkRole()
end

function UI_Story_Portrait_TestPanel:SetTalkRole()
  local portraitNo = self.portraitNo.value
  local talkRoleInfo = {
    roleId = portraitNo,
    headEmoj = nil,
    expression = self.expression.value,
    roleCfg = {
      ID = portraitNo,
      AwakerResource = portraitNo,
      RoleName = portraitNo,
      Tittle = ""
    }
  }
  self.binder:SetText(self.avgUI.Text_Name, self.avgModel:GetTalkerName(talkRoleInfo))
  self.binder:SetText(self.avgUI.Text_Name_Sec, self.avgModel:GetTalkerTitle(talkRoleInfo))
  self.binder:SetImage(self.avgUI.Image_Awaker_Icon, self.avgModel:GetTalkerIcon(talkRoleInfo))
  self.binder:SetImage(self.avgUI.Image_Exp_Face, self.avgModel:GetTalkerEmotion(talkRoleInfo))
  self.avgUI.Image_Exp_Face:SetActive(nil ~= self.avgModel:GetTalkerEmotion(talkRoleInfo))
end

function UI_Story_Portrait_TestPanel:GetAvgEmoj()
end

function UI_Story_Portrait_TestPanel:GetAvgNewPortraits()
  local list = {}
  local resMap = {}
  if not DT.PortraitCenter then
    return list
  end
  for k in pairs(DT.PortraitCenter) do
    local reskey = self:ParsePortraitResKey(k)
    if reskey and not resMap[reskey] then
      resMap[reskey] = true
      table.insert(list, {
        id = reskey,
        text = reskey,
        resId = reskey
      })
    end
  end
  table.sort(list, function(a, b)
    return a.resId < b.resId
  end)
  return list
end

function UI_Story_Portrait_TestPanel:ParsePortraitResKey(portraitCenterKey)
  if string.find(portraitCenterKey, "_Face_", 1, true) then
    return
  end
  local reskey = string.match(portraitCenterKey, "Portrait_Full_Awaker_([%w_]+)") or string.match(portraitCenterKey, "Portrait_Middle_Awaker_([%w_]+)")
  if reskey then
    return reskey
  end
  reskey = string.match(portraitCenterKey, "Portrait_Full_SpChar_([%w_]+)") or string.match(portraitCenterKey, "Portrait_Middle_SpChar_([%w_]+)")
  if reskey then
    return "SpChar_" .. reskey
  end
end

return UI_Story_Portrait_TestPanel
