using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

[RequireComponent(typeof(Animator))]
public class WorldMapPlayerController : PrefabControllerBase
{
	private float m_tick;

	private List<Vector3> m_posList = new List<Vector3>();

	private Action m_onMoveEnd;

	private Action m_onTeleEnd;

	private CommonUIStateController m_uiState;

	private WorldMapTaskBase m_mapTask;

	private List<int> m_moveWayPoints = new List<int>();

	public Vector3[] m_moveWayPointPos;

	[SerializeField]
	private float m_movingSpeed = 2f;

	[SerializeField]
	private bool m_isMoving;

	private const float WorldMapMoveStepTime = 1.2f;

	private float m_worldMapMoveTime = 1.2f;

	private Animator m_animator;

	private CapsuleCollider m_collider;

	private WorldMapWayPointBaseController m_teleWayPointCtrl;

	private float m_teleportAppearCountdown;

	private float m_teleportEndActionCountdown;

	public int m_curStopWayPointId;

	private bool m_isVisible;

	private int m_direction;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int Direction => m_direction;

	public float MoveSpeed => m_movingSpeed;

	public bool IsMoving => m_isMoving;

	private void Awake()
	{
		m_animator = GetComponentInChildren<Animator>();
		m_animator.applyRootMotion = true;
		m_collider = GetComponentInChildren<CapsuleCollider>();
	}

