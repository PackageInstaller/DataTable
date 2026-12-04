using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("获取自身位置", 0)]
[Category("行为树/Bot")]
public class BTAT_GetSelfPosition : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		if (Context.OwnerEntity == null)
		{
			EndAction(success: false);
			return;
		}
		TransformPositionComponent component = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			EndAction(success: false);
			return;
		}
		Position.value = component.LogicPosition.ToVector3();
		EndAction(success: true);
	}
}
