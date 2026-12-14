local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local T_ScrollRect = typeof(CS.UnityEngine.UI.ScrollRect)
local PanelMargin = 10
local CommonTipAwakerDetailView, Super = NewClass("CommonTipAwakerDetailView", BaseView)
CommonTipAwakerDetailView.uiResCls = "UI/UI_Common/UI_Common_Prefab/UI_Common_Tip_AwakerDetail.prefab"

function CommonTipAwakerDetailView:ctor(awakerTid, worldPos, offsetX, offsetY)
  Super.ctor(self)
  self._awakerTid = awakerTid
  self._worldPos = worldPos
  self._offsetX = offsetX or 0
  self._offsetY = offsetY or 0
end

function CommonTipAwakerDetailView:RegisterNotifications()
end

function CommonTipAwakerDetailView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Check, System.fn(self, self._ShowAwakerDetail))
  self:AddButtonClickListener(self.ui.Btn_Wake, System.fn(self, self._Click2Awake))
  self:AddUICustomInputlistener(self.ui.uiNode, function(hover)
    if not hover then
      self:Close()
    end
  end)
end

function CommonTipAwakerDetailView:OnEnterView()
  Super.OnEnterView(self)
  local awakerConfig = AwakerDataUtils.GetAwakerConfig(self._awakerTid)
  self:SetText(self.ui.Text_Name, LT.Text(awakerConfig.Name) or "")
  self:SetText(self.ui.Text_Position, LT.Text(DT.CommonID[awakerConfig.Type].Desc) or "")
  self:SetText(self.ui.Text_Describe, LT.Text(awakerConfig.Introduction) or "")
  StrUtils.SetPreferredHeight(self.ui.Text_Describe)
  self:SetImage(self.ui.Icon_Career, AwakerDataUtils.GetAwakerSchoolIcon(self._awakerTid))
  self:AddViewComponentOnce(self.ui.Container_Awaker_Half, UICompAwakerPortrait, {
    awakerTid = self._awakerTid,
    portraitAlign = CommonDefine.PortraitAlign.Center
  })
  self:_ResetDescribe()
  self:_RefreshBtnWake()
  self:_ApplyPanelPosition(self._worldPos)
end

function CommonTipAwakerDetailView:SetRendered(isRendering)
  Super.SetRendered(self, isRendering)
  if not isRendering or not self._panelPos then
    return
  end
  if not self.ui or IsNil(self.ui.uiNode) then
    return
  end
  self.ui.uiNode.transform.anchoredPosition = self._panelPos
end

function CommonTipAwakerDetailView:_ShowAwakerDetail()
  local awakerTid = self._awakerTid
  
  local function panelOpenFunc()
    local awakerBasePanelData = {}
    awakerBasePanelData.jumpPage = CommonDefine.AwakerPage.Detail
    awakerBasePanelData.specialAwakerList = {
      AwakerDataUtils.GetAwakerData(awakerTid)
    }
    UIManager.Instance:Reopen(Urls.AwakerBasePanel, awakerBasePanelData)
  end
  
  FuncJumpManager.JumpToFuncPanel(nil, panelOpenFunc)
end

function CommonTipAwakerDetailView:_RefreshBtnWake()
  self._wakePoolTid = SummonDataUtils.GetAwakerOpenSummonPool(self._awakerTid)
  self:SetActive(self.ui.Btn_Wake, self._wakePoolTid ~= nil)
end

function CommonTipAwakerDetailView:_Click2Awake()
  local poolTid = self._wakePoolTid
  if not poolTid then
    return
  end
  if SummonDataUtils.CheckPoolType(poolTid, CommonDefine.SummonPoolType.NormalAwaker) then
    SummonDataUtils.SetSelectCareer(poolTid)
    SummonDataUtils.ReqChooseCareer(poolTid)
  end
  SummonDataUtils.OpenSummonPanel(poolTid)
end

function CommonTipAwakerDetailView:_ResetDescribe()
  if not self._scrollViewDescribe then
    self._scrollViewDescribe = self.ui.ScrollView_Describe:GetComponentInParent(T_ScrollRect)
  end
  self._scrollViewDescribe.verticalNormalizedPosition = 1
end

function CommonTipAwakerDetailView:_ApplyPanelPosition(worldPos)
  if not worldPos then
    return
  end
  local rootRect = self.ui.uiNode:GetComponent(TYPEOF_RectTransform)
  local localPos = CS.Framework.UIUtilTool.ConvertUIWorldPosToLocalPos(worldPos, rootRect.parent, UIRootMgr.GetUICamera())
  local pos = CS.UnityEngine.Vector2(localPos.x + self._offsetX, localPos.y + self._offsetY)
  local tipSize = rootRect.sizeDelta
  local uiWidth, uiHeight = self:_GetSafeAreaSize()
  local overUpper = pos.y + tipSize.y + PanelMargin > uiHeight / 2
  local overLower = pos.y - PanelMargin - tipSize.y < -uiHeight / 2
  if overUpper and overLower then
    pos.y = uiHeight / 2 - tipSize.y / 2 - PanelMargin
  elseif overUpper then
    pos.y = pos.y - tipSize.y / 2 - PanelMargin
  else
    pos.y = pos.y + tipSize.y / 2 + PanelMargin
  end
  if pos.x + tipSize.x / 2 > uiWidth / 2 then
    pos.x = uiWidth / 2 - tipSize.x / 2 - PanelMargin
  elseif pos.x - tipSize.x / 2 < -uiWidth / 2 then
    pos.x = -uiWidth / 2 + tipSize.x / 2 + PanelMargin
  end
  self._panelPos = pos
  rootRect.anchoredPosition = pos
end

function CommonTipAwakerDetailView:_GetSafeAreaSize()
  local bgWidth = UIRootMgr.GetBGImageWidth()
  local bgHeight = UIRootMgr.GetBGImageHeight()
  local safeAreaGo = CS.UnityEngine.GameObject.Find("SafeArea")
  if safeAreaGo then
    local safeAreaRect = safeAreaGo:GetComponent(TYPEOF_RectTransform).rect
    local uiWidth = bgWidth < safeAreaRect.width and bgWidth or safeAreaRect.width
    local uiHeight = bgHeight < safeAreaRect.height and bgHeight or safeAreaRect.height
    return uiWidth, uiHeight
  end
  local uiSize = CS.UnityEngine.GameObject.Find("UIRoot"):GetComponent(TYPEOF_RectTransform).sizeDelta
  return uiSize.x, uiSize.y
end

return CommonTipAwakerDetailView
