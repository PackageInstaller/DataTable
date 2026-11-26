using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.Gameplay.Modules.BigWorld.Tools.SkillEditor;

public class SkillHotReloadManager : MonoBehaviour
{
	private static SkillHotReloadManager s_instance;

	private Scene m_previewScene;

	private bool m_previewSceneValid;

	private GameObject m_previewLightGo;

	public static readonly Vector3 PreviewWorldOffset = new Vector3(100000f, 0f, 0f);

	private const string PREVIEW_SCENE_NAME = "[SkillEditorPreview]";

	private Camera m_previewCamera;

	private GameObject m_previewCameraGo;

	private RenderTexture m_previewRT;

	private Transform m_followTarget;

	private Vector3 m_followOffset = new Vector3(0f, 1.5f, -3.5f);

	private Vector3 m_followLookOffset = new Vector3(0f, 1f, 0f);

	private const int PREVIEW_RT_WIDTH = 960;

	private const int PREVIEW_RT_HEIGHT = 540;

	private readonly List<int> m_lastReloadedSkillIds = new List<int>(4);

	public static SkillHotReloadManager Instance => s_instance;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Register()
	{
		if (!(s_instance != null))
		{
			GameObject gameObject = new GameObject("[SkillHotReloadManager]");
			Object.DontDestroyOnLoad(gameObject);
			s_instance = gameObject.AddComponent<SkillHotReloadManager>();
			SkillEditorRuntimeBridge.OnSkillHotReloadRequest += s_instance.OnSkillHotReload;
			s_instance.TrySetupIsolatedPreviewScene();
		}
	}

	private void OnDestroy()
	{
		SkillEditorRuntimeBridge.OnSkillHotReloadRequest -= OnSkillHotReload;
		CleanupPreviewCamera();
		UnloadPreviewScene();
		SkillEditorRuntimeBridge.Reset();
		s_instance = null;
	}

	private void LateUpdate()
	{
		UpdatePreviewCameraFollow();
	}

	public void TrySetupIsolatedPreviewScene()
	{
		GameObject gameObject = GameObject.Find("[Skill Editor]");
		GameObject gameObject2 = GameObject.Find("[Skill Editor Simulate]");
		GameObject go = GameObject.Find("[Skill Editor Target]");
		if (gameObject == null && gameObject2 == null)
		{
			return;
		}
		if (!m_previewSceneValid)
		{
			m_previewScene = SceneManager.CreateScene("[SkillEditorPreview]");
			m_previewSceneValid = m_previewScene.IsValid();
		}
		if (!m_previewSceneValid)
		{
			MJLog.LogError("[SkillHotReload] 创建预览场景失败", ELogModule.DpsRecord);
			return;
		}
		MoveToPreviewScene(gameObject);
		MoveToPreviewScene(gameObject2);
		MoveToPreviewScene(go);
		SkillEditorRuntimeBridge.isPreviewSceneReady = true;
		if (gameObject != null)
		{
			SetupPreviewCamera(gameObject.transform);
		}
	}

	private void MoveToPreviewScene(GameObject go)
	{
		if (!(go == null) && m_previewSceneValid && !(go.scene == m_previewScene))
		{
			Vector3 position = go.transform.position;
			SceneManager.MoveGameObjectToScene(go, m_previewScene);
			go.transform.position = position + PreviewWorldOffset;
		}
	}

	public static Vector3 ToPreviewWorld(Vector3 gameWorldPos)
	{
		return gameWorldPos + PreviewWorldOffset;
	}

	public static Vector3 ToGameWorld(Vector3 previewWorldPos)
	{
		return previewWorldPos - PreviewWorldOffset;
	}

	private void UnloadPreviewScene()
	{
		if (m_previewSceneValid)
		{
			SceneManager.UnloadSceneAsync(m_previewScene);
			m_previewSceneValid = false;
			SkillEditorRuntimeBridge.isPreviewSceneReady = false;
		}
	}

