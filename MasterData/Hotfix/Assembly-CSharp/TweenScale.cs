using DG.Tweening;
using UnityEngine;

public class TweenScale : TweenMono
{
	public Transform transObject;

	public Vector3 from = new Vector3(0f, 0f, 0f);

	public Vector3 to = new Vector3(0f, 0f, 0f);

	private Transform NBDCJEFOPML;

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(transObject);
	}

	public override void PADJHECFOCO()
	{
		if (ApplyFrom)
		{
			transObject.transform.localScale = from;
		}
		if (PlayForward)
		{
			transObject.DOScale(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayForward();
		}
		else
		{
			transObject.DOScale(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayBackwards();
		}
	}

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(transObject);
	}

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(transObject);
	}

	public Tween EHEPEBBJODA()
	{
		return transObject.DOScale(to, duration).SetEase(easeType).SetDelay(delay)
			.SetLoops(loop, looptype);
	}
}
