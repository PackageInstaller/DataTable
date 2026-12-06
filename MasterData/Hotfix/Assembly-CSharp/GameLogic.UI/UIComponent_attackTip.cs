using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_attackTip : UIComponentBase
{
	private static readonly string ANIM_TIP_START = "AttackTipStart";

	public Animation uiAnim;

	public UIWidget uiWidget;

	public GameObject uiObj_tipNormal;

	public GameObject uiObj_tipForce;

	public override void Reset()
	{
		Hide();
		SwitchTip(isForce: false);
	}

	public void PlayAnim(bool play)
	{
		if (play)
		{
			uiAnim?.Play(ANIM_TIP_START, PlayMode.StopAll);
		}
		else
		{
			uiAnim?.Stop();
		}
	}

	public void Hide()
	{
		if (uiWidget != null)
		{
			uiWidget.alpha = 0f;
		}
	}

	public bool IsVisible()
	{
		return uiWidget.alpha > 0f;
	}

	public void UpdatePosition(Vector3 xyz, VecInt2 size)
	{
		if (transform == null)
		{
			Hide();
			return;
		}
		Vector3 localPosition = transform.localPosition;
		localPosition.x = (xyz.x - 0.5f) * (float)size.x;
		localPosition.y = (xyz.y - 0.5f) * (float)size.y;
		transform.localPosition = localPosition;
	}

	public void SwitchTip(bool isForce)
	{
		GLMisc.SetActive(uiObj_tipForce, isForce);
		GLMisc.SetActive(uiObj_tipNormal, !isForce);
	}
}