	private void OnSkillHotReload(int skillId, bool forceRecreate)
	{
		if (skillId <= 0)
		{
			return;
		}
		m_lastReloadedSkillIds.Clear();
		m_lastReloadedSkillIds.Add(skillId);
		foreach (EntityHandle item in EntityManager.GetAllAliveEntity())
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid())
			{
				AliveSkillSystem system = entity.GetSystem<AliveSkillSystem>();
				if (system != null && system.TryGetSkillPlayer(skillId, out var _))
				{
					ReloadSkill(entity, entity.data, skillId);
				}
			}
		}
	}

	private void ReloadSkill(Entity entity, AliveData aliveData, int skillId)
	{
		int slotBySkillID = aliveData.skillProperty.GetSlotBySkillID(skillId);
		SkillConfigManager.ForceReloadSkill(skillId);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillId;
		skillTransmitArgs.slot = slotBySkillID;
		entity.Transmit(ETransmitType.RemoveLoadedSkill, skillTransmitArgs);
		using SkillTransmitArgs skillTransmitArgs2 = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs2.skillId = skillId;
		skillTransmitArgs2.slot = slotBySkillID;
		skillTransmitArgs2.level = 1;
		entity.Transmit(ETransmitType.LoadSkill, skillTransmitArgs2);
		Debug.Log($"[EntityDebugger] 技能重新加载完成，skillId={skillId}，slot={slotBySkillID}");
	}

	public void SetupPreviewCamera(Transform followTarget, Vector3? offset = null, Vector3? lookOffset = null)
	{
		CleanupPreviewCamera();
		m_followTarget = followTarget;
		if (offset.HasValue)
		{
			m_followOffset = offset.Value;
		}
		if (lookOffset.HasValue)
		{
			m_followLookOffset = lookOffset.Value;
		}
		m_previewRT = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32);
		m_previewRT.name = "[SkillPreviewRT]";
		m_previewRT.antiAliasing = 2;
		m_previewRT.Create();
		m_previewCameraGo = new GameObject("[SkillPreviewCam]");
		if (m_previewSceneValid)
		{
			SceneManager.MoveGameObjectToScene(m_previewCameraGo, m_previewScene);
		}
		m_previewCamera = m_previewCameraGo.AddComponent<Camera>();
		m_previewCamera.targetTexture = m_previewRT;
		m_previewCamera.clearFlags = CameraClearFlags.Color;
		m_previewCamera.backgroundColor = new Color(0.18f, 0.18f, 0.18f, 1f);
		m_previewCamera.cullingMask = ~LayerMask.GetMask("Hidden");
		m_previewCamera.fieldOfView = 60f;
		m_previewCamera.nearClipPlane = 0.1f;
		m_previewCamera.farClipPlane = 1000f;
		SetupPreviewSceneLight();
		UpdatePreviewCameraFollow();
		SkillEditorRuntimeBridge.previewRT = m_previewRT;
	}

	private void SetupPreviewSceneLight()
	{
		if (m_previewSceneValid && !(m_previewLightGo != null))
		{
			m_previewLightGo = new GameObject("[SkillPreviewLight]");
			SceneManager.MoveGameObjectToScene(m_previewLightGo, m_previewScene);
			m_previewLightGo.transform.position = PreviewWorldOffset + Vector3.up * 10f;
			m_previewLightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
			Light light = m_previewLightGo.AddComponent<Light>();
			light.type = LightType.Directional;
			light.color = Color.white;
			light.intensity = 1.5f;
			light.shadows = LightShadows.None;
		}
	}

	public void SetPreviewTarget(Transform target)
	{
		m_followTarget = target;
	}

	private void UpdatePreviewCameraFollow()
	{
		if (!(m_previewCamera == null) && !(m_followTarget == null))
		{
			Vector3 worldPosition = m_followTarget.position + m_followLookOffset;
			Vector3 position = m_followTarget.position + m_followTarget.TransformDirection(m_followOffset);
			m_previewCamera.transform.position = position;
			m_previewCamera.transform.LookAt(worldPosition);
		}
	}

	private void CleanupPreviewCamera()
	{
		if (m_previewCameraGo != null)
		{
			Object.Destroy(m_previewCameraGo);
			m_previewCameraGo = null;
			m_previewCamera = null;
		}
		if (m_previewLightGo != null)
		{
			Object.Destroy(m_previewLightGo);
			m_previewLightGo = null;
		}
		if (m_previewRT != null)
		{
			m_previewRT.Release();
			Object.Destroy(m_previewRT);
			m_previewRT = null;
		}
		SkillEditorRuntimeBridge.previewRT = null;
	}

	public string GetStatusInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"自动热重载: {SkillEditorRuntimeBridge.autoReload}");
		stringBuilder.AppendLine($"自动重播: {SkillEditorRuntimeBridge.autoReplay}");
		stringBuilder.AppendLine("预览独立场景: " + (m_previewSceneValid ? "已建立（[SkillEditorPreview]）" : "未建立"));
		stringBuilder.AppendLine("Preview Camera: " + ((m_previewCamera != null) ? "已启动" : "未启动"));
		if (m_lastReloadedSkillIds.Count > 0)
		{
			stringBuilder.AppendLine("最近热重载: [" + string.Join(", ", m_lastReloadedSkillIds) + "]");
		}
		return stringBuilder.ToString();
	}
}
