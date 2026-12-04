#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerCurrencyComponentSerializer : ComponentSerializer<PlayerCurrencyComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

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
		PlayerCurrencyComponent playerCurrencyComponent = ComponentSerializer<PlayerCurrencyComponent>.Cast(lhs);
		PlayerCurrencyComponent playerCurrencyComponent2 = ComponentSerializer<PlayerCurrencyComponent>.Cast(rhs);
		if (playerCurrencyComponent == null || playerCurrencyComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerCurrencyComponent.LastAddCurrencyNum.Equals(playerCurrencyComponent2.LastAddCurrencyNum);
		if (!flag)
		{
			return flag;
		}
		return flag && playerCurrencyComponent.TotalCurrencyNum.Equals(playerCurrencyComponent2.TotalCurrencyNum);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerCurrencyComponent playerCurrencyComponent = ComponentSerializer<PlayerCurrencyComponent>.Cast(from);
		PlayerCurrencyComponent playerCurrencyComponent2 = ComponentSerializer<PlayerCurrencyComponent>.Cast(to);
		if (playerCurrencyComponent != null && playerCurrencyComponent2 != null)
		{
			playerCurrencyComponent2.LastAddCurrencyNum = playerCurrencyComponent.LastAddCurrencyNum;
			playerCurrencyComponent2.TotalCurrencyNum = playerCurrencyComponent.TotalCurrencyNum;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerCurrencyComponent playerCurrencyComponent = ComponentSerializer<PlayerCurrencyComponent>.Cast(component);
		if (playerCurrencyComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(playerCurrencyComponent.LastAddCurrencyNum);
			stream.AddInt(playerCurrencyComponent.TotalCurrencyNum);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PlayerCurrencyComponent playerCurrencyComponent = ComponentSerializer<PlayerCurrencyComponent>.Cast(component);
		if (playerCurrencyComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != playerCurrencyComponent.LastAddCurrencyNum)
		{
			playerCurrencyComponent.LastAddCurrencyNum = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != playerCurrencyComponent.TotalCurrencyNum)
		{
			playerCurrencyComponent.TotalCurrencyNum = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
