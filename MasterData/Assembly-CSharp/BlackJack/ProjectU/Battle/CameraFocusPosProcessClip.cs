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
		Vector3 vector = ((lookAtTrans != null) ? lookAtTrans.position : lookAtPos);
		if (isInstant)
		{
			End();
		}
		else if (ImmediatelyEnd)
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(vector, Speed, isInstant);
			End();
		}
		else
		{
			float num = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(vector, Speed, isInstant, End);
			timerId = Singleton<TimerManager>.Instance.Start(num, End);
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
