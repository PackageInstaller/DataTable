using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class CameraFocusPosProcessClip : ProcessClip
{
	public Transform lookAtTrans;

	public Vector3 lookAtPos;

	public int timerId;

	public float Speed { get; set; }

	public bool ImmediatelyEnd { get; set; }

	protected override void OnStartClip()
	{
		Vector3 p = ((lookAtTrans != null) ? lookAtTrans.position : lookAtPos);
		if (isInstant)
		{
			End();
		}
		else if (ImmediatelyEnd)
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p, Speed, isInstant);
			End();
		}
		else
		{
			float p2 = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p, Speed, isInstant, End);
			timerId = Singleton<TimerManager>.Instance.Start(p2, End);
		}
	}

	protected override void OnEndClip()
	{
		base.OnEndClip();
		if (timerId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(timerId);
		}
	}

	public override void OnFetch()
	{
		lookAtTrans = null;
		ImmediatelyEnd = false;
		base.OnFetch();
	}

	public override void OnRelease()
	{
		lookAtTrans = null;
		ImmediatelyEnd = false;
		timerId = 0;
		base.OnRelease();
	}
}
