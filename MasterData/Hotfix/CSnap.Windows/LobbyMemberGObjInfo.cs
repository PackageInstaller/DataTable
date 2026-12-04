using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using UnityEngine;
using cfg.common;

public class LobbyMemberGObjInfo
{
	private LobbyRoleGObjInfo _role;

	public bool bIsShow;

	public LobbyWeaponGObjInfo weapon_1;

	public LobbyWeaponGObjInfo weapon_2;

	public LobbyRoleAvatarDecorationInfo headAD;

	public LobbyRoleAvatarDecorationInfo shoulderAD;

	public LobbyRoleAvatarDecorationInfo backAD;

	public LobbyRoleTrailingEffectInfo trailingInfo;

	private SpringFollower _headFollower;

	private SpringFollower _shouderFllower;

	private SpringFollower _backFollower;

	public bool bLoadFinished;

	public bool bNeedRecycle;

	public Action<LobbyMemberGObjInfo> callBack;

	private int asyncUploadTimeSliceTemp;

	private bool doTimelineCamera = true;

	public static Vector3 DefaultFactor = Vector3.one;

	public bool bPlayGesture { get; private set; }

	public bool bInGesture { get; private set; }

	public LobbyRoleGObjInfo role
	{
		get
		{
			return _role;
		}
		set
		{
			_role = value;
		}
	}

	public LobbyMemberGObjInfo(int roleBaseId, Vector3 position, Vector3 rotation, Vector3 scale, int roleSkinId = 0, bool isBroken = false, int weaponSkinId = 0, int weaponSkinId_2 = 0, Action<LobbyMemberGObjInfo> callback = null, bool bIsAsync = true, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		asyncUploadTimeSliceTemp = QualitySettings.asyncUploadTimeSlice;
		QualitySettings.asyncUploadTimeSlice = 16;
		bLoadFinished = false;
		bIsShow = true;
		callBack = callback;
		InitListeners();
		role = new LobbyRoleGObjInfo(roleBaseId, roleSkinId, position, rotation, scale, isBroken, OnRoleLoaded, bIsAsync, loadRoleSubpackage);
		weapon_1 = new LobbyWeaponGObjInfo(weaponSkinId, Vector3.zero, Vector3.zero, Vector3.one, OnWeaponLoaded, bIsAsync, bIsLoadDual: true, loadWeaponSubpackage);
	}

	private void OnRoleLoaded(LobbyRoleGObjInfo roleGObjInfo)
	{
		role = roleGObjInfo;
		QualitySettings.asyncUploadTimeSlice = asyncUploadTimeSliceTemp;
		BindTE();
		BindDecoration();
		BindFollower();
		LoadedFinished();
	}

	private void OnWeaponLoaded(LobbyWeaponGObjInfo weaponGObjInfo)
	{
		weapon_1 = weaponGObjInfo;
		LoadedFinished();
	}

