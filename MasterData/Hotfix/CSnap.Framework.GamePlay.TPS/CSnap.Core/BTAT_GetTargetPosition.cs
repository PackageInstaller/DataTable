using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("获取目标位置", 0)]
[Category("行为树/目标")]
public class BTAT_GetTargetPosition : BT_ActionTask
{
	public BBParameter<int> TargetID;

	public BBParameter<Vector3> TargetPosition;

	protected override void OnExecute()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)TargetID.value);
		if (entity == null || !PawnUtil.IsAlive(entity))
		{
			EndAction(success: false);
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(entity);
		TargetPosition.value = combatActor.GetLogicPos().ToUnityVector3();
		EndAction(success: true);
	}
}
