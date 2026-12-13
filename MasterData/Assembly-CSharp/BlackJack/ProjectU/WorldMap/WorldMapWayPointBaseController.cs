using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapWayPointBaseController : PrefabControllerBase, IPointerClickHandler, IEventSystemHandler
{
	protected WorldMapRegionController m_regionCtrl;

	protected WorldMapWayPointDes m_des;

	public WayPointInfo m_wayPointInfo;

	protected ConfigDataWayPointInfo m_configInfo;

	public WayPointState m_state;

	protected bool m_isShow = true;

	protected readonly Color m_colGrey = new Color(0.5882f, 0.5882f, 0.5882f, 1f);

	protected CommonUIStateController m_panelStateCtrl;

	protected Collider m_collider;

	public Transform m_praticleTransform;

	protected SpriteRenderer[] m_spRenderArr = new SpriteRenderer[0];

	protected MeshRenderer[] m_meshRenderArr = new MeshRenderer[0];

	protected Quaternion m_direction;

	protected Vector3 m_normal;

	public Camera m_mainCamera;

	protected bool m_needDir = true;

	private TextMesh m_textMesh;

	public WayPointCtrlType WayPointCtrlType { get; set; }

	public WayPointInfo WayPointInfo => m_wayPointInfo;

	public ConfigDataWayPointInfo WayPointConfig => m_configInfo;

	public WayPointState GetState => m_state;

	public Collider Collider => m_collider;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static WorldMapWayPointBaseController CreateWayPoint(WayPointInfo _1, WorldMapWayPointDes _1, WorldMapRegionController _1)
	{
		WorldMapWayPointBaseController worldMapWayPointBaseController = null;
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1.m_id);
		if (configDataWayPointInfo == null)
		{
			Debug.LogError("in CreateWayPoint error , get window error !");
			return null;
		}
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(WorldMapUtil.GetWayPointResByType(configDataWayPointInfo.WayPointType, WorldMapUtil.GetCurMapId()));
		if ((bool)resource)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(resource);
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			worldMapWayPointBaseController = GameObjectUtility.AddControllerToGameObject<WorldMapWayPointBaseController>(gameObject);
			worldMapWayPointBaseController.transform.SetParent(_1.transform, worldPositionStays: false);
			worldMapWayPointBaseController.transform.localPosition = Vector3.zero;
			worldMapWayPointBaseController.transform.localScale = Vector3.one;
			worldMapWayPointBaseController.transform.localRotation = Quaternion.identity;
			worldMapWayPointBaseController.m_des = _1;
			worldMapWayPointBaseController.Initialize(_1, _1);
		}
		return worldMapWayPointBaseController;
	}

	public virtual void Initialize(WayPointInfo _1, WorldMapRegionController _1)
	{
		m_wayPointInfo = _1;
		m_configInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_wayPointInfo.m_id);
		m_regionCtrl = _1;
		WayPointCtrlType = WayPointCtrlType.Normal;
		m_collider = GetComponentInChildren<Collider>(includeInactive: true);
		InitWayPointClick();
		if (m_collider != null)
		{
			m_collider.isTrigger = true;
		}
		m_panelStateCtrl = GetComponentInChildren<CommonUIStateController>(includeInactive: true);
		m_spRenderArr = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		m_meshRenderArr = GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		UIUtility.SetSortingOrder(gameObject, -2);
		SetStatus(_1.m_state);
		m_direction = Quaternion.FromToRotation(new Vector3(0f, 0f, 1f), m_normal);
	}

	public void UpdateInfoView(WayPointInfo _1)
	{
		m_wayPointInfo = _1;
		m_configInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_wayPointInfo.m_id);
		SetStatus(_1.m_state);
	}

	public virtual void SetStatus(WayPointState _1)
	{
		m_state = _1;
		bool flag = m_state != WayPointState.Hide;
		if (m_configInfo.WayPointType == WayPointType.WayPointType_Fortuitous)
		{
			if ((WorldMapUtil.GetHappeningEventIdOnWayPoint(m_configInfo.ID) > 0) & flag)
			{
				SetWayPointActice(_1: true);
			}
			else
			{
				SetWayPointActice(_1: false);
			}
		}
		else
		{
			SetWayPointActice(flag);
		}
		SetColor((m_state == WayPointState.Display) ? m_colGrey : Color.white);
		UpdateSpecialShow();
	}

	public void SetCanClick(bool _1)
	{
		if ((bool)m_collider)
		{
			m_collider.enabled = _1;
		}
	}

	public void SetColor(Color _1)
	{
		SpriteRenderer[] spRenderArr = m_spRenderArr;
		for (int i = 0; i < spRenderArr.Length; i++)
		{
			spRenderArr[i].color = _1;
		}
	}

	public void InitWayPointClick()
	{
		if (m_configInfo.WayPointType == WayPointType.WayPointType_Empty)
		{
			SetCanClick(_1: false);
		}
		else
		{
			SetCanClick(_1: true);
		}
	}

	protected void SetWayPointActice(bool _1)
	{
		m_isShow = _1;
		SpriteRenderer[] spRenderArr = m_spRenderArr;
		for (int i = 0; i < spRenderArr.Length; i++)
		{
			spRenderArr[i].enabled = _1;
		}
		MeshRenderer[] meshRenderArr = m_meshRenderArr;
		for (int i = 0; i < meshRenderArr.Length; i++)
		{
			meshRenderArr[i].enabled = _1;
		}
		if (m_collider != null)
		{
			m_collider.enabled = _1;
		}
	}

	public virtual void OnPointerClick(PointerEventData _1)
	{
		if (m_wayPointInfo != null && m_wayPointInfo.m_state >= WayPointState.Display && m_isShow)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.WolrdMap_OnRoadPointClick, m_wayPointInfo);
		}
	}

	public void ShowOrHidePositionText(bool _1)
	{
		if (m_textMesh == null)
		{
			GameObject gameObject = new GameObject("WayPointId_" + name);
			gameObject.transform.SetParent(base.gameObject.transform, worldPositionStays: false);
			gameObject.transform.localPosition = new Vector3(0f, 0.1f, 0f);
			gameObject.transform.eulerAngles = new Vector3(90f, 45f, 0f);
			m_textMesh = gameObject.AddComponent<TextMesh>();
			m_textMesh.characterSize = 0.2f;
			m_textMesh.anchor = TextAnchor.MiddleCenter;
			m_textMesh.alignment = TextAlignment.Center;
			m_textMesh.tabSize = 0f;
			m_textMesh.fontStyle = FontStyle.Bold;
			m_textMesh.color = Color.black;
			m_textMesh.text = WayPointInfo.m_id.ToString();
		}
		m_textMesh.SetActiveSafely(_1);
	}

	protected virtual void UpdateSpecialShow()
	{
		DeSpawnEffect();
		if (m_panelStateCtrl != null && m_isShow)
		{
			m_panelStateCtrl.SetToUIStateExtra("Normal");
		}
		int specialShowId = GetSpecialShowId();
		if (specialShowId != 0 && ConfigDataLoader.Instance.GetConfigDataWayPointSpecialShow(specialShowId) != null)
		{
			ConfigDataWayPointSpecialShow configDataWayPointSpecialShow = ConfigDataLoader.Instance.GetConfigDataWayPointSpecialShow(specialShowId);
			int cityEffectId = configDataWayPointSpecialShow.CityEffectId;
			if (m_panelStateCtrl != null && !string.IsNullOrEmpty(configDataWayPointSpecialShow.SmallStateName) && m_panelStateCtrl.GetUIStateDescByName(configDataWayPointSpecialShow.SmallStateName) != null)
			{
				m_panelStateCtrl.SetToUIStateExtra(configDataWayPointSpecialShow.SmallStateName);
			}
			if (cityEffectId != 0 && m_regionCtrl.GetRelateDescById(m_wayPointInfo.m_id) == null)
			{
				float y = (float)configDataWayPointSpecialShow.CityEffectSmallHeight / 100f;
				m_praticleTransform = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
				{
					EfxId = cityEffectId,
					Offset = new Vector3(0f, y, 0f),
					Parent = gameObject.transform
				});
			}
		}
	}

	public void DeSpawnEffect()
	{
		if (m_praticleTransform != null)
		{
			Singleton<ParticleManager>.Instance._0024zob(m_praticleTransform);
			m_praticleTransform = null;
		}
	}

	public int GetSpecialShowId()
	{
		int result = 0;
		if (m_state == WayPointState.Display || m_state == WayPointState.Unlock)
		{
			int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(m_wayPointInfo.m_id);
			if (happeningEventIdOnWayPoint != 0 && ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint) != null)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
				result = ((m_state == WayPointState.Display) ? configDataWayPointEventInfo.DisplayShowStateId : configDataWayPointEventInfo.UnLockShowStateId);
			}
		}
		else if (m_state == WayPointState.Completed)
		{
			IPointNode pointNode = m_playerContext.GamePlayer._0024RrD(m_wayPointInfo.m_id);
			if (pointNode != null)
			{
				int num = 0;
				foreach (IPointEvent item in pointNode._0024FFE())
				{
					if (item._0024TfE(0))
					{
						num = Math.Max(item._0024vfE().EventId, num);
					}
				}
				ConfigDataWayPointEventInfo configDataWayPointEventInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num);
				if (configDataWayPointEventInfo2 != null)
				{
					result = configDataWayPointEventInfo2.CompleteShowStateId;
				}
			}
		}
		else if (m_state == WayPointState.Hide)
		{
			result = m_wayPointInfo.Config.HideShowStateId;
		}
		return result;
	}

	public virtual Vector3 GetDescStayPoint()
	{
		return m_des.StayPoint.position;
	}

	public WayPointType GetWayPointFuncType()
	{
		return m_configInfo.WayPointType;
	}

	public void Tick()
	{
		OnTick();
	}

	protected virtual void OnTick()
	{
		if (m_mainCamera == null)
		{
			m_mainCamera = Camera.main;
		}
		if (m_mainCamera != null && m_needDir)
		{
			transform.rotation = m_mainCamera.transform.rotation * m_direction;
		}
	}
}
