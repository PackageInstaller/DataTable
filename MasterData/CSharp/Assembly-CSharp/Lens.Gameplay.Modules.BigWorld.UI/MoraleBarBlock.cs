using System;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class MoraleBarBlock : MonoBehaviour, IBlock
{
	public LImage playerMoraleBar;

	public LImage enemyMoraleBar;

	public RectTransform middleNode;

	private float barValue;

	private int playerMorale;

	private int enemyMorale;

	private static readonly int Percentages = Shader.PropertyToID("_percentages");

	private bool inited;

	private float targetMorale;

	private float currentMorale;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		barValue = -1f;
		inited = true;
		middleNode.rotation = Quaternion.identity;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
		if (WorldProxy.IsInitDone() && inited)
		{
			currentMorale = Mathf.Lerp(currentMorale, targetMorale, Time.deltaTime * 1.5f);
			_ = currentMorale;
			int num = 1;
			if (Math.Abs((float)num - barValue) > 0.001f)
			{
				barValue = num;
				int num2 = num;
				Mathf.Max(0, num2);
				playerMoraleBar.fillAmount = 0.35f + (float)num2 * 0.65f;
				float num3 = Mathf.Min((float)num2 + 0.1f * (float)num2, 1f);
				middleNode.localEulerAngles = new Vector3(0f, 0f, -33f + 176f * num3);
			}
		}
	}

	public void OnReset()
	{
	}

	void IBlock.Dispose()
	{
	}
}
