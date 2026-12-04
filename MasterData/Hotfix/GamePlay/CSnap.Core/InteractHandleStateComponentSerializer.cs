#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class InteractHandleStateComponentSerializer : ComponentSerializer<InteractHandleStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 30;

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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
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
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, version3, version4);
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
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractHandleStateComponent interactHandleStateComponent = ComponentSerializer<InteractHandleStateComponent>.Cast(lhs);
		InteractHandleStateComponent interactHandleStateComponent2 = ComponentSerializer<InteractHandleStateComponent>.Cast(rhs);
		if (interactHandleStateComponent == null || interactHandleStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && interactHandleStateComponent.HandleStateId.Equals(interactHandleStateComponent2.HandleStateId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleStateComponent.CurHandleOverCount.Equals(interactHandleStateComponent2.CurHandleOverCount);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactHandleStateComponent.LastHandleOverTime - interactHandleStateComponent2.LastHandleOverTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleStateComponent.LastHandleSuccessEntityId.Equals(interactHandleStateComponent2.LastHandleSuccessEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactHandleStateComponent.CurHandleCd - interactHandleStateComponent2.CurHandleCd) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleStateComponent.WaitInputList == interactHandleStateComponent2.WaitInputList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleStateComponent.FillItemList == interactHandleStateComponent2.FillItemList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleStateComponent.EnterStateFrame.Equals(interactHandleStateComponent2.EnterStateFrame);
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(interactHandleStateComponent.EnterStateTime - interactHandleStateComponent2.EnterStateTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractHandleStateComponent interactHandleStateComponent = ComponentSerializer<InteractHandleStateComponent>.Cast(from);
		InteractHandleStateComponent interactHandleStateComponent2 = ComponentSerializer<InteractHandleStateComponent>.Cast(to);
		if (interactHandleStateComponent == null || interactHandleStateComponent2 == null)
		{
			return;
		}
		interactHandleStateComponent2.HandleStateId = interactHandleStateComponent.HandleStateId;
		interactHandleStateComponent2.CurHandleOverCount = interactHandleStateComponent.CurHandleOverCount;
		interactHandleStateComponent2.LastHandleOverTime = interactHandleStateComponent.LastHandleOverTime;
		interactHandleStateComponent2.LastHandleSuccessEntityId = interactHandleStateComponent.LastHandleSuccessEntityId;
		interactHandleStateComponent2.CurHandleCd = interactHandleStateComponent.CurHandleCd;
		interactHandleStateComponent2.WaitInputList.Clear();
		foreach (uint waitInput in interactHandleStateComponent.WaitInputList)
		{
			interactHandleStateComponent2.WaitInputList.Add(waitInput);
		}
		interactHandleStateComponent2.WaitInputList.Version = interactHandleStateComponent.WaitInputList.Version;
		interactHandleStateComponent2.FillItemList.Clear();
		foreach (int fillItem in interactHandleStateComponent.FillItemList)
		{
			interactHandleStateComponent2.FillItemList.Add(fillItem);
		}
		interactHandleStateComponent2.FillItemList.Version = interactHandleStateComponent.FillItemList.Version;
		interactHandleStateComponent2.EnterStateFrame = interactHandleStateComponent.EnterStateFrame;
		interactHandleStateComponent2.EnterStateTime = interactHandleStateComponent.EnterStateTime;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractHandleStateComponent interactHandleStateComponent = ComponentSerializer<InteractHandleStateComponent>.Cast(component);
		if (interactHandleStateComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(interactHandleStateComponent.HandleStateId);
			stream.AddInt(interactHandleStateComponent.CurHandleOverCount);
			stream.AddInt((int)math.round(interactHandleStateComponent.LastHandleOverTime * 1000f));
			stream.AddUInt(interactHandleStateComponent.LastHandleSuccessEntityId);
			stream.AddInt((int)math.round(interactHandleStateComponent.CurHandleCd * 1000f));
			stream.AddValueVersionList(interactHandleStateComponent.WaitInputList);
			stream.AddValueVersionList(interactHandleStateComponent.FillItemList);
			stream.AddUInt(interactHandleStateComponent.EnterStateFrame);
			stream.AddInt((int)math.round(interactHandleStateComponent.EnterStateTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		InteractHandleStateComponent interactHandleStateComponent = ComponentSerializer<InteractHandleStateComponent>.Cast(component);
		if (interactHandleStateComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != interactHandleStateComponent.HandleStateId)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || interactHandleStateComponent.Has_OnRep_HandleStateId))
			{
				interactHandleStateComponent.OnRep_HandleStateId.SaveOldValueParam(interactHandleStateComponent.HandleStateId);
				interactHandleStateComponent.OnRep_HandleStateId.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(interactHandleStateComponent.OnRep_HandleStateId);
			}
			interactHandleStateComponent.HandleStateId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != interactHandleStateComponent.CurHandleOverCount)
		{
			interactHandleStateComponent.CurHandleOverCount = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != interactHandleStateComponent.LastHandleOverTime)
		{
			interactHandleStateComponent.LastHandleOverTime = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != interactHandleStateComponent.LastHandleSuccessEntityId)
		{
			interactHandleStateComponent.LastHandleSuccessEntityId = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != interactHandleStateComponent.CurHandleCd)
		{
			interactHandleStateComponent.CurHandleCd = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			interactHandleStateComponent.OnRep_WaitInputList.SaveOldValueParam(interactHandleStateComponent.WaitInputList);
			stream.ReadValueVersionList(interactHandleStateComponent.WaitInputList);
			if (interactHandleStateComponent.OnRep_WaitInputList.GetOldValueParam().Version != interactHandleStateComponent.WaitInputList.Version)
			{
				interactHandleStateComponent.OnRep_WaitInputList.SaveNewValueParam(interactHandleStateComponent.WaitInputList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(interactHandleStateComponent.OnRep_WaitInputList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(interactHandleStateComponent.WaitInputList);
		}
		if (flag)
		{
			interactHandleStateComponent.OnRep_FillItemList.SaveOldValueParam(interactHandleStateComponent.FillItemList);
			stream.ReadValueVersionList(interactHandleStateComponent.FillItemList);
			if (interactHandleStateComponent.OnRep_FillItemList.GetOldValueParam().Version != interactHandleStateComponent.FillItemList.Version)
			{
				interactHandleStateComponent.OnRep_FillItemList.SaveNewValueParam(interactHandleStateComponent.FillItemList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(interactHandleStateComponent.OnRep_FillItemList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(interactHandleStateComponent.FillItemList);
		}
		uint num6 = stream.ReadUInt();
		if (num6 != interactHandleStateComponent.EnterStateFrame)
		{
			interactHandleStateComponent.EnterStateFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != interactHandleStateComponent.EnterStateTime)
		{
			interactHandleStateComponent.EnterStateTime = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
