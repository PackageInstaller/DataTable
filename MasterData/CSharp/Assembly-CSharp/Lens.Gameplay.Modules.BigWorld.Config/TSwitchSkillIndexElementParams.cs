using System;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("切换子技能")]
public class TSwitchSkillIndexElementParams : TElementParams
{
	[InspectorName("是否替换技能本身")]
	public bool switchOriginalSkill;

	[InspectorName("原技能ID")]
	public ESkillSlotType skillSlot;

	[InspectorName("目标技能ID")]
	public int skillID;

	[InspectorName("目标子技能序号")]
	public int subSkillIndex;

	[InspectorName("持续时长(ms)")]
	public int duration;

	[InspectorName("生效时是否覆盖技能CD")]
	public bool overrideSkillCDOnExecute;

	[InspectorName("生效时自定义技能CD")]
	public int customSkillCDOnExecute;

	[InspectorName("失效时是否设置技能CD")]
	public bool setSkillCDOnFree;

	[InspectorName("失效时是否使用自定义技能CD")]
	public bool useCustomSkillCDOnFree;

	[InspectorName("失效时自定义技能CD")]
	public int customSkillCDOnFree;

	public override EElementType EElementType => EElementType.SwitchSkillIndexElement;

	public override Type RuntimeType => typeof(SwitchSkillIndexElement);
}
