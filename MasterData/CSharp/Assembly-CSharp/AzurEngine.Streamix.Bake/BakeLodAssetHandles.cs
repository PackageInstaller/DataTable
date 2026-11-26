namespace AzurEngine.Streamix.Bake;

public class BakeLodAssetHandles
{
	public int ArchetypeId;

	public string PrefabHash;

	public int LodLevel;

	public BakeAssetHandle[] MeshHandles;

	public BakeAssetHandle[][] MatHandles;

	public bool Loading;

	public bool InUse;

	public float lastUsedTime;
}
