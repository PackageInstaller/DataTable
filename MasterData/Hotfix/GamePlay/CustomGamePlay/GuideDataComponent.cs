using System;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class GuideDataComponent : BaseComponent
{
	[DontSerialize]
	private GuideDataComponent_NeedCompleteGuideId_OnRepNotify _OnRep_NeedCompleteGuideId;

	[DontSerialize]
	private GuideDataComponent_FlowGraphName_OnRepNotify _OnRep_FlowGraphName;

	[DontSerialize]
	private GuideDataComponent_ClientNeedTriggerGuideData_OnRepNotify _OnRep_ClientNeedTriggerGuideData;

	[ValueChangeNotify]
	public int NeedCompleteGuideId;

	[ValueChangeNotify]
	public string FlowGraphName;

	[ValueChangeNotify]
	public VersionList<int> ClientNeedTriggerGuideData = new VersionList<int>();

	[NonSerialized]
	public int CurrentGuideId;

	[NonSerialized]
	public VersionList<int> GuideCompleteList = new VersionList<int>();

	public GuideDataComponent_NeedCompleteGuideId_OnRepNotify OnRep_NeedCompleteGuideId
	{
		get
		{
			if (_OnRep_NeedCompleteGuideId == null)
			{
				_OnRep_NeedCompleteGuideId = new GuideDataComponent_NeedCompleteGuideId_OnRepNotify();
			}
			return _OnRep_NeedCompleteGuideId;
		}
	}

	public bool Has_OnRep_NeedCompleteGuideId => _OnRep_NeedCompleteGuideId != null;

	public GuideDataComponent_FlowGraphName_OnRepNotify OnRep_FlowGraphName
	{
		get
		{
			if (_OnRep_FlowGraphName == null)
			{
				_OnRep_FlowGraphName = new GuideDataComponent_FlowGraphName_OnRepNotify();
			}
			return _OnRep_FlowGraphName;
		}
	}

	public bool Has_OnRep_FlowGraphName => _OnRep_FlowGraphName != null;

	public GuideDataComponent_ClientNeedTriggerGuideData_OnRepNotify OnRep_ClientNeedTriggerGuideData
	{
		get
		{
			if (_OnRep_ClientNeedTriggerGuideData == null)
			{
				_OnRep_ClientNeedTriggerGuideData = new GuideDataComponent_ClientNeedTriggerGuideData_OnRepNotify();
			}
			return _OnRep_ClientNeedTriggerGuideData;
		}
	}

	public bool Has_OnRep_ClientNeedTriggerGuideData => _OnRep_ClientNeedTriggerGuideData != null;

	public void SetAndSimulateOnRepNeedCompleteGuideId(World world, int newValue)
	{
		OnRep_NeedCompleteGuideId.SaveOldValueParam(NeedCompleteGuideId);
		OnRep_NeedCompleteGuideId.SaveNewValueParam(newValue);
		NeedCompleteGuideId = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_NeedCompleteGuideId);
	}

	public void SetAndSimulateOnRepFlowGraphName(World world, string newValue)
	{
		OnRep_FlowGraphName.SaveOldValueParam(FlowGraphName);
		OnRep_FlowGraphName.SaveNewValueParam(newValue);
		FlowGraphName = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_FlowGraphName);
	}

	public void SetAndSimulateOnRepClientNeedTriggerGuideData(World world, VersionList<int> newValue)
	{
		OnRep_ClientNeedTriggerGuideData.SaveOldValueParam(ClientNeedTriggerGuideData);
		OnRep_ClientNeedTriggerGuideData.SaveNewValueParam(newValue);
		ClientNeedTriggerGuideData = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_ClientNeedTriggerGuideData);
	}

	protected override void OnPartialReset()
	{
		_OnRep_NeedCompleteGuideId?.Reset();
		_OnRep_FlowGraphName?.Reset();
		_OnRep_ClientNeedTriggerGuideData?.Reset();
	}

	public override void OnReset()
	{
		CurrentGuideId = 0;
		NeedCompleteGuideId = 0;
		GuideCompleteList.Clear();
	}
}
