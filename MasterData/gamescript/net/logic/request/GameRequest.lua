local table = _ENV.table
local GameRequest, Super = System.NewClass("GameRequest", ProtoBase)

function GameRequest:Startup()
  Super.Startup(self)
end

function GameRequest:Shutdown()
  Super.Shutdown(self)
end

function GameRequest:ClearData()
  Super.ClearData(self)
end

function GameRequest:OnShowTalentList(group)
  Logger.Proto("Talent.OnShowTalentList: copiesTid=%s", group)
  return NetworkMgr.Instance.Talent:OnShowTalentList(group)
end

function GameRequest:OnTalentList(group)
  Logger.Proto("Talent.OnTalentList: copiesTid=%s", group)
  return NetworkMgr.Instance.Talent:OnTalentList(group)
end

function GameRequest:OnUpgradeTalent(tid)
  Logger.Proto("Talent.OnUpgradeTalent: talentId=%s", tid)
  return NetworkMgr.Instance.Talent:OnUpgradeTalent(tid)
end

function GameRequest:OnTalentReset(group)
  Logger.Proto("Talent.Reset: talentId=%s", group)
  return NetworkMgr.Instance.Talent:Reset(group)
end

function GameRequest:TutorialOnOpen()
  Logger.Proto("Tutorial.TutorialOnOpen:")
  return NetworkMgr.Instance.Tutorial:OnOpen()
end

function GameRequest:TutorialOnFinishRead(tid)
  Logger.Proto("Tutorial.TutorialOnFinishRead: tid=%s", tid)
  return NetworkMgr.Instance.Tutorial:OnFinishRead(tid)
end

function GameRequest:TutorialOnFinishAllRead()
  Logger.Proto("Tutorial.TutorialOnFinishAllRead")
  return NetworkMgr.Instance.Tutorial:OnFinishAllRead()
end

function GameRequest:TutorialOnClickBoardGirl()
  Logger.Proto("Tutorial.TutorialOnClickBoardGirl")
  return NetworkMgr.Instance.Tutorial:OnClickBoardGirl()
end

