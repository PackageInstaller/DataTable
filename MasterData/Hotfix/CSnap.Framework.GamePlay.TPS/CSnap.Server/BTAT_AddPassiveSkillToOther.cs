using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("基于目标添加被动技能", 0)]
[Category("行为树/技能")]
public class BTAT_AddPassiveSkillToOther : BT_ActionTask
{
	[Name("技能Id", 0)]
	public BBParameter<List<int>> PassiveSkillIds = new BBParameter<List<int>>();

	[Name("目标id", 0)]
	public BBParameter<int> targetEntityId;

	protected override void OnExecute()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)targetEntityId.value);
		if (entity != null)
		{
			foreach (int item in PassiveSkillIds.value)
			{
				PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
				fromParams.targetEntity = entity;
				fromParams.casterEntity = Context.OwnerEntity;
				fromParams.skillId = item;
				PassiveSkillUtils.AddPassiveSkill(Context.AttachedEntityWorld, fromParams);
			}
		}
		EndAction(success: true);
	}
}
