#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class AISpecialNavigationComponentSerializer : ComponentSerializer<AISpecialNavigationComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 12;

	protected override byte TypeQualifiers => 8;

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
		ENavigationSpecialPathType eNavigationSpecialPathType = (ENavigationSpecialPathType)lhs.ReadByte();
		ENavigationSpecialPathType eNavigationSpecialPathType2 = (ENavigationSpecialPathType)rhs.ReadByte();
		flag = flag && eNavigationSpecialPathType.ValueEquals(eNavigationSpecialPathType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, eNavigationSpecialPathType, eNavigationSpecialPathType2);
			return flag;
		}
		ENavigationLinkTraverseType eNavigationLinkTraverseType = (ENavigationLinkTraverseType)lhs.ReadByte();
		ENavigationLinkTraverseType eNavigationLinkTraverseType2 = (ENavigationLinkTraverseType)rhs.ReadByte();
		flag = flag && eNavigationLinkTraverseType.ValueEquals(eNavigationLinkTraverseType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eNavigationLinkTraverseType, eNavigationLinkTraverseType2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AISpecialNavigationComponent aISpecialNavigationComponent = ComponentSerializer<AISpecialNavigationComponent>.Cast(lhs);
		AISpecialNavigationComponent aISpecialNavigationComponent2 = ComponentSerializer<AISpecialNavigationComponent>.Cast(rhs);
		if (aISpecialNavigationComponent == null || aISpecialNavigationComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(aISpecialNavigationComponent.Duration - aISpecialNavigationComponent2.Duration) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aISpecialNavigationComponent.SpecialPathType.ValueEquals(aISpecialNavigationComponent2.SpecialPathType);
		if (!flag)
		{
			return flag;
		}
		return flag && aISpecialNavigationComponent.LinkTraverseType.ValueEquals(aISpecialNavigationComponent2.LinkTraverseType);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AISpecialNavigationComponent aISpecialNavigationComponent = ComponentSerializer<AISpecialNavigationComponent>.Cast(from);
		AISpecialNavigationComponent aISpecialNavigationComponent2 = ComponentSerializer<AISpecialNavigationComponent>.Cast(to);
		if (aISpecialNavigationComponent != null && aISpecialNavigationComponent2 != null)
		{
			aISpecialNavigationComponent2.Duration = aISpecialNavigationComponent.Duration;
			aISpecialNavigationComponent2.SpecialPathType = aISpecialNavigationComponent.SpecialPathType;
			aISpecialNavigationComponent2.LinkTraverseType = aISpecialNavigationComponent.LinkTraverseType;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AISpecialNavigationComponent aISpecialNavigationComponent = ComponentSerializer<AISpecialNavigationComponent>.Cast(component);
		if (aISpecialNavigationComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(aISpecialNavigationComponent.Duration * 1000f));
			stream.AddByte((byte)aISpecialNavigationComponent.SpecialPathType);
			stream.AddByte((byte)aISpecialNavigationComponent.LinkTraverseType);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		AISpecialNavigationComponent aISpecialNavigationComponent = ComponentSerializer<AISpecialNavigationComponent>.Cast(component);
		if (aISpecialNavigationComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != aISpecialNavigationComponent.Duration)
		{
			aISpecialNavigationComponent.Duration = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ENavigationSpecialPathType eNavigationSpecialPathType = (ENavigationSpecialPathType)stream.ReadByte();
		if (eNavigationSpecialPathType != aISpecialNavigationComponent.SpecialPathType)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || aISpecialNavigationComponent.Has_OnRep_SpecialPathType))
			{
				aISpecialNavigationComponent.OnRep_SpecialPathType.SaveOldValueParam(aISpecialNavigationComponent.SpecialPathType);
				aISpecialNavigationComponent.OnRep_SpecialPathType.SaveNewValueParam(eNavigationSpecialPathType);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(aISpecialNavigationComponent.OnRep_SpecialPathType);
			}
			aISpecialNavigationComponent.SpecialPathType = eNavigationSpecialPathType;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ENavigationLinkTraverseType eNavigationLinkTraverseType = (ENavigationLinkTraverseType)stream.ReadByte();
		if (eNavigationLinkTraverseType != aISpecialNavigationComponent.LinkTraverseType)
		{
			aISpecialNavigationComponent.LinkTraverseType = eNavigationLinkTraverseType;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
