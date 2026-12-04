using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("添加被动*技能组*", 0)]
[Category("行为树/技能")]
public class BTAT_AddPassiveSkillGroup : BT_ActionTask
{
	[Name("技能组Id", 0)]
	public BBParameter<List<int>> PassiveSkillIds = new BBParameter<List<int>>();

	protected override void OnExecute()
	{
		foreach (int item in PassiveSkillIds.value)
		{
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = Context.OwnerEntity.ID;
			passiveGroupFromParams.TargetEntityID = Context.OwnerEntity.ID;
			passiveGroupFromParams.PassiveGroupID = item;
			PassiveGroupFromParams pParams = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(Context.AttachedEntityWorld, pParams);
		}
		EndAction(success: true);
	}
}
