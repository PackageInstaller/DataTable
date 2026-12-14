local UIAnimationController = CS.Z1Client.UIAnimationController
local SummonSkinResultNextView, Super = NewClass("SummonSkinResultNextView", BaseView)
SummonSkinResultNextView.uiResCls = UI_Summon_Result_PanelResource

function SummonSkinResultNextView:ctor(itemTid, closeCallback, transData)
  Super.ctor(self)
  self._itemTid = itemTid
  self._itemQuality = self:GetItemQuality(itemTid)
  self._closeCallback = closeCallback
  self._transData = transData
end

function SummonSkinResultNextView:OnBuildView()
end

function SummonSkinResultNextView:RegisterNotifications()
end

function SummonSkinResultNextView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Skip, System.fn(self, self.OnBtnSkip))
  self:_InitUIElements()
  self:PlayVideo()
end

function SummonSkinResultNextView:OnEnterView()
  Super.OnEnterView(self)
end

function SummonSkinResultNextView:OnExitView()
  if self._videoPlayer then
    self._videoPlayer:CloseMedia()
    self._videoPlayer:Dispose()
    self._videoPlayer = nil
  end
  Super.OnExitView(self)
end

function SummonSkinResultNextView:GetItemQuality(itemTid)
  local itemCfg = ItemDataUtils.GetItemConfig(itemTid)
  return itemCfg and itemCfg.Quality or cd.CommonQuality.Purple
end

function SummonSkinResultNextView:PlayVideo()
  local gameVideoPlayer = GameVideoPlayer(self.ui.Summon_Front_R, self.ui.Summon_Front_R_Bak)
  self._videoPlayer = gameVideoPlayer
  if ApplicationUtils.IsIOS() then
    gameVideoPlayer.forceUnityPlayer = true
  end
  
  function gameVideoPlayer.preparedCallback()
    self:SetSkinLogo()
    gameVideoPlayer:Play()
  end
  
  gameVideoPlayer.finishedCallback = System.fn(self, self.ClosePanel)
  if not cd.SummonItemQualityVideo[self._itemQuality] then
    self:ClosePanel()
    return
  end
  gameVideoPlayer:SetLooping(false)
  gameVideoPlayer:OpenMedia(cd.SummonItemQualityVideo[self._itemQuality])
end

function SummonSkinResultNextView:ClosePanel()
  if self._skinRewardHandled then
    return
  end
  self._skinRewardHandled = true
  self:ShowSkinReward()
  if self._closeCallback then
    self._closeCallback()
  end
  self:Close()
end

function SummonSkinResultNextView:OnBtnSkip()
  self:ClosePanel()
end

function SummonSkinResultNextView:ShowSkinReward()
  local itemCfg = ItemDataUtils.GetItemConfig(self._itemTid)
  if itemCfg.Type == cd.ItemType.SkinItem and self._transData then
    local animData = {skipBeginAnim = false}
    local needEnqueue = true
    local gainShowList = SummonDataUtils.GetSummonGainShowList()
    for _, info in ipairs(gainShowList) do
      if info.type == CommonDefine.SummonItemType.Skin and info.configId == self._itemTid then
        needEnqueue = false
        break
      end
    end
    if needEnqueue then
      SummonDataUtils.ShowGainItems({
        reason = "",
        skinTid = self._itemTid,
        transData = self._transData
      })
    end
    UIManager.Instance:Reopen(Urls.SummonNewItemPanel, nil, nil, nil, animData, function()
    end)
  end
end

