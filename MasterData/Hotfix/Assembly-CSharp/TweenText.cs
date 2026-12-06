using DG.Tweening;
using UnityEngine.UI;

public class TweenText : TweenMono
{
	public Text textChange;

	public new string ToString = "";

	public bool useNowString = true;

	public Tween EHEPEBBJODA()
	{
		return textChange.DOText(ToString, duration).SetEase(easeType).SetDelay(delay)
			.SetLoops(loop, looptype);
	}

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(textChange);
	}

	public void CNGKPGBFKCI()
	{
		DOTween.Kill(textChange, complete: true);
	}

	public override void PADJHECFOCO()
	{
		if (useNowString)
		{
			ToString = textChange.text;
		}
		textChange.text = "";
		textChange.DOText(ToString, duration).SetEase(easeType).SetDelay(delay)
			.SetLoops(loop, looptype)
			.SetAutoKill(autoKillOnCompletion: true)
			.Play();
	}

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(textChange);
	}

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(textChange);
	}
}
