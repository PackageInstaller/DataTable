using UnityEngine;

public class PreTilingTag : MonoBehaviour
{
	public const long IndexGroupConversion = 10000L;

	public long m_TileGoupIndex;

	public SceneHierarchyType m_HierarchyType;

	public bool m_SaveLightmapSetting;

	private bool m_IsInit;

	public void InitData(SceneHierarchyType hierarchyType, long tileGroupIndex, bool saveLightmapSetting)
	{
		if (!m_IsInit)
		{
			m_HierarchyType = hierarchyType;
			m_TileGoupIndex = tileGroupIndex;
			m_SaveLightmapSetting = saveLightmapSetting;
			m_IsInit = true;
		}
	}

	public static long EncryptGroupIndex(int tileSize, int tileIndexX, int tileIndexZ)
	{
		return (long)tileSize * 10000L * 10000 + (long)tileIndexX * 10000L + tileIndexZ;
	}
}
