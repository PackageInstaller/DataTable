using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ClientPlayerAimHelperSystem : PlayerAimHelperSystem
{
	public readonly Vector2 DefaultScreenSize = new Vector2(1920f, 1080f);

	private List<uint> _ignoreEntityIds = new List<uint>(2);

	private uint _currentWeaponId;

	private Entity[] _entities = new Entity[50];

	private float3 _CameraWorldPos = float3.zero;

	private float3 _Cam2RoleWorldPos = float3.zero;

	private float3 _CameraWorldDir = float3.zero;

	private IMatcher finalTargetMatcher;

	private Dictionary<uint, float3> smartAimCenterCache = new Dictionary<uint, float3>(32);

	private Entity _LocalPlayerEntity;

	private IMatcher _localRoleMatcher = Matcher.AllOfTags(1002, 46);

	private bool InitSystem;

	protected uint DebugFrame;

	protected uint DebugFrameInterval = 150u;

	private bool cacheCheckForbiddengFiring;

	private const string AimHelperRootName = "AimCenter";

	private const string AimHelperPointAName = "AutoAimA";

	private const string AimHelperPointBName = "AutoAimB";

	private const string AimHelperPointCName = "AutoAimC";

	private const string AimHelperPointDName = "AutoAimD";

	private const string AimHelperPointEName = "AutoAimE";

	private const string AimHelperPointFName = "AutoAimF";

	private const string AimHelperPointGName = "AutoAimG";

	private const string AimHelperPointHName = "AutoAimH";

	private Comparison<(uint entityId, float value)> _valueComparison;

	private Comparison<(uint entityId, float value)> _prioritizePlayerAndValueComparison;

	private Comparison<(uint entityId, float value)> _comparison;

	private AimHelperSettting _AimHelperSettting;

	private EAimRangeUI _uiType;

	private float2 HalfScreen = float2.zero;

	public override bool ExecuteInOBMode => false;

	protected override uint ExecuteFrameInterval => 5u;

	protected override bool ExecuteWhenDisconnected()
	{
		return false;
	}

	protected void ExecuteDebug(string msg)
	{
		World world = GetWorld();
		if (world != null)
		{
			_ = world.CommandFrame;
			_ = DebugFrame;
		}
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (!InitSystem)
		{
			Entity[] entities = world.GetContexts().Get<Game>().GetEntities(_localRoleMatcher);
			if (entities == null || entities.Length == 0)
			{
				return;
			}
			Init();
			InitSystem = true;
		}
		AimHelperDataComponent singletonComponent = CachedWorld.GetSingletonComponent<AimHelperDataComponent>();
		ClearAimHelperLists(singletonComponent);
		if (GetMainCamera() == null)
		{
			return;
		}
		bool autoAimActiveFinal = singletonComponent.GetAutoAimActiveFinal();
		bool smartAimActiveFinal = singletonComponent.GetSmartAimActiveFinal();
		if ((autoAimActiveFinal || smartAimActiveFinal) && InitializeLocalPlayerEntity(world))
		{
			UpdateAllTargetEntityList(DeltaTime * (float)ExecuteFrameInterval, singletonComponent, autoAimActiveFinal, smartAimActiveFinal);
			if (world.CommandFrame >= DebugFrame)
			{
				DebugFrame = world.CommandFrame + DebugFrameInterval;
			}
		}
	}

	private bool InitializeLocalPlayerEntity(World world)
	{
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		_LocalPlayerEntity = world.GetEntity(localRoleEntityId);
		if (_LocalPlayerEntity == null)
		{
			return false;
		}
		_AimHelperSettting.CheckWeaponInfo(world, _LocalPlayerEntity, ref _currentWeaponId);
		uint currentWeaponEntityId = _LocalPlayerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		Entity entity = world.GetEntity(currentWeaponEntityId);
		if (entity != null)
		{
			cacheCheckForbiddengFiring = CheckDealForbiddenFiring(world, entity);
		}
		return true;
	}

	private void UpdateCameraInfo()
	{
		Transform transform = MainCamera.transform;
		_CameraWorldPos = transform.position.ToFloat3();
		_CameraWorldDir = math.normalizesafe(transform.forward.ToFloat3());
		if (_LocalPlayerEntity != null)
		{
			float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(GetWorld(), _LocalPlayerEntity);
			pawnAvatarPosition.y += PawnUtil.GetPlayerStandHeight(GetWorld(), _LocalPlayerEntity);
			_Cam2RoleWorldPos = PawnUtil.CalculateLocalRoleCamHitPoint(_CameraWorldPos, _CameraWorldDir, pawnAvatarPosition);
		}
	}

	public static float3 CalculateHitPoint(float3 startPos, float3 dir, float3 targetPos)
	{
		float3 x = targetPos - startPos;
		float num = math.dot(dir, dir);
		if (num < 1E-06f)
		{
			return startPos;
		}
		float num2 = math.dot(x, dir) / num;
		return startPos + dir * num2;
	}

	private void ClearAimHelperLists(AimHelperDataComponent aimHelperDataComp)
	{
		aimHelperDataComp.TargetEntityList.Clear();
		aimHelperDataComp.TargetEntityImportantList.Clear();
		aimHelperDataComp.AimingtargetEntityIdSet.Clear();
	}

	private void TryFixUIType(bool autoAim, bool smartAim)
	{
		if (autoAim)
		{
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6 && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AutoAimPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("AutoAimPanelController");
			}
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("AutoAimPanelController");
		}
		if (smartAim)
		{
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6 && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SmartAimPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SmartAimPanelController");
			}
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SmartAimPanelController");
		}
	}

	private void UpdateAllTargetEntityList(float deltaTime, AimHelperDataComponent aimHelperDataComp, bool autoAim, bool smartAim)
	{
		_uiType = GetCurrentUiType();
		if (!UiTypeIsValid(_uiType))
		{
			TryFixUIType(autoAim, smartAim);
			_uiType = GetCurrentUiType();
			if (!UiTypeIsValid(_uiType))
			{
				return;
			}
		}
		UpdateCameraInfo();
		finalTargetMatcher = TargetMatcher;
		_entities = CachedWorld.GetContexts().Get<Game>().GetEntities(finalTargetMatcher);
		if (smartAim)
		{
			SmartAimLogic(deltaTime, aimHelperDataComp);
		}
		else if (autoAim)
		{
			AutoAimLogic(deltaTime, aimHelperDataComp);
		}
	}

	private void AutoAimLogic(float deltaTime, AimHelperDataComponent aimHelperDataComp)
	{
		SetAutoAimRange(deltaTime);
		float aimHelperDistance = aimHelperDataComp.GetAimHelperDistance();
		aimHelperDistance *= aimHelperDistance;
		for (int i = 0; i < _entities.Length; i++)
		{
			Entity entity = _entities[i];
			if (!Filter_0_HasAttackAbleTag(entity))
			{
				TryClearFiringLockTarget(aimHelperDataComp, entity);
			}
			else
			{
				if (IsCommonIgnoreTarget(entity))
				{
					continue;
				}
				if (!Filter_0_Alive(entity))
				{
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				if (!Filter_2nd_Distance(logicPosition, _Cam2RoleWorldPos, aimHelperDistance))
				{
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				if (!Filter_1st_Front(_Cam2RoleWorldPos, _CameraWorldDir, logicPosition))
				{
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				if (!Filter_0_IsHostile(_LocalPlayerEntity, entity))
				{
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				if (!Filter_0_RoleTurretVisible(_LocalPlayerEntity, entity))
				{
					AutoAimTargetCoverdLogic(aimHelperDataComp, entity);
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				float3 float5 = AutoAimGetCenter(entity);
				if (!Filter_3rd_InRange2D(_uiType, float5.ToVector3()))
				{
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				if (!Filter_4th_Raycast(_LocalPlayerEntity, entity, float5, _Cam2RoleWorldPos))
				{
					AutoAimTargetCoverdLogic(aimHelperDataComp, entity);
					TryClearFiringLockTarget(aimHelperDataComp, entity);
					continue;
				}
				if (entity.ID == aimHelperDataComp.CoveredTarget && aimHelperDataComp.CoveredDelayTime > 0f)
				{
					aimHelperDataComp.CoveredTarget = 0u;
					aimHelperDataComp.CoveredDelayTime = 0f;
				}
				aimHelperDataComp.TargetEntityList.Add((entity.ID, 0f));
			}
		}
		AutoAimSortTargetEntityList(ref aimHelperDataComp.TargetEntityList, aimHelperDataComp);
		AutoAimSortTargetEntityList(ref aimHelperDataComp.TargetEntityImportantList, aimHelperDataComp);
	}

	private void AutoAimTargetCoverdLogic(AimHelperDataComponent aimHelperDataComp, Entity entity)
	{
		if (aimHelperDataComp.smartAimFireLockTargetEntityId != 0 && entity.ID == aimHelperDataComp.smartAimFireLockTargetEntityId && aimHelperDataComp.CoveredDelayTime <= 0f && aimHelperDataComp.CoveredTarget == 0)
		{
			aimHelperDataComp.CoveredTarget = entity.ID;
			aimHelperDataComp.CoveredDelayTime = _AimHelperSettting.AutoAimConfig.RotatePauseOnHide;
		}
	}

	private void DoAimHelper(float deltaTime, AimHelperDataComponent aimHelperDataComp)
	{
		if (_LocalPlayerEntity == null)
		{
			return;
		}
		if (!IsFiring())
		{
			ClearFiringTargetInfo(aimHelperDataComp);
			return;
		}
		if (aimHelperDataComp.CoveredTarget != 0 && aimHelperDataComp.CoveredDelayTime > 0f)
		{
			aimHelperDataComp.CoveredDelayTime -= deltaTime;
			aimHelperDataComp.AutoAimForbiddenFiring = false;
			if (aimHelperDataComp.CoveredDelayTime <= 0f)
			{
				aimHelperDataComp.CoveredTarget = 0u;
				aimHelperDataComp.CoveredDelayTime = 0f;
			}
		}
		Entity entity = GetWorld()?.GetEntity(aimHelperDataComp.CoveredTarget);
		if (aimHelperDataComp.CoveredTarget == 0)
		{
			entity = CacLockTarget(aimHelperDataComp, SmartAim: false);
			if (entity != null)
			{
				aimHelperDataComp.MostImportantTarget = entity.ID;
			}
			_LocalPlayerEntity.GetComponent<PlayerAimAssistDataComponent, Game>().CurrentFrameExtraRotation = Quaternion.identity;
		}
		UpdateAutoAimRangeAndTargetingState(deltaTime, entity, aimHelperDataComp);
	}

	private bool CheckDealForbiddenFiring(World world, Entity weaponEntity)
	{
		return !WeaponFireTypeUtil.IsChargingWeapon(world, weaponEntity);
	}

	private void UpdateAutoAimRangeAndTargetingState(float deltaTime, Entity lockTarget, AimHelperDataComponent aimHelperDataComp)
	{
		bool flag = IsFiring();
		if (flag && aimHelperDataComp.smartAimFireLockTargetEntityId != 0)
		{
			aimHelperDataComp.AutoAimSaveTime = _AimHelperSettting.AutoAimConfig.LockSliderClearTime;
		}
		if (cacheCheckForbiddengFiring)
		{
			if (!flag && aimHelperDataComp.TargetEntityList.Count > 0 && !aimHelperDataComp.AutoAimLockingState && !aimHelperDataComp.smartAimWaitingLockFireTarget)
			{
				if (!aimHelperDataComp.AutoAimForbiddenFiring)
				{
					if (_AimHelperSettting.AutoAimConfig.FireForbiddenlimit > 0f)
					{
						aimHelperDataComp.AutoAimForbiddenFrame = GetWorld().CommandFrame + (uint)(_AimHelperSettting.AutoAimConfig.FireForbiddenlimit / GetWorld().ConstantCommandFrameInterval);
					}
					else
					{
						aimHelperDataComp.AutoAimForbiddenFrame = 0u;
					}
				}
				aimHelperDataComp.AutoAimForbiddenFiring = true;
			}
			else if (aimHelperDataComp.TargetEntityList.Count == 0 || aimHelperDataComp.MostImportantTarget == 0)
			{
				aimHelperDataComp.AutoAimForbiddenFiring = false;
			}
		}
		if (flag || aimHelperDataComp.AutoAimSaveTime > 0f || aimHelperDataComp.smartAimWaitingLockFireTarget)
		{
			AutoAimTryInitFiringTargetWithFiringInput(aimHelperDataComp, aimHelperDataComp.MostImportantTarget);
			AutoAimTickCalcDeltaRotationByConfig(_AimHelperSettting.SmartAimConfig.smartAimRotateConfig, _LocalPlayerEntity, lockTarget, aimHelperDataComp, flag);
			aimHelperDataComp.AutoAimSaveTime -= deltaTime;
		}
		else
		{
			ClearFiringTargetInfo(aimHelperDataComp);
		}
	}

	private void SetAutoAimRange(float deltaTime)
	{
		if (AimHelperSettting.AimRangeUIInfos != null && !(_AimHelperSettting.AutoAimConfig == null))
		{
			UIRangeInfo uIRangeInfo = AimHelperSettting.AimRangeUIInfos.get_Item(EAimRangeUI.AutoAim);
			bool flag = ((XSingleton<HudDataManager>.Instance?.GetCurrentWeaponEntity())?.GetComponent<WeaponFireStateComponent, Game>())?.m_IsAiming ?? false;
			uIRangeInfo.Size = (flag ? _AimHelperSettting.AutoAimConfig.SecondAutoAim : _AimHelperSettting.AutoAimConfig.NormalAutoAim);
			float num = (float)Screen.width / DefaultScreenSize.x;
			float num2 = (float)Screen.height / DefaultScreenSize.y;
			uIRangeInfo.Size.x *= num;
			uIRangeInfo.Size.y *= num2;
			uIRangeInfo.Position = HalfScreen.ToVector2();
		}
	}

	private void AutoAimGetNextFiringTarget(AimHelperDataComponent dataComponent)
	{
		Entity entity = CacLockTarget(dataComponent, SmartAim: false);
		if (entity != null)
		{
			dataComponent.smartAimFireLockTargetEntityId = entity.ID;
			dataComponent.MostImportantTarget = entity.ID;
			dataComponent.smartAimWaitingLockFireTarget = true;
			SetupNewAutoAimTargetParameters(dataComponent);
		}
	}

	private void AcquireNewAutoAimTargetForFiring(AimHelperDataComponent dataComponent, float2 rotateForward)
	{
		if (dataComponent.smartAimWaitingLockFireTarget)
		{
			return;
		}
		uint num = 0u;
		float num2 = float.PositiveInfinity;
		foreach (var targetEntity in dataComponent.TargetEntityList)
		{
			if (targetEntity.Item1 != dataComponent.smartAimFireLockTargetEntityId)
			{
				float num3 = AutoAimGetPosX(targetEntity.Item1);
				if (num3 * rotateForward.x > 0f && math.abs(num3) < num2)
				{
					num2 = math.abs(num3);
					(num, _) = targetEntity;
				}
			}
		}
		bool flag = false;
		if (GetWorld().GetService<IInputService>(EServiceType.Input) != null)
		{
			flag = IsUseSubFire();
		}
		if (flag)
		{
			uint hitMonsterPriorty = GetHitMonsterPriorty(num);
			uint hitMonsterPriorty2 = GetHitMonsterPriorty(dataComponent.smartAimFireLockTargetEntityId);
			if (hitMonsterPriorty < hitMonsterPriorty2)
			{
				num = 0u;
			}
		}
		else if (!dataComponent.AutoAimNonPlayer_Internal)
		{
			Entity entity = GetWorld().GetEntity(num);
			if (entity != null && !entity.HasTag(1001))
			{
				num = 0u;
			}
		}
		if (num != 0)
		{
			dataComponent.smartAimFireLockTargetEntityId = num;
			dataComponent.MostImportantTarget = num;
			dataComponent.smartAimWaitingLockFireTarget = true;
			SetupNewAutoAimTargetParameters(dataComponent);
		}
	}

	private float CalculateDistanceToScreenCenter(Vector3 worldPosition)
	{
		return Vector2.Distance(WorldToScreenPoint(worldPosition), HalfScreen.ToVector2());
	}

	private void AutoAimTryInitFiringTargetWithFiringInput(AimHelperDataComponent dataComponent, uint curTarget)
	{
		if (dataComponent.CoveredTarget == 0 && dataComponent.smartAimFireLockTargetEntityId == 0 && curTarget != 0 && dataComponent.smartAimFireLockTargetEntityId != curTarget)
		{
			dataComponent.smartAimFireLockTargetEntityId = curTarget;
			dataComponent.MostImportantTarget = curTarget;
			SetupNewAutoAimTargetParameters(dataComponent);
		}
	}

	private void SetupNewAutoAimTargetParameters(AimHelperDataComponent dataComponent)
	{
		dataComponent.AutoAimSaveTime = _AimHelperSettting.AutoAimConfig.LockSliderClearTime;
		dataComponent.AutoAimEscapeLength = float2.zero;
		dataComponent.AutoAimLockingState = false;
		dataComponent.AutoAimPosOffset = 0f;
		if (dataComponent.CoveredTarget != 0)
		{
			dataComponent.CoveredTarget = 0u;
		}
		dataComponent.CoveredDelayTime = 0f;
		if (cacheCheckForbiddengFiring)
		{
			if (!dataComponent.AutoAimForbiddenFiring)
			{
				if (_AimHelperSettting.AutoAimConfig.FireForbiddenlimit > 0f)
				{
					dataComponent.AutoAimForbiddenFrame = GetWorld().CommandFrame + (uint)(_AimHelperSettting.AutoAimConfig.FireForbiddenlimit / GetWorld().ConstantCommandFrameInterval);
				}
				else
				{
					dataComponent.AutoAimForbiddenFrame = 0u;
				}
			}
			dataComponent.AutoAimForbiddenFiring = true;
		}
		if (dataComponent.MostImportantTarget == 0)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(dataComponent.MostImportantTarget);
		if (entity != null)
		{
			if (entity.HasTag(1001))
			{
				SetCurrentAimPlayerPos(dataComponent);
			}
			else
			{
				SetCurrentAimMonsterPos(dataComponent);
			}
		}
	}

	private void SetCurrentAimMonsterPos(AimHelperDataComponent dataComponent)
	{
		if (dataComponent.MostImportantTarget != 0)
		{
			Entity entity = GetWorld().GetEntity(dataComponent.MostImportantTarget);
			if (entity != null)
			{
				bool success = false;
				bool success2 = false;
				bool success3 = false;
				bool success4 = false;
				bool success5 = false;
				bool success6 = false;
				bool success7 = false;
				bool success8 = false;
				bool success9 = false;
				Vector3 worldPoint = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointA, ref success, debugError: false).ToVector3();
				Vector3 worldPoint2 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointB, ref success2, debugError: false).ToVector3();
				Vector3 worldPoint3 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointC, ref success3, debugError: false).ToVector3();
				Vector3 worldPoint4 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointD, ref success4, debugError: false).ToVector3();
				Vector3 worldPoint5 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointE, ref success5, debugError: false).ToVector3();
				Vector3 worldPoint6 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointF, ref success6, debugError: false).ToVector3();
				Vector3 worldPoint7 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointG, ref success7, debugError: false).ToVector3();
				Vector3 worldPoint8 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointH, ref success8, debugError: false).ToVector3();
				Vector3 worldPoint9 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.DefaultCenter, ref success9).ToVector3();
				EAutoAimPoint autoAimPoint = EAutoAimPoint.DefaultCenter;
				float Nearstdistance = float.PositiveInfinity;
				CaculateAutoAimScreenDistance(success, worldPoint, EAutoAimPoint.PointA, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success2, worldPoint2, EAutoAimPoint.PointB, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success3, worldPoint3, EAutoAimPoint.PointC, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success4, worldPoint4, EAutoAimPoint.PointD, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success5, worldPoint5, EAutoAimPoint.PointE, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success6, worldPoint6, EAutoAimPoint.PointF, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success7, worldPoint7, EAutoAimPoint.PointG, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success8, worldPoint8, EAutoAimPoint.PointH, ref autoAimPoint, ref Nearstdistance);
				CaculateAutoAimScreenDistance(success9, worldPoint9, EAutoAimPoint.DefaultCenter, ref autoAimPoint, ref Nearstdistance);
				dataComponent.AutoAimingPoint = autoAimPoint;
				RegisterLockPoint(entity, autoAimPoint, autoAimPoint, dataComponent);
			}
		}
	}

	private void SetCurrentAimPlayerPos(AimHelperDataComponent dataComponent)
	{
		if (dataComponent.MostImportantTarget == 0)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(dataComponent.MostImportantTarget);
		if (entity == null)
		{
			return;
		}
		bool success = false;
		bool success2 = false;
		bool success3 = false;
		bool success4 = false;
		bool success5 = false;
		Vector3 vector = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointA, ref success).ToVector3();
		Vector3 vector2 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointB, ref success2).ToVector3();
		Vector3 vector3 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointC, ref success3).ToVector3();
		Vector3 vector4 = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.PointD, ref success4).ToVector3();
		Vector3 centerworldPos = AimHelperSystemUtil.ClientGetAimHelperPoint(entity, EAutoAimPoint.DefaultCenter, ref success5).ToVector3();
		if (!(success & success2 & success3 & success4 & success5))
		{
			return;
		}
		if (!Filter_4th_Raycast(_LocalPlayerEntity, entity, vector3.ToFloat3(), _Cam2RoleWorldPos))
		{
			bool flag = !Filter_4th_Raycast(_LocalPlayerEntity, entity, vector.ToFloat3(), _Cam2RoleWorldPos);
			if (!Filter_4th_Raycast(_LocalPlayerEntity, entity, vector2.ToFloat3(), _Cam2RoleWorldPos) & flag)
			{
				Vector3 screenPoint = WorldToScreenPoint(vector3);
				Vector3 screenPoint2 = WorldToScreenPoint(vector4);
				if (ForwardAbovePoint(screenPoint))
				{
					dataComponent.AutoAimingPoint = EAutoAimPoint.PointC;
					RegisterLockPoint(entity, EAutoAimPoint.PointC, EAutoAimPoint.PointD, dataComponent);
				}
				else if (ForwardBetweenPoints(screenPoint, screenPoint2))
				{
					CalcAutoAimPointOffset(entity, dataComponent, EAutoAimPoint.PointC, EAutoAimPoint.PointD, vector3, vector4, screenPoint, screenPoint2, centerworldPos);
				}
				else
				{
					dataComponent.AutoAimingPoint = EAutoAimPoint.PointD;
					RegisterLockPoint(entity, EAutoAimPoint.PointD, EAutoAimPoint.PointC, dataComponent);
				}
				return;
			}
			if (flag)
			{
				Vector3 screenPoint3 = WorldToScreenPoint(vector);
				Vector3 screenPoint4 = WorldToScreenPoint(vector2);
				if (ForwardAbovePoint(screenPoint3))
				{
					dataComponent.AutoAimingPoint = EAutoAimPoint.PointB;
					RegisterLockPoint(entity, EAutoAimPoint.PointB, EAutoAimPoint.PointA, dataComponent);
				}
				else if (ForwardBetweenPoints(screenPoint3, screenPoint4))
				{
					CalcAutoAimPointOffset(entity, dataComponent, EAutoAimPoint.PointA, EAutoAimPoint.PointB, vector, vector2, screenPoint3, screenPoint4, centerworldPos);
				}
				else
				{
					dataComponent.AutoAimingPoint = EAutoAimPoint.PointB;
					RegisterLockPoint(entity, EAutoAimPoint.PointA, EAutoAimPoint.PointB, dataComponent);
				}
				return;
			}
			Vector3 screenPoint5 = WorldToScreenPoint(vector);
			Vector3 vector5 = WorldToScreenPoint(vector2);
			Vector3 screenPoint6 = WorldToScreenPoint(vector3);
			if (ForwardAbovePoint(screenPoint5))
			{
				dataComponent.AutoAimingPoint = EAutoAimPoint.PointC;
				RegisterLockPoint(entity, EAutoAimPoint.PointC, EAutoAimPoint.PointB, dataComponent);
			}
			else if (ForwardBetweenPoints(screenPoint5, vector5))
			{
				CalcAutoAimPointOffset(entity, dataComponent, EAutoAimPoint.PointA, EAutoAimPoint.PointB, vector, vector2, screenPoint5, vector5, centerworldPos);
			}
			else if (ForwardBetweenPoints(vector5, screenPoint6))
			{
				CalcAutoAimPointOffset(entity, dataComponent, EAutoAimPoint.PointB, EAutoAimPoint.PointC, vector2, vector3, vector5, screenPoint6, centerworldPos);
			}
			else
			{
				dataComponent.AutoAimingPoint = EAutoAimPoint.PointC;
				RegisterLockPoint(entity, EAutoAimPoint.PointC, EAutoAimPoint.PointB, dataComponent);
			}
			return;
		}
		bool flag2 = !Filter_4th_Raycast(_LocalPlayerEntity, entity, vector2.ToFloat3(), _Cam2RoleWorldPos);
		if (!Filter_4th_Raycast(_LocalPlayerEntity, entity, vector2.ToFloat3(), _Cam2RoleWorldPos) & flag2)
		{
			dataComponent.AutoAimingPoint = EAutoAimPoint.PointC;
			RegisterLockPoint(entity, EAutoAimPoint.PointC, EAutoAimPoint.PointD, dataComponent);
			return;
		}
		Vector3 screenPoint7 = WorldToScreenPoint(vector);
		Vector3 screenPoint8 = WorldToScreenPoint(vector2);
		if (ForwardAbovePoint(screenPoint7))
		{
			dataComponent.AutoAimingPoint = EAutoAimPoint.PointC;
			RegisterLockPoint(entity, EAutoAimPoint.PointC, EAutoAimPoint.PointB, dataComponent);
		}
		else if (ForwardBetweenPoints(screenPoint7, screenPoint8))
		{
			CalcAutoAimPointOffset(entity, dataComponent, EAutoAimPoint.PointA, EAutoAimPoint.PointB, vector, vector2, screenPoint7, screenPoint8, centerworldPos);
		}
		else
		{
			dataComponent.AutoAimingPoint = EAutoAimPoint.PointC;
			RegisterLockPoint(entity, EAutoAimPoint.PointC, EAutoAimPoint.PointB, dataComponent);
		}
	}

	private void RegisterLockPoint(Entity entity, EAutoAimPoint aimPoint, EAutoAimPoint aimPointB, AimHelperDataComponent aimHelperDataComponent)
	{
		if (((entity != null) ? entity.GetEntityActor<IEntityActor>() : null) is ISocketActor socketActor)
		{
			string socketName = EAutoAimPoint2String(aimPoint);
			string socketNameB = EAutoAimPoint2String(aimPointB);
			socketActor.RegisterLockSocket(socketName, socketNameB);
			aimHelperDataComponent.AutoAimPosOffset = 0f;
			AutoAimLockTransformComponent singletonComponent = GetWorld().GetSingletonComponent<AutoAimLockTransformComponent>();
			singletonComponent.PointAType = aimPoint;
			singletonComponent.PointBType = aimPointB;
			singletonComponent.CurrentLockTargetID = entity.ID;
		}
	}

	private string EAutoAimPoint2String(EAutoAimPoint autoAimPoint)
	{
		return autoAimPoint switch
		{
			EAutoAimPoint.DefaultCenter => "AimCenter", 
			EAutoAimPoint.PointA => "AutoAimA", 
			EAutoAimPoint.PointB => "AutoAimB", 
			EAutoAimPoint.PointC => "AutoAimC", 
			EAutoAimPoint.PointD => "AutoAimD", 
			EAutoAimPoint.PointE => "AutoAimE", 
			EAutoAimPoint.PointF => "AutoAimF", 
			EAutoAimPoint.PointG => "AutoAimG", 
			EAutoAimPoint.PointH => "AutoAimH", 
			_ => "AimCenter", 
		};
	}

	private void ClearFiringTargetInfo(AimHelperDataComponent dataComponent)
	{
		_ = dataComponent.smartAimFireLockTargetEntityId;
		dataComponent.smartAimFireLockTargetEntityId = 0u;
		dataComponent.smartAimWaitingLockFireTarget = false;
		dataComponent.smartAimFireRotateForbiddenTime = 0f;
		dataComponent.AutoAimLockingState = false;
		dataComponent.AutoAimPosOffset = 0f;
		dataComponent.AutoAimingPoint = EAutoAimPoint.DefaultCenter;
		GetWorld().GetSingletonComponent<AutoAimLockTransformComponent>().OnReset();
	}

	private void SetFiringRotateArriveNewTarget(AimHelperDataComponent dataComponent)
	{
		if (dataComponent.smartAimFireLockTargetEntityId != 0 && dataComponent.smartAimWaitingLockFireTarget)
		{
			dataComponent.smartAimWaitingLockFireTarget = false;
		}
	}

	private void AutoAimLockOffset(AimHelperDataComponent aimHelperDataComp, float InputRotateY)
	{
		if (aimHelperDataComp.MostImportantTarget == 0)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(aimHelperDataComp.MostImportantTarget);
		if (entity != null)
		{
			if (entity.HasTag(1001))
			{
				AutoAimLockOffset_Role(aimHelperDataComp, InputRotateY, entity);
			}
			else
			{
				AutoAimLockOffset_Monster(aimHelperDataComp, InputRotateY, entity);
			}
		}
	}

	private void AutoAimLockOffset_Role(AimHelperDataComponent aimHelperDataComp, float InputRotateY, Entity target)
	{
		float num = aimHelperDataComp.AutoAimVecRate / 10000f;
		float num2 = InputRotateY * num;
		GetWorld().GetSingletonComponent<AutoAimLockTransformComponent>().OffsetTan += num2;
	}

	private void AutoAimLockOffset_Monster(AimHelperDataComponent aimHelperDataComp, float InputRotateY, Entity target)
	{
		bool success = false;
		float3 x = AimHelperSystemUtil.ClientGetAimHelperPoint(target, aimHelperDataComp.AutoAimingPoint, ref success, debugError: false);
		if (!success)
		{
			x = AutoAimGetCenter(target);
		}
		float num = math.distance(x, _Cam2RoleWorldPos);
		float num2 = 0.1f;
		num2 = aimHelperDataComp.AutoAimVecRate / 10000f;
		float num3 = InputRotateY * num * num2;
		aimHelperDataComp.AutoAimPosOffset += num3;
		IColliderDetail colliderDetail = target.GetEntityActor<IEntityActor>() as IColliderDetail;
		CombatActor combatActor = PawnUtil.GetCombatActor(target);
		if (aimHelperDataComp.AutoAimPosOffset != 0f && colliderDetail != null && combatActor != null)
		{
			float height = colliderDetail.GetHeight();
			float3 logicPos = combatActor.GetLogicPos();
			aimHelperDataComp.AutoAimPosOffset = math.clamp(aimHelperDataComp.AutoAimPosOffset, logicPos.y - x.y, logicPos.y - x.y + height);
		}
	}

	private void AutoAimTickCalcDeltaRotationByConfig(SmartAimRotateConfig curStateConfig, Entity _role, Entity targetEntity, AimHelperDataComponent aimHelperDataComp, bool isFiring)
	{
		if (curStateConfig == null || _role == null)
		{
			return;
		}
		if (math.abs(aimHelperDataComp.AutoAimEscapeLength.x) > _AimHelperSettting.AutoAimConfig.RotatePauseOn0p)
		{
			aimHelperDataComp.CoveredDelayTime = 0f;
		}
		PlayerAimAssistDataComponent component = _role.GetComponent<PlayerAimAssistDataComponent>();
		if ((targetEntity == null && aimHelperDataComp.CoveredTarget == 0) || PawnUtil.IsDead(targetEntity) || IsCommonIgnoreTarget(targetEntity))
		{
			ClearFiringTargetInfo(aimHelperDataComp);
			if (isFiring)
			{
				AutoAimGetNextFiringTarget(aimHelperDataComp);
			}
		}
		if (targetEntity == null)
		{
			return;
		}
		float2 currentAngleForward = component.CurrentAngleForward;
		if (!aimHelperDataComp.smartAimWaitingLockFireTarget)
		{
			aimHelperDataComp.AutoAimEscapeLength += currentAngleForward;
			if (math.abs(aimHelperDataComp.AutoAimEscapeLength.x) > _AimHelperSettting.AutoAimConfig.FireEscapeLimit)
			{
				AcquireNewAutoAimTargetForFiring(aimHelperDataComp, aimHelperDataComp.AutoAimEscapeLength);
			}
		}
		AutoAimLockOffset(aimHelperDataComp, component.CurrentAngleForward.y);
	}

	private void TryClearFiringLockTarget(AimHelperDataComponent aimHelperDataComp, Entity entity)
	{
		if (aimHelperDataComp.smartAimFireLockTargetEntityId == entity.ID)
		{
			aimHelperDataComp.smartAimFireLockTargetEntityId = 0u;
		}
	}

	private uint GetHitMonsterPriorty(uint entityId)
	{
		if (entityId == 0)
		{
			return 0u;
		}
		Entity entity = GetWorld().GetEntity(entityId);
		return GetHitMonsterPriorty(entity);
	}

	private uint GetHitMonsterPriorty(Entity entity)
	{
		if (entity == null)
		{
			return 0u;
		}
		if (entity.HasTag(1001))
		{
			return 0u;
		}
		if (entity.HasTag(1018))
		{
			return 2u;
		}
		return 1u;
	}

	private bool IsUseSubFire()
	{
		IInputService service = GetWorld().GetService<IInputService>(EServiceType.Input);
		if (service != null)
		{
			if (service is InputService_PC)
			{
				return service.GetInput(EInputParam.kSubIsFiringInput);
			}
			if (service is InputService_Mobile inputService_Mobile)
			{
				MobileGameHandle mobileGameHandle = inputService_Mobile.GetMobileGameHandle();
				if (mobileGameHandle != null)
				{
					return mobileGameHandle.GetButtonState(PlayerInputType.SubFireButton);
				}
			}
		}
		return false;
	}

	private Entity CacLockTarget(AimHelperDataComponent aimHelperComp, bool SmartAim)
	{
		bool flag = false;
		if (GetWorld().GetService<IInputService>(EServiceType.Input) != null)
		{
			flag = IsUseSubFire();
		}
		Entity entity = null;
		if (flag)
		{
			Entity targetEntity = GetTargetEntity(aimHelperComp.TargetEntityList, flag, aimHelperComp, SmartAim);
			uint hitMonsterPriorty = GetHitMonsterPriorty(targetEntity);
			uint hitMonsterPriorty2 = GetHitMonsterPriorty(aimHelperComp.smartAimFireLockTargetEntityId);
			if (hitMonsterPriorty > hitMonsterPriorty2)
			{
				entity = targetEntity;
			}
		}
		if (((SmartAim && !NoLockSingleSmartAim(aimHelperComp)) || (flag && entity == null)) && aimHelperComp.smartAimFireLockTargetEntityId != 0)
		{
			Entity entity2 = GetWorld().GetEntity(aimHelperComp.smartAimFireLockTargetEntityId);
			if (entity2 != null)
			{
				return entity2;
			}
		}
		aimHelperComp.MostImportantTarget = 0u;
		if (flag && entity != null)
		{
			return entity;
		}
		Entity targetEntity2 = GetTargetEntity(aimHelperComp.TargetEntityImportantList, useSubFire: false, aimHelperComp, SmartAim);
		Entity entity3 = null;
		if (targetEntity2 == null)
		{
			return GetTargetEntity(aimHelperComp.TargetEntityList, useSubFire: false, aimHelperComp, SmartAim);
		}
		if (!targetEntity2.HasTag(1001))
		{
			entity3 = GetTargetEntity(aimHelperComp.TargetEntityList, flag, aimHelperComp, SmartAim);
			if (entity3 != null && entity3.HasTag(1001))
			{
				return entity3;
			}
		}
		return targetEntity2;
	}

	private Entity GetTargetEntity(List<(uint entityId, float value)> targetList, bool useSubFire, AimHelperDataComponent aimHelperComp, bool SmartAim)
	{
		if (targetList.Count == 0)
		{
			return null;
		}
		if (!useSubFire)
		{
			for (int i = 0; i < targetList.Count; i++)
			{
				Entity entity = GetWorld()?.GetEntity(targetList.get_Item(i).Item1);
				if (entity != null && entity.HasTag(1001))
				{
					return entity;
				}
			}
			if (!SmartAim && !aimHelperComp.AutoAimNonPlayer_Internal)
			{
				return null;
			}
			if (SmartAim && !aimHelperComp.SmartAimNonPlayer_Internal)
			{
				return null;
			}
			for (int j = 0; j < targetList.Count; j++)
			{
				Entity entity2 = GetWorld()?.GetEntity(targetList.get_Item(j).Item1);
				if (entity2 != null && entity2.HasTag(1018))
				{
					return entity2;
				}
			}
			return GetWorld().GetEntity(targetList.get_Item(0).Item1);
		}
		for (int k = 0; k < targetList.Count; k++)
		{
			Entity entity3 = GetWorld()?.GetEntity(targetList.get_Item(k).Item1);
			if (entity3 != null && !entity3.HasTag(1001) && entity3.HasTag(1018))
			{
				return entity3;
			}
		}
		for (int l = 0; l < targetList.Count; l++)
		{
			Entity entity4 = GetWorld()?.GetEntity(targetList.get_Item(l).Item1);
			if (entity4 != null && !entity4.HasTag(1001))
			{
				return entity4;
			}
		}
		return null;
	}

	private bool UiTypeIsValid(EAimRangeUI uiType)
	{
		if (uiType > EAimRangeUI.None)
		{
			return uiType < EAimRangeUI.AimUICount;
		}
		return false;
	}

	private void UpdateIgnoreEntityIds(uint targetEntityId)
	{
		_ignoreEntityIds.Clear();
		_ignoreEntityIds.Add(_LocalPlayerEntity.ID);
		_ignoreEntityIds.Add(targetEntityId);
	}

	private bool Filter_4th_Raycast(Entity self, Entity entity, float3 centerWorldPos, float3 camPos)
	{
		IPhysicsService service = CachedWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> list = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		UpdateIgnoreEntityIds(entity.ID);
		int bulletCheckAllFlag = PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)TeamUtils.GetTeamGroupId(GetWorld(), self), EBulletCheckLayerType.Environment);
		float3 x = centerWorldPos - camPos;
		float num = math.length(x);
		service.SingleLineCheckNonAllocWithIgnore(CachedWorld, camPos, math.normalize(x), num, bulletCheckAllFlag, ref list, 3, _ignoreEntityIds, false, DebugColor.kColorGreen, 5f);
		bool flag = CheckRaycastBlock(list, out var _);
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(list);
		return !flag;
	}

	private bool CheckRaycastBlock(List<ImpactInfo> impactInfos, out ImpactInfo impactInfo)
	{
		foreach (ImpactInfo impactInfo2 in impactInfos)
		{
			if (impactInfo2.ActorLayer != LayerType.kTypeObstacleItem || impactInfo2.ObstacleOcclusionType != EObstacleItemOcclusionType.Transparent)
			{
				impactInfo = impactInfo2;
				return true;
			}
		}
		impactInfo = new ImpactInfo();
		return false;
	}

	private void AutoAimSortTargetEntityList(ref List<(uint entityId, float value)> targetEntityList, AimHelperDataComponent aimHelperDataComp)
	{
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity = GetWorld().GetEntity(targetEntityList.get_Item(i).Item1);
			float3 float5 = AutoAimGetCenter(entity);
			switch (aimHelperDataComp.GetPvpAutoAimTargetStrategyTypeFinal())
			{
			case EPvpAimHelperTargetStrategyType_V2.CrossHairDistance:
			{
				float item3 = CalculateDistanceToScreenCenter(float5.ToVector3());
				targetEntityList.set_Item(i, (entity.ID, item3));
				break;
			}
			case EPvpAimHelperTargetStrategyType_V2.WorldDistance:
			{
				float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(GetWorld(), _LocalPlayerEntity);
				float item2 = math.distance(float5, pawnAvatarPosition);
				targetEntityList.set_Item(i, (entity.ID, item2));
				break;
			}
			case EPvpAimHelperTargetStrategyType_V2.HP:
			{
				float item = TargetHP(entity);
				targetEntityList.set_Item(i, (entity.ID, item));
				break;
			}
			}
		}
		targetEntityList.Sort(_comparison);
	}

	private bool IsFiring()
	{
		bool result = false;
		IInputService service = GetWorld().GetService<IInputService>(EServiceType.Input);
		if (service != null)
		{
			result = service.GetFiringWithoutAimManagerLogic();
		}
		return result;
	}

	private float SmartAimGetPosX(uint entityId)
	{
		Entity entity = GetWorld().GetEntity(entityId);
		if (entity == null)
		{
			return float.PositiveInfinity;
		}
		float3 v = SmartAimGetCenter(entity);
		return WorldToScreenPoint(v.ToVector3()).x - HalfScreen.x;
	}

	private float AutoAimGetPosX(uint entityId)
	{
		Entity entity = GetWorld().GetEntity(entityId);
		if (entity == null)
		{
			return float.PositiveInfinity;
		}
		float3 v = AutoAimGetCenter(entity);
		return WorldToScreenPoint(v.ToVector3()).x - HalfScreen.x;
	}

	private float3 AutoAimGetCenter(Entity entity)
	{
		return TryGetSocketPosition(entity, "AimCenter");
	}

	private float3 TryGetSocketPosition(Entity entity, string socketName)
	{
		if (entity.GetEntityActor<IEntityActor>() is ISocketActor socketActor && socketActor.TryGetSocketPosition(socketName, out var position))
		{
			return position;
		}
		return float3.zero;
	}

	private float TargetHP(Entity entity)
	{
		return GamePlayStaticUtils.GetFinalPropertyValue(GetWorld(), entity.ID, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) + GamePlayStaticUtils.GetFinalPropertyValue(GetWorld(), entity.ID, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
	}

	private bool Filter_0_Alive(Entity entity)
	{
		return !entity.HasTag(17);
	}

	private bool Filter_0_HasAttackAbleTag(Entity entity)
	{
		if (entity.HasTag(36) && !entity.HasTag(1025))
		{
			return !entity.HasTag(60);
		}
		return false;
	}

	private bool Filter_0_AutoAim_IgnoreNonePlayerSetting(Entity entity, AimHelperDataComponent component)
	{
		if (!component.AutoAimNonPlayer_Internal && !entity.HasTag(1001))
		{
			return false;
		}
		return true;
	}

	private bool Filter_0_SmartAim_IgnoreNonePlayerSetting(Entity entity, AimHelperDataComponent component)
	{
		if (!component.SmartAimNonPlayer_Internal && !entity.HasTag(1001))
		{
			return false;
		}
		return true;
	}

	private bool Filter_0_IsHostile(Entity autonomousEntity, Entity entity)
	{
		return TeamUtils.IsHostile(CachedWorld, autonomousEntity, entity);
	}

	private bool Filter_0_RoleTurretVisible(Entity autonomousEntity, Entity entity)
	{
		if (!entity.HasTag(1001) && !entity.HasTag(1018))
		{
			return true;
		}
		if (autonomousEntity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend && !viewExtend.GetEnemyEntitiesInFrustum().Contains(entity.ID))
		{
			return false;
		}
		return true;
	}

	private void CaculateAutoAimScreenDistance(bool success, Vector3 worldPoint, EAutoAimPoint targetPoint, ref EAutoAimPoint autoAimPoint, ref float Nearstdistance)
	{
		if (success)
		{
			Vector3 vector = WorldToScreenPoint(worldPoint);
			float num = Vector2.Distance(b: HalfScreen.ToVector2(), a: vector);
			if (num < Nearstdistance)
			{
				Nearstdistance = num;
				autoAimPoint = targetPoint;
			}
		}
	}

	private bool ForwardAbovePoint(Vector3 screenPoint1)
	{
		float num = (float)Screen.height * 0.5f;
		return screenPoint1.y < num;
	}

	private bool ForwardBetweenPoints(Vector3 screenPoint1, Vector3 screenPoint2)
	{
		float num = (float)Screen.height * 0.5f;
		if ((screenPoint1.y - num) * (screenPoint2.y - num) > 0f)
		{
			return false;
		}
		return true;
	}

	private void CalcAutoAimPointOffset(Entity target, AimHelperDataComponent dataComponent, EAutoAimPoint point1, EAutoAimPoint point2, Vector3 worldPoint1, Vector3 worldPoint2, Vector3 screenPoint1, Vector3 screenPoint2, Vector3 centerworldPos)
	{
		float num = (float)Screen.height * 0.5f;
		if (!((screenPoint1.y - num) * (screenPoint2.y - num) > 0f))
		{
			float autoAimPosOffset = Mathf.InverseLerp(screenPoint1.y, screenPoint2.y, num);
			RegisterLockPoint(target, point1, point2, dataComponent);
			dataComponent.AutoAimPosOffset = autoAimPosOffset;
		}
	}

	private bool Filter_1st_Front(float3 origin, float3 dir, float3 target)
	{
		float3 y = math.normalizesafe(target - origin);
		return math.dot(dir, y) > 0f;
	}

	private bool Filter_2nd_Distance(float3 centerWorldPos, float3 cameraWorldPos, float maxSqDistance)
	{
		return math.distancesq(centerWorldPos, cameraWorldPos) < maxSqDistance;
	}

	private bool Filter_3rd_InRange2D(EAimRangeUI uiIndex, Vector3 centerWorldPos)
	{
		Vector3 vector = WorldToScreenPoint(centerWorldPos);
		Vector2 position = new Vector2(vector.x, vector.y);
		return InUIArea(uiIndex, position);
	}

	private bool Filter_3rd_InRange2DWithCache(EAimRangeUI uiIndex, Vector3 centerWorldPos, AimHelperDataComponent dataComponent, uint EntityID)
	{
		Vector2 zero = Vector2.zero;
		if (dataComponent.smartAimScreenCenterCache.TryGetValue(EntityID, out var value))
		{
			zero = value.ToVector3();
		}
		else
		{
			Vector3 v = WorldToScreenPoint(centerWorldPos);
			zero = new Vector2(v.x, v.y);
			dataComponent.smartAimScreenCenterCache.Add(EntityID, v.ToFloat3());
		}
		return InUIArea(uiIndex, zero);
	}

	private bool Filter_3rd_InRange2DOnlyCache(EAimRangeUI uiIndex, AimHelperDataComponent dataComponent, uint EntityID, out Vector2 cacheResult)
	{
		cacheResult = Vector2.zero;
		if (dataComponent.smartAimScreenCenterCache.TryGetValue(EntityID, out var value))
		{
			cacheResult = value.ToVector3();
		}
		return InUIArea(uiIndex, cacheResult);
	}

	private bool InUIArea(EAimRangeUI eAimRangeUI, Vector2 position)
	{
		UIRangeInfo uIRangeInfo = AimHelperSettting.GetUIRangeInfo(eAimRangeUI);
		if (MathF.Abs(position.x - uIRangeInfo.Position.x) > uIRangeInfo.Position.x || MathF.Abs(position.y - uIRangeInfo.Position.y) > uIRangeInfo.Position.y)
		{
			return false;
		}
		if (uIRangeInfo != null && uIRangeInfo.InUIRange(position))
		{
			return true;
		}
		return false;
	}

	private Vector3 WorldToScreenPoint(Vector3 worldPos)
	{
		return MainCamera.WorldToScreenPoint(worldPos);
	}

	private float DistanceFormPointToLine(float3 point, float3 linePos, float3 lineDir)
	{
		return MathExtendUtils.DistanceFormPointToLine(point, linePos, lineDir);
	}

	private float GetScreenDistanceCurveX(EAimRangeUI maxDistance, Vector3 centerWorldPos)
	{
		Vector2 screenPoint = WorldToScreenPoint(centerWorldPos);
		return GetScreenDistanceCurveX(maxDistance, screenPoint);
	}

	private float GetScreenDistanceCurveX(EAimRangeUI maxDistance, Vector2 screenPoint)
	{
		float num = Vector2.Distance(screenPoint, HalfScreen.ToVector2());
		float num2 = HalfScreen.x;
		if (AimHelperSettting.AimRangeUIInfos.TryGetValue(maxDistance, out var value))
		{
			if (value.ButtonType == EBtnShapeType.Box)
			{
				num2 = (int)value.Size.x / 2;
			}
			else if (value.ButtonType == EBtnShapeType.Circle)
			{
				num2 = (int)value.Size.x / 2;
			}
		}
		return math.clamp(num / num2, 0f, 1f);
	}

	public void Init()
	{
		base.Initialize();
		HalfScreen.x = (float)Screen.width * 0.5f;
		HalfScreen.y = (float)Screen.height * 0.5f;
		_AimHelperSettting = new AimHelperSettting();
		InitComparison();
		InitAllUIRangeInfos();
		GetMainCamera();
		InitializeAutoAimDataFromDefaultConfig();
		InitAimModeAndAimLock();
		World world = GetWorld();
		int s_AimingMode = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AimingMode;
		int s_AutoAimLockType = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimLockType;
		int smartAimNonPlayer = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartAimNonPlayer;
		int smartAimNonPlayer2 = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartAimNonPlayer;
		int smartAimNonPlayer3 = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartAimNonPlayer;
		AimHelperSystemUtil.InitializeAimHelperData(world, s_AimingMode, s_AutoAimLockType, smartAimNonPlayer, smartAimNonPlayer2, smartAimNonPlayer3);
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AimFireType == 0)
		{
			HudConfig.s_AutoAimFire_AR = false;
			HudConfig.s_AutoAimFire_SMG = false;
			HudConfig.s_AutoAimFire_SG = false;
			HudConfig.s_AutoAimFire_MG = false;
			HudConfig.s_AutoAimFire_SR = true;
			HudConfig.s_AutoAimFire_P = false;
			HudConfig.MixFireAimEnable = false;
		}
		else
		{
			HudConfig.s_AutoAimFire_AR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_AR == 1;
			HudConfig.s_AutoAimFire_SMG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SMG == 1;
			HudConfig.s_AutoAimFire_SG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SG == 1;
			HudConfig.s_AutoAimFire_MG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_MG == 1;
			HudConfig.s_AutoAimFire_SR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SR == 1;
			HudConfig.s_AutoAimFire_P = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_P == 1;
			HudConfig.MixFireAimEnable = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.AutoAimFireMix == 1;
		}
		HudConfig.s_FireMode_SG = (EFireInputMode4SingleFire)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_FireMode_SG;
		HudConfig.s_FireMode_SR = (EFireInputMode4SingleFire)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_FireMode_SR;
		AimHelperSystemUtil.SetPvpSmartAimTargetStrategy(world, (EPvpAimHelperTargetStrategyType_V2)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_SmartAimPriority);
		AimHelperSystemUtil.SetPvpAutoAimTargetStrategy(world, (EPvpAimHelperTargetStrategyType_V2)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimPriority);
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		AimHelperSystemUtil.SetAutoFireType_SmartAim(singletonComponent, CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartAimAutoFire);
		AimHelperSystemUtil.SetAutoFireType_AssistAim(singletonComponent, CSnap.Core.MonoSingleton<GameSettingManager>.Instance.AssistAimAutoFire);
		singletonComponent.SmartAimRotateOnFire = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartFireTarget != 0;
		singletonComponent.SmartAimFireEscapeCondition = (uint)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartSwitchTargetMode;
		singletonComponent.SmartAimAutoFire = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartAimAutoFire != 0;
		singletonComponent.AutoAimVecRate = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.AutoAimYSensitivity;
		singletonComponent.SmartAimQueueEnable = (SmartAimSwitchTargetOnFiring)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SmartAimQueueEnable;
		singletonComponent.HelpAimAutoFire = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.AssistAimAutoFire != 0;
		IInputService service = world.GetService<IInputService>(EServiceType.Input);
		if (service != null)
		{
			float2 newValue = new float2((float)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_GyroXSensitivity * 0.01f, (float)CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_GyroYSensitivity * 0.01f);
			service.SetInputSensitivity(newValue, EInputSensitivityType.GyroscopeSensitivity);
			if (service is InputService_Mobile inputService_Mobile)
			{
				int s_GyroEnabled = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_GyroEnabled;
				inputService_Mobile.SetGyroInputOpen(s_GyroEnabled != 0);
			}
		}
	}

	private void InitComparison()
	{
		_valueComparison = ValueCompareFunc;
		_prioritizePlayerAndValueComparison = PrioritizePlayerAndValueCompareFunc;
		_comparison = _prioritizePlayerAndValueComparison;
	}

	private void InitAllUIRangeInfos()
	{
		AimHelperSettting.AimRangeUIInfos.Clear();
		AllAimRangeUIConfig allAimRangeUIConfig = new AllAimRangeUIConfig();
		allAimRangeUIConfig.UIConfigs = new List<AimRangeUIConfig>();
		allAimRangeUIConfig.UIConfigs.Add(new AimRangeUIConfig
		{
			Id = EAimRangeUI.AutoAim,
			XSize = 50f,
			YSize = 50f,
			ShapeType = EBtnShapeType.Box
		});
		allAimRangeUIConfig.UIConfigs.Add(new AimRangeUIConfig
		{
			Id = EAimRangeUI.SmartAim,
			XSize = 50f,
			YSize = 50f,
			ShapeType = EBtnShapeType.Box
		});
		allAimRangeUIConfig.UIConfigs.Add(new AimRangeUIConfig
		{
			Id = EAimRangeUI.SmartAimInner,
			XSize = 50f,
			YSize = 50f,
			ShapeType = EBtnShapeType.Box
		});
		foreach (AimRangeUIConfig uIConfig in allAimRangeUIConfig.UIConfigs)
		{
			InitUIRangeInfo_default(uIConfig.Id, uIConfig);
		}
	}

	private void InitUIRangeInfo_default(EAimRangeUI uiIndex, AimRangeUIConfig config)
	{
		if (!AimHelperSettting.AimRangeUIInfos.ContainsKey(uiIndex))
		{
			AimHelperSettting.AimRangeUIInfos.Add(uiIndex, new UIRangeInfo());
		}
		UIRangeInfo uIRangeInfo = AimHelperSettting.GetUIRangeInfo(uiIndex);
		if (uIRangeInfo != null && config != null)
		{
			float x = config.XSize * (float)Screen.width;
			float y = config.YSize * (float)Screen.height;
			uIRangeInfo.Size = new Vector2(x, y);
			uIRangeInfo.Position = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			uIRangeInfo.ButtonType = config.ShapeType;
		}
	}

	private void InitializeAutoAimDataFromDefaultConfig()
	{
		World world = GetWorld();
		cfg.common.AutoAimConfig defaultConfigData = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAutoAimConfig.Get(0);
		world.GetSingletonComponent<AimHelperDataComponent>()?.InitializeAutoAimConfig(defaultConfigData);
	}

	private void InitAimModeAndAimLock()
	{
	}

	private int ValueCompareFunc((uint entityId, float value) a, (uint entityId, float value) b)
	{
		return a.value.CompareTo(b.value);
	}

	private int PrioritizePlayerAndValueCompareFunc((uint entityId, float value) a, (uint entityId, float value) b)
	{
		return a.value.CompareTo(b.value);
	}

	private Camera GetMainCamera()
	{
		Entity cameraEntity = CameraUtil.GetCameraEntity(CachedWorld);
		if (cameraEntity != null)
		{
			MainCamera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
		}
		return MainCamera;
	}

	private EAimRangeUI GetCurrentUiType()
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AutoAimPanelController"))
		{
			return EAimRangeUI.AutoAim;
		}
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SmartAimPanelController"))
		{
			return EAimRangeUI.SmartAim;
		}
		return EAimRangeUI.None;
	}

	private void SmartAimLogic(float deltaTime, AimHelperDataComponent aimHelperDataComp)
	{
		float maxDistance = _AimHelperSettting.SmartAimConfig.MaxDistance;
		maxDistance *= maxDistance;
		SetSmartAimRange(deltaTime);
		smartAimCenterCache.Clear();
		aimHelperDataComp.smartAimScreenCenterCache.Clear();
		if (GamePlayStaticUtils.GetFinalPropertyValue(GetWorld(), _LocalPlayerEntity.ID, EPropertyEnum.BlockSmartAimLabel, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f) > 0f)
		{
			return;
		}
		for (int i = 0; i < _entities.Length; i++)
		{
			Entity entity = _entities[i];
			if (entity == null || !Filter_0_HasAttackAbleTag(entity) || IsCommonIgnoreTarget(entity) || !Filter_0_Alive(entity))
			{
				continue;
			}
			float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			if (!Filter_2nd_Distance(logicPosition, _Cam2RoleWorldPos, maxDistance) || !Filter_1st_Front(_Cam2RoleWorldPos, _CameraWorldDir, logicPosition) || !Filter_0_IsHostile(_LocalPlayerEntity, entity) || !Filter_0_RoleTurretVisible(_LocalPlayerEntity, entity))
			{
				continue;
			}
			float3 float5 = SmartAimGetCenter(entity);
			if (!Filter_3rd_InRange2DWithCache(_uiType, float5.ToVector3(), aimHelperDataComp, entity.ID))
			{
				continue;
			}
			if (!Filter_4th_Raycast(_LocalPlayerEntity, entity, float5, _Cam2RoleWorldPos))
			{
				if (aimHelperDataComp.smartAimFireLockTargetEntityId != 0 && entity.ID == aimHelperDataComp.smartAimFireLockTargetEntityId && aimHelperDataComp.CoveredDelayTime <= 0f && aimHelperDataComp.CoveredTarget == 0)
				{
					aimHelperDataComp.CoveredTarget = entity.ID;
					aimHelperDataComp.CoveredDelayTime = _AimHelperSettting.SmartAimConfig.smartAimRotateConfig.RotatePauseOnHide;
				}
				continue;
			}
			if (!aimHelperDataComp.AimingtargetEntityIdSet.Contains(entity.ID))
			{
				aimHelperDataComp.AimingtargetEntityIdSet.Add(entity.ID);
			}
			if (!aimHelperDataComp.TargetEntityLockSliderValueDic.ContainsKey(entity.ID))
			{
				if (aimHelperDataComp.TargetEntityLockSliderClearTimeDic.TryGetValue(entity.ID, out var value))
				{
					aimHelperDataComp.TargetEntityLockSliderClearTime.Remove(value);
					aimHelperDataComp.TargetEntityLockSliderClearTimeDic.Remove(entity.ID);
					value.WaitingClear = false;
					aimHelperDataComp.TargetEntityLockSliderValue.Add(value);
					aimHelperDataComp.TargetEntityLockSliderValueDic.Add(entity.ID, value);
				}
				else
				{
					EntitySmartAimInfo oneObject = CommonObjectPool.Instance().GetOneObject<EntitySmartAimInfo>();
					oneObject.entityId = entity.ID;
					oneObject.time = _AimHelperSettting.SmartAimConfig.LockSliderClearTime;
					oneObject.sliderValue = 0f;
					aimHelperDataComp.TargetEntityLockSliderValue.Add(oneObject);
					aimHelperDataComp.TargetEntityLockSliderValueDic.Add(entity.ID, oneObject);
				}
			}
		}
		foreach (EntitySmartAimInfo item in aimHelperDataComp.TargetEntityLockSliderValue)
		{
			if (!(item.sliderValue >= 1f) || _uiType != EAimRangeUI.SmartAim)
			{
				continue;
			}
			Entity entity2 = GetWorld().GetEntity(item.entityId);
			if (entity2 != null)
			{
				Vector3 centerWorldPos = SmartAimGetCenter(entity2).ToVector3();
				if (Filter_3rd_InRange2DWithCache(EAimRangeUI.SmartAimInner, centerWorldPos, aimHelperDataComp, item.entityId))
				{
					aimHelperDataComp.TargetEntityImportantList.Add((item.entityId, 0f));
				}
				else
				{
					aimHelperDataComp.TargetEntityList.Add((item.entityId, 0f));
				}
			}
		}
		if ((aimHelperDataComp.SmartAimQueueEnable == SmartAimSwitchTargetOnFiring.SmartAimQueueEnable && aimHelperDataComp.SmartAimQueueTargetID != 0) || aimHelperDataComp.CoveredTarget == 0 || !(aimHelperDataComp.CoveredDelayTime > 0f))
		{
			if (aimHelperDataComp.smartAimFireLockTargetEntityId != 0 && !aimHelperDataComp.AimingtargetEntityIdSet.Contains(aimHelperDataComp.smartAimFireLockTargetEntityId))
			{
				ClearFiringTargetInfo(aimHelperDataComp);
			}
			SmartAimSortTargetEntityList(ref aimHelperDataComp.TargetEntityList, aimHelperDataComp);
			SmartAimSortTargetEntityList(ref aimHelperDataComp.TargetEntityImportantList, aimHelperDataComp);
		}
	}

	private void DoSmartAimHelper(float deltaTime, AimHelperDataComponent aimHelperDataComp)
	{
		if (_LocalPlayerEntity == null)
		{
			return;
		}
		Entity entity = CacLockTarget(aimHelperDataComp, SmartAim: true);
		if (entity != null)
		{
			aimHelperDataComp.MostImportantTarget = entity.ID;
		}
		_LocalPlayerEntity.GetComponent<PlayerAimAssistDataComponent>().CurrentFrameExtraRotation = Quaternion.identity;
		if (math.abs(aimHelperDataComp.AutoAimEscapeLength.x) > _AimHelperSettting.SmartAimConfig.smartAimRotateConfig.RotatePauseOn0p)
		{
			aimHelperDataComp.CoveredDelayTime = 0f;
		}
		if (!NoLockSingleSmartAim(aimHelperDataComp))
		{
			if (math.abs(aimHelperDataComp.AutoAimEscapeLength.x) > _AimHelperSettting.SmartAimConfig.smartAimRotateConfig.RotatePauseOn0p)
			{
				aimHelperDataComp.CoveredDelayTime = 0f;
			}
			if (aimHelperDataComp.CoveredTarget != 0 && aimHelperDataComp.CoveredDelayTime > 0f)
			{
				aimHelperDataComp.CoveredDelayTime -= deltaTime;
				return;
			}
		}
		if (IsFiring())
		{
			if (!NoLockSingleSmartAim(aimHelperDataComp))
			{
				SmartAimTryInitFiringTargetWithFiringInput(aimHelperDataComp, aimHelperDataComp.MostImportantTarget);
				SmartAimCheckSaveFireQueueTarget(aimHelperDataComp);
			}
			SmartAimTickFiringLogic(deltaTime, _AimHelperSettting.SmartAimConfig.smartAimRotateConfig, _LocalPlayerEntity, entity, aimHelperDataComp);
		}
		else
		{
			ClearFiringTargetInfo(aimHelperDataComp);
			aimHelperDataComp.SmartAimQueueTargetID = 0u;
			aimHelperDataComp.SmartAimQueueLeftTime = 0f;
		}
	}

	public void SmartAimCheckSaveFireQueueTarget(AimHelperDataComponent dataComponent)
	{
		if (dataComponent.SmartAimQueueEnable == SmartAimSwitchTargetOnFiring.SmartAimQueueEnable && dataComponent.SmartAimQueueTargetID == 0 && dataComponent.smartAimFireLockTargetEntityId != 0)
		{
			dataComponent.SmartAimQueueTargetID = dataComponent.smartAimFireLockTargetEntityId;
		}
	}

	private void SetSmartAimRange(float deltaTime)
	{
		if (_AimHelperSettting.SmartAimConfig != null)
		{
			bool num = (XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity()?.GetComponent<WeaponFireStateComponent, Game>())?.m_IsAiming ?? false;
			UIRangeInfo uIRangeInfo = AimHelperSettting.AimRangeUIInfos.get_Item(EAimRangeUI.SmartAim);
			uIRangeInfo.Position = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			if (num)
			{
				uIRangeInfo.Size = _AimHelperSettting.SmartAimConfig.SecondSmartAim;
			}
			else
			{
				uIRangeInfo.Size = _AimHelperSettting.SmartAimConfig.NormalSmartAim;
			}
			UIRangeInfo uIRangeInfo2 = AimHelperSettting.AimRangeUIInfos.get_Item(EAimRangeUI.SmartAimInner);
			uIRangeInfo2.Position = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			if (num)
			{
				uIRangeInfo2.Size = _AimHelperSettting.SmartAimConfig.SecondSmartAimInner;
			}
			else
			{
				uIRangeInfo2.Size = _AimHelperSettting.SmartAimConfig.NormalSmartAimInner;
			}
			float num2 = (float)Screen.width / DefaultScreenSize.x;
			float num3 = (float)Screen.height / DefaultScreenSize.y;
			uIRangeInfo.Size.x *= num2;
			uIRangeInfo.Size.y *= num3;
			uIRangeInfo2.Size.x *= num2;
			uIRangeInfo2.Size.y *= num3;
		}
	}

	private bool TargetIsInlist(AimHelperDataComponent dataComponent, uint targetID)
	{
		if (targetID == 0)
		{
			return false;
		}
		return dataComponent.AimingtargetEntityIdSet.Contains(targetID);
	}

	private bool TargetIsValid(AimHelperDataComponent dataComponent, uint targetID)
	{
		if (targetID == 0)
		{
			return false;
		}
		if (!TargetIsInlist(dataComponent, targetID))
		{
			return false;
		}
		Entity entity = GetWorld().GetEntity(targetID);
		if (entity != null)
		{
			if (IsCommonIgnoreTarget(entity))
			{
				return false;
			}
			if (PawnUtil.IsAlive(entity))
			{
				return true;
			}
		}
		return false;
	}

	private void SmartAimGetNextFiringTarget(AimHelperDataComponent dataComponent)
	{
		uint num = 0u;
		float num2 = float.PositiveInfinity;
		foreach (var targetEntityImportant in dataComponent.TargetEntityImportantList)
		{
			float num3 = math.abs(SmartAimGetPosX(targetEntityImportant.Item1));
			if (num3 < num2)
			{
				num2 = num3;
				(num, _) = targetEntityImportant;
			}
		}
		foreach (var targetEntity in dataComponent.TargetEntityList)
		{
			if (targetEntity.Item1 != dataComponent.smartAimFireLockTargetEntityId)
			{
				float num4 = math.abs(SmartAimGetPosX(targetEntity.Item1));
				if (num4 < num2)
				{
					num2 = num4;
					(num, _) = targetEntity;
				}
			}
		}
		bool flag = false;
		if (GetWorld().GetService<IInputService>(EServiceType.Input) != null)
		{
			flag = IsUseSubFire();
		}
		if (flag)
		{
			uint hitMonsterPriorty = GetHitMonsterPriorty(num);
			uint hitMonsterPriorty2 = GetHitMonsterPriorty(dataComponent.smartAimFireLockTargetEntityId);
			if (hitMonsterPriorty < hitMonsterPriorty2)
			{
				num = 0u;
			}
		}
		else if (!dataComponent.SmartAimNonPlayer_Internal)
		{
			Entity entity = GetWorld().GetEntity(num);
			if (entity != null && !entity.HasTag(1001))
			{
				num = 0u;
			}
		}
		if (num != 0)
		{
			dataComponent.smartAimFireLockTargetEntityId = num;
			dataComponent.MostImportantTarget = num;
			dataComponent.smartAimWaitingLockFireTarget = true;
			OnSmartAimFindNewTarget(dataComponent);
		}
	}

	private void SmartAimGetFiringRotateNewTarget(AimHelperDataComponent dataComponent, float2 rotateForward)
	{
		uint num = 0u;
		float num2 = float.PositiveInfinity;
		foreach (var targetEntityImportant in dataComponent.TargetEntityImportantList)
		{
			if (targetEntityImportant.Item1 != dataComponent.smartAimFireLockTargetEntityId)
			{
				float num3 = SmartAimGetPosX(targetEntityImportant.Item1);
				if (num3 * rotateForward.x > 0f && math.abs(num3) < num2)
				{
					num2 = math.abs(num3);
					(num, _) = targetEntityImportant;
				}
			}
		}
		foreach (var targetEntity in dataComponent.TargetEntityList)
		{
			if (targetEntity.Item1 != dataComponent.smartAimFireLockTargetEntityId)
			{
				float num4 = SmartAimGetPosX(targetEntity.Item1);
				if (num4 * rotateForward.x > 0f && math.abs(num4) < num2)
				{
					num2 = math.abs(num4);
					(num, _) = targetEntity;
				}
			}
		}
		bool flag = false;
		if (GetWorld().GetService<IInputService>(EServiceType.Input) != null)
		{
			flag = IsUseSubFire();
		}
		if (flag)
		{
			uint hitMonsterPriorty = GetHitMonsterPriorty(num);
			uint hitMonsterPriorty2 = GetHitMonsterPriorty(dataComponent.smartAimFireLockTargetEntityId);
			if (hitMonsterPriorty < hitMonsterPriorty2)
			{
				num = 0u;
			}
		}
		if (num != 0)
		{
			dataComponent.smartAimFireLockTargetEntityId = num;
			dataComponent.MostImportantTarget = num;
			dataComponent.smartAimWaitingLockFireTarget = true;
			OnSmartAimFindNewTarget(dataComponent);
		}
	}

	protected bool NoLockSingleSmartAim(AimHelperDataComponent aimHelperDataComp)
	{
		return aimHelperDataComp.SmartAimQueueEnable == SmartAimSwitchTargetOnFiring.NoLock;
	}

	private void SmartAimTickFiringLogic(float deltaTime, SmartAimRotateConfig curStateConfig, Entity _role, Entity targetEntity, AimHelperDataComponent aimHelperDataComp)
	{
		if (curStateConfig == null || _role == null)
		{
			return;
		}
		PlayerAimAssistDataComponent component = _role.GetComponent<PlayerAimAssistDataComponent>();
		if (targetEntity == null || PawnUtil.IsDead(targetEntity))
		{
			SmartAimGetNextFiringTarget(aimHelperDataComp);
		}
		if (targetEntity == null)
		{
			return;
		}
		float2 currentAngleForward = component.CurrentAngleForward;
		bool flag = TargetIsValid(aimHelperDataComp, aimHelperDataComp.SmartAimQueueTargetID);
		if (!flag)
		{
			if (aimHelperDataComp.SmartAimQueueTargetID != 0)
			{
				aimHelperDataComp.SmartAimQueueLeftTime -= deltaTime;
				if (aimHelperDataComp.SmartAimQueueLeftTime <= 0f)
				{
					aimHelperDataComp.SmartAimQueueTargetID = 0u;
				}
			}
		}
		else
		{
			aimHelperDataComp.SmartAimQueueLeftTime = _AimHelperSettting.SmartAimConfig.QueueFireListSaveTime;
		}
		if (aimHelperDataComp.SmartAimQueueEnable != SmartAimSwitchTargetOnFiring.SmartAimQueueEnable || !flag)
		{
			if (!NoLockSingleSmartAim(aimHelperDataComp) && SmartAimEscapeLimitCondition(component, aimHelperDataComp))
			{
				switch (_AimHelperSettting.SmartAimConfig.smartAimRotateConfig.FireEscapeMode)
				{
				case SmartAimFireEscapeMode.NormalRotate:
					aimHelperDataComp.smartAimFireRotateForbiddenTime = _AimHelperSettting.SmartAimConfig.smartAimRotateConfig.RotateDelay;
					return;
				case SmartAimFireEscapeMode.CheckEnemy:
					SmartAimGetFiringRotateNewTarget(aimHelperDataComp, currentAngleForward);
					break;
				}
			}
		}
		else if (aimHelperDataComp.SmartAimQueueTargetID != 0 && aimHelperDataComp.smartAimFireLockTargetEntityId != aimHelperDataComp.SmartAimQueueTargetID)
		{
			bool flag2 = false;
			bool flag3 = false;
			if (GetWorld().GetService<IInputService>(EServiceType.Input) != null)
			{
				flag2 = IsUseSubFire();
			}
			if (flag2)
			{
				uint hitMonsterPriorty = GetHitMonsterPriorty(aimHelperDataComp.SmartAimQueueTargetID);
				uint hitMonsterPriorty2 = GetHitMonsterPriorty(aimHelperDataComp.smartAimFireLockTargetEntityId);
				if (hitMonsterPriorty < hitMonsterPriorty2)
				{
					flag3 = true;
				}
			}
			if (!flag3)
			{
				aimHelperDataComp.smartAimFireLockTargetEntityId = aimHelperDataComp.SmartAimQueueTargetID;
				aimHelperDataComp.smartAimWaitingLockFireTarget = true;
				OnSmartAimFindNewTarget(aimHelperDataComp);
			}
		}
		if (aimHelperDataComp.smartAimFireRotateForbiddenTime > 0f)
		{
			aimHelperDataComp.smartAimFireRotateForbiddenTime -= deltaTime;
		}
		else if (aimHelperDataComp.SmartAimRotateOnFire)
		{
			Vector3 vector = CameraUtil.GetWorldCameraPosition(GetWorld()).ToVector3();
			Vector3 vector2 = SmartAimGetCenter(targetEntity).ToVector3();
			Vector3 normalized = (vector2 - vector).normalized;
			Quaternion quaternion2 = CameraUtil.GetPlayerLogicAimRotationQua(_role).ToQuaternion();
			Quaternion b = Quaternion.LookRotation(normalized);
			float num = Quaternion.Angle(quaternion2, b);
			float screenDistanceCurveX = GetScreenDistanceCurveX(EAimRangeUI.SmartAim, vector2);
			float num2 = curStateConfig.FireRotateSliderSpeedMax * curStateConfig.FireRotateSlider.Evaluate(screenDistanceCurveX);
			float num3 = num2 * deltaTime;
			if (num3 > num || num2 <= 1f)
			{
				SetFiringRotateArriveNewTarget(aimHelperDataComp);
			}
			num3 = Mathf.Min(num3, num);
			Quaternion q = Quaternion.Slerp(quaternion2, b, num3);
			component.CurrentFrameExtraRotation = MathExtendUtils.SubtractRotation(q, quaternion2);
		}
	}

	private bool SmartAimEscapeLimitCondition(PlayerAimAssistDataComponent _aimAssistDataComp, AimHelperDataComponent aimHelperDataComp)
	{
		float currentAngleSpeed = _aimAssistDataComp.CurrentAngleSpeed;
		float2 currentAngleForward = _aimAssistDataComp.CurrentAngleForward;
		bool flag = false;
		if (aimHelperDataComp.smartAimFireLockTargetEntityId != 0 && SmartAimGetPosX(aimHelperDataComp.smartAimFireLockTargetEntityId) * currentAngleForward.x > 0f)
		{
			flag = true;
		}
		if (flag)
		{
			aimHelperDataComp.AutoAimEscapeLength = float2.zero;
			return false;
		}
		if (aimHelperDataComp.SmartAimFireEscapeCondition == 0)
		{
			if (currentAngleSpeed > _AimHelperSettting.SmartAimConfig.smartAimRotateConfig.FireEscapeLimit)
			{
				return true;
			}
		}
		else
		{
			aimHelperDataComp.AutoAimEscapeLength += currentAngleForward;
			if (math.abs(aimHelperDataComp.AutoAimEscapeLength.x) > _AimHelperSettting.SmartAimConfig.smartAimRotateConfig.FireEscapeLimit_length)
			{
				return true;
			}
		}
		return false;
	}

	private void SmartAimTryInitFiringTargetWithFiringInput(AimHelperDataComponent dataComponent, uint curTarget)
	{
		if (dataComponent.smartAimFireLockTargetEntityId == 0 && curTarget != 0 && dataComponent.smartAimFireLockTargetEntityId != curTarget)
		{
			dataComponent.smartAimFireLockTargetEntityId = curTarget;
			OnSmartAimFindNewTarget(dataComponent);
		}
	}

	private void SmartAimSortTargetEntityList(ref List<(uint entityId, float value)> targetEntityList, AimHelperDataComponent aimHelperDataComp)
	{
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity = GetWorld().GetEntity(targetEntityList.get_Item(i).Item1);
			if (entity != null)
			{
				float3 float5 = SmartAimGetCenter(entity);
				switch (aimHelperDataComp.GetPvpSmartAimTargetStrategyTypeFinal())
				{
				case EPvpAimHelperTargetStrategyType_V2.CrossHairDistance:
				{
					float item3 = CalculateDistanceToScreenCenter(float5.ToVector3());
					targetEntityList.set_Item(i, (entity.ID, item3));
					break;
				}
				case EPvpAimHelperTargetStrategyType_V2.WorldDistance:
				{
					float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(GetWorld(), _LocalPlayerEntity);
					float item2 = math.distance(float5, pawnAvatarPosition);
					targetEntityList.set_Item(i, (entity.ID, item2));
					break;
				}
				case EPvpAimHelperTargetStrategyType_V2.HP:
				{
					float item = TargetHP(entity);
					targetEntityList.set_Item(i, (entity.ID, item));
					break;
				}
				}
			}
		}
		targetEntityList.Sort(_comparison);
	}

	private float3 SmartAimGetCenter(Entity entity)
	{
		if (entity == null)
		{
			return float3.zero;
		}
		if (smartAimCenterCache.TryGetValue(entity.ID, out var value))
		{
			return value;
		}
		float3 float5 = TryGetSocketPosition(entity, "AimCenter");
		if (!float5.Equals(float3.zero))
		{
			smartAimCenterCache.set_Item(entity.ID, float5);
		}
		return float5;
	}

	private void OnSmartAimFindNewTarget(AimHelperDataComponent aimHelperDataComp)
	{
		aimHelperDataComp.AutoAimEscapeLength = float2.zero;
		aimHelperDataComp.CoveredTarget = 0u;
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		AimHelperDataComponent singletonComponent = CachedWorld.GetSingletonComponent<AimHelperDataComponent>();
		bool autoAimActiveFinal = singletonComponent.GetAutoAimActiveFinal();
		bool smartAimActiveFinal = singletonComponent.GetSmartAimActiveFinal();
		if (autoAimActiveFinal || smartAimActiveFinal)
		{
			if (smartAimActiveFinal)
			{
				LockSliderValueLogic(deltaTime, singletonComponent);
				DoSmartAimHelper(deltaTime, singletonComponent);
			}
			else if (autoAimActiveFinal)
			{
				DoAimHelper(deltaTime, singletonComponent);
			}
		}
	}

	private void LockSliderValueLogic(float deltaTime, AimHelperDataComponent aimHelperDataComp)
	{
		for (int num = aimHelperDataComp.TargetEntityLockSliderValue.Count - 1; num >= 0; num--)
		{
			EntitySmartAimInfo entitySmartAimInfo = aimHelperDataComp.TargetEntityLockSliderValue.get_Item(num);
			if (aimHelperDataComp.AimingtargetEntityIdSet.Contains(entitySmartAimInfo.entityId))
			{
				if (entitySmartAimInfo.sliderValue < 1f)
				{
					if (Filter_3rd_InRange2DOnlyCache(EAimRangeUI.SmartAimInner, aimHelperDataComp, entitySmartAimInfo.entityId, out var cacheResult))
					{
						entitySmartAimInfo.sliderValue = 1f;
						aimHelperDataComp.TargetEntityLockSliderValue.set_Item(num, entitySmartAimInfo);
					}
					else
					{
						float screenDistanceCurveX = GetScreenDistanceCurveX(EAimRangeUI.SmartAim, cacheResult);
						entitySmartAimInfo.sliderValue += _AimHelperSettting.SmartAimConfig.LockSliderSpeedMax * _AimHelperSettting.SmartAimConfig.LockSlider.Evaluate(screenDistanceCurveX) * deltaTime;
						aimHelperDataComp.TargetEntityLockSliderValue.set_Item(num, entitySmartAimInfo);
					}
				}
			}
			else
			{
				aimHelperDataComp.TargetEntityLockSliderValue.RemoveAt(num);
				aimHelperDataComp.TargetEntityLockSliderValueDic.Remove(entitySmartAimInfo.entityId);
				entitySmartAimInfo.time = _AimHelperSettting.SmartAimConfig.LockSliderClearTime;
				aimHelperDataComp.TargetEntityLockSliderClearTime.Add(entitySmartAimInfo);
				aimHelperDataComp.TargetEntityLockSliderClearTimeDic.Add(entitySmartAimInfo.entityId, entitySmartAimInfo);
				entitySmartAimInfo.WaitingClear = true;
			}
		}
		for (int num2 = aimHelperDataComp.TargetEntityLockSliderClearTime.Count - 1; num2 >= 0; num2--)
		{
			EntitySmartAimInfo obj = aimHelperDataComp.TargetEntityLockSliderClearTime.get_Item(num2);
			obj.time -= deltaTime;
			aimHelperDataComp.TargetEntityLockSliderClearTime.set_Item(num2, obj);
			if (obj.time <= 0f)
			{
				aimHelperDataComp.TargetEntityLockSliderClearTime.RemoveAt(num2);
				aimHelperDataComp.TargetEntityLockSliderClearTimeDic.Remove(obj.entityId);
				obj.WaitingClear = false;
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
	}

	private bool IsCommonIgnoreTarget(Entity entity)
	{
		World world = GetWorld();
		if (world == null)
		{
			return true;
		}
		if (entity == null)
		{
			return true;
		}
		if (!entity.HasTag(1018))
		{
			return false;
		}
		bool flag = GamePlayStaticUtils.IsInStatusEffect(world, entity.ID, EStatusEffectType.Invincible);
		if (!GamePlayStaticUtils.IsInStatusEffect(world, entity.ID, EStatusEffectType.ImmuneDamage) && !flag)
		{
			return false;
		}
		return true;
	}
}
