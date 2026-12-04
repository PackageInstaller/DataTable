using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Bot GetLastKonwPosition", 0)]
[Category("行为树/Bot")]
public class BATA_GetLastKonwPosition : BT_ActionTask
{
	public BBParameter<Vector3> lastKonwPosition;

	protected override void OnExecute()
	{
		if (Context.OwnerEntity == null)
		{
			EndAction(success: false);
			return;
		}
		BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (component != null)
		{
			uint entityId = component.LastSene.EntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(entityId);
			if (entity != null && PawnUtil.IsAlive(entity))
			{
				lastKonwPosition.value = component.LastSene.Position.ToVector3();
				EndAction(success: true);
			}
			else
			{
				EndAction(success: false);
			}
		}
		else
		{
			EndAction(success: false);
		}
	}
}
