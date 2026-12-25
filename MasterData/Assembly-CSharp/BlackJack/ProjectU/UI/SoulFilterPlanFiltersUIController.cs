using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.Events;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanFiltersUIController : UIControllerBase
{
	public Action<SoulFilterPlanUIData> OnFilterChange;

	private Dictionary<SoulFilterPlanKey, List<ToggleEx>> m_dicFilterToggles;

	private Dictionary<Transform, List<SoulFilterPlanKey>> m_dicBigFilterToggles = new Dictionary<Transform, List<SoulFilterPlanKey>>();

	private bool m_disbleCallBack;

	[AutoBind("./SoulMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_soulMark;

	[AutoBind("./Rarity", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_sortToggleRoot;

	[AutoBind("./Part", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_partToggleRoot;

	[AutoBind("./Quality", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_qualityToggleRoot;

	[AutoBind("./LockStatus", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_lockStatusToggleRoot;

	[AutoBind("./DiscardStatus", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_discardStatusToggleRoot;

	[AutoBind("./SoulMarkStatus", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_markToggleRoot;

	[AutoBind("./Equipment", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_isEquippedToggleRoot;

	[AutoBind("./Special", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_specialBigRoot;

	[AutoBind("./Special/GuDing", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fixSoulToggleRoot;

	[AutoBind("./PropertiesFilter", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propBigRoot;

	[AutoBind("./PropertiesFilter/Wugong", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propPhyAttRoot;

	[AutoBind("./PropertiesFilter/Fagong", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propMagAttRoot;

	[AutoBind("./PropertiesFilter/Wulishanghai", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propPhyDmgRoot;

	[AutoBind("./PropertiesFilter/Fashushanghai", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propMagDmgRoot;

	[AutoBind("./PropertiesFilter/Wulichuantou", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propPhyIgnoreRoot;

	[AutoBind("./PropertiesFilter/Fashuchuantou", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propMagIgnoreRoot;

	[AutoBind("./PropertiesFilter/Wulimianshang", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propPhyDmgSubRoot;

	[AutoBind("./PropertiesFilter/Fashumianshang", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propMagDmgSubRoot;

	[AutoBind("./PropertiesFilter/Wufang", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propPhyDefRoot;

	[AutoBind("./PropertiesFilter/Fafang", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propMagDefRoot;

	[AutoBind("./PropertiesFilter/Qixue", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propHpRoot;

	[AutoBind("./PropertiesFilter/Baojilv", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propCrRateRoot;

	[AutoBind("./PropertiesFilter/Baojikangxing", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propCrResistRoot;

	[AutoBind("./PropertiesFilter/Fanjishanghai", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propFBDmgRoot;

	[AutoBind("./PropertiesFilter/Manzutiaojian", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propCountRoot;

	public SoulFilterPlanUIData FilterPlanData { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dicBigFilterToggles.set_Item(m_specialBigRoot, new List<SoulFilterPlanKey> { SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp });
		m_dicBigFilterToggles.set_Item(m_propBigRoot, new List<SoulFilterPlanKey>
		{
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagAtt,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyIgnore,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagIgnore,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmgSub,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmgSub,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDef,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDef,
			SoulFilterPlanKey.SoulFilterPlanKey_PropHp,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCrRate,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCrResist,
			SoulFilterPlanKey.SoulFilterPlanKey_PropFBDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCount
		});
		m_dicFilterToggles = new Dictionary<SoulFilterPlanKey, List<ToggleEx>>();
		List<SoulFilterPlanKey> list = new List<SoulFilterPlanKey>
		{
			SoulFilterPlanKey.SoulFilterPlanKey_Sort,
			SoulFilterPlanKey.SoulFilterPlanKey_Part,
			SoulFilterPlanKey.SoulFilterPlanKey_Rarity,
			SoulFilterPlanKey.SoulFilterPlanKey_Lock,
			SoulFilterPlanKey.SoulFilterPlanKey_Discard,
			SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel,
			SoulFilterPlanKey.SoulFilterPlanKey_Mark,
			SoulFilterPlanKey.SoulFilterPlanKey_Equip,
			SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagAtt,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyIgnore,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagIgnore,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmgSub,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmgSub,
			SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDef,
			SoulFilterPlanKey.SoulFilterPlanKey_PropMagDef,
			SoulFilterPlanKey.SoulFilterPlanKey_PropHp,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCrRate,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCrResist,
			SoulFilterPlanKey.SoulFilterPlanKey_PropFBDmg,
			SoulFilterPlanKey.SoulFilterPlanKey_PropCount
		};
		List<Transform> list2 = new List<Transform>
		{
			m_sortToggleRoot, m_partToggleRoot, m_qualityToggleRoot, m_lockStatusToggleRoot, m_discardStatusToggleRoot, m_soulMark, m_markToggleRoot, m_isEquippedToggleRoot, m_fixSoulToggleRoot, m_propPhyAttRoot,
			m_propMagAttRoot, m_propPhyDmgRoot, m_propMagDmgRoot, m_propPhyIgnoreRoot, m_propMagIgnoreRoot, m_propPhyDmgSubRoot, m_propMagDmgSubRoot, m_propPhyDefRoot, m_propMagDefRoot, m_propHpRoot,
			m_propCrRateRoot, m_propCrResistRoot, m_propFBDmgRoot, m_propCountRoot
		};
		for (int i = 0; i < list2.Count; i++)
		{
			SoulFilterPlanKey soulFilterPlanKey = list.get_Item(i);
			Transform transform = list2.get_Item(i);
			List<ToggleEx> list3 = new List<ToggleEx>();
			int num = 0;
			for (int j = 0; j < transform.childCount; j++)
			{
				SoulFilterPlanKey tmpFilterType = soulFilterPlanKey;
				ToggleEx component = transform.GetChild(j).GetComponent<ToggleEx>();
				if (null != component)
				{
					list3.Add(component);
					component.isOn = false;
					component.SetIsOn(p1: false);
					int idx = num;
					UnityAction<bool> call = (bool p1) =>
					{
						OnToggleValueChg(p1, tmpFilterType, idx);
					};
					component.onValueChanged.AddListener(call);
					num++;
				}
			}
			m_dicFilterToggles.set_Item(soulFilterPlanKey, list3);
		}
	}

	private void OnToggleValueChg(bool p1, SoulFilterPlanKey p2, int p3)
	{
		if (FilterPlanData == null || m_disbleCallBack)
		{
			return;
		}
		byte filterValueByIdx = SoulFilterPlanConstData.GetFilterValueByIdx(p3);
		bool flag = false;
		if ((!p1) ? FilterPlanData.RemoveFilterValue(p2, filterValueByIdx) : FilterPlanData.SetFilterValue(p2, filterValueByIdx))
		{
			Invoke("UpdateViewAfterToggleValueChg", 0.001f);
			if (OnFilterChange != null)
			{
				OnFilterChange(FilterPlanData);
			}
		}
	}

	private void UpdateViewAfterToggleValueChg()
	{
		UpdateView(FilterPlanData);
	}

	public void UpdateView(SoulFilterPlanUIData p1)
	{
		FilterPlanData = p1;
		if (p1 == null)
		{
			return;
		}
		m_disbleCallBack = true;
		foreach (KeyValuePair<Transform, List<SoulFilterPlanKey>> dicBigFilterToggle in m_dicBigFilterToggles)
		{
			bool p2 = false;
			foreach (SoulFilterPlanKey item in dicBigFilterToggle.Value)
			{
				if (p1.HaveFilterType(item))
				{
					p2 = true;
					break;
				}
			}
			dicBigFilterToggle.Key.SetActiveSafely(p2);
		}
		foreach (KeyValuePair<SoulFilterPlanKey, List<ToggleEx>> dicFilterToggle in m_dicFilterToggles)
		{
			Transform parent = dicFilterToggle.Value.get_Item(0).transform.parent;
			bool flag = p1.HaveFilterType(dicFilterToggle.Key);
			parent.SetActiveSafely(flag);
			if (flag)
			{
				for (int i = 0; i < dicFilterToggle.Value.Count; i++)
				{
					ToggleEx toggleEx = dicFilterToggle.Value.get_Item(i);
					toggleEx.isOn = p1.HaveFilterValue(p2: SoulFilterPlanConstData.GetFilterValueByIdx(i), p1: dicFilterToggle.Key);
					toggleEx.SetIsOn(toggleEx.isOn);
				}
			}
		}
		m_disbleCallBack = false;
	}

	public void SetInteractable(bool p1)
	{
		foreach (KeyValuePair<SoulFilterPlanKey, List<ToggleEx>> dicFilterToggle in m_dicFilterToggles)
		{
			for (int i = 0; i < dicFilterToggle.Value.Count; i++)
			{
				dicFilterToggle.Value.get_Item(i).interactable = p1;
			}
		}
	}

	public ToggleEx GetOnToggle(SoulFilterPlanKey p1)
	{
		if (FilterPlanData == null || !FilterPlanData.HaveFilterType(p1) || !m_dicFilterToggles.ContainsKey(p1))
		{
			return null;
		}
		List<ToggleEx> list = m_dicFilterToggles.get_Item(p1);
		for (int i = 0; i < list.Count; i++)
		{
			byte filterValueByIdx = SoulFilterPlanConstData.GetFilterValueByIdx(i);
			if (FilterPlanData.HaveFilterValue(p1, filterValueByIdx))
			{
				return list.get_Item(i);
			}
		}
		return null;
	}
}
