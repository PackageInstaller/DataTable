using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace VolumetricFogAndMist2;

[ExecuteInEditMode]
public class VolumetricFog : MonoBehaviour
{
	private struct CBMLKGMCDKI
	{
		public bool DOPNDNCHIAB;

		public int MDLJCPCEJCM;

		public int JNMGEKPDOCF;

		public float BKAHDCCPEHL;

		public float LAOIALHDGJI;

		public float MKLGCENPBKL;

		public int CKNBNILHBAK;

		public int PECEMNAFBOC;
	}

	public bool enableFogOfWar;

	public Vector3 fogOfWarCenter;

	public Vector3 fogOfWarSize = new Vector3(1024f, 0f, 1024f);

	[Range(32f, 2048f)]
	public int fogOfWarTextureSize = 256;

	[Range(0f, 100f)]
	public float fogOfWarRestoreDelay;

	[Range(0f, 25f)]
	public float fogOfWarRestoreDuration = 2f;

	[Range(0f, 1f)]
	public float fogOfWarSmoothness = 1f;

	public bool fogOfWarBlur;

	private const int EDALNBMBJMB = 10000;

	private bool FFIEAPABILM;

	public bool maskEditorEnabled;

	public CAJDOJCFDKK maskBrushMode = CAJDOJCFDKK.RemoveFog;

	public Color maskBrushColor = Color.white;

	[Range(1f, 128f)]
	public int maskBrushWidth = 20;

	[Range(0f, 1f)]
	public float maskBrushFuzziness = 0.5f;

	[Range(0f, 1f)]
	public float maskBrushOpacity = 0.15f;

	[SerializeField]
	private Texture2D _fogOfWarTexture;

	private Color32[] EEGIFIDFOBF;

	private CBMLKGMCDKI[] BGBGHNEJPLO;

	private int MGNNIHJMLFC;

	private Dictionary<int, int> IPJLKNOFPKE;

	private bool OCLDAMGPJOI;

	private Material ILJNBOJGKIN;

	private RenderTexture KNADPJOAFPE;

	private RenderTexture IAFOJHADNGJ;

	public VolumetricFogProfile profile;

	public bool enablePointLights;

	public bool enableVoids;

	private const string FPPEBNBCJJN = "V2F_SHAPE_BOX";

	private const string JKGCIODFLHB = "V2F_SHAPE_SPHERE";

	private const string MLKJCONJFIN = "VF2_POINT_LIGHTS";

	private const string OHPLOCOOGLP = "VF2_VOIDS";

	private const string NLGBMJJHCJK = "VF2_FOW";

	private const string NNIMIENJAFC = "VF2_RECEIVE_SHADOWS";

	private const string FJFKPKBDJIJ = "VF2_DISTANCE";

	private const string CFHLPFEGCPC = "V2F_DETAIL_NOISE";

	private Renderer JEOBKKJDPFE;

	private Material PKAKEGMPPIO;

	private Material KKIBFCKMLPC;

	private Material FDJAOMOKJLA;

	private Material MFEGIAEFNHF;

	private Material EGIFOJKKNJD;

	private Material GLICAJCHFOJ;

	private RenderTexture KNLBPCJGMFN;

	private RenderTexture OMNEOPKHMOF;

	private float JNJNLPHIDDA;

	private Vector3 BBFBLFEKADL;

	private Vector3 DLDHOPIHMHP;

	private float IKHGAJFOAIG;

	private List<string> IBBIEGFLLAF;

	private Texture3D GLMCOKKAHEO;

	private Texture3D EFALKBJOHEB;

	private Shader AGICMCPLJHN;

	private Shader POBDDOGCIMI;

	private Shader PAOOBPHFPHL;

	private Shader ILAOLHFNBFG;

	private Shader EFNEAGALBCB;

	public Texture2D ABPJNPLACAD
	{
		get
		{
			return _fogOfWarTexture;
		}
		set
		{
			if (_fogOfWarTexture != value && value != null)
			{
				if (value.width != value.height)
				{
					Debug.LogError("Fog of war texture must be square.");
					return;
				}
				_fogOfWarTexture = value;
				FFIEAPABILM = false;
				CIOIFDEFBJN();
			}
		}
	}

	public Color32[] LCGDPBPDDHE
	{
		get
		{
			return EEGIFIDFOBF;
		}
		set
		{
			enableFogOfWar = true;
			EEGIFIDFOBF = value;
			if (value != null && !(_fogOfWarTexture == null) && value.Length == _fogOfWarTexture.width * _fogOfWarTexture.height)
			{
				_fogOfWarTexture.SetPixels32(EEGIFIDFOBF);
				_fogOfWarTexture.Apply();
			}
		}
	}

	private void EEAJPHHICHB()
	{
		AGICMCPLJHN = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/VolumetricFog2/Empty.shader");
		POBDDOGCIMI = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/VolumetricFog2/VolumetricFog2DURP.shader");
		PAOOBPHFPHL = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/VolumetricFog2/Turbulence2D.shader");
		ILAOLHFNBFG = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/VolumetricFog2/Noise2DGen.shader");
		EFNEAGALBCB = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/VolumetricFog2/FogOfWarBlur.shader");
	}

