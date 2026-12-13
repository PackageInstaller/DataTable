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

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, bool _1 = true, int _1 = 0)
	{
		m_charId = _1;
		m_innerInfo = _1;
		m_oneKeyCompViewCtrl.Hide();
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, _1);
		int _2 = 0;
		ConfigDataInnerPowerUnitInfo firstUnactivedUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(_1, innerPowerBranch);
		m_needItems.Clear();
		GetNeedItemInfos(_1, _1, m_needItems, out _2);
		m_innerCtrl1.UpdateView(_1, firstUnactivedUnit, innerPowerBranch);
		m_innerCtrl2.UpdateView(_1, _1);
		m_materialCtrl.UpdateViewByOneKey(_1, _1, m_needItems, _2, m_oneKeyCompViewCtrl);
		m_resultCtrl.UpdateView(_1, _1);
	}

	public void Close()
	{
		if (!m_stateCtrl.CheckCurrentUIState("Close") && !(m_canvasGroup.alpha < float.Epsilon))
		{
			m_stateCtrl.SetToUIStateExtra("Close");
		}
	}

	public static void GetNeedItemInfos(int _1, ConfigDataInnerPowerUnitInfo _1, List<ItemInfo> _1, out int _1)
	{
		_1 = 0;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, _1);
		ConfigDataInnerPowerUnitInfo firstUnactivedUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(_1, innerPowerBranch);
		Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch) || firstUnactivedUnit == null || _1 == null)
		{
			return;
		}
		Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo> dictionary = charId2Infos.get_Item(_1);
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch);
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = list.get_Item(i);
			if (configDataInnerPowerUnitInfo.NeedCharLevel >= firstUnactivedUnit.NeedCharLevel && configDataInnerPowerUnitInfo.NeedCharLevel <= _1.NeedCharLevel)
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
				_1 += configDataInnerPowerUnitInfo.CostPointCount;
				_1.AddRange(collection);
			}
		}
		List<ItemInfo> collection2 = BagItemHelper._0024qKB(_1);
		_1.Clear();
		_1.AddRange(collection2);
	}

	private void OnNeedMaterialClickCb(CharacterInnerMatUIController _1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(_1.ItemInfo);
		}
	}

	private void OnConfirmBtnClickCb(ConfigDataInnerPowerUnitInfo _1)
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick(_1);
		}
	}

	private void OnOnekeyCompButtonClick(OneKeyCompletionView _1, int _1)
	{
		if (_1 == 0)
		{
			UpdateView(m_charId, m_innerInfo, false);
		}
	}
}
