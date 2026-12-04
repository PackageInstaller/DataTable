#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PVEGameFaceDataComponentSerializer : ComponentSerializer<PVEGameFaceDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 46;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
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
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<long>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<long>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		int num17 = lhs.ReadInt();
		int num18 = rhs.ReadInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		int num19 = lhs.ReadInt();
		int num20 = rhs.ReadInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		int num21 = lhs.ReadInt();
		int num22 = rhs.ReadInt();
		flag = flag && num21.Equals(num22);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num21, num22);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PVEGameFaceDataComponent pVEGameFaceDataComponent = ComponentSerializer<PVEGameFaceDataComponent>.Cast(lhs);
		PVEGameFaceDataComponent pVEGameFaceDataComponent2 = ComponentSerializer<PVEGameFaceDataComponent>.Cast(rhs);
		if (pVEGameFaceDataComponent == null || pVEGameFaceDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(pVEGameFaceDataComponent.BossProgress - pVEGameFaceDataComponent2.BossProgress) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.TimeCapsule.Equals(pVEGameFaceDataComponent2.TimeCapsule);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.LevelStageEnterFrame.Equals(pVEGameFaceDataComponent2.LevelStageEnterFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(pVEGameFaceDataComponent.LevelStageTotalTime - pVEGameFaceDataComponent2.LevelStageTotalTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(pVEGameFaceDataComponent.LevelStageTotalTimeExtend - pVEGameFaceDataComponent2.LevelStageTotalTimeExtend) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.TimeOutSuccess.Equals(pVEGameFaceDataComponent2.TimeOutSuccess);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(pVEGameFaceDataComponent.AllPlayerDeadTime - pVEGameFaceDataComponent2.AllPlayerDeadTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.Net_CurTowerPOIGroupID.Equals(pVEGameFaceDataComponent2.Net_CurTowerPOIGroupID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.VoteRecord == pVEGameFaceDataComponent2.VoteRecord;
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.CurPoiIndex.Equals(pVEGameFaceDataComponent2.CurPoiIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.CurTower2POIIndex.Equals(pVEGameFaceDataComponent2.CurTower2POIIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pVEGameFaceDataComponent.CurTower2StageIndex.Equals(pVEGameFaceDataComponent2.CurTower2StageIndex);
		if (!flag)
		{
			return flag;
		}
		return flag && pVEGameFaceDataComponent.Net_CurTowerID.Equals(pVEGameFaceDataComponent2.Net_CurTowerID);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PVEGameFaceDataComponent pVEGameFaceDataComponent = ComponentSerializer<PVEGameFaceDataComponent>.Cast(from);
		PVEGameFaceDataComponent pVEGameFaceDataComponent2 = ComponentSerializer<PVEGameFaceDataComponent>.Cast(to);
		if (pVEGameFaceDataComponent == null || pVEGameFaceDataComponent2 == null)
		{
			return;
		}
		pVEGameFaceDataComponent2.BossProgress = pVEGameFaceDataComponent.BossProgress;
		pVEGameFaceDataComponent2.TimeCapsule = pVEGameFaceDataComponent.TimeCapsule;
		pVEGameFaceDataComponent2.LevelStageEnterFrame = pVEGameFaceDataComponent.LevelStageEnterFrame;
		pVEGameFaceDataComponent2.LevelStageTotalTime = pVEGameFaceDataComponent.LevelStageTotalTime;
		pVEGameFaceDataComponent2.LevelStageTotalTimeExtend = pVEGameFaceDataComponent.LevelStageTotalTimeExtend;
		pVEGameFaceDataComponent2.TimeOutSuccess = pVEGameFaceDataComponent.TimeOutSuccess;
		pVEGameFaceDataComponent2.AllPlayerDeadTime = pVEGameFaceDataComponent.AllPlayerDeadTime;
		pVEGameFaceDataComponent2.Net_CurTowerPOIGroupID = pVEGameFaceDataComponent.Net_CurTowerPOIGroupID;
		pVEGameFaceDataComponent2.VoteRecord.Clear();
		foreach (long item in pVEGameFaceDataComponent.VoteRecord)
		{
			pVEGameFaceDataComponent2.VoteRecord.Add(item);
		}
		pVEGameFaceDataComponent2.VoteRecord.Version = pVEGameFaceDataComponent.VoteRecord.Version;
		pVEGameFaceDataComponent2.CurPoiIndex = pVEGameFaceDataComponent.CurPoiIndex;
		pVEGameFaceDataComponent2.CurTower2POIIndex = pVEGameFaceDataComponent.CurTower2POIIndex;
		pVEGameFaceDataComponent2.CurTower2StageIndex = pVEGameFaceDataComponent.CurTower2StageIndex;
		pVEGameFaceDataComponent2.Net_CurTowerID = pVEGameFaceDataComponent.Net_CurTowerID;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PVEGameFaceDataComponent pVEGameFaceDataComponent = ComponentSerializer<PVEGameFaceDataComponent>.Cast(component);
		if (pVEGameFaceDataComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(pVEGameFaceDataComponent.BossProgress * 1000f));
			stream.AddInt(pVEGameFaceDataComponent.TimeCapsule);
			stream.AddUInt(pVEGameFaceDataComponent.LevelStageEnterFrame);
			stream.AddInt((int)math.round(pVEGameFaceDataComponent.LevelStageTotalTime * 1000f));
			stream.AddInt((int)math.round(pVEGameFaceDataComponent.LevelStageTotalTimeExtend * 1000f));
			stream.AddInt((int)math.round(pVEGameFaceDataComponent.AllPlayerDeadTime * 1000f));
			stream.AddInt(pVEGameFaceDataComponent.Net_CurTowerPOIGroupID);
			stream.AddValueVersionList(pVEGameFaceDataComponent.VoteRecord);
			stream.AddInt(pVEGameFaceDataComponent.CurPoiIndex);
			stream.AddInt(pVEGameFaceDataComponent.CurTower2POIIndex);
			stream.AddInt(pVEGameFaceDataComponent.CurTower2StageIndex);
			stream.AddInt(pVEGameFaceDataComponent.Net_CurTowerID);
			ulong num = 0uL;
			if (pVEGameFaceDataComponent.TimeOutSuccess)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PVEGameFaceDataComponent pVEGameFaceDataComponent = ComponentSerializer<PVEGameFaceDataComponent>.Cast(component);
		if (pVEGameFaceDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != pVEGameFaceDataComponent.BossProgress)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || pVEGameFaceDataComponent.Has_OnRep_BossProgress))
			{
				pVEGameFaceDataComponent.OnRep_BossProgress.SaveOldValueParam(pVEGameFaceDataComponent.BossProgress);
				pVEGameFaceDataComponent.OnRep_BossProgress.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(pVEGameFaceDataComponent.OnRep_BossProgress);
			}
			pVEGameFaceDataComponent.BossProgress = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != pVEGameFaceDataComponent.TimeCapsule)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || pVEGameFaceDataComponent.Has_OnRep_TimeCapsule))
			{
				pVEGameFaceDataComponent.OnRep_TimeCapsule.SaveOldValueParam(pVEGameFaceDataComponent.TimeCapsule);
				pVEGameFaceDataComponent.OnRep_TimeCapsule.SaveNewValueParam(num2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(pVEGameFaceDataComponent.OnRep_TimeCapsule);
			}
			pVEGameFaceDataComponent.TimeCapsule = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != pVEGameFaceDataComponent.LevelStageEnterFrame)
		{
			pVEGameFaceDataComponent.LevelStageEnterFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != pVEGameFaceDataComponent.LevelStageTotalTime)
		{
			pVEGameFaceDataComponent.LevelStageTotalTime = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != pVEGameFaceDataComponent.LevelStageTotalTimeExtend)
		{
			pVEGameFaceDataComponent.LevelStageTotalTimeExtend = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != pVEGameFaceDataComponent.AllPlayerDeadTime)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || pVEGameFaceDataComponent.Has_OnRep_AllPlayerDeadTime))
			{
				pVEGameFaceDataComponent.OnRep_AllPlayerDeadTime.SaveOldValueParam(pVEGameFaceDataComponent.AllPlayerDeadTime);
				pVEGameFaceDataComponent.OnRep_AllPlayerDeadTime.SaveNewValueParam(num6);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(pVEGameFaceDataComponent.OnRep_AllPlayerDeadTime);
			}
			pVEGameFaceDataComponent.AllPlayerDeadTime = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != pVEGameFaceDataComponent.Net_CurTowerPOIGroupID)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || pVEGameFaceDataComponent.Has_OnRep_Net_CurTowerPOIGroupID))
			{
				pVEGameFaceDataComponent.OnRep_Net_CurTowerPOIGroupID.SaveOldValueParam(pVEGameFaceDataComponent.Net_CurTowerPOIGroupID);
				pVEGameFaceDataComponent.OnRep_Net_CurTowerPOIGroupID.SaveNewValueParam(num7);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(pVEGameFaceDataComponent.OnRep_Net_CurTowerPOIGroupID);
			}
			pVEGameFaceDataComponent.Net_CurTowerPOIGroupID = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			pVEGameFaceDataComponent.OnRep_VoteRecord.SaveOldValueParam(pVEGameFaceDataComponent.VoteRecord);
			stream.ReadValueVersionList(pVEGameFaceDataComponent.VoteRecord);
			if (pVEGameFaceDataComponent.OnRep_VoteRecord.GetOldValueParam().Version != pVEGameFaceDataComponent.VoteRecord.Version)
			{
				pVEGameFaceDataComponent.OnRep_VoteRecord.SaveNewValueParam(pVEGameFaceDataComponent.VoteRecord);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(pVEGameFaceDataComponent.OnRep_VoteRecord);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(pVEGameFaceDataComponent.VoteRecord);
		}
		int num8 = stream.ReadInt();
		if (num8 != pVEGameFaceDataComponent.CurPoiIndex)
		{
			pVEGameFaceDataComponent.CurPoiIndex = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num9 = stream.ReadInt();
		if (num9 != pVEGameFaceDataComponent.CurTower2POIIndex)
		{
			pVEGameFaceDataComponent.CurTower2POIIndex = num9;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num10 = stream.ReadInt();
		if (num10 != pVEGameFaceDataComponent.CurTower2StageIndex)
		{
			pVEGameFaceDataComponent.CurTower2StageIndex = num10;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num11 = stream.ReadInt();
		if (num11 != pVEGameFaceDataComponent.Net_CurTowerID)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || pVEGameFaceDataComponent.Has_OnRep_Net_CurTowerID))
			{
				pVEGameFaceDataComponent.OnRep_Net_CurTowerID.SaveOldValueParam(pVEGameFaceDataComponent.Net_CurTowerID);
				pVEGameFaceDataComponent.OnRep_Net_CurTowerID.SaveNewValueParam(num11);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(pVEGameFaceDataComponent.OnRep_Net_CurTowerID);
			}
			pVEGameFaceDataComponent.Net_CurTowerID = num11;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num12 = stream.ReadByte();
		pVEGameFaceDataComponent.TimeOutSuccess = (num12 & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
