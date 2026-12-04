#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GuideDataComponentSerializer : ComponentSerializer<GuideDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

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
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, text, text2);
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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GuideDataComponent guideDataComponent = ComponentSerializer<GuideDataComponent>.Cast(lhs);
		GuideDataComponent guideDataComponent2 = ComponentSerializer<GuideDataComponent>.Cast(rhs);
		if (guideDataComponent == null || guideDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && guideDataComponent.NeedCompleteGuideId.Equals(guideDataComponent2.NeedCompleteGuideId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideDataComponent.FlowGraphName.Equals(guideDataComponent2.FlowGraphName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideDataComponent.ClientNeedTriggerGuideData == guideDataComponent2.ClientNeedTriggerGuideData;
		if (!flag)
		{
			return flag;
		}
		flag = flag && guideDataComponent.CurrentGuideId.Equals(guideDataComponent2.CurrentGuideId);
		if (!flag)
		{
			return flag;
		}
		return flag && guideDataComponent.GuideCompleteList == guideDataComponent2.GuideCompleteList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GuideDataComponent guideDataComponent = ComponentSerializer<GuideDataComponent>.Cast(from);
		GuideDataComponent guideDataComponent2 = ComponentSerializer<GuideDataComponent>.Cast(to);
		if (guideDataComponent == null || guideDataComponent2 == null)
		{
			return;
		}
		guideDataComponent2.NeedCompleteGuideId = guideDataComponent.NeedCompleteGuideId;
		guideDataComponent2.FlowGraphName = guideDataComponent.FlowGraphName;
		guideDataComponent2.ClientNeedTriggerGuideData.Clear();
		foreach (int clientNeedTriggerGuideDatum in guideDataComponent.ClientNeedTriggerGuideData)
		{
			guideDataComponent2.ClientNeedTriggerGuideData.Add(clientNeedTriggerGuideDatum);
		}
		guideDataComponent2.ClientNeedTriggerGuideData.Version = guideDataComponent.ClientNeedTriggerGuideData.Version;
		guideDataComponent2.CurrentGuideId = guideDataComponent.CurrentGuideId;
		guideDataComponent2.GuideCompleteList.Clear();
		foreach (int guideComplete in guideDataComponent.GuideCompleteList)
		{
			guideDataComponent2.GuideCompleteList.Add(guideComplete);
		}
		guideDataComponent2.GuideCompleteList.Version = guideDataComponent.GuideCompleteList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GuideDataComponent guideDataComponent = ComponentSerializer<GuideDataComponent>.Cast(component);
		if (guideDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(guideDataComponent.NeedCompleteGuideId);
			stream.AddString(guideDataComponent.FlowGraphName);
			stream.AddValueVersionList(guideDataComponent.ClientNeedTriggerGuideData);
			stream.AddInt(guideDataComponent.CurrentGuideId);
			stream.AddValueVersionList(guideDataComponent.GuideCompleteList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		GuideDataComponent guideDataComponent = ComponentSerializer<GuideDataComponent>.Cast(component);
		if (guideDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != guideDataComponent.NeedCompleteGuideId)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || guideDataComponent.Has_OnRep_NeedCompleteGuideId))
			{
				guideDataComponent.OnRep_NeedCompleteGuideId.SaveOldValueParam(guideDataComponent.NeedCompleteGuideId);
				guideDataComponent.OnRep_NeedCompleteGuideId.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(guideDataComponent.OnRep_NeedCompleteGuideId);
			}
			guideDataComponent.NeedCompleteGuideId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			guideDataComponent.OnRep_FlowGraphName.SaveOldValueParam(guideDataComponent.FlowGraphName);
			guideDataComponent.FlowGraphName = stream.ReadString();
			if (guideDataComponent.OnRep_FlowGraphName.GetOldValueParam() != guideDataComponent.FlowGraphName)
			{
				guideDataComponent.OnRep_FlowGraphName.SaveNewValueParam(guideDataComponent.FlowGraphName);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(guideDataComponent.OnRep_FlowGraphName);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			guideDataComponent.FlowGraphName = stream.ReadString();
		}
		if (flag)
		{
			guideDataComponent.OnRep_ClientNeedTriggerGuideData.SaveOldValueParam(guideDataComponent.ClientNeedTriggerGuideData);
			stream.ReadValueVersionList(guideDataComponent.ClientNeedTriggerGuideData);
			if (guideDataComponent.OnRep_ClientNeedTriggerGuideData.GetOldValueParam().Version != guideDataComponent.ClientNeedTriggerGuideData.Version)
			{
				guideDataComponent.OnRep_ClientNeedTriggerGuideData.SaveNewValueParam(guideDataComponent.ClientNeedTriggerGuideData);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(guideDataComponent.OnRep_ClientNeedTriggerGuideData);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(guideDataComponent.ClientNeedTriggerGuideData);
		}
		int num2 = stream.ReadInt();
		if (num2 != guideDataComponent.CurrentGuideId)
		{
			guideDataComponent.CurrentGuideId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(guideDataComponent.GuideCompleteList);
		}
		else
		{
			stream.ReadValueVersionList(guideDataComponent.GuideCompleteList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
