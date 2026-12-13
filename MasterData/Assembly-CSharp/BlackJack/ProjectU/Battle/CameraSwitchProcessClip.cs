using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CameraSwitchProcessClip : ProcessClip
{
	public bool isOwnerTeam;

	public static CameraSwitchProcessClip Create(bool _1)
	{
		CameraSwitchProcessClip cameraSwitchProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraSwitchProcessClip>();
		cameraSwitchProcessClip.isOwnerTeam = _1;
		return cameraSwitchProcessClip;
	}

	protected override void OnStartClip()
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.SwitchBattleCamera(isOwnerTeam);
		End();
	}
}
