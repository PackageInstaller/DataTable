using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapModelUIController : UIControllerBase
{
	private sealed class ModelBinding
	{
		public DynamicBone[] DynamicBones;

		public readonly List<DynamicBone> SuspendedBones = new List<DynamicBone>();

		public Transform Root;

		public int CharacterId;

		public NormalSceneActor Actor;

		public MajorBattleFieldMapMarkerUIController Marker;

		public Animator Animator;

		public bool Moving;

		public int SkinId;

		public int WeaponGrade;

		public bool OriginalRootMotion;

		public AnimatorUpdateMode OriginalUpdateMode;

		public bool HasDirection;

		public float OriginalDirection;
	}

	private RectTransform m_viewport;

	private bool m_presentationVisible;

	private BattleSceneOverlay m_overlay;

	private readonly Vector3[] m_corners = new Vector3[4];

	private readonly Dictionary<int, ModelBinding> m_models = new Dictionary<int, ModelBinding>();

	private readonly Dictionary<MajorBattleFieldMapEnemyUIController, ModelBinding> m_enemyModels = new Dictionary<MajorBattleFieldMapEnemyUIController, ModelBinding>();

	private readonly List<int> m_removed = new List<int>();

	private const float PixelsPerUnit = 100f;

	private const float ModelScale = 1f;

	[AutoBind("./LayerCamera", AutoBindAttribute.InitState.NotInit, false)]
	public Camera m_camera;

	[AutoBind("./ModelRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_modelRoot;

	[AutoBind("./ModelRoot/HeroTemplate", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_heroTemplate;

	public void Initialize(RectTransform p1)
	{
		m_viewport = p1;
		SetPresentationVisible(p1: false);
		m_overlay = m_camera.GetComponent<BattleSceneOverlay>();
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(OnCameraPreCull));
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(OnCameraPreCull));
	}

	public void SetPresentationVisible(bool p1)
	{
		m_presentationVisible = p1;
		if (p1)
		{
			return;
		}
		foreach (ModelBinding value in m_models.Values)
		{
			PlayMotion(value, p2: false);
		}
		foreach (ModelBinding value2 in m_enemyModels.Values)
		{
			PlayMotion(value2, p2: false);
		}
		m_modelRoot.gameObject.SetActiveSafely(p2: false);
	}

	public void RefreshModels(IDictionary<int, MajorBattleFieldMapMarkerUIController> p1)
	{
		m_removed.Clear();
		foreach (KeyValuePair<int, ModelBinding> model in m_models)
		{
			if (!p1.ContainsKey(model.Key))
			{
				m_removed.Add(model.Key);
			}
		}
		foreach (int item in m_removed)
		{
			ReleaseModel(m_models.get_Item(item));
			m_models.Remove(item);
		}
		foreach (KeyValuePair<int, MajorBattleFieldMapMarkerUIController> item2 in p1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(item2.Key);
			int num = staticActor?._0024JJC() ?? 0;
			int num2 = staticActor?._0024NjC() ?? 0;
			if (m_models.TryGetValue(item2.Key, out var value) && (value.SkinId != num || value.WeaponGrade != num2))
			{
				ReleaseModel(value);
				m_models.Remove(item2.Key);
				value = null;
			}
			if (value == null)
			{
				value = CreateModel(item2.Key, num, num2);
				m_models.Add(item2.Key, value);
			}
			value.Marker = item2.Value;
			item2.Value.SetModelVisible(value.Actor != null);
		}
	}

	public bool BindEnemyModel(MajorBattleFieldMapEnemyUIController p1, int p2, int p3)
	{
		if (m_enemyModels.TryGetValue(p1, out var value) && value.CharacterId != p3)
		{
			ReleaseModel(value);
			m_enemyModels.Remove(p1);
			value = null;
		}
		if (value == null)
		{
			value = CreateModel(p3, 0, 0);
			value.CharacterId = p3;
			m_enemyModels.Add(p1, value);
		}
		if (value.Root != null)
		{
			value.Root.name = "Boss_" + p2;
		}
		return value.Actor != null;
	}

	public void HideEnemyModel(MajorBattleFieldMapEnemyUIController p1)
	{
		if (m_enemyModels.TryGetValue(p1, out var value) && value.Root != null)
		{
			PlayMotion(value, p2: false);
			value.Root.gameObject.SetActiveSafely(p2: false);
		}
	}

	private ModelBinding CreateModel(int p1, int p2, int p3)
	{
		ModelBinding modelBinding = new ModelBinding
		{
			SkinId = p2,
			WeaponGrade = p3
		};
		try
		{
			modelBinding.Actor = SceneActorUtility.CreateNormalSceneActor(p1, p3, p2, m_modelRoot.parent);
			modelBinding.Actor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
			modelBinding.Actor.transform.localPosition = Vector3.zero;
			modelBinding.Actor.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			modelBinding.Actor.SetStandByEnable(p1: true);
			modelBinding.DynamicBones = modelBinding.Actor.GetComponentsInChildren<DynamicBone>(includeInactive: true);
			UIUtility.SetColliderEnable(modelBinding.Actor.gameObject, p2: false);
			if (modelBinding.Actor.GetComponentInChildren<SkinnedMeshRenderer>() == null)
			{
				SceneActorUtility.RemoveNormalSceneActor(modelBinding.Actor);
				modelBinding.Actor = null;
				MajorBattleFieldLogUtil.LogRelease("[大战场模型][缺少角色网格] TeamId:" + p1 + " SkinId:" + p2, LogType.Error);
				return modelBinding;
			}
			modelBinding.Actor.transform.localScale *= 1f;
			modelBinding.Animator = modelBinding.Actor.GetComponentInChildren<Animator>();
			if (modelBinding.Animator != null)
			{
				modelBinding.OriginalRootMotion = modelBinding.Animator.applyRootMotion;
				modelBinding.OriginalUpdateMode = modelBinding.Animator.updateMode;
				modelBinding.Animator.applyRootMotion = false;
				modelBinding.Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
				AnimatorControllerParameter[] parameters = modelBinding.Animator.parameters;
				foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
				{
					if (animatorControllerParameter.name == "Direction" && animatorControllerParameter.type == AnimatorControllerParameterType.Float)
					{
						modelBinding.HasDirection = true;
						modelBinding.OriginalDirection = modelBinding.Animator.GetFloat("Direction");
					}
				}
			}
			modelBinding.Root = UnityEngine.Object.Instantiate(m_heroTemplate, m_modelRoot, worldPositionStays: false);
			modelBinding.Root.name = "Hero_" + p1;
			modelBinding.Root.localPosition = Vector3.zero;
			modelBinding.Root.localRotation = Quaternion.identity;
			modelBinding.Root.localScale = Vector3.one;
			modelBinding.Root.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
			modelBinding.Actor.transform.SetParent(modelBinding.Root, worldPositionStays: false);
			PlayMotion(modelBinding, p2: false);
			MajorBattleFieldLogUtil.LogRelease("[大战场模型][创建] TeamId:" + p1 + " SkinId:" + p2);
		}
		catch (Exception ex)
		{
			ReleaseModel(modelBinding);
			MajorBattleFieldLogUtil.LogRelease("[大战场模型][创建失败] TeamId:" + p1 + " " + ex, LogType.Error);
		}
		return modelBinding;
	}

	private void OnCameraPreCull(Camera p1)
	{
		if (p1 != m_camera)
		{
			return;
		}
		if (!m_presentationVisible || m_viewport == null || !m_viewport.gameObject.activeInHierarchy)
		{
			m_modelRoot.gameObject.SetActiveSafely(p2: false);
			return;
		}
		if (m_overlay != null)
		{
			m_overlay.UpdateSceneGlobalParam();
		}
		Canvas componentInParent = m_viewport.GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			m_modelRoot.gameObject.SetActiveSafely(p2: false);
			return;
		}
		Camera cam = ((componentInParent.renderMode == RenderMode.ScreenSpaceOverlay) ? null : componentInParent.worldCamera);
		m_viewport.GetWorldCorners(m_corners);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(cam, m_corners[0]);
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(cam, m_corners[2]);
		float num = Mathf.Clamp(vector.x, 0f, Screen.width);
		float num2 = Mathf.Clamp(vector.y, 0f, Screen.height);
		float num3 = Mathf.Clamp(vector2.x, 0f, Screen.width);
		float num4 = Mathf.Clamp(vector2.y, 0f, Screen.height);
		if (!(num3 > num) || !(num4 > num2))
		{
			m_modelRoot.gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_camera.pixelRect = Rect.MinMaxRect(num, num2, num3, num4);
		float b = (vector2.y - vector.y) / Mathf.Max(1f, m_viewport.rect.height) * 100f;
		m_camera.orthographicSize = (num4 - num2) / (2f * Mathf.Max(0.01f, b));
		m_camera.aspect = (num3 - num) / (num4 - num2);
		Plane p2 = new Plane(m_modelRoot.up, m_modelRoot.position);
		foreach (ModelBinding value2 in m_models.Values)
		{
			if (value2.Actor == null || value2.Root == null || value2.Marker == null)
			{
				continue;
			}
			bool flag = value2.Marker.gameObject.activeInHierarchy && value2.Marker.IsRepresentative;
			value2.Root.gameObject.SetActiveSafely(flag);
			if (!flag)
			{
				continue;
			}
			Vector2 vector3 = RectTransformUtility.WorldToScreenPoint(cam, value2.Marker.transform.position);
			if (!TryProjectToGround(vector3, p2, out var p3))
			{
				continue;
			}
			value2.Root.position = p3;
			bool isMoving = value2.Marker.IsMoving;
			if (value2.Moving != isMoving)
			{
				PlayMotion(value2, isMoving);
			}
			if (isMoving && value2.Marker.MoveDirection.sqrMagnitude > 0.0001f && TryProjectToGround(vector3 + value2.Marker.MoveDirection, p2, out var p4))
			{
				p4 -= p3;
				if (p4.sqrMagnitude > 0.0001f)
				{
					value2.Actor.transform.forward = p4.normalized;
				}
			}
		}
		foreach (KeyValuePair<MajorBattleFieldMapEnemyUIController, ModelBinding> enemyModel in m_enemyModels)
		{
			MajorBattleFieldMapEnemyUIController key = enemyModel.Key;
			ModelBinding value = enemyModel.Value;
			if (value.Actor == null || value.Root == null)
			{
				continue;
			}
			bool flag2 = key != null && key.HasModel && key.m_visual.gameObject.activeInHierarchy;
			value.Root.gameObject.SetActiveSafely(flag2);
			if (!flag2)
			{
				continue;
			}
			Vector2 vector4 = RectTransformUtility.WorldToScreenPoint(cam, key.transform.position);
			if (TryProjectToGround(vector4, p2, out var p5))
			{
				value.Root.position = p5;
				if (key.IsMoving && key.MoveDirection.sqrMagnitude > 0.0001f && TryProjectToGround(vector4 + key.MoveDirection, p2, out var p6))
				{
					p6 -= p5;
					if (p6.sqrMagnitude > 0.0001f)
					{
						value.Actor.transform.forward = p6.normalized;
					}
				}
			}
			if (value.Moving != key.IsMoving)
			{
				PlayMotion(value, key.IsMoving);
			}
			value.Root.localScale = (key.IsMoving ? Vector3.one : (Vector3.one * Mathf.Abs(key.m_visual.localScale.x)));
		}
		m_modelRoot.gameObject.SetActiveSafely(p2: true);
	}

	private bool TryProjectToGround(Vector2 p1, Plane p2, out Vector3 p3)
	{
		Ray ray = m_camera.ScreenPointToRay(p1);
		p3 = Vector3.zero;
		if (!p2.Raycast(ray, out var enter))
		{
			return false;
		}
		p3 = ray.GetPoint(enter);
		return true;
	}

	private static void PlayMotion(ModelBinding p1, bool p2)
	{
		p1.Moving = p2;
		SetDynamicBonesEnabled(p1, p2);
		if (!(p1.Animator == null))
		{
			string stateName = (p2 ? "WalkAndRun" : "NormalIdle");
			if (!p1.Animator.HasState(0, Animator.StringToHash(stateName)))
			{
				stateName = (p2 ? "Run" : "Idle");
			}
			if (p1.HasDirection)
			{
				p1.Animator.SetFloat("Direction", p2 ? 1f : 0f);
			}
			if (p1.Animator.HasState(0, Animator.StringToHash(stateName)))
			{
				p1.Animator.CrossFade(stateName, 0.1f, 0);
			}
		}
	}

	private static void SetDynamicBonesEnabled(ModelBinding p1, bool p2)
	{
		if (p2)
		{
			foreach (DynamicBone suspendedBone in p1.SuspendedBones)
			{
				if (suspendedBone != null)
				{
					suspendedBone.enabled = true;
				}
			}
			p1.SuspendedBones.Clear();
		}
		else
		{
			if (p1.DynamicBones == null || p1.SuspendedBones.Count > 0)
			{
				return;
			}
			DynamicBone[] dynamicBones = p1.DynamicBones;
			foreach (DynamicBone dynamicBone in dynamicBones)
			{
				if (!(dynamicBone == null) && dynamicBone.enabled)
				{
					p1.SuspendedBones.Add(dynamicBone);
					dynamicBone.enabled = false;
				}
			}
		}
	}

	private static void ReleaseModel(ModelBinding p1)
	{
		if (p1.Actor != null)
		{
			PlayMotion(p1, p2: false);
			if (p1.Animator != null)
			{
				if (p1.HasDirection)
				{
					p1.Animator.SetFloat("Direction", p1.OriginalDirection);
				}
				p1.Animator.applyRootMotion = p1.OriginalRootMotion;
				p1.Animator.updateMode = p1.OriginalUpdateMode;
			}
			SetDynamicBonesEnabled(p1, p2: true);
			p1.Actor.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			p1.Actor.UnInitialize();
			SceneActorUtility.DespawnTransform(p1.Actor.transform);
			p1.Actor = null;
		}
		if (p1.Root != null)
		{
			p1.Root.gameObject.SetActiveSafely(p2: false);
			UnityEngine.Object.Destroy(p1.Root.gameObject);
			p1.Root = null;
		}
	}

	public override void Clear()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(OnCameraPreCull));
		SetPresentationVisible(p1: false);
		foreach (ModelBinding value in m_models.Values)
		{
			ReleaseModel(value);
		}
		m_models.Clear();
		foreach (ModelBinding value2 in m_enemyModels.Values)
		{
			ReleaseModel(value2);
		}
		m_enemyModels.Clear();
		m_viewport = null;
		m_overlay = null;
		base.Clear();
	}
}
