using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FacilityUIController : UIControllerBase
{
	private readonly List<FacilityItemUIController> m_facilitites = new List<FacilityItemUIController>();

	private bool m_hasFacilityShow;

	[AutoBind("./FacilityContent", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_facilityParent;

	[AutoBind("./FacilityPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_facilityUIPrefab;

	public BattleActorEnclosureBuf ShowingEnclosure { get; private set; }

	public bool hasFacilityShow => m_hasFacilityShow;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonUIStateController component = m_facilityParent.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			bool flag = BattleCardGameHelper.IsCardGame();
			component.SetToUIStateExtra(flag ? "PVP" : "Normal");
		}
	}

	public void HideFacilityInfo()
	{
		ShowingEnclosure = null;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.HideFacilityInfo();
		}
		m_hasFacilityShow = false;
	}

	public void ShowFacilityInfo(List<BattleActorChar> p1)
	{
		ShowingEnclosure = null;
		m_hasFacilityShow = false;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (m_facilitites.Count <= i)
			{
				FacilityItemUIController item = GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform));
				m_facilitites.Add(item);
			}
			m_facilitites.get_Item(i).gameObject.SetActiveSafely(p2: true);
			m_facilitites.get_Item(i).ShowActor(p1.get_Item(i));
			m_hasFacilityShow = true;
		}
	}

	public void ShowFacilityInfo(ConfigDataFacilitieStateInfo p1)
	{
		ShowingEnclosure = null;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(p2: false);
		}
		if (m_facilitites.Count <= 0)
		{
			FacilityItemUIController item = GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform));
			m_facilitites.Add(item);
		}
		m_facilitites.get_Item(0).gameObject.SetActiveSafely(p2: true);
		m_facilitites.get_Item(0).ShowFacilityInfo(ConfigDataUtils._0024Shb(p1.NameDescStrKey), ConfigDataUtils._0024Shb(p1.BuffDescStrKey));
		m_hasFacilityShow = true;
	}

	public void ShowFacilityInfo(ConfigDataGroundBufInfo p1)
	{
		ShowingEnclosure = null;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(p2: false);
		}
		if (m_facilitites.Count <= 0)
		{
			FacilityItemUIController item = GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform));
			m_facilitites.Add(item);
		}
		m_facilitites.get_Item(0).gameObject.SetActiveSafely(p2: true);
		m_facilitites.get_Item(0).ShowFacilityInfo(ConfigDataUtils._0024Shb(p1.NameDescStrKey), ConfigDataUtils._0024Shb(p1.BuffDescStrKey));
		m_hasFacilityShow = true;
	}

	public void ShowEnclosureInfo(BattleActorEnclosureBuf p1, ConfigDataEnclosureBufLevelInfo p2, int p3)
	{
		HideFacilityInfo();
		if (p1 == null || p2 == null)
		{
			return;
		}
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(p2: false);
		}
		if (m_facilitites.Count == 0)
		{
			GameObject p4 = GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform);
			m_facilitites.Add(GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(p4));
		}
		m_facilitites.get_Item(0).gameObject.SetActiveSafely(p2: true);
		m_facilitites.get_Item(0).ShowEnclosureInfo(p1, p2, p3);
		ShowingEnclosure = p1;
		m_hasFacilityShow = true;
	}
}
