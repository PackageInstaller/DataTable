using System;
using System.Threading;
using CommonFrameWork;
using UnityEngine;

public class FFT_CPU : MonoBehaviour
{
	public enum NKJCGNMHNJE
	{
		Size_32 = 0x20,
		Size_64 = 0x40,
		Size_128 = 0x80
	}

	public class EKDMDIMEOOL
	{
		public Color[] CIKAMHMDHNG;

		public EKDMDIMEOOL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool IsDetailed;

	public NKJCGNMHNJE Size = NKJCGNMHNJE.Size_64;

	[Range(0f, 1f)]
	public float WindDirection = 0.3f;

	[Range(0.2f, 10f)]
	public float WindSpeed = 5f;

	[Range(0.25f, 1.5f)]
	public float Choppines = 0.85f;

	[Range(1f, 100f)]
	public float WaterScale = 10f;

	[Range(0f, 2f)]
	public float TimeScale = 1f;

	public Texture2D DisplaceTexture;

	public RenderTexture NormalTexture;

	public Material WaterMaterial;

	private const float JFNPBIBFPMN = 20f;

	private float BOHENLBDCLI;

	private float PEMLKELMDBI;

	private int HGCGFHJAFON;

	private GKONOFLMIPO LHFNKOGFCGA;

	private EKDMDIMEOOL FOKJBKCEEMM;

	private AKDNBMOGLJO APEIAJELNIO;

	private AKDNBMOGLJO MICLINJJACE;

	private AKDNBMOGLJO LMEJIMGFOLC;

	private Vector2[] OPPNCLJKIOH;

	private Material APOAGKJMBFH;

	private Thread MLBLAIMAANE;

	private Thread CBEPKGCGNMF;

	private Thread AEGNOJDEGMA;

	private Thread KPALCFEGDLB;

	private float MEKBCNDEDFP;

	private bool JACIKPNHBIA = true;

	private bool NIAMCAAMABI;

	private bool APNEAPIIPBG;

	private bool CNPLDJGCKMO;

	private AutoResetEvent[] FDDGHPEJADO;

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFD*/;
	}

	private void HGEEJNNMLME()
	{
		while (JACIKPNHBIA)
		{
			FDDGHPEJADO[3].WaitOne();
			LMEJIMGFOLC.OKIBAPKDLOA(LHFNKOGFCGA.GHBJBFDBMFB, OPPNCLJKIOH, 2, (int)Size);
			CNPLDJGCKMO = true;
		}
	}

