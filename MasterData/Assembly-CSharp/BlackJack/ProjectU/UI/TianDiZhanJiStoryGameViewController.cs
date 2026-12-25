using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryGameViewController : UIControllerBase
{
	public Action<int> EventOnClickNpcBubble;

	public RectTransform m_goCacheRoot;

	public const string AnimName_Idle = "Idle";

	public const string AnimName_Run = "Run";

	private const float s_approachDis = 0.4f;

	private const float m_approachDisSqr = 0.16000001f;

	private float m_playerPosXInGameView = 0.3f;

	private float m_playerMoveDuration = 3f;

	private float m_viewFocusDuration = 1f;

	public float m_playerMoveSpeed = 180f;

	private float m_viewFocusTimer;

	private int m_nextPathIndex;

	private bool m_isPlaying;

	private bool m_isFocusing;

	private Action m_playEndCallback;

	private TianDiZhanJiStorySceneUIController m_currSceneCtrl;

	private TianDiZhanJiStoryPlayerUIController m_playerCtrl;

	private List<Vector2> m_playerMovePath = new List<Vector2>();

	private Dictionary<string, TianDiZhanJiStorySceneUIController> m_scenesDic = new Dictionary<string, TianDiZhanJiStorySceneUIController>();

	private Dictionary<int, TianDiZhanJiStoryNpcUIController> m_npcsDic = new Dictionary<int, TianDiZhanJiStoryNpcUIController>();

	private List<TianDiZhanJiStoryNpcUIController> m_npcCaches = new List<TianDiZhanJiStoryNpcUIController>();

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./ScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_viewport;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_contentRoot;

	public bool isPlaying => m_isPlaying;

	public TianDiZhanJiStorySceneUIController sceneCtrl => m_currSceneCtrl;

	public TianDiZhanJiStoryPlayerUIController playerCtrl => m_playerCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
		TianDiZhanJiStoryNpcUIController.EventOnClickBubble = OnEventNpcBubbleClick;
		m_contentRoot.pivot = new Vector2(0f, 1f);
		m_goCacheRoot = new GameObject("GoCache", typeof(RectTransform)).GetComponent<RectTransform>();
		m_goCacheRoot.SetParent(transform);
		m_goCacheRoot.localPosition = Vector3.zero;
		m_goCacheRoot.localScale = Vector3.one;
		m_goCacheRoot.localRotation = Quaternion.identity;
		m_goCacheRoot.gameObject.SetActive(value: false);
		m_playerCtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryPlayerUIController>(gameObject);
		m_playerCtrl.m_goCacheRoot = m_goCacheRoot;
	}

	public override void Clear()
	{
		m_scrollRect.onValueChanged.RemoveListener(OnScrollRectValueChanged);
		TianDiZhanJiStoryNpcUIController.EventOnClickBubble = null;
		m_playerCtrl.Clear();
		m_currSceneCtrl = null;
		foreach (KeyValuePair<string, TianDiZhanJiStorySceneUIController> item in m_scenesDic)
		{
			item.Value.Clear();
		}
		m_scenesDic.Clear();
		foreach (KeyValuePair<int, TianDiZhanJiStoryNpcUIController> item2 in m_npcsDic)
		{
			item2.Value.Clear();
		}
		m_npcsDic.Clear();
		foreach (TianDiZhanJiStoryNpcUIController npcCache in m_npcCaches)
		{
			npcCache.Clear();
		}
		m_npcCaches.Clear();
		base.Clear();
	}

	public void ChangeScene(string p1)
	{
		m_scrollRect.enabled = true;
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController ChangeScene Error. sceneName is null");
		}
		else
		{
			if (m_currSceneCtrl != null && m_currSceneCtrl.sceneName == p1)
			{
				return;
			}
			ReclaimAllNpc();
			ReclaimPlayer();
			foreach (KeyValuePair<string, TianDiZhanJiStorySceneUIController> item in m_scenesDic)
			{
				item.Value.SetActiveSafely(p2: false);
			}
			m_currSceneCtrl = LoadScene(p1);
			m_currSceneCtrl.SetActiveSafely(p2: true);
		}
	}

	public void LoadPlayer(string p1, int p2, int p3 = 1)
	{
		if ((bool)m_currSceneCtrl)
		{
			m_playerCtrl.ChangeActor(p1, m_currSceneCtrl.m_centerLayer);
		}
		else
		{
			m_playerCtrl.ChangeActor(p1, m_contentRoot);
		}
		if (!SetPlayerPos(p2, p3))
		{
			SetPlayerPos(new Vector2(200f, -125f), p3);
		}
		PlayPlayerAnim("Idle");
		m_isPlaying = false;
	}

	public void ReclaimPlayer()
	{
		m_isPlaying = false;
		if (m_playerCtrl.actor != null)
		{
			m_playerCtrl.ChangeActor(m_playerCtrl.actorName, m_goCacheRoot);
		}
	}

	public void PlayPlayerAnim(string p1)
	{
		m_playerCtrl.PlayAnim(p1);
	}

	public void PlayPlayerMove(int p1, int p2, int p3, Action p4)
	{
		m_playEndCallback = p4;
		if (m_currSceneCtrl == null || !m_currSceneCtrl.GetPath(p1, p2, p3, m_playerMovePath) || m_playerMovePath.Count < 1)
		{
			RaisePlayEndEvent();
			return;
		}
		m_currSceneCtrl.DrawPath(m_playerMovePath);
		m_playerCtrl.SetPos(m_playerMovePath.get_Item(0), GetStartDirection(m_playerMovePath, m_playerCtrl.GetDirection()));
		if (m_playerMovePath.Count == 1)
		{
			RaisePlayEndEvent();
			return;
		}
		if (m_playerCtrl.actor == null || IsApproach(m_playerCtrl.GetPos(), m_playerMovePath.get_Item(m_playerMovePath.Count - 1)))
		{
			RaisePlayEndEvent();
			return;
		}
		m_isPlaying = true;
		m_playerMoveSpeed = Mathf.Max(1, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TianDiZhanJiPlayerMoveSpeed));
		float pathLength = GetPathLength(m_playerMovePath);
		m_playerMoveDuration = pathLength / m_playerMoveSpeed;
		m_nextPathIndex = 1;
		Debug.Log($"[TianDiZhanJi]PlayerMove pathLength={pathLength},speed={m_playerMoveSpeed},duration={m_playerMoveDuration}");
		float p5 = Mathf.Min(m_playerMoveDuration * 0.2f, 1f);
		FocusPlayer(p1: false, p5);
		PlayPlayerAnim("Run");
		m_scrollRect.enabled = false;
	}

	public bool SetPlayerPos(int p1, int p2)
	{
		if ((bool)m_currSceneCtrl && m_currSceneCtrl.GetPosition(p1, out var p3))
		{
			SetPlayerPos(p3, p2);
			return true;
		}
		return false;
	}

	public void SetPlayerPos(Vector2 p1, int p2)
	{
		m_playerCtrl.SetPos(p1, p2);
	}

	public void MovePlayer(int p1)
	{
		float num = 400f;
		float x = (float)p1 * num * Time.deltaTime;
		MovePlayer(new Vector2(x, 0f));
	}

	public void MovePlayer(Vector2 p1)
	{
		Vector2 p2 = m_playerCtrl.GetPos() + p1;
		int p3 = ((p1.x >= 0f) ? 1 : (-1));
		m_playerCtrl.SetPos(p2, p3);
		FocusPlayer(p1: true);
	}

	public void FocusPlayer(bool p1, float p2 = 1f)
	{
		if (p1)
		{
			m_scrollRect.horizontalNormalizedPosition = GetViewFocusTarget();
			OnScrollRectValueChanged();
		}
		else
		{
			m_isFocusing = true;
			m_viewFocusDuration = Mathf.Max(0.02f, p2);
			m_viewFocusTimer = 0f;
		}
	}

	public void LoadAllNpc(List<TianDiZhanJiWaypointData> p1)
	{
		ReclaimAllNpc();
		if (p1 != null && p1.Count != 0)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				LoadNpc(p1.get_Item(i));
			}
		}
	}

	public void LoadNpc(TianDiZhanJiWaypointData p1)
	{
		if (m_currSceneCtrl == null || p1 == null || p1.waypointType == TianDiZhanJiWaypointType.None || p1.waypointType == TianDiZhanJiWaypointType.Transfer || p1.state == TianDiZhanJiWaypointState.Completed || string.IsNullOrEmpty(p1.npcName))
		{
			return;
		}
		Transform attachParent = m_currSceneCtrl.GetAttachParent(p1.ID);
		if (!(attachParent == null))
		{
			TianDiZhanJiStoryNpcUIController tianDiZhanJiStoryNpcUIController = LoadNpcInternal(p1.npcName, attachParent);
			if (tianDiZhanJiStoryNpcUIController != null)
			{
				tianDiZhanJiStoryNpcUIController.m_waypoint = p1.ID;
				m_npcsDic.set_Item(p1.ID, tianDiZhanJiStoryNpcUIController);
				tianDiZhanJiStoryNpcUIController.SetPos(Vector2.zero, -1);
				tianDiZhanJiStoryNpcUIController.PlayAnim("Idle");
				tianDiZhanJiStoryNpcUIController.HideBubble(p1: false);
			}
			else
			{
				Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadNpc failed. waypoint={0}", p1.ID);
			}
		}
	}

	public void ReclaimAllNpc()
	{
		if (m_goCacheRoot != null)
		{
			foreach (KeyValuePair<int, TianDiZhanJiStoryNpcUIController> item in m_npcsDic)
			{
				if (!m_npcCaches.Contains(item.Value))
				{
					m_npcCaches.Add(item.Value);
				}
				item.Value.transform.SetParent(m_goCacheRoot);
			}
		}
		else
		{
			foreach (KeyValuePair<int, TianDiZhanJiStoryNpcUIController> item2 in m_npcsDic)
			{
				item2.Value.Clear();
				UnityEngine.Object.Destroy(item2.Value.gameObject);
			}
		}
		m_npcsDic.Clear();
	}

	public void ReclaimNpc(int p1)
	{
		TianDiZhanJiStoryNpcUIController value = null;
		if (m_npcsDic.TryGetValue(p1, out value))
		{
			if (m_goCacheRoot != null)
			{
				value.transform.SetParent(m_goCacheRoot);
				m_npcCaches.Add(value);
			}
			else
			{
				value.Clear();
				UnityEngine.Object.Destroy(value.gameObject);
			}
			m_npcsDic.Remove(p1);
		}
	}

	public void PlayNpcAnim(int p1, string p2)
	{
		TianDiZhanJiStoryNpcUIController value = null;
		if (m_npcsDic.TryGetValue(p1, out value))
		{
			value.PlayAnim(p2);
		}
	}

	public void ShowNpcBubble(int p1, int p2 = 0)
	{
		TianDiZhanJiStoryNpcUIController value = null;
		if (m_npcsDic.TryGetValue(p1, out value))
		{
			value.ShowBubble(p2, LoadBubble(GetBubbleAssetName(p2)));
		}
	}

	public void HideNpcBubble(int p1)
	{
		TianDiZhanJiStoryNpcUIController value = null;
		if (m_npcsDic.TryGetValue(p1, out value))
		{
			value.HideBubble();
		}
	}

	private void OnScrollRectValueChanged(Vector2 p1 = default(Vector2))
	{
		if ((bool)m_currSceneCtrl)
		{
			m_currSceneCtrl.SetNormalizedPosX(m_scrollRect.horizontalNormalizedPosition);
		}
	}

	private void OnEventNpcBubbleClick(int p1)
	{
		if (EventOnClickNpcBubble != null)
		{
			EventOnClickNpcBubble(p1);
		}
	}

	private void Update()
	{
		UpdatePlayerMove(Time.deltaTime);
		UpdateViewFocus(Time.deltaTime);
	}

	private void UpdatePlayerMove(float p1)
	{
		if (!m_isPlaying)
		{
			return;
		}
		if (m_nextPathIndex >= m_playerMovePath.Count)
		{
			m_isPlaying = false;
			PlayPlayerAnim("Idle");
			RaisePlayEndEvent();
			return;
		}
		Vector2 vector = m_playerCtrl.GetPos();
		float num = m_playerMoveSpeed * p1;
		if (m_nextPathIndex < m_playerMovePath.Count - 1)
		{
			int num2 = 10;
			while (num > 0f && num2-- > 0)
			{
				float num3 = Vector2.Distance(vector, m_playerMovePath.get_Item(m_nextPathIndex));
				if (num >= num3)
				{
					vector = m_playerMovePath.get_Item(m_nextPathIndex);
					num -= num3;
					m_nextPathIndex++;
					if (m_nextPathIndex == m_playerMovePath.Count - 1)
					{
						int p2 = (((m_playerMovePath.get_Item(m_nextPathIndex) - vector).x >= 0f) ? 1 : (-1));
						m_playerCtrl.SetPos(vector, p2);
						break;
					}
				}
				else
				{
					Vector2 vector2 = m_playerMovePath.get_Item(m_nextPathIndex) - vector;
					Vector2 p3 = vector + vector2.normalized * num;
					int p4 = ((vector2.x >= 0f) ? 1 : (-1));
					num -= num3;
					m_playerCtrl.SetPos(p3, p4);
				}
			}
		}
		if (m_nextPathIndex == m_playerMovePath.Count - 1)
		{
			float num4 = Vector2.Distance(vector, m_playerMovePath.get_Item(m_nextPathIndex));
			if (num >= num4)
			{
				m_playerCtrl.SetPos(m_playerMovePath.get_Item(m_nextPathIndex), m_playerCtrl.GetDirection());
				m_isPlaying = false;
				FocusPlayer(p1: true);
				PlayPlayerAnim("Idle");
				RaisePlayEndEvent();
			}
			else
			{
				Vector2 vector3 = m_playerMovePath.get_Item(m_nextPathIndex) - vector;
				Vector2 p5 = vector + vector3.normalized * num;
				int p6 = ((vector3.x >= 0f) ? 1 : (-1));
				m_playerCtrl.SetPos(p5, p6);
			}
		}
	}

	private void UpdateViewFocus(float p1)
	{
		if (!m_isPlaying && !m_isFocusing)
		{
			return;
		}
		if (m_isFocusing)
		{
			m_viewFocusTimer += p1;
			if (m_viewFocusTimer >= m_viewFocusDuration)
			{
				m_isFocusing = false;
			}
			float horizontalNormalizedPosition = m_scrollRect.horizontalNormalizedPosition;
			float viewFocusTarget = GetViewFocusTarget();
			float horizontalNormalizedPosition2 = Mathf.Lerp(horizontalNormalizedPosition, viewFocusTarget, m_viewFocusTimer / m_viewFocusDuration);
			m_scrollRect.horizontalNormalizedPosition = horizontalNormalizedPosition2;
		}
		else
		{
			float viewFocusTarget2 = GetViewFocusTarget();
			m_scrollRect.horizontalNormalizedPosition = viewFocusTarget2;
		}
		OnScrollRectValueChanged();
	}

	private float GetViewFocusTarget()
	{
		float horizontalNormalizedPosition = m_scrollRect.horizontalNormalizedPosition;
		float width = m_viewport.rect.width;
		if (m_currSceneCtrl == null || m_currSceneCtrl.sceneWidth <= width)
		{
			return horizontalNormalizedPosition;
		}
		float width2 = m_currSceneCtrl.m_centerLayer.rect.width;
		if (width2 <= width || width2 <= 0f)
		{
			return horizontalNormalizedPosition;
		}
		float num = width * m_playerPosXInGameView;
		return Mathf.Clamp01((m_playerCtrl.GetPos().x - num) / (width2 - width));
	}

	private bool IsApproach(Vector2 p1, Vector2 p2)
	{
		return (p1 - p2).sqrMagnitude <= 0.16000001f;
	}

	private float GetPathLength(List<Vector2> p1)
	{
		if (p1 == null || p1.Count <= 1)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 1; i < p1.Count; i++)
		{
			num += Vector2.Distance(p1.get_Item(i - 1), p1.get_Item(i));
		}
		return num;
	}

	private int GetStartDirection(List<Vector2> p1, int p2)
	{
		if (p1 == null || p1.Count <= 1)
		{
			return p2;
		}
		if (!((p1.get_Item(1) - p1.get_Item(0)).x >= 0f))
		{
			return -1;
		}
		return 1;
	}

	private string GetBubbleAssetName(int p1)
	{
		return "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TiandizhanPrefab_ABS/NoticeSign.prefab";
	}

	private void RaisePlayEndEvent()
	{
		m_scrollRect.enabled = true;
		if (m_playEndCallback != null)
		{
			Action playEndCallback = m_playEndCallback;
			m_playEndCallback = null;
			playEndCallback();
		}
	}

	private TianDiZhanJiStorySceneUIController LoadScene(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadScene failed. sceneName=null");
			return null;
		}
		TianDiZhanJiStorySceneUIController value = null;
		if (!m_scenesDic.TryGetValue(p1, out value))
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
			if (gameObject == null)
			{
				Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadScene failed. sceneName={0}", p1);
				return null;
			}
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, m_contentRoot.transform);
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.transform.localRotation = Quaternion.identity;
			value = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStorySceneUIController>(gameObject2);
			value.sceneName = p1;
			value.viewportWidth = m_viewport.rect.width;
			m_scenesDic.set_Item(p1, value);
		}
		m_contentRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, value.sceneWidth);
		m_contentRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, value.sceneHeight);
		RectTransform obj = value.transform as RectTransform;
		Vector2 anchorMax = (obj.anchorMin = new Vector2(0f, 1f));
		obj.anchorMax = anchorMax;
		obj.pivot = new Vector2(0f, 1f);
		obj.anchoredPosition = new Vector2(0f, 0f);
		return value;
	}

	private TianDiZhanJiStoryNpcUIController LoadNpcInternal(string p1, Transform p2)
	{
		if (p2 == null || string.IsNullOrEmpty(p1))
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadNpcAsset failed. Args invalid! NpcName={0}", p1);
			return null;
		}
		for (int i = 0; i < m_npcCaches.Count; i++)
		{
			TianDiZhanJiStoryNpcUIController tianDiZhanJiStoryNpcUIController = m_npcCaches.get_Item(i);
			if (tianDiZhanJiStoryNpcUIController.name == p1)
			{
				m_npcCaches.RemoveAt(i);
				tianDiZhanJiStoryNpcUIController.transform.SetParent(p2);
				return tianDiZhanJiStoryNpcUIController;
			}
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
		if (gameObject == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadNpcAsset failed. NpcName={0}", p1);
			return null;
		}
		TianDiZhanJiStoryNpcUIController tianDiZhanJiStoryNpcUIController2 = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiStoryNpcUIController>(GameObjectInstanteUtil.Instantiate(gameObject, p2));
		tianDiZhanJiStoryNpcUIController2.name = p1;
		return tianDiZhanJiStoryNpcUIController2;
	}

	private GameObject LoadBubble(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadBubble failed. assetName=null");
			return null;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
		if (gameObject == null)
		{
			Debug.LogErrorFormat("[TianDiZhanJi]TianDiZhanJiStoryGameViewController LoadBubble failed. assetName={0}", p1);
			return null;
		}
		return gameObject;
	}
}
