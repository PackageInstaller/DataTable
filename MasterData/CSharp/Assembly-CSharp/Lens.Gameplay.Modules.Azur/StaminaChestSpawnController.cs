using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class StaminaChestSpawnController
{
	private static readonly Dictionary<uint, StaminaChestSpawnContext> s_Pending = new Dictionary<uint, StaminaChestSpawnContext>();

	private static bool s_IsInitialized;

	private static Func<bool> s_ShouldSkipPerformance;

	private const float DEFAULT_TIMEOUT_SEC = 30f;

	public static void Init(Func<bool> shouldSkipPerformance)
	{
		if (!s_IsInitialized)
		{
			s_ShouldSkipPerformance = shouldSkipPerformance;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStaminaChestSpawnComplete, OnSpawnComplete);
			s_IsInitialized = true;
		}
	}

	public static void Dispose()
	{
		if (s_IsInitialized)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStaminaChestSpawnComplete, OnSpawnComplete);
			CancelAll();
			s_ShouldSkipPerformance = null;
			s_IsInitialized = false;
		}
	}

	public static bool IsSpawning(uint boxId)
	{
		return s_Pending.ContainsKey(boxId);
	}

	public static void Spawn(StaminaChestData data, Action onComplete, bool playPerformance = true)
	{
		if (data == null || onComplete == null)
		{
			return;
		}
		uint boxId = data.boxId;
		if (s_Pending.ContainsKey(boxId))
		{
			return;
		}
		int blueprint = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData((int)boxId).blueprint;
		if (blueprint > 0 && playPerformance)
		{
			Func<bool> func = s_ShouldSkipPerformance;
			if (func == null || !func())
			{
				if (TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(blueprint) == null)
				{
					MJLog.LogError("[{0}] spawnBlueprintId={1} 在 world_blueprint 中不存在，fallback 直接创建", boxId, blueprint, ELogModule.StaminaChest);
					onComplete();
				}
				else
				{
					BlueprintSpawn(data, blueprint, onComplete);
				}
				return;
			}
		}
		onComplete();
	}

	public static void Cancel(uint boxId)
	{
		if (s_Pending.TryGetValue(boxId, out var value))
		{
			value.isCancelled = true;
			CleanupContext(value, invokeComplete: false);
			s_Pending.Remove(boxId);
		}
	}

	public static void CancelAll()
	{
		if (s_Pending.Count == 0)
		{
			return;
		}
		List<StaminaChestSpawnContext> list = new List<StaminaChestSpawnContext>(s_Pending.Count);
		foreach (KeyValuePair<uint, StaminaChestSpawnContext> item in s_Pending)
		{
			list.Add(item.Value);
		}
		s_Pending.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			StaminaChestSpawnContext staminaChestSpawnContext = list.get_Item(i);
			staminaChestSpawnContext.isCancelled = true;
			CleanupContext(staminaChestSpawnContext, invokeComplete: false);
		}
	}

	private static void BlueprintSpawn(StaminaChestData data, int blueprintId, Action onComplete)
	{
		uint boxId = data.boxId;
		GameObject gameObject = new GameObject($"StaminaChestSpawn-{boxId}");
		TryAlignAttachGoToChestWorldTransform(gameObject.transform, data);
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetConfigId(blueprintId);
		azurFlowGraphOwnerCreateData.SetAttachObj(gameObject);
		StaminaChestSpawnContext ctx = new StaminaChestSpawnContext
		{
			boxId = boxId,
			onComplete = onComplete,
			attachGo = gameObject
		};
		azurFlowGraphOwnerCreateData.SetDeserializeCallback(() =>
		{
			if (!ctx.isCancelled)
			{
				InjectBlackboardParams(ctx.graphOwnerRid, data);
			}
		});
		azurFlowGraphOwnerCreateData.SetInitSuccessCallback(() =>
		{
			if (!ctx.isCancelled)
			{
				float timeoutSec = GetTimeoutSec();
				AzurWorld.GraphOwnerMgr.StartGraphOwner(ctx.graphOwnerRid);
				ctx.updateTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
				{
					OnTickGraphUpdate(boxId, deltaTime);
				}, 0f);
				ctx.timeoutTimerId = TimerMgr.instance.Once((float _) =>
				{
					OnTimeout(boxId);
				}, timeoutSec);
			}
		});
		azurFlowGraphOwnerCreateData.SetFinishCallback((bool success) =>
		{
			OnGraphFinished(boxId, success);
		});
		if (!AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out ctx.graphOwnerRid))
		{
			MJLog.LogError("[{0}] CreateAzurGraphOwner 失败，fallback 直接创建", boxId, ELogModule.StaminaChest);
			azurFlowGraphOwnerCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
			UnityEngine.Object.Destroy(gameObject);
			onComplete();
		}
		else
		{
			azurFlowGraphOwnerCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
			s_Pending.Add(boxId, ctx);
		}
	}

	private static void InjectBlackboardParams(int graphOwnerRid, StaminaChestData data)
	{
		GraphOwnerSetParamData data2 = new GraphOwnerSetParamData
		{
			intParamDict = new Dictionary<string, int>
			{
				["boxId"] = (int)data.boxId,
				["worldGuid"] = data.worldGuid,
				["sceneId"] = data.sceneId,
				["durationTime"] = data.durationTime
			},
			boolParamDict = new Dictionary<string, bool> { ["isDynamicObj"] = data.isDynamicObj },
			stringParamDict = new Dictionary<string, string> { ["finishTime"] = data.finishTime.ToString() },
			floatParamDict = new Dictionary<string, float>()
		};
		AzurWorld.GraphOwnerMgr.SetGraphOwnerParam(graphOwnerRid, data2);
	}

	private static void TryAlignAttachGoToChestWorldTransform(Transform attachTransform, StaminaChestData data)
	{
		if (data != null && data.worldGuid != 0 && data.sceneId != 0)
		{
			TDWorldmap data2 = TDWorldmapTable.GetData(data.worldGuid, data.sceneId);
			if (data2.rowOffset != 0)
			{
				attachTransform.position = data2.Position;
				attachTransform.rotation = data2.Rotation;
			}
		}
	}

	private static float GetTimeoutSec()
	{
		TDGame data = TDGameTable.GetData("STAMINA_CHEST_SPAWN_PERFORMANCE_TIMEOUT");
		if (data.rowOffset != 0 && data.floatVal > 0f)
		{
			return data.floatVal;
		}
		return 30f;
	}

	private static void OnSpawnComplete(EWorldEvent id, VarList args)
	{
		int key = args.GetInt(0);
		if (s_Pending.TryGetValue((uint)key, out var value))
		{
			InvokeCreateBoxEntity(value);
		}
	}

	private static void OnTickGraphUpdate(uint boxId, float deltaTime)
	{
		if (s_Pending.TryGetValue(boxId, out var value) && value.graphOwnerRid > 0)
		{
			AzurWorld.GraphOwnerMgr.Update(value.graphOwnerRid, deltaTime);
		}
	}

	private static void OnTimeout(uint boxId)
	{
		if (s_Pending.TryGetValue(boxId, out var value))
		{
			FinishSpawnPerformance(value, fallbackCreateIfNeeded: true);
		}
	}

	private static void OnGraphFinished(uint boxId, bool success)
	{
		if (s_Pending.TryGetValue(boxId, out var value))
		{
			FinishSpawnPerformance(value, fallbackCreateIfNeeded: true);
		}
	}

	private static void InvokeCreateBoxEntity(StaminaChestSpawnContext ctx)
	{
		if (!ctx.isInvoked)
		{
			ctx.isInvoked = true;
			ctx.onComplete?.Invoke();
		}
	}

	private static void FinishSpawnPerformance(StaminaChestSpawnContext ctx, bool fallbackCreateIfNeeded)
	{
		if (fallbackCreateIfNeeded && !ctx.isInvoked)
		{
			ctx.isInvoked = true;
			ctx.onComplete?.Invoke();
		}
		CleanupContext(ctx, invokeComplete: false);
		s_Pending.Remove(ctx.boxId);
		MultipleCampaignRewardComponent.RefreshRewardStage();
	}

	private static void CleanupContext(StaminaChestSpawnContext ctx, bool invokeComplete)
	{
		if (ctx.updateTimerId > 0)
		{
			TimerMgr.instance.Stop(ctx.updateTimerId);
			ctx.updateTimerId = 0;
		}
		if (ctx.timeoutTimerId > 0)
		{
			TimerMgr.instance.Stop(ctx.timeoutTimerId);
			ctx.timeoutTimerId = 0;
		}
		if (ctx.graphOwnerRid > 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(ctx.graphOwnerRid);
			ctx.graphOwnerRid = 0;
		}
		if (ctx.attachGo != null)
		{
			UnityEngine.Object.Destroy(ctx.attachGo);
			ctx.attachGo = null;
		}
		if (invokeComplete)
		{
			ctx.onComplete?.Invoke();
		}
	}

	private static string FormatPendingBoxIds()
	{
		if (s_Pending.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<uint, StaminaChestSpawnContext> item in s_Pending)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(item.Key);
		}
		return stringBuilder.ToString();
	}
}
