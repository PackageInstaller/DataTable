using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class PlayerAutoFireSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private AutoFireConfigData autoFireConfigData;

	private PlayerAutoFireDataComponent autoFireDataComp;

	private Entity _player;

	private List<uint> _playerEntityIdToIgnore = new List<uint>();

	private uint _currentWeaponId;

	private FireMode _currentFireMode;

	private List<ImpactInfo> m_AssistImpactInfoList = new List<ImpactInfo>();

	public PlayerAutoFireSystem()
		: base((IMatcher)Matcher.AllOfTags(5))
	{
	}

	public void Initialize()
	{
		autoFireConfigData = new AutoFireConfigData
		{
			bEnableAutoFire = true,
			MaxWorkDistance = 100f,
			DelayStartFireTime = 0f,
			DelayEndFireTime = 0f
		};
	}

	public void InitializeAutoFireSettingFromConfig(BaseFireLogicConfigData fireLogicConfigData)
	{
		autoFireConfigData.bEnableAutoFire = fireLogicConfigData.EnableAutoFire;
		autoFireConfigData.MaxWorkDistance = fireLogicConfigData.AutoFireMaxWorkDistance;
		autoFireConfigData.DelayStartFireTime = fireLogicConfigData.AutoFireDelayStartTime;
		autoFireConfigData.DelayEndFireTime = fireLogicConfigData.AutoFireDelayEndTime;
	}

	protected override void Execute(Entity entity)
	{
		World world = GetWorld();
		if (!CameraUtil.PlayerIsCameraOwnerEntity(world, entity.ID) || !autoFireConfigData.bEnableAutoFire || !LevelUtils.CheckInOperPhase(GetWorld(), LevelUtils.GetMatchPhase(GetWorld())))
		{
			return;
		}
		Entity entity2 = GetWorld().GetEntity(entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId);
		uint currentWeaponEntityId = entity2.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		Entity entity3 = world.GetEntity(currentWeaponEntityId);
		if (entity3 == null)
		{
			return;
		}
		uint weaponId = entity3.GetComponent<WeaponTagComponent, Game>().WeaponId;
		_currentFireMode = entity3.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
		if (weaponId != _currentWeaponId)
		{
			_currentWeaponId = weaponId;
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, _currentWeaponId, _currentFireMode);
			InitializeAutoFireSettingFromConfig(weaponFireLogicValue);
		}
		autoFireDataComp = entity2.GetComponent<PlayerAutoFireDataComponent>();
		if (autoFireDataComp == null)
		{
			return;
		}
		if (_player != entity2)
		{
			_player = entity2;
			if (!_playerEntityIdToIgnore.Contains(_player.ID))
			{
				_playerEntityIdToIgnore.Clear();
				_playerEntityIdToIgnore.Add(_player.ID);
			}
		}
		EAutoFireType autoFireTypeFinal = world.GetSingletonComponent<AimHelperDataComponent>().GetAutoFireTypeFinal();
		if (autoFireTypeFinal == EAutoFireType.Disable || _player == null || autoFireDataComp == null)
		{
			AutoFireEndImmediately(autoFireDataComp);
		}
		else if (autoFireTypeFinal == EAutoFireType.Enable)
		{
			AutoFireRayCheck(autoFireDataComp, DeltaTime);
			TickDelayTime(autoFireDataComp, DeltaTime);
			SetIsAutoFiring(autoFireDataComp, autoFireConfigData);
		}
		ResetInputData(autoFireDataComp);
		DealAutoFireInputLogic(autoFireDataComp);
	}

	private void AutoFireRayCheck(PlayerAutoFireDataComponent autoFireDataComponent, float deltaTime)
	{
		World world = GetWorld();
		float3 direction = math.rotate(CameraUtil.GetWorldCameraRotationQuat(world), float3.forward);
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(world);
		float maxWorkDistance = autoFireConfigData.MaxWorkDistance;
		int result = PhysicsLayerDefine.GetAutoFireCheckFlag();
		ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(world, _player);
		PhysicsLayerDefine.AddObstacleItemTraceFlagByTeam(ref result, teamGroupId);
		bool flag = false;
		world.GetService<IPhysicsService>(EServiceType.PhysicsService).MultiLineCheck(world, worldCameraPosition, direction, maxWorkDistance, result, ref m_AssistImpactInfoList);
		for (int i = 0; i < m_AssistImpactInfoList.Count; i++)
		{
			ImpactInfo impactInfo = m_AssistImpactInfoList[i];
			if (impactInfo.ActorLayer == LayerType.kTypeStaticActor)
			{
				break;
			}
			if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem)
			{
				if (impactInfo.ObstacleOcclusionType != EObstacleItemOcclusionType.Transparent)
				{
					break;
				}
			}
			else
			{
				if (!LayerIsPotentialTarget(impactInfo) || impactInfo.HitRoleEntityId == 0)
				{
					continue;
				}
				Entity entity = world.GetEntity(impactInfo.HitRoleEntityId);
				if (entity != null && PawnUtil.IsAlive(entity))
				{
					if (TeamUtils.IsHostile(world, _player.ID, entity.ID))
					{
						AutoFireStart(autoFireDataComponent);
						flag = true;
						break;
					}
					if (entity.HasTag(1018))
					{
						break;
					}
				}
			}
		}
		if (!flag)
		{
			AutoFireEnd(autoFireDataComponent);
		}
	}

	private bool LayerIsPotentialTarget(ImpactInfo impactInfo)
	{
		if (impactInfo.ActorLayer != LayerType.kTypeAutoFire && impactInfo.ActorLayer != LayerType.kTypeMonster)
		{
			return impactInfo.ActorLayer == LayerType.kTypePawn;
		}
		return true;
	}

	public void AutoFireStart(PlayerAutoFireDataComponent autoFireDataComponent)
	{
		if (autoFireDataComponent != null)
		{
			SetFoundTarget(autoFireDataComponent, value: true);
		}
	}

	public void AutoFireEnd(PlayerAutoFireDataComponent autoFireDataComponent)
	{
		if (autoFireDataComponent != null)
		{
			SetFoundTarget(autoFireDataComponent, value: false);
		}
	}

	public void AutoFireEndImmediately(PlayerAutoFireDataComponent autoFireDataComponent)
	{
		if (autoFireDataComponent != null)
		{
			SetFoundTarget(autoFireDataComponent, value: false);
			SetAutoFiring(autoFireDataComponent, value: false);
			autoFireDataComponent.bDelayEndTimeChecking = false;
			autoFireDataComponent.CurrentDelayEndTime = 0f;
		}
	}

	public void TickDelayTime(PlayerAutoFireDataComponent autoFireDataComponent, float deltaTime)
	{
		if (autoFireDataComponent != null)
		{
			if (autoFireDataComponent.bDelayFireTimeChecking)
			{
				autoFireDataComponent.CurrentDelayFireTime += deltaTime;
			}
			if (autoFireDataComponent.bDelayEndTimeChecking)
			{
				autoFireDataComponent.CurrentDelayEndTime += deltaTime;
			}
		}
	}

	public void SetIsAutoFiring(PlayerAutoFireDataComponent autoFireDataComponent, AutoFireConfigData inAutoFireConfigData)
	{
		if (autoFireDataComponent != null)
		{
			float num = 0f;
			float num2 = 0f;
			if (inAutoFireConfigData != null)
			{
				num = inAutoFireConfigData.DelayStartFireTime;
				num2 = inAutoFireConfigData.DelayEndFireTime;
			}
			if (autoFireDataComponent.bDelayFireTimeChecking && autoFireDataComponent.CurrentDelayFireTime >= num)
			{
				SetAutoFiring(autoFireDataComponent, value: true);
				autoFireDataComponent.FireTimeCheckingCompleted = true;
			}
			if (autoFireDataComponent.bDelayEndTimeChecking && autoFireDataComponent.CurrentDelayEndTime >= num2)
			{
				SetAutoFiring(autoFireDataComponent, value: false);
				autoFireDataComponent.bDelayFireTimeChecking = false;
				autoFireDataComponent.bDelayEndTimeChecking = false;
				autoFireDataComponent.FireTimeCheckingCompleted = false;
				autoFireDataComponent.CurrentDelayFireTime = 0f;
				autoFireDataComponent.CurrentDelayEndTime = 0f;
			}
			if (autoFireDataComponent.FireTimeCheckingCompleted)
			{
				SetAutoFiring(autoFireDataComponent, value: true);
			}
		}
	}

	private void SetFoundTarget(PlayerAutoFireDataComponent autoFireDataComponent, bool value)
	{
		if (value)
		{
			autoFireDataComponent.bDelayFireTimeChecking = true;
		}
		else
		{
			autoFireDataComponent.bDelayEndTimeChecking = true;
		}
		autoFireDataComponent.bFoundTarget = value;
	}

	private void SetAutoFiring(PlayerAutoFireDataComponent autoFireDataComponent, bool value)
	{
		if (autoFireDataComponent.bAutoFiring && !value)
		{
			autoFireDataComponent.bAutoFiringStopped = true;
		}
		if (autoFireDataComponent.bAutoFiring != value)
		{
			autoFireDataComponent.bAutoFiring = value;
		}
	}

	private void ResetInputData(PlayerAutoFireDataComponent autoFireDataComponent)
	{
		autoFireDataComponent.isFiring = false;
		autoFireDataComponent.isStartFire = false;
		autoFireDataComponent.isStopFire = false;
	}

	public void DealAutoFireInputLogic(PlayerAutoFireDataComponent autoFireDataComponent)
	{
		if (autoFireDataComponent == null)
		{
			return;
		}
		if (autoFireDataComponent.bAutoFiring)
		{
			autoFireDataComponent.isStartFire = true;
			autoFireDataComponent.isFiring = true;
			autoFireDataComponent.isStopFire = false;
			return;
		}
		autoFireDataComponent.isStartFire = false;
		autoFireDataComponent.isFiring = false;
		if (autoFireDataComponent.bAutoFiringStopped)
		{
			autoFireDataComponent.isStopFire = true;
			autoFireDataComponent.bAutoFiringStopped = false;
		}
	}
}
