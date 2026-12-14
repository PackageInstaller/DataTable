local TypeUIGrabPassRawImage = typeof(CS.UIGrabPassRawImage)
local Animator = CS.UnityEngine.Animator
local UIAnimationController = CS.Z1Client.UIAnimationController
local MAXREWARDNUM = 4
local WorldStageBattleRewardView, Super = NewClass("WorldStageBattleRewardView", BaseView)
WorldStageBattleRewardView.uiResCls = UI_Dbgcopy_Panel_Select_ExtraResource

function WorldStageBattleRewardView:ctor(isShowCardReward, showData, callback, reqFunc)
  Super.ctor(self)
  
  local function reqFunction(param, returnFunc)
    EventMgr.Instance.OpenReqMask:Dispatch()
    ProtoManager.Instance:ReqServer("WorldRequest", "OnGearGainBattlePrize", function(data)
      if returnFunc then
        returnFunc(data)
      end
    end, function()
      Logger.Warn("领奖失败，直接关闭界面，防止卡住")
      if self.callback then
        self.callback()
      end
      Super.Close(self)
    end, param)
  end
  
  self.showData = showData
  self.isShowCardReward = isShowCardReward
  self.callback = callback
  self.reqFunc = reqFunc or reqFunction
  self.selectObjs = {}
  self.creationAnimMap = {
    [1] = {"L", "Left"},
    [2] = {"M", "Middle"},
    [3] = {"R", "Right"}
  }
  self:InitData()
end

function WorldStageBattleRewardView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self.OnBtnCancel))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.OnBtnMask))
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self.Close))
  self:BindEvent(EventMgr.Instance.MapEnterFinished, System.fn(self, self.OnMapEnterFinished))
  self:BindEvent(EventMgr.Instance.GmCommandPre, System.fn(self, self.OnGmCommandPre))
end

function WorldStageBattleRewardView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.uiNode:SetActive(true)
  self.uiAniController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  local MAX_RELIC_NUM = DT.GetConstant("RelicMaximumNumber")
  local maxLit = CopyAwakerDataUtils.GetAwakerAttrs(0, "relic_num_limit")
  if MAX_RELIC_NUM < maxLit then
    self.uiAniController:PlayState("UI_Dbgcopy_Panel_Select_Extra_Title")
  end
  self:SetText(self.ui.Text_Desc, self.textDesc)
  local showCancel = self.showData.giveUpEnchantArg ~= nil
  self:SetActive(self.ui.Btn_Cancel, showCancel)
  local bonusText = string.format("%s +%s", LT.Textf("ExploreStressMaxReduceMaxHP", ""), self.showData.giveUpEnchantArg or 0)
  self:SetText(self.ui.Text_Bonus, bonusText)
  self.ui.Group_Card:SetActive(self.isShowCardReward and 0 ~= #self.cardGroup)
  FrameWaiter.OnNextFrame(function()
    if self.ui then
      local layoutGroup = self.ui.Group_Card:GetComponent(typeof(CS.UnityEngine.UI.HorizontalLayoutGroup))
      if layoutGroup then
        layoutGroup.enabled = false
      end
    end
  end)
  self.ui.Group_Get_Creation_Anim:SetActive(not self.isShowCardReward and 0 ~= #self.creationGroup)
  if self.isShowCardReward then
    self:_InitCardReward()
  else
    self:_InitCreationReward()
  end
  self.btnState = CommonDefine.BtnType.Unclickable
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, self.btnState)
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, self.btnText)
  self.animator = self.ui.Group_Get_Creation_Anim:GetComponent(typeof(Animator))
  self:RegistAnimCallback()
  if self.animator then
    self.animator.enabled = true
  end
  self:SetActive(self.ui.UI_Common_Btn_Vibes, false)
  FrameWaiter.OnNextFrame(function()
    if not ClientDataUtils.GetClientSubData(cd.ClientSubKey.EventRunePanel) then
      ClientDataUtils.SetClientSubData(cd.ClientSubKey.EventRunePanel, 1)
      UIManager.Instance:Reopen(Urls.TutorialSimpleView, 17806)
    end
  end, 10)
end

function WorldStageBattleRewardView:OnExitView()
  Super.OnExitView(self)
end

function WorldStageBattleRewardView:_InitCardReward()
  local enchantCount = 0
  for idx = 1, MAXREWARDNUM do
    local enchantInfo = self.cardGroup[idx]
    local cardUid = enchantInfo and enchantInfo.cardUid or 0
    self.ui["Card_" .. idx]:SetActive(0 ~= cardUid)
    if 0 ~= cardUid then
      enchantCount = enchantCount + 1
      self.selectObjs[idx] = self:AddViewComponent(self.ui["Card_" .. idx], CompWorldStageCardSelectItem, enchantInfo, System.fn(self, self.RuneClickCb))
    end
  end
  if 0 == enchantCount then
    self.reqFunc({})
    self.ui.uiNode:SetActive(false)
    local noEnchatCardId = 10612
    Alert.Show(noEnchatCardId)
    Super.Close(self)
    return
  end
