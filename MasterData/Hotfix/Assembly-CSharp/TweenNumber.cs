using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TweenNumber : TweenMono
{
	public Text textChange;

	public int NumberFrom;

	public int NumberTo;

	public bool PlayOnEnable;

	public string NumberToString = "";

	public bool StringNnmber;

	public string suffix = string.Empty;

	private string KGNAAJBIHHA = "";

	public override void PADJHECFOCO()
	{
		if (textChange == null)
		{
			Debug.LogError($"numberto {NumberTo} numberfrom {NumberFrom} TweenNumber.textChange为空  请检查");
			return;
		}
		KGNAAJBIHHA = textChange.text;
		textChange.text = NumberFrom.ToString();
		if (StringNnmber)
		{
			_ = NumberToString;
		}
		else
		{
			NumberTo.ToString();
		}
		DOTween.To((float IMBDBDFDNLH) =>
		{
			textChange.text = Mathf.Floor(IMBDBDFDNLH) + suffix;
		}, NumberFrom, NumberTo, duration).SetEase(easeType).SetDelay(delay)
			.SetLoops(loop, looptype)
			.SetAutoKill(autoKillOnCompletion: true)
			.Play();
	}

	public override void NPDMGKJOMDO()
	{
		if (textChange == null)
		{
			textChange = transform.GetComponent<Text>();
		}
	}

	[CompilerGenerated]
	private void KMAMEPOOMCO(float IMBDBDFDNLH)
	{
		textChange.text = Mathf.Floor(IMBDBDFDNLH) + suffix;
	}

	protected void OnEnable()
	{
		if (PlayOnEnable)
		{
			PADJHECFOCO();
		}
	}

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(textChange);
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
