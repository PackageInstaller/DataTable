using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using MagicaCloth;
using Model;
using UnityEngine;
using cfg;
using cfg.common;
using com.csnap.framework.asset;

public class LobbyRoleGObjInfo
{
	public int roleBaseId;

	public int roleSkinId;

	public int roleSkinIdLoaded;

	public GameObject gObj;

	public Vector3 originScale;

	public Vector3 initPos;

	public Vector3 initRot;

	public Vector3 initScale;

	public int tbFormationCameraID;

	private Action<LobbyRoleGObjInfo> callBack;

	private bool bIsAsync = true;

	public bool bLoadFinished;

	public bool bNeedRecycle;

	public string subTag;

	public string avatarPath;

	private HashSet<string> subTagDependency;

	public bool loadSubpackage;

	public const string K_STATEMACHINE_GESTURE = "Lobby_Emotions";

	public TransformSocketMap socketMap;

	public Animator animator;

	public LobbyAnimatorState animatorState;

	private List<LobbyRoleAnimationEffect> animationEffectList;

	private ERoleAnimatorType eRoleAnimatorType;

	public DirectorData directorData;

	public bool bIsBroken;

	public RoleLodGroupController lodGroupController;

	public List<Material> materials;

	private Dictionary<string, List<int>> materialsMap;

	public PlanarShadowController fakeShadow;

	private static Dictionary<string, string> m_BrokenMaterials;

	public bool bShowTimelineScene;

	public List<int> voiceList;

	private bool _isDownloading;

	public string animationAvatarIdle = "Lobby_Pose_Idle02";

	private bool bTimelineInterrupt;

	public Vector3 pos
	{
		get
		{
			if (gObj != null)
			{
				return gObj.transform.position;
			}
			return Vector3.zero;
		}
	}

	public Vector3 localPos
	{
		get
		{
			if (gObj != null)
			{
				return gObj.transform.localPosition;
			}
			return Vector3.zero;
		}
	}

	public Quaternion rot
	{
		get
		{
			if (gObj != null)
			{
				return gObj.transform.rotation;
			}
			return default;
		}
	}

	public Vector3 localEuler
	{
		get
		{
			if (gObj != null)
			{
				return gObj.transform.localEulerAngles;
			}
			return Vector3.zero;
		}
	}

	public LobbyRoleGObjInfo(int roleId, int skinId, Vector3 pos, Vector3 rot, Vector3 scale, bool isBroken, Action<LobbyRoleGObjInfo> callback = null, bool bIsAsync = true, bool loadSubpackage = true)
	{
		InitId(roleId, skinId);
		InitCallBack(callback);
		InitTransform(pos, rot, scale);
		InitIsBroken(isBroken);
		InitIsAsync(bIsAsync);
		this.loadSubpackage = loadSubpackage;
		Load();
	}

