using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class DropdownUIEffect : MonoBehaviour
{
	public GameObject uiObj_bg;

	public GameObject uiObj_dropdownContent;

	public float duration = 0.3f;

	private static readonly Vector3 _foldScale = new Vector3(1f, 0f, 1f);

	public void Play(bool down)
	{
		Vector3 scaleTar = (down ? Vector3.one : _foldScale);
		Vector3 vector = (down ? _foldScale : Vector3.one);
		uiObj_bg.transform.localScale = vector;
		TweenScale tweenScale = TweenScale.Begin(uiObj_bg, duration, scaleTar);
		tweenScale.method = UITweener.Method.EaseInOut;
		tweenScale.from = vector;
		tweenScale.to = scaleTar;
		if (down)
		{
			tweenScale.SetOnFinished(() =>
			{
				uiObj_bg.transform.localScale = scaleTar;
				GLMisc.SetActive(uiObj_dropdownContent, in_enable: true);
			});
		}
		else
		{
			GLMisc.SetActive(uiObj_dropdownContent, in_enable: false);
			tweenScale.SetOnFinished(() =>
			{
				uiObj_bg.transform.localScale = scaleTar;
			});
		}
	}
}
