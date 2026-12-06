using System;
using UnityEngine;

namespace VolumetricFogAndMist2;

[ExecuteInEditMode]
public class FogVoidManager : MonoBehaviour, KPCJLHENEFD
{
	public const int MAX_FOG_VOID = 8;

	[Header("Void Search Settings")]
	public Transform trackingCenter;

	public float newFogVoidCheckInterval = 3f;

	private FogVoid[] LPOGBGEMOAN;

	private Vector4[] EMJHILLINCJ;

	private float KPGLOLIOAHO;

	private bool GLDFFKPKNDC;

	public string PDDJFJDOAEA => "Fog Void Manager";

	private int PDIIFKFNNFI(FogVoid GFJLEDIDCNG, FogVoid AOFBMHNMJHP)
	{
		float sqrMagnitude = (GFJLEDIDCNG.transform.position - trackingCenter.position).sqrMagnitude;
		float sqrMagnitude2 = (AOFBMHNMJHP.transform.position - trackingCenter.position).sqrMagnitude;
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

	private void HBDNMDALHNG()
	{
		int num = 0;
		int num2 = 0;
		while (num < 8 && num2 < LPOGBGEMOAN.Length)
		{
			FogVoid fogVoid = LPOGBGEMOAN[num2];
			if (!(fogVoid == null) && fogVoid.isActiveAndEnabled)
			{
				Vector3 position = fogVoid.transform.position;
				EMJHILLINCJ[num].x = position.x;
				EMJHILLINCJ[num].y = 10f * (1f - fogVoid.falloff);
				EMJHILLINCJ[num].z = position.z;
				EMJHILLINCJ[num].w = 1f / (0.0001f + fogVoid.radius * fogVoid.radius);
				num++;
			}
			num2++;
		}
		Shader.SetGlobalVectorArray("_VF2_FogVoidPositionAndSizes", EMJHILLINCJ);
		Shader.SetGlobalInt("_VF2_FogVoidCount", num);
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
		if (EMJHILLINCJ == null || EMJHILLINCJ.Length != 8)
		{
			EMJHILLINCJ = new Vector4[8];
		}
	}

	public void OOBMAFNFHCM()
	{
		GLDFFKPKNDC = true;
	}

	public void LBFBLMFEIGH(bool OIENAMEDFDM = false)
	{
		if (OIENAMEDFDM || LPOGBGEMOAN == null || !Application.isPlaying || (newFogVoidCheckInterval > 0f && Time.time - KPGLOLIOAHO > newFogVoidCheckInterval))
		{
			KPGLOLIOAHO = Time.time;
			LPOGBGEMOAN = UnityEngine.Object.FindObjectsOfType<FogVoid>();
			Array.Sort(LPOGBGEMOAN, PDIIFKFNNFI);
		}
	}

	private void LateUpdate()
	{
		if (GLDFFKPKNDC)
		{
			GLDFFKPKNDC = false;
			LBFBLMFEIGH(OIENAMEDFDM: true);
		}
		else
		{
			LBFBLMFEIGH();
		}
		HBDNMDALHNG();
	}
}
