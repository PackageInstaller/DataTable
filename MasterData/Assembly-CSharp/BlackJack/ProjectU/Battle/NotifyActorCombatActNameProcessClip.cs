using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class NotifyActorCombatActNameProcessClip : ProcessClip
{
	public bool isFriendTeam;

	public CombatActType type;

	public static NotifyActorCombatActNameProcessClip Create(CombatActType _1, bool _1)
	{
		NotifyActorCombatActNameProcessClip notifyActorCombatActNameProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<NotifyActorCombatActNameProcessClip>();
		notifyActorCombatActNameProcessClip.isFriendTeam = _1;
		notifyActorCombatActNameProcessClip.type = _1;
		return notifyActorCombatActNameProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.ActorInfo_OnCombatActName, type, isFriendTeam);
		End();
	}
}
