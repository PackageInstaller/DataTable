using System;
using UnityEngine;

public class FreezeEffect9Ctrl : HotBehaviour
{
	public GameObject freezeEffectObj1;

	public GameObject freezeEffectObj2;

	public GameObject brokenEffect;

	private int effectBrokenStep;

	public void Init()
	{
		effectBrokenStep = 0;
		freezeEffectObj1.SetActive(value: true);
		freezeEffectObj2.SetActive(value: true);
	}

	public void ProcessBrokenSteps(float timer, float duration)
	{
		try
		{
			if (timer >= duration * 1f)
			{
				effectBrokenStep++;
				ProcessBrokenStep3();
			}
			else if (effectBrokenStep == 0 && (double)timer >= (double)duration * 0.7)
			{
				effectBrokenStep++;
				ProcessBrokenStep1();
			}
			else if (effectBrokenStep == 1 && (double)timer >= (double)duration * 0.8)
			{
				effectBrokenStep++;
				ProcessBrokenStep2();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	private void ProcessBrokenStep1()
	{
	}

	private void ProcessBrokenStep2()
	{
		freezeEffectObj1.SetActive(value: false);
	}

	private void ProcessBrokenStep3()
	{
		freezeEffectObj2.SetActive(value: false);
		GameObject gameObject = UnityEngine.Object.Instantiate(brokenEffect);
		gameObject.transform.SetParent(MapCtrl.inst.DynamicObjsAnchor);
		gameObject.transform.position = freezeEffectObj2.transform.position;
	}
}
