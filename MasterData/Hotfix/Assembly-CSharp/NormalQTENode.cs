using System;
using Framework.Helper;
using UnityEngine;

public class NormalQTENode : QTENodeBase
{
	public Transform eff_appear;

	public Transform eff_sustain;

	public Transform eff_click;

	public override void InitParam(int posX, int posY)
	{
		base.InitParam(posX, posY);
		PlayEffect(eff_appear, Sustain);
	}

	private void Sustain()
	{
		PlayEffect(eff_sustain);
	}

	public void OnClick()
	{
		if (eff_sustain.childCount != 0)
		{
			ClearEffect(eff_sustain);
			PlayEffect(eff_click, Exit);
		}
	}

	public override void OnExit()
	{
		ClearEffect(eff_appear);
		ClearEffect(eff_sustain);
		ClearEffect(eff_click);
	}

	protected void PlayEffect(Transform parent, Action callback = null)
	{
		float num = 0f;
		if (parent != null)
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect("Prefab/Effect/Nani/" + parent.name, parent);
			if (commonEffect != null)
			{
				Misc.SetLayer(commonEffect.gameObject, parent.gameObject.layer);
				if (commonEffect.lifeTime > 0f)
				{
					num = commonEffect.lifeTime;
				}
			}
		}
		if (callback != null)
		{
			if (num == 0f)
			{
				callback();
			}
			else
			{
				GameTimer.CreateOnce(parent.name, num, null, callback);
			}
		}
	}

	protected void ClearEffect(Transform parent)
	{
		if (!(parent == null))
		{
			while (parent.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(parent.GetChild(0).gameObject);
			}
		}
	}
}
