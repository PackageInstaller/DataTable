using System;
using Azur.Gameplay.Rogue;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRogueSkillPointOptions : UIOptions
{
	public Action<RogueSkill> clickSkill;

	public RogueSkill skill;

	public Vector2 centerPosition;

	public override void OnReset()
	{
		base.OnReset();
		clickSkill = null;
		skill = null;
		centerPosition = default;
	}
}
