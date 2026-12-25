using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUnitInfoOneKeyUIController : MonoBehaviour, IInnerUpgradeUnitInfoUIController
{
	private int m_charId;

	private ConfigDataInnerPowerUnitInfo m_innerInfo;

	private List<ItemInfo> m_needItems = new List<ItemInfo>();

	public InnerUpgradeUnitInfoInnerUIController m_innerCtrl1;

	public InnerUpgradeUnitInfoInnerUIController m_innerCtrl2;

	public InnerUpgradeUnitMaterialUIController m_materialCtrl;

	public InnerUpgradeUnitResultUIController m_resultCtrl;

	public CanvasGroup m_canvasGroup;

	public CommonUIStateController m_stateCtrl;

	public OneKeyCompletionView m_oneKeyCompViewCtrl;

	public event Action<ItemInfo> EventOnNeedMaterialClick;

	public event Action<ConfigDataInnerPowerUnitInfo> EventOnConfirmBtnClick;

	private void Awake()
	{
		m_innerCtrl1 = transform.Find("MainRoot/DescGroup/WuNeiNameGroup/WuNeiName_1").gameObject.AddComponent<InnerUpgradeUnitInfoInnerUIController>();
		m_innerCtrl2 = transform.Find("MainRoot/DescGroup/WuNeiNameGroup/WuNeiName_2").gameObject.AddComponent<InnerUpgradeUnitInfoInnerUIController>();
		m_materialCtrl = transform.Find("MainRoot/RsualtGroupNew").gameObject.AddComponent<InnerUpgradeUnitMaterialUIController>();
		m_resultCtrl = transform.Find("MainRoot/DescGroup/ScrollRect").gameObject.AddComponent<InnerUpgradeUnitResultUIController>();
		m_canvasGroup = transform.Find("MainRoot").GetComponent<CanvasGroup>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_oneKeyCompViewCtrl = GameObjectUtility.AddControllerToGameObject<OneKeyCompletionView>(transform.Find("MainRoot/BuqiButton/ItemImage").gameObject);
		m_oneKeyCompViewCtrl.EventOneKeyCompletionDone += OnOnekeyCompButtonClick;
		m_materialCtrl.EventOnConfirmBtnClick += OnConfirmBtnClickCb;
		m_materialCtrl.EventOnNeedMaterialClick += OnNeedMaterialClickCb;
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, bool p3 = true, int p4 = 0)
	{
		m_charId = p1;
		m_innerInfo = p2;
		m_oneKeyCompViewCtrl.Hide();
		if (p3)
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p1, p2);
		int p5 = 0;
		ConfigDataInnerPowerUnitInfo firstUnactivedUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(p1, innerPowerBranch);
		m_needItems.Clear();
		GetNeedItemInfos(p1, p2, m_needItems, out p5);
		m_innerCtrl1.UpdateView(p1, firstUnactivedUnit, innerPowerBranch);
		m_innerCtrl2.UpdateView(p1, p2);
		m_materialCtrl.UpdateViewByOneKey(p1, p2, m_needItems, p5, m_oneKeyCompViewCtrl);
		m_resultCtrl.UpdateView(p1, p2);
	}

	public void Close()
	{
		if (!m_stateCtrl.CheckCurrentUIState("Close") && !(m_canvasGroup.alpha < float.Epsilon))
		{
			m_stateCtrl.SetToUIStateExtra("Close");
		}
	}

	public static void GetNeedItemInfos(int p1, ConfigDataInnerPowerUnitInfo p2, List<ItemInfo> p3, out int p4)
	{
		p4 = 0;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p1, p2);
		ConfigDataInnerPowerUnitInfo firstUnactivedUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(p1, innerPowerBranch);
		Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch) || firstUnactivedUnit == null || p2 == null)
		{
			return;
		}
		Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo> dictionary = charId2Infos.get_Item(p1);
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch);
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = list.get_Item(i);
			if (configDataInnerPowerUnitInfo.NeedCharLevel >= firstUnactivedUnit.NeedCharLevel && configDataInnerPowerUnitInfo.NeedCharLevel <= p2.NeedCharLevel)
			{
				RepeatedField<ItemInfo> collection = CommonFields.DefaultItemInfos;
				switch (innerPowerBranch)
				{
				case InnerPowerBranch.InnerPowerBranch_Main:
					collection = dictionary.get_Item(configDataInnerPowerUnitInfo.NeedCharLevel).MainNeedItems;
					break;
				case InnerPowerBranch.InnerPowerBranch_Support1:
					collection = dictionary.get_Item(configDataInnerPowerUnitInfo.NeedCharLevel).Support1NeedItems;
					break;
				case InnerPowerBranch.InnerPowerBranch_Support2:
					collection = dictionary.get_Item(configDataInnerPowerUnitInfo.NeedCharLevel).Support2NeedItems;
					break;
				}
				p4 += configDataInnerPowerUnitInfo.CostPointCount;
				p3.AddRange(collection);
			}
		}
		List<ItemInfo> collection2 = BagItemHelper._0024XmB(p3);
		p3.Clear();
		p3.AddRange(collection2);
	}

	private void OnNeedMaterialClickCb(CharacterInnerMatUIController p1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(p1.ItemInfo);
		}
	}

	private void OnConfirmBtnClickCb(ConfigDataInnerPowerUnitInfo p1)
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick(p1);
		}
	}

	private void OnOnekeyCompButtonClick(OneKeyCompletionView p1, int p2)
	{
		if (p2 == 0)
		{
			UpdateView(m_charId, m_innerInfo, p3: false);
		}
	}
}
