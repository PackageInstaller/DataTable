using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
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

namespace Lens.Gameplay.Story;

[Serializable]
public class CharacterActor : StoryActor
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

	[Flags]
	public enum EBlinkEyeCloseMask
	{
		None = 0,
		Expression = 1,
		LookAt = 2,
		BlinkClip = 4,
		Emoji = 8
	}

	[ReadOnly]
	public int unitId;

	[HideInInspector]
	public string resPath;

	[HideInInspector]
	public long modelUid;

	public GameObject assetReference;

	private AssetOperation m_AssetRefPrefabHandle;

	public bool isMainPlayer;

	public BiologyAvatarData avatarData = new BiologyAvatarData();

	public FakeLightData fakeLightData;

	public MagicaClothData magicaClothData;

	private Action m_OnLoadComplete;

	private bool m_isInit;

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

	private bool _isHideFace;

	private bool _isHideHair;

	private EBlinkEyeCloseMask m_BlinkCloseMask;

	private bool m_IsPupilSwayEnabled;

	private float m_PupilSwayPeriod;

	private float m_PupilSwayAmplitudeMin;

	private float m_PupilSwayAmplitudeMax;

	private float m_PupilSwayPhase;

	private PupilControl m_PupilControl;

	public override int ConfigId => unitId;

	public CharacterFakeLightDir charFakeLight { get; private set; }

	public StoryCharacterAnimationControl control { get; private set; }

	public StoryAvatar avatar { get; private set; }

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

	public override void Init()
	{
		base.Init();
		if (m_isInit)
		{
			return;
		}
		m_isInit = true;
		m_IKInited = false;
		avatar = new StoryAvatar();
		avatar.Init(null, this);
		if (fakeLightData == null)
		{
			fakeLightData = new FakeLightData();
		}
		AutoLoadAssetReferernce();
		control = gameObject.GetAddComponent<StoryCharacterAnimationControl>();
		control.Init();
		control.ClearBlendShapeMultiSourceValues();
		FaceExpression?.ClearAllEmojiTransformValues();
		if (isMainPlayer)
		{
			AzurWorld.StoryMgr.controller.TryCreateMainPlayer();
		}
		StoryRuntimeHelper.InitStoryCharacterAnimationControlClips(this);
		bool flag = false;
		if (isMainPlayer)
		{
			if (!flag)
			{
				GameObject mainPlayerGo = AzurWorld.StoryMgr.controller.mainPlayerGo;
				_ = mainPlayerGo == null;
				m_entityGo = mainPlayerGo;
				Vector3 localScale = m_entityGo.transform.localScale;
				m_entityGo.transform.SetParent(transform);
				m_entityGo.transform.localPosition = Vector3.zero;
				m_entityGo.transform.localRotation = Quaternion.identity;
				m_entityGo.transform.localScale = localScale;
			}
			StoryAvatar mainPlayerAvatar = AzurWorld.StoryMgr.controller.mainPlayerAvatar;
			if (mainPlayerAvatar != null)
			{
				avatar?.Destroy();
				avatar = mainPlayerAvatar;
				avatar.SetCharacterActor(this);
			}
			OnAvatarLoaded();
			return;
		}
		if (m_entityGo != null)
		{
			BiologyAvatar componentInChildren = m_entityGo.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
			avatar.Init(componentInChildren, this);
		}
		avatar.CheckLoaded(() =>
		{
			if (avatar.biologyAvatar != null)
			{
				SetCharacter(avatar.biologyAvatar.gameObject);
				m_entityGo = avatar.biologyAvatar.gameObject;
			}
			else
			{
				m_entityGo = null;
			}
			OnAvatarLoaded();
		});
	}

	private void OnAvatarLoaded()
	{
		IsLoadCompleted = true;
		InitComponent();
		m_OnLoadComplete?.Invoke();
		m_OnLoadComplete = null;
	}

	private void InitComponent()
	{
		RefreshCharacterFakeLight(setCharList: true);
		InitIKComponent();
		InitBlinkEye();
		EnableMotionRenderElements();
		EnableSimpleAO();
		RestoreIKBoneLoad();
	}

	private void AutoLoadAssetReferernce()
	{
		if (!Application.isPlaying || StoryManager.IsEditingMode || isMainPlayer || unitId == 0)
		{
			return;
		}
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		if (data == null || data.model.Length == 0)
		{
			MJLog.LogError("[StoryProject]:unit表配置未找到或model为空 unitId={0}", unitId, ELogModule.Story);
			return;
		}
		string text = Path.GetFileNameWithoutExtension(data.model[0]).Replace("pre_", "");
		if (assetReference == null || !assetReference.name.EndsWith(text))
		{
			string text2 = $"Assets/Program/Avatar/PV/Prefab/pre_{text}.prefab";
			GameObject asset = StoryRuntimeHelper.GetAsset<GameObject>(text2, out m_AssetRefPrefabHandle);
			if (asset != null)
			{
				assetReference = asset;
			}
			else
			{
				MJLog.LogError("[StoryProject]:角色prefab加载失败 unitId={0} path={1}", unitId, text2, ELogModule.Story);
			}
		}
	}

	private void ReleaseAssetReference()
	{
		if (m_entityGo != null)
		{
			UnityEngine.Object.Destroy(m_entityGo);
			m_entityGo = null;
		}
		m_AssetRefPrefabHandle.Dispose();
		m_AssetRefPrefabHandle = default;
	}

	public void AddLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Combine(m_OnLoadComplete, cb);
	}

	public void RemoveLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Remove(m_OnLoadComplete, cb);
	}

	private void SetCharacter(GameObject obj)
	{
		if (!(obj == null))
		{
			obj.transform.SetParent(transform);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
		}
	}

	public void UnLoadCharacter()
	{
		if (m_entityGo != null)
		{
			StoryResManager.UnLoadRes(m_entityGo);
			m_entityGo = null;
		}
	}

	public override void OnBeforeSave()
	{
		RestoreIKBoneSave();
		FakeLightAttachSave();
		if (m_entityGo != null)
		{
			m_entityGo.transform.SetParent(AzurWorld.StoryMgr.StoryRoot.transform);
			m_tmpSaveEntityGo = m_entityGo;
			m_entityGo = null;
		}
		if (m_BlinkEye != null)
		{
			m_tmpRightEyeBone = m_BlinkEye.rightEyeBone;
			m_tmpLeftEyeBone = m_BlinkEye.leftEyeBone;
			m_BlinkEye.rightEyeBone = null;
			m_BlinkEye.leftEyeBone = null;
			if (m_lookAtIK != null && m_lookAtIK.solver != null)
			{
				m_tmpSaveLookAt = m_lookAtIK.solver.target;
				m_lookAtIK.solver.target = null;
				m_lookAtController.target = null;
				m_lookAtController.lastTarget = null;
			}
		}
		if ((object)control == null)
		{
			StoryCharacterAnimationControl storyCharacterAnimationControl = (control = GetComponent<StoryCharacterAnimationControl>());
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
			m_entityGo = m_tmpSaveEntityGo;
		}
		if (m_entityGo != null)
		{
			m_entityGo.transform.SetParent(transform);
			m_entityGo.transform.localPosition = Vector3.zero;
			m_entityGo.transform.localRotation = Quaternion.identity;
			m_entityGo.transform.localScale = Vector3.one;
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
			StoryCharacterAnimationControl storyCharacterAnimationControl = (control = gameObject.GetAddComponent<StoryCharacterAnimationControl>());
		}
	}

	public void RefreshCharacterFakeLight(bool setCharList)
	{
		if (m_entityGo == null || fakeLightData == null)
		{
			return;
		}
		if (fakeLightData.enabled)
		{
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

	private void InitIKComponent()
	{
		if (m_IKInited)
		{
			return;
		}
		m_IKInited = true;
		m_lookAtIK = gameObject.GetOrAddComponent<LookAtIK>();
		m_lookAtIK.solver.Initiate(base.transform);
		m_lookAtIK.solver.IKPositionWeight = 0f;
		m_lookAtIK.SetForceUpdate(force: true);
		m_lookAtController = gameObject.GetOrAddComponent<LookAtController>();
		m_lookAtController.ik = m_lookAtIK;
		m_lookAtIK.solver.head.transform = GetHead(this);
		_ = m_lookAtIK.solver.head.transform == null;
		if (m_entityGo != null)
		{
			List<IKSolverLookAt.LookAtBone> list = AzurCollectionPool<List<IKSolverLookAt.LookAtBone>, IKSolverLookAt.LookAtBone>.Get();
			list.Clear();
			Transform transform = m_entityGo.transform.FindInChildrenTransform("Spine", includeHidden: true);
			if (transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone = new IKSolverLookAt.LookAtBone();
				lookAtBone.transform = transform;
				lookAtBone.Initiate(m_lookAtIK.solver.GetRoot());
				list.Add(lookAtBone);
			}
			transform = m_entityGo.transform.FindInChildrenTransform("Spine1", includeHidden: true);
			if (transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone2 = new IKSolverLookAt.LookAtBone();
				lookAtBone2.transform = transform;
				lookAtBone2.Initiate(m_lookAtIK.solver.GetRoot());
				list.Add(lookAtBone2);
			}
			transform = m_entityGo.transform.FindInChildrenTransform("Neck", includeHidden: true);
			if (transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone3 = new IKSolverLookAt.LookAtBone();
				lookAtBone3.transform = transform;
				lookAtBone3.Initiate(m_lookAtIK.solver.GetRoot());
				list.Add(lookAtBone3);
			}
			m_lookAtIK.solver.spine = list.ToArray();
			list.Clear();
			transform = m_entityGo.transform.FindInChildrenTransform("LeftHeadEyeA01", includeHidden: true);
			if ((object)transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone4 = new IKSolverLookAt.LookAtBone();
				lookAtBone4.transform = transform;
				lookAtBone4.Initiate(m_lookAtIK.solver.GetRoot());
				lookAtBone4.StoreDefaultLocalState();
				list.Add(lookAtBone4);
			}
			transform = m_entityGo.transform.FindInChildrenTransform("RightHeadEyeA01", includeHidden: true);
			if ((object)transform != null)
			{
				IKSolverLookAt.LookAtBone lookAtBone5 = new IKSolverLookAt.LookAtBone();
				lookAtBone5.transform = transform;
				lookAtBone5.Initiate(m_lookAtIK.solver.GetRoot());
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
		m_lookAtIK.solver.SetUseOverrideEyesWeight(useEyesIK);
	}

	public void SetOverrideEyesWeight(float overrideEyesWeight)
	{
		m_lookAtIK.solver.SetOverrideEyesWeight(overrideEyesWeight);
	}

	public void SetHeadWeight(float weight)
	{
		m_lookAtIK.solver.headWeight = weight;
	}

	public void SetBodyWeight(float weight)
	{
		m_lookAtIK.solver.bodyWeight = weight;
	}

	public void SetLookAtSpeed(float speed = 0f)
	{
		m_lookAtController.weightSmoothTime = speed;
		m_lookAtController.targetSwitchSmoothTime = speed;
		m_lookAtController.smoothTurnTowardsTarget = speed > 0f;
	}

	public void LookAtTurnToTargetImmediately()
	{
		if ((bool)m_lookAtController)
		{
			m_lookAtController.TurnToTargetImmediately();
		}
	}

	public void NewSetLookAtTarget(StoryActor target, float weightSmoothTime = 0.3f)
	{
		if (target == null)
		{
			m_lookAtController.weightSmoothTime = weightSmoothTime;
			m_lookAtController.targetSwitchSmoothTime = weightSmoothTime;
			m_lookAtController.weight = 1f;
			m_lookAtController.StopLookingTarget();
		}
		else
		{
			m_lookAtController.weight = 1f;
			Transform newTarget = ((target == null) ? null : GetHead(target));
			m_lookAtController.newTarget = newTarget;
			m_lookAtController.ChangeTarget();
		}
	}

	public Transform GetHead(StoryActor target)
	{
		if (target is CharacterActor)
		{
			if (target.m_entityGo == null)
			{
				MJLog.LogError("GetHead {0}.m_entityGo == null", target.gameObject.name, ELogModule.Story);
				return null;
			}
			BiologyAvatar component = target.m_entityGo.GetComponent<BiologyAvatar>();
			if (component == null)
			{
				MJLog.LogError("GetHead {0}.m_BiologyData == null", target.gameObject.name, ELogModule.Story);
				return null;
			}
			return component.headRoot;
		}
		if (target != null)
		{
			return target.Tran;
		}
		return null;
	}

	public void SetUseBodyWeight(bool useBodyWeight)
	{
		m_lookAtIK.solver.useBodyWeight = useBodyWeight;
	}

	public Transform InitBodyBone(StoryActor target)
	{
		if (target is CharacterActor)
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
		component.Clear();
		if (isMainPlayer && !m_layout.rootSection.isMale)
		{
			MainFemaleData component2 = GetComponent<MainFemaleData>();
			if (component2 != null && component2.restoreConfig != null)
			{
				component.restoreConfig = component2.restoreConfig;
				component.restoreConfigDataName = component2.restoreConfigDataName;
				component.LoadRestoreConfig();
			}
			return;
		}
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
		if (m_BlinkEye == null)
		{
			m_BlinkEye = gameObject.GetAddComponent<BSBlinkEye>();
			m_BlinkEye.pairEyeMove = false;
			m_BlinkEye.XMove = 0f;
			m_BlinkEye.YMove = 0f;
		}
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
		control?.SetEyeOffset(xMove, yMove, StoryCharacterAnimationControl.EEyeOffsetReason.BlinkEye);
	}

	private void BlinkEyeCloseEyeOffset()
	{
		control?.CloseEyeOffset(StoryCharacterAnimationControl.EEyeOffsetReason.BlinkEye);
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
		TickPupilSway(deltaTime);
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
			if (avatar != null)
			{
				avatar.Destroy();
				avatar = null;
			}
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

	private void EnableSimpleAO()
	{
		if (!(m_entityGo == null))
		{
			SimpleAO[] componentsInChildren = m_entityGo.GetComponentsInChildren<SimpleAO>(includeInactive: true);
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
				StoryCharacterAnimationControl storyCharacterAnimationControl = (control = GetComponent<StoryCharacterAnimationControl>());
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
			control.ReleaseAllBlendShapeBySource(StoryCharacterAnimationControl.BlendShapeSource.Emoji, StoryCharacterAnimationControl.EBlendType.None);
			return;
		}
		control.SetBlendShapesWithSource(0f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, setAll: true, setEyeBrow: false, setEyeLash: false, setMouth: false, StoryCharacterAnimationControl.EBlendType.None);
		control.SetNoneBlendShapesWithSource(100f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, StoryCharacterAnimationControl.EBlendType.None);
		if (avatar != null && avatar.biologyAvatar != null && avatar.biologyAvatar.name == "pre_2_81_500360" && eyeIndex != EmoteIndexType.None)
		{
			control.SetBlendShapeValueWithSource("eyelash_none_l", -1f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
			control.SetBlendShapeValueWithSource("eyelash_none_r", -1f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
		}
	}

	public void SetHideFaceHair(bool hideFace, bool hideHair)
	{
		_isHideFace = hideFace;
		_isHideHair = hideHair;
		ApplyHideFaceHair();
	}

	private void ApplyHideFaceHair()
	{
		if (avatar == null)
		{
			return;
		}
		BiologyAvatar biologyAvatar = avatar.biologyAvatar;
		if (biologyAvatar == null || biologyAvatar.partModel == null || biologyAvatar.partModel.partData == null)
		{
			return;
		}
		foreach (AvatarPart value in biologyAvatar.partModel.partData.avatarPartMap.Values)
		{
			if ((value.partType & PartAsset.PartType.face) != 0)
			{
				value.ApplyEnable(!_isHideFace, ERenderLayer.CharacterActor);
			}
			else if (value.partType == PartAsset.PartType.hair)
			{
				value.ApplyEnable(!_isHideHair, ERenderLayer.CharacterActor);
			}
		}
		biologyAvatar.modelControl.shadowBev.SetAllForceShadowWhenDisabled(_isHideFace || _isHideHair);
	}

	public EBlinkEyeCloseMask GetBlinkCloseMask()
	{
		return m_BlinkCloseMask;
	}

	public void CloseBlinkEye(EBlinkEyeCloseMask reason)
	{
		m_BlinkCloseMask |= reason;
		ApplyBlinkEyeState();
	}

	public void OpenBlinkEye(EBlinkEyeCloseMask reason)
	{
		m_BlinkCloseMask &= ~reason;
		ApplyBlinkEyeState();
	}

	private void ApplyBlinkEyeState()
	{
		if (!(m_BlinkEye == null))
		{
			bool flag = blinkEyeData.enabled && m_BlinkCloseMask == EBlinkEyeCloseMask.None;
			m_BlinkEye.isEyeBlinkEnabled = flag;
			m_BlinkEye.enableBlink = flag;
		}
	}

	public void ChangeBiologyAvatarLod(PartAsset.LodLv lodLv = PartAsset.LodLv.extra, bool lockLod = false)
	{
		StoryLodChangeQueue.Enqueue(this, lodLv, lockLod);
	}

	public void ReBindBlendShape()
	{
		if (control != null)
		{
			control.BindBlendShapes(clear: true);
		}
	}

	public void ExecuteLodChange(PartAsset.LodLv lodLv, bool lockLod)
	{
		if (avatar != null)
		{
			avatar.ExecuteLodChange(avatar.biologyAvatar, lodLv, lockLod);
		}
	}

	public void SetPupilSway(float period, float amplitudeMin, float amplitudeMax)
	{
		if (!m_IsPupilSwayEnabled)
		{
			m_PupilSwayPhase = 0f;
		}
		m_IsPupilSwayEnabled = true;
		m_PupilSwayPeriod = period;
		m_PupilSwayAmplitudeMin = amplitudeMin;
		m_PupilSwayAmplitudeMax = amplitudeMax;
	}

	public void ClosePupilSway()
	{
		m_IsPupilSwayEnabled = false;
		m_PupilSwayPhase = 0f;
		PupilControl pupilControl = GetPupilControl();
		if (pupilControl != null)
		{
			pupilControl.rotateAngle1 = 0f;
			pupilControl.rotateAngle2 = 0f;
			pupilControl.UpdatePart();
		}
	}

	public void TickPupilSway(float deltaTime)
	{
		if (!m_IsPupilSwayEnabled || m_PupilSwayPeriod <= 0f)
		{
			return;
		}
		PupilControl pupilControl = GetPupilControl();
		if (!(pupilControl == null))
		{
			m_PupilSwayPhase += deltaTime / m_PupilSwayPeriod;
			if (m_PupilSwayPhase > 2f)
			{
				m_PupilSwayPhase -= 2f;
			}
			float t = Mathf.PingPong(m_PupilSwayPhase, 1f);
			pupilControl.rotateAngle2 = (pupilControl.rotateAngle1 = Mathf.Lerp(m_PupilSwayAmplitudeMin, m_PupilSwayAmplitudeMax, t));
			pupilControl.UpdatePart();
		}
	}

	private PupilControl GetPupilControl()
	{
		if (m_PupilControl == null && m_entityGo != null)
		{
			m_PupilControl = m_entityGo.GetComponentInChildren<PupilControl>();
		}
		return m_PupilControl;
	}
}
