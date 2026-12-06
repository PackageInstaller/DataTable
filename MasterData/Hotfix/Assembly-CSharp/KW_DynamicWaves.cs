using System;
using System.Collections.Generic;
using UnityEngine;

public class KW_DynamicWaves : MonoBehaviour
{
	private class MPGHIBAKAGL
	{
		public RenderTexture PJNPJJEBFMD;

		public RenderTexture GCHLOCEAEMB;

		public RenderBuffer[] BNACBJHPDBG = new RenderBuffer[2];

		public Vector3 BFJFEFPHCFE;

		public int GPNEDNDNELJ;
	}

	private const string GHCMAGNKBEO = "Assets/ShaderLab/GF2URP/WaterSystem/KW_DynamicWaves.shader";

	private string LJOOCOBEIHD = "KW_USE_RAIN_EFFECT";

	private MPGHIBAKAGL[] AFOOIMABILB = new MPGHIBAKAGL[3];

	private int AGKLIHCPNGJ;

	private int JCBEKDPHGKN;

	private float[] HJNFHDLBCBP = new float[LGAKJCFHAAN.FBDPGFDKFGN];

	private float[] EKPACMMBKDK = new float[LGAKJCFHAAN.FBDPGFDKFGN];

	private float[] MHOBLGOPDOB = new float[LGAKJCFHAAN.FBDPGFDKFGN];

	private float[] AMEOGOAMANJ = new float[LGAKJCFHAAN.FBDPGFDKFGN];

	public Mesh GridVBO;

	private Material EDKALJCGICN;

	public RenderTexture dynamicObjectsRT;

	private Vector3[] JDEPPHKMMHG;

	private List<Vector2> KEGLIEAGJOO;

	private List<Vector3> GOKNMDIDKNB;

	private int[] IGAIOFCCAMM;

	private int MEAPCKNAPOK;

	private int OGJBDGPJPFJ;

	private float MFFBKEKLFGL;

	private Vector3 AMKNNLFJBNN;

	public Vector3 InteractPos;

	public void OCOJDIDJNCA(Vector3 JPGHDHOOJFF, Vector3 OPADFCOKLIM, float MICLJJNHJEA, float KOIOGLNOFPH, float AEIPCNLMLBC)
	{
		if (JCBEKDPHGKN >= HJNFHDLBCBP.Length)
		{
			HPEENLGFFLK();
		}
		AEIPCNLMLBC *= 0.5f;
		OPADFCOKLIM -= JPGHDHOOJFF;
		HJNFHDLBCBP[JCBEKDPHGKN] = OPADFCOKLIM.x / AEIPCNLMLBC * 0.5f + 0.5f;
		EKPACMMBKDK[JCBEKDPHGKN] = OPADFCOKLIM.z / AEIPCNLMLBC * 0.5f + 0.5f;
		MHOBLGOPDOB[JCBEKDPHGKN] = MICLJJNHJEA;
		AMEOGOAMANJ[JCBEKDPHGKN] = KOIOGLNOFPH;
		JCBEKDPHGKN++;
	}

	private void FKBKDDHIHAM(int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		for (int i = 0; i < 3; i++)
		{
			if (AFOOIMABILB[i] == null)
			{
				AFOOIMABILB[i] = new MPGHIBAKAGL();
			}
			AFOOIMABILB[i].PJNPJJEBFMD = FBLGOECNBDG.JLCBMPAIHCJ(AFOOIMABILB[i].PJNPJJEBFMD, FGCMPAFPBJP, KLCPEBDGJAM, 0, RenderTextureFormat.RFloat);
			AFOOIMABILB[i].GCHLOCEAEMB = FBLGOECNBDG.JLCBMPAIHCJ(AFOOIMABILB[i].GCHLOCEAEMB, FGCMPAFPBJP, KLCPEBDGJAM, 0, RenderTextureFormat.RGHalf);
			AFOOIMABILB[i].BNACBJHPDBG[0] = AFOOIMABILB[i].PJNPJJEBFMD.colorBuffer;
			AFOOIMABILB[i].BNACBJHPDBG[1] = AFOOIMABILB[i].GCHLOCEAEMB.colorBuffer;
			AFOOIMABILB[i].GPNEDNDNELJ = i + 1;
		}
		dynamicObjectsRT = FBLGOECNBDG.JLCBMPAIHCJ(dynamicObjectsRT, FGCMPAFPBJP, KLCPEBDGJAM, 0, RenderTextureFormat.RHalf);
		MEAPCKNAPOK = FGCMPAFPBJP;
		OGJBDGPJPFJ = KLCPEBDGJAM;
	}

