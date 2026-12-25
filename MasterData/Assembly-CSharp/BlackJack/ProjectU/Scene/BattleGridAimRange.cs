using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridAimRange : BattleGridPrefab
{
	public override Vector3 Offset => new Vector3(0f, 0.002f, 0f);

	public BattleGridAimRange(GameObject p1)
		: base(p1)
	{
		m_gameObject.transform.localScale = Vector3.one;
		m_gameObject.transform.rotation = Quaternion.identity;
		m_decalMeshFilter = m_gameObject.GetOrAddComponent<MeshFilter>();
		m_decalMeshRenderer = m_gameObject.GetOrAddComponent<MeshRenderer>();
		m_decalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		m_decalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		m_decalMeshRenderer.receiveShadows = false;
		m_decalMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	public void UpdateGridMeshAndPosition(Mesh p1, Vector3 p2)
	{
		DecalMeshFilter.mesh = p1;
		UpdateGridPosition(p2);
	}

	public void UpdateGridMaterial(ref Material p1, Color p2)
	{
		m_decalMeshRenderer.material = p1;
		UpdateVertexColor(p2);
	}

	public override void Dispose()
	{
		Object.Destroy(m_gameObject);
	}
}
