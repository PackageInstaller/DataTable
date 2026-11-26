using System;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadNPCComponent : PreloadComponent
{
	public WorldInstanceCreationData debugData;

	private Action<int, CancellationToken> m_OnComplete;

	private Action<int> m_OnCancel;

	private long m_CoroId;

	private const string AnimatorProfileKey = "animatorProfile";

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadNPCComponent";

	protected override EntityPreloadManager.EFrameActionTaskGroup frameActionTaskGroup => EntityPreloadManager.EFrameActionTaskGroup.createEntity;

	protected override int frameActionTaskWeight => 3;

	public override void OnReset()
	{
		base.OnReset();
		m_OnComplete = null;
		m_OnCancel = null;
	}

	public async UniTask PreloadSpawnNpc(int spawnId, int entityId, Action<CancellationToken> onComplete, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = entityId;
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnId);
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId);
			if (data2 == null)
			{
				MJLog.LogError(" 缺少unitId为 : {0} 的配置", data.resourceId);
			}
			PreloadFsm(EFsmConfigType.NpcFsmConfig, data2.fsmconfig);
			PreloadCharacterControlConfig(data2.characterControl[0]);
			PreloadModel(data2.model[0]);
			NPCAnimatorProfile profile = ResolveSpawnerAnimatorProfile(data);
			await PreloadAnimatorByProfile(data2.animatorConfig, profile, token, StateModeTypeMask.NPC3C);
			await Build(null, token);
			onComplete?.Invoke(token);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			MJLog.LogError("create world npc error: {0}, stack: {1}", ex2.Message, ex2.StackTrace);
		}
	}

	public async UniTask PreloadSpawnKiBoRingNpc(EntityManager.CreateKiBoRingNpcData data, int entityId, Action<CancellationToken> onComplete, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = entityId;
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnId);
			TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.resourceId);
			if (data3 == null)
			{
				MJLog.LogError(" 缺少unitId为 : {0} 的配置", data2.resourceId);
			}
			TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.unitPropertyId);
			if (data4 == null)
			{
				MJLog.LogError(" 缺少.unitPropertyId 为 : {0} 的配置", data.unitPropertyId);
			}
			if (string.IsNullOrEmpty(data.customAIPath))
			{
				PreloadGraph(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).kiboArenaBehaviorTree[0]);
			}
			else
			{
				PreloadGraph(data.customAIPath);
			}
			PreloadFsm(EFsmConfigType.NpcFsmConfig, data3.fsmconfig);
			PreloadCharacterControlConfig(data3.characterControl[0]);
			PreloadModel(data3.model[0]);
			NPCAnimatorProfile profile = ResolveSpawnerAnimatorProfile(data2);
			await PreloadAnimatorByProfile(data3.animatorConfig, profile, token, StateModeTypeMask.NPC3C);
			await Build(null, token);
			onComplete?.Invoke(token);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			MJLog.LogError("create KiboRingNPC error: {0}, stack: {1}", ex2.Message, ex2.StackTrace);
		}
	}

	public async UniTask Preload(int entityId, int unitId, EWorldObjectType worldObjectType, Action onStoreOver, CancellationToken? _token = null, NPCAnimatorProfile animatorProfile = NPCAnimatorProfile.Legacy)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		token.ThrowIfCancellationRequested();
		EntityID = entityId;
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		if (data == null)
		{
			MJLog.LogError("{0} 缺少unitId为 : {1} 的配置", EntityID, unitId);
		}
		if (WorldHelper.UseNPCFsm(worldObjectType))
		{
			PreloadFsm(EFsmConfigType.NpcFsmConfig, data.fsmconfig);
		}
		else
		{
			PreloadFsm(EFsmConfigType.FsmConfig, data.fsmconfig);
		}
		PreloadCharacterControlConfig(data.characterControl[0]);
		PreloadModel(data.model[0]);
		await PreloadAnimatorByProfile(data.animatorConfig, animatorProfile, token, StateModeTypeMask.NPC3C);
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}

	internal static NPCAnimatorProfile ResolveAnimatorProfile(TDWorldSpawner spawnerData, WorldInstanceCreationData creationData, int worldId)
	{
		if (creationData.guid > 0 && !creationData.dynamic)
		{
			TDWorldmap data = TDWorldmapTable.GetData(creationData.guid, worldId);
			if (data != null && data.expandParams != null && data.expandParams.TryGetValue("animatorProfile", out var value) && !string.IsNullOrEmpty(value))
			{
				return ParseAnimatorProfile(value, "worldmap", creationData.guid);
			}
		}
		return ResolveSpawnerAnimatorProfile(spawnerData);
	}

	internal static NPCAnimatorProfile ResolveSpawnerAnimatorProfile(TDWorldSpawner spawnerData)
	{
		if (spawnerData == null)
		{
			return NPCAnimatorProfile.Legacy;
		}
		return ParseAnimatorProfile(spawnerData.GetExpandParam("animatorProfile"), "spawner", spawnerData.id);
	}

	private static NPCAnimatorProfile ParseAnimatorProfile(string value, string source, int configId)
	{
		if (string.IsNullOrEmpty(value))
		{
			return NPCAnimatorProfile.Legacy;
		}
		if (int.TryParse(value, out var result) && Enum.IsDefined(typeof(NPCAnimatorProfile), result))
		{
			return (NPCAnimatorProfile)result;
		}
		return NPCAnimatorProfile.Legacy;
	}

	private static string GetAnimatorConfigPath(string[] animatorConfig, AnimatorControllerType type)
	{
		if (animatorConfig == null || type < AnimatorControllerType.CharacterPreviewerAnimationNameMap || (int)type >= animatorConfig.Length)
		{
			return string.Empty;
		}
		return animatorConfig[(int)type];
	}

	private async UniTask PreloadAnimatorByProfile(string[] animatorConfig, NPCAnimatorProfile profile, CancellationToken token, StateModeTypeMask modeTypeMask)
	{
		ResolveAnimatorPaths(animatorConfig, profile, out var controllerPath, out var timelinePath);
		PreloadAnimatorController(controllerPath, new PriorityData(modeTypeMask), new PriorityData(101, modeTypeMask));
		if (!string.IsNullOrEmpty(timelinePath))
		{
			await PreloadAnimatorTimeline(timelinePath, token, modeTypeMask);
		}
	}

	private static void ResolveAnimatorPaths(string[] animatorConfig, NPCAnimatorProfile profile, out string controllerPath, out string timelinePath)
	{
		if (profile != NPCAnimatorProfile.Legacy)
		{
			AnimatorControllerType type = ((profile != NPCAnimatorProfile.NPC) ? AnimatorControllerType.World : AnimatorControllerType.NPC);
			AnimatorControllerType type2 = ((profile == NPCAnimatorProfile.NPC) ? AnimatorControllerType.AnimatorTimelineNpc : AnimatorControllerType.AnimatorTimelineWorld);
			controllerPath = GetAnimatorConfigPath(animatorConfig, type);
			if (!string.IsNullOrEmpty(controllerPath) && AzurAssets.CheckLocationValid(controllerPath))
			{
				timelinePath = GetAnimatorConfigPath(animatorConfig, type2);
				if (string.IsNullOrEmpty(timelinePath) || !AzurAssets.CheckLocationValid(timelinePath))
				{
					timelinePath = string.Empty;
				}
				return;
			}
		}
		controllerPath = GetAnimatorConfigPath(animatorConfig, AnimatorControllerType.NPC);
		if (string.IsNullOrEmpty(controllerPath) || !AzurAssets.CheckLocationValid(controllerPath))
		{
			controllerPath = GetAnimatorConfigPath(animatorConfig, AnimatorControllerType.World);
		}
		timelinePath = GetAnimatorConfigPath(animatorConfig, AnimatorControllerType.AnimatorTimelineNpc);
		if (string.IsNullOrEmpty(timelinePath) || !AzurAssets.CheckLocationValid(timelinePath))
		{
			timelinePath = GetAnimatorConfigPath(animatorConfig, AnimatorControllerType.AnimatorTimelineWorld);
		}
	}

	[Obsolete]
	public async UniTask PreloadWorldNpc_Obsolete(int entityId, int unitId, EWorldObjectType worldObjectType, Action<int> onCancel, CancellationToken _token, bool highPriority = false)
	{
		EntityID = entityId;
		m_OnCancel = onCancel;
		await EPreloadWorldNpc_Obsolete(unitId, worldObjectType, highPriority, _token);
	}

	[Obsolete]
	public async UniTask EPreloadWorldNpc_Obsolete(int unitId, EWorldObjectType worldObjectType, bool highPriority = false, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		token.ThrowIfCancellationRequested();
		try
		{
			TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
			if (data == null)
			{
				MJLog.LogError("{0} 缺少unitId为 : {1} 的配置", EntityID, unitId);
			}
			if (worldObjectType == EWorldObjectType.Npc)
			{
				PreloadFsm(EFsmConfigType.NpcFsmConfig, data.fsmconfig);
			}
			else
			{
				PreloadFsm(EFsmConfigType.FsmConfig, data.fsmconfig);
			}
			PreloadCharacterControlConfig(data.characterControl[0]);
			PreloadModel(data.model[0]);
			if (AzurAssets.CheckLocationValid(data.animatorConfig[6]))
			{
				PreloadAnimatorController(data.animatorConfig[6], new PriorityData(StateModeTypeMask.NPC3C), new PriorityData(101, StateModeTypeMask.NPC3C));
			}
			else
			{
				PreloadAnimatorController(data.animatorConfig[1], new PriorityData(StateModeTypeMask.NPC3C), new PriorityData(101, StateModeTypeMask.NPC3C));
			}
			StateModeTypeMask modeTypeMask = StateModeTypeMask.NPC3C;
			if (!AzurAssets.CheckLocationValid(data.animatorConfig[9]))
			{
				await PreloadAnimatorTimeline(data.animatorConfig[4], token, modeTypeMask);
			}
			else
			{
				await PreloadAnimatorTimeline(data.animatorConfig[9], token, modeTypeMask);
			}
			await Build(null, token);
			BuildCallback(token);
		}
		catch (OperationCanceledException)
		{
			m_OnCancel?.Invoke(EntityID);
			throw;
		}
		catch (Exception ex2)
		{
			MJLog.LogError("create world npc error: {0}, stack: {1}", ex2.Message, ex2.StackTrace);
		}
	}

	private void BuildCallback(CancellationToken token)
	{
		m_OnComplete?.Invoke(EntityID, token);
	}
}
