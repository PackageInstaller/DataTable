using UnityEngine;

[ExecuteInEditMode]
public class AirWallScaleToMaterial : MonoBehaviour
{
	public Material targetMaterial;

	private void Start()
	{
	}

	private void Update()
	{
		UpdateMaterialProperties();
	}

	private void UpdateMaterialProperties()
	{
		if (targetMaterial != null)
		{
			float x = transform.localScale.x;
			_ = transform.localScale;
			float z = transform.localScale.z;
			targetMaterial.SetFloat("_UVScaleX", x);
			targetMaterial.SetFloat("_UVScaleY", z);
		}
	}
}
