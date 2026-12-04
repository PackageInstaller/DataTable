using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot 是否在视距内", 0)]
[Category("行为树/Bot")]
public class BATA_CheckAttackRange : BT_ConditionTask
{
	public BBParameter<Vector3> lastKonwPosition;

	protected override bool OnCheck()
	{
		BotTagComponent component = Context.OwnerEntity.GetComponent<BotTagComponent, Game>();
		float num = math.distance(Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition, lastKonwPosition.value.ToFloat3());
		if (component.aiAttr != null && (float)component.aiAttr.ViewRange < num)
		{
			return false;
		}
		return true;
	}
}
