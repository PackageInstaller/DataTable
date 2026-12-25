using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTreeUICtrl : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsSkillTreePrefab.prefab";

	public Dictionary<int, FlopGameTalentTreeNodeView> m_nodeViewsDict = new Dictionary<int, FlopGameTalentTreeNodeView>(23);

	public List<FlopGameTalentTreeNodeView> m_nodeViewsList = new List<FlopGameTalentTreeNodeView>(23);

	public CommonCurrencyItemsUIController m_currencyItemsUICtrl;

	public List<int> m_currencyItemIds = new List<int>(1);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplain;

	[AutoBind("./Root/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Root/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_layout;

	[AutoBind("./Root/TopGroup/LevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./Root/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./Root/TopGroup/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currency1;

	public event Action<FlopGameTalentTreeNodeView> EventOnNodeViewClick;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameTalentTreeUICtrl] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeUICtrl] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeUICtrl] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameTalentTreeUICtrl] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitCurrencyViews();
		InitNodeViews();
		SetLevelText(string.Empty);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void InitCurrencyViews()
	{
		m_currencyItemIds.Clear();
		m_currencyItemIds.Add(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_TearlessGateTalentMaterial));
		m_currencyItemsUICtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyRoot);
	}

	public void InitNodeViews()
	{
		m_nodeViewsDict.Clear();
		m_nodeViewsList.Clear();
		foreach (KeyValuePair<int, ConfigDataTearlessGateFacultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFacultyInfo())
		{
			ConfigDataTearlessGateFacultyInfo value = item.Value;
			if (!string.IsNullOrEmpty(value.UIPath))
			{
				Transform transform = base.transform.Find(value.UIPath);
				if ((bool)transform)
				{
					FlopGameTalentTreeNodeView flopGameTalentTreeNodeView = GameObjectUtility.AddControllerToGameObject<FlopGameTalentTreeNodeView>(transform.gameObject);
					flopGameTalentTreeNodeView.InitData(value);
					flopGameTalentTreeNodeView.SetNodeViewClickListener(OnNodeViewClick);
					m_nodeViewsDict.Add(value.ID, flopGameTalentTreeNodeView);
					m_nodeViewsList.Add(flopGameTalentTreeNodeView);
				}
			}
		}
		FlopGameTalentTreeHelper.CheckNodeViewsCfg(m_layout);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetLevelText(string p1)
	{
		m_txtLevel.SetTextSafely(p1);
	}

	public void RefreshLevelLine(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataTearlessGateTalentTreeUILevelLine> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateTalentTreeUILevelLine())
		{
			ConfigDataTearlessGateTalentTreeUILevelLine value = item.Value;
			if (value == null || string.IsNullOrEmpty(value.UIPath))
			{
				continue;
			}
			Transform transform = base.transform.Find(value.UIPath);
			if (!transform)
			{
				continue;
			}
			CommonUIStateController component = transform.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				string text = ((p1 >= value.ID) ? value.LightStateName : value.GreyStateName);
				if (!string.IsNullOrEmpty(text))
				{
					component.SetToUIStateExtra(text);
				}
			}
		}
	}

	public void RefreshCurrency()
	{
		m_currencyItemsUICtrl.RefreshItems(m_currencyItemIds);
	}

	public FlopGameTalentTreeNodeView FindNodeViewById(int p1)
	{
		m_nodeViewsDict.TryGetValue(p1, out var value);
		return value;
	}

	public void OnNodeViewClick(UIControllerBase p1)
	{
		FlopGameTalentTreeNodeView flopGameTalentTreeNodeView = p1 as FlopGameTalentTreeNodeView;
		if ((bool)flopGameTalentTreeNodeView && EventOnNodeViewClick != null)
		{
			Log("Click node FacultyId " + flopGameTalentTreeNodeView.FacultyId);
			EventOnNodeViewClick(flopGameTalentTreeNodeView);
		}
	}
}
