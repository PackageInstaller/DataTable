using BlackJack.BJFramework.Runtime.Resource;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class PhantomSpawner : MonoBehaviour
{
	public Material m_material;

	public SkinnedMeshRenderer[] m_skinnedMeshRenderers;

	public GameObject m_phantomPrefab;

	private static readonly string mcsPhantomPath = "Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Phantom.prefab";

	private void Start()
	{
		if (m_phantomPrefab == null)
		{
			m_phantomPrefab = ResourceManager.Instance.LoadAssetSync<GameObject>(mcsPhantomPath);
		}
	}

	public void CreatePhantom(float p1)
	{
		if (m_skinnedMeshRenderers == null || m_material == null || m_phantomPrefab == null || p1 < 0.01f)
		{
			Debug.LogError("CreatePhantom Error: " + gameObject.name);
			return;
		}
		SkinnedMeshRenderer[] skinnedMeshRenderers = m_skinnedMeshRenderers;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in skinnedMeshRenderers)
		{
			PhantomParticle component = EZ_PoolManager.Spawn(m_phantomPrefab.transform, skinnedMeshRenderer.transform.position, skinnedMeshRenderer.transform.rotation).GetComponent<PhantomParticle>();
			Mesh mesh = new Mesh();
			skinnedMeshRenderer.BakeMesh(mesh);
			component.SetData(mesh, m_material, p1);
		}
	}
}
