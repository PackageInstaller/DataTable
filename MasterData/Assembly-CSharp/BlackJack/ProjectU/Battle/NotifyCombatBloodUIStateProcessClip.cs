using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class NotifyCombatBloodUIStateProcessClip : ProcessClip
{
	public bool isOwnerTeam;

	public static NotifyCombatBloodUIStateProcessClip Create(bool _1)
	{
		NotifyCombatBloodUIStateProcessClip notifyCombatBloodUIStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<NotifyCombatBloodUIStateProcessClip>();
		notifyCombatBloodUIStateProcessClip.isOwnerTeam = _1;
		return notifyCombatBloodUIStateProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.CombatBloodPositionChange, isOwnerTeam);
		End();
	}
}
