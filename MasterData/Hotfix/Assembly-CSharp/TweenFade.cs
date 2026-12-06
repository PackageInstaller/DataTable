using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TweenFade : TweenMono
{
	public Transform changeTrans;

	public float from;

	public float to = 1f;

	public bool toOriginal = true;

	public bool hideAlphaWhenAwake;

	public bool recursiveFade = true;

	private Image[] LKDBCPPOCCB;

	private Text[] MNMINFNMGCM;

	private CanvasGroup[] LCBIJFLNNJA;

	private bool NBPMOABNJGI;

	public override void OFCHJEBIIKP()
	{
	}

	public TweenFade EAPJJGLOPOC(bool NBPMOABNJGI)
	{
		this.NBPMOABNJGI = NBPMOABNJGI;
		return this;
	}

	public override void PADJHECFOCO()
	{
		if (changeTrans == null)
		{
			return;
		}
		if (LKDBCPPOCCB != null)
		{
			for (int i = 0; i < LKDBCPPOCCB.Length; i++)
			{
				Image image = LKDBCPPOCCB[i];
				float a = to;
				if (toOriginal)
				{
					DOTween.Complete(image);
					a = image.color.a;
				}
				if (ApplyFrom)
				{
					image.color = new Color(image.color.r, image.color.g, image.color.b, from);
				}
				Tweener t = image.DOFade(a, duration).SetEase(easeType).SetDelay(delay)
					.SetLoops(loop, looptype)
					.SetAutoKill(autoKillOnCompletion: true)
					.Pause();
				if (PlayForward)
				{
					t.PlayForward();
				}
				else
				{
					t.PlayBackwards();
				}
			}
		}
		if (MNMINFNMGCM != null)
		{
			for (int j = 0; j < MNMINFNMGCM.Length; j++)
			{
				Text text = MNMINFNMGCM[j];
				float a2 = to;
				if (toOriginal)
				{
					DOTween.Complete(text);
					a2 = text.color.a;
				}
				if (ApplyFrom)
				{
					text.color = new Color(text.color.r, text.color.g, text.color.b, from);
				}
				Tweener t2 = text.DOFade(a2, duration).SetEase(easeType).SetDelay(delay)
					.SetLoops(loop, looptype)
					.SetAutoKill(autoKillOnCompletion: true)
					.Pause();
				if (PlayForward)
				{
					t2.PlayForward();
				}
				else
				{
					t2.PlayBackwards();
				}
			}
		}
		if (LCBIJFLNNJA == null)
		{
			return;
		}
		for (int k = 0; k < LCBIJFLNNJA.Length; k++)
		{
			CanvasGroup canvasGroup = LCBIJFLNNJA[k];
			float alpha = to;
			if (toOriginal)
			{
				DOTween.Complete(canvasGroup);
				alpha = canvasGroup.alpha;
			}
			if (ApplyFrom)
			{
				canvasGroup.alpha = from;
			}
			Tweener t3 = canvasGroup.DOFade(alpha, duration).SetEase(easeType).SetDelay(delay)
				.SetLoops(loop, looptype)
				.SetAutoKill(autoKillOnCompletion: true)
				.Pause();
			if (PlayForward)
			{
				t3.PlayForward();
			}
			else
			{
				t3.PlayBackwards();
			}
		}
	}

	public override void ANGLPNEHDMB()
	{
		if (LKDBCPPOCCB != null)
		{
			for (int i = 0; i < LKDBCPPOCCB.Length; i++)
			{
				DOTween.Kill(LKDBCPPOCCB[i]);
			}
		}
		if (MNMINFNMGCM != null)
		{
			for (int j = 0; j < MNMINFNMGCM.Length; j++)
			{
				DOTween.Kill(MNMINFNMGCM[j]);
			}
		}
		if (LCBIJFLNNJA != null)
		{
			for (int k = 0; k < LCBIJFLNNJA.Length; k++)
			{
				DOTween.Kill(LCBIJFLNNJA[k]);
			}
		}
	}

	public override void HBGHGKJEBNF()
	{
		if (LKDBCPPOCCB != null)
		{
			for (int i = 0; i < LKDBCPPOCCB.Length; i++)
			{
				DOTween.Restart(LKDBCPPOCCB[i]);
			}
		}
		if (MNMINFNMGCM != null)
		{
			for (int j = 0; j < MNMINFNMGCM.Length; j++)
			{
				DOTween.Restart(MNMINFNMGCM[j]);
			}
		}
		if (LCBIJFLNNJA != null)
		{
			for (int k = 0; k < LCBIJFLNNJA.Length; k++)
			{
				DOTween.Restart(LCBIJFLNNJA[k]);
			}
		}
	}

	public override void NPDMGKJOMDO()
	{
		if (recursiveFade)
		{
			LKDBCPPOCCB = changeTrans.GetComponentsInChildren<Image>(includeInactive: true);
			MNMINFNMGCM = changeTrans.GetComponentsInChildren<Text>(includeInactive: true);
			LCBIJFLNNJA = changeTrans.GetComponentsInChildren<CanvasGroup>(includeInactive: true);
		}
		else
		{
			Image component = changeTrans.GetComponent<Image>();
			if (component != null)
			{
				LKDBCPPOCCB = new Image[1] { component };
			}
			Text component2 = changeTrans.GetComponent<Text>();
			if (component2 != null)
			{
				MNMINFNMGCM = new Text[1] { component2 };
			}
			CanvasGroup component3 = changeTrans.GetComponent<CanvasGroup>();
			if (component3 != null)
			{
				LCBIJFLNNJA = new CanvasGroup[1] { component3 };
			}
		}
		if (hideAlphaWhenAwake)
		{
			for (int i = 0; i < LKDBCPPOCCB.Length; i++)
			{
				Image image = LKDBCPPOCCB[i];
				image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
			}
			for (int j = 0; j < MNMINFNMGCM.Length; j++)
			{
				Text text = MNMINFNMGCM[j];
				text.color = new Color(text.color.r, text.color.g, text.color.b, 0f);
			}
			for (int k = 0; k < LCBIJFLNNJA.Length; k++)
			{
				LCBIJFLNNJA[k].alpha = 0f;
			}
		}
	}

	public void LAOHAIGECEA(float BHPNAHLMIHE, bool GOHJBEEGJPE = false)
	{
		if (LKDBCPPOCCB != null)
		{
			for (int i = 0; i < LKDBCPPOCCB.Length; i++)
			{
				DOTween.Goto(LKDBCPPOCCB[i], BHPNAHLMIHE, GOHJBEEGJPE);
			}
		}
		if (MNMINFNMGCM != null)
		{
			for (int j = 0; j < MNMINFNMGCM.Length; j++)
			{
				DOTween.Goto(MNMINFNMGCM[j], BHPNAHLMIHE, GOHJBEEGJPE);
			}
		}
		if (LCBIJFLNNJA != null)
		{
			for (int k = 0; k < LCBIJFLNNJA.Length; k++)
			{
				DOTween.Goto(LCBIJFLNNJA[k], BHPNAHLMIHE, GOHJBEEGJPE);
			}
		}
	}
}
