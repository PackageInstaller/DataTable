using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_slpEffect : UIComponentBase
{
	public TweenPosition uiTween_effect;

	public Transform uiTrans_effectAdd;

	public bool IsOver { get; set; }

	public override void Reset()
	{
		IsOver = true;
		GLMisc.SetActive(uiTrans_effectAdd, in_enable: false);
		ParticleSystem componentInChildren = gameObject.GetComponentInChildren<ParticleSystem>();
		if (componentInChildren != null)
		{
			componentInChildren.Stop();
		}
	}

	public void Launch(int count, Vector3 from, Vector3 to, Vector3 dir)
	{
		GLMisc.SetActive(uiTrans_effectAdd, in_enable: true);
		ParticleSystem componentInChildren = gameObject.GetComponentInChildren<ParticleSystem>();
		if (componentInChildren != null)
		{
			componentInChildren.Emit(count);
		}
		uiTrans_effectAdd.Rotate(Vector3.forward, Vector3.Angle(Vector3.left, dir) + 180f);
		uiTween_effect.from = from;
		uiTween_effect.to = to;
		uiTween_effect.PlayForward();
		IsOver = false;
	}

	public void SetOver()
	{
		IsOver = true;
	}
}
