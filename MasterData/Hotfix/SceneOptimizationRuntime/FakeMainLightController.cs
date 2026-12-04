using UnityEngine;

[ExecuteAlways]
public class FakeMainLightController : MonoBehaviour
{
	public Transform m_FakeDirTrans;

	private Material[] m_Mat;

	private int m_FakeMainLightDirID = Shader.PropertyToID("_FakeMainLightDir");

	private void Start()
	{
		m_Mat = GetComponent<MeshRenderer>().sharedMaterials;
	}

	private void Update()
	{
		if (m_Mat != null && !(m_FakeDirTrans == null))
		{
			Material[] mat = m_Mat;
			for (int i = 0; i < mat.Length; i++)
			{
				mat[i].SetVector(m_FakeMainLightDirID, -m_FakeDirTrans.forward.normalized);
			}
		}
	}
}
