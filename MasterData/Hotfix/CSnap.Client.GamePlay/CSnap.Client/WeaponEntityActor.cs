#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.GamePlay;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class WeaponEntityActor : TPSBaseEntityActor, IShaderEffectHolder, IWeaponActor, IEntityActor, ITransformView, IVisibleProxy
{
	private List<FMaterialLerpSetData> _shaderPendingData;

	private List<FShaderEffectHandle> _removalData;

	private Dictionary<FShaderEffectHandle, LerpEffectCtrl> _currentShaderEffectDic = new Dictionary<FShaderEffectHandle, LerpEffectCtrl>();

	private bool _shaderEffectEnabled;

	private uint _effectHandleCounter;

	private List<FShaderEffectHandle> _muzzleEmissionEffectHandlers = new List<FShaderEffectHandle>();

	private List<FShaderEffectHandle> _distortionEffectHandlers = new List<FShaderEffectHandle>();

	[SerializeField]
	[Header("枪管变红特效使用的曲线 x=过热值百分比 y=MuzzleEmission强度")]
	private AnimationCurve _muzzleEmissionCurve = new AnimationCurve();

	[SerializeField]
	[Header("策划编辑器内观察 | 当前MuzzleEmission强度")]
	private float _muzzleEmissionValue;

	[SerializeField]
	[Header("策划编辑器内观察 | 当前过热值百分比")]
	private float _overheatPercent;

	private WeaponAdditionOverheatComponent _overheatComp;

	private uint _weaponId;

	private Entity weaponOwnerEntity;

	private Entity weaponOwnerPlayerEntity;

	private bool bHasAdditionOverheat;

	private long _keepNormalAndContinueKillVfx;

	private int _currentKeepNormalAndContinueKillVfxId;

	private long _magazineNormalVfx;

	private long _keepNormalAndContinueKillVfx_L;

	private int _currentKeepNormalAndContinueKillVfxId_L;

	private long _magazineNormalVfx_L;

	private float _lastPlayFireKilledEffectTime;

	private long _fireKilledEffect;

	private long _fireKilledEffect_L;

	private long _muzzleHotSmokeEffect;

	private long _muzzleHotSmokeEffect_L;

	private long _muzzleDistortionEffect;

	private long _ejectPortDistortionEffect;

	private long _muzzleDistortionEffect_L;

	private long _ejectPortDistortionEffect_L;

	private bool _muzzleFlashEffectsInitialized;

	private List<long> _muzzleFlashEffects = new List<long>(2);

	private List<long> _muzzleFlashAdditionEffects = new List<long>(2);

	private List<int> _muzzleFlashEffectIndexList = new List<int>(2);

	private List<int> _muzzleFlashAdditionEffectIndexList = new List<int>(2);

	private List<long> _muzzleFlashEffects_L = new List<long>(2);

	private List<long> _muzzleFlashAdditionEffects_L = new List<long>(2);

	private List<int> _muzzleFlashEffectIndexList_L = new List<int>(2);

	private List<int> _muzzleFlashAdditionEffectIndexList_L = new List<int>(2);

	public WeaponAnimationDataSocket AnimationDataSocket;

	private bool cachedVisualState = true;

	private bool _meshLoaded;

	private Transform _attachTransform;

	protected WeaponMeshLoaderLogicSocket m_WeaponMeshLoaderLogicSocket;

	public Action<IShaderEffectHolder> RemoveHolderShaderEffectDelegate { get; set; }

	public uint WeaponId
	{
		get
		{
			if (_weaponId == 0)
			{
				CheckWeaponSkinSubpackage();
				if (OwnerEntity == null)
				{
					return 0u;
				}
				_weaponId = OwnerEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			}
			return _weaponId;
		}
	}

	public Entity WeaponOwnerEntity
	{
		get
		{
			if (weaponOwnerEntity == null && OwnerEntity != null)
			{
				WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
				if (component != null)
				{
					weaponOwnerEntity = World?.GetEntity(component.OwnerEntityID);
				}
			}
			return weaponOwnerEntity;
		}
	}

	public Entity WeaponOwnerPlayerEntity
	{
		get
		{
			if (weaponOwnerPlayerEntity == null && WeaponOwnerEntity != null)
			{
				RoleAvatarInfoComponent component = WeaponOwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
				if (component != null)
				{
					weaponOwnerPlayerEntity = World?.GetEntity(component.PlayerEntityId);
				}
			}
			return weaponOwnerPlayerEntity;
		}
	}

	public bool JustBecameVisible { get; set; }

	public float CoverageRatio { get; set; }

	public WeaponMeshLoaderLogicSocket WeaponMeshLoaderLogicSocket => m_WeaponMeshLoaderLogicSocket;

	public void InitShaderEffectHolder()
	{
		if (!_shaderEffectEnabled)
		{
			if (_shaderPendingData == null)
			{
				_shaderPendingData = CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Get();
			}
			if (_removalData == null)
			{
				_removalData = CollectionPool<List<FShaderEffectHandle>, FShaderEffectHandle>.Get();
			}
			if (_currentShaderEffectDic == null)
			{
				CollectionPool<Dictionary<FShaderEffectHandle, LerpEffectCtrl>, KeyValuePair<FShaderEffectHandle, LerpEffectCtrl>>.Get(out _currentShaderEffectDic);
			}
			_shaderEffectEnabled = true;
			World.GetService<IShaderEffectService>("ClientShaderEffectService").RegisterShaderEffectHandler(this);
		}
	}

	public void PendingShaderEffect(FMaterialLerpSetData setData)
	{
		if (!_shaderEffectEnabled)
		{
			InitShaderEffectHolder();
		}
		if (setData.createImmediately)
		{
			World.GetService<IShaderEffectService>("ClientShaderEffectService").OnProcessShaderEffectImmediately(this, setData);
		}
		else
		{
			_shaderPendingData.Add(setData);
		}
	}

	public List<FMaterialLerpSetData> GetPendingData()
	{
		return _shaderPendingData;
	}

	public void ClearPendingData()
	{
		_shaderPendingData.Clear();
	}

	public List<FShaderEffectHandle> GetRemovalData()
	{
		return _removalData;
	}

	public Dictionary<FShaderEffectHandle, LerpEffectCtrl> GetCurrentShaderEffectDic()
	{
		return _currentShaderEffectDic;
	}

	public bool ShaderEffectEnabled()
	{
		return _shaderEffectEnabled;
	}

	public void AddRemovalShaderEffect(FShaderEffectHandle handle)
	{
		_removalData.Add(handle);
	}

	public uint GetOwner()
	{
		return OwnerEntity.ID;
	}

	protected void InitMuzzleEmissionVFX(Material[] weaponMats)
	{
		if (_muzzleEmissionEffectHandlers.Count == 0)
		{
			FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
			{
				EffectType = EffectType.MuzzleEmission,
				CreateImmediately = true
			};
			_muzzleEmissionEffectHandlers.Add(OuterSetShaderEffect(outerSetData, weaponMats));
		}
	}

	public FShaderEffectHandle OuterSetShaderEffect(FOuterSetShaderEffectData outerSetData, Material[] materials = null)
	{
		FShaderEffectHandle fShaderEffectHandle = new FShaderEffectHandle
		{
			UniCode = ++_effectHandleCounter
		};
		ShaderEffectUtils.SetUberShaderEffect(OwnerEntity, new FMaterialLerpSetData(fShaderEffectHandle, materials, outerSetData.EffectType, outerSetData.CreateImmediately, outerSetData.Delay, outerSetData.Duration, outerSetData.AutoRelease, outerSetData.AnimationCurve));
		return fShaderEffectHandle;
	}

	protected void InitWeaponAdditionOverheatComponent()
	{
		if (OwnerEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatActorWeapon combatActorWeapon)
		{
			_overheatComp = combatActorWeapon.GetWeaponAdditionOverheatComponent();
			if (_overheatComp != null)
			{
				bHasAdditionOverheat = true;
			}
		}
	}

	protected void UpdateMuzzleEmissionShaderEffect()
	{
		if (_overheatComp != null)
		{
			float overheatPointsTotalAmount = _overheatComp.OverheatPointsTotalAmount;
			if (overheatPointsTotalAmount != 0f)
			{
				_overheatPercent = _overheatComp.CurrentOverheatPoint / overheatPointsTotalAmount;
			}
		}
		else
		{
			_overheatPercent = 0f;
		}
		_muzzleEmissionValue = _muzzleEmissionCurve.Evaluate(_overheatPercent);
		foreach (FShaderEffectHandle muzzleEmissionEffectHandler in _muzzleEmissionEffectHandlers)
		{
			SetMuzzleEmissionShaderEffect(muzzleEmissionEffectHandler, _muzzleEmissionValue);
		}
	}

	private void SetMuzzleEmissionShaderEffect(FShaderEffectHandle shaderEffect, float targetAlpha)
	{
		_currentShaderEffectDic.TryGetValue(shaderEffect, out var value);
		if (value is StaticEffectCtrl staticEffectCtrl)
		{
			staticEffectCtrl.SetLerpValue(targetAlpha);
		}
	}

	public void ShutdownShaderEffectHolder()
	{
		if (_muzzleEmissionEffectHandlers.Count == 0 || !NeedMuzzleEmissionShaderEffect())
		{
			return;
		}
		_shaderEffectEnabled = false;
		World.GetService<IShaderEffectService>("ClientShaderEffectService").UnRegisterShaderEffectHandler(this);
		if (_shaderPendingData != null)
		{
			_shaderPendingData.Clear();
			CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Release(_shaderPendingData);
		}
		_shaderPendingData = null;
		foreach (KeyValuePair<FShaderEffectHandle, LerpEffectCtrl> item in _currentShaderEffectDic)
		{
			item.Value.Reset();
		}
		RemoveHolderShaderEffectDelegate = null;
		_currentShaderEffectDic.Clear();
		_removalData.Clear();
		_muzzleEmissionEffectHandlers.Clear();
	}

	protected void InitDistortionVFX(Material[] vfxMats)
	{
		FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
		{
			EffectType = EffectType.Distortion,
			CreateImmediately = true
		};
		_distortionEffectHandlers.Add(OuterSetShaderEffect(outerSetData, vfxMats));
	}

	public uint GetWeaponSkinId()
	{
		if (OwnerEntity == null)
		{
			return 0u;
		}
		uint result = WeaponId;
		if (OwnerEntity == null)
		{
			return 0u;
		}
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component != null)
		{
			Entity entity = World.GetEntity(component.OwnerEntityID);
			if (entity != null)
			{
				RoleAndWeaponSkinComponent component2 = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
				if (component2 != null && component2.WeaponSkin != null && component2.WeaponSkin.Id != component2.WeaponSkinId)
				{
					result = (uint)component2.WeaponSkin.Id;
				}
			}
		}
		return result;
	}

	public bool TryGetWeaponSkinVariantInfo(out SkinInfo info)
	{
		info = new SkinInfo();
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component != null)
		{
			Entity entity = World.GetEntity(component.OwnerEntityID);
			if (entity != null)
			{
				RoleAndWeaponSkinComponent component2 = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
				if (component2 != null)
				{
					if (component2.WeaponSkin != null && component2.WeaponSkin.Id != component2.WeaponSkinId)
					{
						info.skinId = component2.WeaponSkin.Id;
						info.skinVariantId = 0;
						info.matList.Clear();
					}
					else
					{
						info.skinId = component2.WeaponSkinId;
						info.skinVariantId = component2.WeaponSkinVariantId;
						info.matList = component2.WeaponSkinVariantMatList;
					}
					return true;
				}
			}
		}
		return false;
	}

	private void Awake()
	{
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		Log.Publish($"[WeaponEntityActor]: On Init {ownerEntity.ID}");
		InitSocket();
		base.OnInit(world, ownerEntity);
		IsInitialized = true;
		IsShutDowned = false;
		_ = WeaponMeshLoaderLogicSocket?.OnWeaponActorInitComplete;
		WeaponMeshLoaderLogicSocket?.OnWeaponActorInitComplete?.Invoke();
		InitWeaponAdditionOverheatComponent();
	}

	protected override void OnShutdown()
	{
		base.OnShutdown();
		IsInitialized = false;
		IsShutDowned = true;
		OnShutDownVFX();
		ShutdownShaderEffectHolder();
		ResetCachedVariables();
	}

	protected void ResetCachedVariables()
	{
		_weaponId = 0u;
		weaponOwnerEntity = null;
		weaponOwnerPlayerEntity = null;
		_meshLoaded = false;
		bHasAdditionOverheat = false;
	}

	protected bool IsCameraOwnerEntity()
	{
		if (weaponOwnerEntity == null)
		{
			return false;
		}
		return CameraUtil.GetCameraOwnerEntityID(World) == weaponOwnerEntity.ID;
	}

	public override void Execute()
	{
		if (TryGetRoleShowVisualTag())
		{
			base.Execute();
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (TryGetRoleShowVisualTag())
		{
			base.MonoUpdate(deltaTime);
			if (NeedMuzzleEmissionShaderEffect())
			{
				UpdateMuzzleEmissionShaderEffect();
			}
		}
	}

	private bool NeedMuzzleEmissionShaderEffect()
	{
		if (IsCameraOwnerEntity())
		{
			return bHasAdditionOverheat;
		}
		return false;
	}

	private bool NeedDistortionShaderEffect()
	{
		return IsCameraOwnerEntity();
	}

	public override void NetExecute()
	{
		base.NetExecute();
	}

	public bool TryGetRoleShowVisualTag()
	{
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component != null)
		{
			return World.GetEntity(component.OwnerEntityID).HasTag(46);
		}
		return false;
	}

	public void CheckWeaponSkinSubpackage()
	{
		if (OwnerEntity == null)
		{
			return;
		}
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return;
		}
		Entity entity = World.GetEntity(component.OwnerEntityID);
		if (entity == null)
		{
			return;
		}
		RoleAndWeaponSkinComponent component2 = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		TbWeaponSkin tbWeaponSkin = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponSkin;
		WeaponSkin weaponSkin = tbWeaponSkin.Get(component2.WeaponSkinId);
		if (weaponSkin != null && AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			if (component2.WeaponSkin == null)
			{
				component2.WeaponSkin = tbWeaponSkin.Get(weaponSkin.WeaponId);
			}
			else if (!string.IsNullOrEmpty(component2.WeaponSkin.WeaponName) && !AssetCtrl.CanLoadTemp(component2.WeaponSkin.WeaponName))
			{
				component2.WeaponSkin = tbWeaponSkin.Get(weaponSkin.WeaponId);
			}
		}
	}

	public bool IsRenderedVisible()
	{
		return true;
	}

	public void SetOutLine(EOutlineState state)
	{
	}

	public EOutlineState GetCurOutLineState()
	{
		if (OwnerEntity == null)
		{
			return EOutlineState.Disable;
		}
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return EOutlineState.Disable;
		}
		Entity entity = World.GetEntity(component.OwnerEntityID);
		if (entity == null)
		{
			return EOutlineState.Disable;
		}
		if (!(World.GetEntityActor<IEntityActor>(entity) is IVisibleProxy visibleProxy))
		{
			return EOutlineState.Disable;
		}
		return visibleProxy.GetCurOutLineState();
	}

	public int GetCullingGroupLOD()
	{
		if (OwnerEntity == null)
		{
			return 0;
		}
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return 0;
		}
		Entity entity = World.GetEntity(component.OwnerEntityID);
		if (entity == null)
		{
			return 0;
		}
		if (!(World.GetEntityActor<IEntityActor>(entity) is IVisibleProxy visibleProxy))
		{
			return 0;
		}
		return visibleProxy.GetCullingGroupLOD();
	}

	public virtual IVisibleProxy.VisibleState GetVisibleState()
	{
		if (OwnerEntity == null)
		{
			return IVisibleProxy.VisibleState.Visible;
		}
		WeaponCurrentStateComponent component = OwnerEntity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component == null)
		{
			return IVisibleProxy.VisibleState.Visible;
		}
		Entity entity = World.GetEntity(component.OwnerEntityID);
		if (entity == null)
		{
			return IVisibleProxy.VisibleState.Visible;
		}
		if (!(World.GetEntityActor<IEntityActor>(entity) is IVisibleProxy visibleProxy))
		{
			return IVisibleProxy.VisibleState.Visible;
		}
		return visibleProxy.GetVisibleState();
	}

	public void UpdateVisibilityState()
	{
	}

	public void OnInitVFX()
	{
		if (m_WeaponMeshLoaderLogicSocket == null)
		{
			InitSocket();
		}
		if (WeaponMeshLoaderLogicSocket != null)
		{
			if (WeaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack != null)
			{
				Delegate[] invocationList = WeaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = WeaponMeshLoaderLogicSocket;
					weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Remove(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)invocationList[i]);
				}
			}
			WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket2 = WeaponMeshLoaderLogicSocket;
			weaponMeshLoaderLogicSocket2.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Combine(weaponMeshLoaderLogicSocket2.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(OnMeshLoadComplete));
		}
		Signals.Get<RunningKillNotifySignal>().AddListener(OnContinueKillChangeNotify);
		World.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
	}

	private void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		Entity entity = WeaponOwnerEntity;
		if (entity == null)
		{
			return;
		}
		if (entity.HasTag(46))
		{
			WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = WeaponMeshLoaderLogicSocket;
			if (_meshLoaded && weaponMeshLoaderLogicSocket != null)
			{
				InitMuzzleEmissionVFX(weaponMeshLoaderLogicSocket.MeshMaterialArray);
			}
		}
		else if (_meshLoaded && WeaponMeshLoaderLogicSocket != null)
		{
			ShutdownShaderEffectHolder();
		}
	}

	public void OnEnterMainState(EWeaponMainStateType newWeaponMainStateType)
	{
	}

	private void OnMeshLoadComplete(List<MeshLoaderContainer> meshLoaderContainers)
	{
		_meshLoaded = true;
		if (WeaponMeshLoaderLogicSocket != null)
		{
			WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = WeaponMeshLoaderLogicSocket;
			weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Remove(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(OnMeshLoadComplete));
		}
		PlayMagazineNormalEffect();
		InitNormalOrContinueKillEffect();
		if (NeedMuzzleEmissionShaderEffect())
		{
			Entity entity = WeaponOwnerEntity;
			if (entity != null && entity.HasTag(46))
			{
				InitMuzzleEmissionVFX(WeaponMeshLoaderLogicSocket.MeshMaterialArray);
			}
		}
		if (NeedDistortionShaderEffect())
		{
			PlayDistortionEffect();
		}
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<FBattleOnDeath>(9002u, OnDeathEffect);
		service.AddListenerCB<uint, LRWeaponType>(8050u, OnShellDropped);
	}

	public void AfterRoleVisual()
	{
		InitNormalOrContinueKillEffect();
	}

	private void InitNormalOrContinueKillEffect()
	{
		if (WeaponOwnerPlayerEntity == null)
		{
			PlayKeepNormalEffect(LRWeaponType.LeftWeapon);
			PlayKeepNormalEffect(LRWeaponType.RightWeapon);
		}
		else
		{
			OnContinueKillChangeNotify(WeaponOwnerPlayerEntity.ID);
		}
	}

	private void OnShutDownVFX()
	{
		StopMagazineNormalEffect();
		StopKeepNormalAndContinueKillEffect(LRWeaponType.LeftWeapon);
		StopKeepNormalAndContinueKillEffect(LRWeaponType.RightWeapon);
		StopMuzzleHotSmokeEffect(deSpawn: true);
		StopDistortionEffect();
		StopMuzzleFlashEffect();
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (service != null)
		{
			service.RemoveListenerCB<FBattleOnDeath>(9002u, OnDeathEffect);
			service.RemoveListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
			service.RemoveListenerCB<uint, LRWeaponType>(8050u, OnShellDropped);
		}
		Signals.Get<RunningKillNotifySignal>().RemoveListener(OnContinueKillChangeNotify);
		ResetEffectVars();
	}

	public void PlayMuzzleFlashEffect(int bulletId, LRWeaponType lrWeaponType)
	{
		uint weaponSkinId = GetWeaponSkinId();
		PlayMuzzleFlashEffect(weaponSkinId);
		PlayMuzzleFlashLight_1P();
	}

	public void PlayAddtionMuzzleFlashEffect(int bulletId, LRWeaponType lrWeaponType)
	{
		uint weaponSkinId = GetWeaponSkinId();
		PlayAddtionMuzzleFlashEffect(weaponSkinId);
	}

	private void PlayMuzzleFlashLight_1P()
	{
		if (WeaponOwnerEntity == null || !IsCameraOwnerEntity())
		{
			return;
		}
		LRWeaponType isLeftWeaponFire = WeaponUtil.GetIsLeftWeaponFire(World, OwnerEntity);
		Transform muzzleFlashSocketTransform = GetMuzzleFlashSocketTransform(isLeftWeaponFire);
		if (muzzleFlashSocketTransform != null)
		{
			WeaponMuzzleFlashLight componentInChildren = muzzleFlashSocketTransform.GetComponentInChildren<WeaponMuzzleFlashLight>();
			if (componentInChildren != null)
			{
				componentInChildren.PlayLightOnce();
			}
		}
	}

	public void PlayKeepNormalEffect(LRWeaponType lrWeaponType)
	{
		if (OwnerEntity == null)
		{
			return;
		}
		StopKeepNormalAndContinueKillEffect(lrWeaponType);
		bool flag = OwnerEntity.IsAutonomousEntity(World);
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		bool flag2 = lrWeaponType == LRWeaponType.LeftWeapon;
		if (!weaponPersistenceConfigData.IsDual & flag2)
		{
			return;
		}
		int num = 0;
		if (flag2)
		{
			num = (flag ? weaponPersistenceConfigData.VFXKeepNormalAsset1PL : weaponPersistenceConfigData.VFXKeepNormalAsset3PL);
		}
		else
		{
			num = (flag ? weaponPersistenceConfigData.VFXKeepNormalAsset1P : weaponPersistenceConfigData.VFXKeepNormalAsset3P);
		}
		if (num == 0)
		{
			return;
		}
		if (!flag2)
		{
			if (num == _currentKeepNormalAndContinueKillVfxId)
			{
				return;
			}
		}
		else if (num == _currentKeepNormalAndContinueKillVfxId_L)
		{
			return;
		}
		string text = null;
		text = (flag2 ? weaponPersistenceConfigData.VFXTriggersSocketName1PL : weaponPersistenceConfigData.VFXTriggersSocketName1P);
		PlayNormalOrContinueKillEffect(text, num, lrWeaponType);
	}

	private void PlayMagazineNormalEffect()
	{
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		bool flag = OwnerEntity.IsAutonomousEntity(World);
		int num = (flag ? weaponPersistenceConfigData.VFXMagazineNormalAsset1P : weaponPersistenceConfigData.VFXMagazineNormalAsset3P);
		if (num == 0)
		{
			return;
		}
		string vFXMagazineSocketName = weaponPersistenceConfigData.VFXMagazineSocketName;
		IWeaponActor entityActor = World.GetEntityActor<IWeaponActor>(OwnerEntity);
		Transform socketTransform = entityActor.GetSocketTransform(vFXMagazineSocketName, LRWeaponType.RightWeapon);
		float3 spawnPosition = ((socketTransform != null) ? socketTransform.position.ToFloat3() : float3.zero);
		VFXBaseSpawnParam spawnParam = CreateVfxSpawnParam(num, weaponSkinId, spawnPosition, OwnerEntity.ID, "", socketTransform);
		_magazineNormalVfx = VFXUtils.SpawnAsyncVFX(World, spawnParam);
		if (weaponPersistenceConfigData.IsDual)
		{
			int num2 = (flag ? weaponPersistenceConfigData.VFXMagazineNormalAsset1PL : weaponPersistenceConfigData.VFXMagazineNormalAsset3PL);
			if (num2 != 0)
			{
				string vFXMagazineSocketNameL = weaponPersistenceConfigData.VFXMagazineSocketNameL;
				Transform socketTransform2 = entityActor.GetSocketTransform(vFXMagazineSocketNameL, LRWeaponType.LeftWeapon);
				float3 spawnPosition2 = ((socketTransform2 != null) ? socketTransform2.position.ToFloat3() : float3.zero);
				VFXBaseSpawnParam spawnParam2 = CreateVfxSpawnParam(num2, weaponSkinId, spawnPosition2, OwnerEntity.ID, "", socketTransform2);
				_magazineNormalVfx_L = VFXUtils.SpawnAsyncVFX(World, spawnParam2);
			}
		}
	}

	public void StopMagazineNormalEffect()
	{
		if (_magazineNormalVfx > 0)
		{
			VFXUtils.DeSpawnVFX(World, _magazineNormalVfx);
			_magazineNormalVfx = 0L;
		}
		if (_magazineNormalVfx_L > 0)
		{
			VFXUtils.DeSpawnVFX(World, _magazineNormalVfx_L);
			_magazineNormalVfx_L = 0L;
		}
	}

	private void PlayNormalOrContinueKillEffect(string socket, int vfxIndex, LRWeaponType lrWeaponType)
	{
		uint weaponSkinId = GetWeaponSkinId();
		Transform socketTransform = World.GetEntityActor<IWeaponActor>(OwnerEntity).GetSocketTransform(socket, lrWeaponType);
		_ = socketTransform == null;
		float3 spawnPosition = ((socketTransform != null) ? socketTransform.position.ToFloat3() : float3.zero);
		VFXBaseSpawnParam spawnParam = CreateVfxSpawnParam(vfxIndex, weaponSkinId, spawnPosition, OwnerEntity.ID, "", socketTransform);
		if (lrWeaponType == LRWeaponType.LeftWeapon)
		{
			_keepNormalAndContinueKillVfx_L = VFXUtils.SpawnAsyncVFX(World, spawnParam);
			_currentKeepNormalAndContinueKillVfxId_L = vfxIndex;
		}
		else
		{
			_keepNormalAndContinueKillVfx = VFXUtils.SpawnAsyncVFX(World, spawnParam);
			_currentKeepNormalAndContinueKillVfxId = vfxIndex;
		}
	}

	public void StopKeepNormalAndContinueKillEffect(LRWeaponType lrWeaponType)
	{
		if (lrWeaponType == LRWeaponType.RightWeapon && _keepNormalAndContinueKillVfx > 0)
		{
			VFXUtils.DeSpawnVFX(World, _keepNormalAndContinueKillVfx);
			_keepNormalAndContinueKillVfx = 0L;
			_currentKeepNormalAndContinueKillVfxId = 0;
		}
		if (lrWeaponType == LRWeaponType.LeftWeapon && _keepNormalAndContinueKillVfx_L > 0)
		{
			VFXUtils.DeSpawnVFX(World, _keepNormalAndContinueKillVfx_L);
			_keepNormalAndContinueKillVfx_L = 0L;
			_currentKeepNormalAndContinueKillVfxId_L = 0;
		}
	}

	protected void ResetEffectVars()
	{
		if (_keepNormalAndContinueKillVfx > 0)
		{
			VFXUtils.DeSpawnVFX(World, _keepNormalAndContinueKillVfx);
			_keepNormalAndContinueKillVfx = 0L;
			_currentKeepNormalAndContinueKillVfxId = 0;
		}
		if (_keepNormalAndContinueKillVfx_L > 0)
		{
			VFXUtils.DeSpawnVFX(World, _keepNormalAndContinueKillVfx_L);
			_keepNormalAndContinueKillVfx_L = 0L;
			_currentKeepNormalAndContinueKillVfxId_L = 0;
		}
	}

	public void PlayContinueFireKilledSound(uint continueKilledCount)
	{
		if (OwnerEntity == null)
		{
			return;
		}
		Entity entity = WeaponOwnerEntity;
		if (entity == null || !CameraUtil.IsCameraOwnerEntity(World, WeaponOwnerEntity.ID))
		{
			return;
		}
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		List<string> vFXTriggerContinueFireKilledSound = weaponPersistenceConfigData.VFXTriggerContinueFireKilledSound;
		List<int> vFXTriggerContinueFireKilledCount = weaponPersistenceConfigData.VFXTriggerContinueFireKilledCount;
		int indexOfContinueKilledVfx = GetIndexOfContinueKilledVfx(continueKilledCount, vFXTriggerContinueFireKilledCount);
		if (vFXTriggerContinueFireKilledSound != null && vFXTriggerContinueFireKilledSound.Count > 0)
		{
			if (indexOfContinueKilledVfx == -1 || indexOfContinueKilledVfx >= vFXTriggerContinueFireKilledSound.Count)
			{
				return;
			}
			string eventName = vFXTriggerContinueFireKilledSound.get_Item(indexOfContinueKilledVfx);
			AudioUtil.PostWeaponNormalEvent(World, entity.ID, eventName);
		}
		if (WeaponTypeUtil.IsDualGun(World, OwnerEntity))
		{
			List<string> vFXTriggerContinueFireKilledSoundL = weaponPersistenceConfigData.VFXTriggerContinueFireKilledSoundL;
			if (vFXTriggerContinueFireKilledSoundL != null && vFXTriggerContinueFireKilledSoundL.Count > 0 && indexOfContinueKilledVfx < vFXTriggerContinueFireKilledSoundL.Count)
			{
				string eventName2 = vFXTriggerContinueFireKilledSoundL.get_Item(indexOfContinueKilledVfx);
				AudioUtil.PostWeaponNormalEvent(World, entity.ID, eventName2);
			}
		}
	}

	public bool PlayKeepContinueFireKilledEffect(uint continueKilledCount, LRWeaponType lrWeaponType)
	{
		if (OwnerEntity == null)
		{
			return false;
		}
		uint weaponSkinId = GetWeaponSkinId();
		bool flag = lrWeaponType == LRWeaponType.LeftWeapon;
		bool flag2 = OwnerEntity.IsAutonomousEntity(World);
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		if (!weaponPersistenceConfigData.IsDual & flag)
		{
			return false;
		}
		List<int> list = null;
		List<int> list2 = null;
		if (flag)
		{
			list = (flag2 ? weaponPersistenceConfigData.VFXTriggerContinueFireKilledAsset1PL : weaponPersistenceConfigData.VFXTriggerContinueFireKilledAsset3PL);
			list2 = weaponPersistenceConfigData.VFXTriggerContinueFireKilledCountL;
		}
		else
		{
			list = (flag2 ? weaponPersistenceConfigData.VFXTriggerContinueFireKilledAsset1P : weaponPersistenceConfigData.VFXTriggerContinueFireKilledAsset3P);
			list2 = weaponPersistenceConfigData.VFXTriggerContinueFireKilledCount;
		}
		int indexOfContinueKilledVfx = GetIndexOfContinueKilledVfx(continueKilledCount, list2);
		if (indexOfContinueKilledVfx == -1)
		{
			return false;
		}
		if (indexOfContinueKilledVfx >= list.Count)
		{
			return false;
		}
		int num = list.get_Item(indexOfContinueKilledVfx);
		if (num == 0)
		{
			return false;
		}
		if (flag && num == _currentKeepNormalAndContinueKillVfxId_L)
		{
			return true;
		}
		if (!flag && num == _currentKeepNormalAndContinueKillVfxId)
		{
			return true;
		}
		StopKeepNormalAndContinueKillEffect(lrWeaponType);
		string text = null;
		text = ((!flag) ? weaponPersistenceConfigData.VFXTriggersSocketName1P : weaponPersistenceConfigData.VFXTriggersSocketName1PL);
		PlayNormalOrContinueKillEffect(text, num, lrWeaponType);
		return true;
	}

	private int GetIndexOfContinueKilledVfx(uint killedCount, List<int> killedCountList)
	{
		for (int i = 0; i < killedCountList.Count; i++)
		{
			if (killedCountList.get_Item(i) == killedCount)
			{
				return i;
			}
		}
		int result = -1;
		for (int j = 0; j < killedCountList.Count && killedCountList.get_Item(j) <= killedCount; j++)
		{
			result = j;
		}
		return result;
	}

	private void OnContinueKillChangeNotify(uint playerEntityId)
	{
		if (WeaponOwnerPlayerEntity == null || WeaponOwnerPlayerEntity.ID != playerEntityId)
		{
			return;
		}
		PlayerKillStreakComponent component = WeaponOwnerPlayerEntity.GetComponent<PlayerKillStreakComponent>();
		if (component == null)
		{
			PlayKeepNormalEffect(LRWeaponType.LeftWeapon);
			PlayKeepNormalEffect(LRWeaponType.RightWeapon);
		}
		else if (World.CommandFrame < component.EndFrame)
		{
			PlayContinueFireKilledSound(component.CurKillStreak);
			if (!PlayKeepContinueFireKilledEffect(component.CurKillStreak, LRWeaponType.RightWeapon))
			{
				PlayKeepNormalEffect(LRWeaponType.RightWeapon);
			}
			if (WeaponTypeUtil.IsDualGun(World, OwnerEntity) && !PlayKeepContinueFireKilledEffect(component.CurKillStreak, LRWeaponType.LeftWeapon))
			{
				PlayKeepNormalEffect(LRWeaponType.LeftWeapon);
			}
		}
		else
		{
			if (WeaponTypeUtil.IsDualGun(World, OwnerEntity))
			{
				PlayKeepNormalEffect(LRWeaponType.LeftWeapon);
			}
			PlayKeepNormalEffect(LRWeaponType.RightWeapon);
		}
	}

	public void PlayFireKilledEffect(LRWeaponType lrWeaponType)
	{
		if (OwnerEntity == null || !OwnerEntity.IsAutonomousEntity(World))
		{
			return;
		}
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		int vFXTriggerFireKilledAsset1P = weaponPersistenceConfigData.VFXTriggerFireKilledAsset1P;
		if (vFXTriggerFireKilledAsset1P == 0)
		{
			return;
		}
		float commandFrameTime = World.CommandFrameTime;
		if (commandFrameTime - _lastPlayFireKilledEffectTime < 0.25f)
		{
			return;
		}
		StopFireKilledEffect(lrWeaponType);
		string vFXTriggersSocketName1P = weaponPersistenceConfigData.VFXTriggersSocketName1P;
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = vFXTriggerFireKilledAsset1P;
		IWeaponActor entityActor = World.GetEntityActor<IWeaponActor>(OwnerEntity);
		oneObject.Parent = entityActor.GetSocketTransform(vFXTriggersSocketName1P, lrWeaponType);
		if (!(oneObject.Parent == null))
		{
			oneObject.Position = oneObject.Parent.position.ToFloat3();
			oneObject.Rotation = oneObject.Parent.rotation.ToQuaternion();
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Weapon,
				HintID = (int)weaponSkinId
			};
			if (lrWeaponType == LRWeaponType.LeftWeapon)
			{
				_fireKilledEffect_L = VFXUtils.SpawnAsyncVFX(World, oneObject);
				return;
			}
			_fireKilledEffect = VFXUtils.SpawnAsyncVFX(World, oneObject);
			_lastPlayFireKilledEffectTime = commandFrameTime;
		}
	}

	private void PlayFireKilledSound()
	{
		if (OwnerEntity == null)
		{
			return;
		}
		Entity entity = WeaponOwnerEntity;
		if (entity != null && CameraUtil.IsCameraOwnerEntity(World, WeaponOwnerEntity.ID))
		{
			uint weaponSkinId = GetWeaponSkinId();
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
			string vFXTriggerFireKilledSound = weaponPersistenceConfigData.VFXTriggerFireKilledSound;
			AudioUtil.PostWeaponNormalEvent(World, entity.ID, vFXTriggerFireKilledSound);
			if (WeaponTypeUtil.IsDualGun(World, OwnerEntity))
			{
				string vFXTriggerFireKilledSoundL = weaponPersistenceConfigData.VFXTriggerFireKilledSoundL;
				AudioUtil.PostWeaponNormalEvent(World, entity.ID, vFXTriggerFireKilledSoundL);
			}
		}
	}

	public void StopFireKilledEffect(LRWeaponType lrWeaponType)
	{
		switch (lrWeaponType)
		{
		case LRWeaponType.LeftWeapon:
			if (_fireKilledEffect_L > 0)
			{
				VFXUtils.DeSpawnVFX(World, _fireKilledEffect_L);
				_fireKilledEffect_L = 0L;
			}
			break;
		case LRWeaponType.RightWeapon:
			if (_fireKilledEffect > 0)
			{
				VFXUtils.DeSpawnVFX(World, _fireKilledEffect);
				_fireKilledEffect = 0L;
			}
			break;
		}
	}

	public void PlayFireKilledDeadEffect(ApplyDamageInfo damageInfo)
	{
		if (damageInfo == null)
		{
			return;
		}
		Entity entity = World.GetEntity(damageInfo.TargetEntityID);
		if (entity == null || entity.HasTag(1018) || OwnerEntity == null)
		{
			return;
		}
		bool flag = OwnerEntity.IsAutonomousEntity(World);
		float3 zero = float3.zero;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			zero = applyPointDamageInfo.HitPos;
		}
		else
		{
			zero = ((!(damageInfo is ApplyRadialDamageInfo applyRadialDamageInfo)) ? entity.GetComponent<TransformPositionComponent, Game>().LogicPosition : applyRadialDamageInfo.HitPos);
		}
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		int num = (flag ? weaponPersistenceConfigData.VFXTriggerFireKilledDeadAsset1P : weaponPersistenceConfigData.VFXTriggerFireKilledDeadAsset3P);
		if (num != 0)
		{
			CreateFireKilledDeadEffectVFX(num, weaponSkinId, zero, damageInfo.TargetEntityID, weaponPersistenceConfigData.VFXTriggerFireKilledDeadAssetSocketName);
		}
		string killTargetVFXSound = weaponPersistenceConfigData.KillTargetVFXSound;
		if (killTargetVFXSound != "")
		{
			AudioUtil.PostEvent(World, killTargetVFXSound, zero);
		}
		EFireColliderHardness eFireColliderHardness = HitTypeMask.HasAnyBodyPart(damageInfo.HitTypeMask);
		if (eFireColliderHardness == EFireColliderHardness.None && HitTypeMask.HitMaskHasEnum(damageInfo.HitTypeMask, EFireColliderHardness.Weak))
		{
			eFireColliderHardness = EFireColliderHardness.Head;
		}
		if (eFireColliderHardness == EFireColliderHardness.Head)
		{
			int num2 = (flag ? weaponPersistenceConfigData.VFXTriggerWeakFireKilledDeadAsset1P : weaponPersistenceConfigData.VFXTriggerWeakFireKilledDeadAsset3P);
			if (num2 != 0)
			{
				CreateFireKilledDeadEffectVFX(num2, weaponSkinId, zero, damageInfo.TargetEntityID, weaponPersistenceConfigData.VFXTriggerWeakFireKilledDeadAssetSocketName);
			}
		}
	}

	private VFXBaseSpawnParam CreateVfxSpawnParam(int vfxIndex, uint weaponSkinId, float3 spawnPosition, uint targetEntityID, string socketName = "", Transform parent = null)
	{
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = vfxIndex;
		oneObject.Parent = parent;
		if (oneObject.Parent != null)
		{
			oneObject.Position = oneObject.Parent.position.ToFloat3();
			oneObject.Rotation = oneObject.Parent.rotation.ToQuaternion();
		}
		else
		{
			oneObject.Position = spawnPosition;
		}
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.ReceiverEntityId = targetEntityID;
		oneObject.SpawnerEntityId = OwnerEntity.ID;
		oneObject.SocketName = socketName;
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Weapon,
			HintID = (int)weaponSkinId
		};
		return oneObject;
	}

	private long CreateFireKilledDeadEffectVFX(int vfxIndex, uint weaponSkinId, float3 spawnPosition, uint targetEntityID, string socketName = "")
	{
		VFXBaseSpawnParam vFXBaseSpawnParam = CreateVfxSpawnParam(vfxIndex, weaponSkinId, spawnPosition, targetEntityID, socketName);
		if (socketName != "")
		{
			Entity entity = World.GetEntity(targetEntityID);
			if (entity != null)
			{
				IBasePawnActor entityActor = World.GetEntityActor<IBasePawnActor>(entity);
				if (entityActor != null)
				{
					return entityActor.AttachEffectTo(vFXBaseSpawnParam);
				}
			}
		}
		return VFXUtils.SpawnAsyncVFX(World, vFXBaseSpawnParam);
	}

	public void PlayReloadEffect()
	{
		if (OwnerEntity == null || !OwnerEntity.IsAutonomousEntity(World))
		{
			return;
		}
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		int vFXTriggerChangeClipAsset1P = weaponPersistenceConfigData.VFXTriggerChangeClipAsset1P;
		if (vFXTriggerChangeClipAsset1P == 0)
		{
			return;
		}
		string vFXTriggersSocketName1P = weaponPersistenceConfigData.VFXTriggersSocketName1P;
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = vFXTriggerChangeClipAsset1P;
		IWeaponActor entityActor = World.GetEntityActor<IWeaponActor>(OwnerEntity);
		oneObject.Parent = entityActor.GetSocketTransform(vFXTriggersSocketName1P, LRWeaponType.RightWeapon);
		if (oneObject.Parent == null)
		{
			return;
		}
		oneObject.Position = oneObject.Parent.position.ToFloat3();
		oneObject.Rotation = oneObject.Parent.rotation.ToQuaternion();
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Weapon,
			HintID = (int)weaponSkinId
		};
		VFXUtils.SpawnAsyncVFX(World, oneObject);
		if (WeaponTypeUtil.IsDualGun(World, OwnerEntity))
		{
			VFXBaseSpawnParam oneObject2 = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject2.VFXTypeId = 0u;
			oneObject2.VFXIndexId = vFXTriggerChangeClipAsset1P;
			oneObject2.Parent = entityActor.GetSocketTransform(vFXTriggersSocketName1P, LRWeaponType.LeftWeapon);
			if (!(oneObject2.Parent == null))
			{
				oneObject2.Position = oneObject2.Parent.position.ToFloat3();
				oneObject2.Rotation = oneObject2.Parent.rotation.ToQuaternion();
				oneObject2.Scale = new float3(1f, 1f, 1f);
				oneObject2.ReceiverEntityId = (oneObject2.SpawnerEntityId = OwnerEntity.ID);
				oneObject2.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.Weapon,
					HintID = (int)weaponSkinId
				};
				VFXUtils.SpawnAsyncVFX(World, oneObject2);
			}
		}
	}

	private void OnDeathEffect(FBattleOnDeath fBattleOnDeath)
	{
		if (WeaponOwnerEntity != null && fBattleOnDeath.CasterID == WeaponOwnerEntity.ID)
		{
			if (WeaponTypeUtil.IsDualGun(World, OwnerEntity))
			{
				PlayFireKilledEffect(LRWeaponType.LeftWeapon);
			}
			PlayFireKilledEffect(LRWeaponType.RightWeapon);
			PlayFireKilledDeadEffect(fBattleOnDeath.DamageInfo);
			PlayFireKilledSound();
		}
	}

	public void PlayMuzzleHotSmokeEffect(LRWeaponType lrWeaponType)
	{
		if (lrWeaponType == LRWeaponType.LeftWeapon)
		{
			PlayMuzzleHotSmokeEffect(ref _muzzleHotSmokeEffect_L, lrWeaponType);
		}
		else
		{
			PlayMuzzleHotSmokeEffect(ref _muzzleHotSmokeEffect, lrWeaponType);
		}
	}

	private void PlayMuzzleHotSmokeEffect(ref long _muzzleHotSmokeEffect, LRWeaponType lrWeaponType)
	{
		bool flag = false;
		if (_muzzleHotSmokeEffect <= 0)
		{
			uint weaponSkinId = GetWeaponSkinId();
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
			if (weaponPersistenceConfigData != null)
			{
				int muzzleHotSmokeAsset = weaponPersistenceConfigData.MuzzleHotSmokeAsset;
				string socket = "WeaponFireMuzzleFlashSocket";
				flag = SpawnOnlyOneBaseEffect(muzzleHotSmokeAsset, socket, ref _muzzleHotSmokeEffect, lrWeaponType);
			}
		}
		if (_muzzleHotSmokeEffect > 0 && !flag)
		{
			IVFX vFX = VFXUtils.GetVFX(World, _muzzleHotSmokeEffect);
			if (vFX != null)
			{
				vFX.ReplayVFX(stop: true);
			}
			else
			{
				_muzzleHotSmokeEffect = 0L;
			}
		}
	}

	private void StopMuzzleHotSmokeEffect(bool deSpawn)
	{
		if (_muzzleHotSmokeEffect > 0)
		{
			IVFX vFX = VFXUtils.GetVFX(World, _muzzleHotSmokeEffect);
			if (deSpawn)
			{
				VFXUtils.DeSpawnVFX(World, _muzzleHotSmokeEffect);
				_muzzleHotSmokeEffect = 0L;
			}
			else
			{
				vFX.StopVFX();
			}
		}
		if (_muzzleHotSmokeEffect_L > 0)
		{
			IVFX vFX2 = VFXUtils.GetVFX(World, _muzzleHotSmokeEffect_L);
			if (deSpawn)
			{
				VFXUtils.DeSpawnVFX(World, _muzzleHotSmokeEffect_L);
				_muzzleHotSmokeEffect_L = 0L;
			}
			else
			{
				vFX2.StopVFX();
			}
		}
	}

	private bool SpawnOnlyOneBaseEffect(int vfxIndex, string socket, ref long effectIndex, LRWeaponType lrWeaponType)
	{
		if (vfxIndex == 0)
		{
			return false;
		}
		if (OwnerEntity != null)
		{
			uint weaponSkinId = GetWeaponSkinId();
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = vfxIndex;
			IWeaponActor entityActor = World.GetEntityActor<IWeaponActor>(OwnerEntity);
			oneObject.Parent = entityActor.GetSocketTransform(socket, lrWeaponType);
			if (oneObject.Parent == null)
			{
				return false;
			}
			oneObject.Position = oneObject.Parent.position.ToFloat3();
			oneObject.Rotation = oneObject.Parent.rotation.ToQuaternion();
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Weapon,
				HintID = (int)weaponSkinId
			};
			effectIndex = VFXUtils.SpawnVFX(World, oneObject);
			return effectIndex > 0;
		}
		return false;
	}

	private void PlayDistortionEffect()
	{
		PlayMuzzleDistortionEffect();
		PlayEjectPoolDistortionEffect();
	}

	private void PlayMuzzleDistortionEffect()
	{
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		int muzzleDistortionAsset = weaponPersistenceConfigData.MuzzleDistortionAsset;
		string socket = "WeaponFireMuzzleFlashSocket";
		SpawnOnlyOneBaseEffect(muzzleDistortionAsset, socket, ref _muzzleDistortionEffect, LRWeaponType.RightWeapon);
		if (weaponPersistenceConfigData.IsDual)
		{
			int muzzleDistortionAssetL = weaponPersistenceConfigData.MuzzleDistortionAssetL;
			string socket2 = "WeaponFireMuzzleFlashSocket";
			SpawnOnlyOneBaseEffect(muzzleDistortionAssetL, socket2, ref _muzzleDistortionEffect_L, LRWeaponType.LeftWeapon);
		}
	}

	private void PlayEjectPoolDistortionEffect()
	{
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		int ejectPortDistortionSocket = weaponPersistenceConfigData.EjectPortDistortionSocket;
		string socket = "WeaponEjectPortSocket";
		SpawnOnlyOneBaseEffect(ejectPortDistortionSocket, socket, ref _ejectPortDistortionEffect, LRWeaponType.RightWeapon);
		if (weaponPersistenceConfigData.IsDual)
		{
			int ejectPortDistortionSocketL = weaponPersistenceConfigData.EjectPortDistortionSocketL;
			string socket2 = "WeaponEjectPortSocket";
			SpawnOnlyOneBaseEffect(ejectPortDistortionSocketL, socket2, ref _ejectPortDistortionEffect_L, LRWeaponType.LeftWeapon);
		}
	}

	private void StopDistortionEffect()
	{
		StopMuzzleDistortionSmokeEffect();
		StopEjectPoolDistortionEffect();
	}

	private void StopMuzzleDistortionSmokeEffect()
	{
		VFXUtils.DeSpawnVFX(World, _muzzleDistortionEffect);
		_muzzleDistortionEffect = 0L;
		VFXUtils.DeSpawnVFX(World, _muzzleDistortionEffect_L);
		_muzzleDistortionEffect_L = 0L;
	}

	private void StopEjectPoolDistortionEffect()
	{
		VFXUtils.DeSpawnVFX(World, _ejectPortDistortionEffect);
		_ejectPortDistortionEffect = 0L;
		VFXUtils.DeSpawnVFX(World, _ejectPortDistortionEffect_L);
		_ejectPortDistortionEffect_L = 0L;
	}

	protected void PlayMuzzleFlashEffect(uint weaponId)
	{
		CheckAndInitSpawnMuzzleFlashEffects(weaponId);
		int muzzleFlashEffectIndex = GetMuzzleFlashEffectIndex(weaponId);
		if (WeaponUtil.GetIsLeftWeaponFire(World, OwnerEntity) == LRWeaponType.LeftWeapon)
		{
			if (_muzzleFlashEffects_L != null && _muzzleFlashEffects_L.Count > muzzleFlashEffectIndex)
			{
				IVFX vFX = VFXUtils.GetVFX(World, _muzzleFlashEffects_L.get_Item(muzzleFlashEffectIndex));
				if (vFX != null)
				{
					vFX.SetManualVisible(state: true);
					vFX.ReplayVFX(stop: true);
				}
			}
		}
		else if (_muzzleFlashEffects != null && _muzzleFlashEffects.Count > muzzleFlashEffectIndex)
		{
			IVFX vFX2 = VFXUtils.GetVFX(World, _muzzleFlashEffects.get_Item(muzzleFlashEffectIndex));
			if (vFX2 != null)
			{
				vFX2.SetManualVisible(state: true);
				vFX2.ReplayVFX(stop: true);
			}
		}
	}

	protected void PlayAddtionMuzzleFlashEffect(uint weaponId)
	{
		CheckAndInitSpawnMuzzleFlashEffects(weaponId);
		int addtionMuzzleFlashEffectIndex = GetAddtionMuzzleFlashEffectIndex(weaponId);
		if (WeaponUtil.GetIsLeftWeaponFire(World, OwnerEntity) == LRWeaponType.LeftWeapon)
		{
			if (_muzzleFlashAdditionEffects != null && _muzzleFlashAdditionEffects.Count > addtionMuzzleFlashEffectIndex)
			{
				IVFX vFX = VFXUtils.GetVFX(World, _muzzleFlashAdditionEffects.get_Item(addtionMuzzleFlashEffectIndex));
				if (vFX != null)
				{
					vFX.SetManualVisible(state: true);
					vFX.ReplayVFX(stop: true);
				}
			}
		}
		else if (_muzzleFlashAdditionEffects_L != null && _muzzleFlashAdditionEffects_L.Count > addtionMuzzleFlashEffectIndex)
		{
			IVFX vFX2 = VFXUtils.GetVFX(World, _muzzleFlashAdditionEffects_L.get_Item(addtionMuzzleFlashEffectIndex));
			if (vFX2 != null)
			{
				vFX2.SetManualVisible(state: true);
				vFX2.ReplayVFX(stop: true);
			}
		}
	}

	protected void CheckAndInitSpawnMuzzleFlashEffects(uint weaponId)
	{
		if (!_muzzleFlashEffectsInitialized)
		{
			InitMuzzleFlashEffectsIndexList(weaponId);
			InitMuzzleFlashEffectsList(_muzzleFlashEffectIndexList, _muzzleFlashEffects, _muzzleFlashAdditionEffectIndexList, _muzzleFlashAdditionEffects, LRWeaponType.RightWeapon);
			if (WeaponTypeUtil.IsDualGun(World, weaponId))
			{
				InitMuzzleFlashEffectsList(_muzzleFlashEffectIndexList_L, _muzzleFlashEffects_L, _muzzleFlashAdditionEffectIndexList_L, _muzzleFlashAdditionEffects_L, LRWeaponType.LeftWeapon);
			}
		}
	}

	protected void InitMuzzleFlashEffectsList(List<int> indexList, List<long> targetList, List<int> addtionIndexList, List<long> addtionTargetList, LRWeaponType lrWeaponType)
	{
		string socket = "WeaponFireMuzzleFlashSocket";
		if (indexList == null)
		{
			return;
		}
		for (int i = 0; i < indexList.Count; i++)
		{
			int num = indexList.get_Item(i);
			if (num == 0)
			{
				continue;
			}
			long effectIndex = 0L;
			SpawnOnlyOneBaseEffect(num, socket, ref effectIndex, lrWeaponType);
			targetList.Add(effectIndex);
			if (effectIndex > 0)
			{
				IVFX vFX = VFXUtils.GetVFX(World, effectIndex);
				if (vFX != null)
				{
					vFX.PauseVFX();
					vFX.SetManualVisible(state: false);
				}
			}
		}
		for (int j = 0; j < addtionIndexList.Count; j++)
		{
			int num2 = addtionIndexList.get_Item(j);
			if (num2 == 0)
			{
				continue;
			}
			long effectIndex2 = 0L;
			SpawnOnlyOneBaseEffect(num2, socket, ref effectIndex2, lrWeaponType);
			addtionTargetList.Add(effectIndex2);
			if (effectIndex2 > 0)
			{
				IVFX vFX2 = VFXUtils.GetVFX(World, effectIndex2);
				if (vFX2 != null)
				{
					vFX2.PauseVFX();
					vFX2.SetManualVisible(state: false);
				}
			}
		}
	}

	public void OnShellDropped(uint entityId, LRWeaponType lrWeaponType)
	{
		if (entityId == WeaponOwnerEntity.ID && IsCameraOwnerEntity())
		{
			PlayShellDropEffect(lrWeaponType);
		}
	}

	public void PlayShellDropEffect(LRWeaponType lrWeaponType)
	{
		uint weaponSkinId = GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		if (!weaponPersistenceConfigData.IsDual && lrWeaponType == LRWeaponType.LeftWeapon)
		{
			lrWeaponType = LRWeaponType.RightWeapon;
		}
		int num = 0;
		string text = null;
		bool flag = IsCameraOwnerEntity();
		switch (lrWeaponType)
		{
		case LRWeaponType.LeftWeapon:
			num = (flag ? weaponPersistenceConfigData.ShellDropAssetL1P : weaponPersistenceConfigData.ShellDropAssetL3P);
			text = (flag ? weaponPersistenceConfigData.ShellDropSocketNameL1P : weaponPersistenceConfigData.ShellDropSocketNameL3P);
			break;
		case LRWeaponType.RightWeapon:
			num = (flag ? weaponPersistenceConfigData.ShellDropAsset1P : weaponPersistenceConfigData.ShellDropAsset3P);
			text = (flag ? weaponPersistenceConfigData.ShellDropSocketName1P : weaponPersistenceConfigData.ShellDropSocketName3P);
			break;
		}
		if (num != 0 && text != null && !(text == ""))
		{
			Transform socketTransform = GetSocketTransform(text, lrWeaponType);
			VFXBaseSpawnParam spawnParam = CreateVfxSpawnParam(num, weaponSkinId, socketTransform.position.ToFloat3(), OwnerEntity.ID, text, socketTransform);
			VFXUtils.SpawnAsyncVFX(World, spawnParam);
		}
	}

	protected void InitMuzzleFlashEffectsIndexList(uint weaponId)
	{
		if (_muzzleFlashEffectsInitialized)
		{
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponId);
		if (weaponPersistenceConfigData != null)
		{
			_muzzleFlashEffectIndexList.Add(weaponPersistenceConfigData.MuzzleFlashAsset);
		}
		if (WeaponTypeUtil.WeaponHasScope(World, weaponId))
		{
			WeaponPersistenceConfigInstantSniperData weaponPersistenceConfigData2 = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData<WeaponPersistenceConfigInstantSniperData>(World, weaponId);
			if (weaponPersistenceConfigData2 != null)
			{
				_muzzleFlashEffectIndexList.Add(weaponPersistenceConfigData2.MuzzleFlashAssetScope);
			}
		}
		if (WeaponTypeUtil.WeaponHasEnergyBuffAddition(World, OwnerEntity) && weaponPersistenceConfigData != null)
		{
			_muzzleFlashAdditionEffectIndexList.Add(weaponPersistenceConfigData.EnergyBuffMuzzleFlashAsset);
		}
		if (WeaponTypeUtil.IsDualGun(World, weaponId) && weaponPersistenceConfigData != null)
		{
			_muzzleFlashEffectIndexList_L.Add(weaponPersistenceConfigData.MuzzleFlashAssetL);
			if (WeaponTypeUtil.WeaponHasEnergyBuffAddition(World, OwnerEntity))
			{
				_muzzleFlashAdditionEffectIndexList_L.Add(weaponPersistenceConfigData.EnergyBuffMuzzleFlashAssetL);
			}
		}
		_muzzleFlashEffectsInitialized = true;
	}

	private void StopMuzzleFlashEffect()
	{
		for (int i = 0; i < _muzzleFlashEffects.Count; i++)
		{
			if (World != null)
			{
				VFXUtils.DeSpawnVFX(World, _muzzleFlashEffects.get_Item(i));
			}
		}
		for (int j = 0; j < _muzzleFlashAdditionEffects.Count; j++)
		{
			if (World != null)
			{
				VFXUtils.DeSpawnVFX(World, _muzzleFlashAdditionEffects.get_Item(j));
			}
		}
		_muzzleFlashEffects.Clear();
		_muzzleFlashAdditionEffects.Clear();
		_muzzleFlashEffectIndexList.Clear();
		_muzzleFlashAdditionEffectIndexList.Clear();
		_muzzleFlashEffectsInitialized = false;
	}

	protected int GetAddtionMuzzleFlashEffectIndex(uint weaponId)
	{
		return 0;
	}

	protected int GetMuzzleFlashEffectIndex(uint weaponId)
	{
		int result = 0;
		if (WeaponTypeUtil.WeaponHasScope(World, weaponId) && WeaponStateUtil.GetWeaponIsInGeneralAdsState(OwnerEntity))
		{
			result = 1;
		}
		return result;
	}

	public void StopPersistEffect()
	{
		StopMuzzleHotSmokeEffect(deSpawn: true);
	}

	public override void GetQualityUpdateFrequency(int distanceLOD, out int updateFrameCount)
	{
		AnimCommonUtil.PlayerGetQualityUpdateFrequency(OwnerEntity.IsAutonomousEntity(World), distanceLOD, out updateFrameCount);
	}

	public override void AnimationUpdate(float deltaTime, bool lowUpdateRateEnabled = false)
	{
		if (WeaponOwnerEntity != null && !WeaponOwnerEntity.HasTag(46))
		{
			ForceResetAnimation();
		}
		else
		{
			AnimationDataSocket.OnAnimationUpdate(deltaTime, lowUpdateRateEnabled);
		}
	}

	public override void ForceResetAnimation()
	{
	}

	public override void SetVisual(bool value)
	{
		cachedVisualState = value;
		WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = FindLogicSocket<WeaponMeshLoaderLogicSocket>();
		if (weaponMeshLoaderLogicSocket != null)
		{
			if (weaponMeshLoaderLogicSocket.LoadComplete)
			{
				SetVisual_Internal(value);
			}
			else
			{
				weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Combine(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(SetVisual_OnLoadComplete));
			}
		}
	}

	private void SetVisual_Internal(bool value)
	{
		CachedTransform.gameObject.SetActive(value);
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			actorLogicSocket.SetVisual(value);
		}
	}

	private void SetVisual_OnLoadComplete(List<MeshLoaderContainer> meshLoaderContainers)
	{
		WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = FindLogicSocket<WeaponMeshLoaderLogicSocket>();
		if (weaponMeshLoaderLogicSocket != null)
		{
			weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Remove(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(SetVisual_OnLoadComplete));
		}
		bool visual_Internal = cachedVisualState;
		SetVisual_Internal(visual_Internal);
	}

	private void InitSocket()
	{
		if (m_WeaponMeshLoaderLogicSocket == null)
		{
			m_WeaponMeshLoaderLogicSocket = FindLogicSocket<WeaponMeshLoaderLogicSocket>();
		}
	}

	public void SetMeshAttachedToSocket(Transform attachTransform, Action<object> callback, int weaponIndex = 0)
	{
		if (WeaponMeshLoaderLogicSocket != null)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			_attachTransform = attachTransform;
			WeaponMeshLoaderLogicSocket.SetMeshAttachedToSocket(weaponIndex, attachTransform, callback, zero, zero2);
		}
	}

	public void ClearSocket()
	{
		_attachTransform = null;
		m_WeaponMeshLoaderLogicSocket = null;
	}

	public Transform GetSocketTransform(string socketName, LRWeaponType lrWeaponType)
	{
		return WeaponMeshLoaderLogicSocket.FindTransformFromWeaponAvatarMesh(socketName, lrWeaponType);
	}

	public void PlayEffects(EffectTag tag, LRWeaponType lrWeaponType)
	{
	}

	public void StopEffects(EffectTag tag, LRWeaponType lrWeaponType)
	{
	}

	public void ActiveWeaponMesh()
	{
	}

	public void InActiveWeaponMesh()
	{
	}

	public Transform GetMuzzleFlashSocketTransform(LRWeaponType lrWeaponType)
	{
		return WeaponMeshLoaderLogicSocket.FindTransformFromWeaponAvatarMesh("WeaponFireMuzzleFlashSocket", lrWeaponType);
	}

	public float3 GetMuzzleFlashSocketPosition(LRWeaponType lrWeaponType)
	{
		Transform muzzleFlashSocketTransform = GetMuzzleFlashSocketTransform(lrWeaponType);
		if (muzzleFlashSocketTransform != null)
		{
			return muzzleFlashSocketTransform.position.ToFloat3();
		}
		return CachedTransform.position.ToFloat3();
	}

	public float3 GetMuzzleFlashSocketUpVector(LRWeaponType lrWeaponType)
	{
		Transform muzzleFlashSocketTransform = GetMuzzleFlashSocketTransform(lrWeaponType);
		if (muzzleFlashSocketTransform != null)
		{
			return muzzleFlashSocketTransform.up.ToFloat3();
		}
		return CachedTransform.up.ToFloat3();
	}

	public float3 GetMuzzleFlashSocketRotation(LRWeaponType lrWeaponType)
	{
		Transform muzzleFlashSocketTransform = GetMuzzleFlashSocketTransform(lrWeaponType);
		if (muzzleFlashSocketTransform != null)
		{
			return muzzleFlashSocketTransform.rotation.eulerAngles.ToFloat3();
		}
		return CachedTransform.rotation.eulerAngles.ToFloat3();
	}
}
