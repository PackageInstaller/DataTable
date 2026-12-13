using UnityEngine;

public class HighPrecisionWaterRampMap : MonoBehaviour
{
	public Material _material;

	[Header("水的高光方向")]
	public Transform mWaterSpecularLightTrm;

	private void OnEnable()
	{
		UpdateSceneGlobalParam();
	}

	private void OnDisable()
	{
	}

	public void Init()
	{
	}

	public void UpdateWaterLightDir()
	{
		SetGlobalOceanLightDir(-mWaterSpecularLightTrm.forward);
	}

	public void UpdateSceneGlobalParam()
	{
		if (!(mWaterSpecularLightTrm == null))
		{
			UpdateWaterLightDir();
		}
	}

	private void SetGlobalOceanLightDir(Vector3 _1)
	{
		Shader.SetGlobalVector("_Global_hpwSpecularLightDir", _1);
	}
}
