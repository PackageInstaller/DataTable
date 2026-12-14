local Animator = CS.UnityEngine.Animator
local UIAnimationController = CS.Z1Client.UIAnimationController
local WorldStageBattleSettleTip, Super = NewClass("WorldStageBattleSettleTip", BaseView)
WorldStageBattleSettleTip.uiResCls = UI_Battle_Popup_SettleResource

function WorldStageBattleSettleTip:ctor(battleFinishData, battleResult, moneyNum, callback, extraParam)
  Super.ctor(self)
  self.battleFinishData = battleFinishData
  self.battleResult = battleResult
  self.moneyNum = moneyNum
  self.callback = callback
  self.extraParam = extraParam or {}
  if bg.battleScene then
    AudioManager.Instance:PostSoundEvent(self.extraParam.soundEventName or "FIGHT_WIN_MUSIC")
  else
    AudioManager.Instance:PostSoundEvent("Play_SFX_POP_WIN_Fast")
  end
end

function WorldStageBattleSettleTip:OnEnterView()
  Super.OnEnterView(self)
  local isWin = 1 == self.battleResult
  self:SetActive(self.ui.Group_Defeat, not isWin)
  self:SetActive(self.ui.Group_Victory, isWin)
  if isWin and self.battleFinishData then
    local moneyNum = self.moneyNum or 0
    if self.battleFinishData.battleTid then
      moneyNum = self:GetCoinRewardNum(self.battleFinishData.battleTid)
    end
    if moneyNum and moneyNum > 0 then
      self:SetText(self.ui.Text_Coin_1, LT.Textf("UniversalSettlementPhiloStone", moneyNum))
      self:SetImage(self.ui.Image_Coin_1, DT.GetOriginalConstant("PhiloStone")[2])
      self:SetActive(self.ui.Image_Coin_1, true)
      self:SetActive(self.ui.Text_Huode, true)
      self:SetActive(self.ui.Image_Coin_Bg, true)
    else
      self:SetActive(self.ui.Image_Coin_1, false)
      self:SetActive(self.ui.Text_Coin_1, false)
      self:SetActive(self.ui.Image_Coin_Bg, false)
      self:SetActive(self.ui.Text_Huode, false)
    end
    if self.battleFinishData.itemList and #self.battleFinishData.itemList > 0 then
      local talentItem = self.battleFinishData.itemList[1]
      local talentCoinId = talentItem.tid
      local textCoin_2 = talentItem.num .. ItemDataUtils.GetName(talentCoinId)
      self:SetText(self.ui.Text_Coin_2, textCoin_2)
      self:SetImage(self.ui.Image_Coin_2, ItemDataUtils.GetSmallIcon(talentCoinId))
      self:SetActive(self.ui.Text_Huode, true)
    else
      self:SetActive(self.ui.Text_Coin_2, false)
      self:SetActive(self.ui.Image_Coin_2, false)
    end
    self:SetText(self.ui.Text_Huode, LT.Text("VictoryAward"))
  else
    self:SetActive(self.ui.Text_Coin_1, false)
    self:SetActive(self.ui.Text_Coin_2, false)
    self:SetActive(self.ui.Image_Coin_1, false)
    self:SetActive(self.ui.Image_Coin_2, false)
    self:SetActive(self.ui.Text_Huode, false)
    self:SetActive(self.ui.Image_Coin_Bg, false)
  end
  self.animator = self.ui.uiNode:GetComponent(typeof(Animator))
  self.animator.enabled = true
  UIManager.Instance:CloseByUrl(Urls.CopiesAwakerInfoPanelNew)
  local uiAnimCtr = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  local str = isWin and "BattleVictory" or "BattleDefeat"
  if "BattleVictory" == str then
    uiAnimCtr:PlayState("UA_BattleClear_Victory", function()
      self:Close()
    end)
  else
    self:Close()
  end
end

function WorldStageBattleSettleTip:Close()
  local callback = self.callback
  self.callback = nil
  Super.Close(self)
  if callback then
    callback()
  end
end

function WorldStageBattleSettleTip:GetCoinRewardNum(battleTid)
  if bg.battleData and bg.battleData.blackCoin then
    return bg.battleData.blackCoin
  end
  return CopyDataUtils.GetCoinRewardNum(battleTid)
end

return WorldStageBattleSettleTip