	private Vector3 MBCEHBNHCKG(float MKEMAJFGGCH)
	{
		float f = Time.time * (float)UnityEngine.Random.Range(20, 60);
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		return new Vector3(MKEMAJFGGCH * num, 0f, MKEMAJFGGCH * num2);
	}

	private void MJKNKBCPMFE(MPGHIBAKAGL JLLCLAIJBLO, MPGHIBAKAGL NFHLFNJAIIO, MPGHIBAKAGL EHAHBOCLGJP, int AEIPCNLMLBC, float ODMPBPDNNDM, Vector3 MKEMAJFGGCH)
	{
		MPGHIBAKAGL mPGHIBAKAGL;
		MPGHIBAKAGL mPGHIBAKAGL2;
		MPGHIBAKAGL mPGHIBAKAGL3;
		if (AGKLIHCPNGJ == 0)
		{
			mPGHIBAKAGL = JLLCLAIJBLO;
			mPGHIBAKAGL2 = NFHLFNJAIIO;
			mPGHIBAKAGL3 = EHAHBOCLGJP;
		}
		else if (AGKLIHCPNGJ == 1)
		{
			mPGHIBAKAGL = NFHLFNJAIIO;
			mPGHIBAKAGL2 = EHAHBOCLGJP;
			mPGHIBAKAGL3 = JLLCLAIJBLO;
		}
		else
		{
			mPGHIBAKAGL = EHAHBOCLGJP;
			mPGHIBAKAGL2 = JLLCLAIJBLO;
			mPGHIBAKAGL3 = NFHLFNJAIIO;
		}
		AGKLIHCPNGJ++;
		if (AGKLIHCPNGJ > 2)
		{
			AGKLIHCPNGJ = 0;
		}
		mPGHIBAKAGL3.BFJFEFPHCFE = MKEMAJFGGCH;
		EDKALJCGICN.SetFloat("KW_InteractiveWavesPixelSpeed", ODMPBPDNNDM);
		EDKALJCGICN.SetTexture("_PrevTex", mPGHIBAKAGL.PJNPJJEBFMD);
		EDKALJCGICN.SetTexture("_PrevTex", mPGHIBAKAGL.PJNPJJEBFMD);
		EDKALJCGICN.SetVector("KW_AreaOffset", MKEMAJFGGCH);
		EDKALJCGICN.SetVector("KW_LastAreaOffset", mPGHIBAKAGL2.BFJFEFPHCFE + MKEMAJFGGCH);
		Graphics.SetRenderTarget(mPGHIBAKAGL3.BNACBJHPDBG, mPGHIBAKAGL3.PJNPJJEBFMD.depthBuffer);
		Graphics.Blit(mPGHIBAKAGL2.PJNPJJEBFMD, EDKALJCGICN, 1);
		EDKALJCGICN.SetFloat("KW_InteractiveWavesAreaSize", AEIPCNLMLBC);
		Shader.SetGlobalTexture("KW_DynamicWaves", mPGHIBAKAGL3.PJNPJJEBFMD);
		Shader.SetGlobalTexture("KW_DynamicWavesPrev", mPGHIBAKAGL2.PJNPJJEBFMD);
		Shader.SetGlobalTexture("KW_DynamicWavesNormal", mPGHIBAKAGL3.GCHLOCEAEMB);
		Shader.SetGlobalTexture("KW_DynamicWavesNormalPrev", mPGHIBAKAGL2.GCHLOCEAEMB);
		Shader.SetGlobalFloat("KW_DynamicWavesAreaSize", AEIPCNLMLBC);
	}

