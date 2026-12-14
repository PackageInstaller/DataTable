local BattleBackTrackUtils = {}

function BattleBackTrackUtils.IsOpen()
  return BattlePassDataUtils.IsCore()
end

function BattleBackTrackUtils.GetDailyFreeMaxTimes()
  return DT.GetOriginalConstant("BacktrackDailyFreeTimes", 5)
end

function BattleBackTrackUtils.GetDailyFreeRemainTimes()
  local battleRender = bg.battleRender
  return battleRender and battleRender.freeRewindLeftTimes or 0
end

function BattleBackTrackUtils.IsFeatureUnlock()
  local _, unlocked = PlayerDataUtils.IsFeatureUnlock(CommonDefine.FeatureId.BattlePass, PlayerDataUtils.GetFeatureMainTypeKey())
  return unlocked
end

function BattleBackTrackUtils.HasDailyFreeChance()
  return BattleBackTrackUtils.GetDailyFreeRemainTimes() > 0
end

function BattleBackTrackUtils.CanUse()
  return not BattleBackTrackUtils.IsFeatureUnlock() or BattleBackTrackUtils.IsOpen() or BattleBackTrackUtils.HasDailyFreeChance()
end

function BattleBackTrackUtils.GetCorePrivilegeLockTipText()
  return PlayerDataUtils.GetFeatureLogicUnlockTips(CommonDefine.FeatureId.BattlePass, PlayerDataUtils.GetFeatureMainTypeKey())
end

function BattleBackTrackUtils.TryShowCorePrivilegeLockedTip()
  local tipText = BattleBackTrackUtils.GetCorePrivilegeLockTipText()
  if tipText and "" ~= tipText then
    Alert.ShowStr(tipText)
    return true
  end
  return false
end

function BattleBackTrackUtils.JumpToPassportBuyCore()
  if BattleBackTrackUtils.IsFeatureUnlock() then
    BattlePassDataUtils.OpenBuyCore()
  else
    BattleBackTrackUtils.TryShowCorePrivilegeLockedTip()
  end
end

function BattleBackTrackUtils.ShowJumpToPassportTips()
  Alert.ShowStr(LT.Text("BacktrackJumptoPassportTips"), function()
  end, BattleBackTrackUtils.JumpToPassportBuyCore)
end

function BattleBackTrackUtils.BackToRound(round, forBattleRestart)
  if not forBattleRestart and not BattleBackTrackUtils.CanUse() then
    return
  end
  Logger.Info("[BattleBackTrack] BackToRound round=%s forBattleRestart=%s", round, tostring(forBattleRestart))
  EventMgr.Instance.ChooseRewindToBout:Dispatch(round, forBattleRestart)
  TimerManager.Instance:CreateTimer(0.1, 0, nil, function()
    if bg.battleScene then
      bg.battleScene:RestartBattle(nil, true)
    end
  end)
end

function BattleBackTrackUtils.RestartBattle()
  BattleBackTrackUtils.BackToRound(1, true)
end

function BattleBackTrackUtils.ShowFailTips(cancelCallback, confirmCallback, effectUid, reason)
  if not bg.battleRender then
    return
  end
  if bg.battleRender._showedFailTips then
    if cancelCallback then
      cancelCallback()
    end
    return
  end
  bg.battleRender._showedFailTips = true
  local loseTipId = reason == bc.ConfirmReason.BoutLimit and "PVEExceedMaxRoundsTips" or 20068
  Alert.Show(loseTipId, function()
    Logger.Info("[BattleBackTrack] ShowFailTips 离开/放弃 effectUid=%s", tostring(effectUid))
    if cancelCallback then
      cancelCallback()
    end
  end, function()
    Logger.Info("[BattleBackTrack] ShowFailTips 重新开始 effectUid=%s", tostring(effectUid))
    if confirmCallback then
      confirmCallback()
    elseif effectUid then
      bg.battleRender:OnReqRespawn(effectUid, false, true)
    else
      BattleBackTrackUtils.RestartBattle()
    end
  end)
