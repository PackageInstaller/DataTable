namespace Lens.Gameplay.UI;

public sealed class KiboTrackNodeInfo : NodeTargetInfo
{
	public int petId;

	public int enemyPackId;

	public int enemyIndex;

	public bool fromServerTrack;

	public bool hadBeenActiveLocally;

	public void InitOrUpdate(MapKiboNode node)
	{
		if (node == null)
		{
			Dispose();
			return;
		}
		InitOrUpdate((uint)node.sceneId, node);
		petId = node.petId;
		enemyPackId = node.enemyPackId;
		enemyIndex = node.enemyIndex;
		fromServerTrack = node.fromServerTrack;
	}

	public new void Dispose()
	{
		base.Dispose();
		petId = 0;
		enemyPackId = 0;
		enemyIndex = 0;
		fromServerTrack = false;
		hadBeenActiveLocally = false;
	}
}
