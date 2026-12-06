using System;
using UnityEngine;

namespace VolumetricFogAndMist2;

[ExecuteInEditMode]
public class PointLightManager : MonoBehaviour, KPCJLHENEFD
{
	public const int MAX_POINT_LIGHTS = 16;

	[Tooltip("Point lights are sorted by distance to tracking center object")]
	[Header("Point Light Search Settings")]
	public Transform trackingCenter;

	public float newLightsCheckInterval = 3f;

	[Header("Common Settings")]
	[Tooltip("Global inscattering multiplier for point lights")]
	public float inscattering = 1f;

	[Tooltip("Global intensity multiplier for point lights")]
	public float intensity = 1f;

	[Tooltip("Reduces light intensity near point lights")]
	public float insideAtten;

	private Light[] COMMLEOLPFF;

	private Vector4[] ANMDOGEHNDM;

	private Vector4[] FAHICMKBAMD;

	private float IGAOHNLKGEK;

	public string PDDJFJDOAEA => "Point Light Manager";

	private int IKHBBDHMGLD(Light GNHEODNJNEJ, Light KNMKCCDIEKA)
	{
		if (trackingCenter == null)
		{
			return 0;
		}
		float sqrMagnitude = (GNHEODNJNEJ.transform.position - trackingCenter.position).sqrMagnitude;
		float sqrMagnitude2 = (KNMKCCDIEKA.transform.position - trackingCenter.position).sqrMagnitude;
		if (sqrMagnitude < sqrMagnitude2)
		{
			return -1;
		}
		if (sqrMagnitude > sqrMagnitude2)
		{
			return 1;
		}
		return 0;
	}

	private void PBIHINAOIBM()
	{
		int num = 0;
		int num2 = 0;
		while (num < 16 && num2 < COMMLEOLPFF.Length)
		{
			Light light = COMMLEOLPFF[num2];
			if (!(light == null) && light.isActiveAndEnabled && light.type == LightType.Point)
			{
				Vector3 position = light.transform.position;
				float num3 = light.range * inscattering / 25f;
				float num4 = light.intensity * intensity;
				if (num3 > 0f && num4 > 0f)
				{
					FAHICMKBAMD[num].x = position.x;
					FAHICMKBAMD[num].y = position.y;
					FAHICMKBAMD[num].z = position.z;
					FAHICMKBAMD[num].w = 0f;
					Color color = light.color;
					ANMDOGEHNDM[num].x = color.r * num4;
					ANMDOGEHNDM[num].y = color.g * num4;
					ANMDOGEHNDM[num].z = color.b * num4;
					ANMDOGEHNDM[num].w = num3;
					num++;
				}
			}
			num2++;
		}
		Shader.SetGlobalVectorArray("_VF2_PointLightColor", ANMDOGEHNDM);
		Shader.SetGlobalVectorArray("_VF2_FogPointLightPosition", FAHICMKBAMD);
		Shader.SetGlobalFloat("_VF2_PointLightInsideAtten", insideAtten);
		Shader.SetGlobalInt("_VF2_PointLightCount", num);
	}

	public void ANOEPLPNGGJ(bool OIENAMEDFDM = false)
	{
		if (OIENAMEDFDM || COMMLEOLPFF == null || !Application.isPlaying || (newLightsCheckInterval > 0f && Time.time - IGAOHNLKGEK > newLightsCheckInterval))
		{
			IGAOHNLKGEK = Time.time;
			COMMLEOLPFF = UnityEngine.Object.FindObjectsOfType<Light>();
			Array.Sort(COMMLEOLPFF, IKHBBDHMGLD);
		}
	}

	private void LateUpdate()
	{
		ANOEPLPNGGJ();
		PBIHINAOIBM();
	}

	private void OnEnable()
	{
		if (trackingCenter == null)
		{
			Camera FIDKFDAAMKD = null;
			KHGGJBKEJJI.IKPGOGHDLEI(ref FIDKFDAAMKD);
			if (FIDKFDAAMKD != null)
			{
				trackingCenter = FIDKFDAAMKD.transform;
			}
		}
		if (ANMDOGEHNDM == null || ANMDOGEHNDM.Length != 16)
		{
			ANMDOGEHNDM = new Vector4[16];
		}
		if (FAHICMKBAMD == null || FAHICMKBAMD.Length != 16)
		{
			FAHICMKBAMD = new Vector4[16];
		}
	}
}
