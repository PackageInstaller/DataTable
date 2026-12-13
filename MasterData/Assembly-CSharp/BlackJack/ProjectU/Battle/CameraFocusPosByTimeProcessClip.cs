using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class CameraFocusPosByTimeProcessClip : ProcessClip
{
	public Transform lookAtTrans;

	public Vector3 lookAtPos;

	public float extraTime;

	public float Time { get; set; }

	public bool ImmediatelyEnd { get; set; }

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		Vector3 vector = ((lookAtTrans != null) ? lookAtTrans.position : lookAtPos);
		float num = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPosByTime(vector, Time / 1000f);
		if (ImmediatelyEnd)
		{
			End();
		}
		else
		{
			DelayEnd(num + extraTime);
		}
	}

	private void Reset()
	{
		lookAtTrans = null;
		ImmediatelyEnd = false;
		extraTime = 0f;
		Time = -1f;
	}

	public override void OnFetch()
	{
		Reset();
		base.OnFetch();
	}

	public override void OnRelease()
	{
		Reset();
		base.OnRelease();
	}
}
