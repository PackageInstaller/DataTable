using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeLineUIController : MonoBehaviour
{
	private int m_charId;

	private InnerPowerBranch m_selectBranch;

	private GameObject m_innerItemPrefab;

	private GameObject m_3cSkillItemPrefab;

	private GameObject m_innerItemActiveEffect;

	private List<InnerUpgradeItemUIController> m_itemCtrls = new List<InnerUpgradeItemUIController>();

	public InnerPowerBranch Branch { get; private set; }

	public InnerPowerType PowerType { get; private set; }

	public List<InnerUpgradeItemUIController> ItemCtrls => m_itemCtrls;

	public InnerUpgradeDItemUIController ItemCenterCtrl { get; private set; }

	public InnerAwakenItemUIController ItemAwakenCtrl { get; private set; }

	public InnerReinforceItemUIController ItemReinforceCtrl { get; private set; }

	public event Action<ENInnerPipeLineMaskType, object> EventOnItemClick;

	public void SetLineItemPrefabs(GameObject p1, GameObject p2, GameObject p3)
	{
		m_innerItemPrefab = p1;
		m_3cSkillItemPrefab = p2;
		m_innerItemActiveEffect = p3;
	}

	public void UpdateView(InnerPowerBranch p1, InnerPowerType p2, int p3, InnerPowerBranch p4)
	{
		Branch = p1;
		PowerType = p2;
		m_charId = p3;
		m_selectBranch = p4;
		InitItemCtrls();
		UpdateItemCtrls();
	}

	private void InitItemCtrls()
	{
		if (m_itemCtrls.Count > 1)
		{
			return;
		}
		string[] array = new string[11]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11"
		};
		string n = "Center";
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = base.transform.Find(array[i]);
			if (!(null == transform))
			{
				InnerUpgradeItemUIController innerUpgradeItemUIController = GameObjectUtility.CreateObject(m_innerItemPrefab, transform).gameObject.AddComponent<InnerUpgradeItemUIController>();
				innerUpgradeItemUIController.m_innerItemActiveEffect = m_innerItemActiveEffect;
				innerUpgradeItemUIController.EventOnItemClick += OnItemClickCb;
				m_itemCtrls.Add(innerUpgradeItemUIController);
			}
		}
		Transform transform2 = base.transform.Find(n);
		if (null != transform2)
		{
			ItemCenterCtrl = transform2.gameObject.AddComponent<InnerUpgradeDItemUIController>();
			ItemCenterCtrl.m_innerItemActiveEffect = m_innerItemActiveEffect;
			ItemCenterCtrl.EventOnItemClick += OnItemClickCb;
		}
		string n2 = "3C";
		Transform transform3 = base.transform.Find(n2);
		if (null != transform3)
		{
			ItemAwakenCtrl = transform3.gameObject.AddComponent<InnerAwakenItemUIController>();
			ItemAwakenCtrl.EventOnItemClick += OnItemClickCb;
			ItemAwakenCtrl.m_3cSkillItemPrefab = m_3cSkillItemPrefab;
			ItemAwakenCtrl.m_innerItemActiveEffect = m_innerItemActiveEffect;
		}
		string n3 = "YuanXI";
		Transform transform4 = base.transform.Find(n3);
		if (null != transform4)
		{
			ItemReinforceCtrl = transform4.gameObject.AddComponent<InnerReinforceItemUIController>();
			ItemReinforceCtrl.EventOnItemClick += OnItemClickCb;
		}
	}

	private void UpdateItemCtrls()
	{
		List<ConfigDataInnerPowerUnitInfo> innerPowerUnitInfos = CharacterInnerUIUtil.GetInnerPowerUnitInfos(m_charId, Branch);
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).UpdateView(m_charId, (innerPowerUnitInfos.Count > i) ? innerPowerUnitInfos.get_Item(i) : null, m_selectBranch);
		}
		if (null != ItemCenterCtrl)
		{
			ItemCenterCtrl.UpdateView(m_charId, CharacterInnerUIUtil.GetInnerDSkill(m_charId, Branch), m_selectBranch);
		}
		if (null != ItemAwakenCtrl)
		{
			ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
			ItemAwakenCtrl.UpdateView(m_charId, configDataInnerPowerInfo?.AwakenUnit, m_selectBranch);
		}
		if (null != ItemReinforceCtrl)
		{
			ItemReinforceCtrl.UpdateView(m_charId);
		}
	}

	private void OnItemClickCb(ENInnerPipeLineMaskType p1, object p2)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1, p2);
		}
	}
}
