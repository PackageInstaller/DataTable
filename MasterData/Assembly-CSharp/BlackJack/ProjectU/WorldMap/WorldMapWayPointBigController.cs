using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapWayPointBigController : WorldMapWayPointBaseController
{
	public WorldMapWayPointRelateDesc m_relateDesc;

	public GameObject m_nameBg;

	public override void Initialize(WayPointInfo _1, WorldMapRegionController _1)
	{
		m_needDir = false;
		m_nameBg = UIUtility.FindChildGameObject(gameObject, "NameGroup");
		ShowWayPointName(_1: true);
		base.Initialize(_1, _1);
		WayPointCtrlType = WayPointCtrlType.Normal;
		SetWayPointCityNameorder(-1);
	}

	public override void SetStatus(WayPointState _1)
	{
		m_state = _1;
		bool isShow = m_state != WayPointState.Hide;
		m_isShow = isShow;
		UpdateWayPointStatus();
	}

	public void UpdateWayPointStatus()
	{
		ShowWayPointName(m_isShow);
		UpdateSpecialShow();
	}

	public void ShowWayPointName(bool _1)
	{
		if ((bool)m_nameBg)
		{
			m_nameBg.SetActiveSafely(_1);
		}
	}

	protected override void UpdateSpecialShow()
	{
		DeSpawnEffect();
		if ((bool)m_panelStateCtrl && m_isShow)
		{
			m_panelStateCtrl.SetToUIStateExtra("Normal");
		}
		int specialShowId = GetSpecialShowId();
		if (specialShowId != 0 && ConfigDataLoader.Instance.GetConfigDataWayPointSpecialShow(specialShowId) != null)
		{
			ConfigDataWayPointSpecialShow configDataWayPointSpecialShow = ConfigDataLoader.Instance.GetConfigDataWayPointSpecialShow(specialShowId);
			int cityEffectId = configDataWayPointSpecialShow.CityEffectId;
			if (m_panelStateCtrl != null && !string.IsNullOrEmpty(configDataWayPointSpecialShow.BigCityName) && m_panelStateCtrl.GetUIStateDescByName(configDataWayPointSpecialShow.BigCityName) != null)
			{
				m_panelStateCtrl.SetToUIStateExtra(configDataWayPointSpecialShow.BigCityName);
			}
			if (cityEffectId != 0)
			{
				float y = (float)configDataWayPointSpecialShow.CityEffectBigHeight / 100f;
				m_praticleTransform = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
				{
					EfxId = cityEffectId,
					Offset = new Vector3(0f, y, 0f),
					Parent = gameObject.transform
				});
			}
		}
	}

	protected void SetWayPointCityNameorder(int _1)
	{
		if (m_nameBg == null)
		{
			return;
		}
		TextMesh[] componentsInChildren = m_nameBg.GetComponentsInChildren<TextMesh>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer component = componentsInChildren[i].GetComponent<Renderer>();
			if ((bool)component)
			{
				component.sortingOrder = _1;
			}
		}
	}

	public override Vector3 GetDescStayPoint()
	{
		return transform.position;
	}
}
