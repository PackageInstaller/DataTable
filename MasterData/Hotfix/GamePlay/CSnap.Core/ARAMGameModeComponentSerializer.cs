#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ARAMGameModeComponentSerializer : ComponentSerializer<ARAMGameModeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<ARAMTeamStatisData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<ARAMTeamStatisData>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ARAMGameModeComponent aRAMGameModeComponent = ComponentSerializer<ARAMGameModeComponent>.Cast(lhs);
		ARAMGameModeComponent aRAMGameModeComponent2 = ComponentSerializer<ARAMGameModeComponent>.Cast(rhs);
		if (aRAMGameModeComponent == null || aRAMGameModeComponent2 == null)
		{
			return false;
		}
		bool flag = true && aRAMGameModeComponent.TeamStatisDatas == aRAMGameModeComponent2.TeamStatisDatas;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aRAMGameModeComponent.LineBuffAddCount_1.Equals(aRAMGameModeComponent2.LineBuffAddCount_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aRAMGameModeComponent.LineBuffAddCount_2.Equals(aRAMGameModeComponent2.LineBuffAddCount_2);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aRAMGameModeComponent.LineLvUpCount_1.Equals(aRAMGameModeComponent2.LineLvUpCount_1);
		if (!flag)
		{
			return flag;
		}
		return flag && aRAMGameModeComponent.LineLvUpCount_2.Equals(aRAMGameModeComponent2.LineLvUpCount_2);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ARAMGameModeComponent aRAMGameModeComponent = ComponentSerializer<ARAMGameModeComponent>.Cast(from);
		ARAMGameModeComponent aRAMGameModeComponent2 = ComponentSerializer<ARAMGameModeComponent>.Cast(to);
		if (aRAMGameModeComponent == null || aRAMGameModeComponent2 == null)
		{
			return;
		}
		aRAMGameModeComponent2.TeamStatisDatas.Clear();
		foreach (ARAMTeamStatisData teamStatisData in aRAMGameModeComponent.TeamStatisDatas)
		{
			aRAMGameModeComponent2.TeamStatisDatas.Add(teamStatisData);
		}
		aRAMGameModeComponent2.TeamStatisDatas.Version = aRAMGameModeComponent.TeamStatisDatas.Version;
		aRAMGameModeComponent2.LineBuffAddCount_1 = aRAMGameModeComponent.LineBuffAddCount_1;
		aRAMGameModeComponent2.LineBuffAddCount_2 = aRAMGameModeComponent.LineBuffAddCount_2;
		aRAMGameModeComponent2.LineLvUpCount_1 = aRAMGameModeComponent.LineLvUpCount_1;
		aRAMGameModeComponent2.LineLvUpCount_2 = aRAMGameModeComponent.LineLvUpCount_2;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ARAMGameModeComponent aRAMGameModeComponent = ComponentSerializer<ARAMGameModeComponent>.Cast(component);
		if (aRAMGameModeComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(aRAMGameModeComponent.TeamStatisDatas);
			stream.AddUInt(aRAMGameModeComponent.LineBuffAddCount_1);
			stream.AddUInt(aRAMGameModeComponent.LineBuffAddCount_2);
			stream.AddUInt(aRAMGameModeComponent.LineLvUpCount_1);
			stream.AddUInt(aRAMGameModeComponent.LineLvUpCount_2);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		ARAMGameModeComponent aRAMGameModeComponent = ComponentSerializer<ARAMGameModeComponent>.Cast(component);
		if (aRAMGameModeComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(aRAMGameModeComponent.TeamStatisDatas);
		}
		else
		{
			stream.ReadValueVersionList(aRAMGameModeComponent.TeamStatisDatas);
		}
		uint num = stream.ReadUInt();
		if (num != aRAMGameModeComponent.LineBuffAddCount_1)
		{
			aRAMGameModeComponent.LineBuffAddCount_1 = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != aRAMGameModeComponent.LineBuffAddCount_2)
		{
			aRAMGameModeComponent.LineBuffAddCount_2 = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != aRAMGameModeComponent.LineLvUpCount_1)
		{
			aRAMGameModeComponent.LineLvUpCount_1 = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != aRAMGameModeComponent.LineLvUpCount_2)
		{
			aRAMGameModeComponent.LineLvUpCount_2 = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
