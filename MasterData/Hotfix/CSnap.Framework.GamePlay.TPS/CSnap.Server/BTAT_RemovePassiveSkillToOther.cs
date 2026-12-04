using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("基于目标移除被动技能", 0)]
[Category("行为树/技能")]
public class BTAT_RemovePassiveSkillToOther : BT_ActionTask
{
	[Name("技能组Id", 0)]
	public BBParameter<List<int>> PassiveSkillIds = new BBParameter<List<int>>();

	[Name("目标id", 0)]
	public BBParameter<int> targetEntityId;

	protected override void OnExecute()
	{
		if (targetEntityId.value > 0 && Context.AttachedEntityWorld.GetEntity((uint)targetEntityId.value) != null)
		{
			foreach (int item in PassiveSkillIds.value)
			{
				PassiveSkillUtils.RemovePassiveSKill(Context.AttachedEntityWorld, (uint)targetEntityId.value, Context.OwnerEntity.ID, item);
			}
		}
		EndAction(success: true);
	}
}