	private void InitListeners()
	{
		_isDownloading = false;
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			Tables tables = PbConfigManager.GetTables();
			RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinId);
			RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
			subTag = AssetBundleManager.GetSubpackageTag(roleAvatarConfig.Lobbyassetname);
			avatarPath = roleAvatarConfig.Lobbyassetname;
			if (!string.IsNullOrEmpty(subTag))
			{
				subTagDependency = new HashSet<string>();
				SubpackageDownloadUnitManager.GetDependents(subTag, ref subTagDependency);
			}
		}
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
		Signals.Get<RoleAnimTiggerVFXSignal>().AddListener(OnAnimVFXTrigger);
		Signals.Get<LobbyRoleAnimNameChanged>().AddListener(ClearAnimationEffectList);
		Signals.Get<OnSubPackageOpen>().AddListener(ChangeDownloadMat);
	}

	private void RemoveListeners()
	{
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnAssetsTagCompletedSignal);
		Signals.Get<RoleAnimTiggerVFXSignal>().RemoveListener(OnAnimVFXTrigger);
		Signals.Get<LobbyRoleAnimNameChanged>().RemoveListener(ClearAnimationEffectList);
		Signals.Get<OnSubPackageOpen>().RemoveListener(ChangeDownloadMat);
	}

	private void OnAssetsTagCompletedSignal(string subTag)
	{
		if (subTagDependency != null && subTagDependency.Contains(subTag) && CanAssetLoad())
		{
			Reload();
		}
	}

	public bool CanAssetLoad()
	{
		return AssetCtrl.CanLoadTemp(avatarPath);
	}

	private void OnAnimVFXTrigger(string vfxName)
	{
		LobbyRoleAnimationEffect lobbyRoleAnimationEffect = MonoSingleton<LobbyFactory>.Instance.PopRoleAnimEffect(vfxName);
		if (lobbyRoleAnimationEffect != null && lobbyRoleAnimationEffect.gObj != null)
		{
			lobbyRoleAnimationEffect.gObj.transform.parent = gObj.transform;
			lobbyRoleAnimationEffect.gObj.transform.localPosition = Vector3.zero;
			lobbyRoleAnimationEffect.gObj.transform.localScale = Vector3.one;
			lobbyRoleAnimationEffect.gObj.transform.localEulerAngles = Vector3.zero;
			if (animationEffectList == null)
			{
				animationEffectList = new List<LobbyRoleAnimationEffect>();
			}
			animationEffectList.Add(lobbyRoleAnimationEffect);
		}
	}

	private void ClearAnimationEffectList()
	{
		if (animationEffectList != null && animationEffectList.Count > 0)
		{
			for (int num = animationEffectList.Count - 1; num >= 0; num--)
			{
				animationEffectList.get_Item(num).ClearData();
				animationEffectList.RemoveAt(num);
			}
			animationEffectList.Clear();
			animationEffectList = null;
		}
	}

	public void InitId(int roleId, int skinId)
	{
		roleBaseId = roleId;
		roleSkinId = skinId;
		roleSkinIdLoaded = MonoSingleton<LobbyFactory>.Instance.GetRoleSkinId(roleBaseId, roleSkinId);
		bLoadFinished = false;
	}

	public void InitIsAsync(bool isAsync)
	{
		bIsAsync = isAsync;
	}

	public void InitIsBroken(bool isBroken)
	{
		bIsBroken = isBroken;
	}

	private void InitTransform(Vector3 pos, Vector3 rot, Vector3 scale)
	{
		initPos = pos;
		initRot = rot;
		initScale = scale;
	}

	public void InitCallBack(Action<LobbyRoleGObjInfo> callback)
	{
		callBack = callback;
	}

	private void InitVoiceList()
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleBaseId);
		if (roleBaseConfig == null || roleBaseConfig.VoiceConfigGroupIndex == 0)
		{
			return;
		}
		if (voiceList == null)
		{
			voiceList = new List<int>();
		}
		for (int i = 0; i < PbConfigManager.GetTables().TbVoiceConfig.DataList.Count; i++)
		{
			VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.DataList.get_Item(i);
			if (voiceConfig.Group == roleBaseConfig.VoiceConfigGroupIndex)
			{
				voiceList.Add(voiceConfig.Id);
			}
		}
	}

	public void Load()
	{
		MonoSingleton<UIViewManager>.Instance.LockUITouch();
		InitListeners();
		if (bIsAsync)
		{
			MonoSingleton<LobbyFactory>.Instance.GetRoleObjAsync(roleSkinIdLoaded, CreateGObjCb);
		}
		else
		{
			MonoSingleton<LobbyFactory>.Instance.GetRoleGObj(roleSkinIdLoaded, CreateGObjCb);
		}
	}

	public void Reload()
	{
		if (bLoadFinished)
		{
			bLoadFinished = false;
			Signals.Get<RoleGObjReloaded>().Dispatch(roleSkinId);
			MonoSingleton<LobbyFactory>.Instance.RecycleRoleObj(this);
			roleSkinIdLoaded = MonoSingleton<LobbyFactory>.Instance.GetRoleSkinId(roleBaseId, roleSkinId);
			Load();
			Signals.Get<OnSubPackageLoaded>().Dispatch(subTag);
		}
	}

	private void CreateGObjCb(GameObject roleGObj, bool isCreateNew)
	{
		MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
		bLoadFinished = true;
		if (roleGObj == null)
		{
			return;
		}
		gObj = roleGObj;
		eRoleAnimatorType = ERoleAnimatorType.None;
		if (bNeedRecycle)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleRoleGobj(this);
			return;
		}
		if (gObj != null)
		{
			Tables tables = PbConfigManager.GetTables();
			RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinIdLoaded);
			RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
			animator = gObj.GetComponent<Animator>();
			if (isCreateNew)
			{
				GameObject gameObject = new GameObject("collider");
				gameObject.transform.SetParent(gObj.transform);
				gameObject.layer = LayerMask.NameToLayer("GamePlay/Layer_Pawn");
				CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
				capsuleCollider.center = new Vector3(0f, 0.75f, 0f);
				capsuleCollider.radius = 0.2f;
				capsuleCollider.height = 1.8f;
				MonoSingleton<LobbyFactory>.Instance.SetRoleOriginalAnim(roleSkinIdLoaded, animator.runtimeAnimatorController);
			}
			lodGroupController = gObj.GetComponent<RoleLodGroupController>();
			socketMap = gObj.GetComponent<TransformSocketMap>();
			animatorState = gObj.GetComponent<LobbyAnimatorState>();
			InitMaterials();
			if (socketMap.m_SocketMap != null && socketMap.m_SocketMap.ContainsKey("FakePlanarShadow"))
			{
				fakeShadow = ((Dictionary<string, Transform>)socketMap.m_SocketMap).get_Item("FakePlanarShadow").GetComponent<PlanarShadowController>();
				if (fakeShadow != null)
				{
					fakeShadow.m_RadiusScale = 4.5f;
					fakeShadow.m_CustomLight = ModelFacade4Lobby.GetModel<ModelLobby>().GetScenePrefabFakeShadowLight(E_LobbyScene_Type.Lobby);
					fakeShadow.transform.localScale = new Vector3(3.5f, 2f, 3.5f);
					fakeShadow.m_EnlightScale = 1f;
					fakeShadow.m_Renderers.Clear();
					for (int i = 0; i < socketMap.m_SkinedMeshRendererList.Count; i++)
					{
						fakeShadow.m_Renderers.Add(socketMap.m_SkinedMeshRendererList.get_Item(i));
					}
				}
			}
			if (roleSkin.Track.Count > 0 && animatorState != null)
			{
				animatorState.SetTimelineCameraTime(roleSkin.Track.get_Item(1), roleSkin.Track.get_Item(2), roleSkin.Track.get_Item(0), (roleSkin.Track.Count != 4) ? 1 : ((int)roleSkin.Track.get_Item(3)));
			}
			GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10011);
			gObj.transform.localScale = Vector3.one * gameConst.FloatData * roleAvatarConfig.AvatarScaling * 0.01f;
			originScale = gObj.transform.localScale;
			gObj.SetActive(value: true);
			bool flag = false;
			if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && loadSubpackage)
			{
				if (roleSkinIdLoaded != roleSkinId)
				{
					flag = true;
					ChangeMaterials(isDownloadMat: true);
				}
				SubpackageProgressViewManager.Instance.DownLoadTag(subTag);
			}
			if (!flag)
			{
				gObj.transform.SetParent(null);
				ChangeRoleAnimatorType(ERoleAnimatorType.Origin);
			}
			else
			{
				MonoSingleton<TimerManager>.Instance.AddTimer(ActivateNextFrame());
			}
			ResetTransform();
			SetBrokenProgress(bIsBroken ? 1f : 0f);
		}
		if (callBack != null)
		{
			callBack(this);
		}
	}

	private IEnumerator ActivateNextFrame()
	{
		yield return null;
		gObj.transform.SetParent(null);
		ChangeRoleAnimatorType(ERoleAnimatorType.Origin);
	}

	public void ResetTransform()
	{
		if (gObj != null)
		{
			gObj.transform.localPosition = initPos;
			gObj.transform.localEulerAngles = initRot;
			UpdateScale(initScale.x, initScale.y, initScale.z);
			Physics.SyncTransforms();
		}
	}

	public void ResetTransform(Vector3 pos, Vector3 rot, Vector3 scale)
	{
		initPos = pos;
		initRot = rot;
		initScale = scale;
		ResetTransform();
	}

	public void InitMaterials()
	{
		if (m_BrokenMaterials == null)
		{
			m_BrokenMaterials = new Dictionary<string, string>();
			m_BrokenMaterials.Add("Pkp_005_C_01", "Assets/GameRes/GameResMobile/Lobby/Avatar/Player/MG_Pkp/MG_Pkp_005/Materials/MG_Pkp_005_C_01_Lobby_broken_uber.mat");
			m_BrokenMaterials.Add("Pkp_006_C_01", "Assets/GameRes/GameResMobile/Lobby/Avatar/Player/MG_Pkp/MG_Pkp_006/Materials/MG_Pkp_006_C_01_Lobby_broken_uber.mat");
			m_BrokenMaterials.Add("Ump9_003_C_01", "Assets/GameRes/GameResMobile/Lobby/Avatar/Player/SMG_Ump9/SMG_Ump9_003/Materials/SMG_Ump9_003_C_01_Lobby_broken_uber.mat");
			m_BrokenMaterials.Add("M1895_007_C_01", "Assets/GameRes/GameResMobile/Lobby/Avatar/Player/HG_M1895/HG_M1895_007/Materials/HG_M1895_007_C_01_Lobby_broken_uber.mat");
			m_BrokenMaterials.Add("M1891_003_C_01", "Assets/GameRes/GameResMobile/Lobby/Avatar/Player/SR_M1891/SR_M1891_003/Materials/SR_M1891_003_C_01_Lobby_broken_uber.mat");
			m_BrokenMaterials.Add("Ots14_005_C_01", "Assets/GameRes/GameResMobile/Lobby/Avatar/Player/AR_Ots14/AR_Ots14_005/Materials/AR_Ots14_005_C_01_Lobby_broken_uber.mat");
		}
		if (gObj == null)
		{
			return;
		}
		if (materials == null)
		{
			materials = new List<Material>();
		}
		materials.Clear();
		if (materialsMap == null)
		{
			materialsMap = new Dictionary<string, List<int>>();
		}
		materialsMap.Clear();
		for (int i = 0; i < socketMap.m_SkinedMeshRendererList.Count; i++)
		{
			string name = socketMap.m_SkinedMeshRendererList.get_Item(i).name;
			Renderer[] componentsInChildren = socketMap.m_SkinedMeshRendererList.get_Item(i).GetComponentsInChildren<Renderer>();
			materialsMap.set_Item(name, new List<int>());
			Renderer[] array = componentsInChildren;
			for (int j = 0; j < array.Length; j++)
			{
				Material[] array2 = array[j].materials;
				for (int k = 0; k < array2.Length; k++)
				{
					materials.Add(array2[k]);
					materialsMap.get_Item(name).Add(materials.Count - 1);
				}
			}
		}
	}

	public void ChangeMaterials(bool isDownloadMat)
	{
		if (socketMap == null || socketMap.m_SkinedMeshRendererList == null)
		{
			return;
		}
		_isDownloading = isDownloadMat;
		if (isDownloadMat)
		{
			Material downloadingMat = MonoSingleton<LobbyFactory>.Instance.GetDownloadingMat();
			if (!(downloadingMat != null))
			{
				return;
			}
			for (int i = 0; i < socketMap.m_SkinedMeshRendererList.Count; i++)
			{
				Renderer[] componentsInChildren = socketMap.m_SkinedMeshRendererList.get_Item(i).GetComponentsInChildren<Renderer>();
				_ = socketMap.m_SkinedMeshRendererList.get_Item(i).name;
				Renderer[] array = componentsInChildren;
				foreach (Renderer renderer in array)
				{
					Material[] sharedMaterials = renderer.sharedMaterials;
					for (int k = 0; k < sharedMaterials.Length; k++)
					{
						sharedMaterials[k] = downloadingMat;
					}
					renderer.sharedMaterials = sharedMaterials;
				}
			}
			return;
		}
		for (int l = 0; l < socketMap.m_SkinedMeshRendererList.Count; l++)
		{
			Renderer[] componentsInChildren2 = socketMap.m_SkinedMeshRendererList.get_Item(l).GetComponentsInChildren<Renderer>();
			string name = socketMap.m_SkinedMeshRendererList.get_Item(l).name;
			Renderer[] array = componentsInChildren2;
			foreach (Renderer renderer2 in array)
			{
				Material[] sharedMaterials2 = renderer2.sharedMaterials;
				for (int m = 0; m < sharedMaterials2.Length; m++)
				{
					int index = materialsMap.get_Item(name).get_Item(m);
					sharedMaterials2[m] = materials.get_Item(index);
				}
				renderer2.sharedMaterials = sharedMaterials2;
			}
		}
	}

	public static bool CheckInBrokenDic(string matName, out Material targetMaterial)
	{
		foreach (KeyValuePair<string, string> brokenMaterial in m_BrokenMaterials)
		{
			if (matName.Contains(brokenMaterial.Key))
			{
				targetMaterial = AssetFacade4Lobby.LoadAsset<Material>(brokenMaterial.Value);
				return true;
			}
		}
		targetMaterial = null;
		return false;
	}

	public void SetBrokenProgress(float value)
	{
		if (!ModelFacade4All.GetModel<ModelSkin>().HasRoleSkinBroken(roleSkinIdLoaded) || gObj == null)
		{
			return;
		}
		if (lodGroupController != null && lodGroupController.needSwitchLod)
		{
			ELODType eLODType = ((value > 0.99f) ? ELODType.ClothBroken : ELODType.Normal);
			if (eLODType != lodGroupController.currentLODType)
			{
				lodGroupController.SwitchLOD(eLODType);
			}
		}
		else
		{
			if (materials == null)
			{
				return;
			}
			foreach (Material material in materials)
			{
				if (!CheckInBrokenDic(material.name, out var targetMaterial))
				{
					if (material.name.Contains("C_02") || material.name.Contains("C_03"))
					{
						MonoSingleton<LobbyFactory>.Instance.SetClothBrokenValue(material, value);
					}
				}
				else
				{
					MonoSingleton<LobbyFactory>.Instance.SwitchBrokenMaterial(material, targetMaterial, value);
				}
			}
		}
	}

	private void ChangeDownloadMat(List<string> tagNameList, bool isDownloading)
	{
		bool flag = (tagNameList != null && tagNameList.Contains(subTag)) || !SubpackageDownloadUnitManager.Instance.CheckUnitDownload(subTag);
		if ((_isDownloading != isDownloading) & flag)
		{
			ChangeMaterials(isDownloading);
		}
	}

	public void UpdateScale(float x, float y, float z)
	{
		if (!(gObj == null))
		{
			gObj.transform.localScale = new Vector3(originScale.x * x, originScale.y * y, originScale.z * z);
		}
	}

	public void SetLocalPos(Vector3 pos)
	{
		if (!(gObj == null))
		{
			gObj.transform.localPosition = pos;
		}
	}

	public void PlayIdleAnim()
	{
		if (animator != null)
		{
			animator.Rebind();
			animator.Play("Lobby_Pose_Idle");
		}
	}

	public void PlayMoveAnim()
	{
		if (animator != null)
		{
			animator.Play("Lobby_Move");
		}
	}

	public void PlayAnim(string stateMaciheName)
	{
		if (animator != null)
		{
			animator.Play(stateMaciheName, -1, 0f);
		}
	}

	public void PlayResultPose()
	{
		PlayAnim("Lobby_Idle_01");
	}

	public void PlayGesture(AnimationClip clip)
	{
		if (animator != null)
		{
			(animator.runtimeAnimatorController as AnimatorOverrideController).set_Item("Lobby_Emotions", clip);
			PlayGesture();
		}
	}

	public void PlayGesture()
	{
		PlayAnim("Lobby_Emotions");
	}

	public void ChangeRoleAnimatorType(ERoleAnimatorType eNewRoleType, string animatorPath = "")
	{
		if (!bLoadFinished || eRoleAnimatorType == eNewRoleType)
		{
			return;
		}
		switch (eNewRoleType)
		{
		case ERoleAnimatorType.Origin:
			eRoleAnimatorType = eNewRoleType;
			ResetRoleAnimator();
			break;
		case ERoleAnimatorType.ExtraUI:
			if (!string.IsNullOrEmpty(animatorPath) && roleSkinId == roleSkinIdLoaded)
			{
				eRoleAnimatorType = eNewRoleType;
				AnimatorOverrideController runtimeAnimatorController = AssetFacade4Lobby.LoadAsset<AnimatorOverrideController>(animatorPath);
				animator.runtimeAnimatorController = runtimeAnimatorController;
				animator.writeDefaultValuesOnDisable = true;
				animator.Rebind();
				animator.enabled = true;
				animatorState.SetRandomIdleStatus(isRandom: false);
			}
			break;
		}
	}

	public void ResetRoleAnimator()
	{
		Tables tables = PbConfigManager.GetTables();
		RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinIdLoaded);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
		if (animator != null)
		{
			RuntimeAnimatorController roleOriginalAnim = MonoSingleton<LobbyFactory>.Instance.GetRoleOriginalAnim(roleSkinIdLoaded);
			if (roleOriginalAnim != null)
			{
				animator.runtimeAnimatorController = roleOriginalAnim;
			}
			animator.writeDefaultValuesOnDisable = true;
			animator.Rebind();
			animator.enabled = true;
		}
		if (animatorState != null && roleSkin != null)
		{
			animatorState.SetRandomIdleAnimationList(roleAvatarConfig.LobbyIdleWeight);
		}
	}

	public bool RoleHasTimeline()
	{
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinIdLoaded);
		if (roleSkin == null)
		{
			return false;
		}
		return !string.IsNullOrEmpty(roleSkin.TimelineLobby);
	}

	public void PlayEnterTimeline(bool showTimelineScene = true)
	{
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinIdLoaded);
		if (roleSkin == null || roleSkin.TimelineLobby.Equals(""))
		{
			PlayTimeline("", showTimelineScene);
		}
		PlayTimeline(roleSkin.TimelineLobby, showTimelineScene);
	}

	public void PlayTimeline(string directorName = "", bool showTimelineScene = true)
	{
		bShowTimelineScene = showTimelineScene;
		if (directorData != null)
		{
			MonoSingleton<TimelineManager>.Instance.ClearDirectorData(directorData);
		}
		if (gObj == null)
		{
			return;
		}
		if (roleSkinIdLoaded == 0 || !MonoSingleton<LobbyFactory>.Instance.HasRoleAssetLoaded(roleSkinIdLoaded))
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleBaseId);
			if (roleBaseConfig == null)
			{
				return;
			}
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleBaseConfig.Id);
			if (roleSkin == null || roleSkin.TimelineLobby.Equals(""))
			{
				return;
			}
			directorName = roleSkin.TimelineLobby;
		}
		StopVO();
		if (!directorName.Equals(""))
		{
			animatorState.SetRandomIdleStatus(isRandom: false);
			animator.Play("Lobby_Timeline", 0, 0f);
			Signals.Get<TimelinePlayStart>().AddListener(OnTimelineStart);
			Signals.Get<TimelinePlayInterrupt>().AddListener(OnTimelineInterrupt);
			Signals.Get<TimelinePlayStop>().AddListener(OnTimelineStop);
			directorData = MonoSingleton<TimelineManager>.Instance.GetDirectorData(directorName, bBindAsset: true, null, gObj.transform);
		}
	}

	private void OnTimelineStart()
	{
		if (!bLoadFinished)
		{
			return;
		}
		bTimelineInterrupt = false;
		if (!bShowTimelineScene)
		{
			return;
		}
		try
		{
			MonoSingleton<LobbyFactory>.Instance.CreateTimelineScene();
		}
		catch (Exception)
		{
		}
	}

	private void OnTimelineInterrupt()
	{
		bTimelineInterrupt = true;
		StopVO();
	}

	private void OnTimelineStop()
	{
		Signals.Get<TimelinePlayStart>().RemoveListener(OnTimelineStart);
		Signals.Get<TimelinePlayInterrupt>().RemoveListener(OnTimelineInterrupt);
		Signals.Get<TimelinePlayStop>().RemoveListener(OnTimelineStop);
		if (bLoadFinished)
		{
			if (animatorState != null)
			{
				animatorState.SetRandomIdleStatus(isRandom: true);
			}
			ResetTransform();
			if (bShowTimelineScene && !MonoSingleton<TimelineManager>.Instance.bIsGM)
			{
				MonoSingleton<LobbyFactory>.Instance.RemoveTimelineScene(bTimelineInterrupt);
			}
		}
	}

	public bool IsTimelinePlaying()
	{
		if (directorData != null)
		{
			return directorData.IsPlaying();
		}
		return false;
	}

	public void StopTimeline()
	{
		if (directorData != null)
		{
			if (directorData.IsPlaying())
			{
				directorData.Stop();
				PlayIdleAnim();
			}
			SetMagicaBoneClothReset();
		}
	}

	public void SetVoiceAvailable()
	{
		InitVoiceList();
		if (animatorState != null)
		{
			animatorState.bPostVoice = true;
		}
	}

	public void PostVOByType(RoleVoiceType type, List<string> param = null)
	{
		if (voiceList == null)
		{
			return;
		}
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		int cfgId = 0;
		for (int i = 0; i < voiceList.Count; i++)
		{
			VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(voiceList.get_Item(i));
			if (voiceConfig != null && voiceConfig.TriggerType == (int)type)
			{
				if (voiceConfig.TriggerTypeCondition.Length == 0)
				{
					cfgId = voiceConfig.Id;
					break;
				}
				bool flag = true;
				if (voiceConfig.TriggerType == 102 && voiceConfig.SkinID != roleSkinIdLoaded)
				{
					flag = false;
				}
				if (param.get_Item(0) != voiceConfig.TriggerTypeCondition[0])
				{
					flag = false;
				}
				if (flag)
				{
					cfgId = voiceConfig.Id;
					break;
				}
			}
		}
		model.PostRoleVOEvent(cfgId);
	}

	public void StopVO()
	{
		ModelFacade4All.GetModel<ModelRole>().StopCurVO();
	}

	public void SetMagicaBoneClothReset()
	{
		if (!(socketMap != null))
		{
			return;
		}
		if (socketMap.m_MagicaBoneClothList.Count == 0 && gObj != null)
		{
			MagicaBoneCloth[] componentsInChildren = gObj.transform.GetComponentsInChildren<MagicaBoneCloth>(includeInactive: true);
			socketMap.m_MagicaBoneClothList.Clear();
			MagicaBoneCloth[] array = componentsInChildren;
			foreach (MagicaBoneCloth item in array)
			{
				socketMap.m_MagicaBoneClothList.Add(item);
			}
		}
		foreach (MagicaBoneCloth magicaBoneCloth in socketMap.m_MagicaBoneClothList)
		{
			magicaBoneCloth?.ResetCloth();
		}
	}

	public void SetMagicaClothOpen(bool open)
	{
		if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = open;
		}
	}

	public void ClearData()
	{
		bNeedRecycle = false;
		RemoveListeners();
		new List<string>().Add(subTag);
		ChangeMaterials(isDownloadMat: false);
		if (animator != null)
		{
			animator.Play(0, -1, 0f);
			animator.Update(0f);
			animator.enabled = false;
		}
		if (directorData != null)
		{
			MonoSingleton<TimelineManager>.Instance.ClearDirectorData(directorData);
			directorData = null;
		}
		if (materials != null && materials.Count > 0)
		{
			materials = null;
		}
		if (voiceList != null)
		{
			voiceList = null;
		}
		ClearAnimationEffectList();
		ChangeRoleAnimatorType(ERoleAnimatorType.Origin);
		Signals.Get<OnLobbyAssetRecycle>().Dispatch(subTag);
		gObj.SetActive(value: false);
	}
}
