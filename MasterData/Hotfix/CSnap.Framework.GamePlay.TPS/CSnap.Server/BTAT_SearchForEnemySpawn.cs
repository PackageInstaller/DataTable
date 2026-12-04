using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot BTAT_SearchForEnemySpawn", 0)]
[Category("团竞/Bot")]
public class BTAT_SearchForEnemySpawn : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		Position.value = Vector3.zero;
		IAllOfMatcher matcher = Matcher.AllOfTags(1001, 46);
		Entity[] entities = Context.AttachedEntityWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		INavMeshService service = Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7);
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (TeamUtils.IsHostile(Context.AttachedEntityWorld, Context.OwnerEntity, entity))
			{
				float3 roleSpawnPoint = RoleUtil.GetRoleSpawnPoint(entity);
				if (AIUtility.IsValidLocation(roleSpawnPoint) && service.SamplePosition(roleSpawnPoint, out var hitPosition, 5f))
				{
					Position.value = hitPosition.ToVector3();
					EndAction(success: true);
					return;
				}
			}
		}
		EndAction(success: false);
	}
}