end

function WorldStageBattleRewardView:_InitCreationReward()
  for idx = 1, MAXREWARDNUM do
    local creationGo = self.ui["Creation_" .. idx]
    if creationGo then
      creationGo:SetActive(self.creationGroup[idx] ~= nil)
      if self.creationGroup[idx] then
        local creation = self.creationGroup[idx]
        self:SetImage(self.ui["Image_Creation_Icon_" .. self.creationAnimMap[idx][1]], DT.RelicConfig[creation.tid].SmallIcon)
        self.selectObjs[idx] = self:AddViewComponent(creationGo, CompWorldStageBigRelicItem, creation, System.fn(self, self.CreationClickCb))
      end
    end
  end
end

function WorldStageBattleRewardView:OnMapEnterFinished()
  if self.ui.GlassMask then
    local grabPassRawImage = self.ui.GlassMask:GetComponentInChildren(TypeUIGrabPassRawImage)
    if grabPassRawImage then
      grabPassRawImage.enabled = false
      grabPassRawImage.enabled = true
    end
  end
end

function WorldStageBattleRewardView:InitData()
  self.textDesc = ""
  self.cardGroup = {}
  self.creationGroup = {}
  self.btnText = self.isShowCardReward and LT.Text("EnchantmentAwardButton") or LT.Text("RelicAwardButton")
  if self.showData then
    local retData = self.showData
    if retData.type == "relic" then
      self.creationGroup = self:GetCreationGroup(retData.items)
    elseif retData.type == "enchant" then
      self.cardGroup = self:GetCardGroup(retData.items)
    end
  end
  self.textDesc = self.isShowCardReward and (0 == #self.cardGroup and LT.Text("EnchantmentAwardFull") or LT.Text("EnchantmentAwardTitle")) or LT.Text("RelicAwardTitle")
end

function WorldStageBattleRewardView:OnBtnMask()
  for _, cardItem in pairs(self.selectObjs) do
    cardItem:SetKeyWordVisible(false)
  end
end

function WorldStageBattleRewardView:OnBtnCancel()
  self.reqFunc({}, function()
    Super.Close(self)
  end)
end

function WorldStageBattleRewardView:ReqCardReward(curSelectIdx)
  local data = self.cardGroup[curSelectIdx]
  local curRuneTid = data.runeTid
  local uid = data.uid
  local param = {
    [1] = {
      itemType = "enchant",
      tid = curRuneTid,
      uid = uid
    }
  }
  self:SetButtonInteractable(self.ui.UI_Common_Item_Btn_2, false, 2)
  self.reqFunc(param, function()
    local curCardUid = self.cardGroup[curSelectIdx].cardUid
    local cardData = CardDataUtils.GetCardInfo(curCardUid)
    if not cardData then
      self:OnClose()
      return
    end
    local upgradeRune
    if cardData.runes[1] ~= curRuneTid then
      upgradeRune = cardData.runes[1]
      cardData.runes[1] = curRuneTid
    end
    if upgradeRune then
      self:BindTimer(0.3, 1, nil, function()
        cardData.runes[1] = upgradeRune
        local panelData = {
          cardUid = curCardUid,
          cardTid = cardData.configId,
          cardLevel = cardData.level
        }
        local cardFeatureInfoPanel = UIManager.Instance:Reopen(Urls.CardFeatureInfoPanel, panelData)
        cardFeatureInfoPanel:ShowEffect()
        self.PostSound(upgradeRune, curRuneTid)
        self:OnClose()
      end)
    else
      self:BindTimer(0.2, 1, function()
        self.PostSound(upgradeRune, curRuneTid)
        self:OnClose()
      end)
    end
  end)
end

function WorldStageBattleRewardView:ReqRelicReward(curSelectIdx)
  local param = {
    [1] = {
      itemType = "relic",
      tid = self.creationGroup[curSelectIdx].tid
    }
  }
  self.reqFunc(param, function()
    local str = self.creationAnimMap[curSelectIdx][2]
    local hash = Animator.StringToHash(str)
    if self.animator then
      self.animator:SetTrigger(hash)
    end
  end)
end

function WorldStageBattleRewardView:Close()
  if 0 == #self.selectObjs then
    local param = {}
    self.reqFunc(param)
    if self.callback then
      self.callback()
    end
    Super.Close(self)
    return
  end
  local curSelectIdx
  for idx, item in pairs(self.selectObjs) do
    if item:GetIsShow() == true then
      curSelectIdx = idx
    end
  end
  if nil == curSelectIdx then
    local showText = self.isShowCardReward and LT.Text("EnchantmentAwardUncheck") or LT.Text("RelicAwardUncheck")
    UIManager.Instance:Show(Urls.PopMsgPanel, showText)
  else
    EventMgr.Instance.OpenReqMask:Dispatch()
    for idx = 1, MAXREWARDNUM do
      if self.selectObjs[idx] then
        self.selectObjs[idx]:EnableBtnClick(false)
      end
    end
    if self.isShowCardReward then
      self:ReqCardReward(curSelectIdx)
    else
      self:ReqRelicReward(curSelectIdx)
    end
  end
end

function WorldStageBattleRewardView:RuneClickCb(item)
  self:ResetSelectImage()
  item:EnableSelectShow(true)
  self.btnState = CommonDefine.BtnType.High
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, self.btnState)
  AudioManager.Instance:PostSoundEvent("EXPLORE_SELECTCARD_POP")
