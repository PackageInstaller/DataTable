using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleMainUIController : UIControllerBase
{
	private CTriditionalStyleEntryInfo m_entryInfo;

	private List<CTriditionalStyleLevelItemUIController> m_levelItemUICtrls;

	private CTriditionalStyleEndLessLevelUIController m_endLessLevelUICtrl;

	private List<int> m_sortedLevels = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./Title/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./DownGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_endlessLevelItem;

	[AutoBind("./DownGroup/TeskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_taskBtn;

	[AutoBind("./DownGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./DownGroup/AssembleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peizhuangBtn;

	[AutoBind("./DownGroup/AssembleButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongTag;

	[AutoBind("./DownGroup/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level1Item;

	[AutoBind("./DownGroup/ItemGroup/Item (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level2Item;

	[AutoBind("./DownGroup/ItemGroup/Item (2)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level3Item;

	public Action ActionOnReturnBtnClick { get; set; }

	public Action ActionOnTaskClick { get; set; }

	public Action ActionOnRankingClick { get; set; }

	public Action ActionOnPeizhuangClick { get; set; }

	public Action<int> ActionOnLevelClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.AddClickListener(OnReturnBtnClick);
		m_explainBtn.AddClickListener(OnExplainClick);
		m_taskBtn.AddClickListener(OnTaskClick);
		m_rankBtn.AddClickListener(OnRankingClick);
		m_peizhuangBtn.AddClickListener(OnPeizhuangClick);
		CTriditionalStyleLevelItemUIController cTriditionalStyleLevelItemUIController = m_level1Item.AddPrefabController<CTriditionalStyleLevelItemUIController>();
		cTriditionalStyleLevelItemUIController.ActionOnLevelClick = OnLevelClick;
		CTriditionalStyleLevelItemUIController cTriditionalStyleLevelItemUIController2 = m_level2Item.AddPrefabController<CTriditionalStyleLevelItemUIController>();
		cTriditionalStyleLevelItemUIController2.ActionOnLevelClick = OnLevelClick;
		CTriditionalStyleLevelItemUIController cTriditionalStyleLevelItemUIController3 = m_level3Item.AddPrefabController<CTriditionalStyleLevelItemUIController>();
		cTriditionalStyleLevelItemUIController3.ActionOnLevelClick = OnLevelClick;
		m_levelItemUICtrls = new List<CTriditionalStyleLevelItemUIController> { cTriditionalStyleLevelItemUIController, cTriditionalStyleLevelItemUIController2, cTriditionalStyleLevelItemUIController3 };
		m_endLessLevelUICtrl = m_endlessLevelItem.AddPrefabController<CTriditionalStyleEndLessLevelUIController>();
		m_endLessLevelUICtrl.ActionOnLevelClick = OnLevelClick;
	}

	public void ShowUI(CTriditionalStyleEntryInfo p1, bool p2 = true)
	{
		m_entryInfo = p1;
		HashSet<int> levelIds = new HashSet<int>(p1.Config.LevelIds);
		HashSet<int> hashSet = new HashSet<int>(from keyValuePair in p1.LevelInfos
			where keyValuePair.Value.FirstPass
			select keyValuePair.Key);
		Dictionary<int, int> dictionary = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCTriditionalStyleLevelInfo()
			where levelIds.Contains(keyValuePair.Key)
			select keyValuePair).ToDictionary((KeyValuePair<int, ConfigDataCTriditionalStyleLevelInfo> keyValuePair) => keyValuePair.Key, (KeyValuePair<int, ConfigDataCTriditionalStyleLevelInfo> keyValuePair) => keyValuePair.Value.PreLevelId);
		m_sortedLevels = CTriditionalStyleUtil.SortLevels(dictionary);
		for (int num = 0; num < m_sortedLevels.Count; num++)
		{
			int p3 = num;
			int num2 = m_sortedLevels.get_Item(num);
			bool p4 = hashSet.Contains(num2) || hashSet.Contains(dictionary.get_Item(num2)) || dictionary.get_Item(num2) == 0;
			bool p5 = hashSet.Contains(num2);
			UpdateLevelState(p3, p4, p5);
		}
		m_chuanGongTag.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_CTriditionalStyle, p1.Config.ActivityID));
		m_mainState.SetToUIStateExtra("Show", !p2);
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void UpdateLevelState(int p1, bool p2, bool p3)
	{
		if (p1 >= m_sortedLevels.Count)
		{
			Debug.LogError($"levelIdx:{p1} m_sortedLevels.Count:{m_sortedLevels.Count}");
		}
		else if (p1 < m_levelItemUICtrls.Count)
		{
			m_levelItemUICtrls.get_Item(p1).UpdateInfo(m_sortedLevels.get_Item(p1), p2, p3);
		}
		else
		{
			m_endLessLevelUICtrl.UpdateInfo(m_sortedLevels.get_Item(p1), p2, m_entryInfo.InfinitTopDamage);
		}
	}

	private void OnExplainClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CTriditionalStyle);
	}

	private void OnReturnBtnClick()
	{
		ActionOnReturnBtnClick?.Invoke();
	}

	private void OnTaskClick()
	{
		ActionOnTaskClick?.Invoke();
	}

	private void OnRankingClick()
	{
		ActionOnRankingClick?.Invoke();
	}

	private void OnPeizhuangClick()
	{
		ActionOnPeizhuangClick?.Invoke();
	}

	private void OnLevelClick(int p1)
	{
		ActionOnLevelClick?.Invoke(p1);
	}
}
