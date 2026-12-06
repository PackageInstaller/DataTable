using GameLogic.Helper;
using UnityEngine;

public class DEffect_PullDownList : MonoBehaviour
{
	public UIWidget widget;

	public Vector2 from;

	public Vector2 to;

	private void Awake()
	{
		Init();
	}

	public void Stretch()
	{
		if (!GLMisc.GetActive(gameObject))
		{
			GLMisc.SetActive(widget.gameObject, in_enable: true);
			if (!(widget == null))
			{
				TweenPosition.Begin(widget.gameObject, 0.2f, to);
				TweenAlpha.Begin(widget.gameObject, 0.2f, 1f);
			}
		}
	}

	public void Shrink()
	{
		if (!GLMisc.GetActive(gameObject))
		{
			return;
		}
		if (widget != null)
		{
			TweenPosition.Begin(widget.gameObject, 0.2f, from);
			TweenAlpha.Begin(widget.gameObject, 0.2f, 0f).SetOnFinished(() =>
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			});
		}
		else
		{
			GLMisc.SetActive(gameObject, in_enable: false);
		}
	}

	private void Init()
	{
		if (!(widget == null))
		{
			widget.transform.localPosition = from;
			widget.alpha = 0f;
		}
	}
}
