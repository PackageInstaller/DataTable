using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class NotifyActorCombatActNameProcessClip : ProcessClip
{
	public bool isFriendTeam;

	public CombatActType type;

	public static NotifyActorCombatActNameProcessClip Create(CombatActType p1, bool p2)
	{
		NotifyActorCombatActNameProcessClip notifyActorCombatActNameProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<NotifyActorCombatActNameProcessClip>();
		notifyActorCombatActNameProcessClip.isFriendTeam = p2;
		notifyActorCombatActNameProcessClip.type = p1;
		return notifyActorCombatActNameProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.ActorInfo_OnCombatActName, type, isFriendTeam);
		End();
	}
}