	private void JNAAMIHBADK()
	{
		if (HGCGFHJAFON != (int)Size)
		{
			HGCGFHJAFON = (int)Size;
			GDPDMBOFNJC();
		}
		else if (Mathf.Abs(BOHENLBDCLI - WindDirection) > 0.001f || Mathf.Abs(PEMLKELMDBI - WindSpeed) > 0.01f)
		{
			BOHENLBDCLI = WindDirection;
			PEMLKELMDBI = WindSpeed;
			LHFNKOGFCGA.CCGEKALPOAB(20f, WindSpeed, WindDirection, (int)Size);
		}
		MEKBCNDEDFP += Time.deltaTime * Mathf.Lerp(TimeScale, TimeScale * 0.5f, WaterScale / 100f);
		FKDGIADBFAL();
		Vector3 vector = new Vector3(WaterScale * Choppines / 20f, 1f, WaterScale * Choppines / 20f);
		if (!IsDetailed)
		{
			if (WaterMaterial == null)
			{
				Shader.SetGlobalTexture("KW_DispTex", DisplaceTexture);
			}
			else
			{
				WaterMaterial.SetTexture("KW_DispTex", DisplaceTexture);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalTexture("KW_NormTex", NormalTexture);
			}
			else
			{
				WaterMaterial.SetTexture("KW_NormTex", NormalTexture);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_WindSpeed", WindSpeed);
			}
			else
			{
				WaterMaterial.SetFloat("KW_WindSpeed", WindSpeed);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_Choppines", Choppines);
			}
			else
			{
				WaterMaterial.SetFloat("KW_Choppines", Choppines);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_FFTScale", WaterScale);
			}
			else
			{
				WaterMaterial.SetFloat("KW_FFTScale", WaterScale);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalVector("KW_DisplaceScale", vector);
			}
			else
			{
				WaterMaterial.SetVector("KW_DisplaceScale", vector);
			}
			int num = Mathf.RoundToInt(Mathf.Log((float)Size, 2f)) - 5;
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_NormalLod", num);
			}
			else
			{
				WaterMaterial.SetFloat("KW_NormalLod", num);
			}
		}
		else
		{
			if (WaterMaterial == null)
			{
				Shader.SetGlobalTexture("KW_DispTexDetail", DisplaceTexture);
			}
			else
			{
				WaterMaterial.SetTexture("KW_DispTexDetail", DisplaceTexture);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalTexture("KW_NormTexDetail", NormalTexture);
			}
			else
			{
				WaterMaterial.SetTexture("KW_NormTexDetail", NormalTexture);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_WindSpeedDetail", WindSpeed);
			}
			else
			{
				WaterMaterial.SetFloat("KW_WindSpeedDetail", WindSpeed);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_ChoppinesDetail", Choppines);
			}
			else
			{
				WaterMaterial.SetFloat("KW_ChoppinesDetail", Choppines);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_FFTScaleDetail", WaterScale);
			}
			else
			{
				WaterMaterial.SetFloat("KW_FFTScaleDetail", WaterScale);
			}
			if (WaterMaterial == null)
			{
				Shader.SetGlobalVector("KW_DisplaceScaleDetail", vector);
			}
			else
			{
				WaterMaterial.SetVector("KW_DisplaceScaleDetail", vector);
			}
			int num2 = Mathf.RoundToInt(Mathf.Log((float)Size, 2f)) - 5;
			if (WaterMaterial == null)
			{
				Shader.SetGlobalFloat("KW_NormalLodDetail", num2);
			}
			else
			{
				WaterMaterial.SetFloat("KW_NormalLodDetail", num2);
			}
		}
	}

	private void Update()
	{
		JNAAMIHBADK();
	}

	private void FDKBKODDIDP()
	{
		while (JACIKPNHBIA)
		{
			FDDGHPEJADO[2].WaitOne();
			MICLINJJACE.OKIBAPKDLOA(LHFNKOGFCGA.NOKLLAOJHEB, OPPNCLJKIOH, 1, (int)Size);
			APNEAPIIPBG = true;
		}
	}

	private void NGEKJJDGNDN()
	{
		while (JACIKPNHBIA)
		{
			FDDGHPEJADO[1].WaitOne();
			APEIAJELNIO.OKIBAPKDLOA(LHFNKOGFCGA.CPJMBCCLCNN, OPPNCLJKIOH, 0, (int)Size);
			NIAMCAAMABI = true;
		}
	}

	private void LNNFIJOJFDG()
	{
		while (JACIKPNHBIA)
		{
			FDDGHPEJADO[0].WaitOne();
			NIAMCAAMABI = false;
			APNEAPIIPBG = false;
			CNPLDJGCKMO = false;
			LHFNKOGFCGA.PNALIIDBDGK(MEKBCNDEDFP, (int)Size);
			FDDGHPEJADO[1].Set();
			FDDGHPEJADO[2].Set();
			FDDGHPEJADO[3].Set();
		}
	}

	private void FKDGIADBFAL()
	{
		if (NIAMCAAMABI && APNEAPIIPBG && CNPLDJGCKMO)
		{
			DisplaceTexture.SetPixels(FOKJBKCEEMM.CIKAMHMDHNG);
			DisplaceTexture.Apply();
			APOAGKJMBFH.SetTexture("_DispTex", DisplaceTexture);
			int num = Mathf.RoundToInt(Mathf.Log((float)Size, 2f)) - 4;
			APOAGKJMBFH.SetFloat("_SizeLog", num);
			APOAGKJMBFH.SetFloat("_Choppines", Choppines);
			APOAGKJMBFH.SetFloat("_WindSpeed", WindSpeed);
			NormalTexture.DiscardContents();
			RenderTexture active = RenderTexture.active;
			if (!Application.isPlaying)
			{
				RenderTexture.active = null;
			}
			Graphics.Blit(null, NormalTexture, APOAGKJMBFH);
			if (!Application.isPlaying)
			{
				RenderTexture.active = active;
			}
			FDDGHPEJADO[0].Set();
		}
	}

	private void GDPDMBOFNJC()
	{
		DFDGLBKDCCA();
		GKCPKDIIFCN();
		CKNNCNIJLCH();
	}

	private void DFDGLBKDCCA()
	{
		JACIKPNHBIA = false;
		if (MLBLAIMAANE != null)
		{
			MLBLAIMAANE.Abort();
		}
		MLBLAIMAANE = null;
		if (CBEPKGCGNMF != null)
		{
			CBEPKGCGNMF.Abort();
		}
		CBEPKGCGNMF = null;
		if (AEGNOJDEGMA != null)
		{
			AEGNOJDEGMA.Abort();
		}
		AEGNOJDEGMA = null;
		if (KPALCFEGDLB != null)
		{
			KPALCFEGDLB.Abort();
		}
		KPALCFEGDLB = null;
		if (DisplaceTexture != null)
		{
			UnityEngine.Object.DestroyImmediate(DisplaceTexture);
		}
		if (NormalTexture != null)
		{
			NormalTexture.Release();
		}
		FBLGOECNBDG.NCEJJOPECAA(APOAGKJMBFH);
	}

	private void DMOOEJLCLCI(int MICLJJNHJEA)
	{
		int num = Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f));
		OPPNCLJKIOH = new Vector2[MICLJJNHJEA * num];
		int num2 = 1;
		int num3 = MICLJJNHJEA >> 1;
		for (int i = 0; i < num; i++)
		{
			int num4 = i * MICLJJNHJEA;
			int num5 = 0;
			int num6 = 2 * num2;
			for (int j = 0; j < num3; j++)
			{
				float num7 = 0f;
				for (int k = num5; k < num6; k += 2)
				{
					float f = (float)Math.PI * 2f * num7 * (float)num3 / (float)MICLJJNHJEA;
					float num8 = Mathf.Cos(f);
					float num9 = Mathf.Sin(f);
					OPPNCLJKIOH[num4 + k / 2] = new Vector2(num8, 0f - num9);
					OPPNCLJKIOH[num4 + k / 2 + num2] = new Vector2(0f - num8, num9);
					num7++;
				}
				num5 += 4 * num2;
				num6 = num5 + 2 * num2;
			}
			num3 >>= 1;
			num2 <<= 1;
		}
	}

	private void GKCPKDIIFCN()
	{
		NIAMCAAMABI = false;
		APNEAPIIPBG = false;
		CNPLDJGCKMO = false;
		JACIKPNHBIA = true;
		FOKJBKCEEMM = new EKDMDIMEOOL();
		APEIAJELNIO = new AKDNBMOGLJO((int)Size, FOKJBKCEEMM);
		MICLINJJACE = new AKDNBMOGLJO((int)Size, FOKJBKCEEMM);
		LMEJIMGFOLC = new AKDNBMOGLJO((int)Size, FOKJBKCEEMM);
		HGCGFHJAFON = (int)Size;
		BOHENLBDCLI = WindDirection;
		PEMLKELMDBI = WindSpeed;
		Shader shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/ComputeNormal.shader");
		APOAGKJMBFH = new Material(shader);
		if (NormalTexture != null)
		{
			NormalTexture.Release();
		}
		NormalTexture = new RenderTexture((int)Size, (int)Size, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
		NormalTexture.filterMode = FilterMode.Bilinear;
		NormalTexture.wrapMode = TextureWrapMode.Repeat;
		if (DisplaceTexture != null)
		{
			UnityEngine.Object.DestroyImmediate(DisplaceTexture);
		}
		DisplaceTexture = new Texture2D((int)Size, (int)Size, TextureFormat.RGBAHalf, mipChain: false, linear: true);
		DMOOEJLCLCI((int)Size);
		LHFNKOGFCGA = new GKONOFLMIPO((int)Size);
		LHFNKOGFCGA.CCGEKALPOAB(20f, WindSpeed, WindDirection, (int)Size);
		if (FDDGHPEJADO == null)
		{
			FDDGHPEJADO = new AutoResetEvent[4];
			FDDGHPEJADO[0] = new AutoResetEvent(initialState: true);
			FDDGHPEJADO[1] = new AutoResetEvent(initialState: false);
			FDDGHPEJADO[2] = new AutoResetEvent(initialState: false);
			FDDGHPEJADO[3] = new AutoResetEvent(initialState: false);
		}
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFD*/;
	}

	private void CKNNCNIJLCH()
	{
		if (FDDGHPEJADO != null)
		{
			FDDGHPEJADO[0].Set();
		}
		if (MLBLAIMAANE == null)
		{
			MLBLAIMAANE = new Thread(LNNFIJOJFDG);
			MLBLAIMAANE.Start();
		}
		if (CBEPKGCGNMF == null)
		{
			CBEPKGCGNMF = new Thread(NGEKJJDGNDN);
			CBEPKGCGNMF.Start();
		}
		if (AEGNOJDEGMA == null)
		{
			AEGNOJDEGMA = new Thread(FDKBKODDIDP);
			AEGNOJDEGMA.Start();
		}
		if (KPALCFEGDLB == null)
		{
			KPALCFEGDLB = new Thread(HGEEJNNMLME);
			KPALCFEGDLB.Start();
		}
	}

	private void OnEnable()
	{
		GDPDMBOFNJC();
	}
}
