#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class BoundaryListenerComponentSerializer : ComponentSerializer<BoundaryListenerComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 37;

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
		EBoundaryListenerShape eBoundaryListenerShape = (EBoundaryListenerShape)lhs.ReadInt();
		EBoundaryListenerShape eBoundaryListenerShape2 = (EBoundaryListenerShape)rhs.ReadInt();
		flag = flag && eBoundaryListenerShape.ValueEquals(eBoundaryListenerShape2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eBoundaryListenerShape, eBoundaryListenerShape2);
			return flag;
		}
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, int5, int6);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int3 int7 = default;
		int7.x = lhs.ReadInt();
		int7.y = lhs.ReadInt();
		int7.z = lhs.ReadInt();
		int3 int8 = default;
		int8.x = rhs.ReadInt();
		int8.y = rhs.ReadInt();
		int8.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int7 - int8) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BoundaryListenerComponent boundaryListenerComponent = ComponentSerializer<BoundaryListenerComponent>.Cast(lhs);
		BoundaryListenerComponent boundaryListenerComponent2 = ComponentSerializer<BoundaryListenerComponent>.Cast(rhs);
		if (boundaryListenerComponent == null || boundaryListenerComponent2 == null)
		{
			return false;
		}
		bool flag = true && boundaryListenerComponent.CurInBoudaryTeamType.ValueEquals(boundaryListenerComponent2.CurInBoudaryTeamType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerComponent.InBoundaryList == boundaryListenerComponent2.InBoundaryList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && boundaryListenerComponent.ListenerShape.ValueEquals(boundaryListenerComponent2.ListenerShape);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(boundaryListenerComponent.Center - boundaryListenerComponent2.Center) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(boundaryListenerComponent.Radius - boundaryListenerComponent2.Radius) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(boundaryListenerComponent.HalfExtents - boundaryListenerComponent2.HalfExtents) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BoundaryListenerComponent boundaryListenerComponent = ComponentSerializer<BoundaryListenerComponent>.Cast(from);
		BoundaryListenerComponent boundaryListenerComponent2 = ComponentSerializer<BoundaryListenerComponent>.Cast(to);
		if (boundaryListenerComponent == null || boundaryListenerComponent2 == null)
		{
			return;
		}
		boundaryListenerComponent2.CurInBoudaryTeamType = boundaryListenerComponent.CurInBoudaryTeamType;
		boundaryListenerComponent2.InBoundaryList.Clear();
		foreach (uint inBoundary in boundaryListenerComponent.InBoundaryList)
		{
			boundaryListenerComponent2.InBoundaryList.Add(inBoundary);
		}
		boundaryListenerComponent2.InBoundaryList.Version = boundaryListenerComponent.InBoundaryList.Version;
		boundaryListenerComponent2.ListenerShape = boundaryListenerComponent.ListenerShape;
		boundaryListenerComponent2.Center = boundaryListenerComponent.Center;
		boundaryListenerComponent2.Radius = boundaryListenerComponent.Radius;
		boundaryListenerComponent2.HalfExtents = boundaryListenerComponent.HalfExtents;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BoundaryListenerComponent boundaryListenerComponent = ComponentSerializer<BoundaryListenerComponent>.Cast(component);
		if (boundaryListenerComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)boundaryListenerComponent.CurInBoudaryTeamType);
			stream.AddValueVersionList(boundaryListenerComponent.InBoundaryList);
			stream.AddInt((int)boundaryListenerComponent.ListenerShape);
			stream.AddInt((int)math.round(boundaryListenerComponent.Center.x * 1000f)).AddInt((int)math.round(boundaryListenerComponent.Center.y * 1000f)).AddInt((int)math.round(boundaryListenerComponent.Center.z * 1000f));
			stream.AddInt((int)math.round(boundaryListenerComponent.Radius * 1000f));
			stream.AddInt((int)math.round(boundaryListenerComponent.HalfExtents.x * 1000f)).AddInt((int)math.round(boundaryListenerComponent.HalfExtents.y * 1000f)).AddInt((int)math.round(boundaryListenerComponent.HalfExtents.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		BoundaryListenerComponent boundaryListenerComponent = ComponentSerializer<BoundaryListenerComponent>.Cast(component);
		if (boundaryListenerComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		EInBoundaryListenerTeam eInBoundaryListenerTeam = (EInBoundaryListenerTeam)stream.ReadInt();
		if (eInBoundaryListenerTeam != boundaryListenerComponent.CurInBoudaryTeamType)
		{
			boundaryListenerComponent.CurInBoudaryTeamType = eInBoundaryListenerTeam;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			boundaryListenerComponent.OnRep_InBoundaryList.SaveOldValueParam(boundaryListenerComponent.InBoundaryList);
			stream.ReadValueVersionList(boundaryListenerComponent.InBoundaryList);
			if (boundaryListenerComponent.OnRep_InBoundaryList.GetOldValueParam().Version != boundaryListenerComponent.InBoundaryList.Version)
			{
				boundaryListenerComponent.OnRep_InBoundaryList.SaveNewValueParam(boundaryListenerComponent.InBoundaryList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(boundaryListenerComponent.OnRep_InBoundaryList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(boundaryListenerComponent.InBoundaryList);
		}
		EBoundaryListenerShape eBoundaryListenerShape = (EBoundaryListenerShape)stream.ReadInt();
		if (eBoundaryListenerShape != boundaryListenerComponent.ListenerShape)
		{
			boundaryListenerComponent.ListenerShape = eBoundaryListenerShape;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != boundaryListenerComponent.Center;
		if (bool5.x || bool5.y || bool5.z)
		{
			boundaryListenerComponent.Center = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num = (float)stream.ReadInt() / 1000f;
		if (num != boundaryListenerComponent.Radius)
		{
			boundaryListenerComponent.Radius = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != boundaryListenerComponent.HalfExtents;
		if (bool6.x || bool6.y || bool6.z)
		{
			boundaryListenerComponent.HalfExtents = float6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
