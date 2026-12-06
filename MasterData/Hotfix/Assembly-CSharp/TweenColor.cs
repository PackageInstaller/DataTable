using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TweenColor : TweenMono
{
	public Image imageChange;

	public Color from = new Color(1f, 1f, 1f, 1f);

	public Color to = new Color(1f, 1f, 1f, 1f);

	public bool PlayWhenStart;

	public bool PlayOnEnable;

	private bool NBPMOABNJGI;

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(imageChange);
	}

	public override void PADJHECFOCO()
	{
		if (ApplyFrom)
		{
			imageChange.color = from;
		}
		if (PlayForward)
		{
			imageChange.DOColor(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayForward();
		}
		else
		{
			imageChange.DOColor(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayBackwards();
		}
	}

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(imageChange);
	}

	public Tween EHEPEBBJODA()
	{
		return imageChange.DOColor(to, duration).SetEase(easeType).SetDelay(delay)
			.SetLoops(loop, looptype);
	}

	public TweenColor EAPJJGLOPOC(bool NBPMOABNJGI)
	{
		this.NBPMOABNJGI = NBPMOABNJGI;
		return this;
	}

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(imageChange);
	}
}
