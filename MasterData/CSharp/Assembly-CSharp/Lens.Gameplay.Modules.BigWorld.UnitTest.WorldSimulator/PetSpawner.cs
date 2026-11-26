using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UnitTest.WorldSimulator;

public class PetSpawner : MonoBehaviour
{
	public int configID;

	public bool Toggle;

	[Label("替换行为树")]
	public BehaviourTree behaviourTree;

	private void Update()
	{
		if (!Toggle)
		{
			return;
		}
		Toggle = false;
		EntityManager.CreatePetEntity(new EntityManager.CreatePetData
		{
			configID = configID,
			position = transform.position,
			rotation = transform.rotation
		}, (EntityHandle entity) =>
		{
			if (EntityManager.ControllingEntity.entity is HeroEntity heroEntity)
			{
				heroEntity.AddPet(entity);
			}
			if (behaviourTree != null)
			{
				entity.entity.GetSystem<AliveGraphSystem>().ChangeAI(behaviourTree);
			}
		});
	}
}
