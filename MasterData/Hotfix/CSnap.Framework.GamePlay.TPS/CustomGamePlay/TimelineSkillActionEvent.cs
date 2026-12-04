using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.SkillActionInstantEvent, typeof(LogicTimelineSkillActionTrack), 20)]
public class TimelineSkillActionEvent : LogicTimelineInstantEventBase
{
	public List<int> BindingActionIDList = new List<int>();

	protected List<SkillActionBase> SkillActionList = new List<SkillActionBase>();

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
		if (instantArgs is TimelineSkillActionInitArgs timelineSkillActionInitArgs)
		{
			for (int i = 0; i < timelineSkillActionInitArgs.BindingActionList.Count; i++)
			{
				BindingActionIDList.Add(timelineSkillActionInitArgs.BindingActionList.get_Item(i));
			}
		}
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineSkillActionEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineSkillActionEvent>();
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int i = 0; i < BindingActionIDList.Count; i++)
		{
			list.Add(BindingActionIDList.get_Item(i));
		}
		oneObject.BindingActionIDList = list;
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
	{
		if (BindingActionIDList.Count <= 0)
		{
			return;
		}
		FSkillActionExecuteParam executeParam = new FSkillActionExecuteParam
		{
			SkillActionExecuteWay = ESkillActionExecuteWay.Ability,
			BDSource = new BDSource
			{
				SourceType = EBDSourceType.Ability,
				BDSourceId = (uint)AbilityID
			},
			RankFactor = RankFactor.Default
		};
		TbSkillActionConfig tbSkillActionConfig = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig;
		for (int i = 0; i < BindingActionIDList.Count; i++)
		{
			if (tbSkillActionConfig.DataMap.TryGetValue(BindingActionIDList.get_Item(i), out var value))
			{
				PassiveSkillUtils.ExcuteSkillAction(OwnerWorld, OwnerEntityID, CasterEntityID, CasterEntityID, value, executeParam);
			}
		}
	}

	public override void OnReset()
	{
		SkillActionList.Clear();
		BindingActionIDList.Clear();
	}
}
