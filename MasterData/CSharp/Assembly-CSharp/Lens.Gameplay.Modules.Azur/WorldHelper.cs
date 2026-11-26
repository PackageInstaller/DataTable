using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.Story.NpcDialog;
using Lens.Gameplay.Setting;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using Lens.Gameplay.UI.worldExplore;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.Azur;

public static class WorldHelper
{
	public struct EntityInOutParams
	{
		public bool IsShow;

		public bool IsDestroy;

		public EEntityHideSource Source;

		public Action OnComplete;

		public Action<int> OnCompleteWithEntityId;

		public EntityHandle EntityHandle;

		public ETransmitType FadeType;
	}

	private class EntityInOutCallbackState
	{
		public EntityInOutParams Param;

		public bool Completed;

		public bool Cancelled;

		public uint FallbackInvokeHandleId;
	}

	private struct WorldNpcInOutParams
	{
		public bool IsShow;

		public EEntityHideSource Source;

		public Action OnComplete;

		public Action<int, int> OnCompleteWithWorldMapId;

		public int MapId;

		public int WorldNpcWorldMapId;

		public ETransmitType FadeType;
	}

	private static Action<EntityInOutParams> s_OnEntityInOutComplete;

	private static Action<EntityInOutParams> s_OnEntityInOutCancel;

	private const uint EntityInOutCallbackHandleMask = 2147483648u;

	private const float EntityInOutCallbackFallbackExtraTime = 5f;

	private static uint s_EntityInOutCallbackHandleSeed;

	private static readonly Dictionary<uint, EntityInOutCallbackState> s_EntityInOutCallbackStates = new Dictionary<uint, EntityInOutCallbackState>();

	private static readonly HashSet<ulong> TaskStoryResetToHomeSuppressedGroupIds = new HashSet<ulong>();

	private static HashSet<EForbidBattleSourceType> s_ForbidBattleSourceTypeHashSet = new HashSet<EForbidBattleSourceType>();

	private static Action<WorldNpcInOutParams> s_OnWorldNpcInOutComplete;

	private static Action<WorldNpcInOutParams> s_OnWorldNpcInOutCancel;

	public static EEntityType GetEntityTypeByWorldType(EWorldObjectType objType)
	{
		switch (objType)
		{
		case EWorldObjectType.BreakableItem:
		case EWorldObjectType.PlayableBreakableItem:
			return EEntityType.BreakableItem;
		case EWorldObjectType.PuzzleItem:
		case EWorldObjectType.PuzzleChestItem:
		case EWorldObjectType.PetPuzzleAttrItem:
		case EWorldObjectType.PetPuzzleTalkItem:
		case EWorldObjectType.Wumi:
			return EEntityType.PuzzleItem;
		case EWorldObjectType.Npc:
		case EWorldObjectType.NpcKiBo:
		case EWorldObjectType.PopperPartySpeedFlower:
		case EWorldObjectType.PopperPartyVoltDoll:
		case EWorldObjectType.PopperPartyLavaArmadillo:
		case EWorldObjectType.PopperPartyWildBoarBoss:
		case EWorldObjectType.GuideNavigator:
		case EWorldObjectType.HomeStrollRole:
		case EWorldObjectType.HomeDormRole:
			return EEntityType.NPC;
		case EWorldObjectType.Item:
		case EWorldObjectType.RepairItem:
		case EWorldObjectType.PlatformItem:
		case EWorldObjectType.RepairVehicleItem:
		case EWorldObjectType.TransferPointSmall:
		case EWorldObjectType.Chest:
		case EWorldObjectType.KiboEgg:
		case EWorldObjectType.ChestWooden:
		case EWorldObjectType.ChestSilver:
		case EWorldObjectType.ChestIron:
		case EWorldObjectType.ChestGold:
		case EWorldObjectType.Oculus:
		case EWorldObjectType.CommonAirWall:
		case EWorldObjectType.WeeklyBossEntrance:
		case EWorldObjectType.FishingPoint:
		case EWorldObjectType.RebornDoor:
			return EEntityType.WorldItem;
		case EWorldObjectType.VehicleItem:
			return EEntityType.VehicleItem;
		case EWorldObjectType.HomeTerrain:
			return EEntityType.DynaTerrain;
		case EWorldObjectType.MoveVehicleItem:
			return EEntityType.MoveVehicleItem;
		default:
			return EEntityType.None;
		}
	}

	public static void GetRewardData(Rewards rewards, List<WorldRewardData> rewardList)
	{
		CommonPool<WorldRewardData> commonPool = CommonPool<WorldRewardData>.CreateInstance();
		if (rewards != null && rewardList != null && commonPool != null)
		{
			for (int i = 0; i < rewardList.Count; i++)
			{
				rewardList.get_Item(i).Reset2Cache();
				commonPool.Recycle(rewardList.get_Item(i));
			}
			rewardList.Clear();
			for (int j = 0; j < rewards.rewards.Count; j++)
			{
				Protocal.Cs.CommonItem commonItem = rewards.rewards.get_Item(j);
				WorldRewardData worldRewardData = commonPool.Get();
				worldRewardData.itemId = (int)commonItem.itemid;
				worldRewardData.itemType = (int)commonItem.itemtype;
				worldRewardData.itemNum = (int)commonItem.itemnum;
				worldRewardData.deadTime = (int)commonItem.deadtime;
				worldRewardData.guid = commonItem.guid;
				worldRewardData.ext = commonItem.exts;
				rewardList.Add(worldRewardData);
			}
		}
	}

