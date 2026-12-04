#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BoundaryListenerChangeS2CReliableSerializer : ComponentSerializer<BoundaryListenerChangeS2CReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 18;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EInBoundaryListenerTeam eInBoundaryListenerTeam = (EInBoundaryListenerTeam)lhs.ReadInt();
		EInBoundaryListenerTeam eInBoundaryListenerTeam2 = (EInBoundaryListenerTeam)rhs.ReadInt();
		flag = flag && eInBoundaryListenerTeam.ValueEquals(eInBoundaryListenerTeam2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eInBoundaryListenerTeam, eInBoundaryListenerTeam2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable = ComponentSerializer<BoundaryListenerChangeS2CReliable>.Cast(lhs);
		BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable2 = ComponentSerializer<BoundaryListenerChangeS2CReliable>.Cast(rhs);
		if (boundaryListenerChangeS2CReliable == null || boundaryListenerChangeS2CReliable2 == null)
		{
			return false;
		}
		bool flag = true && boundaryListenerChangeS2CReliable.InBoundaryTeamType.ValueEquals(boundaryListenerChangeS2CReliable2.InBoundaryTeamType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerChangeS2CReliable.InBoundaryChangeList == boundaryListenerChangeS2CReliable2.InBoundaryChangeList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerChangeS2CReliable.Consumed.Equals(boundaryListenerChangeS2CReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerChangeS2CReliable.RequestFrame.Equals(boundaryListenerChangeS2CReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerChangeS2CReliable.CheckEntityID.Equals(boundaryListenerChangeS2CReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerChangeS2CReliable.CheckKeepFrame.Equals(boundaryListenerChangeS2CReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerChangeS2CReliable.UnDiscard.Equals(boundaryListenerChangeS2CReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && boundaryListenerChangeS2CReliable.WaitCheckEntity.Equals(boundaryListenerChangeS2CReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable = ComponentSerializer<BoundaryListenerChangeS2CReliable>.Cast(from);
		BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable2 = ComponentSerializer<BoundaryListenerChangeS2CReliable>.Cast(to);
		if (boundaryListenerChangeS2CReliable == null || boundaryListenerChangeS2CReliable2 == null)
		{
			return;
		}
		boundaryListenerChangeS2CReliable2.InBoundaryTeamType = boundaryListenerChangeS2CReliable.InBoundaryTeamType;
		boundaryListenerChangeS2CReliable2.InBoundaryChangeList.Clear();
		foreach (uint inBoundaryChange in boundaryListenerChangeS2CReliable.InBoundaryChangeList)
		{
			boundaryListenerChangeS2CReliable2.InBoundaryChangeList.Add(inBoundaryChange);
		}
		boundaryListenerChangeS2CReliable2.InBoundaryChangeList.Version = boundaryListenerChangeS2CReliable.InBoundaryChangeList.Version;
		boundaryListenerChangeS2CReliable2.Consumed = boundaryListenerChangeS2CReliable.Consumed;
		boundaryListenerChangeS2CReliable2.RequestFrame = boundaryListenerChangeS2CReliable.RequestFrame;
		boundaryListenerChangeS2CReliable2.CheckEntityID = boundaryListenerChangeS2CReliable.CheckEntityID;
		boundaryListenerChangeS2CReliable2.CheckKeepFrame = boundaryListenerChangeS2CReliable.CheckKeepFrame;
		boundaryListenerChangeS2CReliable2.UnDiscard = boundaryListenerChangeS2CReliable.UnDiscard;
		boundaryListenerChangeS2CReliable2.WaitCheckEntity = boundaryListenerChangeS2CReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable = ComponentSerializer<BoundaryListenerChangeS2CReliable>.Cast(component);
		if (boundaryListenerChangeS2CReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)boundaryListenerChangeS2CReliable.InBoundaryTeamType);
			stream.AddValueVersionList(boundaryListenerChangeS2CReliable.InBoundaryChangeList);
			stream.AddUInt(boundaryListenerChangeS2CReliable.RequestFrame);
			stream.AddUInt(boundaryListenerChangeS2CReliable.CheckEntityID);
			stream.AddUInt(boundaryListenerChangeS2CReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (boundaryListenerChangeS2CReliable.Consumed)
			{
				num |= 1;
			}
			if (boundaryListenerChangeS2CReliable.UnDiscard)
			{
				num |= 2;
			}
			if (boundaryListenerChangeS2CReliable.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		BoundaryListenerChangeS2CReliable boundaryListenerChangeS2CReliable = ComponentSerializer<BoundaryListenerChangeS2CReliable>.Cast(component);
		if (boundaryListenerChangeS2CReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		EInBoundaryListenerTeam eInBoundaryListenerTeam = (EInBoundaryListenerTeam)stream.ReadInt();
		if (eInBoundaryListenerTeam != boundaryListenerChangeS2CReliable.InBoundaryTeamType)
		{
			boundaryListenerChangeS2CReliable.InBoundaryTeamType = eInBoundaryListenerTeam;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(boundaryListenerChangeS2CReliable.InBoundaryChangeList);
		}
		else
		{
			stream.ReadValueVersionList(boundaryListenerChangeS2CReliable.InBoundaryChangeList);
		}
		uint num = stream.ReadUInt();
		if (num != boundaryListenerChangeS2CReliable.RequestFrame)
		{
			boundaryListenerChangeS2CReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != boundaryListenerChangeS2CReliable.CheckEntityID)
		{
			boundaryListenerChangeS2CReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != boundaryListenerChangeS2CReliable.CheckKeepFrame)
		{
			boundaryListenerChangeS2CReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		boundaryListenerChangeS2CReliable.Consumed = (num4 & 1) != 0;
		boundaryListenerChangeS2CReliable.UnDiscard = (num4 & 2) != 0;
		boundaryListenerChangeS2CReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
