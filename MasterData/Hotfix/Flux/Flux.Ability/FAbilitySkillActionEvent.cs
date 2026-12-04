using System.Collections.Generic;
using CustomGamePlay;
using Flux.AbilityTrack;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/SkillActionTrack", typeof(FSkillActionTrack))]
public class FAbilitySkillActionEvent : FAbilityInstantEvent
{
	[Header("这一帧要执行的所有SkillAction")]
	public List<int> skillActionList = new List<int>();

	public override string Text => string.Join(", ", skillActionList);

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return new TimelineSkillActionEvent
		{
			ExecuteFrame = Start,
			BindingActionIDList = new List<int>(skillActionList)
		};
	}
}
