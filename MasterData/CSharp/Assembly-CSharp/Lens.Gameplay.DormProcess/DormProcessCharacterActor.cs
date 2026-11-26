using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Tools.Face;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterActor : DormProcessActor, IDormProcessActorDynaPara
{
	[Serializable]
	public class FakeLightData
	{
		public bool enabled;

		public string hierarchyPath = string.Empty;

		public Vector3 rotation = new Vector3(90f, 0f, 0f);

		public Color color = new Color(0f, 0f, 0f, 1f);

		public CharacterFakeLightDir.EFakeLightMode fakeLightMode;
	}

	[Serializable]
	public class BlinkEyeData
	{
		public bool enabled = true;

		public float min;

		public float max = 8f;

		public float duration = 0.2f;

		public bool resetToOpen;

		public bool resetToClose;
	}

	[Serializable]
	public class ShakeEyeData
	{
		public bool enabled = true;

		public float intervalMin = 0.6f;

		public float intervalMax = 1.2f;

		public float duration = 0.02f;

		public float amplitudeMin = 0.06f;

		public float amplitudeMax = 0.12f;

		public AnimationCurve shakeCurve;
	}

	[Serializable]
	public class MagicaClothData
	{
		public bool enabled;

		public EMagicaClothItem[] items;
	}

	[Serializable]
	public class BiologyAvatarData
	{
		public bool enabled = true;

		public PartAsset.LodLv lodLevel = PartAsset.LodLv.None;
	}

	[Serializable]
	public class EMagicaClothItem
	{
		public EMagicaClothType clothType;

		public float weight = 0.8f;
	}

	public enum EMagicaClothType
	{
		[InspectorName("头发")]
		Hair
	}

	[ReadOnly]
	public int unitId;

	[HideInInspector]
	public string resPath;

	public BiologyAvatarData avatarData = new BiologyAvatarData();

	public FakeLightData fakeLightData;

	private bool m_CheckBiologyDataLoaded;

	private BiologyAvatar m_BiologyData;

	public MagicaClothData magicaClothData;

	private Action m_OnLoadComplete;

	private bool m_isInit;

	private bool m_IsDynaBind = true;

	private Transform m_tmpRightEyeBone;

	private Transform m_tmpLeftEyeBone;

	private GameObject m_tmpSaveEntityGo;

	private Transform m_tmpSaveLookAt;

	private LookAtIK m_lookAtIK;

	private LookAtController m_lookAtController;

	private bool m_IKInited;

	[HideInInspector]
	public string[] restoreIKBonePath;

	[HideInInspector]
	public float restoreWeight;

	public BlinkEyeData blinkEyeData = new BlinkEyeData();

	public ShakeEyeData shakeEyeData = new ShakeEyeData();

	[SerializeField]
	private BSBlinkEye m_BlinkEye;

	private FaceExpression m_FaceExpression;

	private KiboExpression m_EmojiController;

	private const string BS_EYE_CLOSE_LEFT = "eyelash_none_l";

	private const string BS_EYE_CLOSE_RIGHT = "eyelash_none_r";

	public override int ConfigId => unitId;

	public CharacterFakeLightDir charFakeLight { get; private set; }

	public DormProcessCharacterAnimationControl control { get; private set; }

	public GameObject tmpSaveEntityGo => m_tmpSaveEntityGo;

	public BSBlinkEye BlinkEye => m_BlinkEye;

	public FaceExpression FaceExpression
	{
		get
		{
			if (m_FaceExpression == null && m_entityGo != null)
			{
				m_FaceExpression = m_entityGo.GetComponent<FaceExpression>();
			}
			return m_FaceExpression;
		}
	}

	public override string ToString()
	{
		return $"角色{id}";
	}

	public void OnDynaBindTrackPara(IDormProcessTrackParam trackParams)
	{
		if (trackParams.TrackType == EDormProcessTrackType.Character)
		{
			m_IsDynaBind = true;
			DormProcessCharacterTrackParam dormProcessCharacterTrackParam = (DormProcessCharacterTrackParam)(object)trackParams;
			LoadCharacterByReference(() =>
			{
				InitComponent();
			}, dormProcessCharacterTrackParam.Target);
		}
	}

	public override void Init()
	{
		base.Init();
		if (m_isInit)
		{
			return;
		}
		m_isInit = true;
		m_IKInited = false;
		if (fakeLightData == null)
		{
			fakeLightData = new FakeLightData();
		}
		control = gameObject.GetAddComponent<DormProcessCharacterAnimationControl>();
		control.CheckCharacterActorLoaded();
		control.ClearBlendShapeMultiSourceValues();
		FaceExpression?.ClearAllEmojiTransformValues();
		DormProcessCharacterStockingAnimancerControl component = gameObject.GetComponent<DormProcessCharacterStockingAnimancerControl>();
		if (component != null)
		{
			component.CheckActorLoaded();
		}
		DormProcessRuntimeHelper.InitStoryCharacterAnimationControlClips(this);
		if (Application.isPlaying)
		{
			bool flag = true;
			if (!LoadCharacterByReference(() =>
			{
				InitComponent();
			}))
			{
				flag = false;
			}
			RefreshCharacterFakeLight(setCharList: false);
			m_CheckBiologyDataLoaded = true;
			if (flag)
			{
				InitComponent();
			}
		}
		InitBlinkEye();
		RestoreIKBoneLoad();
	}

	private void InitComponent()
	{
		IsLoadCompleted = true;
		InitIKComponent();
		InitBlinkEye();
		EnableMotionRenderElements();
		m_OnLoadComplete?.Invoke();
	}

	private void ReleaseAssetReference()
	{
	}

	public void AddLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Combine(m_OnLoadComplete, cb);
	}

	public void RemoveLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Remove(m_OnLoadComplete, cb);
	}

	private bool LoadCharacterByReference(Action loadCallback, GameObject loadTarget = null)
	{
		if (m_entityGo != null)
		{
			loadCallback?.Invoke();
			return true;
		}
		if (loadTarget == null)
		{
			DormProcessLog.LogError("Character : LoadCharacterByReference returned null");
			loadCallback?.Invoke();
			return false;
		}
		MeshRenderer[] componentsInChildren = loadTarget.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Character");
		}
		EffectControl[] componentsInChildren2 = loadTarget.GetComponentsInChildren<EffectControl>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].playOnAwake = true;
		}
		BiologyAvatar componentInChildren = loadTarget.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
		SetCharacter(loadTarget, loadTarget == null);
		return DormProcessRuntimeHelper.InitBiologyDatas(loadCallback, magicaClothData, componentInChildren);
	}

	private void SetCharacter(GameObject obj, bool resetParent = true)
	{
		m_entityGo = obj;
		if (!(obj == null) && resetParent)
		{
			obj.transform.SetParent(transform);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
		}
	}

	public override void OnBeforeSave()
	{
		RestoreIKBoneSave();
		FakeLightAttachSave();
		if (m_entityGo != null)
		{
			m_entityGo.transform.SetParent(AzurWorld.DormProcessMgr.DormProcessRoot.transform);
			m_tmpSaveEntityGo = m_entityGo;
			m_entityGo = null;
		}
		if (m_BlinkEye != null)
		{
			m_tmpRightEyeBone = m_BlinkEye.rightEyeBone;
			m_tmpLeftEyeBone = m_BlinkEye.leftEyeBone;
			m_BlinkEye.rightEyeBone = null;
			m_BlinkEye.leftEyeBone = null;
			if (m_lookAtIK != null && m_lookAtIK?.solver != null)
			{
				m_tmpSaveLookAt = m_lookAtIK.solver.target;
				m_lookAtIK.solver.target = null;
				m_lookAtController.target = null;
				m_lookAtController.lastTarget = null;
			}
		}
		if ((object)control == null)
		{
			DormProcessCharacterAnimationControl dormProcessCharacterAnimationControl = (control = GetComponent<DormProcessCharacterAnimationControl>());
		}
		if ((bool)control)
		{
			control.SetRootMotion(isEnable: false);
		}
	}

	public override void OnAfterSave()
	{
		if (m_tmpSaveEntityGo != null)
		{
			SetCharacter(m_tmpSaveEntityGo);
		}
		if (m_lookAtIK != null)
		{
			m_lookAtIK.solver.target = m_tmpSaveLookAt;
			m_lookAtController.target = m_tmpSaveLookAt;
		}
		if (m_BlinkEye != null)
		{
			m_BlinkEye.rightEyeBone = m_tmpRightEyeBone;
			m_BlinkEye.leftEyeBone = m_tmpLeftEyeBone;
		}
	}

	public override void Editor_Init()
	{
		base.Editor_Init();
		if ((object)control == null)
		{
			DormProcessCharacterAnimationControl dormProcessCharacterAnimationControl = (control = gameObject.GetAddComponent<DormProcessCharacterAnimationControl>());
		}
	}

	public void RefreshCharacterFakeLight(bool setCharList)
	{
		if (!m_entityGo || fakeLightData == null)
		{
			return;
		}
		if (fakeLightData.enabled)
		{
			m_BiologyData = m_entityGo.GetComponent<BiologyAvatar>();
			charFakeLight = m_entityGo.transform.GetComponentInChildren<CharacterFakeLightDir>();
			if (charFakeLight == null)
			{
				charFakeLight = new GameObject("FakeLight").transform.gameObject.AddComponent<CharacterFakeLightDir>();
			}
			if (fakeLightData.hierarchyPath == string.Empty)
			{
				charFakeLight.transform.parent = m_entityGo.transform.FindInChildrenTransform("Spine", includeHidden: true) ?? m_entityGo.transform;
			}
			else
			{
				charFakeLight.transform.parent = m_entityGo.transform.Find(fakeLightData.hierarchyPath) ?? m_entityGo.transform;
			}
			charFakeLight.isGlobal = false;
			charFakeLight.lightColor = fakeLightData.color;
			charFakeLight.fakeLightMode = fakeLightData.fakeLightMode;
			charFakeLight.transform.localScale = Vector3.one;
			charFakeLight.transform.localPosition = Vector3.zero;
			charFakeLight.transform.localRotation = Quaternion.Euler(fakeLightData.rotation);
			if (setCharList)
			{
				charFakeLight.SetCharacterList(m_entityGo);
			}
		}
		else if (charFakeLight != null)
		{
			UnityEngine.Object.Destroy(charFakeLight.gameObject);
			charFakeLight = null;
		}
	}

	public void FakeLightAttachSave()
	{
		if (!fakeLightData.enabled || GetEntityGo == null)
		{
			return;
		}
		CharacterFakeLightDir componentInChildren = GetEntityGo.GetComponentInChildren<CharacterFakeLightDir>();
		if (!(componentInChildren == null))
		{
			if (componentInChildren.transform.parent.name == "Spine")
			{
				fakeLightData.hierarchyPath = string.Empty;
				return;
			}
			string oldValue = GetEntityGo.transform.GetTransformFullPath() + '/';
			string transformFullPath = componentInChildren.transform.parent.GetTransformFullPath();
			fakeLightData.hierarchyPath = transformFullPath.Replace(oldValue, "");
		}
	}

	public LookAtIK GetIK()
	{
		return m_lookAtIK;
	}

	public LookAtController GetController()
	{
		return m_lookAtController;
	}

	private void ResetInitIKComponent()
	{
		m_IKInited = false;
		InitIKComponent();
	}

	private void InitIKComponent()
	{
		if (m_IKInited)
		{
			return;
		}
		m_IKInited = true;
		if (Application.isPlaying)
		{
			if (m_entityGo == null)
			{
				return;
			}
			if (m_entityGo.transform.parent == null)
			{
				MJLog.LogError("宿舍角色实体m_entityGo.transform.parent == null");
				return;
			}
			m_lookAtIK = m_entityGo.transform.parent.GetComponentInChildren<LookAtIK>();
			if (m_lookAtIK == null)
			{
				HomeUtil.LogInfo("宿舍角色实体m_lookAtIK == null");
				return;
			}
			m_lookAtIK.SetForceUpdate(force: true);
			m_lookAtController = m_entityGo.transform.parent.GetComponentInChildren<LookAtController>();
			return;
		}
		m_lookAtIK = gameObject.GetOrAddComponent<LookAtIK>();
		m_lookAtIK.solver.Initiate(base.transform);
		m_lookAtIK.SetForceUpdate(force: true);
		m_lookAtController = gameObject.GetOrAddComponent<LookAtController>();
		m_lookAtController.ik = m_lookAtIK;
		if (m_lookAtIK != null)
		{
			m_lookAtIK.solver.head.transform = GetHead(this);
		}
		if (m_entityGo != null)
		{
			List<IKSolverLookAt.LookAtBone> list = AzurCollectionPool<List<IKSolverLookAt.LookAtBone>, IKSolverLookAt.LookAtBone>.Get();
			list.Clear();
			Transform transform = m_entityGo.transform.FindInChildrenTransform("Spine", includeHidden: true);
			if (transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone = new IKSolverLookAt.LookAtBone();
				lookAtBone.transform = transform;
				lookAtBone.Initiate(m_lookAtIK?.solver.GetRoot());
				list.Add(lookAtBone);
			}
			transform = m_entityGo.transform.FindInChildrenTransform("Spine1", includeHidden: true);
			if (transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone2 = new IKSolverLookAt.LookAtBone();
				lookAtBone2.transform = transform;
				lookAtBone2.Initiate(m_lookAtIK?.solver.GetRoot());
				list.Add(lookAtBone2);
			}
			transform = m_entityGo.transform.FindInChildrenTransform("Neck", includeHidden: true);
			if (transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone3 = new IKSolverLookAt.LookAtBone();
				lookAtBone3.transform = transform;
				lookAtBone3.Initiate(m_lookAtIK?.solver.GetRoot());
				list.Add(lookAtBone3);
			}
			m_lookAtIK.solver.spine = list.ToArray();
			list.Clear();
			transform = m_entityGo.transform.FindInChildrenTransform("LeftHeadEyeA01", includeHidden: true);
			if ((object)transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone4 = new IKSolverLookAt.LookAtBone();
				lookAtBone4.transform = transform;
				lookAtBone4.Initiate(m_lookAtIK?.solver.GetRoot());
				lookAtBone4.StoreDefaultLocalState();
				list.Add(lookAtBone4);
			}
			transform = m_entityGo.transform.FindInChildrenTransform("RightHeadEyeA01", includeHidden: true);
			if ((object)transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone5 = new IKSolverLookAt.LookAtBone();
				lookAtBone5.transform = transform;
				lookAtBone5.Initiate(m_lookAtIK?.solver.GetRoot());
				lookAtBone5.StoreDefaultLocalState();
				list.Add(lookAtBone5);
			}
			m_lookAtIK.solver.eyes = list.ToArray();
			AzurCollectionPool<List<IKSolverLookAt.LookAtBone>, IKSolverLookAt.LookAtBone>.Release(list);
			m_lookAtIK.solver.SetForStory(isForStory: true);
		}
	}

	public void SetUseEyesIK(bool useEyesIK)
	{
		m_lookAtIK?.solver.SetUseOverrideEyesWeight(useEyesIK);
	}

	public void SetOverrideEyesWeight(float overrideEyesWeight)
	{
		m_lookAtIK?.solver.SetOverrideEyesWeight(overrideEyesWeight);
	}

	public void SetHeadWeight(float weight)
	{
		if (!(m_lookAtIK == null))
		{
			m_lookAtIK.solver.headWeight = weight;
		}
	}

	public void SetBodyWeight(float weight)
	{
		if (!(m_lookAtIK == null))
		{
			m_lookAtIK.solver.bodyWeight = weight;
		}
	}

	public void SetLookAtSpeed(float speed = 0.3f)
	{
		if (!(m_lookAtController == null))
		{
			m_lookAtController.weightSmoothTime = speed;
		}
	}

	public void LookAtTurnToTargetImmediately()
	{
		if ((bool)m_lookAtController)
		{
			m_lookAtController.TurnToTargetImmediately();
		}
	}

	public void SetLookAtConfig(DormProcessLookAtConfigData config)
	{
		if (!(m_lookAtController == null))
		{
			m_lookAtController.offset = config.Offset;
			m_lookAtController.pivotOffsetFromRoot = config.PivotOffsetFromRoot;
		}
	}

	public void NewSetLookAtTarget(DormProcessActor target, float weightSmoothTime = 0.3f)
	{
		if (target == null)
		{
			NewSetLookAtTarget((Transform)null, weightSmoothTime);
			return;
		}
		Transform target2 = ((target == null) ? null : GetHead(target));
		NewSetLookAtTarget(target2, weightSmoothTime);
	}

	public void NewSetLookAtTarget(Transform target, float weightSmoothTime = 0.3f)
	{
		if (!(m_lookAtController == null))
		{
			if (target == null)
			{
				m_lookAtController.weightSmoothTime = weightSmoothTime;
				m_lookAtController.weight = 0f;
				m_lookAtController.StopLookingTarget(weightSmoothTime + 0.3f);
				return;
			}
			m_lookAtController.ResumeLookingTarget();
			m_lookAtController.weightSmoothTime = weightSmoothTime;
			m_lookAtController.targetSwitchSmoothTime = weightSmoothTime;
			m_lookAtController.weight = 1f;
			m_lookAtController.newTarget = target;
			m_lookAtController.ChangeTarget();
		}
	}

	public void SetClearLookAtLastTarget()
	{
		if (!(m_lookAtController == null))
		{
			m_lookAtController.lastTarget = null;
		}
	}

	public Transform GetHead(DormProcessActor target)
	{
		if (target is DormProcessCharacterActor)
		{
			if (target.m_entityGo == null)
			{
				MJLog.LogError("GetHead {0}.m_entityGo == null", target.gameObject.name, ELogModule.Story);
				return null;
			}
			BiologyAvatar componentInChildren = target.m_entityGo.GetComponentInChildren<BiologyAvatar>();
			if (componentInChildren == null)
			{
				MJLog.LogError("GetHead {0}.m_BiologyData == null", target.gameObject.name, ELogModule.Story);
				return null;
			}
			return componentInChildren.bone.headRoot;
		}
		if (target != null)
		{
			return target.Tran;
		}
		return null;
	}

	public Transform GetHead(Transform target)
	{
		if (target == null)
		{
			return null;
		}
		BiologyAvatar componentInChildren = target.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren == null)
		{
			return target;
		}
		return componentInChildren.bone.headRoot;
	}

	public void SetUseBodyWeight(bool useBodyWeight)
	{
		if (!(m_lookAtIK == null))
		{
			m_lookAtIK.solver.useBodyWeight = useBodyWeight;
		}
	}

	public Transform InitBodyBone(DormProcessActor target)
	{
		if (target is DormProcessCharacterActor)
		{
			if (target.m_entityGo == null)
			{
				return null;
			}
			return target.m_entityGo.transform.FindInChildrenTransform("Spine", includeHidden: true);
		}
		if (target != null)
		{
			return target.Tran;
		}
		return null;
	}

	public void RestoreIKBoneSave()
	{
		if (GetEntityGo == null)
		{
			return;
		}
		LookAtIKRestore component = GetComponent<LookAtIKRestore>();
		if (component == null)
		{
			return;
		}
		restoreIKBonePath = new string[component.childBone.Count];
		string oldValue = GetEntityGo.transform.GetTransformFullPath() + '/';
		int count = component.childBone.Count;
		restoreWeight = component.weight;
		for (int i = 0; i < count; i++)
		{
			if (component.childBone.get_Item(i) != null)
			{
				string transformFullPath = component.childBone.get_Item(i).GetTransformFullPath();
				restoreIKBonePath[i] = transformFullPath.Replace(oldValue, "");
			}
		}
	}

	public void RestoreIKBoneLoad()
	{
		if (GetEntityGo == null)
		{
			return;
		}
		LookAtIKRestore component = GetComponent<LookAtIKRestore>();
		if (component == null)
		{
			return;
		}
		component.childBone.Clear();
		component.weight = restoreWeight;
		string[] array = restoreIKBonePath;
		foreach (string n in array)
		{
			Transform transform = GetEntityGo.transform.Find(n);
			if (transform != null)
			{
				component.childBone.Add(transform);
			}
		}
	}

	public void InitBlinkEye()
	{
		if (Application.isPlaying)
		{
			m_BlinkEye = m_entityGo.GetAddComponent<BSBlinkEye>();
		}
		else
		{
			m_BlinkEye = gameObject.GetAddComponent<BSBlinkEye>();
		}
		m_BlinkEye.pairEyeMove = false;
		m_BlinkEye.XMove = 0f;
		m_BlinkEye.YMove = 0f;
		m_BlinkEye.Reset();
		m_BlinkEye.Init();
		m_BlinkEye.isEyeBlinkEnabled = blinkEyeData.enabled;
		m_BlinkEye.enableBlink = blinkEyeData.enabled;
		m_BlinkEye.minBlink = blinkEyeData.min;
		m_BlinkEye.maxBlink = blinkEyeData.max;
		m_BlinkEye.blinkDuration = blinkEyeData.duration;
		m_BlinkEye.resetToOpen = blinkEyeData.resetToOpen;
		m_BlinkEye.resetToClose = blinkEyeData.resetToClose;
		m_BlinkEye.SetEyeMoveCallback(BlinkEyeSetEyeOffset, BlinkEyeCloseEyeOffset);
		InitShakeEyes(shakeEyeData);
	}

	private void BlinkEyeSetEyeOffset(Transform leftEye, Transform rightEye, float xMove, float yMove)
	{
		control?.SetEyeOffset(xMove, yMove, DormProcessCharacterAnimationControl.EEyeOffsetReason.BlinkEye);
	}

	private void BlinkEyeCloseEyeOffset()
	{
		control?.CloseEyeOffset(DormProcessCharacterAnimationControl.EEyeOffsetReason.BlinkEye);
	}

	public void EnableBlinkEye(bool isEnable)
	{
		m_BlinkEye.isEyeBlinkEnabled = isEnable;
		m_BlinkEye.enableBlink = isEnable;
	}

	public void ResetToOpenStatus()
	{
		m_BlinkEye.ResetToOpenStatus();
	}

	public void SetBlinkOpen()
	{
		m_BlinkEye.resetToOpen = true;
		m_BlinkEye.resetToClose = false;
		m_BlinkEye.ResetBlinking();
	}

	public void SetBlinkClose()
	{
		m_BlinkEye.resetToOpen = false;
		m_BlinkEye.resetToClose = true;
		m_BlinkEye.ResetBlinking();
	}

	public void SetMinMaxBlink(float min, float max)
	{
		m_BlinkEye.minBlink = min;
		m_BlinkEye.maxBlink = max;
	}

	public void SetBlinkDuration(float duration)
	{
		m_BlinkEye.blinkDuration = duration;
	}

	public void InitShakeEyes(ShakeEyeData data)
	{
		m_BlinkEye.shakeEyes.enableShake = data.enabled;
		m_BlinkEye.shakeEyes.intervalMin = data.intervalMin;
		m_BlinkEye.shakeEyes.intervalMax = data.intervalMax;
		m_BlinkEye.shakeEyes.duration = data.duration;
		m_BlinkEye.shakeEyes.amplitudeMin = data.amplitudeMin;
		m_BlinkEye.shakeEyes.amplitudeMax = data.amplitudeMax;
		m_BlinkEye.shakeEyes.shakeCurve = data.shakeCurve;
	}

	public void EnableShakeEyes(bool isEnable)
	{
		m_BlinkEye.shakeEyes.enableShake = isEnable;
		if (!isEnable)
		{
			m_BlinkEye.shakeEyes.ResetRotation();
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (!m_CheckBiologyDataLoaded)
		{
			return;
		}
		if (m_BiologyData != null)
		{
			bool flag = true;
			foreach (KeyValuePair<string, AvatarPart> item in m_BiologyData.part.avatarPartMap)
			{
				if (!item.Value.isLoaded)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				m_CheckBiologyDataLoaded = false;
				charFakeLight?.SetCharacterList(m_entityGo);
			}
		}
		else
		{
			m_CheckBiologyDataLoaded = false;
		}
	}

	public override void Destroy()
	{
		if (!m_IsDestroy)
		{
			m_IsDestroy = true;
			if (control != null)
			{
				control.Destroy();
			}
			m_OnLoadComplete = null;
			m_EmojiController = null;
			m_FaceExpression = null;
			m_lookAtIK?.SetForceUpdate(force: false);
			m_BlinkEye?.SetEyeMoveCallback(null, null);
			ReleaseAssetReference();
		}
	}

	public override void OnSectionEnd()
	{
		OnSectionEnd_FaceExpression();
	}

	private void EnableMotionRenderElements()
	{
		if (!(m_entityGo == null))
		{
			MotionRenderElement[] componentsInChildren = m_entityGo.GetComponentsInChildren<MotionRenderElement>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.SetActive(value: true);
			}
		}
	}

	private void OnSectionEnd_FaceExpression()
	{
		if (!(FaceExpression == null))
		{
			FaceExpression.ResumeDefaultExpression();
			if ((object)control == null)
			{
				DormProcessCharacterAnimationControl dormProcessCharacterAnimationControl = (control = GetComponent<DormProcessCharacterAnimationControl>());
			}
			if (control != null)
			{
				control.DestroyAllStates(11);
				control.DestroyAllStates(12);
			}
		}
	}

	public void SetKiboEmoji(EmoteIndexType eyeIndex, EmoteIndexType mouthIndex)
	{
		if (control == null)
		{
			return;
		}
		if (m_EmojiController == null && m_entityGo != null)
		{
			m_EmojiController = m_entityGo.GetComponent<KiboExpression>();
		}
		if (m_EmojiController == null)
		{
			return;
		}
		m_EmojiController.SetEye((int)eyeIndex);
		m_EmojiController.SetMouth((int)mouthIndex);
		if (eyeIndex == EmoteIndexType.None && mouthIndex == EmoteIndexType.None)
		{
			control.ReleaseAllBlendShapeBySource(DormProcessCharacterAnimationControl.BlendShapeSource.Emoji);
			return;
		}
		control.SetBlendShapesWithSource(0f, DormProcessCharacterAnimationControl.BlendShapeSource.Emoji, setAll: true);
		control.SetNoneBlendShapesWithSource(100f, DormProcessCharacterAnimationControl.BlendShapeSource.Emoji);
		if (gameObject.name == "pre_2_81_500360" && eyeIndex != EmoteIndexType.None)
		{
			control.SetBlendShapeValueWithSource("eyelash_none_l", -1f, DormProcessCharacterAnimationControl.BlendShapeSource.Emoji);
			control.SetBlendShapeValueWithSource("eyelash_none_r", -1f, DormProcessCharacterAnimationControl.BlendShapeSource.Emoji);
		}
	}
}
