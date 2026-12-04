using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("获取目标高度差（绝对值）", 0)]
[Category("行为树/目标")]
public class BTAT_GetHeightBetweenTarget : BT_ActionTask
{
	public BBParameter<int> TargetId;

	public BBParameter<float> Height;

	protected override void OnExecute()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)TargetId.value);
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(entity);
		CombatActor combatActor2 = PawnUtil.GetCombatActor(Context.OwnerEntity);
		if (combatActor == null || combatActor2 == null)
		{
			EndAction(success: false);
			return;
		}
		float3 logicPos = combatActor.GetLogicPos();
		float3 logicPos2 = combatActor2.GetLogicPos();
		Height.value = math.abs(logicPos.y - logicPos2.y);
		EndAction(success: true);
	}
}
