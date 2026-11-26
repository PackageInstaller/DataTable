using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UnitTest.WorldSimulator;

public class HeroSpawner : MonoBehaviour
{
	public GameObject go;

	public int ID;

	public bool SpawnToggle;

	public bool TeleportToggle;

	public EntityHandle hero;

	private void OnValidate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void Update()
	{
		if (SpawnToggle)
		{
			Spawn(ID);
			SpawnToggle = false;
		}
		if (TeleportToggle)
		{
			EntityManager.ControllingEntity.entity.Transmit(ETransmitType.Warp, new MoveTransmitArgs
			{
				point = transform.position
			});
			TeleportToggle = false;
		}
	}

	private void Spawn(int id)
	{
		ModelManager.Store(go, EntityManager.AVATAR_OBJ_MODEL_INDEX);
		EntityManager.CreateAvatarHero(id, transform.position, transform.rotation, new InjectData.ChampionFormationData(), null, (EntityHandle handle) =>
		{
			EntityManager.MainPlayer.GetEntity<PlayerEntity>().AddChild(handle);
		});
	}
}