	private int HIBKJBMPMDF(int MICLJJNHJEA, float JOBJBBLOBDP)
	{
		MICLJJNHJEA = (int)((float)MICLJJNHJEA / JOBJBBLOBDP);
		MICLJJNHJEA /= 4;
		if (MICLJJNHJEA < 1)
		{
			MICLJJNHJEA = 1;
		}
		return MICLJJNHJEA * 4;
	}

	public void DOPIMKOLFNG(Vector3 NMKNAJPAIIM, float KKLLNAOJDIL, float GMPPMBNMAOG)
	{
		DOPIMKOLFNG(NMKNAJPAIIM, KKLLNAOJDIL, GMPPMBNMAOG, 1f);
	}

	public float ECKHHIFHHCD(Vector3 NMKNAJPAIIM)
	{
		if (EEGIFIDFOBF == null || EEGIFIDFOBF.Length == 0 || _fogOfWarTexture == null)
		{
			return 1f;
		}
		float num = (NMKNAJPAIIM.x - fogOfWarCenter.x) / fogOfWarSize.x + 0.5f;
		if (num < 0f || num > 1f)
		{
			return 1f;
		}
		float num2 = (NMKNAJPAIIM.z - fogOfWarCenter.z) / fogOfWarSize.z + 0.5f;
		if (num2 < 0f || num2 > 1f)
		{
			return 1f;
		}
		int width = _fogOfWarTexture.width;
		int height = _fogOfWarTexture.height;
		int num3 = (int)(num * (float)width);
		int num4 = (int)(num2 * (float)height) * width + num3;
		if (num4 < 0 || num4 >= EEGIFIDFOBF.Length)
		{
			return 1f;
		}
		return (float)(int)EEGIFIDFOBF[num4].a / 255f;
	}

	public void DOPIMKOLFNG(Bounds DFADCJIPDON, float GMPPMBNMAOG, float MKLGCENPBKL)
	{
		DOPIMKOLFNG(DFADCJIPDON, GMPPMBNMAOG, ENBFLCJFFEE: true, MKLGCENPBKL, fogOfWarSmoothness, fogOfWarRestoreDelay, fogOfWarRestoreDuration);
	}

