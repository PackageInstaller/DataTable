#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class InteractOccupyComponentSerializer : ComponentSerializer<InteractOccupyComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractOccupyComponent interactOccupyComponent = ComponentSerializer<InteractOccupyComponent>.Cast(lhs);
		InteractOccupyComponent interactOccupyComponent2 = ComponentSerializer<InteractOccupyComponent>.Cast(rhs);
		if (interactOccupyComponent == null || interactOccupyComponent2 == null)
		{
			return false;
		}
		bool flag = true && interactOccupyComponent.OccupiedTeamId.Equals(interactOccupyComponent2.OccupiedTeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactOccupyComponent.CurOccupyingTeam.Equals(interactOccupyComponent2.CurOccupyingTeam);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactOccupyComponent.OccupyConfig == interactOccupyComponent2.OccupyConfig;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactOccupyComponent.RemainTeamId.Equals(interactOccupyComponent2.RemainTeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactOccupyComponent.RemainValue.Equals(interactOccupyComponent2.RemainValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactOccupyComponent.LastChangeTime - interactOccupyComponent2.LastChangeTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && interactOccupyComponent.FrameChangeFix.Equals(interactOccupyComponent2.FrameChangeFix);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractOccupyComponent interactOccupyComponent = ComponentSerializer<InteractOccupyComponent>.Cast(from);
		InteractOccupyComponent interactOccupyComponent2 = ComponentSerializer<InteractOccupyComponent>.Cast(to);
		if (interactOccupyComponent == null || interactOccupyComponent2 == null)
		{
			return;
		}
		interactOccupyComponent2.OccupiedTeamId = interactOccupyComponent.OccupiedTeamId;
		interactOccupyComponent2.CurOccupyingTeam = interactOccupyComponent.CurOccupyingTeam;
		interactOccupyComponent2.OccupyConfig.Clear();
		foreach (int item in interactOccupyComponent.OccupyConfig)
		{
			interactOccupyComponent2.OccupyConfig.Add(item);
		}
		interactOccupyComponent2.OccupyConfig.Version = interactOccupyComponent.OccupyConfig.Version;
		interactOccupyComponent2.RemainTeamId = interactOccupyComponent.RemainTeamId;
		interactOccupyComponent2.RemainValue = interactOccupyComponent.RemainValue;
		interactOccupyComponent2.LastChangeTime = interactOccupyComponent.LastChangeTime;
		interactOccupyComponent2.FrameChangeFix = interactOccupyComponent.FrameChangeFix;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractOccupyComponent interactOccupyComponent = ComponentSerializer<InteractOccupyComponent>.Cast(component);
		if (interactOccupyComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(interactOccupyComponent.OccupiedTeamId);
			stream.AddInt(interactOccupyComponent.CurOccupyingTeam);
			stream.AddValueVersionList(interactOccupyComponent.OccupyConfig);
			stream.AddInt(interactOccupyComponent.RemainTeamId);
			stream.AddInt(interactOccupyComponent.RemainValue);
			stream.AddInt((int)math.round(interactOccupyComponent.LastChangeTime * 1000f));
			stream.AddInt(interactOccupyComponent.FrameChangeFix);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		InteractOccupyComponent interactOccupyComponent = ComponentSerializer<InteractOccupyComponent>.Cast(component);
		if (interactOccupyComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != interactOccupyComponent.OccupiedTeamId)
		{
			interactOccupyComponent.OccupiedTeamId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != interactOccupyComponent.CurOccupyingTeam)
		{
			interactOccupyComponent.CurOccupyingTeam = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(interactOccupyComponent.OccupyConfig);
		}
		else
		{
			stream.ReadValueVersionList(interactOccupyComponent.OccupyConfig);
		}
		int num3 = stream.ReadInt();
		if (num3 != interactOccupyComponent.RemainTeamId)
		{
			interactOccupyComponent.RemainTeamId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != interactOccupyComponent.RemainValue)
		{
			interactOccupyComponent.RemainValue = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != interactOccupyComponent.LastChangeTime)
		{
			interactOccupyComponent.LastChangeTime = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != interactOccupyComponent.FrameChangeFix)
		{
			interactOccupyComponent.FrameChangeFix = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