end

function BattleBackTrackUtils.CheckShowBackTrackTutorial()
  if BattleBackTrackUtils.CanUse() and ClientDataUtils.GetClientSubData(cd.ClientSubKey.BattleTrackBackTutorial) == nil then
    ClientDataUtils.SetClientSubData(cd.ClientSubKey.BattleTrackBackTutorial, 1)
    UIManager.Instance:Reopen(Urls.TutorialSimpleView, 120371)
  end
end

function BattleBackTrackUtils.ShouldShowNewTag()
  return BattleBackTrackUtils.CanUse() and ClientDataUtils.GetClientSubData(cd.ClientSubKey.BattleTrackBackNewTag) == nil
end

function BattleBackTrackUtils.MarkNewTagClicked()
  if BattleBackTrackUtils.ShouldShowNewTag() then
    ClientDataUtils.SetClientSubData(cd.ClientSubKey.BattleTrackBackNewTag, 1)
  end
end

function BattleBackTrackUtils.GetCurBoutHasAction()
  if not bg.battleDataCenter then
    return nil
  end
  return bg.battleDataCenter:GetPlayerRoleProperty(bc.BattleProperty.rewind_bout_has_action)
end

function BattleBackTrackUtils.TryShowRewindCurBoutNoActionTips(round, confirmCb)
  if BattleBackTrackUtils.IsOpen() or not BattleBackTrackUtils.HasDailyFreeChance() then
    return false
  end
  if round <= 1 then
    return false
  end
  if not bg.battleDataCenter or round ~= bg.battleDataCenter:GetCurBout() then
    return false
  end
  if 0 ~= BattleBackTrackUtils.GetCurBoutHasAction() then
    return false
  end
  Alert.ShowStr(LT.Text("BacktrackNoActionTips"), function()
  end, confirmCb)
  return true
end

function BattleBackTrackUtils.OpenRebirthChargeView(viewData)
  viewData = viewData or {}
  if not MainShopDataUtils.IsInitData() then
    ProtoManager.Instance:ReqServer("GameRequest", "OnOpenShop", function(data)
      MainShopData.shopData = MainShopDataUtils.SortAllGoods(data)
      MainShopData.isInit = true
      RedPointDataUtils.UpdateShopRed()
      BattleBackTrackUtils.OpenRebirthChargeView(viewData)
    end, function(_)
      Logger.Error("[BattleBackTrackUtils] OpenRebirthChargeView req shop data failed")
      if viewData.cancelFunc then
        viewData.cancelFunc()
      end
    end)
    return
  end
  viewData.costItemTid = viewData.costItemTid or CommonDefine.CurrencyType.SummonGiftMoney
  viewData.rebirthItemId = DT.GetConstant("RevivalItemId")
  viewData.shopCfg = ShopCfgUtils.GetExchangeShopCfg(viewData.rebirthItemId) or {}
  local singlePrice = viewData.shopCfg.Price and viewData.shopCfg.Price[2] or 0
  viewData.needBuyCount = viewData.needBuyCount or 1
  viewData.costNum = singlePrice * viewData.needBuyCount
  viewData.shopItemData = MainShopDataUtils.GetShopDataByTid(viewData.shopCfg.ID)
  viewData.remainNum = MainShopDataUtils.GetGoodRemaining(viewData.shopItemData) or 0
  if viewData.remainNum < viewData.needBuyCount then
    if viewData.cancelFunc then
      viewData.cancelFunc()
    end
    return
  end
  local stageData = WorldStageManager.Instance:GetCurStageData()
  viewData.isAbyssChallenge = AbyssDataUtils.IsAbyssStageTid(stageData and stageData.stageId)
  UIManager.Instance:Reopen(Urls.RebirthChargeView, viewData)
end

return BattleBackTrackUtils
