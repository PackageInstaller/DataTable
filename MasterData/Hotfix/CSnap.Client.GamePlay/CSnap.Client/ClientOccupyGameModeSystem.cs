#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class ClientOccupyGameModeSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem, IExecuteSystem
{
	private IMatcher mMatcher;

	private OccupyGameModeComponent gameModeComponent;

	private uint? mDirectionIndex;

	private int teamMember1 = -1;

	private int teamMember2 = -1;

	private int lastOwnTeam = -1;

	private int fx_Scene_Occupy_Blue = 200008;

	private int fx_Scene_Occupy_White = 200009;

	private int fx_Scene_Occupy_Red = 200010;

	private readonly int fx_Scene_OccupyEffect_Blue = 200037;

	private readonly int fx_Scene_OccupyEffect_Red = 200038;

	private long vfxIndex = -1L;

	private TBVFXConfig _tbvfxConfig;

	private int localPlayerTeamId = -1;

	private bool syncMember;

	public void EnterState()
	{
		ParamReset();
		mMatcher = Matcher<Game>.AllOf<InteractNetDataComponent>().NoneOfTags(17, 18);
		World world = GetWorld();
		gameModeComponent = world.GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		InitializeGameModeComponent(world);
		Signals.Get<ReconnectBattleSignal>().AddListener(ReconnectSuccess);
	}

	private void ParamReset()
	{
		teamMember1 = -1;
		teamMember2 = -1;
		lastOwnTeam = -1;
		localPlayerTeamId = -1;
		syncMember = false;
		if (vfxIndex > 0)
		{
			VFXUtils.DeSpawnVFX(GetWorld(), vfxIndex);
		}
		vfxIndex = -1L;
	}

	private void ReconnectSuccess(bool success)
	{
		if (success)
		{
			ParamReset();
		}
	}

	private void InitializeGameModeComponent(World world)
	{
		Signals.Get<OnGetOccupyModeMemberSignal>().AddListener(OnReqTeamMemberCount);
		_tbvfxConfig = PbConfigManager.GetTables().TBVFXConfig;
		TbGameConst tbGameConst = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst;
		if (gameModeComponent == null)
		{
			Log.Error("[OccupyModeBarPanelController] OccupyGameModeComponent 不存在，是否是模式错误？");
		}
		else
		{
			gameModeComponent.SetTableConfig(tbGameConst.Get(60014).IntArray, tbGameConst.Get(60015).IntData, tbGameConst.Get(60016).FloatData, tbGameConst.Get(60017).IntData, tbGameConst.Get(60018).IntData, tbGameConst.Get(60019).IntData, tbGameConst.Get(60020).FloatData, tbGameConst.Get(60021).IntData, tbGameConst.Get(61001).FloatArray, tbGameConst.Get(61002).FloatArray);
		}
	}

	public void LeaveState()
	{
		gameModeComponent = null;
		if (mDirectionIndex.HasValue)
		{
			World world = GetWorld();
			world.GetService<IDirectionGuideService>("DirectionGuideService").RemoveDirectionGuideByIndex(world, mDirectionIndex.Value);
			mDirectionIndex = null;
		}
		Signals.Get<OnGetOccupyModeMemberSignal>().RemoveListener(OnReqTeamMemberCount);
		ParamReset();
		Signals.Get<ReconnectBattleSignal>().RemoveListener(ReconnectSuccess);
	}

	public void Execute()
	{
		if (gameModeComponent == null)
		{
			return;
		}
		World world = GetWorld();
		Entity[] entities = GetContext<Game>().GetEntities(mMatcher);
		if (localPlayerTeamId <= 0)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				localPlayerTeamId = (int)TeamUtils.GetTeamGroupId(world, entity);
			}
		}
		Entity[] array = entities;
		foreach (Entity entity2 in array)
		{
			if (PawnUtil.GetCombatActor<CombatActorInteract>(entity2).CheckSubLogicType(EInteractTypeEnum.OccupyTrigger))
			{
				if (vfxIndex <= 0 && lastOwnTeam == -1)
				{
					vfxIndex = CreateVfx(fx_Scene_Occupy_White, entity2);
				}
				uint? num = mDirectionIndex;
				if (!num.HasValue || num.GetValueOrDefault() == 0)
				{
					IDirectionGuideService service = world.GetService<IDirectionGuideService>("DirectionGuideService");
					DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
					{
						NavigationId = 3011,
						LevelType = EDirectionGuideLevelType.Interact,
						TargetEntityId = entity2.ID
					};
					mDirectionIndex = service.AddDirectionGuide(world, ref _spawnData)?.Index;
				}
				float commandFrameTime = world.CommandFrameTime;
				float num2 = gameModeComponent.ProgressUnlockTimeStamp - commandFrameTime;
				if (!(gameModeComponent.ProgressUnlockTimeStamp > 0f) || !(num2 > 0f))
				{
					ExecuteEntity(world, entity2);
					break;
				}
			}
		}
	}

	private void ExecuteEntity(World world, Entity interactEntity)
	{
		BoundaryListenerComponent component = interactEntity.GetComponent<BoundaryListenerComponent>();
		int num = 0;
		int num2 = 0;
		foreach (uint inBoundary in component.InBoundaryList)
		{
			Entity entity = world.GetEntity(inBoundary);
			if (!TeamUtils.CheckFactionCamp(world, entity, ECamp.Player) || GamePlayStaticUtils.CheckIsVisualPlayerRole(world, entity))
			{
				if (TeamUtils.GetTeamGroupId(world, inBoundary) == 1)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		if (syncMember || num != teamMember1 || num2 != teamMember2)
		{
			syncMember = false;
			teamMember1 = num;
			teamMember2 = num2;
			Signals.Get<OccupyModeMemberChangeSignal>().Dispatch(teamMember1, teamMember2);
		}
		if (gameModeComponent.OwnedTeamGroupId != lastOwnTeam)
		{
			if (vfxIndex > 0)
			{
				VFXUtils.DeSpawnVFX(GetWorld(), vfxIndex);
			}
			if (gameModeComponent.OwnedTeamGroupId == localPlayerTeamId)
			{
				vfxIndex = CreateVfx(fx_Scene_Occupy_Blue, interactEntity);
				CreateVfx(fx_Scene_OccupyEffect_Blue, interactEntity);
			}
			else
			{
				vfxIndex = CreateVfx(fx_Scene_Occupy_Red, interactEntity);
				CreateVfx(fx_Scene_OccupyEffect_Red, interactEntity);
			}
			lastOwnTeam = gameModeComponent.OwnedTeamGroupId;
		}
	}

	public long CreateVfx(int realEffId, Entity entity)
	{
		TPSBaseEntityActor entityActor = GetWorld().GetEntityActor<TPSBaseEntityActor>(entity);
		if (_tbvfxConfig != null)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = realEffId;
			oneObject.Position = entityActor.transform.position.ToFloat3();
			oneObject.Rotation = (entityActor.transform.rotation.eulerAngles * (MathF.PI / 180f)).ToQuaternion();
			oneObject.SpawnerEntityId = entity.ID;
			InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
			oneObject.Scale = component.Scale * component.EffectScaleRatio;
			return VFXUtils.SpawnAsyncVFX(GetWorld(), oneObject);
		}
		return -1L;
	}

	private void OnReqTeamMemberCount()
	{
		syncMember = true;
	}
}
