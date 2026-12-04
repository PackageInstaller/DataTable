#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AntiCheatParamLocalComponentSerializer : ComponentSerializer<AntiCheatParamLocalComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 8;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AntiCheatParamLocalComponent antiCheatParamLocalComponent = ComponentSerializer<AntiCheatParamLocalComponent>.Cast(lhs);
		AntiCheatParamLocalComponent antiCheatParamLocalComponent2 = ComponentSerializer<AntiCheatParamLocalComponent>.Cast(rhs);
		if (antiCheatParamLocalComponent == null || antiCheatParamLocalComponent2 == null)
		{
			return false;
		}
		bool flag = true && antiCheatParamLocalComponent.GlobalfireTokenIndex.Equals(antiCheatParamLocalComponent2.GlobalfireTokenIndex);
		if (!flag)
		{
			return flag;
		}
		return flag && antiCheatParamLocalComponent.ACKFGlobalFireTokenIndex.Equals(antiCheatParamLocalComponent2.ACKFGlobalFireTokenIndex);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AntiCheatParamLocalComponent antiCheatParamLocalComponent = ComponentSerializer<AntiCheatParamLocalComponent>.Cast(from);
		AntiCheatParamLocalComponent antiCheatParamLocalComponent2 = ComponentSerializer<AntiCheatParamLocalComponent>.Cast(to);
		if (antiCheatParamLocalComponent != null && antiCheatParamLocalComponent2 != null)
		{
			antiCheatParamLocalComponent2.GlobalfireTokenIndex = antiCheatParamLocalComponent.GlobalfireTokenIndex;
			antiCheatParamLocalComponent2.ACKFGlobalFireTokenIndex = antiCheatParamLocalComponent.ACKFGlobalFireTokenIndex;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AntiCheatParamLocalComponent antiCheatParamLocalComponent = ComponentSerializer<AntiCheatParamLocalComponent>.Cast(component);
		if (antiCheatParamLocalComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(antiCheatParamLocalComponent.GlobalfireTokenIndex);
			stream.AddInt(antiCheatParamLocalComponent.ACKFGlobalFireTokenIndex);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		AntiCheatParamLocalComponent antiCheatParamLocalComponent = ComponentSerializer<AntiCheatParamLocalComponent>.Cast(component);
		if (antiCheatParamLocalComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != antiCheatParamLocalComponent.GlobalfireTokenIndex)
		{
			antiCheatParamLocalComponent.GlobalfireTokenIndex = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != antiCheatParamLocalComponent.ACKFGlobalFireTokenIndex)
		{
			antiCheatParamLocalComponent.ACKFGlobalFireTokenIndex = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
