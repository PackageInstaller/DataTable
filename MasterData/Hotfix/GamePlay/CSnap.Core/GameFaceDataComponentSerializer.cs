#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class GameFaceDataComponentSerializer : ComponentSerializer<GameFaceDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 41;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		LevelState levelState = (LevelState)lhs.ReadInt();
		LevelState levelState2 = (LevelState)rhs.ReadInt();
		flag = flag && levelState.ValueEquals(levelState2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, levelState, levelState2);
			return flag;
		}
		EGameResultPendState eGameResultPendState = (EGameResultPendState)lhs.ReadInt();
		EGameResultPendState eGameResultPendState2 = (EGameResultPendState)rhs.ReadInt();
		flag = flag && eGameResultPendState.ValueEquals(eGameResultPendState2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, eGameResultPendState, eGameResultPendState2);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && (float)math.abs(num15 - num16) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameFaceDataComponent gameFaceDataComponent = ComponentSerializer<GameFaceDataComponent>.Cast(lhs);
		GameFaceDataComponent gameFaceDataComponent2 = ComponentSerializer<GameFaceDataComponent>.Cast(rhs);
		if (gameFaceDataComponent == null || gameFaceDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && gameFaceDataComponent.Net_BattleMapID.Equals(gameFaceDataComponent2.Net_BattleMapID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.Net_SceneId.Equals(gameFaceDataComponent2.Net_SceneId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.Net_ModeId.Equals(gameFaceDataComponent2.Net_ModeId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.Net_ExtendModeID.Equals(gameFaceDataComponent2.Net_ExtendModeID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.Net_MapGroupID.Equals(gameFaceDataComponent2.Net_MapGroupID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.CurLevelState.ValueEquals(gameFaceDataComponent2.CurLevelState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.CurActionState.ValueEquals(gameFaceDataComponent2.CurActionState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.LevelStateChangeFrame.Equals(gameFaceDataComponent2.LevelStateChangeFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameFaceDataComponent.playerIDChoosedBossCard == gameFaceDataComponent2.playerIDChoosedBossCard;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(gameFaceDataComponent.SurrenderOpenTime - gameFaceDataComponent2.SurrenderOpenTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(gameFaceDataComponent.SurrenderCdEndTime - gameFaceDataComponent2.SurrenderCdEndTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameFaceDataComponent gameFaceDataComponent = ComponentSerializer<GameFaceDataComponent>.Cast(from);
		GameFaceDataComponent gameFaceDataComponent2 = ComponentSerializer<GameFaceDataComponent>.Cast(to);
		if (gameFaceDataComponent == null || gameFaceDataComponent2 == null)
		{
			return;
		}
		gameFaceDataComponent2.Net_BattleMapID = gameFaceDataComponent.Net_BattleMapID;
		gameFaceDataComponent2.Net_SceneId = gameFaceDataComponent.Net_SceneId;
		gameFaceDataComponent2.Net_ModeId = gameFaceDataComponent.Net_ModeId;
		gameFaceDataComponent2.Net_ExtendModeID = gameFaceDataComponent.Net_ExtendModeID;
		gameFaceDataComponent2.Net_MapGroupID = gameFaceDataComponent.Net_MapGroupID;
		gameFaceDataComponent2.CurLevelState = gameFaceDataComponent.CurLevelState;
		gameFaceDataComponent2.CurActionState = gameFaceDataComponent.CurActionState;
		gameFaceDataComponent2.LevelStateChangeFrame = gameFaceDataComponent.LevelStateChangeFrame;
		gameFaceDataComponent2.playerIDChoosedBossCard.Clear();
		foreach (uint item in gameFaceDataComponent.playerIDChoosedBossCard)
		{
			gameFaceDataComponent2.playerIDChoosedBossCard.Add(item);
		}
		gameFaceDataComponent2.playerIDChoosedBossCard.Version = gameFaceDataComponent.playerIDChoosedBossCard.Version;
		gameFaceDataComponent2.SurrenderOpenTime = gameFaceDataComponent.SurrenderOpenTime;
		gameFaceDataComponent2.SurrenderCdEndTime = gameFaceDataComponent.SurrenderCdEndTime;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameFaceDataComponent gameFaceDataComponent = ComponentSerializer<GameFaceDataComponent>.Cast(component);
		if (gameFaceDataComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(gameFaceDataComponent.Net_BattleMapID);
			stream.AddInt(gameFaceDataComponent.Net_SceneId);
			stream.AddInt(gameFaceDataComponent.Net_ModeId);
			stream.AddUInt(gameFaceDataComponent.Net_ExtendModeID);
			stream.AddInt(gameFaceDataComponent.Net_MapGroupID);
			stream.AddInt((int)gameFaceDataComponent.CurLevelState);
			stream.AddInt((int)gameFaceDataComponent.CurActionState);
			stream.AddUInt(gameFaceDataComponent.LevelStateChangeFrame);
			stream.AddValueVersionList(gameFaceDataComponent.playerIDChoosedBossCard);
			stream.AddInt((int)math.round(gameFaceDataComponent.SurrenderOpenTime * 1000f));
			stream.AddInt((int)math.round(gameFaceDataComponent.SurrenderCdEndTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		GameFaceDataComponent gameFaceDataComponent = ComponentSerializer<GameFaceDataComponent>.Cast(component);
		if (gameFaceDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != gameFaceDataComponent.Net_BattleMapID)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || gameFaceDataComponent.Has_OnRep_Net_BattleMapID))
			{
				gameFaceDataComponent.OnRep_Net_BattleMapID.SaveOldValueParam(gameFaceDataComponent.Net_BattleMapID);
				gameFaceDataComponent.OnRep_Net_BattleMapID.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceDataComponent.OnRep_Net_BattleMapID);
			}
			gameFaceDataComponent.Net_BattleMapID = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != gameFaceDataComponent.Net_SceneId)
		{
			gameFaceDataComponent.Net_SceneId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != gameFaceDataComponent.Net_ModeId)
		{
			gameFaceDataComponent.Net_ModeId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != gameFaceDataComponent.Net_ExtendModeID)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || gameFaceDataComponent.Has_OnRep_Net_ExtendModeID))
			{
				gameFaceDataComponent.OnRep_Net_ExtendModeID.SaveOldValueParam(gameFaceDataComponent.Net_ExtendModeID);
				gameFaceDataComponent.OnRep_Net_ExtendModeID.SaveNewValueParam(num4);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceDataComponent.OnRep_Net_ExtendModeID);
			}
			gameFaceDataComponent.Net_ExtendModeID = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != gameFaceDataComponent.Net_MapGroupID)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || gameFaceDataComponent.Has_OnRep_Net_MapGroupID))
			{
				gameFaceDataComponent.OnRep_Net_MapGroupID.SaveOldValueParam(gameFaceDataComponent.Net_MapGroupID);
				gameFaceDataComponent.OnRep_Net_MapGroupID.SaveNewValueParam(num5);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceDataComponent.OnRep_Net_MapGroupID);
			}
			gameFaceDataComponent.Net_MapGroupID = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		LevelState levelState = (LevelState)stream.ReadInt();
		if (levelState != gameFaceDataComponent.CurLevelState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || gameFaceDataComponent.Has_OnRep_CurLevelState))
			{
				gameFaceDataComponent.OnRep_CurLevelState.SaveOldValueParam(gameFaceDataComponent.CurLevelState);
				gameFaceDataComponent.OnRep_CurLevelState.SaveNewValueParam(levelState);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceDataComponent.OnRep_CurLevelState);
			}
			gameFaceDataComponent.CurLevelState = levelState;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EGameResultPendState eGameResultPendState = (EGameResultPendState)stream.ReadInt();
		if (eGameResultPendState != gameFaceDataComponent.CurActionState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || gameFaceDataComponent.Has_OnRep_CurActionState))
			{
				gameFaceDataComponent.OnRep_CurActionState.SaveOldValueParam(gameFaceDataComponent.CurActionState);
				gameFaceDataComponent.OnRep_CurActionState.SaveNewValueParam(eGameResultPendState);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceDataComponent.OnRep_CurActionState);
			}
			gameFaceDataComponent.CurActionState = eGameResultPendState;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != gameFaceDataComponent.LevelStateChangeFrame)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || gameFaceDataComponent.Has_OnRep_LevelStateChangeFrame))
			{
				gameFaceDataComponent.OnRep_LevelStateChangeFrame.SaveOldValueParam(gameFaceDataComponent.LevelStateChangeFrame);
				gameFaceDataComponent.OnRep_LevelStateChangeFrame.SaveNewValueParam(num6);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameFaceDataComponent.OnRep_LevelStateChangeFrame);
			}
			gameFaceDataComponent.LevelStateChangeFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameFaceDataComponent.playerIDChoosedBossCard);
		}
		else
		{
			stream.ReadValueVersionList(gameFaceDataComponent.playerIDChoosedBossCard);
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != gameFaceDataComponent.SurrenderOpenTime)
		{
			gameFaceDataComponent.SurrenderOpenTime = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num8 = (float)stream.ReadInt() / 1000f;
		if (num8 != gameFaceDataComponent.SurrenderCdEndTime)
		{
			gameFaceDataComponent.SurrenderCdEndTime = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
