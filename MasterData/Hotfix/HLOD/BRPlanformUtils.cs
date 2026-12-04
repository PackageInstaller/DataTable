using UnityEngine;

[ExecuteInEditMode]
public class BRPlanformUtils : MonoBehaviour
{
	public Material m_BRMaterial;

	public const int CutOffAreaArrayCount = 8;

	public const int CutOffAreaBit = 22;

	public float[] m_CutoffAreaArray = new float[8];

	public static int m_BrPlanformPropertyID = Shader.PropertyToID("_CutOffAreaArray");

	private void Awake()
	{
	}

	private void FetchBRMaterial()
	{
		MeshRenderer component = GetComponent<MeshRenderer>();
		if (!(component == null))
		{
			m_BRMaterial = component.sharedMaterial;
		}
	}
}
