using System;
using UnityEngine;

namespace DarkSpace;

[Serializable]
public struct DzSkillEvent
{
	[SerializeField]
	private LIDNPNCLCJI _skillEventType;

	[SerializeField]
	private DzAniExecuteEvent _dzAniExecuteEvent;

	[SerializeField]
	private DzEffectShowEvent _dzEffectShowEvent;

	[SerializeField]
	private DzHitDamageEvent _dzHitDamageEvent;

	[SerializeField]
	private DzTimelinePlayEvent _dzTimelinePlayEvent;
}
