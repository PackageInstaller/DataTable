using DG.Tweening;
using UnityEngine;

public class TweenRotate : TweenMono
{
	public Transform transObject;

	public Vector3 from = new Vector3(0f, 0f, 0f);

	public Vector3 to = new Vector3(0f, 0f, 0f);

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(transObject);
	}

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(transObject);
	}

	public Tween EHEPEBBJODA()
	{
		return transObject.DORotate(to, duration).SetEase(easeType).SetDelay(delay)
			.SetLoops(loop, looptype);
	}

	public override void PADJHECFOCO()
	{
		if (ApplyFrom)
		{
			transObject.transform.localRotation = Quaternion.Euler(from.x, from.y, from.z);
		}
		if (PlayForward)
		{
			transObject.DORotate(to, duration, RotateMode.LocalAxisAdd).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayForward();
		}
		else
		{
			transObject.DORotate(to, duration, RotateMode.LocalAxisAdd).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayBackwards();
		}
	}

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(transObject);
	}
}
