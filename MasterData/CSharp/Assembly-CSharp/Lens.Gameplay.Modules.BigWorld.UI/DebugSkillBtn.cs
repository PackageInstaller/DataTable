using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugSkillBtn : MonoBehaviour
{
	public LText skillID;

	public LText chargetCnt;

	public LText cd;

	private SkillProperty.Skill skill;

	private EntityHandle entity;

	public void OnCastSkill()
	{
		if (skill == null)
		{
			return;
		}
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		if (entity.entity.data.lockTarget != null)
		{
			Vector3 normalized = (entity.entity.data.lockTarget.entity.data.transform.position - entity.entity.data.transform.position).normalized;
			skillTransmitArgs.direction = new MyVector2(normalized.x, normalized.z);
		}
		entity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.ForceSkillStart, skillTransmitArgs);
	}

	private void Start()
	{
	}

	public void Init(SkillProperty.Skill skill, EntityHandle e)
	{
		entity = e;
		this.skill = skill;
		skillID.text = skill.id.ToString();
	}

	private void Update()
	{
		if (skill != null)
		{
			chargetCnt.text = "充能:" + skill.coolDown.currentChargeCount + " / " + skill.coolDown.chargeMaxCount;
			cd.text = "CD:" + skill.coolDown.coolTime.ToFloat().ToString("F1") + " / " + skill.coolDown.coolDown.ToFloat().ToString("F1");
		}
	}
}
