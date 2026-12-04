#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("是否离挡板过近", 0)]
[Category("行为树/推车")]
public class BTCT_CheckBotPayloadTooClose : BT_ConditionTask
{
	[Name("检查在或不在范围内", 0)]
	public float tooCloseDis = 1f;

	protected override bool OnCheck()
	{
		PayloadGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<PayloadGameModeComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		if (singletonComponent.OwnedTeamGroupId == 0 || singletonComponent.OwnedTeamGroupId == 999)
		{
			return false;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(Context.OwnerEntity);
		CombatActorInteract combatActor2 = PawnUtil.GetCombatActor<CombatActorInteract>(singletonComponent.GetScoreEntity(Context.AttachedEntityWorld, singletonComponent.OwnedTeamGroupId));
		return CheckInRadius(combatActor, combatActor2, tooCloseDis);
	}

	private bool CheckInRadius(CombatActor _centerActor, CombatActor _checkActor, float _radiusSqr, bool _log = false)
	{
		if (_centerActor == null || _checkActor == null)
		{
			return false;
		}
		if (_log)
		{
			Log.Error($"[Payload]CheckInRadius _centerActor : {_centerActor.AttachedEntity.ID} pos : 【{_centerActor.GetLogicPos()}】 _checkActor : {_checkActor.AttachedEntity.ID} pos : {_checkActor.GetLogicPos()} Dis : {math.sqrMagnitude(_centerActor.GetLogicPos() - _checkActor.GetLogicPos())} checkDis : {_radiusSqr}");
		}
		return math.sqrMagnitude(_centerActor.GetLogicPos() - _checkActor.GetLogicPos()) < _radiusSqr;
	}
}