function GameRequest:OnIncreaseLimitLevel(awakerTid)
  Logger.Proto("Awaker.OnIncreaseLimitLevel: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnIncreaseLimitLevel(awakerTid)
end

function GameRequest:OnLikeBreak(awakerTid)
  Logger.Proto("Awaker.OnLikeBreak: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnLikeBreak(awakerTid)
end

function GameRequest:OnReqAwakerList()
  Logger.Proto("Awaker.OnReqAwakerList:")
  return NetworkMgr.Instance.Awaker:GetClientProfile()
end

function GameRequest:OnReqAwakerDetailInfo(awakerTid)
  Logger.Proto("Awaker.OnReqAwakerDetailInfo: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker.GetClientRoleDetailProfile(awakerTid)
end

function GameRequest:OnAwakerLevelUpgrade(awakerTid, items)
  Logger.Proto("OnLevelUpgrade: awakerTid=%s, items=%s", awakerTid, items)
  return NetworkMgr.Instance.Awaker:OnLevelUpgrade(awakerTid, items)
end

function GameRequest:OnAwakerAdvance(awakerTid)
  Logger.Proto("OnLevelUpgrade: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnAdvanced(awakerTid)
end

function GameRequest:OnChooseSkill(awakerTid, skillTid)
  Logger.Proto("OnChooseSkill: awakerTid=%s, skillTid=%s", awakerTid, skillTid)
  return NetworkMgr.Instance.Awaker:OnChooseSkill(awakerTid, skillTid)
end

function GameRequest:OnSkillUpgrade(awakerTid, skillTid)
  Logger.Proto("OnSkillUpgrade: awakerTid=%s, skillTid=%s", awakerTid, skillTid)
  return NetworkMgr.Instance.Awaker:OnSkillUpgrade(awakerTid, skillTid)
end

function GameRequest:OnPotentiaUpgrade(awakerTid)
  Logger.Proto("OnPotentiaUpgrade: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnPotentiaUpgrade(awakerTid)
end

function GameRequest:OnCollection(tid, state)
  Logger.Proto("Awaker.OnCollection: awakerTid=%s card=", tid, state)
  return NetworkMgr.Instance.Awaker:OnCollection(tid, state)
end

function GameRequest:OnChangeSkin(awakerTid, skinTid)
  Logger.Proto("OnChangeSkin: awakerTid=%s, skinTid=%s", awakerTid, skinTid)
  return NetworkMgr.Instance.Awaker:OnChangeSkin(awakerTid, skinTid)
end

function GameRequest:OnOpenTurntable(turntableTid)
  Logger.Proto("OnOpenTurntable: turntableTid=%s", turntableTid)
  return NetworkMgr.Instance.Turntable:OnOpenTurntable(turntableTid)
end

function GameRequest:OnExchangeTurntableCost(turntableTid, num)
  Logger.Proto("OnExchangeTurntableCost: turntableTid=%s, num=%s", turntableTid, num)
  return NetworkMgr.Instance.Turntable:OnExchangeTurntableCost(turntableTid, num)
end

function GameRequest:OnTurntable(turntableTid)
  Logger.Proto("OnTurntable: turntableTid=%s", turntableTid)
  return NetworkMgr.Instance.Turntable:OnTurntable(turntableTid)
end

function GameRequest:OnFastPromotion(itemTid, awakerTid)
  Logger.Proto("GameRequest:OnFastPromotion itemTid:%s awakerTid:%s", itemTid, awakerTid)
  return NetworkMgr.Instance.Awaker:OnFastPromotion(itemTid, awakerTid)
end

function GameRequest:OnReadStory(awakerTid, storyList)
  Logger.Proto("GameRequest:OnReadStory awakerTid:%s", awakerTid, table.tostring(storyList))
  NetworkMgr.Instance.Awaker.OnReadStory(awakerTid, storyList)
end

function GameRequest:OnHearVoice(awakerTid, voiceList)
  Logger.Proto("GameRequest:OnHearVoice awakerTid:%s voiceList:%s", awakerTid, table.tostring(voiceList))
  NetworkMgr.Instance.Awaker.OnHearVoice(awakerTid, voiceList)
end

function GameRequest:ActiveAwakerBreakSkill(awakerTid, breakLevel)
  Logger.Proto("ActiveAwakerBreakSkill: awakerTid=%s, breakLevel=%s", awakerTid, breakLevel)
  return NetworkMgr.Instance.Awaker:ActiveAwakerBreakSkill(awakerTid, breakLevel)
end

function GameRequest:UpgradeTalent(awakerTid, talentTid, level)
  Logger.Proto("UpgradeTalent: awakerTid=%s, talentTid=%s, level=%s", awakerTid, talentTid, level)
  return NetworkMgr.Instance.Awaker:UpgradeTalent(awakerTid, talentTid, level)
end

function GameRequest:OnReqRestoreEnergyByItem(items)
  Logger.Proto("Player.OnReqRestoreEnergyByItem: items=%s", items)
  return NetworkMgr.Instance.Role:OnRestoreEnergyByItem(items)
end

function GameRequest:OnGetBattleStatistics()
  return NetworkMgr.Instance.Role:GetBattleStatistics()
end

function GameRequest:OnBuyEnergy(payCount)
  Logger.Proto("Player.OnBuyEnergy: payCount=%s", payCount)
  return NetworkMgr.Instance.Role:OnBuyEnergy(payCount)
end

function GameRequest:OnBuyTicket()
  return NetworkMgr.Instance.Role:OnBuyTicket()
end

function GameRequest:SetBoardAwaker(awakerTid)
  Logger.Proto("Player.OnSetBoardAwaker: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Role:SetBoardAwaker(awakerTid)
end

function GameRequest:OnSetState(state)
  Logger.Proto("GameRequest.OnSetState: %s", state)
  return NetworkMgr.Instance.Role:SetState(state)
end

function GameRequest:OnRoleOpen(state)
  Logger.Proto("GameRequest.OnRoleOpen: %s", state)
  return NetworkMgr.Instance.Role:OnOpen(state)
end

function GameRequest:OnChangePlayerGender(gender)
  Logger.Proto("GameRequest.ChangePlayerGender: %s", gender)
  return NetworkMgr.Instance.Role:ChangePlayerGender(gender)
end

function GameRequest:ChangeSetting(id, value)
  return NetworkMgr.Instance.Setting:ChangeSetting(id, value)
end

function GameRequest:Exchange(changeNum)
  return NetworkMgr.Instance.Recharge:Exchange(changeNum)
end

function GameRequest:ExchangeGainReward(group, index)
  return NetworkMgr.Instance.Recharge:ExchangeGainReward(group, index)
end

function GameRequest:ExchangeGainRewardBatch(group, indexList)
  return NetworkMgr.Instance.Recharge:ExchangeGainRewardBatch(group, indexList)
end

function GameRequest:ChargeByItem(chargeTid)
  Logger.Proto("Recharge:", chargeTid)
  return NetworkMgr.Instance.Recharge:ChargeByItem(chargeTid)
end

function GameRequest:UseActiveCode(code)
  return NetworkMgr.Instance.Setting:UseActiveCode(code)
end

function GameRequest:ShowTeam(teamType)
  Logger.Proto("ShowTeam:teamType=%s", teamType)
  return NetworkMgr.Instance.Teams:ShowTeam(teamType)
end

function GameRequest:UnlockTeam(teamType, index)
  Logger.Proto("UnlockTeamTeam:UnlockTeam=", teamType or "nil", index or "nil")
  return NetworkMgr.Instance.Teams:UnlockTeam(teamType, index)
end

function GameRequest:UpdateTeam(teamType, awakerEquipData, idx, name, keeperSkillItem, awakerTids)
  local awakers = DBGTeamDataUtils.DealCfgNegativeAwakers(awakerTids)
  Logger.Proto("UpdateTeam: teamType = %s, awakerTids = %s, idx = %s, name = %s, keeperSkillTid = %s, awakerEquipData = %s", teamType, table.tostring(awakers), idx, name, keeperSkillItem, table.tostring(awakerEquipData))
  return NetworkMgr.Instance.Teams:UpdateTeam(teamType, awakerEquipData, idx, name, keeperSkillItem, awakers)
end

function GameRequest:UpdateTeam2(teamType, awakerTids, idx, name, keeperSkillTid, weaponSlots)
  Logger.Proto("UpdateTeam2: teamType = %s, awakerTids = %s, idx = %s, name = %s, keeperSkillTid = %s, weapons = %s", teamType, table.tostring(awakerTids), idx, name, keeperSkillTid, table.tostring(weaponSlots))
  return NetworkMgr.Instance.Teams:UpdateTeam2(teamType, awakerTids, idx, name, keeperSkillTid, weaponSlots)
end

function GameRequest:OnMove(x, y, z, player_statue)
  return NetworkMgr.Instance.Postion.OnMove(x, y, z, player_statue)
end

function GameRequest:OnRemoveRedPoint(redType, tid, keyType)
  Logger.Proto("OnRemoveRedPoint:", redType, tid, keyType)
  NetworkMgr.Instance.Redpoint.OnRemove(redType, tid, keyType)
end

function GameRequest:OnUseItem(tid, num)
  Logger.Proto("OnUseItem:tid=%s num=%s", tid, num)
  return NetworkMgr.Instance.Item:OnUseItem(tid, num)
end

function GameRequest:OnItemOpen()
  Logger.Proto("OnItemOpen")
  return NetworkMgr.Instance.Item:OnOpen()
end

function GameRequest:OnCheckExpiryItem()
  Logger.Proto("Item:OnCheckExpiryItem")
  return NetworkMgr.Instance.Item:OnCheckExpiryItem()
end

function GameRequest:OnLockItem(uid)
  AudioManager.Instance:PostSoundEvent("UI_CM_BTN_LOCK_ON")
  return NetworkMgr.Instance.Item:OnLockItem(uid)
end

function GameRequest:OnUnlockItem(uid)
  AudioManager.Instance:PostSoundEvent("UI_CM_BTN_LOCK_OFF")
  return NetworkMgr.Instance.Item:OnUnlockItem(uid)
end

function GameRequest:OnPutOnWeapon(awakerTid, slotType, uid)
  return NetworkMgr.Instance.Item:OnPutOnWeapon(awakerTid, {
    [slotType] = uid
  })
end

function GameRequest:OnTakeOffWeapon(awakerTid, slotType)
  return NetworkMgr.Instance.Item:OnPutOnWeapon(awakerTid, {
    [slotType] = 0
  })
end

function GameRequest:OnTakeOffAllWeapons(awakerTid, slotTypes)
  local params = {}
  for _, slotType in ipairs(slotTypes) do
    params[slotType] = 0
  end
  return NetworkMgr.Instance.Item:OnPutOnWeapon(awakerTid, params)
end

function GameRequest:OnAdvanceWeapon(uid, materialUid)
  local sendParam2 = materialUid
  if type(materialUid) == "number" then
    sendParam2 = {
      [materialUid] = 1
    }
  end
  return NetworkMgr.Instance.Item:OnAdvanceWeapon(uid, sendParam2)
end

function GameRequest:OnMoneyExchange(num)
  return NetworkMgr.Instance.Item:OnMoneyExchange(num)
end

function GameRequest:OnShowWeapon()
  Logger.Proto("GameRequest:OnShowWeapon")
  return NetworkMgr.Instance.Item:OnShowWeapon()
end

function GameRequest:OnGetItemDetails(uid)
  return NetworkMgr.Instance.Item:GetItemDetails(uid)
end

function GameRequest:OnEnhanceWeapon(uid, materials)
  return NetworkMgr.Instance.Item:OnEnhanceWeapon(uid, materials)
end

function GameRequest:OnBreakWeapon(uid)
  return NetworkMgr.Instance.Item:OnBreakWeapon(uid)
end

function GameRequest:OnItemExchange(num, exType)
  return NetworkMgr.Instance.Item:OnItemExchange(num, exType)
end

function GameRequest:OnUseChooseItem(tid, chooseItemTid, num)
  Logger.Proto("OnUseChooseItem:tid=%s chooseItemTid=%s num=%s", tid, chooseItemTid, num)
  return NetworkMgr.Instance.Item:OnUseChooseItem(tid, chooseItemTid, num)
end

function GameRequest:QueryMyRecentReview(page)
  Logger.Proto("QueryMyRecentReview:page=%s", page)
  return NetworkMgr.Instance.CopyReview:QueryMyRecentReview(page)
end

function GameRequest:QueryStageReview(stageTid, page, sort)
  Logger.Proto("QueryStageReview:stageTid=%s, page=%s, sort=%s", stageTid, page, sort)
  return NetworkMgr.Instance.CopyReview:QueryStageReview(stageTid, page, sort)
end

function GameRequest:QueryStageReviewByAwaker(stageTid, page, sort, awakerMap)
  Logger.Proto("QueryStageReviewByAwaker:stageTid=%s, page=%s, sort=%s, awakerMap=%s", stageTid, page, sort, table.tostring(awakerMap))
  return NetworkMgr.Instance.CopyReview:QueryStageReviewByAwaker(stageTid, page, sort, awakerMap)
end

function GameRequest:QueryReviewDetail(stageTid, wid)
  Logger.Proto("QueryReviewDetail:stageTid=%s, wid=%s", stageTid, wid)
  return NetworkMgr.Instance.CopyReview:QueryReviewDetail(stageTid, wid)
end

function GameRequest:GetOSSHeader(battleUuid)
  Logger.Proto("GetOSSHeader:battleUuid=%s", battleUuid)
  return NetworkMgr.Instance.CopyReview:GetOSSHeader(battleUuid)
end

function GameRequest:SetHideReview(boolval)
  Logger.Proto("GameRequest:SetHideReview = %s", boolval)
  return NetworkMgr.Instance.CopyReview:SetHideReview(boolval)
end

function GameRequest:QueryOthersRecentReview(uid, widList)
  Logger.Proto("GameRequest:QueryOthersRecentReview: uid=%s, widList=%s", uid, table.tostring(widList))
  return NetworkMgr.Instance.CopyReview:QueryOthersRecentReview(uid, widList)
end

function GameRequest:QueryReviewDetail2(battleUuid)
  Logger.Proto("QueryReviewDetail2:battleUuid=%s", battleUuid)
  return NetworkMgr.Instance.CopyReview:QueryReviewDetail2(battleUuid)
end

function GameRequest:OnShowMainCopyAward(chapterTid)
  Logger.Proto("OnShowMainCopyAward:chapterTid=%s", chapterTid)
  return NetworkMgr.Instance.MainCopy:OnShowMainCopyAward(chapterTid)
end

function GameRequest:OnGainMainCopyAward(copyTid, storyLineTid)
  Logger.Proto("OnGainMainCopyAward:copyTid=%s storyLineTid=%s", copyTid, storyLineTid)
  return NetworkMgr.Instance.MainCopy:OnGainMainCopyAward(copyTid, storyLineTid)
end

function GameRequest:OnGetMainCopyScore()
  Logger.Proto("OnGetMainCopyScore")
  return NetworkMgr.Instance.MainCopy:OnGetMainCopyScore()
end

function GameRequest:GetAdvanceTaskAward(plot, challengeTid)
  Logger.Proto("GetAdvanceTaskAward:chapterTid=%s challengeTid=%s", plot, challengeTid)
  return NetworkMgr.Instance.PlotChallenge:GetAdvanceTaskAward(plot, challengeTid)
end

function GameRequest:GainStageAchievementRw(stageTid, achieveId)
  return NetworkMgr.Instance.Stage:GainStageAchievementRw(stageTid, achieveId)
end

function GameRequest:GainAllStageGroupStarRw(stageGroupTid)
  Logger.Proto("GainAllStageGroupStarRw:stageGroupTid=%s", stageGroupTid)
  return NetworkMgr.Instance.Stage:GainAllStageGroupStarRw(stageGroupTid)
end

function GameRequest:GainStageGroupAchievementRw(stageGroupTid)
  Logger.Proto("GainStageGroupAchievementRw:stageGroupTid=%s", stageGroupTid)
  return NetworkMgr.Instance.Stage:GainStageGroupAchievementRw(stageGroupTid)
end

function GameRequest:OnGetDailyCopyInfos()
  return NetworkMgr.Instance.DailyCopy:OnGetDailyCopyInfos()
end

function GameRequest:OnGetDailyLevelInfo(dungeonType)
  return NetworkMgr.Instance.DailyCopy:OnGetDailyLevelInfo(dungeonType)
end

function GameRequest:OnEnterDailyCopy(levelId)
  Logger.Proto("GameRequest:OnEnterDailyCopy", levelId)
  return NetworkMgr.Instance.DailyCopy:OnEnterDailyCopy(levelId)
end

function GameRequest:OnSummon(tid, times, type)
  Logger.Proto("GameRequest:OnSummon:tid=%d times=%d type=%s", tid, times, type)
  return NetworkMgr.Instance.Summon:OnSummon(tid, times, type)
end

function GameRequest:OnOpenSummon()
  Logger.Proto("GameRequest:OnOpenSummon")
  return NetworkMgr.Instance.Summon:OnOpen()
end

function GameRequest:OnChooseUpSSR(poolType, weaponTid)
  Logger.Proto("GameRequest:OnChooseUpSSR: poolType = %s, weaponTid=%s", weaponTid)
  return NetworkMgr.Instance.Summon:ChooseUpSSR(poolType, weaponTid)
end

function GameRequest:OnResummon(summonId, times, type)
  return NetworkMgr.Instance.Summon:OnResummon(summonId, times, type)
end

function GameRequest:ConfirmResummon(summonId)
  return NetworkMgr.Instance.Summon:ConfirmResummon(summonId)
end

function GameRequest:OnChooseCareer(summonId)
  return NetworkMgr.Instance.Summon:OnChooseCareer(summonId)
end

function GameRequest:OnQuerySummonHistory(type, page)
  return NetworkMgr.Instance.Summon:QuerySummonHistory(type, page)
end

function GameRequest:OnChooseUpAwaker(type, summonPoolTid, itemTid)
  return NetworkMgr.Instance.Summon:ChooseUpAwaker(type, summonPoolTid, itemTid)
end

function GameRequest:ChooseMultiAwakerTargets(summonId, awakerTidList)
  Logger.Proto("GameRequest:ChooseMultiAwakerTargets: summonId = %s, awakerTidList = %s", summonId, table.tostring(awakerTidList))
  return NetworkMgr.Instance.Summon:ChooseMultiAwakerTargets(summonId, awakerTidList)
end

function GameRequest:ChooseMultiCategoryAwakerTargets(summonId, awakerItemTids)
  Logger.Proto("GameRequest:ChooseMultiCategoryAwakerTargets: summonId = %s, awakerItemTids = %s", summonId, table.tostring(awakerItemTids))
  return NetworkMgr.Instance.Summon:ChooseMultiCategoryAwakerTargets(summonId, awakerItemTids)
end

function GameRequest:OnOpenRpgChallenge(level)
  Logger.Info("GameRequest:OnEnterRpgChallenge: ", level)
  return NetworkMgr.Instance.GameChallenge:OpenRpgChallenge(level)
end

function GameRequest:OnEnterRpgChallenge(battleTid, awakers)
  Logger.Info("GameRequest:OnEnterRpgChallenge: ", battleTid, table.tostring(awakers))
  return NetworkMgr.Instance.GameChallenge:EnterRpgChallenge(battleTid, awakers)
end

function GameRequest:OnOpenMoneyChallenge()
  Logger.Info("GameRequest:OnOpenMoneyChallenge")
  return NetworkMgr.Instance.GameChallenge:OpenMoneyChallenge()
end

function GameRequest:OnEnterMoneyChallenge(tid, awakers)
  Logger.Info("GameRequest:OnEnterMoneyChallenge: ", tid, table.tostring(awakers))
  return NetworkMgr.Instance.GameChallenge:EnterMoneyChallenge(tid, awakers)
end

function GameRequest:OnCollectMoneyChallenge()
  Logger.Info("GameRequest:OnCollectMoneyChallenge: ")
  return NetworkMgr.Instance.GameChallenge:CollectMoneyChallenge()
end

function GameRequest:OnWorldRecover(worldTid)
  Logger.Proto("GameRequest:OnWorldRecover worldTid ", worldTid)
  return NetworkMgr.Instance.World:OnRecover(worldTid)
end

function GameRequest:OnWorldEnterSuccess()
  Logger.Proto("GameRequest:OnWorldEnterSuccess worldTid ")
  return NetworkMgr.Instance.World.EnterWorldSuccess()
end

function GameRequest:OnOpenShop()
  return NetworkMgr.Instance.Shop:Open()
end

function GameRequest:OnShopBuyGoods(uid, shopType, buyNum)
  Logger.Proto("GameRequest:OnShopBuyGoods: param = ", uid, shopType, buyNum)
  return NetworkMgr.Instance.Shop:Buy(uid, shopType, buyNum)
end

function GameRequest:OnShopBatchBuyGoods(uids, shopType)
  Logger.Proto("GameRequest:OnShopBuyGoods: param = ", table.tostring(uids, "", ""), shopType)
  return NetworkMgr.Instance.Shop:BatchBuy(uids, shopType)
end

function GameRequest:OnShopRefresh(shopType)
  Logger.Proto("GameRequest:OnShopRefresh: param = ", shopType)
  return NetworkMgr.Instance.Shop:Refresh(shopType)
end

function GameRequest:OnShopOneKeyBuy(shopType, tbl)
  Logger.Proto("GameRequest:OnShopOneKeyBuy: param = ", shopType, table.tostring(tbl))
  return NetworkMgr.Instance.Shop:OneKeyBuy(shopType, tbl)
end

function GameRequest:OnChooseBuy(goodTid, chooseTids)
  Logger.Proto("GameRequest:OnChooseBuy: param = ", goodTid, table.tostring(chooseTids))
  return NetworkMgr.Instance.Shop:OnChooseBuy(goodTid, chooseTids)
end

function GameRequest:OnBuyMultipleChooseItem(shopItemId, params)
  Logger.Proto("GameRequest:OnBuyMultipleChooseItem: param = ", shopItemId, table.tostring(params))
  return NetworkMgr.Instance.Shop:OnBuyMultipleChooseItem(shopItemId, params)
end

function GameRequest:OnOpenRecharge()
  Logger.Proto("GameRequest:OnOpenRecharge: ")
  return NetworkMgr.Instance.Recharge:OnOpen()
end

function GameRequest:GetIsDoubleSign()
  Logger.Proto("GameRequest:GetIsDoubleSign: ")
  return NetworkMgr.Instance.Recharge:GetIsDoubleSign()
end

function GameRequest:OnRecharge(tid)
  Logger.Proto("GameRequest:OnRecharge: ")
  return NetworkMgr.Instance.Recharge:OnRecharge(tid)
end

function GameRequest:SyncMonthCard(monthCardType)
  Logger.Info("GameRequest:SyncMonthCard: param = ", monthCardType)
  return NetworkMgr.Instance.MonthCard:SyncMonthCard(monthCardType)
end

function GameRequest:PurchaseMonthCard(monthCardType)
  Logger.Info("GameRequest:Purchase: param = ", monthCardType)
  return NetworkMgr.Instance.MonthCard:Purchase(monthCardType)
end

function GameRequest:GainTodayReward()
  Logger.Info("GameRequest:GainTodayReward")
  return NetworkMgr.Instance.MonthCard:GainTodayReward()
end

function GameRequest:OnHomeOpen()
  Logger.Proto("%s:OnHomeOpen: ", self.__name)
  return NetworkMgr.Instance.Home:OnOpen()
end

function GameRequest:OnHomeGainBuildPrize(uid)
  Logger.Proto("%s:OnHomeBuildGainPrize: param=%s", self.__name, uid)
  return NetworkMgr.Instance.Home:OnGainBuildPrize(uid)
end

function GameRequest:OnHomeOpenTechnology()
  Logger.Proto("%s:OnHomeOpenTechnology: ", self.__name)
  return NetworkMgr.Instance.Home:OnOpenTechnology()
end

function GameRequest:OnHomeStudyTechnology(tid)
  Logger.Proto("%s:OnHomeStudyTechnology: param=%s", self.__name, tid)
  return NetworkMgr.Instance.Home:OnStudyTechnology(tid)
end

function GameRequest:OnHomeCancelStudyTechnology(tid)
  Logger.Proto("%s:OnHomeCancelStudyTechnology: param=%s", self.__name, tid)
  return NetworkMgr.Instance.Home:OnCancelStudyTechnology(tid)
end

function GameRequest:OnHomeStudyTechnologyFinish(tid)
  Logger.Proto("%s:OnHomeStudyTechnologyFinish: param=%s", self.__name, tid)
  return NetworkMgr.Instance.Home:OnStudyTechnologyFinish(tid)
end

function GameRequest:OnHomeQuickenTechnology(tid)
  Logger.Proto("%s:OnHomeQuickenTechnology: param=%s", self.__name, tid)
  return NetworkMgr.Instance.Home:OnQuickenTechnology(tid)
end

function GameRequest:OnOpenDailyChallenge()
  Logger.Proto("%s:OnOpenDailyChallenge:", self.__name)
  return NetworkMgr.Instance.DailyChallenge:OnOpen()
end

function GameRequest:OnCutClass()
  Logger.Proto("%s:OnCutClass:", self.__name)
  return NetworkMgr.Instance.DailyChallenge:OnCutClass()
end

function GameRequest:OnDailyChallenge(chooseTalentList)
  Logger.Proto("%s:OnDailyChallenge: chooseTalentList=%s", self.__name, table.tostring(chooseTalentList, "", ""))
  return NetworkMgr.Instance.DailyChallenge:OnChallenge(chooseTalentList)
end

function GameRequest:OnDailyChallengeChooseTalent(tid)
  Logger.Proto("%s:OnDailyChallengeChooseTalent: param=%s", self.__name, tid)
  return NetworkMgr.Instance.DailyChallenge:OnChooseTalent(tid)
end

function GameRequest:OnDailyChallengeGainPrize(index)
  Logger.Proto("%s:OnDailyChallengeGainPrize: param=%s", self.__name, index)
  return NetworkMgr.Instance.DailyChallenge:OnGainPrize(index)
end

function GameRequest:OnDailyChallengeGainAchievePrize(index)
  Logger.Proto("%s:OnDailyChallengeGainAchievePrize: param=%s", self.__name, index)
  return NetworkMgr.Instance.DailyChallenge:OnGainLifePrize(index)
end

function GameRequest:OnDailyChallengeGainAllPrize()
  Logger.Proto("DailyChallenge:OnGainAllPrize")
  return NetworkMgr.Instance.DailyChallenge:OnGainAllPrize()
end

function GameRequest:OnDailyChallengeGainAllLifePrize()
  Logger.Proto("DailyChallenge:OnGainAllLifePrize")
  return NetworkMgr.Instance.DailyChallenge:OnGainAllLifePrize()
end

function GameRequest:OnOpenWeekChallenge()
  Logger.Proto("%s:OnOpenWeekChallenge:", self.__name)
  return NetworkMgr.Instance.WeekChallenge:OnOpen()
end

function GameRequest:OnWeekChallenge(stageTid, awakerList)
  Logger.Proto("%s:OnWeekChallenge: stageTid=%s awakerList=%s chooseTalentList=%s", self.__name, stageTid, table.tostring(awakerList, "", ""))
  return NetworkMgr.Instance.WeekChallenge:OnChallenge(stageTid, awakerList)
end

function GameRequest:OnChooseWeekChallengeStageGroup(stageGroupTid)
  Logger.Proto("%s:OnChooseWeekChallengeStageGroup: param=%s", self.__name, stageGroupTid)
  return NetworkMgr.Instance.WeekChallenge:OnChooseStageGroup(stageGroupTid)
end

function GameRequest:OnWeekChallengeRefresh(stageGroupTid)
  Logger.Proto("%s:OnWeekChallengeRefresh: param=%s", self.__name, stageGroupTid)
  return NetworkMgr.Instance.WeekChallenge:OnRefresh(stageGroupTid)
end

function GameRequest:OnOpenSchoolTower()
  Logger.Proto("%s:OnOpenSchoolTower", self.__name)
  return NetworkMgr.Instance.SchoolTowerMgr:OnOpenSchoolTower()
end

function GameRequest:OnMaterialExchange(tid, exchangeGroup, notShow)
  notShow = notShow or false
  Logger.Proto("%s:OnMaterialEchange: param=%s-%s-%s", self.__name, tid, table.tostring(exchangeGroup), notShow)
  return NetworkMgr.Instance.HomeConversion:OnMaterialExchange(tid, exchangeGroup, notShow)
end

function GameRequest:OnConversionRemainCountGet()
  Logger.Proto("%s:OnConversionRemainCountGet: param=%s", self.__name)
  return NetworkMgr.Instance.HomeConversion:OnOpen("overflowComposeRemainCount")
end

function GameRequest:OnExchangePlanGet()
  Logger.Proto("%s:OnExchangePlanGet: param=%s", self.__name)
  return NetworkMgr.Instance.HomeConversion:OnOpen("trinketExchangePreference")
end

function GameRequest:OnExchangePlanSet(exchangePlan)
  Logger.Proto("%s:OnExchangePlanSet: param=%s", self.__name, table.tostring(exchangePlan))
  return NetworkMgr.Instance.HomeConversion:OnSet("trinketExchangePreference", exchangePlan)
end

function GameRequest:OnItemDecompose(itemUidGroup, num)
  Logger.Proto("%s:OnItemDecompose: param=%s-%s", self.__name, table.tostring(itemUidGroup))
  return NetworkMgr.Instance.HomeConversion:OnDecompose(itemUidGroup, num)
end

function GameRequest:OnDecomposeList(uid2NumDict)
  Logger.Proto("%s:OnDecomposeList: param=%s", self.__name, table.tostring(uid2NumDict))
  return NetworkMgr.Instance.HomeConversion:OnDecomposeList(uid2NumDict)
end

function GameRequest:OnItemCompose(tid, composeNum)
  Logger.Proto("%s:OnItemCompose: param=%s-%s", self.__name, tid, composeNum)
  return NetworkMgr.Instance.HomeConversion:OnCompose(tid, composeNum)
end

function GameRequest:OnItemRecasting(tid, costItemUids)
  Logger.Proto("%s:OnItemRecasting: param=%s-%s", self.__name, tid, table.tostring(costItemUids, "", ""))
  return NetworkMgr.Instance.HomeConversion:OnRecasting(tid, costItemUids)
end

function GameRequest:OnOpenItemConversion(tp)
  Logger.Proto("%s:OnItemRecasting: param=%s-%s", self.__name, tp)
  return NetworkMgr.Instance.HomeConversion:OnOpen(tp)
end

function GameRequest:OnImportAccountJson(data, isFinish)
  Logger.Proto("%s:OnImportAccountJson: param=%s-%s", self.__name, string.len(data), isFinish)
  return NetworkMgr.Instance.Gm:OnImportAccountJson(data, isFinish)
end

function GameRequest:OnOpenEmail(page)
  Logger.Proto("%s:OnOpenEmail: page=%s", self.__name, page)
  return NetworkMgr.Instance.Email:OnOpen(page or 1)
end

function GameRequest:OnOpenCollectionEmail(page)
  Logger.Proto("%s:OnOpenCollectionEmail: page=%s", self.__name, page)
  return NetworkMgr.Instance.Email:OnOpenCollection(page or 1)
end

function GameRequest:OnOpenEmailDetails(mailUid)
  Logger.Proto("%s:OnOpenEmailDetails: param=%s", self.__name, mailUid)
  return NetworkMgr.Instance.Email:OnOpenDetails(mailUid)
end

function GameRequest:OnEmailSign(mailUid)
  Logger.Proto("%s:OnEmailSign: param=%s", self.__name, mailUid)
  return NetworkMgr.Instance.Email:OnSign(mailUid)
end

function GameRequest:OnEmailDelete(mailUid)
  Logger.Proto("%s:OnEmailDelete: param=%s", self.__name, mailUid)
  return NetworkMgr.Instance.Email:OnDelete(mailUid)
end

function GameRequest:OnEmailDeleteAll(tp)
  Logger.Proto("%s:OnEmailDeleteAll: param=%s", self.__name, tp)
  return NetworkMgr.Instance.Email:OnDeleteAll(tp)
end

function GameRequest:OnEmailGainItem(mailUid)
  Logger.Proto("%s:OnGainItem: param=%s", self.__name, mailUid)
  return NetworkMgr.Instance.Email:OnGainItem(mailUid)
end

function GameRequest:OnAllEmailGainItem()
  Logger.Proto("%s:OnAllEmailGainItem", self.__name)
  return NetworkMgr.Instance.Email:OnAllGainItem()
end

function GameRequest:OnQueryAllGainEnergyItemCount()
  Logger.Proto("%s:OnQeuryAllGainEnergyItemCount", self.__name)
  return NetworkMgr.Instance.Email:OnQueryAllGainEnergyItemCount()
end

function GameRequest:OnGainQuestionnairePrize(id, items)
  Logger.Proto("%s:OnGainQuestionnairePrize , id, items", self.__name, id, table.tostring(items))
  return NetworkMgr.Instance.Email:OnGainQuestionnairePrize(id, items)
end

function GameRequest:SetIntroductionStep()
  Logger.Proto("%s:SetIntroductionStep", self.__name)
  return NetworkMgr.Instance.Intro:SetIntroductionStep()
end

function GameRequest:SetPlayerNameAndGender(name, gender)
  Logger.Proto("%s:SetPlayerNameAndGender, name = %s, gender = %s", self.__name, name, gender)
  return NetworkMgr.Instance.Role:SetPlayerNameAndGender(name, gender)
end

function GameRequest:OnChangeNameTime()
  Logger.Proto("%s:OnChangeNameTime", self.__name)
  return NetworkMgr.Instance.Role:OnChangeNameTime()
end

function GameRequest:OnChangeName(name)
  Logger.Proto("%s:OnChangeName, name = %s", self.__name, name)
  return NetworkMgr.Instance.Role:OnChangeName(name)
end

function GameRequest:OnBreak(awakerTid)
  Logger.Proto("OnBreak: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnBreak(awakerTid)
end

function GameRequest:OnAutoComposeList(itemList)
  Logger.Proto("OnAutoComposeList: itemList=%s", table.tostring(itemList))
  return NetworkMgr.Instance.HomeConversion:OnAutoComposeList(itemList)
end

function GameRequest:OnSwitchAwakerShape(awakerTid)
  Logger.Proto("OnSwitchAwakerShape: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnSwitchAwakerShape(awakerTid)
end

function GameRequest:OnUnlockOriginShape(awakerTid)
  Logger.Proto("OnUnlockOriginShape: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnUnlockOriginShape(awakerTid)
end

function GameRequest:PreviewAwakerBacktrackItems(awakerTid)
  Logger.Proto("PreviewAwakerBacktrackItems: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnGetAwakerBacktrackItems(awakerTid)
end

function GameRequest:OnBacktrackPotency(awakerTid)
  Logger.Proto("OnBacktrackPotency: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnBacktrackPotency(awakerTid)
end

function GameRequest:OnBacktrackLevel(awakerTid)
  Logger.Proto("OnBacktrackLevel: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnBacktrackLevel(awakerTid)
end

function GameRequest:OnBacktrackAll(awakerTid)
  Logger.Proto("OnBacktrackAll: awakerTid=%s", awakerTid)
  return NetworkMgr.Instance.Awaker:OnBacktrackAll(awakerTid)
end

function GameRequest:MarkPvpOpeningVoiceRead(pvpVoiceTidList)
  Logger.Proto("MarkPvpOpeningVoiceRead: pvpVoiceTidList = %s", table.tostring(pvpVoiceTidList))
  return NetworkMgr.Instance.Awaker:MarkPvpOpeningVoiceRead(pvpVoiceTidList)
end

function GameRequest:UnlockPvpOpeningVoice(pvpVoiceTid)
  Logger.Proto("UnlockPvpOpeningVoice: pvpVoiceTid = %s", pvpVoiceTid)
  return NetworkMgr.Instance.Awaker:UnlockPvpOpeningVoice(pvpVoiceTid)
end

function GameRequest:GetPvpOpeningVoices()
  Logger.Proto("GetPvpOpeningVoices")
  return NetworkMgr.Instance.Awaker:GetPvpOpeningVoices()
end

function GameRequest:PreviewWeaponBacktrackItems(uid)
  Logger.Proto("PreviewWeaponBacktrackItems: uid=%s", uid)
  return NetworkMgr.Instance.Weapon:OnGetWeaponBacktrackItems(uid)
end

function GameRequest:OnWeaponBacktrackAdvance(uid)
  Logger.Proto("OnWeaponBacktrackAdvance: uid=%s", uid)
  return NetworkMgr.Instance.Weapon:OnBacktrackAdvance(uid)
end

function GameRequest:OnWeaponBacktrackAll(uid)
  Logger.Proto("OnWeaponBacktrackAll: uid=%s", uid)
  return NetworkMgr.Instance.Weapon:OnBacktrackAll(uid)
end

function GameRequest:OnUseBacktrackItem(tid, chooseId)
  Logger.Proto("OnUseBacktrackItem: tid=%s, chooseId", tid, chooseId)
  return NetworkMgr.Instance.Item:OnUseBacktrackItem(tid, chooseId)
end

function GameRequest:GainLikeReward(tid, lv)
  Logger.Proto("%s:GainLikeReward: param=%s-%s", self.__name, tid, table.tostring(lv))
  return NetworkMgr.Instance.Awaker:GainLikeReward(tid, lv)
end

function GameRequest:GainBreakReward(awakerTid, breakLevel)
  Logger.Proto("GainBreakReward: awakerTid=%s, breakLevel=%s", awakerTid, breakLevel)
  return NetworkMgr.Instance.Awaker:GainBreakReward(awakerTid, breakLevel)
end

function GameRequest:OnGetPvpCollection()
  Logger.Proto("Pvp:OnGetPVPCollection")
  return NetworkMgr.Instance.PvpCollect:GetClientProfile()
end

function GameRequest:OnOpenPvp()
  Logger.Proto("Pvp:OnOpen")
  return NetworkMgr.Instance.Pvp:OnOpen()
end

function GameRequest:GainRankReward(season, rankTid)
  Logger.Proto("GainRankReward: season=%s, rankTid=%s", season, rankTid)
  return NetworkMgr.Instance.Pvp:GainRankReward(season, rankTid)
end

function GameRequest:OnHandleMoreGameInvite(isAccept)
  Logger.Proto("OnHandleMoreGameInvite:  isAccept=%s", isAccept)
  return NetworkMgr.Instance.Pvp:OnHandleMoreGameInvite(isAccept)
end

function GameRequest:OnLaunchMoreGame(uid)
  Logger.Proto("OnLaunchMoreGame:  uid=%s", uid)
  return NetworkMgr.Instance.Pvp:OnLaunchMoreGame(uid)
end

function GameRequest:OnCancelMoreGame()
  Logger.Proto("OnCancelMoreGame")
  return NetworkMgr.Instance.Pvp:OnCancelMoreGame()
end

function GameRequest:OnCancelLaunchMoreGame()
  Logger.Proto("OnCancelLaunchMoreGame")
  return NetworkMgr.Instance.Pvp:OnCancelLaunchMoreGame()
end

function GameRequest:GetGameDetailsListByUid(uid, page)
  Logger.Proto("GameRequest.GetGameDetailsListByUid:  uid=%s, page=%s", uid, page)
  return NetworkMgr.Instance.Social:GetGameDetailsListByUid(uid, page)
end

function GameRequest:GetInviteCode()
  Logger.Proto("GameRequest.GetInviteCode")
  return NetworkMgr.Instance.Social:GetInviteCode()
end

function GameRequest:GetReplayDetail(battleUuid, playerUid)
  Logger.Proto("GameRequest.OnGetBattleDetail: battleUuid = %s, playerUid = %s", battleUuid, playerUid)
  return NetworkMgr.Instance.Pvp:OnGetBattleDetail(battleUuid, playerUid)
end

function GameRequest:UseInviteCode(code)
  Logger.Proto("GameRequest.UseInviteCode:" .. code)
  return NetworkMgr.Instance.Social:UseInviteCode(code)
end

function GameRequest:GetInviteTaskList()
  Logger.Proto("GameRequest.GetInviteTaskList")
  return NetworkMgr.Instance.Social:GetInviteTaskList()
end

function GameRequest:TakeInviteReward(inviteeUid, taskId)
  Logger.Proto("GameRequest.TakeInviteReward")
  return NetworkMgr.Instance.Social:TakeInviteReward(inviteeUid, taskId)
end

function GameRequest:StartPasswordGame(uid, pvpType)
  Logger.Proto("GameRequest.StartPasswordGame: uid = %s, pvpType = %s", uid, pvpType)
  return NetworkMgr.Instance.Pvp:StartPasswordGame(uid, pvpType)
end

function GameRequest:CancelPasswordMatching()
  Logger.Proto("GameRequest:CancelPasswordMatching")
  return NetworkMgr.Instance.Pvp:CancelPasswordMatching()
end

function GameRequest:JoinPasswordGame(uid, password)
  Logger.Proto("GameRequest.JoinPasswordGame: uid = %s, password = %s", uid, password)
  return NetworkMgr.Instance.Pvp:JoinPasswordGame(uid, password)
end

function GameRequest:RejectPasswordGame(uid)
  Logger.Proto("GameRequest.RejectPasswordGame: uid = %s", uid)
  return NetworkMgr.Instance.Pvp:RejectPasswordGame(uid)
end

function GameRequest:ReadyPasswordGame(uid)
  Logger.Proto("GameRequest.ReadyPasswordGame: uid = %s", uid)
  return NetworkMgr.Instance.Pvp:ReadyPasswordGame(uid, true)
end

function GameRequest:OnOpenPvpTeam()
  Logger.Proto("OnOpenPvpTeam")
  return NetworkMgr.Instance.PvpTeam:OnOpenPvpTeam()
end

function GameRequest:OnUpdatePvpTeam(teamIdx, teamData)
  Logger.Proto("OnUpdatePvpTeam: teamIdx=%s, teamData=%s", teamIdx, table.tostring(teamData))
  return NetworkMgr.Instance.PvpTeam:OnUpdatePvpTeam(teamIdx, teamData)
end

function GameRequest:OnRenamePvpTeam(teamIdx, newName)
  Logger.Proto("OnRenamePvpTeam: teamIdx=%s, newName=%s", teamIdx, newName)
  return NetworkMgr.Instance.PvpTeam:OnRenamePvpTeam(teamIdx, newName)
end

function GameRequest:OnChooseTeam(teamIdx)
  Logger.Proto("OnChooseTeam: teamIdx=%s", teamIdx)
  return NetworkMgr.Instance.PvpTeam:OnChooseTeam(teamIdx)
end

function GameRequest:OnGetReward(level, privType, tid, chooseTid)
  Logger.Proto("OnGetReward: level=%s, privType=%s, tid=%s, chooseTid=%s", level, privType, tid, chooseTid)
  return NetworkMgr.Instance.BattlePass:OnGetReward(level, privType, tid, chooseTid)
end

function GameRequest:OnGetRewardAll(chooseList)
  Logger.Proto("OnGetRewardAll: chooseList=%s", table.tostring(chooseList))
  return NetworkMgr.Instance.BattlePass:OnGetRewardAll(chooseList)
end

function GameRequest:OnBuyBpLevel(level)
  Logger.Proto("OnBuyBpLevel: level=%s", level)
  return NetworkMgr.Instance.BattlePass:OnBuyLevel(level)
end

function GameRequest:UnlockAwakerTalent(talentCfgId, awakerCfgId)
  Logger.Proto("UnlockAwakerTalent: talentCfgId = %s, awakerCfgId = %s", talentCfgId, awakerCfgId)
  return NetworkMgr.Instance.Awaker:UnlockAwakerTalent(talentCfgId, awakerCfgId)
end

function GameRequest:OneKeyGainTaskPrize()
  Logger.Proto("OneKeyGainTaskPrize")
  return NetworkMgr.Instance.BattlePass:OneKeyGainTaskPrize()
end

function GameRequest:OnBuyBp(key)
  Logger.Proto("OnBuyBp: key=%s", key)
  return NetworkMgr.Instance.BattlePass:OnBuyBp(key)
end

function GameRequest:OnGetExtraAward()
  Logger.Proto("OnGetExtraAward")
  return NetworkMgr.Instance.BattlePass:OnGetExtraAward()
end

function GameRequest:OnOpenGuideNote()
  Logger.Proto("GuideNote.OnOpenGuideNote")
  return NetworkMgr.Instance.GuideNote:OnOpenGuideNote()
end

function GameRequest:OnGetGuideNoteReward(levelType, level)
  Logger.Proto("GuideNote.OnGetReward: levelType=%s, level=%s", levelType, level)
  return NetworkMgr.Instance.GuideNote:OnGetReward(levelType, level)
end

function GameRequest:OnClaimAllGuideNote(levelType)
  Logger.Proto("GuideNote.OnClaimAll: levelType=%s", levelType)
  return NetworkMgr.Instance.GuideNote:OnClaimAll(levelType)
end

function GameRequest:GetActivityData()
  Logger.Proto("GetActivityData")
  return NetworkMgr.Instance.ActivityMgr:GetClientProfile()
end

function GameRequest:GainActivityPrize(activityTid, prizeTid, pickItems)
  Logger.Proto("GainActivityPrize: ", activityTid, prizeTid, table.tostring(pickItems))
  return NetworkMgr.Instance.ActivityMgr:OnGainPrize(activityTid, prizeTid, pickItems)
end

function GameRequest:OnMultiGainPrize(activityTid, taskTidList)
  Logger.Proto("OnMultiGainPrize: ", activityTid, table.tostring(taskTidList))
  return NetworkMgr.Instance.ActivityMgr:OnMultiGainPrize(activityTid, taskTidList)
end

function GameRequest:OnTrialStage(activityTid, stageID, tAwakerTids)
  Logger.Info("GameRequest.OnTrialStage", activityTid, stageID, table.tostring(tAwakerTids))
  return NetworkMgr.Instance.ActivityMgr:OnTrialStage(activityTid, stageID, tAwakerTids)
end

function GameRequest:OnGainAllPrize(activityTid)
  Logger.Proto("GainActivityPrize: ", activityTid)
  return NetworkMgr.Instance.ActivityMgr:OnGainAllPrize(activityTid)
end

function GameRequest:ActivityClientJoinRequest(activityTid)
  Logger.Proto("ActivityClientJoinRequest: activityTid=%s", activityTid)
  return NetworkMgr.Instance.ActivityMgr:ActivityClientJoinRequest(activityTid)
end

function GameRequest:GetActivityWorldBossKillCount(activityTid)
  Logger.Proto("GetActivityWorldBossKillCount: activityTid=%s", activityTid)
  return NetworkMgr.Instance.ActivityMgr:GetActivityWorldBossKillCount(activityTid)
end

function GameRequest:OnOpenRank(type, extraId)
  extraId = extraId or 0
  Logger.Info("GameRequest.OnOpenRank", type, extraId)
  return NetworkMgr.Instance.Rank:OnOpen(type, extraId)
end

function GameRequest:OnQueryRank(type, starts, ends, extraId)
  extraId = extraId or 0
  Logger.Info("GameRequest.OnQueryRank", type, starts, ends, extraId)
  return NetworkMgr.Instance.Rank:QueryRank(type, starts, ends, extraId)
end

function GameRequest:QueryRankFilter(type, starts, ends, extraId, awakerMap)
  extraId = extraId or 0
  Logger.Info("GameRequest.QueryRankFilter", type, starts, ends, extraId, table.tostring(awakerMap))
  return NetworkMgr.Instance.Rank:QueryRankFilter(type, starts, ends, extraId, awakerMap)
end

function GameRequest:QueryRankInfo(reqParamList)
  Logger.Info("GameRequest.QueryRankInfo", table.tostring(reqParamList))
  return NetworkMgr.Instance.Rank:QueryRankInfo(reqParamList)
end

function GameRequest:OpenRankPrizeData(type)
  Logger.Info("GameRequest.OpenRankPrizeData", type)
  return NetworkMgr.Instance.Rank:OpenRankPrizeData(type)
end

function GameRequest:OnSocialQueryList(listType, s, e, noCache, queryCliParam)
  Logger.Proto("GameRequest.OnSocialQueryList: %s, %s, %s, %s, %s", listType, s, e, noCache, table.tostring(queryCliParam))
  queryCliParam = queryCliParam or {}
  return NetworkMgr.Instance.Social:QueryList(listType, s, e, noCache, queryCliParam)
end

function GameRequest:OnSocialVisit(targetUid)
  Logger.Proto("GameRequest.OnVisit: %s", targetUid)
  return NetworkMgr.Instance.Social:Visit(targetUid)
end

function GameRequest:OnGetSocialBasicInfo()
  Logger.Proto("GameRequest.OnGetSocialBasicInfo")
  return NetworkMgr.Instance.Social:OnOpen()
end

function GameRequest:OnSocialGood(targetUid, num, reason)
  Logger.Proto("GameRequest.OnSocialGood: %s, %s, %s", targetUid, num, reason)
  return NetworkMgr.Instance.Social:Good(targetUid, num, reason)
end

function GameRequest:OnSocialAttention(targetUid)
  Logger.Proto("GameRequest.OnSocialAttention: %s", targetUid)
  return NetworkMgr.Instance.Social:Attention(targetUid)
end

function GameRequest:OnSocialBatchAttention(targetUidList)
  Logger.Proto("GameRequest.OnSocialBatchAttention: %s", table.tostring(targetUidList))
  return NetworkMgr.Instance.Social:BatchAttention(targetUidList)
end

function GameRequest:OnSocialCancelAttention(targetUidList)
  Logger.Proto("GameRequest.OnSocialCancelAttention: %s", table.tostring(targetUidList))
  return NetworkMgr.Instance.Social:CancelAttention(targetUidList)
end

function GameRequest:OnSocialBan(targetUid)
  Logger.Proto("GameRequest.OnSocialBan: %s", targetUid)
  return NetworkMgr.Instance.Social:Ban(targetUid)
end

function GameRequest:OnCancelSocialBan(targetUid)
  Logger.Proto("GameRequest.OnCancelSocialBan: %s", targetUid)
  return NetworkMgr.Instance.Social:CancelBan(targetUid)
end

function GameRequest:OnSocialNote(targetUid, nickName)
  Logger.Proto("GameRequest.OnSocialNote: %s, %s", targetUid, nickName)
  return NetworkMgr.Instance.Social:Note(targetUid, nickName)
end

function GameRequest:OnQueryStranger(num, refresh)
  Logger.Proto("GameRequest.OnQueryStranger: %s, %s", num, refresh)
  return NetworkMgr.Instance.Social:QueryStranger(num, refresh)
end

function GameRequest:OnQueryAwaker(uid, tid)
  Logger.Proto("GameRequest.QueryAwaker: %s, %s", uid, tid)
  return NetworkMgr.Instance.Facade:QueryAwaker(uid, tid)
end

function GameRequest:QueryFacadeDetail(uid)
  Logger.Proto("GameRequest.QueryFacadeDetail: %s", uid)
  return NetworkMgr.Instance.Facade:QueryFacadeDetail(uid)
end

function GameRequest:OnQueryFacadeFields(uid, params)
  Logger.Proto("GameRequest.QueryFacadeFields: %s, %s", uid, table.tostring(params))
  return NetworkMgr.Instance.Facade:QueryFacadeFields(uid, params)
end

function GameRequest:OnCancelNote(targetUid)
  Logger.Proto("GameRequest.CancelNote: %s", targetUid)
  return NetworkMgr.Instance.Social:CancelNote(targetUid)
end

function GameRequest:QueryAssistAwaker(refresh, startIdx, endIdx, params)
  Logger.Proto("GameRequest.QueryAssistAwaker: %s, %s, %s, %s", refresh, startIdx, endIdx, table.tostring(params))
  return NetworkMgr.Instance.Social:QueryAssistAwaker(refresh, startIdx, endIdx, params)
end

function GameRequest:OnAssistFilter(stateList)
  Logger.Proto("GameRequest.OnAssistFilter: %s", table.tostring(stateList))
  return NetworkMgr.Instance.Awaker:OnAssistFilter(stateList)
end

function GameRequest:OnClearNewFanNum()
  Logger.Proto("GameRequest.OnClearNewFanNum")
  return NetworkMgr.Instance.Social:ClearNewFanNum()
end

function GameRequest:SetStarAssist(targetUid, set)
  Logger.Proto("GameRequest.SetStarAssist: %s", targetUid, set)
  return NetworkMgr.Instance.Social:SetStarAssist(targetUid, set)
end

function GameRequest:OnSetAge(year, month)
  Logger.Proto("Player.OnSetAge: year = %s, month = %s", year, month)
  return NetworkMgr.Instance.Role:SetAge(year, month)
end

function GameRequest:OnSetBirthday(month, day)
  Logger.Proto("GameRequest.SetBirthday: %s, %s", month, day)
  return NetworkMgr.Instance.Role:SetBirthday(month, day)
end

function GameRequest:OnSetNote(note)
  Logger.Proto("GameRequest.SetNote: %s", note)
  return NetworkMgr.Instance.Role:SetNote(note)
end

function GameRequest:OnSetAvatarFrame(frameItemTid)
  Logger.Proto("GameRequest.OnSetAvatarFrame: %s", frameItemTid)
  return NetworkMgr.Instance.Role:SetAvatarFrame(frameItemTid)
end

function GameRequest:OnSetAvatar(avatar)
  Logger.Proto("GameRequest.SetIcon: %s", avatar)
  return NetworkMgr.Instance.Role:SetIcon(avatar)
end

function GameRequest:OnChangeAssistAwaker(tbl)
  Logger.Proto("GameRequest.ChangeAssistAwaker: %s", table.tostring(tbl))
  return NetworkMgr.Instance.Social:ChangeAssistAwaker(tbl)
end

function GameRequest:OnGainAssistReward()
  Logger.Proto("GameRequest.GainAssistReward")
  return NetworkMgr.Instance.Social:GainAssistReward()
end

function GameRequest:OnClearNewGood()
  Logger.Proto("GameRequest.ClearNewGood")
  return NetworkMgr.Instance.Social:ClearNewGood()
end

function GameRequest:SetEmoji(list)
  Logger.Proto("GameRequest.SetEmoji")
  return NetworkMgr.Instance.Role:SetEmoji(list)
end

function GameRequest:SendEmoji(iconId, msgId, msgData)
  Logger.Proto("GameRequest.SendEmoji")
  return NetworkMgr.Instance.Role:SendEmoji(iconId, msgId, msgData)
end

function GameRequest:OnArtCollectionOpen()
  Logger.Proto("GameRequest.OnArtCollectionOpen")
  return NetworkMgr.Instance.Collection:OnOpen()
end

function GameRequest:OnCollectionItemUnlock(collectId)
  Logger.Proto("GameRequest.OnCollectionItemUnlock", collectId)
  return NetworkMgr.Instance.Collection:OnItemUnlock(collectId)
end

function GameRequest:CollecAvgTrigger(avgId)
  Logger.Proto("GameRequest.CollecAvgTrigger")
  return NetworkMgr.Instance.Collection:OnAvgTrigger(avgId)
end

function GameRequest:OnOpenAbyss()
  Logger.Proto("GameRequest.OnOpen")
  return NetworkMgr.Instance.AbyssChallenge:OnOpen()
end

function GameRequest:OnOpenAbyssTeamDetail(stageGroupTid, isExtra)
  Logger.Proto("GameRequest.OnOpenTeamDetail: %s %s", stageGroupTid, isExtra)
  return NetworkMgr.Instance.AbyssChallenge:OnOpenTeamDetail(stageGroupTid, isExtra or false)
end

function GameRequest:OnResetAbyssStageGroup(stageGroupTid, resetType)
  Logger.Proto("GameRequest.ResetStageGroup: %s %s", stageGroupTid, resetType)
  return NetworkMgr.Instance.AbyssChallenge:ResetStageGroup(stageGroupTid, resetType)
end

function GameRequest:OnGainAbyssPrize(index)
  Logger.Proto("GameRequest.OnGainAbyssPrize: %s", index)
  return NetworkMgr.Instance.AbyssChallenge:OnGainPrize(index)
end

function GameRequest:OnGainAbyssPrizeAll(indexList)
  Logger.Proto("AbyssChallenge.OnGainPrizeAll: %s", table.tostring(indexList))
  return NetworkMgr.Instance.AbyssChallenge:OnGainPrizeAll(indexList)
end

function GameRequest:OnOpenDonationBox()
  Logger.Proto("GameRequest.OnOpenDonationBox")
  return NetworkMgr.Instance.Produce:OnOpen()
end

function GameRequest:OnGainBoxReward(produceTid)
  Logger.Proto("GameRequest.OnGainBoxReward: %s", produceTid)
  return NetworkMgr.Instance.Produce:OnGainBoxReward(produceTid)
end

function GameRequest:OnLottery(lotteryTid, times)
  Logger.Proto("GameRequest.OnLottery: %s, %s", lotteryTid, times)
  return NetworkMgr.Instance.Lottery:OnLottery(lotteryTid, times)
end

function GameRequest:OnOpenLottery()
  Logger.Proto("GameRequest.OnOpenLottery")
  return NetworkMgr.Instance.Lottery:OnOpen()
end

function GameRequest:OnResetLottery(lotteryTid)
  Logger.Proto("GameRequest.OnOpenLottery: %s", lotteryTid)
  return NetworkMgr.Instance.Lottery:ResetLottery(lotteryTid)
end

function GameRequest:OnGetAllLotteryMultipleDrawTimes(lotteryTid)
  Logger.Proto("GameRequest.OnGetAllLotteryMultipleDrawTimes: %s", lotteryTid)
  return NetworkMgr.Instance.Lottery:OnGetAllLotteryMultipleDrawTimes(lotteryTid)
end

function GameRequest:OnAllLottery(lotteryTid)
  Logger.Proto("GameRequest.OnAllLottery: %s", lotteryTid)
  return NetworkMgr.Instance.Lottery:OnAllLottery(lotteryTid)
end

function GameRequest:OnCalWeaponAttr(tid, level)
  Logger.Proto("GameRequest.CalWeaponAttr: %s, %s", tid, level)
  return NetworkMgr.Instance.Weapon:CalWeaponAttr(tid, level)
end

function GameRequest:OnOpenClientData()
  Logger.Proto("GameRequest.OnOpenClientData")
  return NetworkMgr.Instance.Role:OpenClientData()
end

function GameRequest:OnSaveClientData(mainKey, kvTbl)
  Logger.Proto("GameRequest.OnSaveClientData: %s, %s", mainKey, table.tostring(kvTbl))
  return NetworkMgr.Instance.Role:SaveClientData(mainKey, kvTbl)
end

function GameRequest:OnDelClientData(mainKey, in_keys, del_main)
  return NetworkMgr.Instance.Role:DelClientData(mainKey, in_keys, del_main)
end

function GameRequest:CreateOrder(data)
  Logger.Proto("GameRequest.CreateOrder %s", table.tostring(data))
  return NetworkMgr.Instance.Steam:CreateOrder(data)
end

function GameRequest:OrderReward(data)
  Logger.Proto("GameRequest.OrderReward %s", table.tostring(data))
  return NetworkMgr.Instance.Steam:OrderReward(data)
end

function GameRequest:GetBoardAwakerLikeGained()
  Logger.Proto("GameRequest.GetBoardAwakerLikeGained")
  local data, ret = NetworkMgr.Instance.Role:GetBoardAwakerLikeGained()
  Logger.Proto("GameRequest.GetBoardAwakerLikeGained return : ", table.tostring(data), table.tostring(ret))
  return data, ret
end

function GameRequest:SetMainInterfaceCG(tid)
  Logger.Proto("GameRequest.SetMainInterfaceCG ", tid)
  return NetworkMgr.Instance.Role:SetMainInterfaceCG()
end

return GameRequest
