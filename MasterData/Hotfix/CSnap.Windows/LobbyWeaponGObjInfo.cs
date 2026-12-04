#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg;
using cfg.GamePlay;
using cfg.XGameplay;
using cfg.common;
using com.csnap.framework.asset;

public class LobbyWeaponGObjInfo
{
	public int weaponSkinId;

	public int weaponSkinLoadedId;

	public int weaponVariantId;

	public WeaponGObj mainWeapon;

	public WeaponGObj dualWeapon;

	public bool bIsDual;

	public bool bLoadFinished;

	public bool bNeedRecycle;

	private Action<LobbyWeaponGObjInfo> callBack;

	private bool bIsAsync = true;

	public string subTag;

	public string avatarPath;

	private HashSet<string> subTagDependency;

	public bool loadSubpackage;

	private TransformSocketMap socketMap;

	private TransformSocketMap socketMap_L;

	public WeaponVariantData WeaponVariantData;

	private string[] arySubarea;

	private int[] aryVariantPlay;

	private int variantWeaponSkinId;

	public List<LobbyVFXGObjInfo> normalVFXList;

	public RuntimeAnimatorController roleAnimator;

	public Vector3 initPos;

	public Vector3 initRot;

	public Vector3 initScale;

	private bool _isDownloading;

	public LobbyWeaponGObjInfo(int weaponSkinId, Vector3 pos, Vector3 rot, Vector3 scale, Action<LobbyWeaponGObjInfo> callback = null, bool bIsAsync = true, bool bIsLoadDual = false, bool loadSubpackage = true)
	{
		InitId(weaponSkinId);
		InitTransform(pos, rot, scale);
		InitIsAsync(bIsAsync);
		SetCallback(callback);
		bIsDual = IsDualWeaponByCfg() & bIsLoadDual;
		this.loadSubpackage = loadSubpackage;
		Load();
	}

	public void InitId(int weaponSkinId)
	{
		this.weaponSkinId = weaponSkinId;
		weaponSkinLoadedId = MonoSingleton<LobbyFactory>.Instance.GetWeaponId(weaponSkinId);
		bLoadFinished = false;
	}

