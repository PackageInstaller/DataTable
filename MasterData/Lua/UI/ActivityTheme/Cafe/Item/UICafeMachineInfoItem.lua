UICafeMachineInfoItem = class("UICafeMachineInfoItem", UIBaseCtrl)

function UICafeMachineInfoItem:ctor()
end

function UICafeMachineInfoItem:InitCtrl(root, data)
  local instObj = instantiate(UIUtils.GetGizmosPrefab("ActivityCafe/Btn_ActivityCafeMachineInfoItem.prefab", self))
  self.ui = {}
  self:LuaUIBindTable(instObj, self.ui)
  UIUtils.AddListItem(instObj.gameObject, root)
  self:SetRoot(instObj.transform)
  setactive(self.mUIRoot.gameObject, false)
  self.data = data
  self.activityConfigData = data.activityConfigData
  self.machineData = TableData.listActivitySimArticleDatas:GetDataById(data.id)
  self.camera = data.camera
  self.scene = data.scene
  self.uiCamera = UISystem.UICamera
  self.parentRect = self.mUIRoot.parent:GetComponent(typeof(CS.UnityEngine.RectTransform))
  setactive(self.ui.mTrans_Complete, false)
  self.module_id = LuaUtils.EnumToInt(SubmoduleType.ActivitySimCafe)
  self.activity_id = NetCmdActivitySimData.offcialConfigId
  self.config_id = NetCmdActivityDarkZone:GetCurrActivityID(SubmoduleType.ActivitySimCafe, self.activity_id)
  self.ui.mText_Complete.text = TableData.GetActivityHint(23003002, self.activity_id, 2, self.module_id, self.config_id)
  setactive(self.ui.mTrans_Warning, false)
  UIUtils.GetButtonListener(self.ui.mBtn_Self.gameObject).onClick = function()
    if NetCmdActivitySimData.SimConfigData and NetCmdActivitySimData:IsIdleStart() then
      UIManager.OpenUIByParam(CS.GF2.UI.enumUIPanel.UICafeTabletPanel, LuaUtils.GetCafePanelTabParam(CS.GF2.Data.CafeTabTableData.EMode.Open, 5, self.activityConfigData.Id))
    end
  end
  self:UpdateInfo()
end

function UICafeMachineInfoItem:UpdateInfo()
  setactive(self.ui.mText_Name, false)
end

function UICafeMachineInfoItem:UpdatePos(isAddClick)
  local simHelper = self:GetSimHelper()
  if simHelper == nil then
    return
  end
  local model = simHelper.ModelManager:GetActivityArticleModelByConfigId(self.data.id)
  if model ~= nil then
    if isAddClick then
      model:AddClickCallback(function()
        if NetCmdActivitySimData.SimConfigData and NetCmdActivitySimData:IsIdleStart() then
          UIManager.OpenUIByParam(CS.GF2.UI.enumUIPanel.UICafeTabletPanel, LuaUtils.GetCafePanelTabParam(CS.GF2.Data.CafeTabTableData.EMode.Open, 5, self.activityConfigData.Id))
        end
      end)
    end
    if self.camera ~= nil then
      local topPos = self.camera:WorldToScreenPoint(model:GetTopPos())
      self.mUIRoot.localPosition = self.scene:GetModelLocalposition(topPos, self.parentRect, self.uiCamera)
      if isAddClick then
        setactive(self.mUIRoot.gameObject, true)
      end
    end
  end
end

function UICafeMachineInfoItem:UpdateProduceTime()
  self:UpdateState()
end

function UICafeMachineInfoItem:UpdateState()
  local machineData = NetCmdActivitySimData:GetMachineDataById(self.data.id)
  local isHaveProduct = NetCmdActivitySimData:CheckIsHaveRecipeProduce()
  local simHelper = self:GetSimHelper()
  if simHelper == nil then
    return
  end
  local model = simHelper.ModelManager:GetActivityArticleModelByConfigId(self.data.id)
  if NetCmdActivitySimData:IsIdleStart() then
    local state = NetCmdActivityDarkZone:GetCurrActivityState(self.activityConfigData.Id)
    if state == ActivitySimState.End then
      setactive(self.ui.mTrans_Warning, false)
      self:UpdateEffectState(model, false)
      model:ChangeWorkState(CS.Activities.ActivitySim.ActivitySimDefine.ArticleWorkState.None)
    else
      setactive(self.ui.mTrans_Warning, not isHaveProduct)
      self:UpdateEffectState(model, isHaveProduct)
      if not isHaveProduct then
        model:ChangeWorkState(CS.Activities.ActivitySim.ActivitySimDefine.ArticleWorkState.Rest)
      else
        model:ChangeWorkState(CS.Activities.ActivitySim.ActivitySimDefine.ArticleWorkState.Work)
      end
    end
  else
    setactive(self.ui.mTrans_Warning, false)
    self:UpdateEffectState(model, true)
    model:ChangeWorkState(CS.Activities.ActivitySim.ActivitySimDefine.ArticleWorkState.None)
  end
end

function UICafeMachineInfoItem:SetMachineInfoAudio(isEnable)
end

function UICafeMachineInfoItem:UpdateEffectState(go, isActive)
  if go == nil then
    return
  end
  if self.data.id == 997 then
    local transEffect = go.transform:Find("activity_cafe_idle_C/effect")
    if transEffect ~= nil then
      setactive(transEffect, isActive)
    end
  elseif self.data.id == 998 then
    local transLoop = go.transform:Find("activity_cafe_idle_B/sfxLOOP")
    local transStart = go.transform:Find("activity_cafe_idle_B/guodu")
    if transLoop ~= nil then
      if isActive then
        if self.timer ~= nil then
          self.timer:Stop()
          self.timer = nil
        end
        self.timer = TimerSys:DelayCall(0.35, function()
          setactive(transLoop, true)
        end)
      else
        setactive(transLoop, false)
      end
    end
    if transStart ~= nil then
      setactive(transStart, isActive)
    end
  elseif self.data.id == 999 then
    local transLoop = go.transform:Find("activity_cafe_idle_A/sfxLOOP")
    local transStart = go.transform:Find("activity_cafe_idle_A/guodu")
    if transLoop ~= nil then
      if isActive then
        if self.timer ~= nil then
          self.timer:Stop()
          self.timer = nil
        end
        self.timer = TimerSys:DelayCall(0.35, function()
          setactive(transLoop, true)
        end)
      else
        setactive(transLoop, false)
      end
    end
    if transStart ~= nil then
      setactive(transStart, isActive)
    end
  end
end

function UICafeMachineInfoItem:ShowCompleteAnim()
  setactive(self.ui.mTrans_Complete, false)
end

function UICafeMachineInfoItem:OnRelease()
  if self.timer ~= nil then
    self.timer:Stop()
    self.timer = nil
  end
  setactive(self.ui.mTrans_Complete, false)
  gfdestroy(self.mUIRoot)
  self.ui = nil
end

function UICafeMachineInfoItem:GetSimHelper()
  return CS.Activities.ActivitySim.ActivitySimHelper.Instance
end
