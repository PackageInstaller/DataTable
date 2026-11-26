using Azur.Gameplay.World.Service.Map;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

internal sealed class BigMapPlayerNodeFeature
{
	private const string MAP_DIRECTION = "mapDirection";

	private const string SELF_ANGLE = "selfAngle";

	private const string ARROW_ANGLE = "arrowAngle";

	private const string ON_CLICK_FOCUS_PLAYER_POS = "onClick_focusPlayerPos";

	private const string CAMERA_DIR = "cameraDir";

	private const string PLAYER_DIR = "playerDir";

	private const string PLAYER = "player";

	private const string PLAYER_TARGET = "playerTarget";

	private const string PLAYER_EFFECT = "playerEffect";

	private const string TIMER_PLAYER_EFFECT_BOOTSTRAP = "bigmap_player_effect_bootstrap";

	private const string TIMER_PLAYER_EFFECT_LOOP = "bigmap_player_effect_loop";

	private const float PLAYER_EFFECT_LOOP_INTERVAL = 1.1f;

	private const string MapDirRoot = "mapDirRoot";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private RectTransformBinderWrapVector3 m_MapDirection;

	private GameObjectBinderWrapBool m_MapDirRoot;

	private RectTransformBinderWrapVector3 m_SelfAngle;

	private RectTransformBinderWrapVector3 m_ArrowAngle;

	private LButtonBinderWrap<UnityAction> m_OnClickFocusPlayerPos;

	private RectTransform m_CameraDir;

	private RectTransform m_PlayerDir;

	private RectTransform m_Player;

	private RectTransform m_PlayerTarget;

	private UIEffectControl m_PlayerEffect;

	private float m_JudgeWidth;

	private float m_JudgeHeight;

	private Vector3 m_MiddlePoint;

	private Vector3 m_VectorUp;

