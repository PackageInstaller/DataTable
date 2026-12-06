using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class KW_FFT_HeightData : MonoBehaviour
{
	public delegate void OLAKONOPANH();

	private Material OAIDHLONMFG;

	public RenderTexture HeighDataTexture;

	public Mesh heightDataMesh;

	private GameObject OOCEGNMLJLB;

	private Camera FIDKFDAAMKD;

	private GameObject BHMPIFOPICI;

	private NativeArray<byte> OKDCNAIKLIK;

	private float LJKHGGMOKOA;

	private int DDDAAIGMINL;

	private float HIJFDPKDJJI;

	private float MBPDJBLLKIE = 21231f;

	private bool FNKOFEGKJFF;

	private List<GameObject> FEFDKCABEFJ;

	public event OLAKONOPANH AFGKCAEPCIJ;

	private void GKCPKDIIFCN(int MICLJJNHJEA, float HIBJHHEAIDF)
	{
		LJKHGGMOKOA = HIBJHHEAIDF;
		HeighDataTexture = FBLGOECNBDG.JLCBMPAIHCJ(HeighDataTexture, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.R8, null, JMBIMHFNJDD: false, EBBEOJMKNPD: true);
		BILGIPOJLEN(MICLJJNHJEA, LJKHGGMOKOA * 1.1f);
		if (BHMPIFOPICI == null)
		{
			BHMPIFOPICI = new GameObject("FFT_HeightDataMesh");
			BHMPIFOPICI.AddComponent<MeshRenderer>().sharedMaterial = OAIDHLONMFG;
			BHMPIFOPICI.AddComponent<MeshFilter>();
			BHMPIFOPICI.transform.parent = transform;
			BHMPIFOPICI.transform.localPosition += Vector3.up * MBPDJBLLKIE;
			BHMPIFOPICI.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
		BHMPIFOPICI.GetComponent<MeshFilter>().sharedMesh = heightDataMesh;
		if (OOCEGNMLJLB == null)
		{
			MENGHPCMCDB();
		}
		FIDKFDAAMKD.orthographicSize = LJKHGGMOKOA * 0.5f;
		FIDKFDAAMKD.targetTexture = HeighDataTexture;
		DDDAAIGMINL = MICLJJNHJEA;
		FNKOFEGKJFF = false;
	}

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.NCEJJOPECAA(OAIDHLONMFG);
		FBLGOECNBDG.OHPHKOCAHFB(heightDataMesh, OOCEGNMLJLB, BHMPIFOPICI);
		FBLGOECNBDG.NJPMBDONFMB(HeighDataTexture);
		DDDAAIGMINL = 0;
		if (FEFDKCABEFJ != null)
		{
			foreach (GameObject item in FEFDKCABEFJ)
			{
				FBLGOECNBDG.OHPHKOCAHFB(item);
			}
		}
		FNKOFEGKJFF = false;
	}

	public void CEEEIGNKHIM(int MICLJJNHJEA, float HIBJHHEAIDF, float AMHBBDOEMGO)
	{
		HIJFDPKDJJI = AMHBBDOEMGO;
		if (MICLJJNHJEA != DDDAAIGMINL || LJKHGGMOKOA != HIBJHHEAIDF)
		{
			GKCPKDIIFCN(MICLJJNHJEA, HIBJHHEAIDF);
		}
		FBLGOECNBDG.LBKPPLFJAJP(FIDKFDAAMKD);
		FNKOFEGKJFF = false;
		AsyncGPUReadback.Request(HeighDataTexture, 0, CLAGKMNPFBE);
	}

	private void BILGIPOJLEN(int NEJPLNOJAMH, float NLEPJEHDPIN, bool DAJIKJJHDDA = true)
	{
		if (heightDataMesh == null)
		{
			heightDataMesh = new Mesh();
			heightDataMesh.indexFormat = IndexFormat.UInt32;
		}
		Vector3[] array = new Vector3[(NEJPLNOJAMH + 1) * (NEJPLNOJAMH + 1)];
		Vector2[] array2 = new Vector2[array.Length];
		int[] array3 = new int[NEJPLNOJAMH * NEJPLNOJAMH * 6];
		int num = 0;
		for (int i = 0; i <= NEJPLNOJAMH; i++)
		{
			int num2 = 0;
			while (num2 <= NEJPLNOJAMH)
			{
				if (DAJIKJJHDDA)
				{
					array[num] = new Vector3((float)num2 * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN, 0f, (float)i * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN);
				}
				else
				{
					array[num] = new Vector3((float)num2 * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN, (float)i * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN, 0f);
				}
				array2[num] = new Vector2((float)num2 * NLEPJEHDPIN / (float)NEJPLNOJAMH, (float)i * NLEPJEHDPIN / (float)NEJPLNOJAMH);
				num2++;
				num++;
			}
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		while (num5 < NEJPLNOJAMH)
		{
			int num6 = 0;
			while (num6 < NEJPLNOJAMH)
			{
				array3[num3] = num4;
				array3[num3 + 3] = (array3[num3 + 2] = num4 + 1);
				array3[num3 + 4] = (array3[num3 + 1] = num4 + NEJPLNOJAMH + 1);
				array3[num3 + 5] = num4 + NEJPLNOJAMH + 2;
				num6++;
				num3 += 6;
				num4++;
			}
			num5++;
			num4++;
		}
		heightDataMesh.Clear();
		heightDataMesh.vertices = array;
		heightDataMesh.uv = array2;
		heightDataMesh.triangles = array3;
	}

	public void KHEKPPKCDAI(List<Material> DKIBOEKJJHB)
	{
		if (OAIDHLONMFG == null)
		{
			OAIDHLONMFG = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/KW_FFT_Height.shader");
		}
		if (!DKIBOEKJJHB.Contains(OAIDHLONMFG))
		{
			DKIBOEKJJHB.Add(OAIDHLONMFG);
		}
	}

	public Vector3? JJMOIFLMCJE(Vector3 NMKNAJPAIIM)
	{
		if (!FNKOFEGKJFF)
		{
			return null;
		}
		float lJKHGGMOKOA = LJKHGGMOKOA;
		float num = (NMKNAJPAIIM.x + lJKHGGMOKOA * 0.5f) % lJKHGGMOKOA;
		float num2 = (NMKNAJPAIIM.z + lJKHGGMOKOA * 0.5f) % lJKHGGMOKOA;
		if (num < 0f)
		{
			num = lJKHGGMOKOA + num;
		}
		if (num2 < 0f)
		{
			num2 = lJKHGGMOKOA + num2;
		}
		num = (float)HeighDataTexture.width * (num / lJKHGGMOKOA);
		num2 = (float)HeighDataTexture.height * (num2 / lJKHGGMOKOA);
		int num3 = (int)num + HeighDataTexture.height * (int)num2;
		if (!OKDCNAIKLIK.IsCreated || num3 > OKDCNAIKLIK.Length - 1)
		{
			return NMKNAJPAIIM;
		}
		return new Vector3(NMKNAJPAIIM.x, (float)(int)OKDCNAIKLIK.get_Item(num3) / 255f * 20f - 10f + HIJFDPKDJJI, NMKNAJPAIIM.z);
	}

	private void MENGHPCMCDB()
	{
		OOCEGNMLJLB = new GameObject("FFT_HeightDataCamera");
		OOCEGNMLJLB.transform.parent = transform;
		OOCEGNMLJLB.transform.localPosition += Vector3.up * MBPDJBLLKIE;
		OOCEGNMLJLB.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		FIDKFDAAMKD = OOCEGNMLJLB.AddComponent<Camera>();
		FIDKFDAAMKD.renderingPath = RenderingPath.Forward;
		FIDKFDAAMKD.depthTextureMode = DepthTextureMode.None;
		FIDKFDAAMKD.orthographic = true;
		FIDKFDAAMKD.allowMSAA = false;
		FIDKFDAAMKD.allowHDR = false;
		FIDKFDAAMKD.clearFlags = CameraClearFlags.Color;
		FIDKFDAAMKD.backgroundColor = Color.black;
		FIDKFDAAMKD.nearClipPlane = -10f;
		FIDKFDAAMKD.farClipPlane = 10f;
		FIDKFDAAMKD.enabled = false;
	}

	private void CLAGKMNPFBE(AsyncGPUReadbackRequest FAMFIJKJMEL)
	{
		if (FAMFIJKJMEL.hasError)
		{
			Debug.Log("GPU readback error detected.");
		}
		else if (FAMFIJKJMEL.done)
		{
			OKDCNAIKLIK = FAMFIJKJMEL.GetData<byte>();
			FNKOFEGKJFF = true;
			AFGKCAEPCIJ?.Invoke();
		}
	}
}
