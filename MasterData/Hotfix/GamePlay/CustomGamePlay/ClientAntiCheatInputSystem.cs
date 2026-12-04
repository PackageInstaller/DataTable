#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ClientAntiCheatInputSystem : ExecuteSystemBase<Game>
{
	private World _world;

	private IMatcher playerInputMatcher = Matcher.AllOfTags(5).NoneOfTags(13);

	private const uint REPORT_FRAME_INTERVAL = 60u;

	private bool isCheckedAny;

	private const float FIRE_RATE_CHECK_WINDOW = 2f / 15f;

	private const float FireRateViolationSuspicion = 1f;

	private const float CheatMaxFireRateViolationSuspicion = 2f;

	protected override uint ExecuteFrameInterval => 2u;

	public ClientAntiCheatInputSystem()
		: base((IMatcher)null)
	{
		_world = GetWorld();
	}

	public override void Execute()
	{
		if (_world == null)
		{
			_world = GetWorld();
		}
		m_LastExecuteFrame = _world.CommandFrame;
		AntiCheatSwitchSingletonComponent singletonComponent = _world.GetSingletonComponent<AntiCheatSwitchSingletonComponent>();
		if (!singletonComponent.ENABLE_ANTICHEAT_CHECK_GM)
		{
			return;
		}
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (!entity.HasComponent<LocalPlayerAntiCheatStateComponent>())
			{
				entity.AddComponent<LocalPlayerAntiCheatStateComponent>(1);
			}
			LocalPlayerAntiCheatStateComponent component = entity.GetComponent<LocalPlayerAntiCheatStateComponent, Game>();
			Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(_world, entity);
			VelocityComponent velocityComponent = currentRoleEntity?.GetComponent<VelocityComponent, Game>();
			AdditiveMovementComponent additiveMovementComponent = currentRoleEntity?.GetComponent<AdditiveMovementComponent, Game>();
			TransformPositionComponent transform = currentRoleEntity?.GetComponent<TransformPositionComponent, Game>();
			uint iD = entity.ID;
			if (velocityComponent != null && additiveMovementComponent != null)
			{
				DetectSpeedHack(iD, currentRoleEntity, component, transform, velocityComponent, additiveMovementComponent, singletonComponent);
				DetectFlyHack(iD, currentRoleEntity, component, velocityComponent, transform, singletonComponent);
				UpdateAntiCheatState(iD, currentRoleEntity, component, transform, velocityComponent);
			}
			PlayerInputComponent component2 = entity.GetComponent<PlayerInputComponent, Game>();
			if (component2 != null)
			{
				DetectWeaponFireRateHack(_world, iD, currentRoleEntity, component, component2, singletonComponent);
			}
		}
	}

	private void UpdateAntiCheatState(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, TransformPositionComponent transform, VelocityComponent velocity)
	{
		state.LastCheckedFrame = GetWorld().CommandFrame;
		state.LastCheckedVelocityY = velocity.ActualVelocity.y;
		if (velocity.IsGrounded)
		{
			state.LastGroundedPosition = transform.LogicPosition;
		}
		state.LastCheckedPosition = transform.LogicPosition;
		state.WasGrounded = velocity.IsGrounded;
		state.WasAlive = PawnUtil.IsAlive(roleEntity);
	}

	private void DetectInfiniteJump(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, PlayerInputComponent input, VelocityComponent velocityComp, TransformPositionComponent transform)
	{
		float y = velocityComp.ActualVelocity.y;
		float lastCheckedVelocityY = state.LastCheckedVelocityY;
		if (!velocityComp.IsGrounded && y - lastCheckedVelocityY > 5f)
		{
			state.ConsecutiveJumps++;
			if (state.ConsecutiveJumps > 1)
			{
				Log.Warning($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: Infinite Jump/Air Jump Detected! Upward velocity spike in air. Count: {state.ConsecutiveJumps}");
				if (_world.CommandFrame > state.LastReportFrame_Jump + 60)
				{
					ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY = ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_VELOCITY>.Index) as ClientAntiCheatStateReliable_VELOCITY;
					clientAntiCheatStateReliable_VELOCITY.OnReset();
					clientAntiCheatStateReliable_VELOCITY.RequestFrame = GetWorld().CommandFrame;
					clientAntiCheatStateReliable_VELOCITY.PlayerEntityID = playerEntityID;
					clientAntiCheatStateReliable_VELOCITY.CheatData.ToPosition = transform.LogicPosition;
					clientAntiCheatStateReliable_VELOCITY.CheatData.DetailType = 1u;
					clientAntiCheatStateReliable_VELOCITY.CheatData.Value = y - lastCheckedVelocityY;
					ReliableEventUtil.ClientSendReliableEvent(GetWorld(), clientAntiCheatStateReliable_VELOCITY);
					state.LastReportFrame_Jump = _world.CommandFrame;
				}
			}
		}
		if (velocityComp.IsGrounded)
		{
			state.ConsecutiveJumps = 0u;
		}
	}

	private void DetectFlyHack(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, VelocityComponent velocityComp, TransformPositionComponent transform, AntiCheatSwitchSingletonComponent antiCheatSwitchSingletonComponent)
	{
		if (!antiCheatSwitchSingletonComponent.ENABLE_ANTICHEAT_CHECK_VELOCITY)
		{
			return;
		}
		if (velocityComp.IsGrounded)
		{
			state.TimeInAir = 0f;
			state.ConsecutiveJumps = 0u;
		}
		else
		{
			state.TimeInAir += GetWorld().ConstantCommandFrameInterval * (float)ExecuteFrameInterval;
		}
		if (state.TimeInAir > 10f)
		{
			state.MaxAirTimeExceededCount++;
			Log.Warning($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: Fly hack detected! Time in air: {state.TimeInAir:F2}s. Suspicion: {state.MaxAirTimeExceededCount}");
			if (_world.CommandFrame > state.LastReportFrame_Fly + 60)
			{
				if (!(ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_VELOCITY>.Index) is ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY))
				{
					return;
				}
				clientAntiCheatStateReliable_VELOCITY.OnReset();
				clientAntiCheatStateReliable_VELOCITY.RequestFrame = GetWorld().CommandFrame;
				clientAntiCheatStateReliable_VELOCITY.PlayerEntityID = playerEntityID;
				clientAntiCheatStateReliable_VELOCITY.CheatData.ToPosition = transform.LogicPosition;
				clientAntiCheatStateReliable_VELOCITY.CheatData.DetailType = 3u;
				clientAntiCheatStateReliable_VELOCITY.CheatData.Value = state.TimeInAir;
				ReliableEventUtil.ClientSendReliableEvent(GetWorld(), clientAntiCheatStateReliable_VELOCITY);
				state.LastReportFrame_Fly = _world.CommandFrame;
			}
		}
		else
		{
			state.MaxAirTimeExceededCount = math.max(0f, state.MaxAirTimeExceededCount - 0.5f);
		}
		if (velocityComp.IsGrounded || !(state.TimeInAir > 2f))
		{
			return;
		}
		float y = velocityComp.ActualVelocity.y;
		if (y > -1f && y < 1f && math.abs(velocityComp.ActualVelocity.x) < 0.1f && math.abs(velocityComp.ActualVelocity.z) < 0.1f)
		{
			Log.Warning($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: Fly Hack Suspected! Player is hovering in the air.");
			if (_world.CommandFrame > state.LastReportFrame_InAir + 60 && ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_VELOCITY>.Index) is ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY2)
			{
				clientAntiCheatStateReliable_VELOCITY2.OnReset();
				clientAntiCheatStateReliable_VELOCITY2.RequestFrame = GetWorld().CommandFrame;
				clientAntiCheatStateReliable_VELOCITY2.PlayerEntityID = playerEntityID;
				clientAntiCheatStateReliable_VELOCITY2.CheatData.ToPosition = transform.LogicPosition;
				clientAntiCheatStateReliable_VELOCITY2.CheatData.DetailType = 4u;
				ReliableEventUtil.ClientSendReliableEvent(GetWorld(), clientAntiCheatStateReliable_VELOCITY2);
				state.LastReportFrame_InAir = _world.CommandFrame;
			}
		}
	}

	private void DetectHighFrequencyInput(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, PlayerInputComponent input)
	{
		uint commandFrame = GetWorld().CommandFrame;
		if (input.IsStartJump)
		{
			if (state.LastJumpInputFrame == commandFrame - ExecuteFrameInterval)
			{
				Log.Warning($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: High frequency jump input detected!");
				if (_world.CommandFrame > state.LastReportFrame_InputJump + 60)
				{
					if (!(ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_INPUT>.Index) is ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT))
					{
						return;
					}
					clientAntiCheatStateReliable_INPUT.OnReset();
					clientAntiCheatStateReliable_INPUT.RequestFrame = GetWorld().CommandFrame;
					clientAntiCheatStateReliable_INPUT.PlayerEntityID = playerEntityID;
					clientAntiCheatStateReliable_INPUT.CheatData.DetailType = 1u;
					ReliableEventUtil.ClientSendReliableEvent(GetWorld(), clientAntiCheatStateReliable_INPUT);
					state.LastReportFrame_InputJump = _world.CommandFrame;
				}
			}
			state.LastJumpInputFrame = commandFrame;
		}
		if (!input.IsStartDash)
		{
			return;
		}
		if (state.LastDashInputFrame == commandFrame - ExecuteFrameInterval)
		{
			Log.Warning($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: High frequency dash input detected!");
			if (_world.CommandFrame > state.LastReportFrame_InputDash + 60)
			{
				if (!(ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_INPUT>.Index) is ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT2))
				{
					return;
				}
				clientAntiCheatStateReliable_INPUT2.OnReset();
				clientAntiCheatStateReliable_INPUT2.RequestFrame = GetWorld().CommandFrame;
				clientAntiCheatStateReliable_INPUT2.PlayerEntityID = playerEntityID;
				clientAntiCheatStateReliable_INPUT2.CheatData.DetailType = 2u;
				ReliableEventUtil.ClientSendReliableEvent(GetWorld(), clientAntiCheatStateReliable_INPUT2);
				state.LastReportFrame_InputDash = _world.CommandFrame;
			}
		}
		state.LastDashInputFrame = commandFrame;
	}

	private void DetectAimToggling(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, PlayerInputComponent input)
	{
		if (input.IsOpenAim || input.IsCloseAim)
		{
			float commandFrameTime = GetWorld().CommandFrameTime;
			if (commandFrameTime < state.LastAimToggleTime + 0.1f)
			{
				state.AimToggleSpikeCount++;
				Log.Warning($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: Aim toggle spam detected! Suspicion: {state.AimToggleSpikeCount}");
			}
			state.LastAimToggleTime = commandFrameTime;
		}
	}

	private void DetectSpeedHack(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, TransformPositionComponent transform, VelocityComponent velocityComp, AdditiveMovementComponent additiveVelocityComp, AntiCheatSwitchSingletonComponent antiCheatSwitchSingletonComponent)
	{
		if (!antiCheatSwitchSingletonComponent.ENABLE_ANTICHEAT_CHECK_VELOCITY)
		{
			return;
		}
		bool flag = false;
		uint commandFrame = GetWorld().CommandFrame;
		if (state.LastCheckedFrame == 0)
		{
			return;
		}
		bool flag2 = PawnUtil.IsAlive(roleEntity);
		if (!flag2)
		{
			return;
		}
		if (roleEntity.HasComponent<PendingTeleportComponent>())
		{
			if (!state.JustTeleported)
			{
				state.JustTeleported = true;
			}
			return;
		}
		if (state.JustTeleported)
		{
			state.JustTeleported = false;
			return;
		}
		float3 actualVelocity = velocityComp.ActualVelocity;
		float3 additiveVelocity = additiveVelocityComp.AdditiveVelocity;
		float num = (float)(commandFrame - state.LastCheckedFrame) * GetWorld().ConstantCommandFrameInterval;
		if (num <= 0f)
		{
			return;
		}
		float num2 = math.distance(transform.LogicPosition, state.LastCheckedPosition) / num;
		if (flag2 && !state.WasAlive)
		{
			flag = false;
			state.LastCheckedPosition = transform.LogicPosition;
			state.MaxSpeedExceededCount = 0f;
			return;
		}
		if (num2 > 36f)
		{
			float num3 = math.length(actualVelocity);
			float num4 = math.length(additiveVelocity);
			float num5 = num3 + num4;
			if (num5 > 30f)
			{
				state.MaxSpeedExceededCount++;
				Log.Error($"[AntiCheat]-> {playerEntityID}_{roleEntity?.ID}: Speed hack detected! Speed: {num2:F2} m/s. totalVLen:{num5:F2} m/s,Suspicion: {state.MaxSpeedExceededCount},ActualVelocity:{actualVelocity},AdditiveVelocity:{additiveVelocity}");
				flag = true;
				if (_world.CommandFrame > state.LastReportFrame_Velocity + 60)
				{
					if (!(ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_VELOCITY>.Index) is ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY))
					{
						return;
					}
					clientAntiCheatStateReliable_VELOCITY.OnReset();
					clientAntiCheatStateReliable_VELOCITY.CheatData.Frame = (clientAntiCheatStateReliable_VELOCITY.RequestFrame = GetWorld().CommandFrame);
					clientAntiCheatStateReliable_VELOCITY.PlayerEntityID = playerEntityID;
					clientAntiCheatStateReliable_VELOCITY.CheatData.DetailType = 2u;
					clientAntiCheatStateReliable_VELOCITY.CheatData.Value = num2;
					clientAntiCheatStateReliable_VELOCITY.CheatData.Velocity = actualVelocity;
					clientAntiCheatStateReliable_VELOCITY.CheatData.AdditiveVelocity = additiveVelocity;
					clientAntiCheatStateReliable_VELOCITY.CheatData.ToPosition = transform.LogicPosition;
					clientAntiCheatStateReliable_VELOCITY.CheatData.FromPosition = state.LastCheckedPosition;
					ReliableEventUtil.ClientSendReliableEvent(GetWorld(), clientAntiCheatStateReliable_VELOCITY);
					state.LastReportFrame_Velocity = _world.CommandFrame;
				}
			}
		}
		if (!flag)
		{
			state.MaxSpeedExceededCount = math.max(0f, state.MaxSpeedExceededCount - 0.5f);
		}
	}

	private void DetectWeaponFireRateHack(World world, uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, PlayerInputComponent currentInput, AntiCheatSwitchSingletonComponent antiCheatSwitchSingletonComponent)
	{
		if (!antiCheatSwitchSingletonComponent.ENABLE_ANTICHEAT_CHECK_WEAPON)
		{
			return;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(roleEntity, world);
		if (currentWeaponEntity == null)
		{
			state.ShotsFiredInWindow = 0u;
			state.FireRateCheckWindowStartTime = 0f;
		}
		else
		{
			if (WeaponStateUtil.GetWeaponIsReloadState(currentWeaponEntity) || WeaponStateUtil.GetIsOverheatState(currentWeaponEntity))
			{
				return;
			}
			AntiCheatParamLocalComponent singletonComponent = world.GetSingletonComponent<AntiCheatParamLocalComponent>(createNew: false);
			WeaponParamLocalComponent component = currentWeaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (singletonComponent == null || component == null)
			{
				return;
			}
			float commandFrameTime = world.CommandFrameTime;
			uint shotsThisFrame = singletonComponent.shotsThisFrame;
			if (shotsThisFrame != 0)
			{
				bool isNewFireOrWeapon = false;
				if (state.LastFireWeaponEntityID != currentWeaponEntity.ID || state.FireRateCheckWindowStartTime == 0f)
				{
					state.LastFireWeaponEntityID = currentWeaponEntity.ID;
					state.FireRateCheckWindowStartTime = commandFrameTime;
					state.ShotsFiredInWindow = 0u;
					state.FireRateViolationSuspicion = 0f;
					isNewFireOrWeapon = true;
				}
				state.ShotsFiredInWindow += shotsThisFrame;
				float minFireInterval = component.mCurFireInterval;
				CheckByFireInterval(world, playerEntityID, currentWeaponEntity, state, singletonComponent, minFireInterval, isNewFireOrWeapon);
			}
		}
	}

	private void CheckByFireInterval(World world, uint playerEntityID, Entity weaponEntity, LocalPlayerAntiCheatStateComponent state, AntiCheatParamLocalComponent wpParamLocalComp, float minFireInterval, bool isNewFireOrWeapon)
	{
		if (!(state.FireRateCheckWindowStartTime > 0f))
		{
			return;
		}
		if (state.FireRateCheckWindowStartFrame == 0)
		{
			state.FireRateCheckWindowStartFrame = CommandFrame;
		}
		uint iD = weaponEntity.ID;
		if (minFireInterval <= 0f)
		{
			return;
		}
		List<int> fireIndicesThisFrame = wpParamLocalComp.FireIndicesThisFrame;
		if (isNewFireOrWeapon && fireIndicesThisFrame != null)
		{
			state.FireIndicesInWindow.Clear();
		}
		if (fireIndicesThisFrame != null && fireIndicesThisFrame.Count > 0)
		{
			state.FireIndicesInWindow.AddRange(fireIndicesThisFrame);
			wpParamLocalComp.FireIndicesThisFrame.Clear();
		}
		float num = world.CommandFrameTime - state.FireRateCheckWindowStartTime;
		if (!(num >= 2f / 15f))
		{
			return;
		}
		if (state.ShotsFiredInWindow > 1)
		{
			float num2 = num / (float)(state.ShotsFiredInWindow - 1);
			float num3 = 0.9f;
			if (num2 < minFireInterval * num3)
			{
				state.FireRateViolationSuspicion++;
				if (state.FireRateViolationSuspicion >= 2f && _world.CommandFrame > state.LastReportFrame_Weapon + 60)
				{
					if (!(ReliableMsgManager.Alloc(ReliableEventIndex<ClientAntiCheatStateReliable_WEAPON>.Index) is ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON))
					{
						return;
					}
					clientAntiCheatStateReliable_WEAPON.CheatedFireIndices.Clear();
					clientAntiCheatStateReliable_WEAPON.CheatedFireIndices.AddRange(state.FireIndicesInWindow);
					state.FireIndicesInWindow.Clear();
					clientAntiCheatStateReliable_WEAPON.PlayerEntityID = playerEntityID;
					clientAntiCheatStateReliable_WEAPON.CheatData.Frame = (clientAntiCheatStateReliable_WEAPON.RequestFrame = world.CommandFrame);
					clientAntiCheatStateReliable_WEAPON.CheatData.DetailType = 1u;
					clientAntiCheatStateReliable_WEAPON.CheatData.WeaponID = iD;
					clientAntiCheatStateReliable_WEAPON.CheatData.WeaponEntityID = weaponEntity.ID;
					clientAntiCheatStateReliable_WEAPON.CheatData.MinFireInterval = minFireInterval;
					clientAntiCheatStateReliable_WEAPON.CheatData.AverageInterval = num2;
					clientAntiCheatStateReliable_WEAPON.CheatData.FireRateViolationSuspicion = state.FireRateViolationSuspicion;
					clientAntiCheatStateReliable_WEAPON.CheatData.CheatStartFrame = state.FireRateCheckWindowStartFrame;
					clientAntiCheatStateReliable_WEAPON.CheatData.ShotsFiredInWindow = state.ShotsFiredInWindow;
					clientAntiCheatStateReliable_WEAPON.CheatData.Value = state.FireRateViolationSuspicion;
					ReliableEventUtil.ClientSendReliableEvent(world, clientAntiCheatStateReliable_WEAPON);
					state.FireRateViolationSuspicion = 0f;
				}
			}
			else
			{
				state.FireRateViolationSuspicion = math.max(0f, state.FireRateViolationSuspicion - 1f);
				state.FireIndicesInWindow.Clear();
			}
		}
		state.FireRateCheckWindowStartTime = world.CommandFrameTime;
		state.FireRateCheckWindowStartFrame = 0u;
		state.ShotsFiredInWindow = 0u;
	}

	private void CheckByFireCD()
	{
	}

	private void Sub_UpdateAntiCheatState(uint playerEntityID, Entity roleEntity, LocalPlayerAntiCheatStateComponent state, TransformPositionComponent transform, VelocityComponent velocity, PlayerInputComponent currentInput)
	{
	}
}