	public BigMapPlayerNodeFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_CameraDir = m_Context.GetRectTransform("cameraDir");
		m_PlayerDir = m_Context.GetRectTransform("playerDir");
		m_Player = m_Context.GetRectTransform("player");
		m_PlayerTarget = m_Context.GetRectTransform("playerTarget");
		m_PlayerEffect = m_Context.GetUIEffectControl("playerEffect");
		m_MapDirection = m_Context.CreateRectTransformBinderWrapVector3("mapDirection");
		m_MapDirRoot = m_Context.CreateGameObjectBinderWrapBool("mapDirRoot");
		m_SelfAngle = m_Context.CreateRectTransformBinderWrapVector3("selfAngle");
		m_ArrowAngle = m_Context.CreateRectTransformBinderWrapVector3("arrowAngle");
		m_OnClickFocusPlayerPos = m_Context.CreateLButtonBinderWrap("onClick_focusPlayerPos");
	}

	public void InitData()
	{
		m_JudgeWidth = Screen.width / 1;
		m_JudgeHeight = Screen.height / 1;
		m_MiddlePoint = new Vector3(Screen.width / 2, Screen.height / 2, 0f);
		m_VectorUp = new Vector3(0f, 1f, 0f);
	}

	public void BindActions()
	{
		m_OnClickFocusPlayerPos.Add = () =>
		{
			if (m_Context.MapData == null || !RebornDoorBigMapOverride.TryGetPlayerWorldPos(m_Context.MapData.sceneId, out var worldPos))
			{
				worldPos = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
			}
			float[] centerPos = new float[3] { worldPos.x, worldPos.y, worldPos.z };
			m_Context.FocusAreaCenter(centerPos);
		};
	}

	public void SetMapDirection(Vector3 direction)
	{
		m_MapDirection.Value = direction;
		RefreshMapDirRootVisible();
	}

	private void RefreshMapDirRootVisible()
	{
		int sceneId = m_Context.MapData?.sceneId ?? 0;
		m_MapDirRoot.Value = !IsMapDirRootHiddenScene(sceneId);
	}

	private static bool IsMapDirRootHiddenScene(int sceneId)
	{
		if (sceneId != 200 && sceneId != 201 && sceneId != 250 && sceneId != 900)
		{
			return sceneId == 251;
		}
		return true;
	}

	public void RefreshPlayerNodePos()
	{
		if (m_Context.MapData == null || m_Player == null)
		{
			return;
		}
		bool flag = RebornDoorBigMapOverride.TryGetPlayerWorldPos(m_Context.MapData.sceneId, out var worldPos);
		if (!flag && m_Context.MapData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			StopPlayerEffectLoop();
			m_Player.gameObject.SetActive(value: false);
			return;
		}
		if (!flag)
		{
			worldPos = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
		}
		m_Player.gameObject.SetActive(value: true);
		EnsurePlayerEffectLoopRunning();
		Quaternion mainControlRotation = AzurWorld.playerMgr.myPlayerData.mainControlRotation;
		Vector3 vector = m_Context.MapData.WorldToLocal(worldPos);
		m_Player.anchoredPosition = new Vector2(vector.x, vector.y);
		if (m_PlayerDir != null)
		{
			m_PlayerDir.localEulerAngles = new Vector3(0f, 0f, 0f - mainControlRotation.eulerAngles.y + m_Context.MapData.zRot);
			m_PlayerDir.localScale = Vector3.one / m_Context.MapData.imgScale;
		}
		m_SelfAngle.Value = new Vector3(0f, 0f, 0f - mainControlRotation.eulerAngles.y + m_Context.MapData.zRot);
		if (m_CameraDir != null && CameraManager.mainCamera != null)
		{
			Transform transform = CameraManager.mainCamera.transform;
			m_CameraDir.localEulerAngles = new Vector3(0f, 0f, 0f - transform.eulerAngles.y + m_Context.MapData.zRot);
		}
	}

	public void CheckSelfPointIsOutScreen()
	{
		if (m_Context.MapData == null || m_PlayerTarget == null)
		{
			return;
		}
		EnsurePlayerEffectLoopRunning();
		bool flag = RebornDoorBigMapOverride.TryGetPlayerWorldPos(m_Context.MapData.sceneId, out var _);
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		if (!flag && m_Context.MapData.m_areaId != mapAreaId)
		{
			m_PlayerTarget.gameObject.SetActive(value: false);
		}
		else
		{
			if (m_Player == null || CameraManager.uiCamera == null)
			{
				return;
			}
			Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(m_Player.position);
			if (vector.x <= m_JudgeWidth && vector.x >= 0f && vector.y <= m_JudgeHeight && vector.y >= 0f)
			{
				m_PlayerTarget.gameObject.SetActive(value: false);
				return;
			}
			Vector2 normalized = (new Vector2(vector.x, vector.y) - new Vector2(m_MiddlePoint.x, m_MiddlePoint.y)).normalized;
			float num = Mathf.Acos(Mathf.Clamp(Vector2.Dot(normalized, new Vector2(m_VectorUp.x, m_VectorUp.y)), -1f, 1f)) * 57.29578f;
			if (m_VectorUp.x * normalized.y - m_VectorUp.y * normalized.x < 0f)
			{
				num = 0f - num;
			}
			m_ArrowAngle.Value = new Vector3(0f, 0f, num);
			m_PlayerTarget.gameObject.SetActive(value: true);
			float num2 = 100f;
			float num3 = vector.x - m_MiddlePoint.x;
			float num4 = vector.y - m_MiddlePoint.y;
			if (Mathf.Abs(num3) < 0.001f)
			{
				num3 = 0.001f * Mathf.Sign(num3);
			}
			float num5 = num4 / num3;
			if (vector.y > m_JudgeHeight - num2)
			{
				vector.y = m_JudgeHeight - num2;
				vector.x = m_MiddlePoint.x + (vector.y - m_MiddlePoint.y) / num5;
			}
			else if (vector.y < num2)
			{
				vector.y = num2;
				vector.x = m_MiddlePoint.x + (vector.y - m_MiddlePoint.y) / num5;
			}
			if (vector.x > m_JudgeWidth - num2)
			{
				vector.x = m_JudgeWidth - num2;
				vector.y = m_MiddlePoint.y + (vector.x - m_MiddlePoint.x) * num5;
			}
			else if (vector.x < num2)
			{
				vector.x = num2;
				vector.y = m_MiddlePoint.y + (vector.x - m_MiddlePoint.x) * num5;
			}
			if (m_Context.MapShowRect != null && CameraManager.uiCamera != null)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Context.MapShowRect, vector, CameraManager.uiCamera, out var localPoint);
				m_PlayerTarget.anchoredPosition = localPoint;
			}
		}
	}

	public void FocusPlayerPos()
	{
		if (m_Context.MapData == null)
		{
			return;
		}
		bool flag = RebornDoorBigMapOverride.TryGetPlayerWorldPos(m_Context.MapData.sceneId, out var worldPos);
		if (!flag && m_Context.MapData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			m_Context.InitCenterPos();
			return;
		}
		if (m_Context.ImgMap != null)
		{
			m_Context.ImgMap.anchoredPosition = Vector3.zero;
		}
		if (!flag)
		{
			worldPos = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
		}
		Vector3 mapPosition = -m_Context.MapData.WorldToLocal(worldPos) * m_Context.MapData.imgScale;
		m_Context.SetMapPosition(mapPosition);
	}

	public Vector2 GetPlayerScreenPos()
	{
		Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(m_Player.position);
		return new Vector2(vector.x, vector.y);
	}

	private void EnsurePlayerEffectLoopRunning()
	{
		if (m_Context.Timer != null && !(m_PlayerEffect == null) && !(m_Player == null) && m_Player.gameObject.activeInHierarchy && !m_Context.Timer.FindTimer("bigmap_player_effect_loop"))
		{
			if (m_Context.Timer.FindTimer("bigmap_player_effect_bootstrap"))
			{
				m_Context.Timer.RemoveTimer("bigmap_player_effect_bootstrap");
			}
			m_Context.Timer.AddTimerOnce("bigmap_player_effect_bootstrap", (float _) =>
			{
				TryPlayPlayerEffect();
			}, 0.05f);
			m_Context.Timer.AddTimer("bigmap_player_effect_loop", (float _) =>
			{
				TryPlayPlayerEffect();
			}, 1.1f);
		}
	}

	public void StopPlayerEffectLoop()
	{
		if (m_Context.Timer != null && m_Context.Timer.FindTimer("bigmap_player_effect_bootstrap"))
		{
			m_Context.Timer.RemoveTimer("bigmap_player_effect_bootstrap");
		}
		if (m_Context.Timer != null && m_Context.Timer.FindTimer("bigmap_player_effect_loop"))
		{
			m_Context.Timer.RemoveTimer("bigmap_player_effect_loop");
		}
		if (m_PlayerEffect != null)
		{
			m_PlayerEffect.Stop();
		}
	}

	private void TryPlayPlayerEffect()
	{
		if (!(m_PlayerEffect == null) && !(m_Player == null) && m_Player.gameObject.activeInHierarchy)
		{
			m_PlayerEffect.Play();
		}
	}
}
