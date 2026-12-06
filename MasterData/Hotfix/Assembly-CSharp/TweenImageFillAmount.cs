using DG.Tweening;
using UnityEngine.UI;

public class TweenImageFillAmount : TweenMono
{
	public Image imageChange;

	public float from;

	public float to = 1f;

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(imageChange);
	}

	public override void PADJHECFOCO()
	{
		if (ApplyFrom)
		{
			imageChange.fillAmount = from;
		}
		if (PlayForward)
		{
			imageChange.DOFillAmount(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayForward();
		}
		else
		{
			imageChange.DOFillAmount(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayBackwards();
		}
	}

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(imageChange);
	}

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(imageChange);
	}
}
