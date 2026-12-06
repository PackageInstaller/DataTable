using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TweenImageSize : TweenMono
{
	public Image imageChange;

	public Vector2 from = new Vector2(0f, 0f);

	public Vector2 to = new Vector2(0f, 0f);

	private Vector2 EHJFIJGOLCG = new Vector2(0f, 0f);

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(imageChange.rectTransform);
	}

	public override void PADJHECFOCO()
	{
		if (ApplyFrom)
		{
			imageChange.rectTransform.sizeDelta = from;
		}
		if (PlayForward)
		{
			imageChange.rectTransform.DOSizeDelta(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayForward();
		}
		else
		{
			imageChange.rectTransform.DOSizeDelta(to, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.PlayBackwards();
		}
	}

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(imageChange.rectTransform);
	}

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(imageChange.rectTransform);
	}
}
