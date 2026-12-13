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

	public static WorldMapPlayerController CreateMapPlayerController(int _1, Transform _1, WorldMapTaskBase _1)
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/WorldMap_Player.prefab");
		if (resource == null)
		{
			Debug.LogError("in CreateMapPlayerController , asset error !");
			return null;
		}
		WorldMapPlayerController worldMapPlayerController = GameObjectUtility.AddControllerToGameObject<WorldMapPlayerController>(GameObjectUtility.CreateObject(resource, _1).gameObject);
		worldMapPlayerController.Init(_1);
		return worldMapPlayerController;
	}

	protected virtual void Init(WorldMapTaskBase _1)
	{
		m_mapTask = _1;
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bWD();
		WorldMapWayPointBaseController wayPoint = _1.GetWayPoint(num);
		float num2 = 0.8f;
		gameObject.AddComponent<WorldMapBiliboard>();
		m_uiState = gameObject.GetComponent<CommonUIStateController>();
		transform.localScale = num2 * Vector3.one;
		UpdatePlayController(wayPoint);
	}

	public void UpdatePlayController(WorldMapWayPointBaseController _1)
	{
		SetIdleAnim();
		SetCapsuleEnable(_1: false);
		UpdatePlayerIcon();
		InitPlayerSortLayer();
		if ((bool)_1)
		{
			m_curStopWayPointId = _1.WayPointInfo.m_id;
			SetPositionImmediate(_1.GetDescStayPoint(), _1: true);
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
		string headSmallIconNameByHeadIcon = UIUtility.GetHeadSmallIconNameByHeadIcon(m_playerContext.GamePlayer._0024wiD());
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "PlayerIcon");
		if (gameObject != null)
		{
			SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.sprite = AssetUtility.GetSprite(headSmallIconNameByHeadIcon);
			}
		}
		headSmallIconNameByHeadIcon = UIUtility.GetHeadRarityPathByHeadIcon(m_playerContext.GamePlayer._0024wiD());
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

	public void MovePath(List<int> _1, Action _1 = null)
	{
		if (_1.Count == 0 || (_1.Count == 1 && _1.get_Item(0) == m_playerContext.GamePlayer._0024bWD()))
		{
			SetCapsuleEnable(_1: false);
			_1?.Invoke();
			return;
		}
		m_moveWayPoints.Clear();
		m_moveWayPoints = _1;
		m_tick = 0f;
		m_isMoving = true;
		SetWalkAnim();
		m_onMoveEnd = _1;
		UIUtility.SetSortingOrder(gameObject, 2);
		SetCapsuleEnable(_1: true);
		InitPlayerMovingSpeed();
	}

	public void TelePath(int _1, Action _1 = null)
	{
		m_isMoving = true;
		WorldMapWayPointBaseController wayPoint = m_mapTask.GetWayPoint(_1);
		if ((bool)wayPoint)
		{
			m_teleWayPointCtrl = wayPoint;
			m_onTeleEnd = _1;
			m_teleportAppearCountdown = 0.5f;
			m_teleportEndActionCountdown = 0f;
			AudioPlayUtility.PlaySoundIndependently("EFT_Teleport_1");
			PlayEff();
			SetVisible(_1: false);
			UIUtility.SetSortingOrder(gameObject, 2);
		}
		else
		{
			_1?.Invoke();
		}
	}

	public void SetPositionAndDirection(WayPointInfo _1, int _1)
	{
		WorldMapWayPointBaseController wayPoint = m_mapTask.GetWayPoint(_1.m_id);
		if ((bool)wayPoint)
		{
			SetPositionImmediate(wayPoint.GetDescStayPoint());
		}
		SetPlayerSortingOrder(_1.m_id);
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
					SetVisible(_1: true);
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
			bool  = false;
			Vector3 vector = m_posList.get_Item(0);
			if (MoveToDestStep(vector, ref ))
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
		SetPositionAndRotation(wayPoint.GetDescStayPoint(), Quaternion.identity, _1: true);
		OnFindDestEnd(m_moveWayPoints.get_Item(m_moveWayPoints.Count - 1));
	}

	private bool MoveToDestStep(Vector3 _1, ref bool _1)
	{
		bool result = false;
		_1 = false;
		Vector3 vector = _1 - transform.position;
		float num = Time.deltaTime * MoveSpeed;
		m_tick += Time.deltaTime;
		Vector3 normalized = vector.normalized;
		normalized *= num;
		Vector3 vector2 = transform.position + normalized;
		if (vector.sqrMagnitude > num * num)
		{
			SetPositionAndRotation(vector2, Quaternion.identity, _1: true);
			_1 = true;
		}
		else
		{
			SetPositionAndRotation(vector2, Quaternion.identity, _1: true);
			_1 = true;
			result = true;
		}
		return result;
	}

	private void SetPositionImmediate(Vector3 _1, bool _1 = false)
	{
		Quaternion quaternion = Quaternion.Euler(-15f, 180f, 0f);
		SetPositionAndRotation(_1, quaternion, _1: true);
	}

	private void SetPositionAndRotation(Vector3 _1, Quaternion _1, bool _1 = false)
	{
		transform.position = (_1 ? _1 : SceneUtility.GetPhysicsPosition(_1));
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

	private void SetCapsuleEnable(bool _1)
	{
		if ((bool)m_collider)
		{
			m_collider.enabled = _1;
		}
	}

	private void OnFindDestEnd(int _1)
	{
		SetCapsuleEnable(_1: false);
		m_isMoving = false;
		SetIdleAnim();
		if (m_onMoveEnd != null)
		{
			m_onMoveEnd();
		}
		m_onMoveEnd = null;
		SetPlayerSortingOrder(_1);
	}

	private void SetPlayerSortingOrder(int _1)
	{
		if (WorldMapUtil.GetHappeningEventIdOnWayPoint(_1) > 0 || _1 == m_playerContext.GamePlayer._0024KDD())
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

	private void SetVisible(bool _1)
	{
		m_isVisible = _1;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = _1;
		}
	}

	private void PlayEff()
	{
		Singleton<ParticleManager>.Instance._0024BOb(new EfxOptions
		{
			EfxId = 10000025,
			Offset = gameObject.transform.position,
			AutoRelease = true
		});
	}

	public void PlayStepSound(AnimationEvent _1)
	{
	}
}