	private void HGJGLPGJIEN(int AEIPCNLMLBC)
	{
		int num = 0;
		for (int i = 0; i < JCBEKDPHGKN; i++)
		{
			float num2 = 2f * MHOBLGOPDOB[i] / (float)AEIPCNLMLBC;
			float num3 = num2 / 2f;
			JDEPPHKMMHG[num].x = HJNFHDLBCBP[i] - num3;
			JDEPPHKMMHG[num].y = EKPACMMBKDK[i] - num2 * 0.28867513f;
			JDEPPHKMMHG[num + 1].x = HJNFHDLBCBP[i];
			JDEPPHKMMHG[num + 1].y = EKPACMMBKDK[i] + num2 * 0.57735026f;
			JDEPPHKMMHG[num + 2].x = HJNFHDLBCBP[i] + num3;
			JDEPPHKMMHG[num + 2].y = EKPACMMBKDK[i] - num2 * 0.28867513f;
			List<Vector2> kEGLIEAGJOO = KEGLIEAGJOO;
			int index = num;
			List<Vector2> kEGLIEAGJOO2 = KEGLIEAGJOO;
			int index2 = num + 1;
			Vector2 vector;
			KEGLIEAGJOO.set_Item(num + 2, vector = AMEOGOAMANJ[i] * Vector2.one);
			Vector2 value;
			kEGLIEAGJOO2.set_Item(index2, value = vector);
			kEGLIEAGJOO.set_Item(index, value);
			num += 3;
		}
		int num4 = JDEPPHKMMHG.Length;
		Vector2 zero = Vector2.zero;
		for (int j = num; j < num4; j++)
		{
			JDEPPHKMMHG[j] = zero;
		}
		GridVBO.vertices = JDEPPHKMMHG;
		GridVBO.SetUVs(1, KEGLIEAGJOO);
		JCBEKDPHGKN = 0;
	}

	private void AHGBCNKEPHD(RenderTexture APGDOBGPBLP, Material DJJEAPHOLIM, int AEIPCNLMLBC)
	{
		if (!(DJJEAPHOLIM == null) && !(APGDOBGPBLP == null))
		{
			Graphics.SetRenderTarget(APGDOBGPBLP);
			RenderTexture.active = APGDOBGPBLP;
			DJJEAPHOLIM.SetPass(0);
			GL.PushMatrix();
			GL.GetGPUProjectionMatrix(Matrix4x4.identity, renderIntoTexture: true);
			GL.Clear(clearDepth: false, clearColor: true, Color.black);
			Graphics.DrawMeshNow(GridVBO, Matrix4x4.identity);
			Graphics.SetRenderTarget(null);
			GL.PopMatrix();
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < 3; i++)
		{
			if (AFOOIMABILB[i] != null)
			{
				FBLGOECNBDG.NJPMBDONFMB(AFOOIMABILB[i].PJNPJJEBFMD, AFOOIMABILB[i].GCHLOCEAEMB);
				AFOOIMABILB[i].BFJFEFPHCFE = Vector3.zero;
			}
		}
		FBLGOECNBDG.NCEJJOPECAA(EDKALJCGICN);
		EDKALJCGICN = null;
		FBLGOECNBDG.OHPHKOCAHFB(GridVBO);
		FBLGOECNBDG.NJPMBDONFMB(dynamicObjectsRT);
		MEAPCKNAPOK = 0;
		OGJBDGPJPFJ = 0;
	}

	public void GCOIBHGFMOC()
	{
		OnDisable();
	}

	private void HPEENLGFFLK()
	{
		int num = (int)((float)HJNFHDLBCBP.Length * 1.5f);
		Array.Resize(ref HJNFHDLBCBP, num);
		Array.Resize(ref EKPACMMBKDK, num);
		Array.Resize(ref MHOBLGOPDOB, num);
		Array.Resize(ref AMEOGOAMANJ, num);
		FBLGOECNBDG.OHPHKOCAHFB(GridVBO);
		ELEBFMGMAEI(num);
	}

