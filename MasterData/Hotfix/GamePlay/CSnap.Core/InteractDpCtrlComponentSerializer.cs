#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class InteractDpCtrlComponentSerializer : ComponentSerializer<InteractDpCtrlComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 9;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractDpCtrlComponent interactDpCtrlComponent = ComponentSerializer<InteractDpCtrlComponent>.Cast(lhs);
		InteractDpCtrlComponent interactDpCtrlComponent2 = ComponentSerializer<InteractDpCtrlComponent>.Cast(rhs);
		if (interactDpCtrlComponent == null || interactDpCtrlComponent2 == null)
		{
			return false;
		}
		bool flag = true && interactDpCtrlComponent.ParentOrganId.Equals(interactDpCtrlComponent2.ParentOrganId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactDpCtrlComponent.CtrlIndex.Equals(interactDpCtrlComponent2.CtrlIndex);
		if (!flag)
		{
			return flag;
		}
		return flag && interactDpCtrlComponent.AllCtrlIndexList == interactDpCtrlComponent2.AllCtrlIndexList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractDpCtrlComponent interactDpCtrlComponent = ComponentSerializer<InteractDpCtrlComponent>.Cast(from);
		InteractDpCtrlComponent interactDpCtrlComponent2 = ComponentSerializer<InteractDpCtrlComponent>.Cast(to);
		if (interactDpCtrlComponent == null || interactDpCtrlComponent2 == null)
		{
			return;
		}
		interactDpCtrlComponent2.ParentOrganId = interactDpCtrlComponent.ParentOrganId;
		interactDpCtrlComponent2.CtrlIndex = interactDpCtrlComponent.CtrlIndex;
		interactDpCtrlComponent2.AllCtrlIndexList.Clear();
		foreach (int allCtrlIndex in interactDpCtrlComponent.AllCtrlIndexList)
		{
			interactDpCtrlComponent2.AllCtrlIndexList.Add(allCtrlIndex);
		}
		interactDpCtrlComponent2.AllCtrlIndexList.Version = interactDpCtrlComponent.AllCtrlIndexList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractDpCtrlComponent interactDpCtrlComponent = ComponentSerializer<InteractDpCtrlComponent>.Cast(component);
		if (interactDpCtrlComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(interactDpCtrlComponent.ParentOrganId);
			stream.AddInt(interactDpCtrlComponent.CtrlIndex);
			stream.AddValueVersionList(interactDpCtrlComponent.AllCtrlIndexList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		InteractDpCtrlComponent interactDpCtrlComponent = ComponentSerializer<InteractDpCtrlComponent>.Cast(component);
		if (interactDpCtrlComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != interactDpCtrlComponent.ParentOrganId)
		{
			interactDpCtrlComponent.ParentOrganId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != interactDpCtrlComponent.CtrlIndex)
		{
			interactDpCtrlComponent.CtrlIndex = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(interactDpCtrlComponent.AllCtrlIndexList);
		}
		else
		{
			stream.ReadValueVersionList(interactDpCtrlComponent.AllCtrlIndexList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
