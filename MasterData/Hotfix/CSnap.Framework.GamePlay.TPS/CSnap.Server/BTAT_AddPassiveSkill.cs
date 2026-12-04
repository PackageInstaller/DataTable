using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("添加被动技能", 0)]
[Category("行为树/技能")]
public class BTAT_AddPassiveSkill : BT_ActionTask
{
	[Name("技能Id", 0)]
	public BBParameter<List<int>> PassiveSkillIds = new BBParameter<List<int>>();

	protected override void OnExecute()
	{
		foreach (int item in PassiveSkillIds.value)
		{
			PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
			fromParams.targetEntity = Context.OwnerEntity;
			fromParams.casterEntity = Context.OwnerEntity;
			fromParams.skillId = item;
			PassiveSkillUtils.AddPassiveSkill(Context.AttachedEntityWorld, fromParams);
		}
		EndAction(success: true);
	}
}
