using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleUITaskShowActorBattleInfoProcessClip : ProcessClip
{
	public BattleActorInfo actorInfo1;

	public BattleActorInfo actorInfo2;

	public int skillId;

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024COb(EventID.CombatFlow_OnShowActorBattleInfo, actorInfo1, actorInfo2, skillId);
		End();
	}

	public override void OnRelease()
	{
		actorInfo1 = null;
		actorInfo2 = null;
		skillId = 0;
		base.OnRelease();
	}
}
