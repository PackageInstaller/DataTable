using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("移除被动技能", 0)]
[Category("行为树/技能")]
public class BTAT_RemovePassiveSkill : BT_ActionTask
{
	[Name("技能Id", 0)]
	public BBParameter<List<int>> PassiveSkillIds = new BBParameter<List<int>>();

	protected override void OnExecute()
	{
		foreach (int item in PassiveSkillIds.value)
		{
			PassiveSkillUtils.RemovePassiveSKill(Context.AttachedEntityWorld, Context.OwnerEntity.ID, Context.OwnerEntity.ID, item);
		}
		EndAction(success: true);
	}
}
