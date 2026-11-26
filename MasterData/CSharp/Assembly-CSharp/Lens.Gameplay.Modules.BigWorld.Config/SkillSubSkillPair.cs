using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class SkillSubSkillPair
{
	[Label("技能ID")]
	public int skillId;

	[Label("子技能序号")]
	public int subSkillIndex;
}
