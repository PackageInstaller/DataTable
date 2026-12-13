using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleEventListener
{
	void OnPreCutsceneStart(Battle4CutScene _1);

	void OnPreCutsceneEnd();

	void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> _1);

	void OnTeamFormationSetupStart(BattleTeamPlayer _1);

	void OnActorFormationSetup(BattleActorBase _1, Grid2D _1);

	void OnActorFormationMove(BattleActorBase _1, Grid2D _1);

	void OnActorFormationExchangePose(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1);

	void OnActorFormationRemove(BattleActorBase _1);

	void OnFaBaoActorFormationSetup(BattleActorFaBao _1);

	void OnFaBaoActorFormationRemove(BattleActorFaBao _1);

	void OnReInforceActorFormationSetup(ControllerId _1, int _1, int _1, int _1);

	void OnReInforceActorFormationRemove(ControllerId _1, int _1, int _1, int _1);

	void OnReInforceActorFormationMove(ControllerId _1, int _1, int _1, int _1, int _1);

	void OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1);

	void OnActorTakeOnJewelry(int _1, CharacterEquipType _1, int _1);

	void OnActorTakeDownJewelry(int _1, CharacterEquipType _1);

	void OnActorWeaponSoulUpdate(int _1);

	void OnActorEnterBattle(BattleActorChar _1);

	void OnActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1, int _1);

	void OnTeamFormationSetupEnd(BattleTeamPlayer _1);

	void OnTeamCancelFormationSetup(BattleTeamPlayer _1);

	void OnTeamFormationConfirmTimeOut(ControllerId _1);

	void OnTeamFormationTimeOutGiveUp(ControllerId _1);

	void OnFormationSetupEnd();

	void OnAllPlayerGetReady();

	void OnBattleStart(bool _1);

	void OnBattleTurnStarting(bool _1);

	void OnBattleCampActionStarting(BattleCamp _1, bool _1);

	void OnBattleTeamActiving(BattleTeamBase _1, bool _1);

	void OnTeamTurnStarting(BattleTeamBase _1, BattleTeamType _1, bool _1);

	void OnTeamTurnStarted(BattleTeamBase _1);

	void OnFireEventOnActorExtraMove(BattleActorBase _1);

	void OnBattleTurnEnding(bool _1);

	void OnTeamTurnTimeOut(BattleTeamBase _1);

	void OnTeamTurnEnd(BattleTeamBase _1);

	void OnTeamTurnEnding(BattleTeamBase _1, bool _1);

	void OnActorAction(List<ActionProcess> _1);

	void OnWaitInput(BattleTeamBase _1);

	void OnTeamInputTimeOut(BattleTeamPlayer _1);

	void OnTeamTrusteeshipStatusChange(BattleTeamPlayer _1);

	void OnBattleCtxParamChange(int _1, int _1);

	void OnBattleEnding(BattleRecord _1, bool _1);

	void OnBattleEnd(BattleRecord _1);

	void OnPostCutsceneStart(Battle4CutScene _1);

	void OnPostCutsceneEnd();

	void OnBattleFinalize(BattleRecord _1);

	void OnBattleRebuildBegin();

	void OnBattleRebuildEnd();

	void OnBattleRebuildFail();

	void _0024UAd(ControllerId _1, bool _1);

	void _0024vAd(BattleCamp _1, bool _1);

	void _0024VAd(ControllerId _1, bool _1);

	void OnBattleSetAssist(ControllerId _1, int _1);

	void OnBanPickSetupStart();

	void OnBanPickSequenceStart(ControllerId _1, int _1, int _1, long _1);

	void OnBanPickSequenceEnd(ControllerId _1, int _1, List<int> _1);

	void OnBanPickSetupEnd();

	void OnPrePick(ControllerId _1, int _1, List<int> _1);

	void OnSetFirstAction(ControllerId _1);

	void OnUpdatePrepareTeam(ControllerId _1, List<int> _1);

	void OnSetFirstActionBegin(long _1);

	void OnUpdatePrepareTeamBegin(long _1);

	void OnStartTeamQuitVote(ControllerId _1);

	void OnJoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1);

	void OnNotifyTeamQuitVoteResult(bool _1, TeamQuitVoteInfo _1);

	void OnSkipReplayEnd();

	void OnPutCardIntoHand(ControllerId _1, BattleSouShenCard _1);

	void OnPutCardIntoCemetery(ControllerId _1, BattleSouShenCard _1);

	void OnPopSelectBuf(int _1, List<int> _1);
}