	public void JPFBBMNFGIP(Camera OIJBBNILBJH, int DJINCACAAPC, int AEIPCNLMLBC, int CFEJDJAOKKN, float HPCMOINAMDA, float HBBDHEIECOA)
	{
		int a = CFEJDJAOKKN * AEIPCNLMLBC;
		a = Mathf.Min(a, 2048);
		if (MEAPCKNAPOK != a || OGJBDGPJPFJ != a || AFOOIMABILB[0] == null || AFOOIMABILB[1] == null || AFOOIMABILB[2] == null)
		{
			FKBKDDHIHAM(a, a);
		}
		if (GridVBO == null)
		{
			ELEBFMGMAEI(LGAKJCFHAAN.FBDPGFDKFGN);
		}
		if (EDKALJCGICN == null)
		{
			EDKALJCGICN = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/KW_DynamicWaves.shader");
		}
		KW_InteractWithWater[] array = LGAKJCFHAAN.HGJDOBDLING(InteractPos, AEIPCNLMLBC, out var FBFAILHLMGA);
		InteractPos = FBLGOECNBDG.BLLLJKDJBIE(OIJBBNILBJH, AEIPCNLMLBC, transform.position.y);
		InteractPos += MBCEHBNHCKG(5f / (float)a);
		for (int i = 0; i < FBFAILHLMGA; i++)
		{
			KW_InteractWithWater kW_InteractWithWater = array[i];
			float kOIOGLNOFPH = kW_InteractWithWater.FDGLODAAFOA(InteractPos.y);
			float mICLJJNHJEA = kW_InteractWithWater.BDHEDMFPECF();
			OCOJDIDJNCA(InteractPos, kW_InteractWithWater.GIANBBJADPH.position + kW_InteractWithWater.Offset, mICLJJNHJEA, kOIOGLNOFPH, AEIPCNLMLBC);
		}
		HGJGLPGJIEN(AEIPCNLMLBC);
		AHGBCNKEPHD(dynamicObjectsRT, EDKALJCGICN, AEIPCNLMLBC);
		Shader.SetGlobalVector("KW_DynamicWavesWorldPos", InteractPos);
		Shader.SetGlobalFloat("KW_DynamicWavesAreaSize", AEIPCNLMLBC);
		Shader.SetGlobalTexture("KW_DynamicObjectsMap", dynamicObjectsRT);
		Vector3 mKEMAJFGGCH = (InteractPos - AMKNNLFJBNN) / AEIPCNLMLBC;
		if ((double)HBBDHEIECOA > 0.001)
		{
			float value = Mathf.Lerp(0.9999999f, 0.9992f, HBBDHEIECOA);
			EDKALJCGICN.SetFloat("KW_DynamicWavesRainThreshold", value);
			float value2 = Mathf.Lerp(0.05f, 0.25f, Mathf.Pow(HBBDHEIECOA, 5f));
			EDKALJCGICN.SetFloat("KW_DynamicWavesRainStrength", value2);
			EDKALJCGICN.EnableKeyword(LJOOCOBEIHD);
		}
		else
		{
			EDKALJCGICN.DisableKeyword(LJOOCOBEIHD);
		}
		MJKNKBCPMFE(AFOOIMABILB[0], AFOOIMABILB[1], AFOOIMABILB[2], AEIPCNLMLBC, HPCMOINAMDA, mKEMAJFGGCH);
		AMKNNLFJBNN = InteractPos;
	}

	private void ELEBFMGMAEI(int OMIPKGIBEFB)
	{
		GridVBO = new Mesh();
		JDEPPHKMMHG = new Vector3[OMIPKGIBEFB * 3];
		KEGLIEAGJOO = new List<Vector2>();
		GOKNMDIDKNB = new List<Vector3>();
		IGAIOFCCAMM = new int[JDEPPHKMMHG.Length];
		for (int i = 0; i < JDEPPHKMMHG.Length; i += 3)
		{
			float num = (float)i / (float)JDEPPHKMMHG.Length;
			JDEPPHKMMHG[i] = new Vector3(num, num);
			JDEPPHKMMHG[i + 1] = new Vector3(1f / (float)OMIPKGIBEFB + num, num);
			JDEPPHKMMHG[i + 2] = new Vector3(num, 1f / (float)OMIPKGIBEFB + num);
			GOKNMDIDKNB.Add(new Vector3(1f, 0f, 0f));
			GOKNMDIDKNB.Add(new Vector3(0f, 1f, 0f));
			GOKNMDIDKNB.Add(new Vector3(0f, 0f, 1f));
			KEGLIEAGJOO.Add(Vector2.zero);
			KEGLIEAGJOO.Add(Vector2.zero);
			KEGLIEAGJOO.Add(Vector2.zero);
			IGAIOFCCAMM[i] = i;
			IGAIOFCCAMM[i + 1] = i + 1;
			IGAIOFCCAMM[i + 2] = i + 2;
		}
		GridVBO.vertices = JDEPPHKMMHG;
		GridVBO.triangles = IGAIOFCCAMM;
		GridVBO.SetUVs(0, GOKNMDIDKNB);
		GridVBO.MarkDynamic();
	}
}
