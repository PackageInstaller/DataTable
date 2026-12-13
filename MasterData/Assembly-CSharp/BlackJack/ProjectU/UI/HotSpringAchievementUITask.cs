using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class HotSpringAchievementUITask(string _1) : CommonActivityAchievementUITask(typeof(HotSpringAchievementUITask).Name)
{
	public new const string TaskName = "HotSpringAchievementUITask";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonActivityAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025AchievementUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	public new static void StartUITask(UIIntent _1, MissionType _1, Action _1 = null, Action _1 = null, string _1 = null, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "HotSpringAchievementUITask");
		uIIntentReturnable.SetParam("type", _1);
		uIIntentReturnable.SetParam("pause", _1);
		uIIntentReturnable.SetParam("get", _1);
		uIIntentReturnable.SetParam("title", _1);
		uIIntentReturnable.SetParam("all", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is HotSpringAchievementUITask))
		{
			Debug.LogError("HotSpringAchievementUITask.StartUITask start fail");
		}
	}

	public new static void StartUITask(UIIntent _1, List<int> _1, Action _1 = null, Action _1 = null, string _1 = null, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "HotSpringAchievementUITask");
		uIIntentReturnable.SetParam("id", _1);
		uIIntentReturnable.SetParam("pause", _1);
		uIIntentReturnable.SetParam("get", _1);
		uIIntentReturnable.SetParam("title", _1);
		uIIntentReturnable.SetParam("all", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is HotSpringAchievementUITask))
		{
			Debug.LogError("HotSpringAchievementUITask.StartUITask start fail");
		}
	}
}
