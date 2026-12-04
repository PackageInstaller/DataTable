using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class LocalPlayerInputSystem : MonoUpdateSystemBase<Game>, IPreExecuteSystem, ISystem
{
	private IMatcher playerInputMatcher = Matcher.AllOfTags(5)?.NoneOfTags(13);

	public override bool ExecuteInOBMode => false;

	public LocalPlayerInputSystem()
		: base((IMatcher)null)
	{
	}

	protected override bool ExecuteRollback()
	{
		return false;
	}

	public void PreExecute()
	{
		ClearRotationInput();
		ClearMovementInput();
		ClearAbilityInput();
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected && !PawnUtil.IsDisableInput(GetWorld()) && LevelUtils.CheckInOperPhase(GetWorld(), LevelUtils.GetMatchPhase(GetWorld())) && LevelUtils.CheckInOperLockTime(GetWorld()))
		{
			if (GetWorld().IsReplayRecrod())
			{
				PreReplayByRecord();
				return;
			}
			PreExecuteRotationInput();
			PreExecuteMovementInput();
			PreExecuteAbilityInput();
			PreExecuteHudInput();
			PreRecordPlayerInput();
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected && !PawnUtil.IsDisableInput(GetWorld()) && !GetWorld().IsReplayRecrod())
		{
			MonoUpdateCameraInput(deltaTime);
		}
	}

	private void PreReplayByRecord()
	{
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (PawnUtil.IsAlive(entity))
			{
				PlayerInputComponent moveInputComponent = entity.GetComponent<PlayerInputComponent, Game>();
				GetWorld().GetSingletonComponent<GameReplayComponent>().FrameRecords.MoveInputRecord.PushData(ref moveInputComponent);
			}
		}
	}

	private void PreRecordPlayerInput()
	{
		if (!GameRecordUtil.ClientRecordEnabled)
		{
			return;
		}
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (PawnUtil.IsAlive(entity))
			{
				PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
				GameRecordUtil.RecordPlayerMoveInput(GetWorld(), CommandFrame, component);
				break;
			}
		}
	}

	private void PreExecuteRotationInput()
	{
		float2 moveInputParam = GetWorld().GetService<IInputService>(EServiceType.Input).GetMoveInputParam(EInputParam.kRotationInput);
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (PawnUtil.IsAlive(entity))
			{
				entity.GetComponent<PlayerInputComponent, Game>().InputAxisRotate = moveInputParam;
				GetWorld().GetEntity(entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId);
			}
		}
	}

	private void PreExecuteMovementInput()
	{
		IInputService service = GetWorld().GetService<IInputService>(EServiceType.Input);
		float2 moveInputParam = service.GetMoveInputParam(EInputParam.kMovementInput);
		bool input = service.GetInput(EInputParam.kJumpBtnDownInput);
		bool input2 = service.GetInput(EInputParam.kCrouchInput);
		bool isStartDash = service.GetInput(EInputParam.kSprintBtnDownInput) || service.GetInput(EInputParam.kLAutoSprintBtnDownInput) || service.GetInput(EInputParam.kRAutoSprintBtnDownInput);
		bool isLAutoDash = service.GetInput(EInputParam.kLAutoSprintBtnUpInput) && moveInputParam.Equals(float2.zero);
		bool isRAutoDash = service.GetInput(EInputParam.kRAutoSprintBtnUpInput) && moveInputParam.Equals(float2.zero);
		bool input3 = service.GetInput(EInputParam.kAutoRunButtonUpInput);
		bool input4 = service.GetInput(EInputParam.kAutoRunButtonPressInput);
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (PawnUtil.IsAlive(entity))
			{
				PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
				component.InputAxisMove = moveInputParam;
				component.IsStartJump = input;
				component.IsCrouchInput = input2;
				component.IsStartDash = isStartDash;
				component.IsLAutoDash = isLAutoDash;
				component.IsRAutoDash = isRAutoDash;
				component.IsAutoRun = input3;
				component.IsGallop = input4;
			}
		}
	}

	private void PreExecuteAbilityInput()
	{
		World world = GetWorld();
		IInputService service = world.GetService<IInputService>(EServiceType.Input);
		bool input = service.GetInput(EInputParam.kBigSkillBtnDownInput);
		bool input2 = service.GetInput(EInputParam.kBigSkillBtnUpInput);
		bool input3 = service.GetInput(EInputParam.kBigSkillBtnPressInput);
		bool input4 = service.GetInput(EInputParam.kBigSkillCancelBtnDownInput);
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (!PawnUtil.IsAlive(entity))
			{
				continue;
			}
			PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
			Entity entity2 = PawnUtil.LocalRoleEntity(world);
			if (entity2 != null)
			{
				IAbilityCore abilitySlotAbility = AbilityUtils.GetAbilitySlotAbility(world, entity2.ID, EAbilitySlotType.BigSkill);
				AbilityInputHandler abilityInputHandler = AbilityUtils.GetAbilityInputHandler(world, entity2.ID, EAbilitySlotType.BigSkill);
				if (abilityInputHandler != null)
				{
					FRawAbilityInput inputInfo = new FRawAbilityInput(input, input2, input3, input4);
					FAbilityInputContext fAbilityInputContext = new FAbilityInputContext(abilitySlotAbility);
					component.BigSkillAbilityInputAction = abilityInputHandler.HandleInput(inputInfo, fAbilityInputContext);
				}
				component.isBigSkillAbilityBtnDown = input;
				component.isBigSkillAbilityBtnUp = input2;
				component.isBigSkillAbilityBtnPress = input3;
				component.isBigSkillAbilityCancel = input4;
			}
		}
	}

	private void PreExecuteHudInput()
	{
		GetWorld().GetService<IInputService>(EServiceType.Input).GetKey(EKeyCode.F1);
	}

	private void ClearRotationInput()
	{
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		for (int i = 0; i < entities.Length; i++)
		{
			PlayerInputComponent component = entities[i].GetComponent<PlayerInputComponent, Game>();
			if (component != null)
			{
				component.InputAxisRotate = 0;
			}
		}
	}

	private void ClearMovementInput()
	{
		float2 zero = float2.zero;
		bool isStartJump = false;
		bool isStartDash = false;
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		for (int i = 0; i < entities.Length; i++)
		{
			PlayerInputComponent component = entities[i].GetComponent<PlayerInputComponent, Game>();
			component.InputAxisMove = zero;
			component.IsStartJump = isStartJump;
			component.IsStartDash = isStartDash;
		}
	}

	private void ClearAbilityInput()
	{
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		for (int i = 0; i < entities.Length; i++)
		{
			PlayerInputComponent component = entities[i].GetComponent<PlayerInputComponent, Game>();
			component.isBigSkillAbilityBtnDown = false;
			component.isBigSkillAbilityBtnUp = false;
			component.isBigSkillAbilityBtnPress = false;
			component.isBigSkillAbilityCancel = false;
			component.BigSkillAbilityInputAction = EAbilityInputAction.None;
			component.SkillFPredictionKeys.Clear();
		}
	}

	private void MonoUpdateCameraInput(float deltaTime)
	{
		float2 moveInputParam = GetWorld().GetService<IInputService>(EServiceType.Input).GetMoveInputParam(EInputParam.kRotationInput);
		Entity[] entities = m_Context.GetEntities(playerInputMatcher);
		foreach (Entity entity in entities)
		{
			if (PawnUtil.IsAlive(entity))
			{
				entity.GetComponent<PlayerInputComponent, Game>().InputAxisRotate = moveInputParam;
				GetWorld().GetEntity(entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId).GetComponent<RotationTempInputComponent, Game>().AutoRotationTotalInput = float2.zero;
			}
		}
	}
}
