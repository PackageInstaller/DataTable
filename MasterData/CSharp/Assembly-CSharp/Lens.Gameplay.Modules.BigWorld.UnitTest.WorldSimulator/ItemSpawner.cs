using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld.UnitTest.WorldSimulator;

public class ItemSpawner : MonoBehaviour
{
	public enum SpawnerType
	{
		Graph,
		ConfigID
	}

	public SpawnerType spawnerType;

	public Graph replaceGraph;

	public int configID;

	public bool Toggle;

	private void Update()
	{
		if (!Toggle)
		{
			return;
		}
		Toggle = false;
		if (spawnerType == SpawnerType.ConfigID)
		{
			EntityManager.CreateItem(new EntityManager.CreateItemData
			{
				configID = configID,
				position = transform.position,
				rotation = transform.rotation
			}, (EntityHandle item) =>
			{
			});
		}
		else if (spawnerType == SpawnerType.Graph)
		{
			EntityHandle entityHandle = EntityManager.CreateItemDirectly(new ItemPropertyInitInfo
			{
				owner = null,
				pos = transform.position - UniversalRenderPipeline.rootNode.position,
				rot = transform.rotation,
				configID = -1,
				CampType = ECampType.Monster,
				configName = transform.name
			});
			if (spawnerType == SpawnerType.Graph && replaceGraph != null)
			{
				entityHandle.entity.GetSystem<AliveGraphSystem>().AttachGraph(replaceGraph);
			}
		}
	}
}
