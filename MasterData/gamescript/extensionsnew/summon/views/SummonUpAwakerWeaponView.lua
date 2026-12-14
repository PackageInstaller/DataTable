local SummonUpAwakerWeaponView, Super = NewClass("SummonUpAwakerWeaponView", BaseView)
SummonUpAwakerWeaponView.uiResCls = UI_Summon_Popup_AwakerWeaponResource

function SummonUpAwakerWeaponView:ctor(summonPoolTid)
  Super.ctor(self)
  self._summonPoolTid = summonPoolTid
  self._summonPoolType = DT.Summon[summonPoolTid] and DT.Summon[summonPoolTid].Type
end

function SummonUpAwakerWeaponView:OnBuildView()
end

function SummonUpAwakerWeaponView:RegisterNotifications()
end

function SummonUpAwakerWeaponView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Button_ChooseAwaker, System.fn(self, self._OnClickChooseAwaker))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:BindEvent(EventMgr.Instance.OnSummonSelectAwakerUP, System.fn(self, self._OnSummonSelectAwakerUP))
end

function SummonUpAwakerWeaponView:OnEnterView()
  Super.OnEnterView(self)
  CameraManager:SetUICameraModel(true)
  self:_UpdateViewData()
  self:_RefreshView()
end

function SummonUpAwakerWeaponView:OnExitView()
  CameraManager:SetUICameraModel(false)
  Super.OnExitView(self)
end

function SummonUpAwakerWeaponView:_OnClickConfirm()
  SummonDataUtils.ReqChooseUpAwaker(self._summonPoolType, self._summonPoolTid, self._selectAwakerItemTid, System.fn(self, self.Close))
end

function SummonUpAwakerWeaponView:_OnClickChooseAwaker()
  local viewData = {
    poolTid = self._summonPoolTid,
    confirmFunc = System.fn(self, self._SetSelectAwakerItemTid),
    selectItemTid = SummonDataUtils.GetChooseUpSSRItemTid(self._summonPoolType, self._summonPoolTid)
  }
  UIManager.Instance:Reopen(Urls.SummonSelectAwakerPanel, viewData)
end

function SummonUpAwakerWeaponView:_OnSummonSelectAwakerUP()
  self:_UpdateViewData()
  self:_RefreshView()
end

function SummonUpAwakerWeaponView:_SetSelectAwakerItemTid(itemTid)
  self._selectAwakerItemTid = itemTid
  local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._selectAwakerItemTid)
  self._selectWeapon = AwakerCfgUtils.GetFirstRecommendWeapon(awakerTid)
  self:_RefreshView()
end

function SummonUpAwakerWeaponView:_UpdateViewData()
  self._selectAwakerItemTid = SummonDataUtils.GetChooseUpSSRItemTid(self._summonPoolType, self._summonPoolTid)
  if self._selectAwakerItemTid then
    local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._selectAwakerItemTid)
    self._selectWeapon = AwakerCfgUtils.GetFirstRecommendWeapon(awakerTid)
  end
end

function SummonUpAwakerWeaponView:_RefreshView()
  self:SetText(self.ui.Text_Desc, LT.Text("SummonSelectAwakePanelDesc"))
  self:_RefreshSelectAwaker()
  self:_RefreshSelectWeapon()
  self:_RefreshConfirmBtnState()
end

function SummonUpAwakerWeaponView:_RefreshSelectAwaker()
  self.ui.Btn_AwakerInfo:SetActive(self._selectAwakerItemTid ~= nil)
  self.ui.Group_AwakerEmpty:SetActive(not self._selectAwakerItemTid)
  if self._selectAwakerItemTid then
    local portraitAlign = CommonDefine.PortraitAlign.Center
    local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._selectAwakerItemTid)
    if not self._awakerPortraitComp then
      self._awakerPortraitComp = self:AddViewComponent(self.ui.AwakerCon, UICompAwakerPortrait, {
        awakerTid = awakerTid,
        isTestFace = false,
        portraitAlign = portraitAlign
      })
    else
      self._awakerPortraitComp:SetAwakerTid(awakerTid)
    end
    SummonUiUtils.RefreshAwakerJumpButtonInfo(self, self.ui.Btn_AwakerInfo, false, awakerTid)
  end
end

function SummonUpAwakerWeaponView:_RefreshSelectWeapon()
  self.ui.Btn_WeaponInfo:SetActive(self._selectWeapon ~= nil)
  self.ui.Group_WeaponEmpty:SetActive(not self._selectWeapon)
  if self._selectWeapon then
    local weaponSpIcon = ItemDataUtils.GetSpIcon(self._selectWeapon)
    self._weaponPrefab = self:AddViewComponentOnce(self.ui.WeaponCon, UICompAwakerWeaponPrefab, weaponSpIcon, 1)
    SummonUiUtils.RefreshWeaponJumpButtonInfo(self, self.ui.Btn_WeaponInfo, false, self._selectWeapon)
  end
end

function SummonUpAwakerWeaponView:_RefreshConfirmBtnState()
  self:AddButtonClickListener(self.ui.Btn_Confirm, function()
    if not self._selectAwakerItemTid then
      Alert.ShowStr(LT.Text("SummonSelectAwakerBtnUnClickTips"))
      return
    end
    local tipsTypeTid = 20169
    local tipsTypeCfg = DT.TipsType[tipsTypeTid]
    local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._selectAwakerItemTid)
    local awakerName = LT.Text(AwakerCfgUtils.GetCfgField("Name", awakerTid))
    local weaponName = LT.Text(ItemDataUtils.GetItemName(self._selectWeapon))
    local desc = LT.Textf(tipsTypeCfg.Desc, awakerName, weaponName)
    Alert.Show(tipsTypeTid, nil, System.fn(self, self._OnClickConfirm), nil, desc)
  end)
  if not self._selectAwakerItemTid then
    self:SetButtonState(self.ui.Btn_Confirm, CommonDefine.BtnType.Unclickable)
  else
    self:SetButtonState(self.ui.Btn_Confirm, CommonDefine.BtnType.High)
  end
end

return SummonUpAwakerWeaponView
