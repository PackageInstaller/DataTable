using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UnitTest.WorldSimulator;

public class EnemySpawner : MonoBehaviour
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
		EntityManager.CreateMonsterEntity(new EntityManager.CreateMonsterData
		{
			configID = configID,
			position = transform.position,
			rotation = transform.rotation,
			campType = ECampType.Monster
		}, (EntityHandle handle) =>
		{
			if (behaviourTree != null)
			{
				handle.entity.GetSystem<AliveGraphSystem>().ChangeAI(behaviourTree);
			}
		});
	}
}
