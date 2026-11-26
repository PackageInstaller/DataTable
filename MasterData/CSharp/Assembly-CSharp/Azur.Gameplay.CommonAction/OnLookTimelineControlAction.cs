using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class OnLookTimelineControlAction : BaseCommonAction
{
	protected override void OnExecute()
	{
		OnLookTimelineControlData onLookTimelineControlData = GetConfigData<OnLookTimelineControlData>();
		if (onLookTimelineControlData == null || onLookTimelineControlData.TimelineID < 0)
		{
			MJLog.LogError("[PlayOnLookTimeline] TimelineID：{0} 不合法 ", onLookTimelineControlData.TimelineID, ELogModule.Story);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>.GetData(onLookTimelineControlData.TimelineID) == null)
		{
			MJLog.LogError("[PlayOnLookTimeline] TimelineID：{0} 不存在", onLookTimelineControlData.TimelineID, ELogModule.Story);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		switch (onLookTimelineControlData.type)
		{
		case OnLookTimelineControlType.Preload:
			if (onLookTimelineControlData.isAsync)
			{
				AzurWorld.OnLookTimelineMgr.PreLoad(onLookTimelineControlData.TimelineID);
			}
			else
			{
				AzurWorld.OnLookTimelineMgr.PreLoadAsync(onLookTimelineControlData.TimelineID);
			}
			break;
		case OnLookTimelineControlType.Start:
			if (onLookTimelineControlData.isAsync)
			{
				AzurWorld.OnLookTimelineMgr.PlayAsync(onLookTimelineControlData.TimelineID);
			}
			else
			{
				AzurWorld.OnLookTimelineMgr.Play(onLookTimelineControlData.TimelineID);
			}
			break;
		case OnLookTimelineControlType.Stop:
			if (onLookTimelineControlData.isHide)
			{
				AzurWorld.OnLookTimelineMgr.Hide(onLookTimelineControlData.TimelineID);
			}
			AzurWorld.OnLookTimelineMgr.Stop(onLookTimelineControlData.TimelineID);
			break;
		case OnLookTimelineControlType.Unload:
			AzurWorld.OnLookTimelineMgr.ReleaseOnLookTimeline(onLookTimelineControlData.TimelineID);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}

	private bool CheckIsMainPlayerTriggered()
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || heroEntity.data == null)
		{
			return false;
		}
		int entityId = heroEntity.data.entityId;
		if (m_CommonBlackBoard.GetValue<int>("entityIdTarget", out var value))
		{
			return value == entityId;
		}
		if (m_CommonBlackBoard.GetValue<int>("entityId", out var value2))
		{
			return value2 == entityId;
		}
		if (m_CommonBlackBoard.GetValue<List<IAreaUint>>("listIAreaUnit", out var value3))
		{
			if (value3 != null)
			{
				foreach (IAreaUint item in value3)
				{
					if (item is HeroEntity { data: not null } heroEntity2 && heroEntity2.data.entityId == entityId)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}
}