	public void IAJIFEOJJJG()
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		JEOBKKJDPFE = GetComponent<Renderer>();
		if (profile == null)
		{
			if (PKAKEGMPPIO == null && JEOBKKJDPFE != null)
			{
				PKAKEGMPPIO = new Material(AGICMCPLJHN);
				PKAKEGMPPIO.hideFlags = HideFlags.DontSave;
				JEOBKKJDPFE.sharedMaterial = PKAKEGMPPIO;
			}
			return;
		}
		profile.OPCMPFKAPJF -= IAJIFEOJJJG;
		profile.OPCMPFKAPJF += IAJIFEOJJJG;
		if (MFEGIAEFNHF == null)
		{
			MFEGIAEFNHF = new Material(POBDDOGCIMI);
			MFEGIAEFNHF.hideFlags = HideFlags.DontSave;
		}
		PKAKEGMPPIO = MFEGIAEFNHF;
		if (GLICAJCHFOJ == null)
		{
			GLICAJCHFOJ = new Material(PAOOBPHFPHL);
		}
		FDJAOMOKJLA = GLICAJCHFOJ;
		if (EGIFOJKKNJD == null)
		{
			EGIFOJKKNJD = new Material(ILAOLHFNBFG);
		}
		KKIBFCKMLPC = EGIFOJKKNJD;
		if (JEOBKKJDPFE != null)
		{
			JEOBKKJDPFE.sharedMaterial = PKAKEGMPPIO;
		}
		if (PKAKEGMPPIO == null || profile == null)
		{
			return;
		}
		JEOBKKJDPFE.sortingLayerID = profile.sortingLayerID;
		JEOBKKJDPFE.sortingOrder = profile.sortingOrder;
		PKAKEGMPPIO.renderQueue = profile.renderQueue;
		float num = 0.1f / profile.noiseScale;
		PKAKEGMPPIO.SetFloat("_NoiseScale", num);
		PKAKEGMPPIO.SetFloat("_DeepObscurance", profile.deepObscurance);
		PKAKEGMPPIO.SetFloat("_LightDiffusionPower", profile.lightDiffusionPower);
		PKAKEGMPPIO.SetFloat("_LightDiffusionIntensity", profile.lightDiffusionIntensity);
		PKAKEGMPPIO.SetFloat("_ShadowIntensity", profile.shadowIntensity);
		PKAKEGMPPIO.SetFloat("_Density", profile.density);
		PKAKEGMPPIO.SetFloat("_FogStepping", profile.raymarchQuality);
		PKAKEGMPPIO.SetFloat("_DitherStrength", profile.dithering * 0.01f);
		PKAKEGMPPIO.SetFloat("_JitterStrength", profile.jittering);
		if (profile.useDetailNoise)
		{
			PKAKEGMPPIO.SetFloat("_DetailStrength", profile.detailStrength);
			PKAKEGMPPIO.SetFloat("_DetailScale", 1f / profile.detailScale * num);
			if ((GLMCOKKAHEO == null || EFALKBJOHEB != profile.detailTexture) && profile.detailTexture != null)
			{
				EFALKBJOHEB = profile.detailTexture;
				Texture3D texture3D = new Texture3D(profile.detailTexture.width, profile.detailTexture.height, profile.detailTexture.depth, TextureFormat.Alpha8, mipChain: false);
				texture3D.filterMode = FilterMode.Bilinear;
				Color32[] pixels = profile.detailTexture.GetPixels32();
				for (int i = 0; i < pixels.Length; i++)
				{
					pixels[i].a = pixels[i].r;
				}
				texture3D.SetPixels32(pixels);
				texture3D.Apply();
				GLMCOKKAHEO = texture3D;
			}
			PKAKEGMPPIO.SetTexture("_DetailTex", GLMCOKKAHEO);
		}
		if (IBBIEGFLLAF == null)
		{
			IBBIEGFLLAF = new List<string>();
		}
		else
		{
			IBBIEGFLLAF.Clear();
		}
		if (profile.distance > 0f)
		{
			PKAKEGMPPIO.SetVector("_DistanceData", new Vector4(0f, 10f * (1f - profile.distanceFallOff), 0f, 1f / (0.0001f + profile.distance * profile.distance)));
			IBBIEGFLLAF.Add("VF2_DISTANCE");
		}
		if (profile.shape == MEBFCEFAMAM.Box)
		{
			IBBIEGFLLAF.Add("V2F_SHAPE_BOX");
		}
		else
		{
			IBBIEGFLLAF.Add("V2F_SHAPE_SPHERE");
		}
		if (enablePointLights)
		{
			IBBIEGFLLAF.Add("VF2_POINT_LIGHTS");
		}
		if (enableVoids)
		{
			IBBIEGFLLAF.Add("VF2_VOIDS");
		}
		if (profile.receiveShadows)
		{
			IBBIEGFLLAF.Add("VF2_RECEIVE_SHADOWS");
		}
		if (enableFogOfWar)
		{
			PKAKEGMPPIO.SetTexture("_FogOfWar", ABPJNPLACAD);
			PKAKEGMPPIO.SetVector("_FogOfWarCenter", fogOfWarCenter);
			PKAKEGMPPIO.SetVector("_FogOfWarSize", fogOfWarSize);
			Vector3 vector = fogOfWarCenter - 0.5f * fogOfWarSize;
			PKAKEGMPPIO.SetVector("_FogOfWarCenterAdjusted", new Vector3(vector.x / fogOfWarSize.x, 1f, vector.z / (fogOfWarSize.z + 0.0001f)));
			IBBIEGFLLAF.Add("VF2_FOW");
		}
		if (profile.useDetailNoise)
		{
			IBBIEGFLLAF.Add("V2F_DETAIL_NOISE");
		}
		PKAKEGMPPIO.shaderKeywords = IBBIEGFLLAF.ToArray();
	}

	public void ICOGAFMBOJK(bool KLGJLDMBGJH = false)
	{
		if (!enableFogOfWar || _fogOfWarTexture == null)
		{
			return;
		}
		if (KLGJLDMBGJH)
		{
			OCLDAMGPJOI = true;
		}
		int width = _fogOfWarTexture.width;
		for (int i = 0; i <= MGNNIHJMLFC; i++)
		{
			CBMLKGMCDKI cBMLKGMCDKI = BGBGHNEJPLO[i];
			if (!cBMLKGMCDKI.DOPNDNCHIAB)
			{
				continue;
			}
			float num = Time.time - cBMLKGMCDKI.BKAHDCCPEHL - cBMLKGMCDKI.LAOIALHDGJI;
			if (!(num > 0f))
			{
				continue;
			}
			float num2 = ((cBMLKGMCDKI.MKLGCENPBKL <= 0f) ? 1f : (num / cBMLKGMCDKI.MKLGCENPBKL));
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			else if (num2 > 1f)
			{
				num2 = 1f;
			}
			int num3 = (int)((float)cBMLKGMCDKI.CKNBNILHBAK + (float)(cBMLKGMCDKI.PECEMNAFBOC - cBMLKGMCDKI.CKNBNILHBAK) * num2);
			int num4 = cBMLKGMCDKI.JNMGEKPDOCF * width + cBMLKGMCDKI.MDLJCPCEJCM;
			EEGIFIDFOBF[num4].a = (byte)num3;
			OCLDAMGPJOI = true;
			if (num2 >= 1f)
			{
				BGBGHNEJPLO[i].DOPNDNCHIAB = false;
				if (cBMLKGMCDKI.PECEMNAFBOC < 255 && fogOfWarRestoreDelay > 0f)
				{
					MFCAJOFPBMF(cBMLKGMCDKI.MDLJCPCEJCM, cBMLKGMCDKI.JNMGEKPDOCF, (byte)cBMLKGMCDKI.PECEMNAFBOC, byte.MaxValue, fogOfWarRestoreDelay, fogOfWarRestoreDuration);
				}
			}
		}
		if (OCLDAMGPJOI)
		{
			OCLDAMGPJOI = false;
			_fogOfWarTexture.SetPixels32(EEGIFIDFOBF);
			_fogOfWarTexture.Apply();
			if (fogOfWarBlur)
			{
				CGCJGOCNFGP();
			}
		}
	}

	public void MLNDANLJLBI(Bounds DFADCJIPDON)
	{
		MLNDANLJLBI(DFADCJIPDON.center, DFADCJIPDON.extents.x, DFADCJIPDON.extents.z);
	}

	public void DOPIMKOLFNG(Bounds DFADCJIPDON, float GMPPMBNMAOG, bool ENBFLCJFFEE, float MKLGCENPBKL, float GHBMJOAODFI, float NPJGECAAMBC, float COGNDJGDFPL)
	{
		if (_fogOfWarTexture == null || EEGIFIDFOBF == null || EEGIFIDFOBF.Length == 0)
		{
			return;
		}
		Vector3 center = DFADCJIPDON.center;
		float num = (center.x - fogOfWarCenter.x) / fogOfWarSize.x + 0.5f;
		if (num < 0f || num > 1f)
		{
			return;
		}
		float num2 = (center.z - fogOfWarCenter.z) / fogOfWarSize.z + 0.5f;
		if (num2 < 0f || num2 > 1f)
		{
			return;
		}
		int width = _fogOfWarTexture.width;
		int height = _fogOfWarTexture.height;
		int num3 = (int)(num * (float)width);
		int num4 = (int)(num2 * (float)height);
		byte b = (byte)(GMPPMBNMAOG * 255f);
		float num5 = DFADCJIPDON.extents.z / fogOfWarSize.z;
		float num6 = DFADCJIPDON.extents.x / fogOfWarSize.x;
		float num7 = ((num6 > num5) ? 1f : (num5 / num6));
		float num8 = ((num6 > num5) ? (num6 / num5) : 1f);
		int num9 = (int)((float)height * num5);
		int num10 = num9 * num9;
		int num11 = (int)((float)width * num6);
		int num12 = num11 * num11;
		float num13 = 0.0001f + GHBMJOAODFI;
		for (int i = num4 - num9; i <= num4 + num9; i++)
		{
			if (i <= 0 || i >= height - 1)
			{
				continue;
			}
			int num14 = (num4 - i) * (num4 - i);
			num14 = num10 - num14;
			float num15 = (float)num14 * num7 / ((float)num10 * num13);
			for (int j = num3 - num11; j <= num3 + num11; j++)
			{
				if (j <= 0 || j >= width - 1)
				{
					continue;
				}
				int num16 = (num3 - j) * (num3 - j);
				int num17 = i * width + j;
				Color32 color = EEGIFIDFOBF[num17];
				if (!ENBFLCJFFEE)
				{
					color.a = byte.MaxValue;
				}
				num16 = num12 - num16;
				float num18 = (float)num16 * num8 / ((float)num12 * num13);
				float num19 = ((num15 < num18) ? num15 : num18);
				num19 = 1f - num19;
				if (num19 < 0f)
				{
					num19 = 0f;
				}
				else if (num19 > 1f)
				{
					num19 = 1f;
				}
				byte b2 = (byte)((float)(int)b + (float)(color.a - b) * num19);
				if (b2 >= byte.MaxValue)
				{
					continue;
				}
				if (MKLGCENPBKL > 0f)
				{
					MFCAJOFPBMF(j, i, color.a, b2, 0f, MKLGCENPBKL);
					continue;
				}
				color.a = b2;
				EEGIFIDFOBF[num17] = color;
				OCLDAMGPJOI = true;
				if (NPJGECAAMBC > 0f)
				{
					MFCAJOFPBMF(j, i, b2, byte.MaxValue, NPJGECAAMBC, COGNDJGDFPL);
				}
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 1f, 0f, 0.75f);
		Gizmos.DrawWireCube(transform.position, transform.lossyScale);
	}

	private void MFCAJOFPBMF(int MDLJCPCEJCM, int JNMGEKPDOCF, byte CKNBNILHBAK, byte PECEMNAFBOC, float LDFDKFBCNIF, float MKLGCENPBKL)
	{
		int key = JNMGEKPDOCF * 64000 + MDLJCPCEJCM;
		if (!IPJLKNOFPKE.TryGetValue(key, out var value))
		{
			value = -1;
			for (int i = 0; i <= MGNNIHJMLFC; i++)
			{
				if (!BGBGHNEJPLO[i].DOPNDNCHIAB)
				{
					value = i;
					IPJLKNOFPKE.set_Item(key, value);
					break;
				}
			}
		}
		if (value >= 0 && BGBGHNEJPLO[value].DOPNDNCHIAB && (BGBGHNEJPLO[value].MDLJCPCEJCM != MDLJCPCEJCM || BGBGHNEJPLO[value].JNMGEKPDOCF != JNMGEKPDOCF))
		{
			value = -1;
		}
		if (value < 0)
		{
			if (MGNNIHJMLFC >= 9999)
			{
				return;
			}
			value = ++MGNNIHJMLFC;
			IPJLKNOFPKE.set_Item(key, value);
		}
		BGBGHNEJPLO[value].MDLJCPCEJCM = MDLJCPCEJCM;
		BGBGHNEJPLO[value].JNMGEKPDOCF = JNMGEKPDOCF;
		BGBGHNEJPLO[value].MKLGCENPBKL = MKLGCENPBKL;
		BGBGHNEJPLO[value].BKAHDCCPEHL = Time.time;
		BGBGHNEJPLO[value].LAOIALHDGJI = LDFDKFBCNIF;
		BGBGHNEJPLO[value].CKNBNILHBAK = CKNBNILHBAK;
		BGBGHNEJPLO[value].PECEMNAFBOC = PECEMNAFBOC;
		BGBGHNEJPLO[value].DOPNDNCHIAB = true;
	}

	private void CGCJGOCNFGP()
	{
		if (ILJNBOJGKIN == null)
		{
			ILJNBOJGKIN = new Material(EFNEAGALBCB);
			ILJNBOJGKIN.hideFlags = HideFlags.DontSave;
		}
		if (!(ILJNBOJGKIN == null))
		{
			if (KNADPJOAFPE == null || KNADPJOAFPE.width != _fogOfWarTexture.width || IAFOJHADNGJ == null || IAFOJHADNGJ.width != _fogOfWarTexture.width)
			{
				OLEFMDIPFDL();
			}
			KNADPJOAFPE.DiscardContents();
			Graphics.Blit(_fogOfWarTexture, KNADPJOAFPE, ILJNBOJGKIN, 0);
			IAFOJHADNGJ.DiscardContents();
			Graphics.Blit(KNADPJOAFPE, IAFOJHADNGJ, ILJNBOJGKIN, 1);
			PKAKEGMPPIO.SetTexture("_FogOfWar", IAFOJHADNGJ);
		}
	}

	public void DOPIMKOLFNG(Vector3 NMKNAJPAIIM, float KKLLNAOJDIL, float GMPPMBNMAOG, bool ENBFLCJFFEE, float MKLGCENPBKL, float GHBMJOAODFI, float NPJGECAAMBC, float COGNDJGDFPL)
	{
		if (_fogOfWarTexture == null || EEGIFIDFOBF == null || EEGIFIDFOBF.Length == 0)
		{
			return;
		}
		float num = (NMKNAJPAIIM.x - fogOfWarCenter.x) / fogOfWarSize.x + 0.5f;
		if (num < 0f || num > 1f)
		{
			return;
		}
		float num2 = (NMKNAJPAIIM.z - fogOfWarCenter.z) / fogOfWarSize.z + 0.5f;
		if (num2 < 0f || num2 > 1f)
		{
			return;
		}
		int width = _fogOfWarTexture.width;
		int height = _fogOfWarTexture.height;
		int num3 = (int)(num * (float)width);
		int num4 = (int)(num2 * (float)height);
		float num5 = 0.0001f + GHBMJOAODFI;
		byte b = (byte)(GMPPMBNMAOG * 255f);
		float num6 = KKLLNAOJDIL / fogOfWarSize.z;
		int num7 = (int)((float)height * num6);
		int num8 = num7 * num7;
		for (int i = num4 - num7; i <= num4 + num7; i++)
		{
			if (i <= 0 || i >= height - 1)
			{
				continue;
			}
			for (int j = num3 - num7; j <= num3 + num7; j++)
			{
				if (j <= 0 || j >= width - 1)
				{
					continue;
				}
				int num9 = (num4 - i) * (num4 - i) + (num3 - j) * (num3 - j);
				if (num9 > num8)
				{
					continue;
				}
				int num10 = i * width + j;
				Color32 color = EEGIFIDFOBF[num10];
				if (!ENBFLCJFFEE)
				{
					color.a = byte.MaxValue;
				}
				num9 = num8 - num9;
				float num11 = (float)num9 / ((float)num8 * num5);
				num11 = 1f - num11;
				if (num11 < 0f)
				{
					num11 = 0f;
				}
				else if (num11 > 1f)
				{
					num11 = 1f;
				}
				byte b2 = (byte)((float)(int)b + (float)(color.a - b) * num11);
				if (b2 >= byte.MaxValue)
				{
					continue;
				}
				if (MKLGCENPBKL > 0f)
				{
					MFCAJOFPBMF(j, i, color.a, b2, 0f, MKLGCENPBKL);
					continue;
				}
				color.a = b2;
				EEGIFIDFOBF[num10] = color;
				OCLDAMGPJOI = true;
				if (NPJGECAAMBC > 0f)
				{
					MFCAJOFPBMF(j, i, b2, byte.MaxValue, NPJGECAAMBC, COGNDJGDFPL);
				}
			}
		}
	}

	private void OnEnable()
	{
		EEAJPHHICHB();
		VolumetricFogManager volumetricFogManager = KHGGJBKEJJI.CKANIEMCLPM();
		gameObject.layer = volumetricFogManager.fogLayer;
		AOGGNBDHJAD();
		IAJIFEOJJJG();
	}

	public void DOPIMKOLFNG(Bounds DFADCJIPDON, float GMPPMBNMAOG, float MKLGCENPBKL, float GHBMJOAODFI)
	{
		DOPIMKOLFNG(DFADCJIPDON, GMPPMBNMAOG, ENBFLCJFFEE: true, MKLGCENPBKL, GHBMJOAODFI, fogOfWarRestoreDelay, fogOfWarRestoreDuration);
	}

	public void DOPIMKOLFNG(Vector3 NMKNAJPAIIM, float KKLLNAOJDIL, float GMPPMBNMAOG, float MKLGCENPBKL, float GHBMJOAODFI)
	{
		DOPIMKOLFNG(NMKNAJPAIIM, KKLLNAOJDIL, GMPPMBNMAOG, ENBFLCJFFEE: true, MKLGCENPBKL, GHBMJOAODFI, fogOfWarRestoreDelay, fogOfWarRestoreDuration);
	}

	public void CIOIFDEFBJN()
	{
		if (!(_fogOfWarTexture == null) && !(profile == null))
		{
			fogOfWarTextureSize = _fogOfWarTexture.width;
			EEGIFIDFOBF = _fogOfWarTexture.GetPixels32();
			MGNNIHJMLFC = -1;
			IPJLKNOFPKE.Clear();
			enableFogOfWar = true;
		}
	}

	public void MLNDANLJLBI(Vector3 OPADFCOKLIM, float LLOEAEMGIIK, float GOCBLFGIBDI)
	{
		if (_fogOfWarTexture == null || EEGIFIDFOBF == null || EEGIFIDFOBF.Length == 0)
		{
			return;
		}
		float num = (OPADFCOKLIM.x - fogOfWarCenter.x) / fogOfWarSize.x + 0.5f;
		if (num < 0f || num > 1f)
		{
			return;
		}
		float num2 = (OPADFCOKLIM.z - fogOfWarCenter.z) / fogOfWarSize.z + 0.5f;
		if (num2 < 0f || num2 > 1f)
		{
			return;
		}
		int width = _fogOfWarTexture.width;
		int height = _fogOfWarTexture.height;
		int num3 = (int)(num * (float)width);
		int num4 = (int)(num2 * (float)height);
		float num5 = GOCBLFGIBDI / fogOfWarSize.z;
		float num6 = LLOEAEMGIIK / fogOfWarSize.x;
		int num7 = (int)((float)height * num5);
		int num8 = (int)((float)width * num6);
		for (int i = num4 - num7; i <= num4 + num7; i++)
		{
			if (i <= 0 || i >= height - 1)
			{
				continue;
			}
			for (int j = num3 - num8; j <= num3 + num8; j++)
			{
				if (j > 0 && j < width - 1)
				{
					int num9 = i * width + j;
					Color32 color = EEGIFIDFOBF[num9];
					color.a = byte.MaxValue;
					EEGIFIDFOBF[num9] = color;
					OCLDAMGPJOI = true;
				}
			}
		}
	}

	private void BKFPHMKNMPL()
	{
		if (profile == null)
		{
			return;
		}
		Texture noiseTexture = profile.noiseTexture;
		if (!(noiseTexture == null))
		{
			if (OMNEOPKHMOF == null || OMNEOPKHMOF.width != noiseTexture.width)
			{
				RenderTextureDescriptor desc = new RenderTextureDescriptor(noiseTexture.width, noiseTexture.height, RenderTextureFormat.ARGB32, 0);
				OMNEOPKHMOF = new RenderTexture(desc);
				OMNEOPKHMOF.wrapMode = TextureWrapMode.Repeat;
			}
			JNJNLPHIDDA += Time.deltaTime * profile.turbulence;
			FDJAOMOKJLA.SetFloat("_Amount", JNJNLPHIDDA);
			FDJAOMOKJLA.SetFloat("_NoiseStrength", profile.noiseStrength);
			FDJAOMOKJLA.SetFloat("_NoiseFinalMultiplier", profile.noiseFinalMultiplier);
			Graphics.Blit(noiseTexture, OMNEOPKHMOF, FDJAOMOKJLA);
			if (KNLBPCJGMFN == null || KNLBPCJGMFN.width != noiseTexture.width)
			{
				RenderTextureDescriptor desc2 = new RenderTextureDescriptor(noiseTexture.width, noiseTexture.height, RenderTextureFormat.ARGB32, 0);
				KNLBPCJGMFN = new RenderTexture(desc2);
				KNLBPCJGMFN.wrapMode = TextureWrapMode.Repeat;
			}
			KKIBFCKMLPC.SetColor("_SpecularColor", profile.specularColor);
			KKIBFCKMLPC.SetFloat("_SpecularIntensity", profile.specularIntensity);
			float num = 1.0001f - profile.specularThreshold;
			float value = ((DLDHOPIHMHP.y > 0f) ? (1f - DLDHOPIHMHP.y) : (1f + DLDHOPIHMHP.y)) / num;
			KKIBFCKMLPC.SetFloat("_SpecularThreshold", value);
			KKIBFCKMLPC.SetVector("_SunDir", DLDHOPIHMHP);
			Color ambientLight = RenderSettings.ambientLight;
			float ambientIntensity = RenderSettings.ambientIntensity;
			Color a = ambientLight * ambientIntensity;
			float num2 = 1.15f;
			num2 *= IKHGAJFOAIG;
			Color value2 = Color.Lerp(a, profile.albedo * num2, num2);
			KKIBFCKMLPC.SetColor("_Color", value2);
			Graphics.Blit(OMNEOPKHMOF, KNLBPCJGMFN, KKIBFCKMLPC);
			PKAKEGMPPIO.SetTexture("_MainTex", KNLBPCJGMFN);
		}
	}

	private void OLEFMDIPFDL()
	{
		if (KNADPJOAFPE != null)
		{
			KNADPJOAFPE.Release();
		}
		if (IAFOJHADNGJ != null)
		{
			IAFOJHADNGJ.Release();
		}
		RenderTextureDescriptor desc = new RenderTextureDescriptor(_fogOfWarTexture.width, _fogOfWarTexture.height, RenderTextureFormat.ARGB32, 0);
		KNADPJOAFPE = new RenderTexture(desc);
		IAFOJHADNGJ = new RenderTexture(desc);
	}

	private void HABCADECKAJ()
	{
		if (!enableFogOfWar && Application.isPlaying)
		{
			int num = HIBKJBMPMDF(fogOfWarTextureSize, 1f);
			if (_fogOfWarTexture == null || _fogOfWarTexture.width != num || _fogOfWarTexture.height != num)
			{
				_fogOfWarTexture = new Texture2D(num, num, TextureFormat.RGBA32, mipChain: false, linear: true);
				_fogOfWarTexture.hideFlags = HideFlags.DontSave;
				_fogOfWarTexture.filterMode = FilterMode.Bilinear;
				_fogOfWarTexture.wrapMode = TextureWrapMode.Clamp;
				FFIEAPABILM = true;
				EMIINKGHNGF();
			}
		}
	}

	public void DOPIMKOLFNG(Vector3 NMKNAJPAIIM, float KKLLNAOJDIL, float GMPPMBNMAOG, float MKLGCENPBKL)
	{
		DOPIMKOLFNG(NMKNAJPAIIM, KKLLNAOJDIL, GMPPMBNMAOG, ENBFLCJFFEE: true, MKLGCENPBKL, fogOfWarSmoothness, fogOfWarRestoreDelay, fogOfWarRestoreDuration);
	}

	private void OnDisable()
	{
		if (profile != null)
		{
			profile.OPCMPFKAPJF -= IAJIFEOJJJG;
		}
	}

	public void MLNDANLJLBI(Vector3 NMKNAJPAIIM, float KKLLNAOJDIL)
	{
		if (_fogOfWarTexture == null || EEGIFIDFOBF == null || EEGIFIDFOBF.Length == 0)
		{
			return;
		}
		float num = (NMKNAJPAIIM.x - fogOfWarCenter.x) / fogOfWarSize.x + 0.5f;
		if (num < 0f || num > 1f)
		{
			return;
		}
		float num2 = (NMKNAJPAIIM.z - fogOfWarCenter.z) / fogOfWarSize.z + 0.5f;
		if (num2 < 0f || num2 > 1f)
		{
			return;
		}
		int width = _fogOfWarTexture.width;
		int height = _fogOfWarTexture.height;
		int num3 = (int)(num * (float)width);
		int num4 = (int)(num2 * (float)height);
		float num5 = KKLLNAOJDIL / fogOfWarSize.z;
		int num6 = (int)((float)height * num5);
		int num7 = num6 * num6;
		for (int i = num4 - num6; i <= num4 + num6; i++)
		{
			if (i <= 0 || i >= height - 1)
			{
				continue;
			}
			for (int j = num3 - num6; j <= num3 + num6; j++)
			{
				if (j > 0 && j < width - 1 && (num4 - i) * (num4 - i) + (num3 - j) * (num3 - j) <= num7)
				{
					int num8 = i * width + j;
					Color32 color = EEGIFIDFOBF[num8];
					color.a = byte.MaxValue;
					EEGIFIDFOBF[num8] = color;
					OCLDAMGPJOI = true;
				}
			}
		}
	}

	private void OnValidate()
	{
		EEAJPHHICHB();
		IAJIFEOJJJG();
	}

	private void OnDestroy()
	{
		if (KNLBPCJGMFN != null)
		{
			KNLBPCJGMFN.Release();
		}
		if (OMNEOPKHMOF != null)
		{
			OMNEOPKHMOF.Release();
		}
		if (PKAKEGMPPIO != null)
		{
			Object.DestroyImmediate(PKAKEGMPPIO);
			PKAKEGMPPIO = null;
		}
		ODBFHPOOOEH();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(AGICMCPLJHN);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(POBDDOGCIMI);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PAOOBPHFPHL);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ILAOLHFNBFG);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EFNEAGALBCB);
	}

	public void MLNDANLJLBI(Vector3 OPADFCOKLIM, Vector3 MICLJJNHJEA)
	{
		MLNDANLJLBI(OPADFCOKLIM, MICLJJNHJEA.x * 0.5f, MICLJJNHJEA.z * 0.5f);
	}

	public void EMIINKGHNGF(byte NCAKKBGLALN = byte.MaxValue)
	{
		if (!(_fogOfWarTexture == null))
		{
			int height = _fogOfWarTexture.height;
			int width = _fogOfWarTexture.width;
			int num = height * width;
			if (EEGIFIDFOBF == null || EEGIFIDFOBF.Length != num)
			{
				EEGIFIDFOBF = new Color32[num];
			}
			Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, NCAKKBGLALN);
			for (int i = 0; i < num; i++)
			{
				EEGIFIDFOBF[i] = color;
			}
			_fogOfWarTexture.SetPixels32(EEGIFIDFOBF);
			_fogOfWarTexture.Apply();
			MGNNIHJMLFC = -1;
			IPJLKNOFPKE.Clear();
		}
	}

	private void LateUpdate()
	{
		if (PKAKEGMPPIO == null || JEOBKKJDPFE == null || profile == null)
		{
			return;
		}
		Bounds bounds = JEOBKKJDPFE.bounds;
		Vector3 center = bounds.center;
		Vector3 extents = bounds.extents;
		if (profile.shape == MEBFCEFAMAM.Sphere)
		{
			Vector3 localScale = transform.localScale;
			if (localScale.z != localScale.x || localScale.y != localScale.x)
			{
				localScale.z = (localScale.y = localScale.x);
				transform.localScale = localScale;
				extents = JEOBKKJDPFE.bounds.extents;
			}
			extents.x *= extents.x;
		}
		Vector4 value = new Vector4(extents.x * profile.border + 0.0001f, extents.x * (1f - profile.border), extents.z * profile.border + 0.0001f, extents.z * (1f - profile.border));
		PKAKEGMPPIO.SetVector("_BoundsCenter", center);
		PKAKEGMPPIO.SetVector("_BoundsExtents", extents);
		PKAKEGMPPIO.SetVector("_BoundsBorder", value);
		PKAKEGMPPIO.SetFloat("_BoundsVerticalOffset", profile.verticalOffset);
		Light sun = VolumetricFogManager.BJNGHCLFJAL.sun;
		if (sun != null)
		{
			DLDHOPIHMHP = -sun.transform.forward;
			PKAKEGMPPIO.SetVector("_SunDir", DLDHOPIHMHP);
			IKHGAJFOAIG = 1f + DLDHOPIHMHP.y * 2f;
			if (IKHGAJFOAIG < 0f)
			{
				IKHGAJFOAIG = 0f;
			}
			else if (IKHGAJFOAIG > 1f)
			{
				IKHGAJFOAIG = 1f;
			}
			float num;
			float a;
			if (profile != null)
			{
				num = profile.brightness;
				a = profile.albedo.a;
			}
			else
			{
				num = 1f;
				a = 1f;
			}
			Color color = sun.color * (sun.intensity * num * IKHGAJFOAIG * 2f);
			color.a = a;
			PKAKEGMPPIO.SetVector("_LightColor", color);
		}
		BBFBLFEKADL += profile.windDirection * Time.deltaTime;
		PKAKEGMPPIO.SetVector("_WindDirection", BBFBLFEKADL);
		transform.rotation = Quaternion.identity;
		BKFPHMKNMPL();
		if (enableFogOfWar)
		{
			ICOGAFMBOJK();
		}
	}

	private void ODBFHPOOOEH()
	{
		if (FFIEAPABILM)
		{
			Object.DestroyImmediate(_fogOfWarTexture);
		}
		if (KNADPJOAFPE != null)
		{
			KNADPJOAFPE.Release();
		}
		if (IAFOJHADNGJ != null)
		{
			IAFOJHADNGJ.Release();
		}
	}

	private void AOGGNBDHJAD()
	{
		if (BGBGHNEJPLO == null || BGBGHNEJPLO.Length != 10000)
		{
			BGBGHNEJPLO = new CBMLKGMCDKI[10000];
		}
		if (IPJLKNOFPKE == null)
		{
			IPJLKNOFPKE = new Dictionary<int, int>(10000);
		}
		else
		{
			IPJLKNOFPKE.Clear();
		}
		MGNNIHJMLFC = -1;
		if (_fogOfWarTexture == null)
		{
			HABCADECKAJ();
		}
		else if (enableFogOfWar && (EEGIFIDFOBF == null || EEGIFIDFOBF.Length == 0))
		{
			CIOIFDEFBJN();
		}
	}
}