	public static WorldMapPlayerController CreateMapPlayerController(int p1, Transform p2, WorldMapTaskBase p3)
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/WorldMap_Player.prefab");
		if (resource == null)
		{
			Debug.LogError("in CreateMapPlayerController , asset error !");
			return null;
		}
		WorldMapPlayerController worldMapPlayerController = GameObjectUtility.AddControllerToGameObject<WorldMapPlayerController>(GameObjectUtility.CreateObject(resource, p2).gameObject);
		worldMapPlayerController.Init(p3);
		return worldMapPlayerController;
	}

	protected virtual void Init(WorldMapTaskBase p1)
	{
		m_mapTask = p1;
		int p2 = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024dXD();
		WorldMapWayPointBaseController wayPoint = p1.GetWayPoint(p2);
		float num = 0.8f;
		gameObject.AddComponent<WorldMapBiliboard>();
		m_uiState = gameObject.GetComponent<CommonUIStateController>();
		transform.localScale = num * Vector3.one;
		UpdatePlayController(wayPoint);
	}

	public void UpdatePlayController(WorldMapWayPointBaseController p1)
	{
		SetIdleAnim();
		SetCapsuleEnable(p1: false);
		UpdatePlayerIcon();
		InitPlayerSortLayer();
		if ((bool)p1)
		{
			m_curStopWayPointId = p1.WayPointInfo.m_id;
			SetPositionImmediate(p1.GetDescStayPoint(), p2: true);
			SetPlayerSortingOrder(m_curStopWayPointId);
		}
		else
		{
			UIUtility.SetSortingOrder(gameObject, 2);
			Debug.LogError("in WorldmapPlayerController, WorldMapWayPointBaseController is null! ");
		}
	}

	public virtual void UpdatePlayerIcon()
	{
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(m_playerContext.GamePlayer._0024yjD());
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "PlayerIcon");
		if (gameObject != null)
		{
			SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
			}
		}
		headSmallIconNameByHeadIcon = UIUtility.GetHeadRarityPathByHeadIcon(m_playerContext.GamePlayer._0024yjD());
		gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "PlayerBg");
		if (gameObject != null)
		{
			SpriteRenderer component2 = gameObject.GetComponent<SpriteRenderer>();
			if (component2 != null)
			{
				component2.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
			}
		}
	}

	public void MovePath(List<int> p1, Action p2 = null)
	{
		if (p1.Count == 0 || (p1.Count == 1 && p1.get_Item(0) == m_playerContext.GamePlayer._0024dXD()))
		{
			SetCapsuleEnable(p1: false);
			p2?.Invoke();
			return;
		}
		m_moveWayPoints.Clear();
		m_moveWayPoints = p1;
		m_tick = 0f;
		m_isMoving = true;
		SetWalkAnim();
		m_onMoveEnd = p2;
		UIUtility.SetSortingOrder(gameObject, 2);
		SetCapsuleEnable(p1: true);
		InitPlayerMovingSpeed();
	}

	public void TelePath(int p1, Action p2 = null)
	{
		m_isMoving = true;
		WorldMapWayPointBaseController wayPoint = m_mapTask.GetWayPoint(p1);
		if ((bool)wayPoint)
		{
			m_teleWayPointCtrl = wayPoint;
			m_onTeleEnd = p2;
			m_teleportAppearCountdown = 0.5f;
			m_teleportEndActionCountdown = 0f;
			AudioPlayUtility.PlaySoundIndependently("EFT_Teleport_1");
			PlayEff();
			SetVisible(p1: false);
			UIUtility.SetSortingOrder(gameObject, 2);
		}
		else
		{
			p2?.Invoke();
		}
	}

	public void SetPositionAndDirection(WayPointInfo p1, int p2)
	{
		WorldMapWayPointBaseController wayPoint = m_mapTask.GetWayPoint(p1.m_id);
		if ((bool)wayPoint)
		{
			SetPositionImmediate(wayPoint.GetDescStayPoint());
		}
		SetPlayerSortingOrder(p1.m_id);
	}

	private void Update()
	{
		if (!m_isMoving)
		{
			return;
		}
		if (m_teleWayPointCtrl != null)
		{
			if (m_teleportAppearCountdown > 0f)
			{
				m_teleportAppearCountdown -= Time.deltaTime;
				if (m_teleportAppearCountdown <= 0f)
				{
					m_teleportAppearCountdown = 0f;
					m_teleportEndActionCountdown = 0.7f;
					SetPositionImmediate(m_teleWayPointCtrl.GetDescStayPoint());
					SetVisible(p1: true);
					PlayEff();
				}
			}
			else if (m_teleportEndActionCountdown > 0f)
			{
				m_teleportEndActionCountdown -= Time.deltaTime;
				if (m_teleportEndActionCountdown <= 0f)
				{
					m_teleportEndActionCountdown = 0f;
					OnTeleDescEnd();
				}
			}
		}
		else
		{
			if (m_posList.Count <= 0)
			{
				return;
			}
			bool p = false;
			Vector3 p2 = m_posList.get_Item(0);
			if (MoveToDestStep(p2, ref p))
			{
				m_posList.RemoveAt(0);
				if (m_posList.Count == 0)
				{
					ReachEnd();
				}
			}
		}
	}

	private void ReachEnd()
	{
		m_isMoving = false;
		WorldMapWayPointBaseController wayPoint = m_mapTask.GetWayPoint(m_moveWayPoints.get_Item(m_moveWayPoints.Count - 1));
		SetPositionAndRotation(wayPoint.GetDescStayPoint(), Quaternion.identity, p3: true);
		OnFindDestEnd(m_moveWayPoints.get_Item(m_moveWayPoints.Count - 1));
	}

	private bool MoveToDestStep(Vector3 p1, ref bool p2)
	{
		bool result = false;
		p2 = false;
		Vector3 vector = p1 - transform.position;
		float num = Time.deltaTime * MoveSpeed;
		m_tick += Time.deltaTime;
		Vector3 normalized = vector.normalized;
		normalized *= num;
		Vector3 p3 = transform.position + normalized;
		if (vector.sqrMagnitude > num * num)
		{
			SetPositionAndRotation(p3, Quaternion.identity, p3: true);
			p2 = true;
		}
		else
		{
			SetPositionAndRotation(p3, Quaternion.identity, p3: true);
			p2 = true;
			result = true;
		}
		return result;
	}

	private void SetPositionImmediate(Vector3 p1, bool p2 = false)
	{
		Quaternion p3 = Quaternion.Euler(-15f, 180f, 0f);
		SetPositionAndRotation(p1, p3, p3: true);
	}

	private void SetPositionAndRotation(Vector3 p1, Quaternion p2, bool p3 = false)
	{
		transform.position = (p3 ? p1 : SceneUtility.GetPhysicsPosition(p1));
	}

	public void InitPlayerMovingSpeed()
	{
		m_tick = 0f;
		if (m_moveWayPoints.Count <= 1)
		{
			m_movingSpeed = 3.5f;
			return;
		}
		WorldMapWayPointBaseController wayPoint = m_mapTask.GetWayPoint(m_moveWayPoints.get_Item(0));
		Vector3 descStayPoint = wayPoint.GetDescStayPoint();
		wayPoint = m_mapTask.GetWayPoint(m_moveWayPoints.get_Item(m_moveWayPoints.Count - 1));
		float num = Vector3.Distance(wayPoint.GetDescStayPoint(), descStayPoint);
		m_worldMapMoveTime = num / 3.5f;
		m_worldMapMoveTime = ((m_worldMapMoveTime > 1.2f) ? m_worldMapMoveTime : 1.2f);
		m_movingSpeed = num / 1.2f;
		m_movingSpeed = ((m_movingSpeed > 3.5f) ? m_movingSpeed : 3.5f);
		for (int i = 0; i < m_moveWayPoints.Count; i++)
		{
			wayPoint = m_mapTask.GetWayPoint(m_moveWayPoints.get_Item(i));
			m_posList.Add(wayPoint.GetDescStayPoint());
		}
		m_moveWayPointPos = m_posList.ToArray();
		m_tick = 0f;
	}

	private void InitPlayerSortLayer()
	{
		SpriteRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingOrder = 2;
		}
	}

	private void SetWalkAnim()
	{
	}

	private void SetIdleAnim()
	{
		if ((bool)m_uiState)
		{
			m_uiState.SetToUIStateExtra("Standby");
		}
	}

	private void SetCapsuleEnable(bool p1)
	{
		if ((bool)m_collider)
		{
			m_collider.enabled = p1;
		}
	}

	private void OnFindDestEnd(int p1)
	{
		SetCapsuleEnable(p1: false);
		m_isMoving = false;
		SetIdleAnim();
		if (m_onMoveEnd != null)
		{
			m_onMoveEnd();
		}
		m_onMoveEnd = null;
		SetPlayerSortingOrder(p1);
	}

	private void SetPlayerSortingOrder(int p1)
	{
		if (WorldMapUtil.GetHappeningEventIdOnWayPoint(p1) > 0 || p1 == m_playerContext.GamePlayer._0024MED())
		{
			UIUtility.SetSortingOrder(gameObject, 2);
		}
		else
		{
			UIUtility.SetSortingOrder(gameObject, 0);
		}
	}

	private void OnTeleDescEnd()
	{
		m_isMoving = false;
		if (m_onTeleEnd != null)
		{
			m_onTeleEnd();
			m_onTeleEnd = null;
		}
		if (m_teleWayPointCtrl != null)
		{
			SetPlayerSortingOrder(m_teleWayPointCtrl.WayPointInfo.m_id);
		}
		m_teleWayPointCtrl = null;
	}

	private void SetVisible(bool p1)
	{
		m_isVisible = p1;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = p1;
		}
	}

	private void PlayEff()
	{
		Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
		{
			EfxId = 10000025,
			Offset = gameObject.transform.position,
			AutoRelease = true
		});
	}

	public void PlayStepSound(AnimationEvent p1)
	{
	}
}