	private void LoadedFinished()
	{
		if ((role == null || !role.bLoadFinished) && weapon_1 != null && weapon_1.bLoadFinished)
		{
			weapon_1.SetGOActive(bIsActive: false);
		}
		if (role == null || !role.bLoadFinished || weapon_1 == null || !weapon_1.bLoadFinished)
		{
			return;
		}
		bLoadFinished = true;
		if (bNeedRecycle)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(this);
			return;
		}
		weapon_1.SetGOActive(bIsActive: true);
		if (role.gObj != null)
		{
			MonoSingleton<LobbyFactory>.Instance.BindWeaponGobjOnRole(role, weapon_1);
			SetLobbyMemberShow(bIsShow);
			Animator animator = role.animator;
			string key = $"{role.roleSkinIdLoaded}{weapon_1.weaponSkinLoadedId}";
			if (animator != null)
			{
				RuntimeAnimatorController roleAdditionalAnim = MonoSingleton<LobbyFactory>.Instance.GetRoleAdditionalAnim(key);
				if (!weapon_1.mainWeapon.bIsCreateNew && roleAdditionalAnim != null)
				{
					animator.runtimeAnimatorController = roleAdditionalAnim;
				}
				else
				{
					WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weapon_1.weaponSkinLoadedId);
					if (weaponSkin != null && !string.IsNullOrEmpty(weaponSkin.LobbyWeaponController))
					{
						AnimatorOverrideController animatorOverrideController = animator.runtimeAnimatorController as AnimatorOverrideController;
						List<KeyValuePair<AnimationClip, AnimationClip>> list = new List<KeyValuePair<AnimationClip, AnimationClip>>();
						if (animatorOverrideController != null)
						{
							animatorOverrideController.GetOverrides(list);
						}
						AnimatorOverrideController animatorOverrideController2 = new AnimatorOverrideController();
						animatorOverrideController2.runtimeAnimatorController = animatorOverrideController.runtimeAnimatorController;
						animatorOverrideController2.ApplyOverrides(list);
						list.Clear();
						LobbySkinAnimOverride lobbySkinAnimOverride = AssetFacade4Lobby.LoadAsset<LobbySkinAnimOverride>(weaponSkin.LobbyWeaponController);
						int i = 0;
						for (int count = lobbySkinAnimOverride.listSorceAnimClip.Count; i < count; i++)
						{
							if (i < lobbySkinAnimOverride.listOverrideAnimClip.Count)
							{
								list.Add(new KeyValuePair<AnimationClip, AnimationClip>(lobbySkinAnimOverride.listSorceAnimClip.get_Item(i), lobbySkinAnimOverride.listOverrideAnimClip.get_Item(i)));
							}
						}
						animatorOverrideController2.ApplyOverrides(list);
						MonoSingleton<LobbyFactory>.Instance.SetRoleAdditionalAnim(key, animatorOverrideController2);
						animator.runtimeAnimatorController = animatorOverrideController2;
					}
				}
			}
		}
		bLoadFinished = true;
		if (callBack != null)
		{
			callBack(this);
		}
	}

	public void ReloadRole()
	{
		if (role != null)
		{
			role.Reload();
		}
	}

	public void ReloadWeapon()
	{
		if (weapon_1 != null)
		{
			weapon_1.Reload();
		}
	}

	private void InitListeners()
	{
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
		Signals.Get<TimelinePlayStart>().AddListener(OnTimelineStart);
		Signals.Get<TimelinePlayInterrupt>().AddListener(OnTimelineInterrupt);
		Signals.Get<TimelinePlayStop>().AddListener(OnTimelineStop);
		Signals.Get<RoleGObjReloaded>().AddListener(OnRoleReloaded);
	}

	private void RemoveListeners()
	{
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnAssetsTagCompletedSignal);
		Signals.Get<TimelinePlayStart>().RemoveListener(OnTimelineStart);
		Signals.Get<TimelinePlayInterrupt>().RemoveListener(OnTimelineInterrupt);
		Signals.Get<TimelinePlayStop>().RemoveListener(OnTimelineStop);
		Signals.Get<RoleGObjReloaded>().RemoveListener(OnRoleReloaded);
	}

	private void OnAssetsTagCompletedSignal(string subTag)
	{
		if (trailingInfo.id == 0)
		{
			return;
		}
		int id = trailingInfo.id;
		bool flag = false;
		for (int i = 0; i < trailingInfo.listVFXInfo.Count; i++)
		{
			if (subTag == trailingInfo.listVFXInfo.get_Item(i).subTag)
			{
				flag = true;
				break;
			}
		}
		if (trailingInfo.speedyVFXInfo.subTag == subTag)
		{
			flag = true;
		}
		if (flag)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleRoleTE(this);
			if (role != null && role.gObj != null)
			{
				trailingInfo = MonoSingleton<LobbyFactory>.Instance.PopTrailingEffectInfo(id, role.socketMap);
			}
		}
	}

	private void OnTimelineInterrupt()
	{
		doTimelineCamera = false;
	}

	private void OnTimelineStart()
	{
		doTimelineCamera = true;
		if (role != null && role.bLoadFinished)
		{
			SetADShow(isShow: false);
			SetMagicaBoneClothReset();
		}
	}

	public void SetADShow(bool isShow)
	{
		if (IsRoleLoaded())
		{
			SetADGOShow(headAD, isShow);
			SetADGOShow(shoulderAD, isShow);
			SetADGOShow(backAD, isShow);
		}
	}

	private void OnRoleReloaded(int roleSkinId)
	{
		if (role != null && role.roleSkinId == roleSkinId)
		{
			MonoSingleton<LobbyFactory>.Instance.UnBindWeaponOnRole(weapon_1);
		}
	}

	private void SetMagicaBoneClothReset()
	{
		if (IsRoleLoaded())
		{
			role.SetMagicaBoneClothReset();
		}
	}

	private void SetADGOShow(LobbyRoleAvatarDecorationInfo info, bool isShow)
	{
		if (info.gObj != null)
		{
			info.gObj.SetActive(isShow);
			if (isShow)
			{
				info.PlayVFX();
			}
		}
	}

	private void OnTimelineStop()
	{
		SetADShow(isShow: true);
		if (!IsRoleLoaded())
		{
			return;
		}
		if (role.bShowTimelineScene)
		{
			if (doTimelineCamera)
			{
				UIUtils.DoTimelineCamera(RoleDetailsGoController.Instance.CameraPosData, this);
			}
			else
			{
				UIUtils.DoTimelineCamera(RoleDetailsGoController.Instance.CameraPosData, null, instant: true);
			}
		}
		doTimelineCamera = true;
	}

	public void SetLobbyMemberShow(bool isShow)
	{
		bIsShow = isShow;
		if (IsRoleLoaded())
		{
			Vector3 localPos = (isShow ? role.initPos : new Vector3(10000f, 10000f, 10000f));
			role.SetLocalPos(localPos);
		}
	}

	public void SetRoleGOShow(bool isShow)
	{
		if (role != null && role.gObj != null)
		{
			UIUtils.SetActive(role.gObj, isShow);
		}
		if (weapon_1 != null && weapon_1.mainWeapon != null)
		{
			UIUtils.SetActive(weapon_1.mainWeapon.gObj, isShow);
		}
	}

	public bool IsRoleLoaded()
	{
		if (role != null && role.bLoadFinished)
		{
			return role.gObj != null;
		}
		return false;
	}

	public bool IsWeaponLoaded()
	{
		if (weapon_1 != null)
		{
			return weapon_1.bLoadFinished;
		}
		return false;
	}

	public void BindFollower()
	{
		if (headAD.gObj != null)
		{
			if (_headFollower == null)
			{
				_headFollower = CreateFollower(headAD, 1);
			}
			else
			{
				RebindFollower(headAD, 1, ref _headFollower);
			}
		}
		if (shoulderAD.gObj != null)
		{
			if (_shouderFllower == null)
			{
				_shouderFllower = CreateFollower(shoulderAD, 2);
			}
			else
			{
				RebindFollower(shoulderAD, 2, ref _shouderFllower);
			}
		}
		if (backAD.gObj != null)
		{
			if (_backFollower == null)
			{
				_backFollower = CreateFollower(backAD, 3);
			}
			else
			{
				RebindFollower(backAD, 3, ref _backFollower);
			}
		}
	}

	private SpringFollower CreateFollower(LobbyRoleAvatarDecorationInfo adInfo, int partId)
	{
		if (!adInfo.Equals(null) && adInfo.gObj != null)
		{
			AvatarDecorationLocation avatarDecorationLocation = PbConfigManager.GetTables().TbAvatarDecorationLocation.Get(adInfo.id * 10 + partId);
			if (avatarDecorationLocation != null && avatarDecorationLocation.NeedSpringFollow)
			{
				Vector3 localPos = ((avatarDecorationLocation.Position.Length >= 3) ? new Vector3(avatarDecorationLocation.Position[0], avatarDecorationLocation.Position[1], avatarDecorationLocation.Position[2]) : Vector3.zero);
				Vector3 euler = ((avatarDecorationLocation.Rotation.Length >= 3) ? new Vector3(avatarDecorationLocation.Rotation[0], avatarDecorationLocation.Rotation[1], avatarDecorationLocation.Rotation[2]) : Vector3.zero);
				return new SpringFollower(adInfo.gObj.transform, adInfo.gObj.transform.parent, localPos, Quaternion.Euler(euler));
			}
			return null;
		}
		return null;
	}

	private void RebindFollower(LobbyRoleAvatarDecorationInfo adInfo, int partId, ref SpringFollower sf)
	{
		if (!adInfo.Equals(null) && adInfo.gObj != null)
		{
			sf.self = adInfo.gObj.transform;
			sf.target = adInfo.gObj.transform.parent;
			AvatarDecorationLocation avatarDecorationLocation = PbConfigManager.GetTables().TbAvatarDecorationLocation.Get(adInfo.id * 10 + partId);
			Vector3 localPos = ((avatarDecorationLocation != null && avatarDecorationLocation.Position.Length >= 3) ? new Vector3(avatarDecorationLocation.Position[0], avatarDecorationLocation.Position[1], avatarDecorationLocation.Position[2]) : Vector3.zero);
			sf.localPos = localPos;
		}
	}

	public void DoUpdateDecoration(Vector3 velocit, float deltaTime)
	{
		if (_headFollower != null && headAD.gObj != null)
		{
			_headFollower.OnUpdate(velocit, DefaultFactor, deltaTime);
		}
		if (_shouderFllower != null && shoulderAD.gObj != null)
		{
			_shouderFllower.OnUpdate(velocit, DefaultFactor, deltaTime);
		}
		if (_backFollower != null && backAD.gObj != null)
		{
			_backFollower.OnUpdate(velocit, DefaultFactor, deltaTime);
		}
	}

	private void BindTE()
	{
		if (role == null || !(role.gObj != null) || trailingInfo.id == 0)
		{
			return;
		}
		AvatarTrailingEffect avatarTrailingEffect = PbConfigManager.GetTables().TbAvatarTrailingEffect.Get(trailingInfo.id);
		TransformSocketMap socketMap = role.socketMap;
		for (int i = 0; i < trailingInfo.listVFXInfo.Count; i++)
		{
			LobbyVFXGObjInfo lobbyVFXGObjInfo = trailingInfo.listVFXInfo.get_Item(i);
			if (i < avatarTrailingEffect.EffectSocket.Count && socketMap != null && socketMap.m_SocketMap.TryGetValue(avatarTrailingEffect.EffectSocket.get_Item(i), out var value) && lobbyVFXGObjInfo.gObj != null)
			{
				lobbyVFXGObjInfo.gObj.SetActive(value: true);
				lobbyVFXGObjInfo.parent = value;
				MonoSingleton<LobbyFactory>.Instance.BindGameObject(lobbyVFXGObjInfo.gObj, value, Vector3.zero, Vector3.zero, Vector3.one);
				lobbyVFXGObjInfo.Play();
			}
		}
		if (socketMap != null && socketMap.m_SocketMap.TryGetValue(avatarTrailingEffect.SpeedyEffectSocket, out var value2) && trailingInfo.speedyVFXInfo.gObj != null)
		{
			trailingInfo.speedyVFXInfo.gObj.SetActive(value: false);
			MonoSingleton<LobbyFactory>.Instance.BindGameObject(trailingInfo.speedyVFXInfo.gObj, value2, Vector3.zero, Vector3.zero, Vector3.one);
		}
	}

	private void BindDecoration()
	{
		BindDecorationByPart(headAD);
		BindDecorationByPart(shoulderAD);
		BindDecorationByPart(backAD);
		SetADShow(isShow: true);
	}

	private void BindDecorationByPart(LobbyRoleAvatarDecorationInfo info)
	{
		if (info.gObj != null && IsRoleLoaded())
		{
			TransformSocketMap socketMap = role.socketMap;
			if (socketMap != null)
			{
				SerializableDictionary<string, Transform> socketMap2 = socketMap.m_SocketMap;
				DecorationSocket partId = (DecorationSocket)info.partId;
				socketMap2.TryGetValue(partId.ToString(), out var value);
				MonoSingleton<LobbyFactory>.Instance.BindGameObject(info.gObj, value, info.pos, info.rot, info.scale);
			}
		}
	}

	public void PlayGesture(AnimationClip anim)
	{
		bPlayGesture = true;
		role.PlayGesture(anim);
		if (weapon_1.mainWeapon != null)
		{
			weapon_1.SetGOActive(bIsActive: false);
		}
	}

	public void DoReset()
	{
		if (weapon_1.mainWeapon != null)
		{
			weapon_1.SetGOActive(bIsActive: true);
		}
		if (bPlayGesture)
		{
			role.PlayIdleAnim();
			bPlayGesture = false;
			bInGesture = false;
		}
	}

	public void DoUpdate(float deltaTime)
	{
		if (!bPlayGesture || !(role.animator != null))
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = role.animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("Lobby_Emotions"))
		{
			bInGesture = true;
		}
		if (bInGesture && currentAnimatorStateInfo.normalizedTime >= 1f)
		{
			if (weapon_1.mainWeapon != null)
			{
				weapon_1.SetGOActive(bIsActive: true);
			}
			role.PlayIdleAnim();
			bPlayGesture = false;
			bInGesture = false;
			Signals.Get<RolePlayGestureFinishSignal>().Dispatch();
		}
	}

	public void ClearData()
	{
		doTimelineCamera = false;
		RemoveListeners();
		if (role != null && role.directorData != null)
		{
			OnTimelineStop();
		}
	}
}