	private void InitListeners()
	{
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
			WeaponPersistenceConfigComponentData weaponConfigData = UIUtils.GetWeaponConfigData(weaponSkin.ResourceId);
			if (weaponConfigData != null)
			{
				subTag = AssetBundleManager.GetSubpackageTag(weaponConfigData.MeshAssetName4Lobby);
				avatarPath = weaponConfigData.MeshAssetName4Lobby;
				if (!string.IsNullOrEmpty(subTag))
				{
					subTagDependency = new HashSet<string>();
					SubpackageDownloadUnitManager.GetDependents(subTag, ref subTagDependency);
				}
			}
			else
			{
				int resourceId = weaponSkin.ResourceId;
				Log.Error("Can't get weaponConfigData " + resourceId);
			}
		}
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
		Signals.Get<OnSubPackageOpen>().AddListener(ChangeDownloadMat);
		_isDownloading = false;
	}

	private void RemoveListeners()
	{
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnAssetsTagCompletedSignal);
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
		return AssetCtrl.CanLoadTemp(subTag);
	}

	public void InitTransform(Vector3 pos, Vector3 rot, Vector3 scale)
	{
		initPos = pos;
		initRot = rot;
		initScale = scale;
	}

	public void SetCallback(Action<LobbyWeaponGObjInfo> callback = null)
	{
		callBack = callback;
	}

	public void Load()
	{
		MonoSingleton<UIViewManager>.Instance.LockUITouch();
		InitListeners();
		if (bIsAsync)
		{
			MonoSingleton<LobbyFactory>.Instance.GetWeaponGObjAsync(weaponSkinLoadedId, CreateGObjCb);
			if (bIsDual)
			{
				MonoSingleton<LobbyFactory>.Instance.GetWeaponGObjAsync(weaponSkinLoadedId, CreateGObjCb, bIsDual);
			}
		}
		else
		{
			MonoSingleton<LobbyFactory>.Instance.GetWeaponGObj(weaponSkinLoadedId, CreateGObjCb);
			if (bIsDual)
			{
				MonoSingleton<LobbyFactory>.Instance.GetWeaponGObj(weaponSkinLoadedId, CreateGObjCb, bIsDual);
			}
		}
	}

	public void Reload()
	{
		if (bLoadFinished)
		{
			bLoadFinished = false;
			MonoSingleton<LobbyFactory>.Instance.RecycleWeaponObj(this);
			weaponSkinLoadedId = MonoSingleton<LobbyFactory>.Instance.GetWeaponId(weaponSkinId);
			Load();
			Signals.Get<OnSubPackageLoaded>().Dispatch(subTag);
		}
	}

	public void SetGOActive(bool bIsActive)
	{
		if (mainWeapon != null && mainWeapon.gObj != null)
		{
			UIUtils.SetActive(mainWeapon.gObj, bIsActive);
		}
		if (dualWeapon != null && dualWeapon.gObj != null)
		{
			UIUtils.SetActive(dualWeapon.gObj, bIsActive);
		}
		if (bIsActive)
		{
			SetVFXShow(bValue: true);
		}
	}

	private void CreateGObjCb(GameObject weaponGObj, bool isCreateNew, bool bIsLoadDual)
	{
		if (!bIsLoadDual)
		{
			if (mainWeapon == null)
			{
				mainWeapon = new WeaponGObj(weaponGObj, isCreateNew, bIsLoadDual);
			}
			else
			{
				mainWeapon.RefreshGObj(weaponGObj);
			}
			mainWeapon.SetInitTrans(initPos, initRot, initScale);
		}
		else
		{
			if (dualWeapon == null)
			{
				dualWeapon = new WeaponGObj(weaponGObj, isCreateNew, bIsLoadDual);
			}
			else
			{
				dualWeapon.RefreshGObj(weaponGObj);
			}
			dualWeapon.SetInitTrans(initPos, initRot, initScale);
		}
		bLoadFinished = mainWeapon != null && mainWeapon.bLoadedFinished && (!bIsDual || (dualWeapon != null && dualWeapon.bLoadedFinished));
		if (!bLoadFinished)
		{
			return;
		}
		MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && loadSubpackage)
		{
			SubpackageProgressViewManager.Instance.DownLoadTag(subTag);
		}
		if (bNeedRecycle)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleWeaponGobj(this);
			return;
		}
		SetVariant();
		MonoSingleton<LobbyFactory>.Instance.WeaponAddNormalVFX(weaponSkinLoadedId, this);
		if (callBack != null)
		{
			callBack(this);
		}
	}

	public void InitIsAsync(bool isAsync)
	{
		bIsAsync = isAsync;
	}

	private bool IsDualWeaponByCfg()
	{
		WeaponDataConfig weaponDataCfg = MonoSingleton<LobbyFactory>.Instance.GetWeaponDataCfg(weaponSkinLoadedId);
		if (weaponDataCfg != null)
		{
			return weaponDataCfg.LobbyPrefabL.Count > 0;
		}
		return false;
	}

	private void ChangeDownloadMat(List<string> tagNameList, bool isDownloading)
	{
		bool flag = (tagNameList != null && tagNameList.Contains(subTag)) || !SubpackageDownloadUnitManager.Instance.CheckUnitDownload(subTag);
		if ((_isDownloading != isDownloading) & flag)
		{
			ChangeMaterials(isDownloading);
		}
	}

	public void ChangeMaterials(bool isDownloadMat)
	{
		if (bLoadFinished)
		{
			_isDownloading = isDownloadMat;
		}
		if (mainWeapon != null)
		{
			mainWeapon.ChangeMaterials(isDownloadMat);
		}
		if (dualWeapon != null)
		{
			dualWeapon.ChangeMaterials(isDownloadMat);
		}
	}

	private bool IsVariant()
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		if (weaponSkin != null && weaponSkin.VariantList != null)
		{
			return weaponSkin.VariantList.Count > 0;
		}
		return false;
	}

	public void SetWeaponSkinVariant(string[] arySubarea, int[] aryVariantPlay, int weaponSkinId = 0)
	{
		this.arySubarea = arySubarea;
		this.aryVariantPlay = aryVariantPlay;
		variantWeaponSkinId = weaponSkinId;
		SetVariant();
	}

	private void SetVariant()
	{
		if (!IsVariant() || weaponSkinLoadedId != weaponSkinId)
		{
			return;
		}
		SetVFXShow(bValue: false);
		if (aryVariantPlay == null || arySubarea == null || aryVariantPlay.Length != arySubarea.Length)
		{
			WeaponSkinData weaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(weaponSkinId);
			if (weaponSkin != null && weaponSkin.IsUsingVariant())
			{
				int num = 0;
				int[] array = null;
				WeaponSkinVariantData weaponVariantData = weaponSkin.GetWeaponVariantData();
				num = (weaponVariantId = weaponVariantData?.variantId ?? 0);
				array = weaponVariantData.variantPlan.ToArray();
				WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(num);
				if (weaponSkinVariant != null)
				{
					if (array == null || array.Length == 0)
					{
						array = weaponSkinVariant.VariantPlan.ToArray();
					}
					arySubarea = weaponSkinVariant.Subarea.ToArray();
					aryVariantPlay = array;
				}
			}
			else if (weaponSkin != null && weaponSkin.queueShowVariant.Count > 0)
			{
				Tables tables = PbConfigManager.GetTables();
				weaponVariantId = weaponSkin.queueShowVariant.Dequeue();
				WeaponSkinVariant weaponSkinVariant2 = tables.TbWeaponSkinVariant.Get(weaponVariantId);
				if (weaponSkinVariant2 != null)
				{
					int[] array2 = weaponSkinVariant2.VariantPlan.ToArray();
					arySubarea = weaponSkinVariant2.Subarea.ToArray();
					aryVariantPlay = array2;
				}
			}
			else if (weaponSkinId != 0)
			{
				MonoSingleton<LobbyFactory>.Instance.SetWeaponSkinFromPool(this, weaponSkinId);
				SetVFXShow(bValue: true);
				return;
			}
		}
		MonoSingleton<LobbyFactory>.Instance.SetWeaponSkin(arySubarea, aryVariantPlay, this);
		SetVFXShow(bValue: true);
	}

	public void SetVFXShow(bool bValue)
	{
		if (normalVFXList == null)
		{
			return;
		}
		for (int i = 0; i < normalVFXList.Count; i++)
		{
			normalVFXList.get_Item(i).SetShow(bValue);
			if (bValue)
			{
				normalVFXList.get_Item(i).Play();
			}
		}
	}

	public void ClearData()
	{
		bNeedRecycle = false;
		RemoveListeners();
		new List<string>().Add(subTag);
		ChangeMaterials(isDownloadMat: false);
		if (mainWeapon != null)
		{
			mainWeapon.Clear();
		}
		if (dualWeapon != null)
		{
			dualWeapon.Clear();
		}
		Signals.Get<OnLobbyAssetRecycle>().Dispatch(subTag);
	}

	public bool HasTimeLine()
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinLoadedId);
		if (weaponSkin == null)
		{
			return false;
		}
		return !string.IsNullOrEmpty(weaponSkin.StageEffect);
	}
}