	public static bool EntityIsWorldItem(EEntityType type)
	{
		if ((uint)(type - 32) <= 2u || (uint)(type - 36) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool BindPlayableWorldAI(BehaviourTreeOwner owner, int aiId, PlayableConfig config, EntityHandle entityHandle = null, IGraphTarget target = null, Graph.UpdateMode mode = Graph.UpdateMode.Manual)
	{
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(aiId);
		if (data == null)
		{
			return false;
		}
		string path = data.GetPath();
		if (string.IsNullOrEmpty(path))
		{
			MJLog.LogError(StringTool.Format("行为树配置数据 {0} 没有配置行为树文件", aiId));
			return false;
		}
		owner.updateMode = mode;
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<BehaviourTree>(path, EAssetOperationModule.None);
		BehaviourTree asset = assetOperation.GetAsset<BehaviourTree>();
		asset.AIId = aiId;
		owner.graph = asset;
		owner.entityHandle = entityHandle;
		owner.graphTarget = target;
		owner.firstActivation = GraphOwner.FirstActivation.Async;
		owner.disableAction = GraphOwner.DisableAction.PauseBehaviour;
		GraphHelper.SetPlayableAIParamData(config, data, owner);
		owner.Initialize();
		assetOperation.Dispose();
		return true;
	}

	public static int GetSubTreeId(int aiId, int nodeId)
	{
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(aiId);
		if (data != null && data.TryGetSubTreesValue(nodeId, out var value))
		{
			return value;
		}
		return 0;
	}

	[BlackList]
	public static void ShowBubbleMsg(EntityHandle entityHandle, int textId, float duration = 3f, int configId = 20013, bool force = true)
	{
		if (entityHandle == null || !entityHandle.IsValid() || !AzurWorld.visbleMgr.IsEntityVisible(entityHandle))
		{
			return;
		}
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity == null || textId <= 0)
		{
			return;
		}
		if (duration < 0.01f)
		{
			duration = 3f;
		}
		TDWorldText data = TDBaseTable<TDWorldTextTable, TDWorldText, int>.GetData(textId);
		if (!(data != null) || !(duration > 0f))
		{
			return;
		}
		PlayBubbleVoice(data);
		if (TryPlayWorldUnitBubbleMessage(entity, data.text.value, force, configId, duration))
		{
			return;
		}
		BubbleMsgToken bubbleMsgToken = ClassManager.Get<BubbleMsgToken>();
		bubbleMsgToken.text = PoolManager.Instance.FastGet<FormatLangString>();
		bubbleMsgToken.duration = duration;
		bubbleMsgToken.forceReplace = force;
		bubbleMsgToken.text.SetLangString(data.text);
		AttachInfo attachInfo = new AttachInfo
		{
			Target = entity.transform.GetRawTransform()
		};
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(entity.data));
		if (data2.id > 0)
		{
			attachInfo.PosOffset = new Vector4(data2.GetBloodBarPos().get_Item(0), (data2.GetBloodBarPos().get_Item(1) > 0f) ? data2.GetBloodBarPos().get_Item(1) : 1.65f, data2.GetBloodBarPos().get_Item(2), (data2.GetBloodBarPos().Count > 3) ? data2.GetBloodBarPos().get_Item(3) : 0f);
			attachInfo.Target = entity.model.GetTransform(data2.bloodBarNode);
		}
		else
		{
			TDWorldSpawner data3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(entity.worldData.spawnerId);
			if (data3 != null)
			{
				attachInfo.PosOffset = new Vector3(0f, data3.objHeight, 0f);
			}
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.MsgBubble);
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)bubbleMsgToken);
		commonArgs.SetValue("configId", configId);
		commonArgs.SetValue("register", value: true);
		entity.Transmit(ETransmitType.RefreshHUD, commonArgs);
		commonArgs.Free();
		TimerMgr.instance.Once((float d) =>
		{
			CommonArgs commonArgs2 = PoolManager.Instance.FastGet<CommonArgs>();
			commonArgs2.SetValue("hudType", WorldHudDefine.EWorldHudType.MsgBubble);
			entity.Transmit(ETransmitType.UnRegisterHud, commonArgs2);
		}, duration);
	}

	private static bool TryPlayWorldUnitBubbleMessage(WorldEntity entity, string message, bool force, int configId, float duration)
	{
		if (entity.worldData.worldType != EWorldObjectType.Npc || entity.worldData.worldUnitId == 0L)
		{
			return false;
		}
		return AzurWorld.worldUnitMgr.GetWorldUnit(entity.worldData.worldUnitId)?.HUDComponent.PlayMessage(new HUD2MessageOptions(message, force, configId, duration)) ?? false;
	}

	private static bool TryStopWorldUnitBubbleMessage(WorldEntity entity)
	{
		if (entity.worldData.worldType != EWorldObjectType.Npc || entity.worldData.worldUnitId == 0L)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(entity.worldData.worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		worldUnit.HUDComponent.StopMessage();
		return true;
	}

	public static void HideBubbleMsg(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
			if (entity != null && !TryStopWorldUnitBubbleMessage(entity) && AzurWorld.visbleMgr.IsEntityVisible(entityHandle))
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.MsgBubble);
				entity.Transmit(ETransmitType.UnRegisterHud, commonArgs);
				commonArgs.Free();
			}
		}
	}

	private static void PlayBubbleVoice(TDWorldText msgCfg)
	{
		if (!string.IsNullOrEmpty(msgCfg.voiceEventId))
		{
			EVoiceNpcType voiceNpcType = (EVoiceNpcType)msgCfg.voiceNpcType;
			if (voiceNpcType == EVoiceNpcType.WorldNpc || voiceNpcType == EVoiceNpcType.TaskNpc)
			{
				GameObject voiceNpcGameObject = StoryRuntimeHelper.GetVoiceNpcGameObject(voiceNpcType, msgCfg.voiceNpcId);
				AudioManager.Play(msgCfg.voiceEventId, voiceNpcGameObject);
			}
		}
	}

	public static void ShowExpHud(EntityHandle entityHandler, int lastLevel, int lastExp, int curLevel, int curExp)
	{
		AliveEntity aliveEntity = entityHandler?.GetEntity<AliveEntity>();
		if (aliveEntity == null || lastLevel <= 0 || lastExp < 0 || EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>() != aliveEntity || !aliveEntity.data.active)
		{
			return;
		}
		int num = 0;
		for (int i = lastLevel; i < curLevel; i++)
		{
			TDHeroLevel data = TDBaseTable<TDHeroLevelTable, TDHeroLevel, int>.GetData(i);
			if (data != null)
			{
				num += data.exp;
			}
		}
		num = num + curExp - lastExp;
		if (num <= 0)
		{
			return;
		}
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroExp);
		aliveEntity.Transmit(ETransmitType.RegisterCustomHud, commonArgs);
		using CommonArgs commonArgs2 = ClassManager.Get<CommonArgs>();
		EntityCommonToken entityCommonToken = ClassManager.Get<EntityCommonToken>();
		entityCommonToken.owner = entityHandler;
		entityCommonToken.floatValue = num;
		commonArgs2.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroExp);
		commonArgs2.SetValue("userToken", entityCommonToken);
		aliveEntity.Transmit(ETransmitType.RefreshHUD, commonArgs2);
	}

	public static void ShowFavorHud(EntityHandle entityHandler, int lastLevel, int lastExp, int curLevel, int curExp)
	{
		AliveEntity aliveEntity = entityHandler?.GetEntity<AliveEntity>();
		if (aliveEntity == null || lastExp < 0 || EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>() != aliveEntity || !aliveEntity.data.active)
		{
			return;
		}
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroFavor);
		aliveEntity.Transmit(ETransmitType.RegisterCustomHud, commonArgs);
		using CommonArgs commonArgs2 = ClassManager.Get<CommonArgs>();
		EntityCommonToken entityCommonToken = ClassManager.Get<EntityCommonToken>();
		entityCommonToken.owner = entityHandler;
		commonArgs2.SetValue("hudType", WorldHudDefine.EWorldHudType.HeroFavor);
		commonArgs2.SetValue("userToken", entityCommonToken);
		aliveEntity.Transmit(ETransmitType.RefreshHUD, commonArgs2);
	}

	public static void ShowEntityTips(EntityHandle entity, bool show, EntityTipConst.EShowSource source, float duration = 9999999f, int overrideId = -1)
	{
		if (entity != null)
		{
			if (show)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("ShowSource", source);
				commonArgs.SetValue("Duration", duration);
				commonArgs.SetValue("OverrideId", overrideId);
				entity.entity?.Transmit(ETransmitType.ShowEntityTips, commonArgs);
				commonArgs.Free();
			}
			else
			{
				CommonArgs commonArgs2 = ClassManager.Get<CommonArgs>();
				commonArgs2.SetValue("ShowSource", source);
				entity.entity?.Transmit(ETransmitType.CloseEntityTips, commonArgs2);
				commonArgs2.Free();
			}
		}
	}

	public static void ShowShieldBar(EntityHandle entity, bool show, int elementId)
	{
		if (entity != null)
		{
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("ShowSource", show);
			entity.entity?.Transmit(ETransmitType.ShieldHPChange, commonArgs);
			commonArgs.Free();
		}
	}

	public static Vector3 GetWorldNpcBornPos(int worldMapId, int sceneId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data == null)
		{
			return default;
		}
		return AzurWorld.STPMgr.FindNpcRelatedStp(worldMapId, sceneId)?.Position ?? data.Position;
	}

	public static EWorldObjectType GetWorldObjectType(int worldMapId, int sceneId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data == null)
		{
			return EWorldObjectType.None;
		}
		return TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId).ObjectType;
	}

	public static bool IsMainHero(int heroCfgId)
	{
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		if (heroCfgId != num)
		{
			return heroCfgId == num2;
		}
		return true;
	}

	public static float GetSqrDistanceToMainPlayerXZ(Vector3 pos)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return -1f;
		}
		Vector3 position = aliveEntity.data.GetPosition();
		float num = pos.x - position.x;
		float num2 = pos.z - position.z;
		return num * num + num2 * num2;
	}

	public static string SafeFormat(this string format, params object[] args)
	{
		string result = format;
		try
		{
			result = string.Format(format, args);
		}
		catch (Exception ex)
		{
			MJLog.LogError("{0}{1}", ex.Message, ex.StackTrace);
		}
		return result;
	}

	public static void DeepCopy<T>(List<List<T>> srcList, ref List<List<T>> tarList)
	{
		if (srcList == null)
		{
			return;
		}
		if (tarList == null)
		{
			tarList = new List<List<T>>();
		}
		for (int i = 0; i < srcList.Count; i++)
		{
			List<T> list = tarList.SafeGetDataSlient(i);
			if (list == null)
			{
				list = new List<T>();
				tarList.Add(list);
			}
			List<T> list2 = srcList.SafeGetDataSlient(i);
			for (int j = 0; j < list2.Count; j++)
			{
				list.Add(list2.get_Item(j));
			}
		}
	}

	public static bool IsInRange(Transform src, Transform tar, float dist, float angle = 360f)
	{
		if (null == src || null == tar)
		{
			return false;
		}
		return IsInRange(src.forward, src.position, tar.position, dist, angle);
	}

	public static bool IsInRange(Vector3 srcPos, Vector3 tarPos, float dist)
	{
		return IsInRange(Vector3.zero, srcPos, tarPos, dist);
	}

	public static bool SingleEquals(float ori, float comp, float diff = 0.001f)
	{
		if (ori > comp - diff && ori < comp + diff)
		{
			return true;
		}
		return false;
	}

	public static bool IsInAngle(Vector3 srcForward, Vector3 srcPos, Vector3 tarPos, float startAngle, float angle = 360f)
	{
		Vector3 vector = Quaternion.Euler(0f, startAngle, 0f) * srcForward;
		bool result = true;
		if (!IsFloatEqual(angle, 360f))
		{
			Vector3 vector2 = tarPos;
			Vector3 vector3 = srcPos;
			srcForward.y = 0f;
			vector2.y = 0f;
			vector3.y = 0f;
			result = Vector3.Angle(vector, vector2 - vector3) <= angle * 0.5f;
		}
		return result;
	}

	public static bool IsInRange(Vector3 srcForward, Vector3 srcPos, Vector3 tarPos, float dist, float angle = 360f)
	{
		bool flag = true;
		if (!IsFloatEqual(angle, 360f))
		{
			Vector3 to = tarPos;
			srcForward.y = 0f;
			to.y = 0f;
			flag = Vector3.Angle(srcForward, to) <= angle * 0.5f;
		}
		if (flag)
		{
			return Vector3.SqrMagnitude(srcPos - tarPos) <= dist * dist;
		}
		return false;
	}

	public static bool IsFloatEqual(float src, float tar, float threshold = 0.01f)
	{
		return Mathf.Abs(src - tar) < threshold;
	}

	public static bool IsNaN(this Vector3 pos)
	{
		if (!float.IsNaN(pos.x) && !float.IsNaN(pos.y))
		{
			return float.IsNaN(pos.z);
		}
		return true;
	}

	public static bool IsFastNaN(this Vector3 pos)
	{
		if (pos.x == pos.x && pos.y == pos.y)
		{
			return pos.z != pos.z;
		}
		return true;
	}

	public static Vector3 GetNaNVector3()
	{
		return new Vector3(float.NaN, float.NaN, float.NaN);
	}

	public static string GetTransformFullPath(this Transform transform)
	{
		if ((bool)transform.parent)
		{
			return transform.parent.GetTransformFullPath() + "/" + transform.name;
		}
		return transform.name ?? "";
	}

	private static void CheckAndSetEntityInOutActions()
	{
		if (s_OnEntityInOutComplete == null)
		{
			s_OnEntityInOutComplete = OnEntityInOutComplete;
		}
		if (s_OnEntityInOutCancel == null)
		{
			s_OnEntityInOutCancel = OnEntityInOutCancel;
		}
	}

	private static uint RegisterEntityInOutCallback(EntityInOutParams param)
	{
		s_EntityInOutCallbackHandleSeed = (s_EntityInOutCallbackHandleSeed + 1) & 0x7FFFFFFF;
		if (s_EntityInOutCallbackHandleSeed == 0)
		{
			s_EntityInOutCallbackHandleSeed = 1u;
		}
		uint num = 0x7FFFFFFF | s_EntityInOutCallbackHandleSeed;
		s_EntityInOutCallbackStates.set_Item(num, new EntityInOutCallbackState
		{
			Param = param
		});
		return num;
	}

	private static void SetEntityInOutFallbackHandle(uint handleId, uint fallbackInvokeHandleId)
	{
		if (s_EntityInOutCallbackStates.TryGetValue(handleId, out var value))
		{
			value.FallbackInvokeHandleId = fallbackInvokeHandleId;
		}
	}

	private static int GetEntityInOutFallbackDelay(float duration)
	{
		return Mathf.CeilToInt(Mathf.Max(duration + 5f, duration * 2f + 1f) * 1000f);
	}

	private static void CompleteEntityInOutCallback(uint handleId)
	{
		CompleteEntityInOutCallback(handleId, cancelFallback: true);
	}

	private static void CompleteEntityInOutCallbackFromFallback(uint handleId)
	{
		CompleteEntityInOutCallback(handleId, cancelFallback: false);
	}

	private static void CompleteEntityInOutCallback(uint handleId, bool cancelFallback)
	{
		if (s_EntityInOutCallbackStates.TryGetValue(handleId, out var value))
		{
			s_EntityInOutCallbackStates.Remove(handleId);
			if (cancelFallback && value.FallbackInvokeHandleId != 0)
			{
				InvokeManager.Cancel(value.FallbackInvokeHandleId);
			}
			if (!value.Cancelled && !value.Completed)
			{
				value.Completed = true;
				OnEntityInOutComplete(value.Param);
			}
		}
	}

	private static bool TryCancelEntityInOutCallback(uint handleId)
	{
		if ((handleId & 0x7FFFFFFF) == 0)
		{
			return false;
		}
		if (!s_EntityInOutCallbackStates.TryGetValue(handleId, out var value))
		{
			return true;
		}
		s_EntityInOutCallbackStates.Remove(handleId);
		if (value.FallbackInvokeHandleId != 0)
		{
			InvokeManager.Cancel(value.FallbackInvokeHandleId);
		}
		if (value.Completed || value.Cancelled)
		{
			return true;
		}
		value.Cancelled = true;
		OnEntityInOutCancel(value.Param);
		return true;
	}

	private static void OnEntityInOutComplete(EntityInOutParams param)
	{
		if (!param.EntityHandle.IsValid())
		{
			param.OnComplete?.Invoke();
			return;
		}
		int entityId = param.EntityHandle.entity.data.entityId;
		if (!param.IsShow)
		{
			if (param.IsDestroy)
			{
				EntityManager.RemoveEntityWithEntityId(entityId);
			}
			else
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, param.Source);
			}
		}
		else
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, entityId, param.Source);
		}
		param.OnComplete?.Invoke();
		param.OnCompleteWithEntityId?.Invoke(entityId);
	}

	private static void OnEntityInOutCancel(EntityInOutParams param)
	{
		if (param.EntityHandle.IsValid())
		{
			Entity entity = param.EntityHandle.entity;
			if (param.FadeType == ETransmitType.DyingDissolve)
			{
				DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
				dissolveArgs.dissolveTime = 0f;
				dissolveArgs.isShow = true;
				entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
				dissolveArgs.Free();
			}
			else if (param.FadeType == ETransmitType.GraduallyFade)
			{
				GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
				graduallyFadeArgs.visible = true;
				graduallyFadeArgs.duration = 0f;
				entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
				graduallyFadeArgs.Free();
				entity.Transmit(ETransmitType.ShowAllHud, null);
			}
		}
	}

	[BlackList]
	public static uint DissolveEntity(EntityHandle entity, bool destroy = false, float dissolveTime = 2f, bool isShow = false, EEntityHideSource source = EEntityHideSource.Common, Action onDestroy = null, Action<int> onDestroyWithEntityId = null)
	{
		if (entity.IsValid())
		{
			DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
			dissolveArgs.dissolveTime = dissolveTime;
			dissolveArgs.isShow = isShow;
			entity.entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			dissolveArgs.Free();
			EntityInOutParams param = new EntityInOutParams
			{
				IsShow = isShow,
				IsDestroy = destroy,
				Source = source,
				OnComplete = onDestroy,
				OnCompleteWithEntityId = onDestroyWithEntityId,
				EntityHandle = entity,
				FadeType = ETransmitType.DyingDissolve
			};
			if (isShow)
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: true, entity.entity.data.entityId, param.Source);
			}
			CheckAndSetEntityInOutActions();
			return InvokeManager.Call(s_OnEntityInOutComplete, param, (int)(1000f * dissolveTime), s_OnEntityInOutCancel);
		}
		return 0u;
	}

	public static void DissolveEntityNew(EntityHandle entity, bool destroy = false, float dissolveTime = 2f, bool isShow = false)
	{
		if (entity.IsValid())
		{
			DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
			dissolveArgs.dissolveTime = dissolveTime;
			dissolveArgs.isShow = isShow;
			entity.entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			dissolveArgs.Free();
		}
	}

	[BlackList]
	public static uint BlackMaskDeactiveEntity(EntityHandle entity, bool destroy = false, float fadeInTime = 2f, float stayTime = 2f, float fadeOutTime = 2f, EEntityHideSource source = EEntityHideSource.Common, Action onDestroy = null, Action<int> onDestroyWithEntityId = null, bool isShowMask = true, bool deactiveOnMaskLoadComplete = false, bool isContinuous = false)
	{
		EntityInOutParams param = new EntityInOutParams
		{
			IsShow = false,
			IsDestroy = destroy,
			Source = source,
			OnComplete = onDestroy,
			OnCompleteWithEntityId = onDestroyWithEntityId,
			EntityHandle = entity,
			FadeType = ETransmitType.None
		};
		CheckAndSetEntityInOutActions();
		if (isShowMask & deactiveOnMaskLoadComplete)
		{
			uint handleId = RegisterEntityInOutCallback(param);
			uint fallbackInvokeHandleId = InvokeManager.Call(CompleteEntityInOutCallbackFromFallback, handleId, GetEntityInOutFallbackDelay(fadeInTime + stayTime + fadeOutTime));
			SetEntityInOutFallbackHandle(handleId, fallbackInvokeHandleId);
			float stayTime2 = stayTime;
			BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreateTaskBlack(isWhite: false, fadeInTime, fadeOutTime, stayTime2, isContinuous, isSkipFadeIn: false, autoClose: true);
			blackMaskRequest.OnLoadComplete = (bool success) =>
			{
				if (success)
				{
					CompleteEntityInOutCallback(handleId);
				}
			};
			BlackMaskManager.Instance.Play(blackMaskRequest);
			return handleId;
		}
		if (isShowMask)
		{
			float stayTime2 = stayTime;
			BlackMaskRequest request = BlackMaskHelper.CreateTaskBlack(isWhite: false, fadeInTime, fadeOutTime, stayTime2, isContinuous, isSkipFadeIn: false, autoClose: true);
			BlackMaskManager.Instance.Play(request);
		}
		return InvokeManager.Call(s_OnEntityInOutComplete, param, (int)(1000f * (fadeInTime + stayTime * 0.5f)), s_OnEntityInOutCancel);
	}

	[BlackList]
	public static uint FadeOutEntity(EntityHandle entity, bool destroy = false, float fadeOutTime = 2f, EEntityHideSource source = EEntityHideSource.Common, Action onComplete = null, Action<int> onDestroyWithEntityId = null)
	{
		EntityInOutParams param = new EntityInOutParams
		{
			IsShow = false,
			IsDestroy = destroy,
			Source = source,
			OnComplete = onComplete,
			OnCompleteWithEntityId = onDestroyWithEntityId,
			EntityHandle = entity,
			FadeType = ETransmitType.GraduallyFade
		};
		CheckAndSetEntityInOutActions();
		uint handleId = RegisterEntityInOutCallback(param);
		uint fallbackInvokeHandleId = InvokeManager.Call(CompleteEntityInOutCallbackFromFallback, handleId, GetEntityInOutFallbackDelay(fadeOutTime));
		SetEntityInOutFallbackHandle(handleId, fallbackInvokeHandleId);
		GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = false;
		graduallyFadeArgs.duration = fadeOutTime;
		graduallyFadeArgs.endCallback = () =>
		{
			CompleteEntityInOutCallback(handleId);
		};
		entity.entity.Transmit(ETransmitType.HideAllHud, null);
		entity.entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
		graduallyFadeArgs.Free();
		return handleId;
	}

	[BlackList]
	public static void CancelEntityOut(uint invokeManagerHandleId)
	{
		if (!TryCancelEntityInOutCallback(invokeManagerHandleId))
		{
			InvokeManager.Cancel(invokeManagerHandleId);
		}
	}

	[BlackList]
	public static uint FadeInEntity(EntityHandle entityHandle, float fadeInTime = 2f, Action onComplete = null)
	{
		GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = true;
		graduallyFadeArgs.duration = fadeInTime;
		entityHandle.entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
		graduallyFadeArgs.Free();
		entityHandle.entity.Transmit(ETransmitType.ShowAllHud, null);
		EntityInOutParams param = new EntityInOutParams
		{
			IsShow = true,
			IsDestroy = false,
			Source = EEntityHideSource.Common,
			OnComplete = onComplete,
			EntityHandle = entityHandle,
			FadeType = ETransmitType.GraduallyFade
		};
		CheckAndSetEntityInOutActions();
		return InvokeManager.Call(s_OnEntityInOutComplete, param, (int)(fadeInTime * 1000f));
	}

	public static float GetRewradHeight(int spawnerId)
	{
		float result = 0f;
		if (spawnerId != 0)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
			if (data != null)
			{
				TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
				if (data2 != null)
				{
					result = data2.rewardHeight;
				}
			}
		}
		return result;
	}

	public static int GetUnitId(int entityId)
	{
		Entity entity = EntityManager.GetEntity(entityId).entity;
		if (entity == null)
		{
			return 0;
		}
		int configId = entity.data.configId;
		if (entity.data.entityType == EEntityType.Hero)
		{
			if (!(entity is HeroEntity heroEntity))
			{
				return 0;
			}
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(heroEntity.data.UUID, heroEntity.data.configId));
			if (data.unitId == 0)
			{
				return 0;
			}
			return data.unitId;
		}
		if (entity.data.entityType == EEntityType.Monster)
		{
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configId);
			if (data2 == null)
			{
				return 0;
			}
			return data2.unitId;
		}
		return 0;
	}

	public static SceneMode ConvertWorldType2DefaultOnlineMode(EWorldType worldType)
	{
		switch ((WorldMapSceneType)worldType)
		{
		case WorldMapSceneType.WmstPublicWorld:
			return SceneMode.SceneModeMultiWorld;
		case WorldMapSceneType.WmstWorld:
		case WorldMapSceneType.WmstPbulicDorm:
		case WorldMapSceneType.WmstOtaku:
		case WorldMapSceneType.WmstInterim:
		case WorldMapSceneType.WmstPhotoGraph:
		case WorldMapSceneType.WmstHomeDorm:
		case WorldMapSceneType.WmstGrowupActivity:
		case WorldMapSceneType.WmstWhiteBox:
		case WorldMapSceneType.WmstInit:
			return SceneMode.SceneModeSingleWorld;
		case WorldMapSceneType.WmstRogue:
			return SceneMode.SceneModeRogueNormal;
		case WorldMapSceneType.WmstAbyss:
			return SceneMode.SceneModeAbyssNormal;
		case WorldMapSceneType.WmstCampaign:
			return SceneMode.SceneModeMainCampaign;
		case WorldMapSceneType.WmstCultTrial:
			return SceneMode.SceneModeCultTrialNormal;
		case WorldMapSceneType.WmstKiboduel:
			return SceneMode.SceneModeKiboDuelPve;
		case WorldMapSceneType.WmstMultiCampaign:
			return SceneMode.SceneModeMultiCampaignSolo;
		default:
			return SceneMode.SceneModeDefault;
		}
	}

	public static bool UseNPCFsm(EWorldObjectType objType)
	{
		if (objType != EWorldObjectType.Npc && objType != EWorldObjectType.PopperPartySpeedFlower && objType != EWorldObjectType.PopperPartyVoltDoll && objType != EWorldObjectType.PopperPartyLavaArmadillo)
		{
			return objType == EWorldObjectType.PopperPartyWildBoarBoss;
		}
		return true;
	}

	public static void AddForbidBattleSourceType(EForbidBattleSourceType sourceType)
	{
		s_ForbidBattleSourceTypeHashSet.Add(sourceType);
	}

	public static void RemoveForbidBattleSourceType(EForbidBattleSourceType sourceType)
	{
		s_ForbidBattleSourceTypeHashSet.Remove(sourceType);
	}

	public static void ClearForbidBattleSourceType()
	{
		s_ForbidBattleSourceTypeHashSet.Clear();
	}

	public static bool CanElementEffect(EnemyGroupUnit enemyGroup, IElement element)
	{
		if (enemyGroup == null)
		{
			return true;
		}
		AliveEntity elementPlayerControlEntity = GetElementPlayerControlEntity(element);
		if (elementPlayerControlEntity == null)
		{
			return false;
		}
		if (enemyGroup.CurrentEnemyState != EWorldEnemyState.World)
		{
			return true;
		}
		if (enemyGroup.HasEnemyByEntityID(elementPlayerControlEntity.data.entityId))
		{
			return true;
		}
		if (!CheckEffectRadius(enemyGroup, element))
		{
			return false;
		}
		if (!CheckElementSource(enemyGroup, element))
		{
			return false;
		}
		return true;
	}

	private static bool CheckElementSource(EnemyGroupUnit enemyGroup, IElement element)
	{
		if (element.attacker?.entity is ControllableEntity && enemyGroup.Config.battleFsmType != 0)
		{
			return false;
		}
		return true;
	}

	private static AliveEntity GetElementPlayerControlEntity(IElement element)
	{
		EntityHandle source = element.source;
		if (source == null || !source.IsValid())
		{
			return null;
		}
		if (!(source.entity is AliveEntity aliveEntity))
		{
			return null;
		}
		PlayerEntity playerEntity = aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity == null)
		{
			return aliveEntity;
		}
		if (playerEntity.data?.controllingEntity == null)
		{
			return aliveEntity;
		}
		return (AliveEntity)(playerEntity.data?.controllingEntity.entity);
	}

	private static bool CheckEffectRadius(EnemyGroupUnit enemyGroup, IElement element)
	{
		AliveEntity elementPlayerControlEntity = GetElementPlayerControlEntity(element);
		if (elementPlayerControlEntity == element.executor.entity)
		{
			return true;
		}
		return CheckEffectRadius(enemyGroup, elementPlayerControlEntity);
	}

	public static bool CheckEffectRadius(EnemyGroupUnit enemyGroup, AliveEntity controlEntity)
	{
		if (controlEntity == null)
		{
			return false;
		}
		int enterBattleRange = enemyGroup.Config.enterBattleRange;
		if (enterBattleRange == -1)
		{
			return false;
		}
		if (!enemyGroup.Config.GetIsStaticRadius())
		{
			return true;
		}
		if (enterBattleRange == 0)
		{
			return true;
		}
		if (Vector3.Distance(controlEntity.data.transform.position, enemyGroup.GroupCenter) > (float)enterBattleRange)
		{
			return false;
		}
		return true;
	}

	public static EnemyGroupUnit GetEnemyGroup(FightObjType monsterObjType, int objId)
	{
		return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(monsterObjType, objId);
	}

	public static bool RequestEnterBattle(FightSetInfo srcSet, FightSetInfo targetSet)
	{
		if (!CheckCanEnterBattleWith(srcSet, targetSet))
		{
			return false;
		}
		if (!CheckCanEnterBattleGlobal())
		{
			return false;
		}
		if (srcSet.BattleRelationSetType == EBattleRelationSetType.Player && targetSet.BattleRelationSetType == EBattleRelationSetType.EnemyGroup)
		{
			if (!EnemyGroupEnterBattleCheck(targetSet, srcSet))
			{
				return false;
			}
		}
		else if (srcSet.BattleRelationSetType == EBattleRelationSetType.EnemyGroup && targetSet.BattleRelationSetType == EBattleRelationSetType.Player)
		{
			if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
			{
				return false;
			}
			if (!EnemyGroupEnterBattleCheck(srcSet, targetSet))
			{
				return false;
			}
		}
		BattleManager.relationGraph.RequestEnterBattle(srcSet, targetSet);
		return true;
	}

	private static bool EnemyGroupEnterBattleCheck(FightSetInfo monsterSet, FightSetInfo playerSet)
	{
		EnemyGroupUnit enemyGroup = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(monsterSet.UUID);
		bool isStoryInterrupted;
		if (enemyGroup != null)
		{
			if (enemyGroup.HasAppearanceRebuildPending)
			{
				return false;
			}
			TDSceneMode data = TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetData((int)AzurWorld.Instance.OnlineMode);
			if (data != null && data.skipEnterBattleStory != 1)
			{
				if (enemyGroup.Config.battleFsmType != 0)
				{
					List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(playerSet);
					if (enemyList != null && enemyList.Count > 0)
					{
						foreach (FightSetInfo item in enemyList)
						{
							BattleManager.relationGraph.RequestExitBattle(playerSet, item);
						}
					}
				}
				bool flag = AzurWorld.EnemyGroupMgr.TryGetEnemyGroupBattleStoryArg(enemyGroup.UUID, out var arg);
				bool battleStartTimeLine = AzurWorld.EnemyGroupMgr.GetBattleStartTimeLine(enemyGroup, out var battleStartTimeline);
				if (!AzurWorld.StoryMgr.IsPlaying && !enemyGroup.HasPlayBattleStory && (battleStartTimeLine || (flag && arg.needStoryDoneThenBattle)))
				{
					int storyId = (battleStartTimeLine ? battleStartTimeline : arg.storyId);
					int num;
					if (battleStartTimeLine)
					{
						SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
						num = ((curProxy != null && curProxy.proxyType == EWorldType.World) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					bool flag2 = (byte)num != 0;
					if (flag2)
					{
						flag2 = !GameSettingManager.GetSettingValue(SettingType.BossShow, defaultValue: false);
					}
					if ((!battleStartTimeLine & flag) && !arg.needMultiPlayStoryInOnceLogin)
					{
						AzurWorld.EnemyGroupMgr.SetEnemyGroupBattleStoryRecord(enemyGroup.UUID);
					}
					isStoryInterrupted = false;
					enemyGroup.EventOnEnemyRemoved.Add(OnEnemyRemovedDuringStory);
					enemyGroup.IsPlayingBattleStory = true;
					if (!flag2)
					{
						StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam();
						storyCallPlayParam.playPosition = enemyGroup.GroupCenter;
						storyCallPlayParam.playRotation = enemyGroup.GroupRotation;
						AzurWorld.StoryMgr.PlayStory(storyId, StoryRealEndCallback, isContinuous: false, null, null, null, storyCallPlayParam);
						enemyGroup.HasPlayBattleStory = true;
					}
					else
					{
						enemyGroup.HasPlayBattleStory = true;
						StoryRealEndCallback(arg1: false, null);
					}
					return false;
				}
				if (!AzurWorld.StoryMgr.IsPlaying & flag)
				{
					StoryCallPlayParam storyCallPlayParam2 = new StoryCallPlayParam();
					storyCallPlayParam2.playPosition = enemyGroup.GroupCenter;
					storyCallPlayParam2.playRotation = enemyGroup.GroupRotation;
					AzurWorld.StoryMgr.PlayStory(arg.storyId, null, isContinuous: false, null, null, null, storyCallPlayParam2);
					enemyGroup.HasPlayBattleStory = true;
					if (!arg.needMultiPlayStoryInOnceLogin)
					{
						AzurWorld.EnemyGroupMgr.SetEnemyGroupBattleStoryRecord(enemyGroup.UUID);
					}
				}
			}
			VarList varList = VarList.Get();
			varList.AddInt(enemyGroup.ObjID);
			varList.AddInt(0);
			varList.AddV3(enemyGroup.BattleContext.InitMonsterPosition);
			varList.AddInt((int)enemyGroup.ObjType);
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldEnemyGroupStartFight, varList);
		}
		return true;
		void OnEnemyRemovedDuringStory(EnemyGroupUnit groupUnit, int index)
		{
			isStoryInterrupted = true;
			AzurWorld.StoryMgr.Stop();
		}
		void StoryRealEndCallback(bool isOver, StoryRealEndCallbackParam param)
		{
			enemyGroup.EventOnEnemyRemoved.Remove(OnEnemyRemovedDuringStory);
			enemyGroup.IsPlayingBattleStory = false;
			if (isStoryInterrupted)
			{
				enemyGroup.CancelReplayBattleStoryTimer();
				enemyGroup.HasPlayBattleStory = false;
			}
			else
			{
				enemyGroup.StartReplayBattleStoryTimer();
			}
			OnStoryEnd(isOver, param);
			if (!isStoryInterrupted)
			{
				VarList varList2 = VarList.Get();
				varList2.AddInt(enemyGroup.ObjID);
				varList2.AddInt(0);
				varList2.AddV3(enemyGroup.BattleContext.InitMonsterPosition);
				varList2.AddInt((int)enemyGroup.ObjType);
				EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldEnemyGroupStartFight, varList2);
				if (enemyGroup.Config.battleFsmType != 0)
				{
					List<FightSetInfo> enemyList2 = BattleManager.relationGraph.GetEnemyList(playerSet);
					if (enemyList2 != null && enemyList2.Count > 0)
					{
						foreach (FightSetInfo item2 in enemyList2)
						{
							BattleManager.relationGraph.RequestExitBattle(playerSet, item2);
						}
					}
				}
				BattleManager.relationGraph.RequestEnterBattle(monsterSet, playerSet);
			}
		}
	}

	public static void RequestExitBattle(FightSetInfo srcSet, FightSetInfo targetSet)
	{
		if (BattleManager.relationGraph.IsInBattle(srcSet, targetSet))
		{
			BattleManager.relationGraph.RequestExitBattle(srcSet, targetSet);
		}
	}

	public static void RequestExitBattleWithAll(FightSetInfo srcSet)
	{
		RequestExitBattleWithAll(srcSet, forceReset: false, null);
	}

	public static bool RequestExitBattleWithAllForTaskStory(FightSetInfo srcSet, OnNetMsgCallback callback)
	{
		return RequestExitBattleWithAll(srcSet, forceReset: true, callback);
	}

	private static bool RequestExitBattleWithAll(FightSetInfo srcSet, bool forceReset, OnNetMsgCallback callback)
	{
		if (srcSet.BattleRelationSetType == EBattleRelationSetType.Player)
		{
			if (AzurWorld.playerMgr.myPlayerData.FightSetInfo != srcSet)
			{
				return false;
			}
		}
		else
		{
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(srcSet.UUID);
			if (enemyGroupUnit == null || !enemyGroupUnit.IsObjectControled)
			{
				return false;
			}
		}
		BattleManager.relationGraph.RequestExitBattleWithAll(srcSet, forceReset, callback);
		return true;
	}

	public static bool CheckCanEnterBattleGlobal()
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			if (GameFlow.inLoading)
			{
				return false;
			}
			if (WorldAdapter.IsBlockBattleByUI())
			{
				return false;
			}
			if (s_ForbidBattleSourceTypeHashSet.Count > 0)
			{
				return false;
			}
			if (AzurWorld.StoryMgr.IsPlaying)
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckCanEnterBattleWith(FightSetInfo srcSet, FightSetInfo targetSet)
	{
		if (BattleManager.relationGraph.IsInBattle(srcSet, targetSet))
		{
			return false;
		}
		if (!LockUtility.IsEnemy(srcSet.CampType, targetSet.CampType))
		{
			return false;
		}
		if (CheckCanEnterBattle(srcSet, isSrc: true))
		{
			return CheckCanEnterBattle(targetSet, isSrc: false);
		}
		return false;
	}

	public static bool CheckCanEnterBattle(FightSetInfo fightSet, bool isSrc)
	{
		if (fightSet.BattleRelationSetType == EBattleRelationSetType.Invalid)
		{
			return false;
		}
		if (fightSet.BattleRelationSetType == EBattleRelationSetType.Player)
		{
			bool flag = fightSet.UUID == AzurWorld.playerMgr.myPlayerId;
			PlayerEntity playerEntity = AzurWorld.playerMgr.GetPlayerData((uint)fightSet.UUID)?.playerEntity.GetEntity<PlayerEntity>();
			EntityHandle entityHandle = playerEntity?.data.controllingEntity;
			if (playerEntity == null)
			{
				MJLog.LogError("无法进战, 没有此Player{0}", fightSet, ELogModule.BattleRelationGraph);
				return false;
			}
			if (entityHandle == null)
			{
				return false;
			}
			AliveEntity aliveEntity = (AliveEntity)entityHandle.entity;
			if (aliveEntity == null || aliveEntity.data.aliveState != EEntityAliveState.Alive)
			{
				return false;
			}
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode && playerEntity.data.gameplayTagContainer.HasTag("Interact"))
			{
				return false;
			}
			if (isSrc && !flag)
			{
				return false;
			}
		}
		else
		{
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(fightSet.UUID);
			if (enemyGroupUnit == null)
			{
				_ = Macro.IsBattleSimulator;
				return false;
			}
			if (isSrc && !enemyGroupUnit.IsObjectControled)
			{
				return false;
			}
			if (enemyGroupUnit.GetAliveEnemyCount() <= 0)
			{
				return false;
			}
			if (enemyGroupUnit.CurrentEnemyState == EWorldEnemyState.LosePatience)
			{
				return false;
			}
			if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
			{
				foreach (int enemy in enemyGroupUnit.GetEnemyList())
				{
					TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemy);
					if (data.specialCreateType == 0 && TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyId).enemyType == 1)
					{
						WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_transform_09"));
						return false;
					}
				}
			}
			for (int i = 0; i < enemyGroupUnit.CurrentEnemyCount; i++)
			{
				EnemyUnit enemyUnitBySlotIndex = enemyGroupUnit.GetEnemyUnitBySlotIndex(i);
				if (enemyUnitBySlotIndex != null && enemyUnitBySlotIndex.IsAlive())
				{
					MonsterEntity monsterEntity = enemyUnitBySlotIndex.Entity?.GetEntity<MonsterEntity>();
					if (monsterEntity != null && monsterEntity.isAlive && monsterEntity.IsWaitingAppear())
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private static void OnStoryEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		if (param == null)
		{
			return;
		}
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain.ActiveVirtualCamera != null && param.endParam.SkipTag == 0 && param.endParam.CameraBlendTag == 1)
		{
			TimelineOverCameraTacticsManager timelineOverCameraTacticsManager = CameraManager.CreateTimelineOverCameraTactics(mainCameraBrain.ActiveVirtualCamera.VirtualCameraGameObject);
			timelineOverCameraTacticsManager.SetEnabled(isEnable: true);
			if (param.endParam.CameraBlendCurve.keys.Length > 1)
			{
				timelineOverCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					IsValid = true,
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = (float)param.endParam.CameraBlendTimeMs / 1000f,
					m_CustomCurve = param.endParam.CameraBlendCurve
				};
			}
		}
		if (param.endParam.CameraResetTag == 1)
		{
			(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).ResetCameraDirectionToCharacterOrientation();
		}
	}

	public static void WorldEnemyReset(EnemyGroupUnit enemyGroup)
	{
		if (enemyGroup == null || TaskStoryResetToHomeSuppressedGroupIds.Contains(enemyGroup.UUID))
		{
			return;
		}
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			if (enemyGroup.CurrentEnemyState == EWorldEnemyState.Battle || enemyGroup.CurrentEnemyState == EWorldEnemyState.EnteringBattle)
			{
				MJLog.LogError("{0}在错误的状态调用了Reset", enemyGroup, ELogModule.EnemyGroup);
				return;
			}
			CSHatredResetToHome cSHatredResetToHome = ProtoFactory.Get<CSHatredResetToHome>();
			cSHatredResetToHome.objId = enemyGroup.UUID;
			NetManager.SendMessage(CSProtoIDType.CSProtoHatredResetToHomeSync, cSHatredResetToHome, null, isMask: false);
		}
		else if (enemyGroup.IsObjectControled)
		{
			if (BattleManager.relationGraph.IsInBattle(enemyGroup.FightSetInfo))
			{
				MJLog.LogError("{0}在错误的状态调用了Reset", enemyGroup, ELogModule.EnemyGroup);
				return;
			}
			CSHatredResetToHome cSHatredResetToHome2 = ProtoFactory.Get<CSHatredResetToHome>();
			cSHatredResetToHome2.objId = enemyGroup.UUID;
			NetManager.SendMessage(CSProtoIDType.CSProtoHatredResetToHomeSync, cSHatredResetToHome2, null, isMask: false);
		}
	}

	public static void BeginTaskStoryEnemyResetToHomeSuppression(List<FightSetInfo> enemyList)
	{
		TaskStoryResetToHomeSuppressedGroupIds.Clear();
		if (enemyList == null)
		{
			return;
		}
		for (int i = 0; i < enemyList.Count; i++)
		{
			FightSetInfo fightSetInfo = enemyList.get_Item(i);
			if (fightSetInfo.BattleRelationSetType == EBattleRelationSetType.EnemyGroup)
			{
				TaskStoryResetToHomeSuppressedGroupIds.Add(fightSetInfo.UUID);
			}
		}
	}

	public static void EndTaskStoryEnemyResetToHomeSuppression()
	{
		TaskStoryResetToHomeSuppressedGroupIds.Clear();
	}

	public static string ShowElementWorlds(EElementTag tag)
	{
		string key = string.Empty;
		switch (tag)
		{
		case EElementTag.Fire:
			key = "info_res_fire";
			break;
		case EElementTag.Wind:
			key = "info_res_wind";
			break;
		case EElementTag.Earth:
			key = "info_res_land";
			break;
		case EElementTag.Wood:
			key = "info_res_wood";
			break;
		case EElementTag.Ice:
			key = "info_res_ice";
			break;
		case EElementTag.Aqua:
			key = "info_res_water";
			break;
		case EElementTag.Thunder:
			key = "info_res_thunder";
			break;
		case EElementTag.Lumiere:
			key = "info_res_light";
			break;
		case EElementTag.Dark:
			key = "info_res_dark";
			break;
		}
		return TDWordsTable.GetData(key).words.value ?? string.Empty;
	}

	public static bool IsInFlyForbidArea()
	{
		if (Macro.IsBattleSimulator)
		{
			return false;
		}
		if (Macro.IsAirTravel)
		{
			return false;
		}
		if (Macro.IsTemporarilyUnlockFly)
		{
			return false;
		}
		WorldExploreStore store = StoreManager.GetStore<WorldExploreStore>();
		if (store == null || !store.IsUnlocked(AzurWorld.Instance.CurWorldId))
		{
			return true;
		}
		return false;
	}

	private static void CheckAndSetWorldNpcInOutActions()
	{
		if (s_OnWorldNpcInOutComplete == null)
		{
			s_OnWorldNpcInOutComplete = OnWorldNpcInOutComplete;
		}
		if (s_OnWorldNpcInOutCancel == null)
		{
			s_OnWorldNpcInOutCancel = OnWorldNpcInOutCancel;
		}
	}

	private static void OnWorldNpcInOutComplete(WorldNpcInOutParams param)
	{
		if (AzurWorld.Instance.CurWorldId == param.MapId && AzurWorld.WorldMapMgr.GetWorldMapUnit(param.WorldNpcWorldMapId) is WorldNpc worldNpc)
		{
			if (!param.IsShow)
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(isVisible: false, AzurWorld.Instance.CurWorldId, worldNpc.WorldMapId, param.Source);
			}
			param.OnComplete?.Invoke();
			param.OnCompleteWithWorldMapId?.Invoke(param.MapId, param.WorldNpcWorldMapId);
		}
	}

	private static void OnWorldNpcInOutCancel(WorldNpcInOutParams param)
	{
		if (AzurWorld.Instance.CurWorldId == param.MapId && AzurWorld.WorldMapMgr.GetWorldMapUnit(param.WorldNpcWorldMapId) is WorldNpc worldNpc)
		{
			if (param.FadeType == ETransmitType.DyingDissolve)
			{
				worldNpc.StartDissolve(0f, isShow: true, null);
			}
			else if (param.FadeType == ETransmitType.GraduallyFade)
			{
				worldNpc.StartFade(0f, isShow: true, null);
				worldNpc.GetInstance<WorldEntity>()?.Transmit(ETransmitType.ShowAllHud, null);
			}
		}
	}

	[BlackList]
	public static uint DissolveWorldNpc(int mapId, int worldMapId, float dissolveTime = 2f, bool isShow = false, EEntityHideSource source = EEntityHideSource.Common, Action onComplete = null, Action<int, int> onCompleteWithWorldMapId = null)
	{
		if (AzurWorld.Instance.CurWorldId != mapId)
		{
			return 0u;
		}
		if (!(AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) is WorldNpc worldNpc))
		{
			return 0u;
		}
		worldNpc.StartDissolve(dissolveTime, isShow, null);
		WorldNpcInOutParams param = new WorldNpcInOutParams
		{
			IsShow = isShow,
			Source = source,
			OnComplete = onComplete,
			OnCompleteWithWorldMapId = onCompleteWithWorldMapId,
			MapId = mapId,
			WorldNpcWorldMapId = worldMapId,
			FadeType = ETransmitType.DyingDissolve
		};
		CheckAndSetWorldNpcInOutActions();
		return InvokeManager.Call(s_OnWorldNpcInOutComplete, param, (int)(1000f * dissolveTime), s_OnWorldNpcInOutCancel);
	}

	public static void DissolveWorldNpcNew(int mapId, int worldMapId, float dissolveTime = 2f, bool isShow = false)
	{
		if (AzurWorld.Instance.CurWorldId == mapId && AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) is WorldNpc worldNpc)
		{
			worldNpc.StartDissolve(dissolveTime, isShow, null);
		}
	}

	[BlackList]
	public static uint BlackMaskDeactivateWorldNpc(int mapId, int worldMapId, float fadeInTime = 2f, float stayTime = 2f, float fadeOutTime = 2f, EEntityHideSource source = EEntityHideSource.Common, Action onComplete = null, Action<int, int> onCompleteWithWorldMapId = null)
	{
		AzurWorld.actWaitMgr.ShowPageMask(fadeInTime, stayTime, fadeOutTime);
		WorldNpcInOutParams param = new WorldNpcInOutParams
		{
			IsShow = false,
			Source = source,
			OnComplete = onComplete,
			OnCompleteWithWorldMapId = onCompleteWithWorldMapId,
			MapId = mapId,
			WorldNpcWorldMapId = worldMapId,
			FadeType = ETransmitType.None
		};
		CheckAndSetWorldNpcInOutActions();
		return InvokeManager.Call(s_OnWorldNpcInOutComplete, param, (int)(1000f * (fadeInTime + stayTime * 0.5f)), s_OnWorldNpcInOutCancel);
	}

	[BlackList]
	public static uint FadeOutWorldNpc(int mapId, int worldMapId, bool isShow, float fadeOutTime = 2f, EEntityHideSource source = EEntityHideSource.Common, Action onComplete = null, Action<int, int> onCompleteWithWorldMapId = null)
	{
		if (AzurWorld.Instance.CurWorldId != mapId)
		{
			return 0u;
		}
		if (!(AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) is WorldNpc worldNpc))
		{
			return 0u;
		}
		worldNpc.StartFade(fadeOutTime, isShow: false, null);
		WorldNpcInOutParams param = new WorldNpcInOutParams
		{
			IsShow = isShow,
			Source = source,
			OnComplete = onComplete,
			OnCompleteWithWorldMapId = onCompleteWithWorldMapId,
			MapId = mapId,
			WorldNpcWorldMapId = worldMapId,
			FadeType = ETransmitType.GraduallyFade
		};
		CheckAndSetEntityInOutActions();
		return InvokeManager.Call(s_OnWorldNpcInOutComplete, param, (int)(1000f * fadeOutTime), s_OnWorldNpcInOutCancel);
	}

	[BlackList]
	public static void CancelWorldNpcOut(uint invokeManagerHandleId)
	{
		InvokeManager.Cancel(invokeManagerHandleId);
	}

	[BlackList]
	public static uint FadeInWorldNpc(int mapId, int worldMapId, float fadeInTime = 2f, Action onComplete = null)
	{
		if (AzurWorld.Instance.CurWorldId != mapId)
		{
			return 0u;
		}
		if (!(AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) is WorldNpc worldNpc))
		{
			return 0u;
		}
		worldNpc.StartFade(fadeInTime, isShow: true, null);
		WorldNpcInOutParams param = new WorldNpcInOutParams
		{
			IsShow = true,
			OnComplete = onComplete,
			MapId = mapId,
			WorldNpcWorldMapId = worldMapId,
			FadeType = ETransmitType.GraduallyFade
		};
		CheckAndSetEntityInOutActions();
		return InvokeManager.Call(s_OnWorldNpcInOutComplete, param, (int)(fadeInTime * 1000f));
	}
}
