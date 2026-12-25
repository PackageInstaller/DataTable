using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class NotifyCombatBloodUIStateProcessClip : ProcessClip
{
	public bool isOwnerTeam;

	public static NotifyCombatBloodUIStateProcessClip Create(bool p1)
	{
		NotifyCombatBloodUIStateProcessClip notifyCombatBloodUIStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<NotifyCombatBloodUIStateProcessClip>();
		notifyCombatBloodUIStateProcessClip.isOwnerTeam = p1;
		return notifyCombatBloodUIStateProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.CombatBloodPositionChange, isOwnerTeam);
		End();
	}
}
