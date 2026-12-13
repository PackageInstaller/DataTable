using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridSelected : BattleGridPrefab
{
	public override Vector3 Offset => new Vector3(0f, 0.01f, 0f);

	public BattleGridSelected(GameObject _1)
		: base(_1)
	{
		m_gameObject.transform.localScale = Vector3.one;
		m_gameObject.transform.rotation = Quaternion.identity;
		m_gameObject.GetOrAddComponent<TweenScale3D>()._0024pub();
		m_decalMeshFilter = m_gameObject.GetOrAddComponent<MeshFilter>();
		m_decalMeshRenderer = m_gameObject.GetOrAddComponent<MeshRenderer>();
		m_decalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		m_decalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		m_decalMeshRenderer.receiveShadows = false;
		m_decalMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	public void UpdateGridMeshAndPosition(Mesh _1, Vector3 _1, Color _1)
	{
		DecalMeshFilter.mesh = _1;
		UpdateVertexColor(_1);
		UpdateGridPosition(_1);
	}

	public void UpdateGridMaterial(ref Material _1)
	{
		m_decalMeshRenderer.material = _1;
	}

	public override void Dispose()
	{
		Object.Destroy(m_gameObject);
	}
}
