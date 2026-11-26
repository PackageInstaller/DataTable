using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("将指定的技能的某种属性保存至黑板")]
[Name("技能属性提取器", 0)]
[Icon("Set", false, "")]
public class SkillPropertyExtractor : ActionTask
{
	public enum PropertyType
	{
		[InspectorName("技能施放距离")]
		SkillCastDistance = 1,
		[InspectorName("技能ID")]
		SkillID
	}

	public PropertyType skillPropertyType;

	[RequiredField]
	[Name("技能槽位", 0)]
	public BBParameter<int> skillSlot;

	private SkillProperty.Skill m_skill;

	[BlackboardOnly]
	[ShowIf("skillPropertyType", 2, true)]
	[Name("Result", 0)]
	public BBParameter<int> intResult;

	[BlackboardOnly]
	[ShowIf("skillPropertyType", 1, true)]
	[Name("Result", 0)]
	public BBParameter<float> floatResult;

	protected override string info => $"提取技能槽位[{skillSlot}]的[{skillPropertyType.ToName()}]";

	protected override void OnExecute()
	{
		m_skill = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(skillSlot.value);
		if (m_skill == null)
		{
			EndAction(success: false);
			return;
		}
		switch (skillPropertyType)
		{
		case PropertyType.SkillCastDistance:
			floatResult.value = m_skill.skillDistance;
			break;
		case PropertyType.SkillID:
			intResult.value = m_skill.id;
			break;
		}
		EndAction();
	}
}
