using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class FPSText : HotBehaviour
{
	private const float fpsInterval = 0.5f;

	private float timePassed;

	private int frameCount;

	private Text label;

	private static FPSText _inst;

	public static FPSText inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public static void Show()
	{
		if (!(_inst != null))
		{
			GameObject go = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.canvas_top.transform, "ScenePrefabs/MainScene/FPSText", -1, string.Empty, isSetSizeZero: true);
			(_inst = go.GetHotComponent<FPSText>()).Init();
		}
	}

	private void Init()
	{
		label = GetComponent<Text>();
		if (label == null)
		{
			throw new Exception("not find label");
		}
	}

	public override void Update()
	{
		frameCount++;
		timePassed += Time.unscaledDeltaTime;
		if (timePassed > 0.5f)
		{
			float textColor = (float)frameCount / timePassed;
			label.text = "FPS: " + textColor.ToString("#0.0");
			SetTextColor(textColor);
			timePassed = 0f;
			frameCount = 0;
		}
	}

	private void SetTextColor(float fps)
	{
		if (fps >= 40f)
		{
			label.color = Color.green;
		}
		else if (fps >= 24f)
		{
			label.color = Color.yellow;
		}
		else
		{
			label.color = Color.red;
		}
	}

	private void OnDestroy()
	{
		_inst = null;
	}
}
