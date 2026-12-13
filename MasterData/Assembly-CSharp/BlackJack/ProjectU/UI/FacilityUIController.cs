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

	public void ShowFacilityInfo(List<BattleActorChar> _1)
	{
		ShowingEnclosure = null;
		m_hasFacilityShow = false;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (m_facilitites.Count <= i)
			{
				FacilityItemUIController item = GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform));
				m_facilitites.Add(item);
			}
			m_facilitites.get_Item(i).gameObject.SetActiveSafely(_1: true);
			m_facilitites.get_Item(i).ShowActor(_1.get_Item(i));
			m_hasFacilityShow = true;
		}
	}

	public void ShowFacilityInfo(ConfigDataFacilitieStateInfo _1)
	{
		ShowingEnclosure = null;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(_1: false);
		}
		if (m_facilitites.Count <= 0)
		{
			FacilityItemUIController item = GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform));
			m_facilitites.Add(item);
		}
		m_facilitites.get_Item(0).gameObject.SetActiveSafely(_1: true);
		m_facilitites.get_Item(0).ShowFacilityInfo(ConfigDataUtils._0024kGb(_1.NameDescStrKey), ConfigDataUtils._0024kGb(_1.BuffDescStrKey));
		m_hasFacilityShow = true;
	}

	public void ShowFacilityInfo(ConfigDataGroundBufInfo _1)
	{
		ShowingEnclosure = null;
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(_1: false);
		}
		if (m_facilitites.Count <= 0)
		{
			FacilityItemUIController item = GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform));
			m_facilitites.Add(item);
		}
		m_facilitites.get_Item(0).gameObject.SetActiveSafely(_1: true);
		m_facilitites.get_Item(0).ShowFacilityInfo(ConfigDataUtils._0024kGb(_1.NameDescStrKey), ConfigDataUtils._0024kGb(_1.BuffDescStrKey));
		m_hasFacilityShow = true;
	}

	public void ShowEnclosureInfo(BattleActorEnclosureBuf _1, ConfigDataEnclosureBufLevelInfo _1, int _1)
	{
		HideFacilityInfo();
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (FacilityItemUIController facilitite in m_facilitites)
		{
			facilitite.gameObject.SetActiveSafely(_1: false);
		}
		if (m_facilitites.Count == 0)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_facilityUIPrefab, m_facilityParent.transform);
			m_facilitites.Add(GameObjectUtility.AddControllerToGameObject<FacilityItemUIController>(gameObject));
		}
		m_facilitites.get_Item(0).gameObject.SetActiveSafely(_1: true);
		m_facilitites.get_Item(0).ShowEnclosureInfo(_1, _1, _1);
		ShowingEnclosure = _1;
		m_hasFacilityShow = true;
	}
}
