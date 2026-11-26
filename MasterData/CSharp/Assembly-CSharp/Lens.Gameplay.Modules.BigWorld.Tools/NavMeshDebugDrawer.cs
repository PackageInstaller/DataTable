using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools;

[ExecuteInEditMode]
public class NavMeshDebugDrawer : MonoBehaviour
{
	public Material m_material;

	private Mesh navMesh;

	private void Awake()
	{
		m_material = new Material(Shader.Find("Hidden/DebugShader"));
		m_material.SetColor("_Color", new Color(0.5f, 1f, 0.5f));
	}

	private void OnEnable()
	{
		MeshRenderer component = GetComponent<MeshRenderer>();
		if ((bool)component)
		{
			component.enabled = true;
		}
	}

	private void OnDisable()
	{
		MeshRenderer component = GetComponent<MeshRenderer>();
		if ((bool)component)
		{
			component.enabled = false;
		}
	}

	private void Update()
	{
	}
}