end

function WorldStageBattleRewardView:CreationClickCb(item)
  self:ResetSelectImage()
  item:EnableSelectShow(true)
  self.btnState = CommonDefine.BtnType.High
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, self.btnState)
  AudioManager.Instance:PostSoundEvent("EXPLORE_SELECTPROPS_POP")
end

function WorldStageBattleRewardView:ResetSelectImage()
  for _, item in pairs(self.selectObjs) do
    item:EnableSelectShow(false)
  end
end

function WorldStageBattleRewardView:GetCardGroup(runeList)
  local returnList = {}
  for _, runeItem in pairs(runeList) do
    table.insert(returnList, {
      runeTid = runeItem.tid,
      cardUid = runeItem.cardUid,
      uid = runeItem.index,
      cardTid = runeItem.cardTid
    })
  end
  return returnList
end

function WorldStageBattleRewardView:GetCreationGroup(creationList)
  local returnList = {}
  for _, creationItem in pairs(creationList) do
    table.insert(returnList, {
      tid = creationItem.tid
    })
  end
  return returnList
end

function WorldStageBattleRewardView:RegistAnimCallback()
  if not self.animator then
    return
  end
  local behaviors = self.animator:GetAnimatorStateBehaviors()
  local size = behaviors.Length
  for i = 0, size - 1 do
    behaviors[i]:onStateEnd("+", function(_)
      if self.callback then
        self.callback()
      end
      Super.Close(self)
    end)
  end
end

function WorldStageBattleRewardView.PostSound(upgradeRune, curRuneTid)
  if upgradeRune then
    AudioManager.Instance:PostSoundEvent("CARD_ENCHANT_LUCKY")
  end
end

function WorldStageBattleRewardView:OnClose()
  if self.callback then
    local callback = self.callback
    self.callback = nil
    callback()
  end
  Super.Close(self)
end

function WorldStageBattleRewardView:OnGmCommandPre(gmEvt)
  local cmd = gmEvt and gmEvt.cmd
  if not cmd or not GmManager.JumpNodeGmCmds[cmd] then
    return
  end
  local firstIdx
  for idx = 1, MAXREWARDNUM do
    if self.selectObjs[idx] then
      firstIdx = idx
      break
    end
  end
  local param = {}
  if firstIdx then
    if self.isShowCardReward then
      local data = self.cardGroup[firstIdx]
      self:RuneClickCb(self.selectObjs[firstIdx])
      if data then
        param[1] = {
          itemType = "enchant",
          tid = data.runeTid,
          uid = data.uid
        }
      end
    else
      self:CreationClickCb(self.selectObjs[firstIdx])
      local creation = self.creationGroup[firstIdx]
      if creation then
        param[1] = {
          itemType = "relic",
          tid = creation.tid
        }
      end
    end
  end
  local showData = self.showData or {}
  local cmdUid = showData.cmdUid
  if cmdUid then
    local uids = {}
    if param[1] then
      local enchantToUid = showData.enchantToUid
      table.insert(uids, enchantToUid and enchantToUid[param[1].uid] or param[1].uid)
    end
    ProtoManager.Instance:ReqServer("WorldRequest", "OnCmdChooseTarget", nil, nil, cmdUid, uids)
    local stageComp = WorldStageManager.Instance and WorldStageManager.Instance:GetCurStageComp()
    if stageComp and stageComp.cmdDataComp then
      stageComp.cmdDataComp:SetBusy(false)
    end
  else
    ProtoManager.Instance:ReqServer("WorldRequest", "OnGearGainBattlePrize", nil, nil, param)
  end
  self.callback = nil
  Super.Close(self)
end

return WorldStageBattleRewardView
