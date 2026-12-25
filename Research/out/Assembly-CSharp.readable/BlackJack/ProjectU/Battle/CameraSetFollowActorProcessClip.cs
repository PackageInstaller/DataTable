using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class CameraSetFollowActorProcessClip : ProcessClip
{
	public Transform transform;

	public CameraFollowMode mode;

	protected override void OnStartClip()
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(transform, mode);
		End();
	}
}
