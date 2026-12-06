using UnityEngine;

public class OceanQualitySetting : HotBehaviour
{
	private Material _mat;

	private void Start()
	{
		Renderer component = GetComponent<Renderer>();
		if ((bool)component)
		{
			_mat = component.material;
		}
	}

	public void SetUpQualityMode(QualityLevel qualityMode)
	{
		if ((bool)_mat)
		{
			_mat.SetInt("_QualityMode", (int)qualityMode);
			HotQualitySetting.SetOceanMaterialKeyword(qualityMode, _mat);
		}
	}

	public static void SetKeyword(Material material, string keyword, bool enable)
	{
		if (enable)
		{
			material.EnableKeyword(keyword);
		}
		else
		{
			material.DisableKeyword(keyword);
		}
	}
}
