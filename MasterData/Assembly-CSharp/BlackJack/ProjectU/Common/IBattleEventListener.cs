using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleEventListener
{
	void OnPreCutsceneStart(Battle4CutScene p1);

	void OnPreCutsceneEnd();

	void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> p1);

	void OnTeamFormationSetupStart(BattleTeamPlayer p1);

	void OnActorFormationSetup(BattleActorBase p1, Grid2D p2);

	void OnActorFormationMove(BattleActorBase p1, Grid2D p2);

	void OnActorFormationExchangePose(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4);

	void OnActorFormationRemove(BattleActorBase p1);

	void OnFaBaoActorFormationSetup(BattleActorFaBao p1);

	void OnFaBaoActorFormationRemove(BattleActorFaBao p1);

	void OnReInforceActorFormationSetup(ControllerId p1, int p2, int p3, int p4);

	void OnReInforceActorFormationRemove(ControllerId p1, int p2, int p3, int p4);

	void OnReInforceActorFormationMove(ControllerId p1, int p2, int p3, int p4, int p5);

	void OnActorSkillChange(int p1, SkillTypeEnum p2, int p3, bool p4);

	void OnActorTakeOnJewelry(int p1, CharacterEquipType p2, int p3);

	void OnActorTakeDownJewelry(int p1, CharacterEquipType p2);

	void OnActorWeaponSoulUpdate(int p1);

	void OnActorEnterBattle(BattleActorChar p1);

	void OnActorSwapSkill(int p1, SkillTypeEnum p2, int p3, int p4, int p5);

	void OnTeamFormationSetupEnd(BattleTeamPlayer p1);

	void OnTeamCancelFormationSetup(BattleTeamPlayer p1);

	void OnTeamFormationConfirmTimeOut(ControllerId p1);

	void OnTeamFormationTimeOutGiveUp(ControllerId p1);

	void OnFormationSetupEnd();

	void OnAllPlayerGetReady();

	void OnBattleStart(bool p1);

	void OnBattleTurnStarting(bool p1);

	void OnBattleCampActionStarting(BattleCamp p1, bool p2);

	void OnBattleTeamActiving(BattleTeamBase p1, bool p2);

	void OnTeamTurnStarting(BattleTeamBase p1, BattleTeamType p2, bool p3);

	void OnTeamTurnStarted(BattleTeamBase p1);

	void OnFireEventOnActorExtraMove(BattleActorBase p1);

	void OnBattleTurnEnding(bool p1);

	void OnTeamTurnTimeOut(BattleTeamBase p1);

	void OnTeamTurnEnd(BattleTeamBase p1);

	void OnTeamTurnEnding(BattleTeamBase p1, bool p2);

	void OnActorAction(List<ActionProcess> p1);

	void OnWaitInput(BattleTeamBase p1);

	void OnTeamInputTimeOut(BattleTeamPlayer p1);

	void OnTeamTrusteeshipStatusChange(BattleTeamPlayer p1);

	void OnBattleCtxParamChange(int p1, int p2);

	void OnBattleEnding(BattleRecord p1, bool p2);

	void OnBattleEnd(BattleRecord p1);

	void OnPostCutsceneStart(Battle4CutScene p1);

	void OnPostCutsceneEnd();

	void OnBattleFinalize(BattleRecord p1);

	void OnBattleRebuildBegin();

	void OnBattleRebuildEnd();

	void OnBattleRebuildFail();

	void _0024Ygd(ControllerId p1, bool p2);

	void _0024zgd(BattleCamp p1, bool p2);

	void _0024Zgd(ControllerId p1, bool p2);

	void OnBattleSetAssist(ControllerId p1, int p2);

	void OnBanPickSetupStart();

	void OnBanPickSequenceStart(ControllerId p1, int p2, int p3, long p4);

	void OnBanPickSequenceEnd(ControllerId p1, int p2, List<int> p3);

	void OnBanPickSetupEnd();

	void OnPrePick(ControllerId p1, int p2, List<int> p3);

	void OnSetFirstAction(ControllerId p1);

	void OnUpdatePrepareTeam(ControllerId p1, List<int> p2);

	void OnSetFirstActionBegin(long p1);

	void OnUpdatePrepareTeamBegin(long p1);

	void OnStartTeamQuitVote(ControllerId p1);

	void OnJoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2);

	void OnNotifyTeamQuitVoteResult(bool p1, TeamQuitVoteInfo p2);

	void OnSkipReplayEnd();

	void OnPutCardIntoHand(ControllerId p1, BattleSouShenCard p2);

	void OnPutCardIntoCemetery(ControllerId p1, BattleSouShenCard p2);

	void OnPopSelectBuf(int p1, List<int> p2);
}