function SummonSkinResultNextView:SetSkinLogo()
  local logoGameObj = self.ui.Logo_SR
  if self._itemQuality == cd.CommonQuality.Orange then
    AudioManager.Instance:PostSoundEvent("Play_Anim_Awaking_Unveil_Level_SSR")
    logoGameObj = self.ui.Logo_SSR
  elseif self._itemQuality == cd.CommonQuality.Purple then
    AudioManager.Instance:PostSoundEvent("Play_Anim_Awaking_Unveil_Level_SR")
    logoGameObj = self.ui.Logo_SR
  else
    AudioManager.Instance:PostSoundEvent("Play_Anim_Awaking_Unveil_Level_R")
    logoGameObj = self.ui.Logo_R
  end
  logoGameObj:SetActive(true)
  local itemCfg = DT.Item[self._itemTid]
  if itemCfg and itemCfg.Type == cd.ItemType.SkinItem then
    local skinUI = UI_Summon_Popup_Show_SSRLogoResource(logoGameObj)
    local skinIconCfg = cd.SummonSkinIcon[self._itemQuality] or {}
    local normalIcon = skinIconCfg.Normal
    self:SetImage(skinUI.Popup_Show_Logo01, normalIcon)
    local glowIcon = skinIconCfg.Glow
    if glowIcon then
      self:SetImage(skinUI.glow, glowIcon)
    end
  elseif itemCfg then
    local normalIcon = ""
    local glowIcon = ""
    if itemCfg.Type == cd.ItemType.Weapon then
      normalIcon = cd.SummonItemLogo[self._itemQuality].Normal
      glowIcon = cd.SummonItemLogo[self._itemQuality].Glow
    elseif itemCfg.Type == cd.ItemType.AwakerItem then
      local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._itemTid)
      local awakerCfg = DT.AwakerConfig[awakerTid]
      if awakerCfg then
        local schoolCfg = DT.SchoolConfig[awakerCfg.School]
        if schoolCfg then
          local schoolLogo
          if self._itemQuality == cd.CommonQuality.Orange then
            schoolLogo = cd.SummonSchoolLogo[schoolCfg.NameEn].Orange
          elseif self._itemQuality == cd.CommonQuality.Purple then
            schoolLogo = cd.SummonSchoolLogo[schoolCfg.NameEn].Purple
          end
          if schoolLogo then
            normalIcon = schoolLogo.Normal
            glowIcon = schoolLogo.Glow
          end
        end
      end
    end
    local logoRes
    if self._itemQuality == cd.CommonQuality.Orange then
      logoRes = UI_Summon_Popup_Show_SSRLogoResource(logoGameObj)
    elseif self._itemQuality == cd.CommonQuality.Purple then
      logoRes = UI_Summon_Popup_Show_SRLogoResource(logoGameObj)
    else
      logoRes = UI_Summon_Popup_Show_RLogoResource(logoGameObj)
    end
    self:SetImage(logoRes.Popup_Show_Logo01, normalIcon)
    if "" ~= glowIcon then
      self:SetImage(logoRes.glow, glowIcon)
    end
  end
  local animController = logoGameObj:GetComponent(typeof(UIAnimationController))
  local animationInfoList = animController.animationInfoList
  if 0 == animationInfoList.Count then
    return
  end
  local clipInfo = animationInfoList[0]
  animController:PlayState(clipInfo.clip.name, function()
  end, 1, false)
end

function SummonSkinResultNextView:_InitUIElements()
  self.ui.Mainbg:SetActive(false)
  self.ui.VideoMask_Black:SetActive(false)
  self.ui.VideoMask_Mainbg:SetActive(false)
  self.ui.WhiteScreen_R:SetActive(false)
  self.ui.WhiteScreen_SR:SetActive(false)
  self.ui.WhiteScreen_SSR:SetActive(false)
  self.ui.Logo_R:SetActive(false)
  self.ui.Logo_SR:SetActive(false)
  self.ui.Logo_SSR:SetActive(false)
  self.ui.Item_R:SetActive(false)
  self.ui.Item_SR:SetActive(false)
  self.ui.Item_SSR:SetActive(false)
  self.ui.Summon_R:SetActive(false)
  self.ui.Summon_R_Bak:SetActive(false)
  self.ui.Btn_Share:SetActive(false)
  self.ui.UI_Common_Btn_Back3:SetActive(false)
end

return SummonSkinResultNextView
