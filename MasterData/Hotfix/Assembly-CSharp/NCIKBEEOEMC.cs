using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AlanTools.Weather;
using DayNightWeather;
using GF.DarKov;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class NCIKBEEOEMC
{
	internal struct IKBFENALNII : IEquatable<IKBFENALNII>
	{
		public int LHNCOCMIMJI;

		public int NIBGJDPOPJH;

		public bool Equals(IKBFENALNII FAGMGGJEEDO)
		{
			if (LHNCOCMIMJI == FAGMGGJEEDO.LHNCOCMIMJI)
			{
				return NIBGJDPOPJH == FAGMGGJEEDO.NIBGJDPOPJH;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is IKBFENALNII)
			{
				return Equals((IKBFENALNII)BPNAMLNEDMJ);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (LHNCOCMIMJI * 397) ^ NIBGJDPOPJH;
		}
	}

	internal sealed class BBCMFAIIIFJ
	{
		internal IKBFENALNII JJHIEGJDPCP;

		public Renderer PIKMELFJMGI;

		public int NIBGJDPOPJH;

		public Material MKOPELCCFLB;

		public Material GBHHJDCNCLH;

		public int BALNDPFHCPF;

		public BBCMFAIIIFJ()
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

	public sealed class CCJNJEPHCGK
	{
		[CompilerGenerated]
		private Scene IGEKEOGDHHP__BackingField;

		private readonly HashSet<string> KPFHEFNGMHK = new HashSet<string>();

		private readonly Dictionary<string, GameObject> OBACJLLCMKL = new Dictionary<string, GameObject>();

		public Scene PPGDKONNEKJ
		{
			[CompilerGenerated]
			get
			{
				return IGEKEOGDHHP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IGEKEOGDHHP__BackingField = value;
			}
		}

		public T NBEKCGLKCBC<T>(string LJOKKHADJFE) where T : Component
		{
			GameObject gameObject = JICBBPKPFFC(LJOKKHADJFE);
			T val = ((gameObject != null) ? gameObject.GetComponent<T>() : null);
			if (gameObject != null && val == null)
			{
				NHADPLDNKPF(LJOKKHADJFE, "缺少 " + typeof(T).Name);
			}
			return val;
		}

		public T LIPIPIGODKL<T>() where T : Component
		{
			T val = null;
			if (PPGDKONNEKJ.IsValid() && PPGDKONNEKJ.isLoaded)
			{
				GameObject[] rootGameObjects = PPGDKONNEKJ.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					T[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<T>(includeInactive: true);
					foreach (T val2 in componentsInChildren)
					{
						if (val != null)
						{
							NHADPLDNKPF(typeof(T).Name, "匹配多个组件，跳过应用");
							return null;
						}
						val = val2;
					}
				}
			}
			if (val == null)
			{
				NHADPLDNKPF(typeof(T).Name, "未找到组件");
			}
			return val;
		}

		public GameObject JICBBPKPFFC(string LJOKKHADJFE)
		{
			if (string.IsNullOrEmpty(LJOKKHADJFE))
			{
				return null;
			}
			if (OBACJLLCMKL.TryGetValue(LJOKKHADJFE, out var value))
			{
				return value;
			}
			value = CGHEFMMPPOG(LJOKKHADJFE);
			OBACJLLCMKL.Add(LJOKKHADJFE, value);
			return value;
		}

		public T ECOPIECCHDM<T>(string LJOKKHADJFE) where T : VolumeComponent
		{
			Volume volume = NBEKCGLKCBC<Volume>(LJOKKHADJFE);
			VolumeProfile volumeProfile = ((volume != null) ? volume.profile : null);
			if (volumeProfile != null && volumeProfile.TryGet<T>(out var component))
			{
				return component;
			}
			if (volume != null)
			{
				NHADPLDNKPF(LJOKKHADJFE, "缺少 " + typeof(T).Name);
			}
			return null;
		}

		public void OFCHEBBKLAO()
		{
			OBACJLLCMKL.Clear();
		}

		private void NHADPLDNKPF(string LJOKKHADJFE, string MOCNOCHBIGD)
		{
			if (KPFHEFNGMHK.Add(LJOKKHADJFE + ":" + MOCNOCHBIGD))
			{
				Debug.LogWarning("DayNightWeather: 场景 '" + PPGDKONNEKJ.name + "' 路径 '" + LJOKKHADJFE + "' " + MOCNOCHBIGD + "，不会查找其他场景。");
			}
		}

		private GameObject CGHEFMMPPOG(string LJOKKHADJFE)
		{
			string text = LJOKKHADJFE.Trim('/');
			Transform transform = null;
			if (PPGDKONNEKJ.IsValid() && PPGDKONNEKJ.isLoaded)
			{
				GameObject[] rootGameObjects = PPGDKONNEKJ.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					Transform[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<Transform>(includeInactive: true);
					foreach (Transform transform2 in componentsInChildren)
					{
						string text2 = transform2.name;
						Transform parent = transform2.parent;
						while (parent != null)
						{
							text2 = parent.name + "/" + text2;
							parent = parent.parent;
						}
						bool num;
						if (!LJOKKHADJFE.StartsWith("/"))
						{
							if (text2 == text)
							{
								goto IL_00e1;
							}
							num = text2.EndsWith("/" + text, StringComparison.Ordinal);
						}
						else
						{
							num = text2 == text;
						}
						if (!num)
						{
							continue;
						}
						goto IL_00e1;
						IL_00e1:
						if (transform != null)
						{
							NHADPLDNKPF(LJOKKHADJFE, "路径匹配多个节点，请配置完整路径");
							return null;
						}
						transform = transform2;
					}
				}
			}
			if (transform == null)
			{
				NHADPLDNKPF(LJOKKHADJFE, "未找到节点");
			}
			if (!(transform != null))
			{
				return null;
			}
			return transform.gameObject;
		}

		public CCJNJEPHCGK(Scene NKLOIHCAJOG)
		{
			PPGDKONNEKJ = NKLOIHCAJOG;
		}
	}

	private sealed class KBNOLLKBIIA
	{
		public UnityEngine.Object KKGEHCPMFDC;

		public Action KCCFLHAEGFG;

		public int FDADICAIGDD;

		public KBNOLLKBIIA()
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

	public class JOMBPPCPFCB
	{
		public CCJNJEPHCGK KIJHMPIDDBA;

		public readonly List<Light> NAKDAADJGKN = new List<Light>();

		public readonly List<Light> ODPGAGDPOBB = new List<Light>();

		public readonly List<Light> COMMLEOLPFF = new List<Light>();

		public readonly List<ReflectionProbe> GMCCEHLPGAF = new List<ReflectionProbe>();

		public readonly List<GHPPOHJDNIK> BDICEIBBLNJ = new List<GHPPOHJDNIK>();

		public readonly List<HJEEODFMEAK> KLFMICJPNHF = new List<HJEEODFMEAK>();

		internal readonly HashSet<string> IPHPEJCLBBD = new HashSet<string>();

		internal bool[] MLGANFOHPHC;

		internal readonly HashSet<string> NLIBLMHLAKJ = new HashSet<string>();

		public Vignette GGHNJGDBBDL;

		public ColorLookup FMCPEALPHOO;

		public ColorAdjustments FIKPLDOHGLF;

		public ShadowsMidtonesHighlights FGNHNAFKGHI;

		public ExponentialHeightFog PJCMJIICHCK;

		public CloudShadow NBPAKIIFFMI;

		public GameScene PHECHJACMGP;

		public WeatherManager PEHPFJJBHIH;

		public GFForSkyboxPanoramic CKCGDOKAKCG;

		public GLC_Controller JPPMCPNNHDG;

		public readonly List<LODOPNNIDJC> FLAHNAIENDL = new List<LODOPNNIDJC>();

		public float ILGFMJGAJEE = 1f;

		public float FIGGPLBALPL;
	}

	public class MADJJJILHDA
	{
		public bool LOILLEENKPO;

		public List<NEMOKJCMGHM> NAKDAADJGKN = new List<NEMOKJCMGHM>();

		public List<PMNHIFGGNNA> ODPGAGDPOBB = new List<PMNHIFGGNNA>();

		public List<PMNHIFGGNNA> COMMLEOLPFF = new List<PMNHIFGGNNA>();

		public Color OIAGCKLHHCJ;

		public Color EHKBKBPNPFC;

		public Color NHJBPPLPNND;

		public Color EPBOGHJHPFE;

		public bool DBNMEJEDGKA;

		public GFForSkyboxPanoramic CKCGDOKAKCG;

		public Vector2 MDLLJNHPCKD;

		public Color DOHPDKNJOBM;

		public Color NEIEHEIIGJN;

		public float OKBCHCDEMHA;

		public float GLEGPKOMFBH;

		public float BNLLLFENDBP;

		public bool CANBBGAICCL;

		public Color KHBNEBIFIGO;

		public float KHLHPDIIFJB;

		public float IEHNFOKFOJN;

		public bool POLHAMLCBBN;

		public Texture NFPBGHAGPKH;

		public float HIADHBANJJE;

		public bool KGPMCKJFOCD;

		public float NFPBOFHFGIM;

		public float AOELEPAEPBH;

		public bool CDCEMGKHFFA;

		public Vector4 IJBNIHLKOLO;

		public Vector4 MKNIAPNBBDJ;

		public Vector4 EGAILNLNLMA;

		public bool KBLNCNAKDOG;

		public Color AJOEOEINALI;

		public float PLIBMJOHBFE;

		public float CECDGPCGGDF;

		public float LBODLMAKMOI;

		public float GLJNLGMJPDI;

		public Color AMEMOBBOBDD;

		public float CODIIPOOCHN;

		public bool JBBGIPLIIBJ;

		public Color EBCODACCLLH;

		public bool IEJONOLIPEH;

		public float AHPADMJLHOC;

		public bool DCMPOJLIFNA;

		public WeatherManager PEHPFJJBHIH;

		public APGFDOLCLKN ANLAMJLHMDL;

		public bool ADKBOECEDIB;

		public GLC_Controller DFENFNMGIEF;

		public GLC_Data FKMLOFNAJEM;

		public float EHIHJBCPEFD;

		public float JJIOHCJMNLM;

		public float HJCMEDHKJCM;

		public float BHBKEKJJKOJ;

		public float OLJCGAJLBJO;

		public float MIEEBEIJHEM;

		public List<EIGIMDENIDK> PGKNPCDEFBM = new List<EIGIMDENIDK>();

		public List<FAPIJNFNPCJ> MNALPKAKKEI = new List<FAPIJNFNPCJ>();

		public List<IKHBFLEKPOG> LDIBLKGFJLG = new List<IKHBFLEKPOG>();
	}

	public class PMNHIFGGNNA
	{
		public Color DEMILDDLMBN;

		public float BHCGKACPHII;

		public PMNHIFGGNNA()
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

	public class NEMOKJCMGHM
	{
		public Vector3 NHOLIFGCJGI;

		public Color DEMILDDLMBN;

		public float BHCGKACPHII;

		public float BAPNKICELMN;

		public NEMOKJCMGHM()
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

	public class EIGIMDENIDK
	{
		public ReflectionProbe FCDKIJEAMOF;

		public int GDOKHMHOCKH;

		public Cubemap LICOBFBFOHE;

		public int KLBKILNJKDO;

		public float BHCGKACPHII;

		public EIGIMDENIDK()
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

	public class GHPPOHJDNIK
	{
		public int CLPOJKOAPAM;

		public Renderer PIKMELFJMGI;

		public int NIBGJDPOPJH;

		public Material MKOPELCCFLB;

		public Material GBHHJDCNCLH;

		public int LNBCBCLOOIM;

		public bool MNCALEMADHL;

		public int DMGABIMGNLI;

		public bool ODDDDKIFMAG;

		internal BBCMFAIIIFJ EACILHIKJPD;

		public GHPPOHJDNIK()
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

	public class FAPIJNFNPCJ
	{
		public Renderer PIKMELFJMGI;

		public int NIBGJDPOPJH;

		public Material MKOPELCCFLB;

		public Material GBHHJDCNCLH;

		public int LNBCBCLOOIM;

		public bool MNCALEMADHL;

		public Color IIEOFHPEJJA;

		public int DMGABIMGNLI;

		public bool ODDDDKIFMAG;

		public Color PLJIPKMPECI;

		public FAPIJNFNPCJ()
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

	public class IKHBFLEKPOG
	{
		public ParticleSystem FKCOPCFIADP;

		public ParticleSystem.MinMaxGradient OCCJMNNAOPJ;

		public IKHBFLEKPOG()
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

	public class BHEHEKNGGEC
	{
		public ParticleSystem FKCOPCFIADP;

		public bool NNIPHNCPNBD;

		public Color LDIMLAHNAJL;

		public ParticleSystem.Particle[] JHCBBHFNIHJ;

		public BHEHEKNGGEC()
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

	public class LLFEAGLEMCG
	{
		public ParticleSystem FKCOPCFIADP;

		public BHEHEKNGGEC DCNCKLOKFJM;

		public LLFEAGLEMCG()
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

	public class HJEEODFMEAK
	{
		public int HEFGKPDPKAM;

		public readonly List<LLFEAGLEMCG> FCCLKAPJDNH = new List<LLFEAGLEMCG>();
	}

	public class LODOPNNIDJC
	{
		public string JJHIEGJDPCP;

		public GameObject JOKHGFMKLHL;

		public GameObject BJNGHCLFJAL;

		public DNKEGLJECOH CBDENCBHFFL;

		public ODLALBFEFEO IFFMFGMEFED;

		public ParticleSystem[] JHCBBHFNIHJ;

		public float[] LFDKOHEHMCC;

		public float[] LIHOICKMGFI;

		public List<JKFIHFLFBAK> BDICEIBBLNJ = new List<JKFIHFLFBAK>();

		public Animator JODIKCJCEIP;

		public WeatherFxItemSettings JLGHAFBMMJN;

		public float LELOIDPIDGN;

		public bool PAKDFHDECHM;

		public float KOAMJLKEAPE;

		public bool LBGFAIEPKJN;

		public bool IPHFONJDOED;
	}

	public enum BDIDGBGOPCH
	{
		MainColorAlpha,
		AdditionalAlpha
	}

	public class JKFIHFLFBAK
	{
		public Renderer PIKMELFJMGI;

		public int NIBGJDPOPJH;

		public Material MKOPELCCFLB;

		public Material GBHHJDCNCLH;

		public BDIDGBGOPCH DLLAMGPHCEE;

		public int DJNFPLOFLIE;

		public Color GKGDOENGCCD;

		public float BJAANNLJNDF;

		public bool JPIAGBNMBOK;

		public JKFIHFLFBAK()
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

	[CompilerGenerated]
	private sealed class OHNCFLGHGCL
	{
		public GFForSkyboxPanoramic sky;

		public Vector2 fogAngle;

		public Color fogColor;

		public Color tint;

		public float exposure;

		public float saturation;

		public float contrast;

		internal void AFEEGFPLLNP()
		{
			if (!(sky == null))
			{
				sky.FogAngleFade = fogAngle;
				sky.FogColor = fogColor;
				sky._Tint = tint;
				sky._Exposure = exposure;
				sky._Saturation = saturation;
				sky._Contrast = contrast;
			}
		}

		public OHNCFLGHGCL()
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

	[CompilerGenerated]
	private sealed class LLCMDCEKDPB
	{
		public VolumeComponent target;

		public VolumeComponent backup;

		public VolumeParameter[] parameters;

		public VolumeParameter[] savedParameters;

		public LLCMDCEKDPB()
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

		internal void PCECEDFPPAH()
		{
			if (target != null)
			{
				target.active = backup.active;
				for (int i = 0; i < parameters.Length; i++)
				{
					parameters[i].SetValue(savedParameters[i]);
					parameters[i].overrideState = savedParameters[i].overrideState;
				}
			}
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(backup);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(backup);
			}
		}
	}

	private const string BKNGFNGNGNA = "DayNightWeather";

	private static readonly Dictionary<IKBFENALNII, BBCMFAIIIFJ> NBGHAPEDGKL = new Dictionary<IKBFENALNII, BBCMFAIIIFJ>();

	private const float KEDCPFKGILH = 0.35f;

	private const float CDGHBFHHLOP = 1E-06f;

	private static readonly List<HJEEODFMEAK> LCIFMLIEJLN = new List<HJEEODFMEAK>();

	private static readonly Dictionary<UnityEngine.Object, KBNOLLKBIIA> AMFMOCHEFLB = new Dictionary<UnityEngine.Object, KBNOLLKBIIA>();

	private static readonly Dictionary<JOMBPPCPFCB, HashSet<KBNOLLKBIIA>> BJCNMABHBLF = new Dictionary<JOMBPPCPFCB, HashSet<KBNOLLKBIIA>>();

	private const string OMJGFEKJFNG = "MainCameraEffectRoot";

	private const float JGMGFLAOMEG = 0.001f;

	private static readonly int JKMDFILECDL = Shader.PropertyToID("_MainColor");

	private static readonly int FCIGIBOJNAJ = Shader.PropertyToID("_AdditionalAlpha");

	public const string PJMFLMEHBOP = "Skybox-Panoramic Light";

	public const string ECJFPAMKMAJ = "__DayNightWeatherFxPreview";

	public const string LLPIEDBGOLO = "WeatherFxPreviewCamera";

	public const string MGBHINLCGIK = "WeatherFxPreviewPlayerRoot";

	private static GrassSettings AMPKFHKINJH(GrassSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<GrassSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static ExponentialHeightFogSettings LHFIHLFJKBA(ExponentialHeightFogSettings ACCGGGPIHAM, ExponentialHeightFogSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		ExponentialHeightFogSettings exponentialHeightFogSettings = new ExponentialHeightFogSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return exponentialHeightFogSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return OBLJADBBJJJ(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return OBLJADBBJJJ(ACCGGGPIHAM);
		}
		exponentialHeightFogSettings.linearFogColor = Color.Lerp(ACCGGGPIHAM.linearFogColor, FMDHHEJLPML.linearFogColor, GIANBBJADPH);
		exponentialHeightFogSettings.linearFogStart = Mathf.Lerp(ACCGGGPIHAM.linearFogStart, FMDHHEJLPML.linearFogStart, GIANBBJADPH);
		exponentialHeightFogSettings.linearFogEnd = Mathf.Lerp(ACCGGGPIHAM.linearFogEnd, FMDHHEJLPML.linearFogEnd, GIANBBJADPH);
		exponentialHeightFogSettings.fogDensity = Mathf.Lerp(ACCGGGPIHAM.fogDensity, FMDHHEJLPML.fogDensity, GIANBBJADPH);
		exponentialHeightFogSettings.fogHeight = Mathf.Lerp(ACCGGGPIHAM.fogHeight, FMDHHEJLPML.fogHeight, GIANBBJADPH);
		exponentialHeightFogSettings.fogInScatteringColor = Color.Lerp(ACCGGGPIHAM.fogInScatteringColor, FMDHHEJLPML.fogInScatteringColor, GIANBBJADPH);
		exponentialHeightFogSettings.fogStartDistance = Mathf.Lerp(ACCGGGPIHAM.fogStartDistance, FMDHHEJLPML.fogStartDistance, GIANBBJADPH);
		return exponentialHeightFogSettings;
	}

	public static bool DEIAFGGMJKG(out ReflectionProbe MKDMDDENENE)
	{
		MKDMDDENENE = UnityEngine.Object.FindObjectOfType<ReflectionProbe>();
		return MKDMDDENENE != null;
	}

	public static bool IOKDGPDLMBJ(ShadowsMidtonesHighlightsSettings IEELGIJIDAL)
	{
		return IOKDGPDLMBJ(IEELGIJIDAL, "_PostEffect");
	}

	private static WeatherMaterialSettings ONLGEMAACOB(WeatherMaterialSettings ACCGGGPIHAM, WeatherMaterialSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		WeatherMaterialSettings weatherMaterialSettings = new WeatherMaterialSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return weatherMaterialSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return MEKHOPJOCKK(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return MEKHOPJOCKK(ACCGGGPIHAM);
		}
		int num = Mathf.Max((ACCGGGPIHAM.materialOverrides != null) ? ACCGGGPIHAM.materialOverrides.Count : 0, (FMDHHEJLPML.materialOverrides != null) ? FMDHHEJLPML.materialOverrides.Count : 0);
		weatherMaterialSettings.materialOverrides = new List<WeatherMaterialOverride>(num);
		for (int i = 0; i < num; i++)
		{
			WeatherMaterialOverride aCCGGGPIHAM = GNONOLAGKBD(ACCGGGPIHAM.materialOverrides, i);
			WeatherMaterialOverride fMDHHEJLPML = GNONOLAGKBD(FMDHHEJLPML.materialOverrides, i);
			weatherMaterialSettings.materialOverrides.Add(ILIFAHEIHJG(aCCGGGPIHAM, fMDHHEJLPML, GIANBBJADPH));
		}
		return weatherMaterialSettings;
	}

	private static void MHPIODACNKI(ExponentialHeightFogSettings FEJNILNCPEL, ExponentialHeightFogSettings BHPNAHLMIHE, float GIANBBJADPH, ExponentialHeightFog JPECMFIFKFI)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			KICBMMLLMOE(FEJNILNCPEL ?? BHPNAHLMIHE, JPECMFIFKFI);
		}
		else if (!(JPECMFIFKFI == null))
		{
			OANAADIHLIN(JPECMFIFKFI);
			JPECMFIFKFI.LinearFogColor.value = Color.Lerp(FEJNILNCPEL.linearFogColor, BHPNAHLMIHE.linearFogColor, GIANBBJADPH);
			JPECMFIFKFI.LinearFogStart.value = Mathf.Lerp(FEJNILNCPEL.linearFogStart, BHPNAHLMIHE.linearFogStart, GIANBBJADPH);
			JPECMFIFKFI.LinearFogEnd.value = Mathf.Lerp(FEJNILNCPEL.linearFogEnd, BHPNAHLMIHE.linearFogEnd, GIANBBJADPH);
			JPECMFIFKFI.FogDensity.value = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.fogDensity, BHPNAHLMIHE.fogDensity, GIANBBJADPH));
			JPECMFIFKFI.ExponentialHeightFogEnabled.value = JPECMFIFKFI.FogDensity.value > 0f;
			JPECMFIFKFI.FogHeight.value = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.fogHeight, BHPNAHLMIHE.fogHeight, GIANBBJADPH), -100f, 100f);
			JPECMFIFKFI.FogInScatteringColor.value = Color.Lerp(FEJNILNCPEL.fogInScatteringColor, BHPNAHLMIHE.fogInScatteringColor, GIANBBJADPH);
			JPECMFIFKFI.FogStartDistance.value = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.fogStartDistance, BHPNAHLMIHE.fogStartDistance, GIANBBJADPH), 0f, 50f);
			JPECMFIFKFI.active = JPECMFIFKFI.LinearFogEnabled.value || JPECMFIFKFI.FogDensity.value > 0f;
		}
	}

	private static void HAJCDIJEOEA(List<Light> IOHICEKAGOC, List<PMNHIFGGNNA> ONCFOEIHAJC)
	{
		if (ONCFOEIHAJC == null)
		{
			return;
		}
		ONCFOEIHAJC.Clear();
		if (IOHICEKAGOC == null)
		{
			return;
		}
		for (int i = 0; i < IOHICEKAGOC.Count; i++)
		{
			Light light = IOHICEKAGOC.get_Item(i);
			PMNHIFGGNNA pMNHIFGGNNA = new PMNHIFGGNNA();
			if (light != null)
			{
				pMNHIFGGNNA.DEMILDDLMBN = light.color;
				pMNHIFGGNNA.BHCGKACPHII = light.intensity;
			}
			ONCFOEIHAJC.Add(pMNHIFGGNNA);
		}
	}

	public static List<DirectionalLightOverride> NCAMGDBMNNF(List<DirectionalLightOverride> IMJEPJKHLDA)
	{
		List<DirectionalLightOverride> list = new List<DirectionalLightOverride>();
		if (IMJEPJKHLDA == null)
		{
			return list;
		}
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			list.Add(IALKKNDHOBI(IMJEPJKHLDA.get_Item(i)));
		}
		return list;
	}

	private static void KICBMMLLMOE(ExponentialHeightFogSettings JLGHAFBMMJN, ExponentialHeightFog JPECMFIFKFI)
	{
		if (JLGHAFBMMJN != null && !(JPECMFIFKFI == null))
		{
			OANAADIHLIN(JPECMFIFKFI);
			JPECMFIFKFI.LinearFogColor.value = JLGHAFBMMJN.linearFogColor;
			JPECMFIFKFI.LinearFogStart.value = JLGHAFBMMJN.linearFogStart;
			JPECMFIFKFI.LinearFogEnd.value = JLGHAFBMMJN.linearFogEnd;
			JPECMFIFKFI.FogDensity.value = Mathf.Clamp01(JLGHAFBMMJN.fogDensity);
			JPECMFIFKFI.ExponentialHeightFogEnabled.value = JPECMFIFKFI.FogDensity.value > 0f;
			JPECMFIFKFI.FogHeight.value = Mathf.Clamp(JLGHAFBMMJN.fogHeight, -100f, 100f);
			JPECMFIFKFI.FogInScatteringColor.value = JLGHAFBMMJN.fogInScatteringColor;
			JPECMFIFKFI.FogStartDistance.value = Mathf.Clamp(JLGHAFBMMJN.fogStartDistance, 0f, 50f);
			JPECMFIFKFI.active = JPECMFIFKFI.LinearFogEnabled.value || JPECMFIFKFI.FogDensity.value > 0f;
		}
	}

	private static bool[] FKGCHCIDOBF(JOMBPPCPFCB MFEGNJHOFCM, int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB <= 0)
		{
			return null;
		}
		if (MFEGNJHOFCM.MLGANFOHPHC == null || MFEGNJHOFCM.MLGANFOHPHC.Length < CCFNJIAIHMB)
		{
			MFEGNJHOFCM.MLGANFOHPHC = new bool[CCFNJIAIHMB];
			return MFEGNJHOFCM.MLGANFOHPHC;
		}
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			MFEGNJHOFCM.MLGANFOHPHC[i] = false;
		}
		return MFEGNJHOFCM.MLGANFOHPHC;
	}

	private static Material GKJIIHODEON(Renderer PIKMELFJMGI, int LIIAEDJDEMG)
	{
		if (PIKMELFJMGI == null || LIIAEDJDEMG < 0)
		{
			return null;
		}
		Material[] materials = PIKMELFJMGI.materials;
		if (materials == null || LIIAEDJDEMG >= materials.Length)
		{
			return null;
		}
		return materials[LIIAEDJDEMG];
	}

	private static int DLMEPOBBIOE(List<WeatherFxItemSettings> FJCKKPPFOEF, string JJHIEGJDPCP)
	{
		if (FJCKKPPFOEF == null)
		{
			return -1;
		}
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			WeatherFxItemSettings oIAPNLFMIFI = FJCKKPPFOEF.get_Item(i);
			if (IIGFOJHFINN(oIAPNLFMIFI) && DJALFMFOMGG(oIAPNLFMIFI, i) == JJHIEGJDPCP)
			{
				return i;
			}
		}
		return -1;
	}

	private static FogVisualSettings GMPKHJBEIKE(FogVisualSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new FogVisualSettings
		{
			fogColor = IMJEPJKHLDA.fogColor,
			fogStrength = IMJEPJKHLDA.fogStrength
		};
	}

	private static void AKGIALAJBCL(List<Light> DBGBFAJMMJB, List<AuxiliaryLightOverride> PGGKKLBKOOP, List<AuxiliaryLightOverride> OIIHIPFLDHO, float GIANBBJADPH, LightType ANOJLEPEKGL)
	{
		if (DBGBFAJMMJB == null)
		{
			return;
		}
		for (int i = 0; i < DBGBFAJMMJB.Count; i++)
		{
			Light light = DBGBFAJMMJB.get_Item(i);
			if (light == null)
			{
				continue;
			}
			light.type = ANOJLEPEKGL;
			AuxiliaryLightOverride auxiliaryLightOverride = GNONOLAGKBD(PGGKKLBKOOP, i);
			AuxiliaryLightOverride auxiliaryLightOverride2 = GNONOLAGKBD(OIIHIPFLDHO, i);
			AuxiliaryLightOverride auxiliaryLightOverride3 = auxiliaryLightOverride ?? auxiliaryLightOverride2;
			if (auxiliaryLightOverride3 != null)
			{
				if (auxiliaryLightOverride == null || auxiliaryLightOverride2 == null)
				{
					light.color = auxiliaryLightOverride3.color;
					light.intensity = auxiliaryLightOverride3.intensity;
				}
				else
				{
					light.color = Color.Lerp(auxiliaryLightOverride.color, auxiliaryLightOverride2.color, GIANBBJADPH);
					light.intensity = Mathf.Lerp(auxiliaryLightOverride.intensity, auxiliaryLightOverride2.intensity, GIANBBJADPH);
				}
			}
		}
	}

	private static List<ReflectionProbeSettings> KHGJAPECHMC(List<ReflectionProbeSettings> ACCGGGPIHAM, List<ReflectionProbeSettings> FMDHHEJLPML, float GIANBBJADPH)
	{
		int num = ACCGGGPIHAM?.Count ?? 0;
		int num2 = FMDHHEJLPML?.Count ?? 0;
		int num3 = Mathf.Max(num, num2);
		List<ReflectionProbeSettings> list = new List<ReflectionProbeSettings>(num3);
		for (int i = 0; i < num3; i++)
		{
			ReflectionProbeSettings aCCGGGPIHAM = ((i < num) ? ACCGGGPIHAM.get_Item(i) : null);
			ReflectionProbeSettings fMDHHEJLPML = ((i < num2) ? FMDHHEJLPML.get_Item(i) : null);
			list.Add(NBADHOOEAIP(aCCGGGPIHAM, fMDHHEJLPML, GIANBBJADPH));
		}
		return list;
	}

	private static void GCOKIJLPCIA(List<SharedWeatherMaterialDefinition> PEPILPLKKOG, List<FAPIJNFNPCJ> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		CMJFNLIMDJC.Clear();
		if (PEPILPLKKOG == null || PEPILPLKKOG.Count == 0)
		{
			return;
		}
		List<GHPPOHJDNIK> list = new List<GHPPOHJDNIK>();
		LAMIFLCHKAJ(PEPILPLKKOG, list);
		for (int i = 0; i < list.Count; i++)
		{
			GHPPOHJDNIK gHPPOHJDNIK = list.get_Item(i);
			if (gHPPOHJDNIK != null && !(gHPPOHJDNIK.GBHHJDCNCLH == null))
			{
				FAPIJNFNPCJ fAPIJNFNPCJ = new FAPIJNFNPCJ();
				fAPIJNFNPCJ.PIKMELFJMGI = gHPPOHJDNIK.PIKMELFJMGI;
				fAPIJNFNPCJ.NIBGJDPOPJH = gHPPOHJDNIK.NIBGJDPOPJH;
				fAPIJNFNPCJ.MKOPELCCFLB = gHPPOHJDNIK.MKOPELCCFLB;
				fAPIJNFNPCJ.GBHHJDCNCLH = gHPPOHJDNIK.GBHHJDCNCLH;
				fAPIJNFNPCJ.LNBCBCLOOIM = gHPPOHJDNIK.LNBCBCLOOIM;
				fAPIJNFNPCJ.MNCALEMADHL = gHPPOHJDNIK.MNCALEMADHL;
				fAPIJNFNPCJ.DMGABIMGNLI = gHPPOHJDNIK.DMGABIMGNLI;
				fAPIJNFNPCJ.ODDDDKIFMAG = gHPPOHJDNIK.ODDDDKIFMAG;
				if (fAPIJNFNPCJ.MNCALEMADHL)
				{
					fAPIJNFNPCJ.IIEOFHPEJJA = gHPPOHJDNIK.GBHHJDCNCLH.GetColor(fAPIJNFNPCJ.LNBCBCLOOIM);
				}
				if (fAPIJNFNPCJ.ODDDDKIFMAG)
				{
					fAPIJNFNPCJ.PLJIPKMPECI = gHPPOHJDNIK.GBHHJDCNCLH.GetColor(fAPIJNFNPCJ.DMGABIMGNLI);
				}
				CMJFNLIMDJC.Add(fAPIJNFNPCJ);
			}
		}
	}

	public static bool KHNNGABILCP(out GLC_Controller OINGEAGOEFI, out GLC_Data DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (!KGBDFKGFGIG(out OINGEAGOEFI) || OINGEAGOEFI == null)
		{
			return false;
		}
		DMLAAAJAFLL = OINGEAGOEFI.Data;
		return DMLAAAJAFLL != null;
	}

	private static void GDBMHOGELHF(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.CANBBGAICCL && DOHGKBPNPAL(out var GGHNJGDBBDL) && !(GGHNJGDBBDL == null))
		{
			GGHNJGDBBDL.active = MJCKAFAFJCH.KHLHPDIIFJB > 0f;
			GGHNJGDBBDL.color.value = MJCKAFAFJCH.KHBNEBIFIGO;
			GGHNJGDBBDL.intensity.value = MJCKAFAFJCH.KHLHPDIIFJB;
			GGHNJGDBBDL.smoothness.value = MJCKAFAFJCH.IEHNFOKFOJN;
		}
	}

	public static void GLAGAADJGLD(TimeWeatherSetting ONANDKNGBMI, TimeWeatherSetting CMKDLGINDHH, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM, bool DPLGBEHPCFD)
	{
		if (MFEGNJHOFCM == null)
		{
			return;
		}
		GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
		if (ONANDKNGBMI == null && CMKDLGINDHH == null)
		{
			return;
		}
		if (ONANDKNGBMI == null)
		{
			IDNILJNLFLG(CMKDLGINDHH, MFEGNJHOFCM, DPLGBEHPCFD);
		}
		else if (CMKDLGINDHH == null)
		{
			IDNILJNLFLG(ONANDKNGBMI, MFEGNJHOFCM, DPLGBEHPCFD);
		}
		else if (HJGLHIIHBEP(MFEGNJHOFCM, ONANDKNGBMI, CMKDLGINDHH))
		{
			OJENJFKDKLI(ONANDKNGBMI.lighting, CMKDLGINDHH.lighting, GIANBBJADPH, MFEGNJHOFCM);
			OEIGOAHBKMI(ONANDKNGBMI.sky, CMKDLGINDHH.sky, GIANBBJADPH, MFEGNJHOFCM.CKCGDOKAKCG);
			NLOMMGJJMNO(ONANDKNGBMI.postEffect, CMKDLGINDHH.postEffect, GIANBBJADPH, MFEGNJHOFCM);
			GBHHDONMJFH(ONANDKNGBMI.material, CMKDLGINDHH.material, GIANBBJADPH, MFEGNJHOFCM);
			KBAGBODDPFD(ONANDKNGBMI.grass, CMKDLGINDHH.grass, GIANBBJADPH, MFEGNJHOFCM.JPPMCPNNHDG);
			PFMNELLCLPM(ONANDKNGBMI.fogVisual, CMKDLGINDHH.fogVisual, GIANBBJADPH);
			OBNKFKBMFEA(ONANDKNGBMI.weatherFx, CMKDLGINDHH.weatherFx, GIANBBJADPH, MFEGNJHOFCM);
			FGFAMBECKLC(ONANDKNGBMI.weatherFx, CMKDLGINDHH.weatherFx, GIANBBJADPH, MFEGNJHOFCM);
			if (DPLGBEHPCFD)
			{
				DynamicGI.UpdateEnvironment();
			}
		}
	}

	private static GameSceneSettings MLIFENEPBPC(GameSceneSettings ACCGGGPIHAM, GameSceneSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		GameSceneSettings gameSceneSettings = new GameSceneSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return gameSceneSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return EPDICGDFCMJ(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return EPDICGDFCMJ(ACCGGGPIHAM);
		}
		gameSceneSettings.slopeLimit = Mathf.Lerp(ACCGGGPIHAM.slopeLimit, FMDHHEJLPML.slopeLimit, GIANBBJADPH);
		return gameSceneSettings;
	}

	private static void LGHKIPEHCFO(List<ReflectionProbeSettings> JLGHAFBMMJN, List<ReflectionProbe> PFILAKADPBF)
	{
		if (JLGHAFBMMJN != null && PFILAKADPBF != null)
		{
			int num = Mathf.Min(JLGHAFBMMJN.Count, PFILAKADPBF.Count);
			for (int i = 0; i < num; i++)
			{
				KFBCOJGMFDP(JLGHAFBMMJN.get_Item(i), PFILAKADPBF.get_Item(i));
			}
		}
	}

	private static void ENCLEEECJDH(WeatherMaterialSettings FEJNILNCPEL, WeatherMaterialSettings BHPNAHLMIHE, float GIANBBJADPH, List<GHPPOHJDNIK> FCCLKAPJDNH)
	{
		if (FCCLKAPJDNH == null || FCCLKAPJDNH.Count == 0 || (FEJNILNCPEL == null && BHPNAHLMIHE == null))
		{
			return;
		}
		GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
		for (int i = 0; i < FCCLKAPJDNH.Count; i++)
		{
			GHPPOHJDNIK gHPPOHJDNIK = FCCLKAPJDNH.get_Item(i);
			if (gHPPOHJDNIK == null || gHPPOHJDNIK.GBHHJDCNCLH == null)
			{
				continue;
			}
			WeatherMaterialOverride weatherMaterialOverride = GNONOLAGKBD(FEJNILNCPEL?.materialOverrides, gHPPOHJDNIK.CLPOJKOAPAM);
			WeatherMaterialOverride weatherMaterialOverride2 = GNONOLAGKBD(BHPNAHLMIHE?.materialOverrides, gHPPOHJDNIK.CLPOJKOAPAM);
			WeatherMaterialOverride weatherMaterialOverride3 = weatherMaterialOverride ?? weatherMaterialOverride2;
			if (weatherMaterialOverride3 != null)
			{
				if (weatherMaterialOverride == null || weatherMaterialOverride2 == null)
				{
					EJIMKOKOKAK(gHPPOHJDNIK, weatherMaterialOverride3);
				}
				else
				{
					EJIMKOKOKAK(gHPPOHJDNIK, weatherMaterialOverride, weatherMaterialOverride2, GIANBBJADPH);
				}
			}
		}
	}

	public static void OHCPCCJEIKG(WeatherMaterialSettings JLGHAFBMMJN, List<SharedWeatherMaterialDefinition> PEPILPLKKOG)
	{
		if (JLGHAFBMMJN != null && PEPILPLKKOG != null && PEPILPLKKOG.Count != 0)
		{
			List<GHPPOHJDNIK> list = new List<GHPPOHJDNIK>();
			LAMIFLCHKAJ(PEPILPLKKOG, list);
			ENCLEEECJDH(JLGHAFBMMJN, null, 0f, list);
		}
	}

	private static void JDEKACEOFJH(WeatherManagerSettings FEJNILNCPEL, WeatherManagerSettings BHPNAHLMIHE, float GIANBBJADPH, WeatherManager PEHPFJJBHIH)
	{
		if (!(PEHPFJJBHIH == null))
		{
			if (FEJNILNCPEL != null && BHPNAHLMIHE != null && IOFOGDNMLIE(FEJNILNCPEL.weatherType, BHPNAHLMIHE.weatherType))
			{
				PEHPFJJBHIH.GNIEIPKIDEF(FEJNILNCPEL.weatherType, BHPNAHLMIHE.weatherType, GIANBBJADPH);
			}
			else
			{
				IOPJDDKPDGF((GIANBBJADPH < 0.5f) ? (FEJNILNCPEL ?? BHPNAHLMIHE) : (BHPNAHLMIHE ?? FEJNILNCPEL), PEHPFJJBHIH);
			}
		}
	}

	private static CloudShadowSettings MEAKDHEJDHL(CloudShadowSettings ACCGGGPIHAM, CloudShadowSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		CloudShadowSettings cloudShadowSettings = new CloudShadowSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return cloudShadowSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return DPHMADPPLGM(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return DPHMADPPLGM(ACCGGGPIHAM);
		}
		cloudShadowSettings.cloudColor = Color.Lerp(ACCGGGPIHAM.cloudColor, FMDHHEJLPML.cloudColor, GIANBBJADPH);
		return cloudShadowSettings;
	}

	private static bool HJGLHIIHBEP(JOMBPPCPFCB MFEGNJHOFCM, TimeWeatherSetting FEJNILNCPEL, TimeWeatherSetting BHPNAHLMIHE)
	{
		if (!Application.isPlaying || MFEGNJHOFCM.KIJHMPIDDBA == null)
		{
			return true;
		}
		PONOLPNFKHG();
		if (MFEGNJHOFCM.KIJHMPIDDBA.PPGDKONNEKJ != SceneManager.GetActiveScene())
		{
			return false;
		}
		if (FEJNILNCPEL?.sky != null || BHPNAHLMIHE?.sky != null)
		{
			MIHAECFIIDM(MFEGNJHOFCM);
		}
		PostEffectSettings postEffectSettings = FEJNILNCPEL?.postEffect;
		PostEffectSettings postEffectSettings2 = BHPNAHLMIHE?.postEffect;
		if (postEffectSettings?.vignette != null || postEffectSettings2?.vignette != null)
		{
			IBBKCKIJPOF(MFEGNJHOFCM, MFEGNJHOFCM.GGHNJGDBBDL);
		}
		if (postEffectSettings?.colorLookup != null || postEffectSettings2?.colorLookup != null)
		{
			IBBKCKIJPOF(MFEGNJHOFCM, MFEGNJHOFCM.FMCPEALPHOO);
		}
		if (postEffectSettings?.colorAdjustments != null || postEffectSettings2?.colorAdjustments != null)
		{
			IBBKCKIJPOF(MFEGNJHOFCM, MFEGNJHOFCM.FIKPLDOHGLF);
		}
		if (postEffectSettings?.shadowsMidtonesHighlights != null || postEffectSettings2?.shadowsMidtonesHighlights != null)
		{
			IBBKCKIJPOF(MFEGNJHOFCM, MFEGNJHOFCM.FGNHNAFKGHI);
		}
		if (postEffectSettings?.exponentialHeightFog != null || postEffectSettings2?.exponentialHeightFog != null)
		{
			IBBKCKIJPOF(MFEGNJHOFCM, MFEGNJHOFCM.PJCMJIICHCK);
		}
		if (postEffectSettings?.cloudShadow != null || postEffectSettings2?.cloudShadow != null)
		{
			IBBKCKIJPOF(MFEGNJHOFCM, MFEGNJHOFCM.NBPAKIIFFMI);
		}
		return true;
	}

	public static void OJPABJBHJCC(JOMBPPCPFCB MFEGNJHOFCM, float DCKCNIDNCDF)
	{
		if (MFEGNJHOFCM != null)
		{
			MFEGNJHOFCM.ILGFMJGAJEE = Mathf.Clamp01(DCKCNIDNCDF);
			CHDHEEKHGIF(MFEGNJHOFCM);
		}
	}

	private static void BGHNHCAGCHM(VignetteSettings JLGHAFBMMJN, Vignette GGHNJGDBBDL)
	{
		if (JLGHAFBMMJN != null && !(GGHNJGDBBDL == null))
		{
			EJHPNGNOFEM(GGHNJGDBBDL);
			GGHNJGDBBDL.active = JLGHAFBMMJN.intensity > 0f;
			GGHNJGDBBDL.color.value = JLGHAFBMMJN.color;
			GGHNJGDBBDL.intensity.value = Mathf.Clamp01(JLGHAFBMMJN.intensity);
			GGHNJGDBBDL.smoothness.value = Mathf.Clamp(JLGHAFBMMJN.smoothness, 0.01f, 1f);
		}
	}

	public static bool OHAOIDIOGKK(out ExponentialHeightFog PJCMJIICHCK)
	{
		return OHAOIDIOGKK("_PostEffect", out PJCMJIICHCK);
	}

	public static bool DOHGKBPNPAL(string ENHCJFBDMPC, out Vignette GGHNJGDBBDL)
	{
		GGHNJGDBBDL = null;
		if (!KBNLFBNGPHE(ENHCJFBDMPC, out var NGIIIJKBPKB) || NGIIIJKBPKB == null)
		{
			return false;
		}
		VolumeProfile volumeProfile = BOPKEPIBBPA(NGIIIJKBPKB);
		if (volumeProfile == null)
		{
			return false;
		}
		if (volumeProfile.TryGet<Vignette>(out GGHNJGDBBDL))
		{
			return GGHNJGDBBDL != null;
		}
		return false;
	}

	public static void HCBLGPEFOHA(List<SharedWeatherMaterialDefinition> PEPILPLKKOG, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (MFEGNJHOFCM == null)
		{
			return;
		}
		LHCKBDNPGDG(MFEGNJHOFCM.BDICEIBBLNJ);
		if (PEPILPLKKOG == null || PEPILPLKKOG.Count == 0)
		{
			return;
		}
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			SharedWeatherMaterialDefinition sharedWeatherMaterialDefinition = PEPILPLKKOG.get_Item(i);
			if (sharedWeatherMaterialDefinition == null || string.IsNullOrEmpty(sharedWeatherMaterialDefinition.rendererHierarchyPath))
			{
				continue;
			}
			Renderer PIKMELFJMGI;
			if (MFEGNJHOFCM.KIJHMPIDDBA != null)
			{
				PIKMELFJMGI = MFEGNJHOFCM.KIJHMPIDDBA.NBEKCGLKCBC<Renderer>(sharedWeatherMaterialDefinition.rendererHierarchyPath);
			}
			else
			{
				NCBNNDGFNOF(sharedWeatherMaterialDefinition.rendererHierarchyPath, out PIKMELFJMGI);
			}
			if (PIKMELFJMGI == null)
			{
				continue;
			}
			int num = Mathf.Max(0, sharedWeatherMaterialDefinition.materialSlotIndex);
			Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
			if (sharedMaterials == null || num >= sharedMaterials.Length)
			{
				continue;
			}
			GHPPOHJDNIK gHPPOHJDNIK = DLFEPKKCFBL(MFEGNJHOFCM.BDICEIBBLNJ, PIKMELFJMGI, num);
			Material material = ((gHPPOHJDNIK != null) ? gHPPOHJDNIK.GBHHJDCNCLH : sharedMaterials[num]);
			if (material == null)
			{
				continue;
			}
			if (gHPPOHJDNIK == null)
			{
				material = DFBFPIPEODI.JGDDILGAMFH(PIKMELFJMGI, num, material);
			}
			string name = (string.IsNullOrEmpty(sharedWeatherMaterialDefinition.albedoPropertyName) ? "_BaseColor" : sharedWeatherMaterialDefinition.albedoPropertyName);
			string name2 = (string.IsNullOrEmpty(sharedWeatherMaterialDefinition.emissionPropertyName) ? "_EmissionColor" : sharedWeatherMaterialDefinition.emissionPropertyName);
			int num2 = (sharedWeatherMaterialDefinition.overrideAlbedo ? Shader.PropertyToID(name) : 0);
			int num3 = (sharedWeatherMaterialDefinition.overrideEmission ? Shader.PropertyToID(name2) : 0);
			bool flag = sharedWeatherMaterialDefinition.overrideAlbedo && material.HasProperty(num2);
			bool flag2 = sharedWeatherMaterialDefinition.overrideEmission && material.HasProperty(num3);
			if (!flag && !flag2)
			{
				continue;
			}
			BBCMFAIIIFJ value;
			if (gHPPOHJDNIK != null)
			{
				value = gHPPOHJDNIK.EACILHIKJPD;
			}
			else
			{
				IKBFENALNII iKBFENALNII = new IKBFENALNII
				{
					LHNCOCMIMJI = PIKMELFJMGI.GetInstanceID(),
					NIBGJDPOPJH = num
				};
				if (!NBGHAPEDGKL.TryGetValue(iKBFENALNII, out value) || value == null || value.PIKMELFJMGI != PIKMELFJMGI || value.GBHHJDCNCLH == null)
				{
					Material gBHHJDCNCLH = (sharedMaterials[num] = new Material(material)
					{
						name = material.name + " (DayNightWeather Runtime)",
						hideFlags = (HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild)
					});
					PIKMELFJMGI.sharedMaterials = sharedMaterials;
					DFBFPIPEODI.CKDMCFDNHPE(PIKMELFJMGI, num, gBHHJDCNCLH, "DayNightWeather");
					value = new BBCMFAIIIFJ
					{
						JJHIEGJDPCP = iKBFENALNII,
						PIKMELFJMGI = PIKMELFJMGI,
						NIBGJDPOPJH = num,
						MKOPELCCFLB = material,
						GBHHJDCNCLH = gBHHJDCNCLH,
						BALNDPFHCPF = 0
					};
					NBGHAPEDGKL.set_Item(iKBFENALNII, value);
				}
				value.BALNDPFHCPF++;
			}
			MFEGNJHOFCM.BDICEIBBLNJ.Add(new GHPPOHJDNIK
			{
				CLPOJKOAPAM = i,
				PIKMELFJMGI = PIKMELFJMGI,
				NIBGJDPOPJH = num,
				MKOPELCCFLB = value.MKOPELCCFLB,
				GBHHJDCNCLH = value.GBHHJDCNCLH,
				LNBCBCLOOIM = num2,
				MNCALEMADHL = flag,
				DMGABIMGNLI = num3,
				ODDDDKIFMAG = flag2,
				EACILHIKJPD = value
			});
		}
	}

	private static void ECOGBBDBECH(List<Light> DBGBFAJMMJB, List<PMNHIFGGNNA> CMJFNLIMDJC)
	{
		if (DBGBFAJMMJB == null || CMJFNLIMDJC == null)
		{
			return;
		}
		int num = Mathf.Min(DBGBFAJMMJB.Count, CMJFNLIMDJC.Count);
		for (int i = 0; i < num; i++)
		{
			Light light = DBGBFAJMMJB.get_Item(i);
			PMNHIFGGNNA pMNHIFGGNNA = CMJFNLIMDJC.get_Item(i);
			if (!(light == null) && pMNHIFGGNNA != null)
			{
				light.color = pMNHIFGGNNA.DEMILDDLMBN;
				light.intensity = pMNHIFGGNNA.BHCGKACPHII;
			}
		}
	}

	private static void GBHHDONMJFH(WeatherMaterialSettings FEJNILNCPEL, WeatherMaterialSettings BHPNAHLMIHE, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (MFEGNJHOFCM != null)
		{
			ENCLEEECJDH(FEJNILNCPEL, BHPNAHLMIHE, GIANBBJADPH, MFEGNJHOFCM.BDICEIBBLNJ);
		}
	}

	public static void CNPEDFJOKNP(WeatherFxSettings FEJNILNCPEL, WeatherFxSettings BHPNAHLMIHE, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (MFEGNJHOFCM != null)
		{
			NOJONACKCIF(FEJNILNCPEL, BHPNAHLMIHE, GIANBBJADPH, MFEGNJHOFCM.KLFMICJPNHF);
		}
	}

	private static VignetteSettings CMMOGBPBOGB(VignetteSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<VignetteSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	public static bool BHCAMNPGMCF(CloudShadowSettings IEELGIJIDAL)
	{
		return BHCAMNPGMCF(IEELGIJIDAL, "_PostEffect");
	}

	public static bool GEHENEMFAGA(string ENHCJFBDMPC, out ShadowsMidtonesHighlights FGNHNAFKGHI)
	{
		FGNHNAFKGHI = null;
		if (!KBNLFBNGPHE(ENHCJFBDMPC, out var NGIIIJKBPKB) || NGIIIJKBPKB == null)
		{
			return false;
		}
		VolumeProfile volumeProfile = BOPKEPIBBPA(NGIIIJKBPKB);
		if (volumeProfile == null)
		{
			return false;
		}
		if (volumeProfile.TryGet<ShadowsMidtonesHighlights>(out FGNHNAFKGHI))
		{
			return FGNHNAFKGHI != null;
		}
		return false;
	}

	private static void EJIMKOKOKAK(GHPPOHJDNIK IEELGIJIDAL, WeatherMaterialOverride HKEECEAMPNH)
	{
		if (IEELGIJIDAL.MNCALEMADHL)
		{
			IEELGIJIDAL.GBHHJDCNCLH.SetColor(IEELGIJIDAL.LNBCBCLOOIM, HKEECEAMPNH.albedoColor);
		}
		if (IEELGIJIDAL.ODDDDKIFMAG)
		{
			IEELGIJIDAL.GBHHJDCNCLH.SetColor(IEELGIJIDAL.DMGABIMGNLI, HKEECEAMPNH.emissionColor);
		}
	}

	private static ReflectionProbeSettings HNHFNGEMIJP(ReflectionProbeSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new ReflectionProbeSettings
		{
			mode = IMJEPJKHLDA.mode,
			customCubemap = IMJEPJKHLDA.customCubemap,
			importance = IMJEPJKHLDA.importance,
			intensity = IMJEPJKHLDA.intensity
		};
	}

	private static void BHCMHCLBJGG(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.JBBGIPLIIBJ = DCEPAGCMDGI(out var NBPAKIIFFMI) && NBPAKIIFFMI != null;
			if (MJCKAFAFJCH.JBBGIPLIIBJ)
			{
				MJCKAFAFJCH.EBCODACCLLH = NBPAKIIFFMI.cloudColor.value;
			}
		}
	}

	private static bool IIGFOJHFINN(WeatherFxItemSettings OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && OIAPNLFMIFI.enabled && (OIAPNLFMIFI.bindingType == DNKEGLJECOH.Camera || OIAPNLFMIFI.bindingType == DNKEGLJECOH.PlayerRoot))
		{
			return OIAPNLFMIFI.fxPrefab != null;
		}
		return false;
	}

	private static FogVisualSettings NPPPFBDMCHA(FogVisualSettings ACCGGGPIHAM, FogVisualSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		FogVisualSettings fogVisualSettings = new FogVisualSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return fogVisualSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return GMPKHJBEIKE(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return GMPKHJBEIKE(ACCGGGPIHAM);
		}
		fogVisualSettings.fogColor = Color.Lerp(ACCGGGPIHAM.fogColor, FMDHHEJLPML.fogColor, GIANBBJADPH);
		fogVisualSettings.fogStrength = Mathf.Lerp(ACCGGGPIHAM.fogStrength, FMDHHEJLPML.fogStrength, GIANBBJADPH);
		return fogVisualSettings;
	}

	private static LODOPNNIDJC IEPLDEIJOKL(WeatherFxItemSettings OIAPNLFMIFI, string JJHIEGJDPCP, JOMBPPCPFCB MFEGNJHOFCM)
	{
		Transform transform = JALNPKHANPC(OIAPNLFMIFI.bindingType);
		if (transform == null || OIAPNLFMIFI.fxPrefab == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(OIAPNLFMIFI.fxPrefab, transform, worldPositionStays: false);
		gameObject.name = OIAPNLFMIFI.fxPrefab.name + " (Weather Fx)";
		KJGICMANLJK(gameObject, OIAPNLFMIFI);
		LODOPNNIDJC lODOPNNIDJC = new LODOPNNIDJC
		{
			JJHIEGJDPCP = JJHIEGJDPCP,
			JOKHGFMKLHL = OIAPNLFMIFI.fxPrefab,
			BJNGHCLFJAL = gameObject,
			CBDENCBHFFL = OIAPNLFMIFI.bindingType,
			IFFMFGMEFED = OIAPNLFMIFI.controlMode,
			JODIKCJCEIP = gameObject.GetComponentInChildren<Animator>(includeInactive: true)
		};
		NMGFANIHPOA(lODOPNNIDJC);
		BOPKFCDBBPI(lODOPNNIDJC, MFEGNJHOFCM);
		IPJJMBLFNEF(lODOPNNIDJC, 0f, OIAPNLFMIFI);
		return lODOPNNIDJC;
	}

	private static void HIMEAPODEOC(LODOPNNIDJC LIIAEDJDEMG)
	{
		if (LIIAEDJDEMG == null || LIIAEDJDEMG.BDICEIBBLNJ == null)
		{
			return;
		}
		for (int i = 0; i < LIIAEDJDEMG.BDICEIBBLNJ.Count; i++)
		{
			JKFIHFLFBAK jKFIHFLFBAK = LIIAEDJDEMG.BDICEIBBLNJ.get_Item(i);
			if (jKFIHFLFBAK == null || !jKFIHFLFBAK.JPIAGBNMBOK)
			{
				continue;
			}
			if (jKFIHFLFBAK.PIKMELFJMGI != null && jKFIHFLFBAK.NIBGJDPOPJH >= 0 && jKFIHFLFBAK.MKOPELCCFLB != null)
			{
				Material[] sharedMaterials = jKFIHFLFBAK.PIKMELFJMGI.sharedMaterials;
				if (sharedMaterials != null && jKFIHFLFBAK.NIBGJDPOPJH < sharedMaterials.Length)
				{
					sharedMaterials[jKFIHFLFBAK.NIBGJDPOPJH] = jKFIHFLFBAK.MKOPELCCFLB;
					jKFIHFLFBAK.PIKMELFJMGI.sharedMaterials = sharedMaterials;
				}
			}
			if (jKFIHFLFBAK.GBHHJDCNCLH != null)
			{
				UnityEngine.Object.DestroyImmediate(jKFIHFLFBAK.GBHHJDCNCLH);
			}
		}
		LIIAEDJDEMG.BDICEIBBLNJ.Clear();
	}

	public static bool EMHPGOKECBC(GameSceneSettings IEELGIJIDAL, string HMJBFGGCMLI)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!OJADHIEOLBN(HMJBFGGCMLI, out var PHECHJACMGP) || PHECHJACMGP == null)
		{
			return false;
		}
		IEELGIJIDAL.slopeLimit = PHECHJACMGP.slopeLimit;
		return true;
	}

	private static void IOPJDDKPDGF(WeatherManagerSettings JLGHAFBMMJN, WeatherManager PEHPFJJBHIH)
	{
		if (JLGHAFBMMJN != null && !(PEHPFJJBHIH == null))
		{
			PEHPFJJBHIH.IFININAEECF(JLGHAFBMMJN.weatherType);
		}
	}

	private static void LKPBHNPNAEP(LODOPNNIDJC LIIAEDJDEMG, JOMBPPCPFCB MFEGNJHOFCM)
	{
		float num = (LIIAEDJDEMG.PAKDFHDECHM ? MFEGNJHOFCM.FIGGPLBALPL : (1f - MFEGNJHOFCM.FIGGPLBALPL));
		float num2 = LIIAEDJDEMG.LELOIDPIDGN * num * MFEGNJHOFCM.ILGFMJGAJEE;
		IPJJMBLFNEF(LIIAEDJDEMG, num2, LIIAEDJDEMG.JLGHAFBMMJN);
		if (num2 <= 0.001f && LIIAEDJDEMG.BJNGHCLFJAL != null)
		{
			LIIAEDJDEMG.BJNGHCLFJAL.SetActive(value: false);
		}
	}

	public static void NMKCHDBLJEH(PostEffectSettings HABHLEHIKIP, PostEffectVolumeBindings JFECKPKINIC)
	{
		if (HABHLEHIKIP != null)
		{
			string eNHCJFBDMPC = ((JFECKPKINIC != null) ? JFECKPKINIC.vignetteVolumePath : "_PostEffect");
			string eNHCJFBDMPC2 = ((JFECKPKINIC != null) ? JFECKPKINIC.colorLookupVolumePath : "_PostEffect");
			string eNHCJFBDMPC3 = ((JFECKPKINIC != null) ? JFECKPKINIC.colorAdjustmentsVolumePath : "_PostEffect");
			string eNHCJFBDMPC4 = ((JFECKPKINIC != null) ? JFECKPKINIC.shadowsMidtonesHighlightsVolumePath : "_PostEffect");
			string eNHCJFBDMPC5 = ((JFECKPKINIC != null) ? JFECKPKINIC.exponentialHeightFogVolumePath : "_PostEffect");
			string eNHCJFBDMPC6 = ((JFECKPKINIC != null) ? JFECKPKINIC.cloudShadowVolumePath : "_PostEffect");
			string text = ((JFECKPKINIC != null) ? JFECKPKINIC.gameScenePath : "_PostEffect");
			string text2 = ((JFECKPKINIC != null) ? JFECKPKINIC.weatherManagerPath : "_PostEffect");
			if (string.IsNullOrEmpty(text))
			{
				text = "_PostEffect";
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "_PostEffect";
			}
			if (DOHGKBPNPAL(eNHCJFBDMPC, out var GGHNJGDBBDL) && GGHNJGDBBDL != null)
			{
				BGHNHCAGCHM(HABHLEHIKIP.vignette, GGHNJGDBBDL);
			}
			if (BMIBHCJAPMG(eNHCJFBDMPC2, out var FMCPEALPHOO) && FMCPEALPHOO != null)
			{
				JNHJKFHCJKN(HABHLEHIKIP.colorLookup, FMCPEALPHOO);
			}
			if (GMOBDHNFPJG(eNHCJFBDMPC3, out var FIKPLDOHGLF) && FIKPLDOHGLF != null)
			{
				KNHPBKANMOE(HABHLEHIKIP.colorAdjustments, FIKPLDOHGLF);
			}
			if (GEHENEMFAGA(eNHCJFBDMPC4, out var FGNHNAFKGHI) && FGNHNAFKGHI != null)
			{
				AEHBBNPMCKM(HABHLEHIKIP.shadowsMidtonesHighlights, FGNHNAFKGHI);
			}
			if (OHAOIDIOGKK(eNHCJFBDMPC5, out var PJCMJIICHCK) && PJCMJIICHCK != null)
			{
				KICBMMLLMOE(HABHLEHIKIP.exponentialHeightFog, PJCMJIICHCK);
			}
			if (DCEPAGCMDGI(eNHCJFBDMPC6, out var NBPAKIIFFMI) && NBPAKIIFFMI != null)
			{
				PEINHLNIEAP(HABHLEHIKIP.cloudShadow, NBPAKIIFFMI);
			}
			if (OJADHIEOLBN(text, out var PHECHJACMGP) && PHECHJACMGP != null)
			{
				MHDAHENEHLM(HABHLEHIKIP.gameScene, PHECHJACMGP);
			}
			if (CKPCJDKPNKA(text2, out var PEHPFJJBHIH) && PEHPFJJBHIH != null)
			{
				IOPJDDKPDGF(HABHLEHIKIP.weatherManager, PEHPFJJBHIH);
			}
		}
	}

	public static void KEJNPFIGEBD(GrassSettings JLGHAFBMMJN)
	{
		if (KGBDFKGFGIG(out var OINGEAGOEFI))
		{
			KEJNPFIGEBD(JLGHAFBMMJN, OINGEAGOEFI);
		}
	}

	public static bool HJGFMDPGGBE(string HMJBFGGCMLI, out GFForSkyboxPanoramic CKCGDOKAKCG)
	{
		CKCGDOKAKCG = null;
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			HMJBFGGCMLI = "Skybox-Panoramic Light";
		}
		GameObject gameObject = GameObject.Find(HMJBFGGCMLI);
		if (gameObject == null)
		{
			return false;
		}
		CKCGDOKAKCG = gameObject.GetComponent<GFForSkyboxPanoramic>();
		return CKCGDOKAKCG != null;
	}

	private static void FHAJMPDMELA(List<Light> FEIGMFNLENB, List<NEMOKJCMGHM> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		CMJFNLIMDJC.Clear();
		if (FEIGMFNLENB == null)
		{
			return;
		}
		for (int i = 0; i < FEIGMFNLENB.Count; i++)
		{
			Light light = FEIGMFNLENB.get_Item(i);
			NEMOKJCMGHM nEMOKJCMGHM = new NEMOKJCMGHM();
			if (light != null)
			{
				nEMOKJCMGHM.NHOLIFGCJGI = light.transform.localEulerAngles;
				nEMOKJCMGHM.DEMILDDLMBN = light.color;
				nEMOKJCMGHM.BHCGKACPHII = light.intensity;
				nEMOKJCMGHM.BAPNKICELMN = light.shadowStrength;
			}
			CMJFNLIMDJC.Add(nEMOKJCMGHM);
		}
	}

	private static void IINFEIELIMM(List<SharedParticleLightDefinition> PEPILPLKKOG, List<IKHBFLEKPOG> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		CMJFNLIMDJC.Clear();
		if (PEPILPLKKOG == null || PEPILPLKKOG.Count == 0)
		{
			return;
		}
		List<HJEEODFMEAK> list = new List<HJEEODFMEAK>();
		DMBEPLAIMDO(PEPILPLKKOG, list);
		for (int i = 0; i < list.Count; i++)
		{
			HJEEODFMEAK hJEEODFMEAK = list.get_Item(i);
			if (hJEEODFMEAK == null)
			{
				continue;
			}
			for (int j = 0; j < hJEEODFMEAK.FCCLKAPJDNH.Count; j++)
			{
				ParticleSystem particleSystem = hJEEODFMEAK.FCCLKAPJDNH.get_Item(j)?.FKCOPCFIADP;
				if (!(particleSystem == null))
				{
					IKHBFLEKPOG iKHBFLEKPOG = new IKHBFLEKPOG();
					iKHBFLEKPOG.FKCOPCFIADP = particleSystem;
					iKHBFLEKPOG.OCCJMNNAOPJ = particleSystem.main.startColor;
					CMJFNLIMDJC.Add(iKHBFLEKPOG);
				}
			}
		}
	}

	public static MADJJJILHDA FMGMCEJGNEJ(List<Light> NAKDAADJGKN, List<Light> ODPGAGDPOBB, List<Light> COMMLEOLPFF, List<SharedWeatherMaterialDefinition> JGOHHCIECEN = null, string LPCPLBPEAIK = null, List<SharedParticleLightDefinition> IMBMKIBOKEK = null, PostEffectVolumeBindings PPMLPENMJLA = null, List<ReflectionProbe> GMCCEHLPGAF = null)
	{
		MADJJJILHDA mADJJJILHDA = new MADJJJILHDA();
		mADJJJILHDA.LOILLEENKPO = true;
		FHAJMPDMELA(NAKDAADJGKN, mADJJJILHDA.NAKDAADJGKN);
		HAJCDIJEOEA(ODPGAGDPOBB, mADJJJILHDA.ODPGAGDPOBB);
		HAJCDIJEOEA(COMMLEOLPFF, mADJJJILHDA.COMMLEOLPFF);
		mADJJJILHDA.OIAGCKLHHCJ = RenderSettings.ambientLight;
		mADJJJILHDA.EHKBKBPNPFC = RenderSettings.ambientSkyColor;
		mADJJJILHDA.NHJBPPLPNND = RenderSettings.ambientEquatorColor;
		mADJJJILHDA.EPBOGHJHPFE = RenderSettings.ambientGroundColor;
		NGOGGFNCKKA(mADJJJILHDA, LPCPLBPEAIK);
		JOFENCBKEMP(mADJJJILHDA);
		LOCPIKNJKJL(mADJJJILHDA);
		APEJKOFNOKM(mADJJJILHDA);
		PJPDFJDLOMO(mADJJJILHDA);
		OGKLJKHFLJF(mADJJJILHDA);
		BHCMHCLBJGG(mADJJJILHDA);
		FBAAKEMFKIA(mADJJJILHDA);
		string hMJBFGGCMLI = ((PPMLPENMJLA != null) ? PPMLPENMJLA.weatherManagerPath : "_PostEffect");
		KOOKEAMOBGI(mADJJJILHDA, hMJBFGGCMLI);
		DPNJJIPKNGD(mADJJJILHDA);
		LMNHBOILODP(GMCCEHLPGAF, mADJJJILHDA.PGKNPCDEFBM);
		GCOKIJLPCIA(JGOHHCIECEN, mADJJJILHDA.MNALPKAKKEI);
		IINFEIELIMM(IMBMKIBOKEK, mADJJJILHDA.LDIBLKGFJLG);
		return mADJJJILHDA;
	}

	public static TimeWeatherSetting LGBDIGJNPOM(TimeWeatherSetting ONANDKNGBMI, TimeWeatherSetting CMKDLGINDHH, float GIANBBJADPH)
	{
		GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
		if (ONANDKNGBMI == null && CMKDLGINDHH == null)
		{
			return null;
		}
		if (ONANDKNGBMI == null)
		{
			return BIMIGMCACBA(CMKDLGINDHH);
		}
		if (CMKDLGINDHH == null)
		{
			return BIMIGMCACBA(ONANDKNGBMI);
		}
		return new TimeWeatherSetting
		{
			phase = ((GIANBBJADPH < 0.5f) ? ONANDKNGBMI.phase : CMKDLGINDHH.phase),
			weather = ((GIANBBJADPH < 0.5f) ? ONANDKNGBMI.weather : CMKDLGINDHH.weather),
			comment = "Blend Preview",
			lighting = IBBDGIOMFIN(ONANDKNGBMI.lighting, CMKDLGINDHH.lighting, GIANBBJADPH),
			sky = EFCGLBDGHPL(ONANDKNGBMI.sky, CMKDLGINDHH.sky, GIANBBJADPH),
			weatherFx = OEHCMBAKMEK(ONANDKNGBMI.weatherFx, CMKDLGINDHH.weatherFx, GIANBBJADPH),
			material = ONLGEMAACOB(ONANDKNGBMI.material, CMKDLGINDHH.material, GIANBBJADPH),
			grass = JJPBOJNHOON(ONANDKNGBMI.grass, CMKDLGINDHH.grass, GIANBBJADPH),
			fogVisual = NPPPFBDMCHA(ONANDKNGBMI.fogVisual, CMKDLGINDHH.fogVisual, GIANBBJADPH),
			postEffect = CAFOFECNCEG(ONANDKNGBMI.postEffect, CMKDLGINDHH.postEffect, GIANBBJADPH)
		};
	}

	private static void AHPBFLMHMMC(LODOPNNIDJC LIIAEDJDEMG)
	{
		if (LIIAEDJDEMG == null)
		{
			return;
		}
		HIMEAPODEOC(LIIAEDJDEMG);
		if (!(LIIAEDJDEMG.BJNGHCLFJAL == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(LIIAEDJDEMG.BJNGHCLFJAL);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(LIIAEDJDEMG.BJNGHCLFJAL);
			}
			LIIAEDJDEMG.BJNGHCLFJAL = null;
		}
	}

	private static GrassSettings JJPBOJNHOON(GrassSettings ACCGGGPIHAM, GrassSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		GrassSettings grassSettings = new GrassSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return grassSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return AMPKFHKINJH(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return AMPKFHKINJH(ACCGGGPIHAM);
		}
		grassSettings.BakedLightStrength = Mathf.Lerp(ACCGGGPIHAM.BakedLightStrength, FMDHHEJLPML.BakedLightStrength, GIANBBJADPH);
		grassSettings.BakedLightSaturation = Mathf.Lerp(ACCGGGPIHAM.BakedLightSaturation, FMDHHEJLPML.BakedLightSaturation, GIANBBJADPH);
		grassSettings.ShadowBoost = Mathf.Lerp(ACCGGGPIHAM.ShadowBoost, FMDHHEJLPML.ShadowBoost, GIANBBJADPH);
		grassSettings.ShadowBoostColorInfluence = Mathf.Lerp(ACCGGGPIHAM.ShadowBoostColorInfluence, FMDHHEJLPML.ShadowBoostColorInfluence, GIANBBJADPH);
		grassSettings.LowFreqAlbedoBlend = Mathf.Lerp(ACCGGGPIHAM.LowFreqAlbedoBlend, FMDHHEJLPML.LowFreqAlbedoBlend, GIANBBJADPH);
		grassSettings.ContactAOStrength = Mathf.Lerp(ACCGGGPIHAM.ContactAOStrength, FMDHHEJLPML.ContactAOStrength, GIANBBJADPH);
		return grassSettings;
	}

	private static WeatherMaterialOverride ILIFAHEIHJG(WeatherMaterialOverride ACCGGGPIHAM, WeatherMaterialOverride FMDHHEJLPML, float GIANBBJADPH)
	{
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return new WeatherMaterialOverride();
		}
		if (ACCGGGPIHAM == null)
		{
			return JPEIDFOCLOB(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return JPEIDFOCLOB(ACCGGGPIHAM);
		}
		return new WeatherMaterialOverride
		{
			albedoColor = Color.Lerp(ACCGGGPIHAM.albedoColor, FMDHHEJLPML.albedoColor, GIANBBJADPH),
			emissionColor = Color.Lerp(ACCGGGPIHAM.emissionColor, FMDHHEJLPML.emissionColor, GIANBBJADPH)
		};
	}

	private static void OANAADIHLIN(ExponentialHeightFog JPECMFIFKFI)
	{
		if (!(JPECMFIFKFI == null))
		{
			JPECMFIFKFI.LinearFogEnabled.overrideState = true;
			JPECMFIFKFI.LinearFogColor.overrideState = true;
			JPECMFIFKFI.LinearFogStart.overrideState = true;
			JPECMFIFKFI.LinearFogEnd.overrideState = true;
			JPECMFIFKFI.ExponentialHeightFogEnabled.overrideState = true;
			JPECMFIFKFI.FogDensity.overrideState = true;
			JPECMFIFKFI.FogHeight.overrideState = true;
			JPECMFIFKFI.FogInScatteringColor.overrideState = true;
			JPECMFIFKFI.FogStartDistance.overrideState = true;
		}
	}

	public static bool ELAMABMFLOC(VignetteSettings IEELGIJIDAL)
	{
		return ELAMABMFLOC(IEELGIJIDAL, "_PostEffect");
	}

	private static void DBAHCIFMDII(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.POLHAMLCBBN && BMIBHCJAPMG(out var FMCPEALPHOO) && !(FMCPEALPHOO == null))
		{
			FMCPEALPHOO.texture.value = MJCKAFAFJCH.NFPBGHAGPKH;
			FMCPEALPHOO.contribution.value = MJCKAFAFJCH.HIADHBANJJE;
		}
	}

	public static bool ELAMABMFLOC(VignetteSettings IEELGIJIDAL, string ENHCJFBDMPC)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!DOHGKBPNPAL(ENHCJFBDMPC, out var GGHNJGDBBDL) || GGHNJGDBBDL == null)
		{
			return false;
		}
		IEELGIJIDAL.color = GGHNJGDBBDL.color.value;
		IEELGIJIDAL.intensity = GGHNJGDBBDL.intensity.value;
		IEELGIJIDAL.smoothness = GGHNJGDBBDL.smoothness.value;
		return true;
	}

	public static void NMKCHDBLJEH(PostEffectSettings HABHLEHIKIP)
	{
		NMKCHDBLJEH(HABHLEHIKIP, null);
	}

	private static void NMGFANIHPOA(LODOPNNIDJC LIIAEDJDEMG)
	{
		if (LIIAEDJDEMG != null && !(LIIAEDJDEMG.BJNGHCLFJAL == null))
		{
			LIIAEDJDEMG.JHCBBHFNIHJ = LIIAEDJDEMG.BJNGHCLFJAL.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			LIIAEDJDEMG.LFDKOHEHMCC = new float[LIIAEDJDEMG.JHCBBHFNIHJ.Length];
			LIIAEDJDEMG.LIHOICKMGFI = new float[LIIAEDJDEMG.JHCBBHFNIHJ.Length];
			for (int i = 0; i < LIIAEDJDEMG.JHCBBHFNIHJ.Length; i++)
			{
				ParticleSystem.EmissionModule emission = LIIAEDJDEMG.JHCBBHFNIHJ[i].emission;
				LIIAEDJDEMG.LFDKOHEHMCC[i] = emission.rateOverTimeMultiplier;
				LIIAEDJDEMG.LIHOICKMGFI[i] = emission.rateOverDistanceMultiplier;
			}
		}
	}

	private static bool IOFOGDNMLIE(APGFDOLCLKN FEJNILNCPEL, APGFDOLCLKN BHPNAHLMIHE)
	{
		if (FEJNILNCPEL != APGFDOLCLKN.eNormal || BHPNAHLMIHE != APGFDOLCLKN.eLightRain)
		{
			if (FEJNILNCPEL == APGFDOLCLKN.eLightRain)
			{
				return BHPNAHLMIHE == APGFDOLCLKN.eNormal;
			}
			return false;
		}
		return true;
	}

	private static void OGIPFOOLCAL(List<Light> DBGBFAJMMJB, List<AuxiliaryLightOverride> JLGHAFBMMJN, LightType ANOJLEPEKGL)
	{
		if (DBGBFAJMMJB == null)
		{
			return;
		}
		for (int i = 0; i < DBGBFAJMMJB.Count; i++)
		{
			Light light = DBGBFAJMMJB.get_Item(i);
			if (!(light == null))
			{
				light.type = ANOJLEPEKGL;
				AuxiliaryLightOverride auxiliaryLightOverride = ((JLGHAFBMMJN != null && i < JLGHAFBMMJN.Count) ? JLGHAFBMMJN.get_Item(i) : null);
				if (auxiliaryLightOverride != null)
				{
					light.color = auxiliaryLightOverride.color;
					light.intensity = auxiliaryLightOverride.intensity;
				}
			}
		}
	}

	private static void KBAGBODDPFD(GrassSettings FEJNILNCPEL, GrassSettings BHPNAHLMIHE, float GIANBBJADPH, GLC_Controller OINGEAGOEFI)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			KEJNPFIGEBD(FEJNILNCPEL ?? BHPNAHLMIHE, OINGEAGOEFI);
		}
		else if (!(OINGEAGOEFI == null) && !(OINGEAGOEFI.Data == null))
		{
			GLC_Data data = OINGEAGOEFI.Data;
			data.BakedLightStrength = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.BakedLightStrength, BHPNAHLMIHE.BakedLightStrength, GIANBBJADPH), 0f, 2f);
			data.BakedLightSaturation = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.BakedLightSaturation, BHPNAHLMIHE.BakedLightSaturation, GIANBBJADPH));
			data.ShadowBoost = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.ShadowBoost, BHPNAHLMIHE.ShadowBoost, GIANBBJADPH), 0f, 2f);
			data.ShadowBoostColorInfluence = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.ShadowBoostColorInfluence, BHPNAHLMIHE.ShadowBoostColorInfluence, GIANBBJADPH));
			data.LowFreqAlbedoBlend = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.LowFreqAlbedoBlend, BHPNAHLMIHE.LowFreqAlbedoBlend, GIANBBJADPH));
			data.ContactAOStrength = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.ContactAOStrength, BHPNAHLMIHE.ContactAOStrength, GIANBBJADPH), 0f, 2f);
			OINGEAGOEFI.AHHGINJEBIL();
		}
	}

	private static List<WeatherFxParticleLightOverride> DHGGFBCDMJP(List<WeatherFxParticleLightOverride> IMJEPJKHLDA)
	{
		List<WeatherFxParticleLightOverride> list = new List<WeatherFxParticleLightOverride>();
		if (IMJEPJKHLDA == null)
		{
			return list;
		}
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			WeatherFxParticleLightOverride weatherFxParticleLightOverride = IMJEPJKHLDA.get_Item(i);
			WeatherFxParticleLightOverride weatherFxParticleLightOverride2 = new WeatherFxParticleLightOverride();
			if (weatherFxParticleLightOverride != null)
			{
				weatherFxParticleLightOverride2.startColor = weatherFxParticleLightOverride.startColor;
			}
			list.Add(weatherFxParticleLightOverride2);
		}
		return list;
	}

	private static bool CMNFPMEKCAH(List<GHPPOHJDNIK> FCCLKAPJDNH, int AFAIAHOHDHJ, BBCMFAIIIFJ GFCGEJKBCOK)
	{
		for (int i = 0; i < AFAIAHOHDHJ; i++)
		{
			GHPPOHJDNIK gHPPOHJDNIK = FCCLKAPJDNH.get_Item(i);
			if (gHPPOHJDNIK != null && gHPPOHJDNIK.EACILHIKJPD == GFCGEJKBCOK)
			{
				return true;
			}
		}
		return false;
	}

	public static Light IDIOBLICJAF(string HMJBFGGCMLI)
	{
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			return null;
		}
		GameObject gameObject = null;
		string[] array = HMJBFGGCMLI.Split('/');
		if (array.Length == 0)
		{
			return null;
		}
		GameObject[] array2 = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject gameObject2 in array2)
		{
			if (gameObject2.transform.parent == null && gameObject2.name == array[0])
			{
				gameObject = gameObject2;
				break;
			}
		}
		if (gameObject == null)
		{
			return null;
		}
		Transform transform = gameObject.transform;
		for (int j = 1; j < array.Length; j++)
		{
			Transform transform2 = transform.Find(array[j]);
			if (transform2 == null)
			{
				return null;
			}
			transform = transform2;
		}
		return transform.GetComponent<Light>();
	}

	public static void DMBEPLAIMDO(List<SharedParticleLightDefinition> PEPILPLKKOG, List<HJEEODFMEAK> FMKLIFIKEOO, CCJNJEPHCGK JFECKPKINIC = null)
	{
		if (FMKLIFIKEOO == null)
		{
			return;
		}
		FMKLIFIKEOO.Clear();
		if (PEPILPLKKOG == null || PEPILPLKKOG.Count == 0)
		{
			return;
		}
		List<ParticleSystem> list = new List<ParticleSystem>();
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			CAABCLOGJAA(PEPILPLKKOG.get_Item(i), list, JFECKPKINIC);
			if (list.Count == 0)
			{
				continue;
			}
			HJEEODFMEAK hJEEODFMEAK = new HJEEODFMEAK();
			hJEEODFMEAK.HEFGKPDPKAM = i;
			for (int j = 0; j < list.Count; j++)
			{
				ParticleSystem particleSystem = list.get_Item(j);
				if (!(particleSystem == null))
				{
					BHEHEKNGGEC bHEHEKNGGEC = new BHEHEKNGGEC();
					bHEHEKNGGEC.FKCOPCFIADP = particleSystem;
					LLFEAGLEMCG lLFEAGLEMCG = new LLFEAGLEMCG();
					lLFEAGLEMCG.FKCOPCFIADP = particleSystem;
					lLFEAGLEMCG.DCNCKLOKFJM = bHEHEKNGGEC;
					hJEEODFMEAK.FCCLKAPJDNH.Add(lLFEAGLEMCG);
				}
			}
			if (hJEEODFMEAK.FCCLKAPJDNH.Count > 0)
			{
				FMKLIFIKEOO.Add(hJEEODFMEAK);
			}
		}
	}

	private static void GLLKPHNOPJL(List<WeatherFxItemSettings> MOPNHHKKIBF, List<WeatherFxItemSettings> LPEJGGHJLEP, float GIANBBJADPH, bool LGAOECCPLGO, bool PAKDFHDECHM, JOMBPPCPFCB MFEGNJHOFCM, HashSet<string> CHFAPNDPGIL)
	{
		string text = (PAKDFHDECHM ? "indoor|" : "outdoor|");
		bool[] array = FKGCHCIDOBF(MFEGNJHOFCM, LPEJGGHJLEP?.Count ?? 0);
		if (MOPNHHKKIBF != null)
		{
			for (int i = 0; i < MOPNHHKKIBF.Count; i++)
			{
				WeatherFxItemSettings oIAPNLFMIFI = MOPNHHKKIBF.get_Item(i);
				if (!IIGFOJHFINN(oIAPNLFMIFI))
				{
					continue;
				}
				string text2 = DJALFMFOMGG(oIAPNLFMIFI, i);
				int num = DLMEPOBBIOE(LPEJGGHJLEP, text2);
				if (num >= 0)
				{
					WeatherFxItemSettings oIAPNLFMIFI2 = LPEJGGHJLEP.get_Item(num);
					if (array != null)
					{
						array[num] = true;
					}
					float hKBKMKOIBMD = Mathf.Lerp(OIBHOKCECHI(oIAPNLFMIFI), OIBHOKCECHI(oIAPNLFMIFI2), GIANBBJADPH);
					COJJECFHKLM(oIAPNLFMIFI2, hKBKMKOIBMD, MFEGNJHOFCM, text + text2, CHFAPNDPGIL, PAKDFHDECHM);
				}
				else
				{
					COJJECFHKLM(oIAPNLFMIFI, OIBHOKCECHI(oIAPNLFMIFI) * (1f - GIANBBJADPH), MFEGNJHOFCM, text + text2, CHFAPNDPGIL, PAKDFHDECHM);
				}
			}
		}
		if (LPEJGGHJLEP == null)
		{
			return;
		}
		for (int j = 0; j < LPEJGGHJLEP.Count; j++)
		{
			if (array == null || !array[j])
			{
				WeatherFxItemSettings oIAPNLFMIFI3 = LPEJGGHJLEP.get_Item(j);
				if (IIGFOJHFINN(oIAPNLFMIFI3))
				{
					string text3 = DJALFMFOMGG(oIAPNLFMIFI3, j);
					COJJECFHKLM(oIAPNLFMIFI3, OIBHOKCECHI(oIAPNLFMIFI3) * (LGAOECCPLGO ? GIANBBJADPH : 1f), MFEGNJHOFCM, text + text3, CHFAPNDPGIL, PAKDFHDECHM);
				}
			}
		}
	}

	public static bool GEHENEMFAGA(out ShadowsMidtonesHighlights FGNHNAFKGHI)
	{
		return GEHENEMFAGA("_PostEffect", out FGNHNAFKGHI);
	}

	private static void OCJCKHHGLHN(List<EIGIMDENIDK> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		for (int i = 0; i < CMJFNLIMDJC.Count; i++)
		{
			EIGIMDENIDK eIGIMDENIDK = CMJFNLIMDJC.get_Item(i);
			if (eIGIMDENIDK != null && !(eIGIMDENIDK.FCDKIJEAMOF == null))
			{
				eIGIMDENIDK.FCDKIJEAMOF.mode = KCEKEKIHPFC(eIGIMDENIDK.GDOKHMHOCKH);
				eIGIMDENIDK.FCDKIJEAMOF.customBakedTexture = eIGIMDENIDK.LICOBFBFOHE;
				eIGIMDENIDK.FCDKIJEAMOF.importance = eIGIMDENIDK.KLBKILNJKDO;
				eIGIMDENIDK.FCDKIJEAMOF.intensity = eIGIMDENIDK.BHCGKACPHII;
			}
		}
	}

	private static SkySettings KJCEPMCIKGK(SkySettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<SkySettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	public static bool NGIKBAACIOE(SkySettings IEELGIJIDAL, string HMJBFGGCMLI)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!HJGFMDPGGBE(HMJBFGGCMLI, out var CKCGDOKAKCG) || CKCGDOKAKCG == null)
		{
			return false;
		}
		IEELGIJIDAL.fogAngleFade = CKCGDOKAKCG.FogAngleFade;
		IEELGIJIDAL.fogColor = CKCGDOKAKCG.FogColor;
		IEELGIJIDAL.tint = CKCGDOKAKCG._Tint;
		IEELGIJIDAL.exposure = CKCGDOKAKCG._Exposure;
		IEELGIJIDAL.saturation = CKCGDOKAKCG._Saturation;
		IEELGIJIDAL.contrast = CKCGDOKAKCG._Contrast;
		return true;
	}

	private static void PJPDFJDLOMO(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.CDCEMGKHFFA = GEHENEMFAGA(out var FGNHNAFKGHI) && FGNHNAFKGHI != null;
			if (MJCKAFAFJCH.CDCEMGKHFFA)
			{
				MJCKAFAFJCH.IJBNIHLKOLO = FGNHNAFKGHI.shadows.value;
				MJCKAFAFJCH.MKNIAPNBBDJ = FGNHNAFKGHI.midtones.value;
				MJCKAFAFJCH.EGAILNLNLMA = FGNHNAFKGHI.highlights.value;
			}
		}
	}

	public static bool ALEKMCIPGHB(WeatherFxSettings KDIONDFHKEA, List<SharedParticleLightDefinition> PEPILPLKKOG, out bool JKBBABAMILO)
	{
		bool NGGBEBDKGLE;
		return ALEKMCIPGHB(KDIONDFHKEA, PEPILPLKKOG, out JKBBABAMILO, out NGGBEBDKGLE);
	}

	private static void OJENJFKDKLI(LightingSettings FEJNILNCPEL, LightingSettings BHPNAHLMIHE, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (FEJNILNCPEL != null || BHPNAHLMIHE != null)
		{
			LightingSettings lightingSettings = FEJNILNCPEL ?? BHPNAHLMIHE;
			if (BHPNAHLMIHE == null || FEJNILNCPEL == null)
			{
				PHHCMOMPDIF(MFEGNJHOFCM.NAKDAADJGKN, lightingSettings.directionalLightOverrides);
				OGIPFOOLCAL(MFEGNJHOFCM.ODPGAGDPOBB, lightingSettings.spotLightOverrides, LightType.Spot);
				OGIPFOOLCAL(MFEGNJHOFCM.COMMLEOLPFF, lightingSettings.pointLightOverrides, LightType.Point);
				RenderSettings.ambientLight = lightingSettings.ambientColor;
				MILBIPCJDDO(lightingSettings.reflectionProbeOverrides, null, 0f, MFEGNJHOFCM.GMCCEHLPGAF);
			}
			else
			{
				ADOEKBCDBGL(MFEGNJHOFCM.NAKDAADJGKN, FEJNILNCPEL.directionalLightOverrides, BHPNAHLMIHE.directionalLightOverrides, GIANBBJADPH);
				AKGIALAJBCL(MFEGNJHOFCM.ODPGAGDPOBB, FEJNILNCPEL.spotLightOverrides, BHPNAHLMIHE.spotLightOverrides, GIANBBJADPH, LightType.Spot);
				AKGIALAJBCL(MFEGNJHOFCM.COMMLEOLPFF, FEJNILNCPEL.pointLightOverrides, BHPNAHLMIHE.pointLightOverrides, GIANBBJADPH, LightType.Point);
				RenderSettings.ambientLight = Color.Lerp(FEJNILNCPEL.ambientColor, BHPNAHLMIHE.ambientColor, GIANBBJADPH);
				MILBIPCJDDO(FEJNILNCPEL.reflectionProbeOverrides, BHPNAHLMIHE.reflectionProbeOverrides, GIANBBJADPH, MFEGNJHOFCM.GMCCEHLPGAF);
			}
		}
	}

	private static void HDJKBDONBDN(ParticleSystem FKCOPCFIADP, BHEHEKNGGEC DCNCKLOKFJM, ParticleSystem.MinMaxGradient KMFHEMPJBDE, Color EKKOBPLMKGN)
	{
		if (FKCOPCFIADP == null || DCNCKLOKFJM == null)
		{
			return;
		}
		Color color = OBDDOBAJDDM(KMFHEMPJBDE);
		if (!IDMBNCNNMPC((DCNCKLOKFJM.NNIPHNCPNBD && !IDMBNCNNMPC(DCNCKLOKFJM.LDIMLAHNAJL, color)) ? DCNCKLOKFJM.LDIMLAHNAJL : color, EKKOBPLMKGN))
		{
			return;
		}
		int maxParticles = FKCOPCFIADP.main.maxParticles;
		if (maxParticles <= 0)
		{
			return;
		}
		if (DCNCKLOKFJM.JHCBBHFNIHJ == null || DCNCKLOKFJM.JHCBBHFNIHJ.Length < maxParticles)
		{
			DCNCKLOKFJM.JHCBBHFNIHJ = new ParticleSystem.Particle[maxParticles];
		}
		int particles = FKCOPCFIADP.GetParticles(DCNCKLOKFJM.JHCBBHFNIHJ);
		bool flag = false;
		for (int i = 0; i < particles; i++)
		{
			if (DCNCKLOKFJM.JHCBBHFNIHJ[i].remainingLifetime > 0.35f)
			{
				DCNCKLOKFJM.JHCBBHFNIHJ[i].remainingLifetime = 0.35f;
				flag = true;
			}
		}
		if (flag)
		{
			FKCOPCFIADP.SetParticles(DCNCKLOKFJM.JHCBBHFNIHJ, particles);
		}
	}

	private static void CHDHEEKHGIF(JOMBPPCPFCB MFEGNJHOFCM)
	{
		for (int i = 0; i < MFEGNJHOFCM.FLAHNAIENDL.Count; i++)
		{
			LODOPNNIDJC lODOPNNIDJC = MFEGNJHOFCM.FLAHNAIENDL.get_Item(i);
			if (lODOPNNIDJC != null && lODOPNNIDJC.JLGHAFBMMJN != null)
			{
				LKPBHNPNAEP(lODOPNNIDJC, MFEGNJHOFCM);
			}
		}
	}

	public static bool CBDPOPLNOKI(ExponentialHeightFogSettings IEELGIJIDAL, string ENHCJFBDMPC)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!OHAOIDIOGKK(ENHCJFBDMPC, out var PJCMJIICHCK) || PJCMJIICHCK == null)
		{
			return false;
		}
		IEELGIJIDAL.linearFogColor = PJCMJIICHCK.LinearFogColor.value;
		IEELGIJIDAL.linearFogStart = PJCMJIICHCK.LinearFogStart.value;
		IEELGIJIDAL.linearFogEnd = PJCMJIICHCK.LinearFogEnd.value;
		IEELGIJIDAL.fogDensity = PJCMJIICHCK.FogDensity.value;
		IEELGIJIDAL.fogHeight = PJCMJIICHCK.FogHeight.value;
		IEELGIJIDAL.fogInScatteringColor = PJCMJIICHCK.FogInScatteringColor.value;
		IEELGIJIDAL.fogStartDistance = PJCMJIICHCK.FogStartDistance.value;
		return true;
	}

	private static Transform JALNPKHANPC(DNKEGLJECOH CBDENCBHFFL)
	{
		return CBDENCBHFFL switch
		{
			DNKEGLJECOH.Camera => OBHEKEKEIIM(BIIPIHKNLKJ()), 
			DNKEGLJECOH.PlayerRoot => PDIBHDGFJGP(), 
			_ => null, 
		};
	}

	private static TimeWeatherSetting BIMIGMCACBA(TimeWeatherSetting IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<TimeWeatherSetting>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static void CAABCLOGJAA(SharedParticleLightDefinition LPKBAELNKLH, List<ParticleSystem> JNPKKNPHAOK, CCJNJEPHCGK JFECKPKINIC = null)
	{
		JNPKKNPHAOK.Clear();
		if (LPKBAELNKLH != null && !string.IsNullOrEmpty(LPKBAELNKLH.particleHierarchyPath))
		{
			GameObject PJIBLJBPEAO;
			if (JFECKPKINIC != null)
			{
				PJIBLJBPEAO = JFECKPKINIC.JICBBPKPFFC(LPKBAELNKLH.particleHierarchyPath);
			}
			else
			{
				JOOOGECBJCH(LPKBAELNKLH.particleHierarchyPath, out PJIBLJBPEAO);
			}
			if (!(PJIBLJBPEAO == null))
			{
				PJIBLJBPEAO.GetComponentsInChildren(includeInactive: true, JNPKKNPHAOK);
			}
		}
	}

	private static Transform JMEDDOLILIL(string BKMKLPILHGN)
	{
		if (string.IsNullOrEmpty(BKMKLPILHGN))
		{
			return null;
		}
		GameObject gameObject = GameObject.Find(BKMKLPILHGN);
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.transform;
	}

	private static void OBGDKFJABAK(ColorLookup FMCPEALPHOO)
	{
		if (!(FMCPEALPHOO == null))
		{
			FMCPEALPHOO.texture.overrideState = true;
			FMCPEALPHOO.contribution.overrideState = true;
		}
	}

	public static void IDNILJNLFLG(TimeWeatherSetting HKEECEAMPNH, JOMBPPCPFCB MFEGNJHOFCM, bool DPLGBEHPCFD)
	{
		if (HKEECEAMPNH != null && MFEGNJHOFCM != null && HJGLHIIHBEP(MFEGNJHOFCM, HKEECEAMPNH, null))
		{
			OJENJFKDKLI(HKEECEAMPNH.lighting, null, 0f, MFEGNJHOFCM);
			OEIGOAHBKMI(HKEECEAMPNH.sky, null, 0f, MFEGNJHOFCM.CKCGDOKAKCG);
			NLOMMGJJMNO(HKEECEAMPNH.postEffect, null, 0f, MFEGNJHOFCM);
			GBHHDONMJFH(HKEECEAMPNH.material, null, 0f, MFEGNJHOFCM);
			KBAGBODDPFD(HKEECEAMPNH.grass, null, 0f, MFEGNJHOFCM.JPPMCPNNHDG);
			PFMNELLCLPM(HKEECEAMPNH.fogVisual, null, 0f);
			OBNKFKBMFEA(HKEECEAMPNH.weatherFx, null, 0f, MFEGNJHOFCM);
			FGFAMBECKLC(HKEECEAMPNH.weatherFx, null, 0f, MFEGNJHOFCM);
			if (DPLGBEHPCFD)
			{
				DynamicGI.UpdateEnvironment();
			}
		}
	}

	private static void PEINHLNIEAP(CloudShadowSettings JLGHAFBMMJN, CloudShadow NBPAKIIFFMI)
	{
		if (JLGHAFBMMJN != null && !(NBPAKIIFFMI == null))
		{
			DDLCIJPDOED(NBPAKIIFFMI);
			NBPAKIIFFMI.cloudColor.value = JLGHAFBMMJN.cloudColor;
			NBPAKIIFFMI.active = JLGHAFBMMJN.cloudColor.a > 0f;
		}
	}

	private static VolumeParameter[] MEAIOABCMLC(VolumeComponent AAKDAINNPBB)
	{
		if (AAKDAINNPBB is Vignette vignette)
		{
			return new VolumeParameter[3] { vignette.color, vignette.intensity, vignette.smoothness };
		}
		if (AAKDAINNPBB is ColorLookup colorLookup)
		{
			return new VolumeParameter[2] { colorLookup.texture, colorLookup.contribution };
		}
		if (AAKDAINNPBB is ColorAdjustments colorAdjustments)
		{
			return new VolumeParameter[2] { colorAdjustments.contrast, colorAdjustments.saturation };
		}
		if (AAKDAINNPBB is ShadowsMidtonesHighlights shadowsMidtonesHighlights)
		{
			return new VolumeParameter[3] { shadowsMidtonesHighlights.shadows, shadowsMidtonesHighlights.midtones, shadowsMidtonesHighlights.highlights };
		}
		if (AAKDAINNPBB is ExponentialHeightFog exponentialHeightFog)
		{
			return new VolumeParameter[9] { exponentialHeightFog.LinearFogEnabled, exponentialHeightFog.LinearFogColor, exponentialHeightFog.LinearFogStart, exponentialHeightFog.LinearFogEnd, exponentialHeightFog.ExponentialHeightFogEnabled, exponentialHeightFog.FogDensity, exponentialHeightFog.FogHeight, exponentialHeightFog.FogInScatteringColor, exponentialHeightFog.FogStartDistance };
		}
		if (AAKDAINNPBB is CloudShadow cloudShadow)
		{
			return new VolumeParameter[1] { cloudShadow.cloudColor };
		}
		throw new ArgumentException("Unsupported weather volume: " + AAKDAINNPBB.GetType().Name);
	}

	public static void LNBPDNIBHNL(WeatherFxSettings JLGHAFBMMJN, List<SharedParticleLightDefinition> PEPILPLKKOG)
	{
		DMBEPLAIMDO(PEPILPLKKOG, LCIFMLIEJLN);
		NOJONACKCIF(JLGHAFBMMJN, null, 0f, LCIFMLIEJLN);
	}

	public static void PCDGFJOGCEO(SkySettings HCNLPFJCDPH, GFForSkyboxPanoramic CKCGDOKAKCG)
	{
		if (HCNLPFJCDPH != null && !(CKCGDOKAKCG == null))
		{
			CKCGDOKAKCG.FogAngleFade = new Vector2(Mathf.Clamp(HCNLPFJCDPH.fogAngleFade.x, -1f, 1f), Mathf.Clamp(HCNLPFJCDPH.fogAngleFade.y, -1f, 1f));
			CKCGDOKAKCG.FogColor = HCNLPFJCDPH.fogColor;
			CKCGDOKAKCG._Tint = HCNLPFJCDPH.tint;
			CKCGDOKAKCG._Exposure = Mathf.Clamp(HCNLPFJCDPH.exposure, 0f, 8f);
			CKCGDOKAKCG._Saturation = Mathf.Clamp(HCNLPFJCDPH.saturation, -1f, 1f);
			CKCGDOKAKCG._Contrast = Mathf.Clamp(HCNLPFJCDPH.contrast, -1f, 1f);
			CKCGDOKAKCG.MNEKCHKEIJP();
		}
	}

	public static bool BMIBHCJAPMG(out ColorLookup FMCPEALPHOO)
	{
		return BMIBHCJAPMG("_PostEffect", out FMCPEALPHOO);
	}

	private static void IBBKCKIJPOF(JOMBPPCPFCB MFEGNJHOFCM, VolumeComponent IEELGIJIDAL)
	{
		LLCMDCEKDPB CS_0024_003C_003E8__locals20 = new LLCMDCEKDPB();
		CS_0024_003C_003E8__locals20.target = IEELGIJIDAL;
		if (!PAPGCLMIOLC(MFEGNJHOFCM, CS_0024_003C_003E8__locals20.target))
		{
			return;
		}
		CS_0024_003C_003E8__locals20.backup = UnityEngine.Object.Instantiate(CS_0024_003C_003E8__locals20.target);
		CS_0024_003C_003E8__locals20.backup.hideFlags = HideFlags.HideAndDontSave;
		CS_0024_003C_003E8__locals20.parameters = MEAIOABCMLC(CS_0024_003C_003E8__locals20.target);
		CS_0024_003C_003E8__locals20.savedParameters = MEAIOABCMLC(CS_0024_003C_003E8__locals20.backup);
		LIBBODPANCD(MFEGNJHOFCM, CS_0024_003C_003E8__locals20.target, () =>
		{
			if (CS_0024_003C_003E8__locals20.target != null)
			{
				CS_0024_003C_003E8__locals20.target.active = CS_0024_003C_003E8__locals20.backup.active;
				for (int i = 0; i < CS_0024_003C_003E8__locals20.parameters.Length; i++)
				{
					CS_0024_003C_003E8__locals20.parameters[i].SetValue(CS_0024_003C_003E8__locals20.savedParameters[i]);
					CS_0024_003C_003E8__locals20.parameters[i].overrideState = CS_0024_003C_003E8__locals20.savedParameters[i].overrideState;
				}
			}
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals20.backup);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(CS_0024_003C_003E8__locals20.backup);
			}
		});
	}

	private static void LMNHBOILODP(List<ReflectionProbe> PFILAKADPBF, List<EIGIMDENIDK> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		CMJFNLIMDJC.Clear();
		if (PFILAKADPBF == null)
		{
			return;
		}
		for (int i = 0; i < PFILAKADPBF.Count; i++)
		{
			ReflectionProbe reflectionProbe = PFILAKADPBF.get_Item(i);
			if (!(reflectionProbe == null))
			{
				EIGIMDENIDK eIGIMDENIDK = new EIGIMDENIDK();
				eIGIMDENIDK.FCDKIJEAMOF = reflectionProbe;
				eIGIMDENIDK.GDOKHMHOCKH = (int)reflectionProbe.mode;
				eIGIMDENIDK.LICOBFBFOHE = reflectionProbe.customBakedTexture as Cubemap;
				eIGIMDENIDK.KLBKILNJKDO = reflectionProbe.importance;
				eIGIMDENIDK.BHCGKACPHII = reflectionProbe.intensity;
				CMJFNLIMDJC.Add(eIGIMDENIDK);
			}
		}
	}

	private static Color OBDDOBAJDDM(ParticleSystem.MinMaxGradient OCCJMNNAOPJ)
	{
		if (OCCJMNNAOPJ.mode != ParticleSystemGradientMode.Color)
		{
			return OCCJMNNAOPJ.colorMax;
		}
		return OCCJMNNAOPJ.color;
	}

	private static void PGJEJBCHPDO(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.IEJONOLIPEH && OJADHIEOLBN(out var PHECHJACMGP) && !(PHECHJACMGP == null))
		{
			PHECHJACMGP.slopeLimit = MJCKAFAFJCH.AHPADMJLHOC;
		}
	}

	private static void NOJONACKCIF(WeatherFxSettings FEJNILNCPEL, WeatherFxSettings BHPNAHLMIHE, float GIANBBJADPH, List<HJEEODFMEAK> FDHAKJMAHMA)
	{
		if (FDHAKJMAHMA == null || FDHAKJMAHMA.Count == 0 || (FEJNILNCPEL == null && BHPNAHLMIHE == null))
		{
			return;
		}
		GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
		List<WeatherFxParticleLightOverride> jPFCMHEDDEJ = FEJNILNCPEL?.particleLightOverrides;
		List<WeatherFxParticleLightOverride> jPFCMHEDDEJ2 = BHPNAHLMIHE?.particleLightOverrides;
		for (int i = 0; i < FDHAKJMAHMA.Count; i++)
		{
			HJEEODFMEAK hJEEODFMEAK = FDHAKJMAHMA.get_Item(i);
			if (hJEEODFMEAK == null || hJEEODFMEAK.FCCLKAPJDNH.Count == 0)
			{
				continue;
			}
			WeatherFxParticleLightOverride weatherFxParticleLightOverride = GNONOLAGKBD(jPFCMHEDDEJ, hJEEODFMEAK.HEFGKPDPKAM);
			WeatherFxParticleLightOverride weatherFxParticleLightOverride2 = GNONOLAGKBD(jPFCMHEDDEJ2, hJEEODFMEAK.HEFGKPDPKAM);
			WeatherFxParticleLightOverride weatherFxParticleLightOverride3 = weatherFxParticleLightOverride ?? weatherFxParticleLightOverride2;
			if (weatherFxParticleLightOverride3 == null)
			{
				continue;
			}
			Color color = weatherFxParticleLightOverride3.startColor;
			if (weatherFxParticleLightOverride != null && weatherFxParticleLightOverride2 != null)
			{
				color = Color.Lerp(weatherFxParticleLightOverride.startColor, weatherFxParticleLightOverride2.startColor, GIANBBJADPH);
			}
			for (int j = 0; j < hJEEODFMEAK.FCCLKAPJDNH.Count; j++)
			{
				LLFEAGLEMCG lLFEAGLEMCG = hJEEODFMEAK.FCCLKAPJDNH.get_Item(j);
				ParticleSystem particleSystem = lLFEAGLEMCG?.FKCOPCFIADP;
				if (!(particleSystem == null))
				{
					ParticleSystem.MainModule main = particleSystem.main;
					BHEHEKNGGEC dCNCKLOKFJM = lLFEAGLEMCG.DCNCKLOKFJM;
					HDJKBDONBDN(particleSystem, dCNCKLOKFJM, main.startColor, color);
					main.startColor = color;
					if (dCNCKLOKFJM != null)
					{
						dCNCKLOKFJM.LDIMLAHNAJL = color;
						dCNCKLOKFJM.NNIPHNCPNBD = true;
					}
				}
			}
		}
	}

	private static ColorLookupSettings NGJLKMCDFJP(ColorLookupSettings ACCGGGPIHAM, ColorLookupSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		ColorLookupSettings colorLookupSettings = new ColorLookupSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return colorLookupSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return BMHNADKCKKO(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return BMHNADKCKKO(ACCGGGPIHAM);
		}
		colorLookupSettings.texture = ((GIANBBJADPH < 0.5f) ? ACCGGGPIHAM.texture : FMDHHEJLPML.texture);
		colorLookupSettings.contribution = Mathf.Lerp(ACCGGGPIHAM.contribution, FMDHHEJLPML.contribution, GIANBBJADPH);
		return colorLookupSettings;
	}

	private static void KNHPBKANMOE(ColorAdjustmentsSettings JLGHAFBMMJN, ColorAdjustments FIKPLDOHGLF)
	{
		if (JLGHAFBMMJN != null && !(FIKPLDOHGLF == null))
		{
			FBFKNHKKMHE(FIKPLDOHGLF);
			FIKPLDOHGLF.contrast.value = Mathf.Clamp(JLGHAFBMMJN.contrast, -100f, 100f);
			FIKPLDOHGLF.saturation.value = Mathf.Clamp(JLGHAFBMMJN.saturation, -100f, 100f);
			FIKPLDOHGLF.active = FIKPLDOHGLF.contrast.value != 0f || FIKPLDOHGLF.saturation.value != 0f;
		}
	}

	private static ReflectionProbeMode KCEKEKIHPFC(int GDOKHMHOCKH)
	{
		if (GDOKHMHOCKH != 0 && GDOKHMHOCKH != 2 && GDOKHMHOCKH != 1)
		{
			return ReflectionProbeMode.Baked;
		}
		return (ReflectionProbeMode)GDOKHMHOCKH;
	}

	private static void IPJJMBLFNEF(LODOPNNIDJC LIIAEDJDEMG, float HKBKMKOIBMD, WeatherFxItemSettings OIAPNLFMIFI)
	{
		if (LIIAEDJDEMG != null && !(LIIAEDJDEMG.BJNGHCLFJAL == null))
		{
			HKBKMKOIBMD = Mathf.Clamp01(HKBKMKOIBMD);
			bool active = HKBKMKOIBMD > 0.001f || (OIAPNLFMIFI.controlMode == ODLALBFEFEO.Animator && LIIAEDJDEMG.KOAMJLKEAPE > 0.001f);
			LIIAEDJDEMG.BJNGHCLFJAL.SetActive(active);
			EJKMLPOKEBO(LIIAEDJDEMG, HKBKMKOIBMD);
			if (OIAPNLFMIFI.controlMode == ODLALBFEFEO.Animator)
			{
				PPAMFHLFCBK(LIIAEDJDEMG, HKBKMKOIBMD, OIAPNLFMIFI);
			}
			else
			{
				KAMCDMGMHAN(LIIAEDJDEMG, HKBKMKOIBMD);
			}
			LIIAEDJDEMG.KOAMJLKEAPE = HKBKMKOIBMD;
		}
	}

	private static LightingSettings IBBDGIOMFIN(LightingSettings ACCGGGPIHAM, LightingSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		LightingSettings lightingSettings = new LightingSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return lightingSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return FPIFCJFGLBN(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return FPIFCJFGLBN(ACCGGGPIHAM);
		}
		lightingSettings.ambientColor = Color.Lerp(ACCGGGPIHAM.ambientColor, FMDHHEJLPML.ambientColor, GIANBBJADPH);
		lightingSettings.spotLightOverrides = MGIHKOIFDMF(ACCGGGPIHAM.spotLightOverrides, FMDHHEJLPML.spotLightOverrides, GIANBBJADPH);
		lightingSettings.pointLightOverrides = MGIHKOIFDMF(ACCGGGPIHAM.pointLightOverrides, FMDHHEJLPML.pointLightOverrides, GIANBBJADPH);
		lightingSettings.directionalLightOverrides = EDEONGOGPKE(ACCGGGPIHAM.directionalLightOverrides, FMDHHEJLPML.directionalLightOverrides, GIANBBJADPH);
		lightingSettings.reflectionProbeOverrides = KHGJAPECHMC(ACCGGGPIHAM.reflectionProbeOverrides, FMDHHEJLPML.reflectionProbeOverrides, GIANBBJADPH);
		return lightingSettings;
	}

	private static void PCONGACDODE(List<SharedAuxiliaryLightDefinition> PEPILPLKKOG, List<AuxiliaryLightOverride> JLGHAFBMMJN, LightType ANOJLEPEKGL)
	{
		if (PEPILPLKKOG == null)
		{
			return;
		}
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			SharedAuxiliaryLightDefinition sharedAuxiliaryLightDefinition = PEPILPLKKOG.get_Item(i);
			if (sharedAuxiliaryLightDefinition == null || string.IsNullOrEmpty(sharedAuxiliaryLightDefinition.lightHierarchyPath))
			{
				continue;
			}
			Light light = IDIOBLICJAF(sharedAuxiliaryLightDefinition.lightHierarchyPath);
			if (!(light == null))
			{
				light.type = ANOJLEPEKGL;
				AuxiliaryLightOverride auxiliaryLightOverride = ((JLGHAFBMMJN != null && i < JLGHAFBMMJN.Count) ? JLGHAFBMMJN.get_Item(i) : null);
				if (auxiliaryLightOverride != null)
				{
					light.color = auxiliaryLightOverride.color;
					light.intensity = auxiliaryLightOverride.intensity;
				}
			}
		}
	}

	public static bool ALEKMCIPGHB(WeatherFxSettings KDIONDFHKEA, List<SharedParticleLightDefinition> PEPILPLKKOG, out bool JKBBABAMILO, out bool NGGBEBDKGLE)
	{
		JKBBABAMILO = false;
		NGGBEBDKGLE = false;
		if (KDIONDFHKEA == null || PEPILPLKKOG == null || PEPILPLKKOG.Count == 0)
		{
			return false;
		}
		KDIONDFHKEA.IDAPAECMMPG(PEPILPLKKOG.Count);
		bool result = false;
		List<ParticleSystem> list = new List<ParticleSystem>();
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			CAABCLOGJAA(PEPILPLKKOG.get_Item(i), list);
			if (list.Count == 0)
			{
				continue;
			}
			ParticleSystem.MinMaxGradient startColor = list.get_Item(0).main.startColor;
			Color color = OBDDOBAJDDM(startColor);
			if (startColor.mode != ParticleSystemGradientMode.Color)
			{
				JKBBABAMILO = true;
			}
			for (int j = 1; j < list.Count; j++)
			{
				ParticleSystem.MinMaxGradient startColor2 = list.get_Item(j).main.startColor;
				if (startColor2.mode != ParticleSystemGradientMode.Color)
				{
					JKBBABAMILO = true;
				}
				if (IDMBNCNNMPC(color, OBDDOBAJDDM(startColor2)))
				{
					NGGBEBDKGLE = true;
				}
			}
			KDIONDFHKEA.particleLightOverrides.get_Item(i).startColor = color;
			result = true;
		}
		return result;
	}

	public static void PFMNELLCLPM(FogVisualSettings FEJNILNCPEL, FogVisualSettings BHPNAHLMIHE, float GIANBBJADPH)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Color eFIENNJDGKC;
		float pHHGNGBFMMD;
		if (FEJNILNCPEL != null && BHPNAHLMIHE != null)
		{
			float t = Mathf.Clamp01(GIANBBJADPH);
			eFIENNJDGKC = Color.Lerp(FEJNILNCPEL.fogColor, BHPNAHLMIHE.fogColor, t);
			pHHGNGBFMMD = Mathf.Lerp(FEJNILNCPEL.fogStrength, BHPNAHLMIHE.fogStrength, t);
		}
		else if (BHPNAHLMIHE != null)
		{
			eFIENNJDGKC = BHPNAHLMIHE.fogColor;
			pHHGNGBFMMD = BHPNAHLMIHE.fogStrength;
		}
		else
		{
			if (FEJNILNCPEL == null)
			{
				return;
			}
			eFIENNJDGKC = FEJNILNCPEL.fogColor;
			pHHGNGBFMMD = FEJNILNCPEL.fogStrength;
		}
		if (DarKovGameRoot.NCKFCHONFCG(out var HLIPHBIPNJE))
		{
			HLIPHBIPNJE.GAOMPBAFCDF(eFIENNJDGKC, pHHGNGBFMMD);
		}
	}

	public static bool KGBDFKGFGIG(out GLC_Controller OINGEAGOEFI)
	{
		OINGEAGOEFI = UnityEngine.Object.FindObjectOfType<GLC_Controller>();
		return OINGEAGOEFI != null;
	}

	private static void LAAEOENCGII(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.CDCEMGKHFFA && GEHENEMFAGA(out var FGNHNAFKGHI) && !(FGNHNAFKGHI == null))
		{
			FGNHNAFKGHI.shadows.value = MJCKAFAFJCH.IJBNIHLKOLO;
			FGNHNAFKGHI.midtones.value = MJCKAFAFJCH.MKNIAPNBBDJ;
			FGNHNAFKGHI.highlights.value = MJCKAFAFJCH.EGAILNLNLMA;
		}
	}

	private static Camera BIIPIHKNLKJ()
	{
		Camera main = Camera.main;
		if (main != null)
		{
			return main;
		}
		GameObject gameObject = GameObject.Find("_Camera/MainCamera");
		if (gameObject != null)
		{
			main = gameObject.GetComponent<Camera>();
			if (main != null)
			{
				return main;
			}
		}
		Camera[] array = UnityEngine.Object.FindObjectsOfType<Camera>();
		if (array == null || array.Length == 0)
		{
			return LDAJHMPOGOM();
		}
		foreach (Camera camera in array)
		{
			if (camera != null && camera.enabled && camera.gameObject.activeInHierarchy)
			{
				return camera;
			}
		}
		Camera camera2 = LDAJHMPOGOM();
		if (!(camera2 != null))
		{
			return array[0];
		}
		return camera2;
	}

	private static bool DLAOFHCIBFA(Material GBHHJDCNCLH, out int DJNFPLOFLIE, out BDIDGBGOPCH DLLAMGPHCEE)
	{
		DJNFPLOFLIE = 0;
		DLLAMGPHCEE = BDIDGBGOPCH.MainColorAlpha;
		if (GBHHJDCNCLH == null)
		{
			return false;
		}
		if (GBHHJDCNCLH.HasProperty(FCIGIBOJNAJ))
		{
			DJNFPLOFLIE = FCIGIBOJNAJ;
			DLLAMGPHCEE = BDIDGBGOPCH.AdditionalAlpha;
			return true;
		}
		if (GBHHJDCNCLH.HasProperty(JKMDFILECDL))
		{
			DJNFPLOFLIE = JKMDFILECDL;
			return true;
		}
		return false;
	}

	private static WeatherMaterialSettings MEKHOPJOCKK(WeatherMaterialSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<WeatherMaterialSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	public static bool NHPFNOJGHDE(GrassSettings IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!KHNNGABILCP(out var _, out var DMLAAAJAFLL) || DMLAAAJAFLL == null)
		{
			return false;
		}
		IEELGIJIDAL.BakedLightStrength = DMLAAAJAFLL.BakedLightStrength;
		IEELGIJIDAL.BakedLightSaturation = DMLAAAJAFLL.BakedLightSaturation;
		IEELGIJIDAL.ShadowBoost = DMLAAAJAFLL.ShadowBoost;
		IEELGIJIDAL.ShadowBoostColorInfluence = DMLAAAJAFLL.ShadowBoostColorInfluence;
		IEELGIJIDAL.LowFreqAlbedoBlend = DMLAAAJAFLL.LowFreqAlbedoBlend;
		IEELGIJIDAL.ContactAOStrength = DMLAAAJAFLL.ContactAOStrength;
		return true;
	}

	private static void AEHBBNPMCKM(ShadowsMidtonesHighlightsSettings JLGHAFBMMJN, ShadowsMidtonesHighlights EBABEJOFHHJ)
	{
		if (JLGHAFBMMJN != null && !(EBABEJOFHHJ == null))
		{
			LFDHHLDGMJM(EBABEJOFHHJ, JLGHAFBMMJN.shadowsOverride, JLGHAFBMMJN.midtonesOverride, JLGHAFBMMJN.highlightsOverride);
			EBABEJOFHHJ.shadows.value = JLGHAFBMMJN.shadows;
			EBABEJOFHHJ.midtones.value = JLGHAFBMMJN.midtones;
			EBABEJOFHHJ.highlights.value = JLGHAFBMMJN.highlights;
		}
	}

	private static void EJKMLPOKEBO(LODOPNNIDJC LIIAEDJDEMG, float HKBKMKOIBMD)
	{
		if (LIIAEDJDEMG.JHCBBHFNIHJ == null)
		{
			return;
		}
		bool flag = HKBKMKOIBMD > 0.001f;
		for (int i = 0; i < LIIAEDJDEMG.JHCBBHFNIHJ.Length; i++)
		{
			ParticleSystem particleSystem = LIIAEDJDEMG.JHCBBHFNIHJ[i];
			if (particleSystem == null)
			{
				continue;
			}
			ParticleSystem.EmissionModule emission = particleSystem.emission;
			emission.rateOverTimeMultiplier = LIIAEDJDEMG.LFDKOHEHMCC[i] * HKBKMKOIBMD;
			emission.rateOverDistanceMultiplier = LIIAEDJDEMG.LIHOICKMGFI[i] * HKBKMKOIBMD;
			if (flag)
			{
				if (!particleSystem.isPlaying)
				{
					particleSystem.Play(withChildren: true);
				}
			}
			else if (particleSystem.isPlaying)
			{
				particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
			}
		}
	}

	private static void BOPKFCDBBPI(LODOPNNIDJC LIIAEDJDEMG, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (LIIAEDJDEMG == null || LIIAEDJDEMG.BJNGHCLFJAL == null)
		{
			return;
		}
		Renderer[] componentsInChildren = LIIAEDJDEMG.BJNGHCLFJAL.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer == null)
			{
				continue;
			}
			Transform transform = LJJFDLLEBGF(LIIAEDJDEMG, renderer.transform, out var JKJFNILNEFH, out var NPMNJDMJBIO);
			Renderer renderer2 = ((transform != null) ? (transform.GetComponent(renderer.GetType()) as Renderer) : null);
			Material[] array = ((renderer2 != null) ? renderer2.sharedMaterials : null);
			Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials.Length == 0)
			{
				GAMAJMGLPEA(LIIAEDJDEMG, MFEGNJHOFCM, JKJFNILNEFH, NPMNJDMJBIO, null, "<无材质>", -1);
				continue;
			}
			List<int> list = new List<int>();
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (DLAOFHCIBFA(material, out var _, out var _))
				{
					list.Add(j);
					continue;
				}
				Material kOPOILMECKG = ((array != null && j < array.Length) ? array[j] : material);
				GAMAJMGLPEA(LIIAEDJDEMG, MFEGNJHOFCM, JKJFNILNEFH, NPMNJDMJBIO, kOPOILMECKG, (material != null) ? material.name : "<空材质>", j);
			}
			if (list.Count == 0)
			{
				continue;
			}
			bool flag = !Application.isPlaying;
			Material[] array2 = (flag ? ((Material[])sharedMaterials.Clone()) : renderer.materials);
			for (int k = 0; k < list.Count; k++)
			{
				int num = list.get_Item(k);
				Material material2 = array2[num];
				if (DLAOFHCIBFA(material2, out var DJNFPLOFLIE2, out var DLLAMGPHCEE2))
				{
					Material material3 = material2;
					if (flag)
					{
						material3 = new Material(material2);
						material3.name = material2.name + " (Weather Fx Preview)";
						material3.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
						array2[num] = material3;
					}
					JKFIHFLFBAK jKFIHFLFBAK = new JKFIHFLFBAK();
					jKFIHFLFBAK.PIKMELFJMGI = renderer;
					jKFIHFLFBAK.NIBGJDPOPJH = num;
					jKFIHFLFBAK.MKOPELCCFLB = sharedMaterials[num];
					jKFIHFLFBAK.GBHHJDCNCLH = material3;
					jKFIHFLFBAK.DJNFPLOFLIE = DJNFPLOFLIE2;
					jKFIHFLFBAK.DLLAMGPHCEE = DLLAMGPHCEE2;
					if (DLLAMGPHCEE2 == BDIDGBGOPCH.MainColorAlpha)
					{
						jKFIHFLFBAK.GKGDOENGCCD = material3.GetColor(DJNFPLOFLIE2);
					}
					else
					{
						jKFIHFLFBAK.BJAANNLJNDF = material3.GetFloat(DJNFPLOFLIE2);
					}
					jKFIHFLFBAK.JPIAGBNMBOK = flag;
					LIIAEDJDEMG.BDICEIBBLNJ.Add(jKFIHFLFBAK);
				}
			}
			if (flag)
			{
				renderer.sharedMaterials = array2;
			}
		}
		for (int l = 0; l < LIIAEDJDEMG.JHCBBHFNIHJ.Length; l++)
		{
			ParticleSystem particleSystem = LIIAEDJDEMG.JHCBBHFNIHJ[l];
			if (particleSystem.GetComponent<ParticleSystemRenderer>() == null)
			{
				LJJFDLLEBGF(LIIAEDJDEMG, particleSystem.transform, out var JKJFNILNEFH2, out var NPMNJDMJBIO2);
				GAMAJMGLPEA(LIIAEDJDEMG, MFEGNJHOFCM, JKJFNILNEFH2, NPMNJDMJBIO2, null, "<无材质>", -1);
			}
		}
	}

	public static bool KFELMILOILN(ColorAdjustmentsSettings IEELGIJIDAL, string ENHCJFBDMPC)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!GMOBDHNFPJG(ENHCJFBDMPC, out var FIKPLDOHGLF) || FIKPLDOHGLF == null)
		{
			return false;
		}
		IEELGIJIDAL.contrast = FIKPLDOHGLF.contrast.value;
		IEELGIJIDAL.saturation = FIKPLDOHGLF.saturation.value;
		return true;
	}

	private static List<WeatherFxParticleLightOverride> BBPOLJMKJGE(List<WeatherFxParticleLightOverride> ACCGGGPIHAM, List<WeatherFxParticleLightOverride> FMDHHEJLPML, float GIANBBJADPH)
	{
		int num = Mathf.Max(ACCGGGPIHAM?.Count ?? 0, FMDHHEJLPML?.Count ?? 0);
		List<WeatherFxParticleLightOverride> list = new List<WeatherFxParticleLightOverride>(num);
		for (int i = 0; i < num; i++)
		{
			WeatherFxParticleLightOverride weatherFxParticleLightOverride = GNONOLAGKBD(ACCGGGPIHAM, i);
			WeatherFxParticleLightOverride weatherFxParticleLightOverride2 = GNONOLAGKBD(FMDHHEJLPML, i);
			WeatherFxParticleLightOverride weatherFxParticleLightOverride3 = new WeatherFxParticleLightOverride();
			if (weatherFxParticleLightOverride != null && weatherFxParticleLightOverride2 != null)
			{
				weatherFxParticleLightOverride3.startColor = Color.Lerp(weatherFxParticleLightOverride.startColor, weatherFxParticleLightOverride2.startColor, GIANBBJADPH);
			}
			else
			{
				weatherFxParticleLightOverride3.startColor = (weatherFxParticleLightOverride ?? weatherFxParticleLightOverride2)?.startColor ?? Color.white;
			}
			list.Add(weatherFxParticleLightOverride3);
		}
		return list;
	}

	private static GHPPOHJDNIK DLFEPKKCFBL(List<GHPPOHJDNIK> FCCLKAPJDNH, Renderer PIKMELFJMGI, int LIIAEDJDEMG)
	{
		if (FCCLKAPJDNH == null)
		{
			return null;
		}
		for (int i = 0; i < FCCLKAPJDNH.Count; i++)
		{
			GHPPOHJDNIK gHPPOHJDNIK = FCCLKAPJDNH.get_Item(i);
			if (gHPPOHJDNIK != null && gHPPOHJDNIK.PIKMELFJMGI == PIKMELFJMGI && gHPPOHJDNIK.NIBGJDPOPJH == LIIAEDJDEMG)
			{
				return gHPPOHJDNIK;
			}
		}
		return null;
	}

	private static void KOOKEAMOBGI(MADJJJILHDA MJCKAFAFJCH, string HMJBFGGCMLI)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.DCMPOJLIFNA = CKPCJDKPNKA(HMJBFGGCMLI, out var PEHPFJJBHIH) && PEHPFJJBHIH != null;
			if (MJCKAFAFJCH.DCMPOJLIFNA)
			{
				MJCKAFAFJCH.PEHPFJJBHIH = PEHPFJJBHIH;
				MJCKAFAFJCH.ANLAMJLHMDL = PEHPFJJBHIH.weatherType;
			}
		}
	}

	private static PostEffectSettings CAFOFECNCEG(PostEffectSettings ACCGGGPIHAM, PostEffectSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		PostEffectSettings postEffectSettings = new PostEffectSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return postEffectSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return EHPBNKAJCBI(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return EHPBNKAJCBI(ACCGGGPIHAM);
		}
		postEffectSettings.vignette = CLECBLCBJHM(ACCGGGPIHAM.vignette, FMDHHEJLPML.vignette, GIANBBJADPH);
		postEffectSettings.colorLookup = NGJLKMCDFJP(ACCGGGPIHAM.colorLookup, FMDHHEJLPML.colorLookup, GIANBBJADPH);
		postEffectSettings.colorAdjustments = DOPCIMFNEKA(ACCGGGPIHAM.colorAdjustments, FMDHHEJLPML.colorAdjustments, GIANBBJADPH);
		postEffectSettings.shadowsMidtonesHighlights = EKMHEMEJGHN(ACCGGGPIHAM.shadowsMidtonesHighlights, FMDHHEJLPML.shadowsMidtonesHighlights, GIANBBJADPH);
		postEffectSettings.exponentialHeightFog = LHFIHLFJKBA(ACCGGGPIHAM.exponentialHeightFog, FMDHHEJLPML.exponentialHeightFog, GIANBBJADPH);
		postEffectSettings.cloudShadow = MEAKDHEJDHL(ACCGGGPIHAM.cloudShadow, FMDHHEJLPML.cloudShadow, GIANBBJADPH);
		postEffectSettings.gameScene = MLIFENEPBPC(ACCGGGPIHAM.gameScene, FMDHHEJLPML.gameScene, GIANBBJADPH);
		postEffectSettings.weatherManager = MEIHMMEOGLM(ACCGGGPIHAM.weatherManager, FMDHHEJLPML.weatherManager, GIANBBJADPH);
		return postEffectSettings;
	}

	private static List<DirectionalLightOverride> EDEONGOGPKE(List<DirectionalLightOverride> ACCGGGPIHAM, List<DirectionalLightOverride> FMDHHEJLPML, float GIANBBJADPH)
	{
		int num = Mathf.Max(ACCGGGPIHAM?.Count ?? 0, FMDHHEJLPML?.Count ?? 0);
		List<DirectionalLightOverride> list = new List<DirectionalLightOverride>(num);
		for (int i = 0; i < num; i++)
		{
			DirectionalLightOverride aCCGGGPIHAM = ((ACCGGGPIHAM != null && i < ACCGGGPIHAM.Count) ? ACCGGGPIHAM.get_Item(i) : null);
			DirectionalLightOverride fMDHHEJLPML = ((FMDHHEJLPML != null && i < FMDHHEJLPML.Count) ? FMDHHEJLPML.get_Item(i) : null);
			list.Add(NFIMLFPIDPJ(aCCGGGPIHAM, fMDHHEJLPML, GIANBBJADPH));
		}
		return list;
	}

	private static DirectionalLightOverride IALKKNDHOBI(DirectionalLightOverride IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new DirectionalLightOverride
		{
			rotationX = IMJEPJKHLDA.rotationX,
			rotationY = IMJEPJKHLDA.rotationY,
			rotationZ = IMJEPJKHLDA.rotationZ,
			color = IMJEPJKHLDA.color,
			intensity = IMJEPJKHLDA.intensity,
			shadowStrength = IMJEPJKHLDA.shadowStrength
		};
	}

	public static bool OJADHIEOLBN(out GameScene PHECHJACMGP)
	{
		return OJADHIEOLBN("_PostEffect", out PHECHJACMGP);
	}

	public static bool HGGKEHJHKMF(ColorLookupSettings IEELGIJIDAL, string ENHCJFBDMPC)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!BMIBHCJAPMG(ENHCJFBDMPC, out var FMCPEALPHOO) || FMCPEALPHOO == null)
		{
			return false;
		}
		IEELGIJIDAL.texture = FMCPEALPHOO.texture.value;
		IEELGIJIDAL.contribution = FMCPEALPHOO.contribution.value;
		return true;
	}

	private static void FJCHCIFJBHH(List<Light> FEIGMFNLENB, List<NEMOKJCMGHM> CMJFNLIMDJC)
	{
		if (FEIGMFNLENB == null || CMJFNLIMDJC == null)
		{
			return;
		}
		int num = Mathf.Min(FEIGMFNLENB.Count, CMJFNLIMDJC.Count);
		for (int i = 0; i < num; i++)
		{
			Light light = FEIGMFNLENB.get_Item(i);
			NEMOKJCMGHM nEMOKJCMGHM = CMJFNLIMDJC.get_Item(i);
			if (!(light == null) && nEMOKJCMGHM != null)
			{
				light.transform.localEulerAngles = nEMOKJCMGHM.NHOLIFGCJGI;
				light.color = nEMOKJCMGHM.DEMILDDLMBN;
				light.intensity = nEMOKJCMGHM.BHCGKACPHII;
				light.shadowStrength = nEMOKJCMGHM.BAPNKICELMN;
			}
		}
	}

	private static void DPNJJIPKNGD(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.ADKBOECEDIB = KHNNGABILCP(out var OINGEAGOEFI, out var DMLAAAJAFLL) && DMLAAAJAFLL != null;
			if (MJCKAFAFJCH.ADKBOECEDIB)
			{
				MJCKAFAFJCH.DFENFNMGIEF = OINGEAGOEFI;
				MJCKAFAFJCH.FKMLOFNAJEM = DMLAAAJAFLL;
				MJCKAFAFJCH.EHIHJBCPEFD = DMLAAAJAFLL.BakedLightStrength;
				MJCKAFAFJCH.JJIOHCJMNLM = DMLAAAJAFLL.BakedLightSaturation;
				MJCKAFAFJCH.HJCMEDHKJCM = DMLAAAJAFLL.ShadowBoost;
				MJCKAFAFJCH.BHBKEKJJKOJ = DMLAAAJAFLL.ShadowBoostColorInfluence;
				MJCKAFAFJCH.OLJCGAJLBJO = DMLAAAJAFLL.LowFreqAlbedoBlend;
				MJCKAFAFJCH.MIEEBEIJHEM = DMLAAAJAFLL.ContactAOStrength;
			}
		}
	}

	private static void HMLNENHNKGH(ColorLookupSettings FEJNILNCPEL, ColorLookupSettings BHPNAHLMIHE, float GIANBBJADPH, ColorLookup FMCPEALPHOO)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			JNHJKFHCJKN(FEJNILNCPEL ?? BHPNAHLMIHE, FMCPEALPHOO);
		}
		else if (!(FMCPEALPHOO == null))
		{
			OBGDKFJABAK(FMCPEALPHOO);
			if (FEJNILNCPEL.texture == BHPNAHLMIHE.texture)
			{
				FMCPEALPHOO.texture.value = FEJNILNCPEL.texture;
				FMCPEALPHOO.contribution.value = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.contribution, BHPNAHLMIHE.contribution, GIANBBJADPH));
			}
			else if (GIANBBJADPH < 0.5f)
			{
				FMCPEALPHOO.texture.value = FEJNILNCPEL.texture;
				FMCPEALPHOO.contribution.value = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.contribution, 0f, GIANBBJADPH * 2f));
			}
			else
			{
				FMCPEALPHOO.texture.value = BHPNAHLMIHE.texture;
				FMCPEALPHOO.contribution.value = Mathf.Clamp01(Mathf.Lerp(0f, BHPNAHLMIHE.contribution, (GIANBBJADPH - 0.5f) * 2f));
			}
		}
	}

	private static LightingSettings FPIFCJFGLBN(LightingSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<LightingSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static void LHCKBDNPGDG(List<GHPPOHJDNIK> FCCLKAPJDNH)
	{
		if (FCCLKAPJDNH == null || FCCLKAPJDNH.Count == 0)
		{
			return;
		}
		for (int i = 0; i < FCCLKAPJDNH.Count; i++)
		{
			BBCMFAIIIFJ bBCMFAIIIFJ = FCCLKAPJDNH.get_Item(i)?.EACILHIKJPD;
			if (bBCMFAIIIFJ == null || CMNFPMEKCAH(FCCLKAPJDNH, i, bBCMFAIIIFJ))
			{
				continue;
			}
			bBCMFAIIIFJ.BALNDPFHCPF = Mathf.Max(0, bBCMFAIIIFJ.BALNDPFHCPF - 1);
			if (bBCMFAIIIFJ.BALNDPFHCPF > 0)
			{
				continue;
			}
			if (bBCMFAIIIFJ.PIKMELFJMGI != null && bBCMFAIIIFJ.NIBGJDPOPJH >= 0)
			{
				Material[] sharedMaterials = bBCMFAIIIFJ.PIKMELFJMGI.sharedMaterials;
				if (sharedMaterials != null && bBCMFAIIIFJ.NIBGJDPOPJH < sharedMaterials.Length && sharedMaterials[bBCMFAIIIFJ.NIBGJDPOPJH] == bBCMFAIIIFJ.GBHHJDCNCLH)
				{
					sharedMaterials[bBCMFAIIIFJ.NIBGJDPOPJH] = bBCMFAIIIFJ.MKOPELCCFLB;
					bBCMFAIIIFJ.PIKMELFJMGI.sharedMaterials = sharedMaterials;
				}
			}
			DFBFPIPEODI.LOFLGAOOICE(bBCMFAIIIFJ.PIKMELFJMGI, bBCMFAIIIFJ.NIBGJDPOPJH, bBCMFAIIIFJ.GBHHJDCNCLH, "DayNightWeather");
			if (NBGHAPEDGKL.TryGetValue(bBCMFAIIIFJ.JJHIEGJDPCP, out var value) && value == bBCMFAIIIFJ)
			{
				NBGHAPEDGKL.Remove(bBCMFAIIIFJ.JJHIEGJDPCP);
			}
			if (bBCMFAIIIFJ.GBHHJDCNCLH != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(bBCMFAIIIFJ.GBHHJDCNCLH);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(bBCMFAIIIFJ.GBHHJDCNCLH);
				}
			}
		}
		FCCLKAPJDNH.Clear();
	}

	private static void ADOEKBCDBGL(List<Light> FEIGMFNLENB, List<DirectionalLightOverride> KHMPNMLDOID, List<DirectionalLightOverride> KIBKGDIBDCP, float GIANBBJADPH)
	{
		if (FEIGMFNLENB == null)
		{
			return;
		}
		for (int i = 0; i < FEIGMFNLENB.Count; i++)
		{
			Light light = FEIGMFNLENB.get_Item(i);
			if (light == null)
			{
				continue;
			}
			DirectionalLightOverride directionalLightOverride = GNONOLAGKBD(KHMPNMLDOID, i);
			DirectionalLightOverride directionalLightOverride2 = GNONOLAGKBD(KIBKGDIBDCP, i);
			DirectionalLightOverride directionalLightOverride3 = directionalLightOverride ?? directionalLightOverride2;
			if (directionalLightOverride3 != null)
			{
				if (directionalLightOverride == null || directionalLightOverride2 == null)
				{
					light.transform.localRotation = Quaternion.Euler(directionalLightOverride3.rotationX, directionalLightOverride3.rotationY, directionalLightOverride3.rotationZ);
					light.color = directionalLightOverride3.color;
					light.intensity = directionalLightOverride3.intensity;
					light.shadowStrength = directionalLightOverride3.shadowStrength;
				}
				else
				{
					light.transform.localRotation = Quaternion.Euler(Mathf.LerpAngle(directionalLightOverride.rotationX, directionalLightOverride2.rotationX, GIANBBJADPH), Mathf.LerpAngle(directionalLightOverride.rotationY, directionalLightOverride2.rotationY, GIANBBJADPH), Mathf.LerpAngle(directionalLightOverride.rotationZ, directionalLightOverride2.rotationZ, GIANBBJADPH));
					light.color = Color.Lerp(directionalLightOverride.color, directionalLightOverride2.color, GIANBBJADPH);
					light.intensity = Mathf.Lerp(directionalLightOverride.intensity, directionalLightOverride2.intensity, GIANBBJADPH);
					light.shadowStrength = Mathf.Lerp(directionalLightOverride.shadowStrength, directionalLightOverride2.shadowStrength, GIANBBJADPH);
				}
			}
		}
	}

	private static T GNONOLAGKBD<T>(List<T> JPFCMHEDDEJ, int JFDBEBMJNEE) where T : class
	{
		if (JPFCMHEDDEJ == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= JPFCMHEDDEJ.Count)
		{
			return null;
		}
		return JPFCMHEDDEJ.get_Item(JFDBEBMJNEE);
	}

	private static GameSceneSettings EPDICGDFCMJ(GameSceneSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<GameSceneSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static void JGEPCBIPBKP(GameSceneSettings FEJNILNCPEL, GameSceneSettings BHPNAHLMIHE, float GIANBBJADPH, GameScene PHECHJACMGP)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			MHDAHENEHLM(FEJNILNCPEL ?? BHPNAHLMIHE, PHECHJACMGP);
		}
		else if (!(PHECHJACMGP == null))
		{
			PHECHJACMGP.slopeLimit = Mathf.Clamp01(Mathf.Lerp(FEJNILNCPEL.slopeLimit, BHPNAHLMIHE.slopeLimit, GIANBBJADPH));
		}
	}

	private static List<WeatherFxItemSettings> EJGALMHODJP(List<WeatherFxItemSettings> ACCGGGPIHAM, List<WeatherFxItemSettings> FMDHHEJLPML, float GIANBBJADPH)
	{
		List<WeatherFxItemSettings> list = new List<WeatherFxItemSettings>();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return list;
		}
		bool[] array = ((FMDHHEJLPML != null) ? new bool[FMDHHEJLPML.Count] : null);
		if (ACCGGGPIHAM != null)
		{
			for (int i = 0; i < ACCGGGPIHAM.Count; i++)
			{
				WeatherFxItemSettings weatherFxItemSettings = ACCGGGPIHAM.get_Item(i);
				if (weatherFxItemSettings == null)
				{
					continue;
				}
				string jJHIEGJDPCP = DJALFMFOMGG(weatherFxItemSettings, i);
				int num = DLMEPOBBIOE(FMDHHEJLPML, jJHIEGJDPCP);
				if (num >= 0)
				{
					if (array != null)
					{
						array[num] = true;
					}
					WeatherFxItemSettings weatherFxItemSettings2 = ANIEPLKCCEF(FMDHHEJLPML.get_Item(num));
					weatherFxItemSettings2.intensity = Mathf.Lerp(weatherFxItemSettings.intensity, FMDHHEJLPML.get_Item(num).intensity, GIANBBJADPH);
					list.Add(weatherFxItemSettings2);
				}
				else
				{
					WeatherFxItemSettings weatherFxItemSettings3 = ANIEPLKCCEF(weatherFxItemSettings);
					weatherFxItemSettings3.intensity = weatherFxItemSettings.intensity * (1f - GIANBBJADPH);
					list.Add(weatherFxItemSettings3);
				}
			}
		}
		if (FMDHHEJLPML != null)
		{
			for (int j = 0; j < FMDHHEJLPML.Count; j++)
			{
				if (array == null || !array[j])
				{
					WeatherFxItemSettings weatherFxItemSettings4 = FMDHHEJLPML.get_Item(j);
					if (weatherFxItemSettings4 != null)
					{
						WeatherFxItemSettings weatherFxItemSettings5 = ANIEPLKCCEF(weatherFxItemSettings4);
						weatherFxItemSettings5.intensity = weatherFxItemSettings4.intensity * GIANBBJADPH;
						list.Add(weatherFxItemSettings5);
					}
				}
			}
		}
		return list;
	}

	private static void IDHHELJIPOA(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.KGPMCKJFOCD && GMOBDHNFPJG(out var FIKPLDOHGLF) && !(FIKPLDOHGLF == null))
		{
			FIKPLDOHGLF.contrast.value = MJCKAFAFJCH.NFPBOFHFGIM;
			FIKPLDOHGLF.saturation.value = MJCKAFAFJCH.AOELEPAEPBH;
			FIKPLDOHGLF.active = FIKPLDOHGLF.contrast.value != 0f || FIKPLDOHGLF.saturation.value != 0f;
		}
	}

	private static LODOPNNIDJC JIAEDPDPJLC(JOMBPPCPFCB MFEGNJHOFCM, string JJHIEGJDPCP)
	{
		for (int i = 0; i < MFEGNJHOFCM.FLAHNAIENDL.Count; i++)
		{
			LODOPNNIDJC lODOPNNIDJC = MFEGNJHOFCM.FLAHNAIENDL.get_Item(i);
			if (lODOPNNIDJC != null && lODOPNNIDJC.JJHIEGJDPCP == JJHIEGJDPCP)
			{
				return lODOPNNIDJC;
			}
		}
		return null;
	}

	private static void DIIAAPNPOEA(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.JBBGIPLIIBJ && DCEPAGCMDGI(out var NBPAKIIFFMI) && !(NBPAKIIFFMI == null))
		{
			NBPAKIIFFMI.cloudColor.value = MJCKAFAFJCH.EBCODACCLLH;
			NBPAKIIFFMI.active = NBPAKIIFFMI.cloudColor.value.a > 0f;
		}
	}

	private static void IJIONEELOOH(SkySettings FEJNILNCPEL, SkySettings BHPNAHLMIHE, float GIANBBJADPH)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			IJIONEELOOH(FEJNILNCPEL ?? BHPNAHLMIHE);
			return;
		}
		RenderSettings.ambientSkyColor = Color.Lerp(FEJNILNCPEL.skyColor, BHPNAHLMIHE.skyColor, GIANBBJADPH);
		RenderSettings.ambientEquatorColor = Color.Lerp(FEJNILNCPEL.equatorColor, BHPNAHLMIHE.equatorColor, GIANBBJADPH);
		RenderSettings.ambientGroundColor = Color.Lerp(FEJNILNCPEL.groundColor, BHPNAHLMIHE.groundColor, GIANBBJADPH);
	}

	public static bool DCEPAGCMDGI(out CloudShadow NBPAKIIFFMI)
	{
		return DCEPAGCMDGI("_PostEffect", out NBPAKIIFFMI);
	}

	public static bool KFELMILOILN(ColorAdjustmentsSettings IEELGIJIDAL)
	{
		return KFELMILOILN(IEELGIJIDAL, "_PostEffect");
	}

	private static void PPAMFHLFCBK(LODOPNNIDJC LIIAEDJDEMG, float HKBKMKOIBMD, WeatherFxItemSettings OIAPNLFMIFI)
	{
		if (LIIAEDJDEMG.JODIKCJCEIP == null || OIAPNLFMIFI == null)
		{
			KAMCDMGMHAN(LIIAEDJDEMG, HKBKMKOIBMD);
			return;
		}
		bool flag = HKBKMKOIBMD > 0.001f;
		if (flag && !LIIAEDJDEMG.LBGFAIEPKJN)
		{
			JAHLGHHDCPC(LIIAEDJDEMG.JODIKCJCEIP, OIAPNLFMIFI.animatorStartState, OIAPNLFMIFI.animatorLayer, OIAPNLFMIFI.animatorFadeDuration);
			LIIAEDJDEMG.LBGFAIEPKJN = true;
			LIIAEDJDEMG.IPHFONJDOED = false;
		}
		else if (flag)
		{
			AnimatorStateInfo currentAnimatorStateInfo = LIIAEDJDEMG.JODIKCJCEIP.GetCurrentAnimatorStateInfo(OIAPNLFMIFI.animatorLayer);
			if (!string.IsNullOrEmpty(OIAPNLFMIFI.animatorStartState) && currentAnimatorStateInfo.IsName(OIAPNLFMIFI.animatorStartState) && currentAnimatorStateInfo.normalizedTime >= 1f && !string.IsNullOrEmpty(OIAPNLFMIFI.animatorLoopState))
			{
				JAHLGHHDCPC(LIIAEDJDEMG.JODIKCJCEIP, OIAPNLFMIFI.animatorLoopState, OIAPNLFMIFI.animatorLayer, OIAPNLFMIFI.animatorFadeDuration);
			}
		}
		else if (LIIAEDJDEMG.KOAMJLKEAPE > 0.001f && !LIIAEDJDEMG.IPHFONJDOED)
		{
			JAHLGHHDCPC(LIIAEDJDEMG.JODIKCJCEIP, OIAPNLFMIFI.animatorEndState, OIAPNLFMIFI.animatorLayer, OIAPNLFMIFI.animatorFadeDuration);
			LIIAEDJDEMG.IPHFONJDOED = true;
			LIIAEDJDEMG.LBGFAIEPKJN = false;
		}
	}

	private static WeatherFxSettings OEHCMBAKMEK(WeatherFxSettings ACCGGGPIHAM, WeatherFxSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		WeatherFxSettings weatherFxSettings = new WeatherFxSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return weatherFxSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return LMECAJKDCEG(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return LMECAJKDCEG(ACCGGGPIHAM);
		}
		weatherFxSettings.fxPrefab = ((GIANBBJADPH < 0.5f) ? ACCGGGPIHAM.fxPrefab : FMDHHEJLPML.fxPrefab);
		weatherFxSettings.rainAmount = Mathf.Lerp(ACCGGGPIHAM.rainAmount, FMDHHEJLPML.rainAmount, GIANBBJADPH);
		weatherFxSettings.snowAmount = Mathf.Lerp(ACCGGGPIHAM.snowAmount, FMDHHEJLPML.snowAmount, GIANBBJADPH);
		weatherFxSettings.wetness = Mathf.Lerp(ACCGGGPIHAM.wetness, FMDHHEJLPML.wetness, GIANBBJADPH);
		weatherFxSettings.windStrength = Mathf.Lerp(ACCGGGPIHAM.windStrength, FMDHHEJLPML.windStrength, GIANBBJADPH);
		weatherFxSettings.fxItems = EJGALMHODJP(ACCGGGPIHAM.fxItems, FMDHHEJLPML.fxItems, GIANBBJADPH);
		weatherFxSettings.indoorFxItems = EJGALMHODJP(ACCGGGPIHAM.indoorFxItems, FMDHHEJLPML.indoorFxItems, GIANBBJADPH);
		weatherFxSettings.particleLightOverrides = BBPOLJMKJGE(ACCGGGPIHAM.particleLightOverrides, FMDHHEJLPML.particleLightOverrides, GIANBBJADPH);
		return weatherFxSettings;
	}

	private static Transform OBHEKEKEIIM(Camera NBKOHMKKJII)
	{
		if (NBKOHMKKJII == null)
		{
			return null;
		}
		if (Application.isPlaying)
		{
			Transform transform = NBKOHMKKJII.transform.Find("MainCameraEffectRoot");
			if (transform != null)
			{
				return transform;
			}
		}
		return NBKOHMKKJII.transform;
	}

	public static bool BMIBHCJAPMG(string ENHCJFBDMPC, out ColorLookup FMCPEALPHOO)
	{
		FMCPEALPHOO = null;
		if (!KBNLFBNGPHE(ENHCJFBDMPC, out var NGIIIJKBPKB) || NGIIIJKBPKB == null)
		{
			return false;
		}
		VolumeProfile volumeProfile = BOPKEPIBBPA(NGIIIJKBPKB);
		if (volumeProfile == null)
		{
			return false;
		}
		if (volumeProfile.TryGet<ColorLookup>(out FMCPEALPHOO))
		{
			return FMCPEALPHOO != null;
		}
		return false;
	}

	private static void FBFKNHKKMHE(ColorAdjustments FIKPLDOHGLF)
	{
		if (!(FIKPLDOHGLF == null))
		{
			FIKPLDOHGLF.contrast.overrideState = true;
			FIKPLDOHGLF.saturation.overrideState = true;
		}
	}

	public static bool CKPCJDKPNKA(string HMJBFGGCMLI, out WeatherManager PEHPFJJBHIH)
	{
		PEHPFJJBHIH = null;
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			HMJBFGGCMLI = "_PostEffect";
		}
		GameObject gameObject = GameObject.Find(HMJBFGGCMLI);
		if (gameObject == null)
		{
			return false;
		}
		PEHPFJJBHIH = gameObject.GetComponent<WeatherManager>();
		return PEHPFJJBHIH != null;
	}

	public static void NAOCLPDGDDF(JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (MFEGNJHOFCM != null)
		{
			OJMGPKJFDND(MFEGNJHOFCM);
			EGGMLHNOKGL(MFEGNJHOFCM);
			LHCKBDNPGDG(MFEGNJHOFCM.BDICEIBBLNJ);
		}
	}

	public static bool GMOBDHNFPJG(string ENHCJFBDMPC, out ColorAdjustments FIKPLDOHGLF)
	{
		FIKPLDOHGLF = null;
		if (!KBNLFBNGPHE(ENHCJFBDMPC, out var NGIIIJKBPKB) || NGIIIJKBPKB == null)
		{
			return false;
		}
		VolumeProfile volumeProfile = BOPKEPIBBPA(NGIIIJKBPKB);
		if (volumeProfile == null)
		{
			return false;
		}
		if (volumeProfile.TryGet<ColorAdjustments>(out FIKPLDOHGLF))
		{
			return FIKPLDOHGLF != null;
		}
		return false;
	}

	private static void LOCPIKNJKJL(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.POLHAMLCBBN = BMIBHCJAPMG(out var FMCPEALPHOO) && FMCPEALPHOO != null;
			if (MJCKAFAFJCH.POLHAMLCBBN)
			{
				MJCKAFAFJCH.NFPBGHAGPKH = FMCPEALPHOO.texture.value;
				MJCKAFAFJCH.HIADHBANJJE = FMCPEALPHOO.contribution.value;
			}
		}
	}

	public static bool OJADHIEOLBN(string HMJBFGGCMLI, out GameScene PHECHJACMGP)
	{
		PHECHJACMGP = null;
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find(HMJBFGGCMLI);
		if (gameObject == null)
		{
			return false;
		}
		PHECHJACMGP = gameObject.GetComponent<GameScene>();
		return PHECHJACMGP != null;
	}

	private static VignetteSettings CLECBLCBJHM(VignetteSettings ACCGGGPIHAM, VignetteSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		VignetteSettings vignetteSettings = new VignetteSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return vignetteSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return CMMOGBPBOGB(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return CMMOGBPBOGB(ACCGGGPIHAM);
		}
		vignetteSettings.color = Color.Lerp(ACCGGGPIHAM.color, FMDHHEJLPML.color, GIANBBJADPH);
		vignetteSettings.intensity = Mathf.Lerp(ACCGGGPIHAM.intensity, FMDHHEJLPML.intensity, GIANBBJADPH);
		vignetteSettings.smoothness = Mathf.Lerp(ACCGGGPIHAM.smoothness, FMDHHEJLPML.smoothness, GIANBBJADPH);
		return vignetteSettings;
	}

	public static bool NGIKBAACIOE(SkySettings IEELGIJIDAL)
	{
		return NGIKBAACIOE(IEELGIJIDAL, "Skybox-Panoramic Light");
	}

	private static void KJGICMANLJK(GameObject BJNGHCLFJAL, WeatherFxItemSettings OIAPNLFMIFI)
	{
		if (!(BJNGHCLFJAL == null) && OIAPNLFMIFI != null)
		{
			Transform transform = BJNGHCLFJAL.transform;
			transform.localPosition = OIAPNLFMIFI.localPosition;
			transform.localEulerAngles = OIAPNLFMIFI.localEulerAngles;
			transform.localScale = OIAPNLFMIFI.localScale;
		}
	}

	public static void LAMIFLCHKAJ(List<SharedWeatherMaterialDefinition> PEPILPLKKOG, List<GHPPOHJDNIK> OHHLNEPBBLL)
	{
		if (OHHLNEPBBLL == null)
		{
			return;
		}
		OHHLNEPBBLL.Clear();
		if (PEPILPLKKOG == null || PEPILPLKKOG.Count == 0)
		{
			return;
		}
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			SharedWeatherMaterialDefinition sharedWeatherMaterialDefinition = PEPILPLKKOG.get_Item(i);
			if (sharedWeatherMaterialDefinition == null || string.IsNullOrEmpty(sharedWeatherMaterialDefinition.rendererHierarchyPath) || !NCBNNDGFNOF(sharedWeatherMaterialDefinition.rendererHierarchyPath, out var PIKMELFJMGI) || PIKMELFJMGI == null)
			{
				continue;
			}
			int num = Mathf.Max(0, sharedWeatherMaterialDefinition.materialSlotIndex);
			Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
			if (sharedMaterials == null || num >= sharedMaterials.Length)
			{
				continue;
			}
			Material material = sharedMaterials[num];
			if (material == null)
			{
				continue;
			}
			string name = (string.IsNullOrEmpty(sharedWeatherMaterialDefinition.albedoPropertyName) ? "_BaseColor" : sharedWeatherMaterialDefinition.albedoPropertyName);
			string name2 = (string.IsNullOrEmpty(sharedWeatherMaterialDefinition.emissionPropertyName) ? "_EmissionColor" : sharedWeatherMaterialDefinition.emissionPropertyName);
			int num2 = (sharedWeatherMaterialDefinition.overrideAlbedo ? Shader.PropertyToID(name) : 0);
			int num3 = (sharedWeatherMaterialDefinition.overrideEmission ? Shader.PropertyToID(name2) : 0);
			if (!sharedWeatherMaterialDefinition.overrideAlbedo && !sharedWeatherMaterialDefinition.overrideEmission)
			{
				continue;
			}
			bool flag = sharedWeatherMaterialDefinition.overrideAlbedo && material.HasProperty(num2);
			bool flag2 = sharedWeatherMaterialDefinition.overrideEmission && material.HasProperty(num3);
			if (!flag && !flag2)
			{
				continue;
			}
			Material material2 = GKJIIHODEON(PIKMELFJMGI, num);
			if (!(material2 == null))
			{
				bool flag3 = flag && material2.HasProperty(num2);
				bool flag4 = flag2 && material2.HasProperty(num3);
				if (flag3 || flag4)
				{
					GHPPOHJDNIK gHPPOHJDNIK = new GHPPOHJDNIK();
					gHPPOHJDNIK.CLPOJKOAPAM = i;
					gHPPOHJDNIK.PIKMELFJMGI = PIKMELFJMGI;
					gHPPOHJDNIK.NIBGJDPOPJH = num;
					gHPPOHJDNIK.MKOPELCCFLB = material;
					gHPPOHJDNIK.GBHHJDCNCLH = material2;
					gHPPOHJDNIK.LNBCBCLOOIM = num2;
					gHPPOHJDNIK.MNCALEMADHL = flag3;
					gHPPOHJDNIK.DMGABIMGNLI = num3;
					gHPPOHJDNIK.ODDDDKIFMAG = flag4;
					OHHLNEPBBLL.Add(gHPPOHJDNIK);
				}
			}
		}
	}

	public static bool HGGKEHJHKMF(ColorLookupSettings IEELGIJIDAL)
	{
		return HGGKEHJHKMF(IEELGIJIDAL, "_PostEffect");
	}

	private static SkySettings EFCGLBDGHPL(SkySettings ACCGGGPIHAM, SkySettings FMDHHEJLPML, float GIANBBJADPH)
	{
		SkySettings skySettings = new SkySettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return skySettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return KJCEPMCIKGK(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return KJCEPMCIKGK(ACCGGGPIHAM);
		}
		skySettings.skyColor = Color.Lerp(ACCGGGPIHAM.skyColor, FMDHHEJLPML.skyColor, GIANBBJADPH);
		skySettings.equatorColor = Color.Lerp(ACCGGGPIHAM.equatorColor, FMDHHEJLPML.equatorColor, GIANBBJADPH);
		skySettings.groundColor = Color.Lerp(ACCGGGPIHAM.groundColor, FMDHHEJLPML.groundColor, GIANBBJADPH);
		skySettings.fogAngleFade = Vector2.Lerp(ACCGGGPIHAM.fogAngleFade, FMDHHEJLPML.fogAngleFade, GIANBBJADPH);
		skySettings.fogColor = Color.Lerp(ACCGGGPIHAM.fogColor, FMDHHEJLPML.fogColor, GIANBBJADPH);
		skySettings.tint = Color.Lerp(ACCGGGPIHAM.tint, FMDHHEJLPML.tint, GIANBBJADPH);
		skySettings.exposure = Mathf.Lerp(ACCGGGPIHAM.exposure, FMDHHEJLPML.exposure, GIANBBJADPH);
		skySettings.saturation = Mathf.Lerp(ACCGGGPIHAM.saturation, FMDHHEJLPML.saturation, GIANBBJADPH);
		skySettings.contrast = Mathf.Lerp(ACCGGGPIHAM.contrast, FMDHHEJLPML.contrast, GIANBBJADPH);
		return skySettings;
	}

	private static void COJJECFHKLM(WeatherFxItemSettings OIAPNLFMIFI, float HKBKMKOIBMD, JOMBPPCPFCB MFEGNJHOFCM, string JJHIEGJDPCP, HashSet<string> CHFAPNDPGIL, bool PAKDFHDECHM)
	{
		if (OIAPNLFMIFI == null || MFEGNJHOFCM == null || string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return;
		}
		CHFAPNDPGIL.Add(JJHIEGJDPCP);
		HKBKMKOIBMD = Mathf.Clamp01(HKBKMKOIBMD);
		LODOPNNIDJC lODOPNNIDJC = JIAEDPDPJLC(MFEGNJHOFCM, JJHIEGJDPCP);
		if (lODOPNNIDJC == null)
		{
			lODOPNNIDJC = IEPLDEIJOKL(OIAPNLFMIFI, JJHIEGJDPCP, MFEGNJHOFCM);
			if (lODOPNNIDJC == null)
			{
				return;
			}
			MFEGNJHOFCM.FLAHNAIENDL.Add(lODOPNNIDJC);
		}
		lODOPNNIDJC.JLGHAFBMMJN = OIAPNLFMIFI;
		lODOPNNIDJC.LELOIDPIDGN = HKBKMKOIBMD;
		lODOPNNIDJC.PAKDFHDECHM = PAKDFHDECHM;
		Transform transform = JALNPKHANPC(OIAPNLFMIFI.bindingType);
		if (transform == null)
		{
			IPJJMBLFNEF(lODOPNNIDJC, 0f, OIAPNLFMIFI);
			return;
		}
		if (lODOPNNIDJC.BJNGHCLFJAL != null && lODOPNNIDJC.BJNGHCLFJAL.transform.parent != transform)
		{
			lODOPNNIDJC.BJNGHCLFJAL.transform.SetParent(transform, worldPositionStays: false);
		}
		KJGICMANLJK(lODOPNNIDJC.BJNGHCLFJAL, OIAPNLFMIFI);
		LKPBHNPNAEP(lODOPNNIDJC, MFEGNJHOFCM);
	}

	public static bool JOOOGECBJCH(string HMJBFGGCMLI, out GameObject PJIBLJBPEAO)
	{
		PJIBLJBPEAO = null;
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			return false;
		}
		PJIBLJBPEAO = GameObject.Find(HMJBFGGCMLI);
		if (PJIBLJBPEAO != null)
		{
			return true;
		}
		string text = HMJBFGGCMLI.Trim('/');
		int num = text.IndexOf('/');
		string text2 = ((num >= 0) ? text.Substring(0, num) : text);
		string text3 = ((num >= 0) ? text.Substring(num + 1) : string.Empty);
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!sceneAt.isLoaded)
			{
				continue;
			}
			GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (!(gameObject == null) && !(gameObject.name != text2))
				{
					if (string.IsNullOrEmpty(text3))
					{
						PJIBLJBPEAO = gameObject;
						return true;
					}
					Transform transform = gameObject.transform.Find(text3);
					if (transform != null)
					{
						PJIBLJBPEAO = transform.gameObject;
						return true;
					}
				}
			}
		}
		return false;
	}

	private static void CANHGKCNMMJ(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH == null || !MJCKAFAFJCH.ADKBOECEDIB)
		{
			return;
		}
		GLC_Controller OINGEAGOEFI = MJCKAFAFJCH.DFENFNMGIEF;
		GLC_Data DMLAAAJAFLL = MJCKAFAFJCH.FKMLOFNAJEM;
		if (!(DMLAAAJAFLL == null) || KHNNGABILCP(out OINGEAGOEFI, out DMLAAAJAFLL))
		{
			DMLAAAJAFLL.BakedLightStrength = MJCKAFAFJCH.EHIHJBCPEFD;
			DMLAAAJAFLL.BakedLightSaturation = MJCKAFAFJCH.JJIOHCJMNLM;
			DMLAAAJAFLL.ShadowBoost = MJCKAFAFJCH.HJCMEDHKJCM;
			DMLAAAJAFLL.ShadowBoostColorInfluence = MJCKAFAFJCH.BHBKEKJJKOJ;
			DMLAAAJAFLL.LowFreqAlbedoBlend = MJCKAFAFJCH.OLJCGAJLBJO;
			DMLAAAJAFLL.ContactAOStrength = MJCKAFAFJCH.MIEEBEIJHEM;
			if (OINGEAGOEFI != null)
			{
				OINGEAGOEFI.AHHGINJEBIL();
			}
			else
			{
				IPKJLDKOENJ.KHHAIAPMDAF(DMLAAAJAFLL);
			}
		}
	}

	public static bool LPLPNJJKFJF(WeatherManagerSettings IEELGIJIDAL)
	{
		return LPLPNJJKFJF(IEELGIJIDAL, "_PostEffect");
	}

	public static bool DCEPAGCMDGI(string ENHCJFBDMPC, out CloudShadow NBPAKIIFFMI)
	{
		NBPAKIIFFMI = null;
		if (!KBNLFBNGPHE(ENHCJFBDMPC, out var NGIIIJKBPKB) || NGIIIJKBPKB == null)
		{
			return false;
		}
		VolumeProfile volumeProfile = BOPKEPIBBPA(NGIIIJKBPKB);
		if (volumeProfile == null)
		{
			return false;
		}
		if (volumeProfile.TryGet<CloudShadow>(out NBPAKIIFFMI))
		{
			return NBPAKIIFFMI != null;
		}
		return false;
	}

	public static void KHHAIAPMDAF(TimeWeatherSetting HKEECEAMPNH, List<Light> NAKDAADJGKN, List<Light> ODPGAGDPOBB, List<Light> COMMLEOLPFF)
	{
		if (HKEECEAMPNH != null)
		{
			HNLBCMJHEBI(HKEECEAMPNH.lighting, NAKDAADJGKN, ODPGAGDPOBB, COMMLEOLPFF);
			CLPKAEHJFGL(HKEECEAMPNH.sky);
			NMKCHDBLJEH(HKEECEAMPNH.postEffect);
			OHCPCCJEIKG(HKEECEAMPNH.material, null);
			KEJNPFIGEBD(HKEECEAMPNH.grass);
			DynamicGI.UpdateEnvironment();
		}
	}

	public static bool CKPCJDKPNKA(out WeatherManager PEHPFJJBHIH)
	{
		return CKPCJDKPNKA("_PostEffect", out PEHPFJJBHIH);
	}

	public static void FOCKIEFGFAB(LightingSettings IOFINOLDIJM, List<SharedAuxiliaryLightDefinition> JCJLOBJLMEA, List<SharedAuxiliaryLightDefinition> DABNDIMCNMH, List<SharedAuxiliaryLightDefinition> KOONCMIHDAJ, List<SharedReflectionProbeDefinition> BDFCDKFHHGI = null)
	{
		if (IOFINOLDIJM != null)
		{
			APHGLKLCJGF(JCJLOBJLMEA, IOFINOLDIJM.directionalLightOverrides);
			PCONGACDODE(DABNDIMCNMH, IOFINOLDIJM.spotLightOverrides, LightType.Spot);
			PCONGACDODE(KOONCMIHDAJ, IOFINOLDIJM.pointLightOverrides, LightType.Point);
			CLJGBCELADM(BDFCDKFHHGI, IOFINOLDIJM.reflectionProbeOverrides);
		}
	}

	private static void NLOMMGJJMNO(PostEffectSettings FEJNILNCPEL, PostEffectSettings BHPNAHLMIHE, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (FEJNILNCPEL != null || BHPNAHLMIHE != null)
		{
			PostEffectSettings postEffectSettings = FEJNILNCPEL ?? BHPNAHLMIHE;
			if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
			{
				BGHNHCAGCHM(postEffectSettings.vignette, MFEGNJHOFCM.GGHNJGDBBDL);
				JNHJKFHCJKN(postEffectSettings.colorLookup, MFEGNJHOFCM.FMCPEALPHOO);
				KNHPBKANMOE(postEffectSettings.colorAdjustments, MFEGNJHOFCM.FIKPLDOHGLF);
				AEHBBNPMCKM(postEffectSettings.shadowsMidtonesHighlights, MFEGNJHOFCM.FGNHNAFKGHI);
				KICBMMLLMOE(postEffectSettings.exponentialHeightFog, MFEGNJHOFCM.PJCMJIICHCK);
				PEINHLNIEAP(postEffectSettings.cloudShadow, MFEGNJHOFCM.NBPAKIIFFMI);
				MHDAHENEHLM(postEffectSettings.gameScene, MFEGNJHOFCM.PHECHJACMGP);
				IOPJDDKPDGF(postEffectSettings.weatherManager, MFEGNJHOFCM.PEHPFJJBHIH);
			}
			else
			{
				PALBMJLHCNE(FEJNILNCPEL.vignette, BHPNAHLMIHE.vignette, GIANBBJADPH, MFEGNJHOFCM.GGHNJGDBBDL);
				HMLNENHNKGH(FEJNILNCPEL.colorLookup, BHPNAHLMIHE.colorLookup, GIANBBJADPH, MFEGNJHOFCM.FMCPEALPHOO);
				LMCKIGBFHJO(FEJNILNCPEL.colorAdjustments, BHPNAHLMIHE.colorAdjustments, GIANBBJADPH, MFEGNJHOFCM.FIKPLDOHGLF);
				LNOOFACPNHP(FEJNILNCPEL.shadowsMidtonesHighlights, BHPNAHLMIHE.shadowsMidtonesHighlights, GIANBBJADPH, MFEGNJHOFCM.FGNHNAFKGHI);
				MHPIODACNKI(FEJNILNCPEL.exponentialHeightFog, BHPNAHLMIHE.exponentialHeightFog, GIANBBJADPH, MFEGNJHOFCM.PJCMJIICHCK);
				PFDPKDAOPFM(FEJNILNCPEL.cloudShadow, BHPNAHLMIHE.cloudShadow, GIANBBJADPH, MFEGNJHOFCM.NBPAKIIFFMI);
				JGEPCBIPBKP(FEJNILNCPEL.gameScene, BHPNAHLMIHE.gameScene, GIANBBJADPH, MFEGNJHOFCM.PHECHJACMGP);
				JDEKACEOFJH(FEJNILNCPEL.weatherManager, BHPNAHLMIHE.weatherManager, GIANBBJADPH, MFEGNJHOFCM.PEHPFJJBHIH);
			}
		}
	}

	private static void OEIGOAHBKMI(SkySettings FEJNILNCPEL, SkySettings BHPNAHLMIHE, float GIANBBJADPH, GFForSkyboxPanoramic CKCGDOKAKCG)
	{
		if (FEJNILNCPEL != null || BHPNAHLMIHE != null)
		{
			SkySettings hCNLPFJCDPH = FEJNILNCPEL ?? BHPNAHLMIHE;
			if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
			{
				IJIONEELOOH(hCNLPFJCDPH);
				PCDGFJOGCEO(hCNLPFJCDPH, CKCGDOKAKCG);
			}
			else
			{
				IJIONEELOOH(FEJNILNCPEL, BHPNAHLMIHE, GIANBBJADPH);
				MLHCAIOMKPJ(FEJNILNCPEL, BHPNAHLMIHE, GIANBBJADPH, CKCGDOKAKCG);
			}
		}
	}

	public static bool BHCAMNPGMCF(CloudShadowSettings IEELGIJIDAL, string ENHCJFBDMPC)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!DCEPAGCMDGI(ENHCJFBDMPC, out var NBPAKIIFFMI) || NBPAKIIFFMI == null)
		{
			return false;
		}
		IEELGIJIDAL.cloudColor = NBPAKIIFFMI.cloudColor.value;
		return true;
	}

	private static void KFBCOJGMFDP(ReflectionProbeSettings FEJNILNCPEL, ReflectionProbeSettings BHPNAHLMIHE, float GIANBBJADPH, ReflectionProbe FCDKIJEAMOF)
	{
		if (FCDKIJEAMOF == null || (FEJNILNCPEL == null && BHPNAHLMIHE == null))
		{
			return;
		}
		ReflectionProbeSettings jLGHAFBMMJN = FEJNILNCPEL ?? BHPNAHLMIHE;
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			KFBCOJGMFDP(jLGHAFBMMJN, FCDKIJEAMOF);
			return;
		}
		ReflectionProbeMode reflectionProbeMode = (FCDKIJEAMOF.mode = KCEKEKIHPFC((GIANBBJADPH < 0.5f) ? FEJNILNCPEL.mode : BHPNAHLMIHE.mode));
		if (reflectionProbeMode == ReflectionProbeMode.Custom)
		{
			FCDKIJEAMOF.customBakedTexture = ((GIANBBJADPH < 0.5f) ? FEJNILNCPEL.customCubemap : BHPNAHLMIHE.customCubemap);
		}
		FCDKIJEAMOF.importance = Mathf.Max(0, Mathf.RoundToInt(Mathf.Lerp(FEJNILNCPEL.importance, BHPNAHLMIHE.importance, GIANBBJADPH)));
		FCDKIJEAMOF.intensity = Mathf.Max(0f, Mathf.Lerp(FEJNILNCPEL.intensity, BHPNAHLMIHE.intensity, GIANBBJADPH));
	}

	private static void FBAAKEMFKIA(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.IEJONOLIPEH = OJADHIEOLBN(out var PHECHJACMGP) && PHECHJACMGP != null;
			if (MJCKAFAFJCH.IEJONOLIPEH)
			{
				MJCKAFAFJCH.AHPADMJLHOC = PHECHJACMGP.slopeLimit;
			}
		}
	}

	private static void PFDPKDAOPFM(CloudShadowSettings FEJNILNCPEL, CloudShadowSettings BHPNAHLMIHE, float GIANBBJADPH, CloudShadow NBPAKIIFFMI)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			PEINHLNIEAP(FEJNILNCPEL ?? BHPNAHLMIHE, NBPAKIIFFMI);
		}
		else if (!(NBPAKIIFFMI == null))
		{
			Color value = Color.Lerp(FEJNILNCPEL.cloudColor, BHPNAHLMIHE.cloudColor, GIANBBJADPH);
			DDLCIJPDOED(NBPAKIIFFMI);
			NBPAKIIFFMI.cloudColor.value = value;
			NBPAKIIFFMI.active = value.a > 0f;
		}
	}

	private static void OJMGPKJFDND(JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (!BJCNMABHBLF.TryGetValue(MFEGNJHOFCM, out var value))
		{
			return;
		}
		BJCNMABHBLF.Remove(MFEGNJHOFCM);
		GFForSkyboxPanoramic gFForSkyboxPanoramic = null;
		foreach (KBNOLLKBIIA item in value)
		{
			if (--item.FDADICAIGDD == 0)
			{
				AMFMOCHEFLB.Remove(item.KKGEHCPMFDC);
				item.KCCFLHAEGFG();
				if (item.KKGEHCPMFDC is GFForSkyboxPanoramic gFForSkyboxPanoramic2 && gFForSkyboxPanoramic2 != null)
				{
					gFForSkyboxPanoramic = gFForSkyboxPanoramic2;
				}
			}
		}
		if (gFForSkyboxPanoramic != null)
		{
			gFForSkyboxPanoramic.MNEKCHKEIJP();
		}
	}

	public static bool PGFJPDEGLAE(string HMJBFGGCMLI, out ParticleSystem FKCOPCFIADP)
	{
		FKCOPCFIADP = null;
		if (!JOOOGECBJCH(HMJBFGGCMLI, out var PJIBLJBPEAO))
		{
			return false;
		}
		FKCOPCFIADP = PJIBLJBPEAO.GetComponent<ParticleSystem>();
		return FKCOPCFIADP != null;
	}

	private static ColorAdjustmentsSettings BCFBJMFCAEO(ColorAdjustmentsSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<ColorAdjustmentsSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	public static bool IOKDGPDLMBJ(ShadowsMidtonesHighlightsSettings IEELGIJIDAL, string ENHCJFBDMPC)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!GEHENEMFAGA(ENHCJFBDMPC, out var FGNHNAFKGHI) || FGNHNAFKGHI == null)
		{
			return false;
		}
		IEELGIJIDAL.shadows = FGNHNAFKGHI.shadows.value;
		IEELGIJIDAL.midtones = FGNHNAFKGHI.midtones.value;
		IEELGIJIDAL.highlights = FGNHNAFKGHI.highlights.value;
		return true;
	}

	private static void JOFENCBKEMP(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.CANBBGAICCL = DOHGKBPNPAL(out var GGHNJGDBBDL) && GGHNJGDBBDL != null;
			if (MJCKAFAFJCH.CANBBGAICCL)
			{
				MJCKAFAFJCH.KHBNEBIFIGO = GGHNJGDBBDL.color.value;
				MJCKAFAFJCH.KHLHPDIIFJB = GGHNJGDBBDL.intensity.value;
				MJCKAFAFJCH.IEHNFOKFOJN = GGHNJGDBBDL.smoothness.value;
			}
		}
	}

	private static PostEffectSettings EHPBNKAJCBI(PostEffectSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<PostEffectSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static CloudShadowSettings DPHMADPPLGM(CloudShadowSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<CloudShadowSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static AuxiliaryLightOverride LKOOGHOOPBL(AuxiliaryLightOverride IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<AuxiliaryLightOverride>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static Camera LDAJHMPOGOM()
	{
		Transform transform = JMEDDOLILIL("WeatherFxPreviewCamera");
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<Camera>();
	}

	private static WeatherFxItemSettings ANIEPLKCCEF(WeatherFxItemSettings IMJEPJKHLDA)
	{
		WeatherFxItemSettings weatherFxItemSettings = new WeatherFxItemSettings();
		if (IMJEPJKHLDA == null)
		{
			return weatherFxItemSettings;
		}
		weatherFxItemSettings.enabled = IMJEPJKHLDA.enabled;
		weatherFxItemSettings.displayName = IMJEPJKHLDA.displayName;
		weatherFxItemSettings.bindingType = IMJEPJKHLDA.bindingType;
		weatherFxItemSettings.controlMode = IMJEPJKHLDA.controlMode;
		weatherFxItemSettings.fxPrefab = IMJEPJKHLDA.fxPrefab;
		weatherFxItemSettings.sceneHierarchyPath = IMJEPJKHLDA.sceneHierarchyPath;
		weatherFxItemSettings.localPosition = IMJEPJKHLDA.localPosition;
		weatherFxItemSettings.localEulerAngles = IMJEPJKHLDA.localEulerAngles;
		weatherFxItemSettings.localScale = IMJEPJKHLDA.localScale;
		weatherFxItemSettings.intensity = IMJEPJKHLDA.intensity;
		weatherFxItemSettings.alphaCurve = ((IMJEPJKHLDA.alphaCurve != null) ? new AnimationCurve(IMJEPJKHLDA.alphaCurve.keys)
		{
			preWrapMode = IMJEPJKHLDA.alphaCurve.preWrapMode,
			postWrapMode = IMJEPJKHLDA.alphaCurve.postWrapMode
		} : AnimationCurve.Linear(0f, 0f, 1f, 1f));
		weatherFxItemSettings.animatorLayer = IMJEPJKHLDA.animatorLayer;
		weatherFxItemSettings.animatorFadeDuration = IMJEPJKHLDA.animatorFadeDuration;
		weatherFxItemSettings.animatorStartState = IMJEPJKHLDA.animatorStartState;
		weatherFxItemSettings.animatorLoopState = IMJEPJKHLDA.animatorLoopState;
		weatherFxItemSettings.animatorEndState = IMJEPJKHLDA.animatorEndState;
		return weatherFxItemSettings;
	}

	private static bool PAPGCLMIOLC(JOMBPPCPFCB MFEGNJHOFCM, UnityEngine.Object IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!BJCNMABHBLF.TryGetValue(MFEGNJHOFCM, out var value))
		{
			value = new HashSet<KBNOLLKBIIA>();
			BJCNMABHBLF.Add(MFEGNJHOFCM, value);
		}
		if (AMFMOCHEFLB.TryGetValue(IEELGIJIDAL, out var value2))
		{
			if (value.Add(value2))
			{
				value2.FDADICAIGDD++;
			}
			return false;
		}
		return true;
	}

	private static void LMEFOOGPODE(List<FAPIJNFNPCJ> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		for (int i = 0; i < CMJFNLIMDJC.Count; i++)
		{
			FAPIJNFNPCJ fAPIJNFNPCJ = CMJFNLIMDJC.get_Item(i);
			if (fAPIJNFNPCJ == null || fAPIJNFNPCJ.GBHHJDCNCLH == null)
			{
				continue;
			}
			if (fAPIJNFNPCJ.MNCALEMADHL)
			{
				fAPIJNFNPCJ.GBHHJDCNCLH.SetColor(fAPIJNFNPCJ.LNBCBCLOOIM, fAPIJNFNPCJ.IIEOFHPEJJA);
			}
			if (fAPIJNFNPCJ.ODDDDKIFMAG)
			{
				fAPIJNFNPCJ.GBHHJDCNCLH.SetColor(fAPIJNFNPCJ.DMGABIMGNLI, fAPIJNFNPCJ.PLJIPKMPECI);
			}
			if (fAPIJNFNPCJ.PIKMELFJMGI != null && fAPIJNFNPCJ.NIBGJDPOPJH >= 0 && fAPIJNFNPCJ.MKOPELCCFLB != null)
			{
				Material[] sharedMaterials = fAPIJNFNPCJ.PIKMELFJMGI.sharedMaterials;
				if (sharedMaterials != null && fAPIJNFNPCJ.NIBGJDPOPJH < sharedMaterials.Length)
				{
					sharedMaterials[fAPIJNFNPCJ.NIBGJDPOPJH] = fAPIJNFNPCJ.MKOPELCCFLB;
					fAPIJNFNPCJ.PIKMELFJMGI.sharedMaterials = sharedMaterials;
				}
			}
		}
	}

	private static void LFDHHLDGMJM(ShadowsMidtonesHighlights EBABEJOFHHJ, bool BJMMOCPIMFF, bool KJIDIEIHGOP, bool KCENMBOFJDD)
	{
		if (!(EBABEJOFHHJ == null))
		{
			EBABEJOFHHJ.shadows.overrideState = BJMMOCPIMFF;
			EBABEJOFHHJ.midtones.overrideState = KJIDIEIHGOP;
			EBABEJOFHHJ.highlights.overrideState = KCENMBOFJDD;
			EBABEJOFHHJ.active = BJMMOCPIMFF | KJIDIEIHGOP | KCENMBOFJDD;
		}
	}

	private static WeatherManagerSettings MEIHMMEOGLM(WeatherManagerSettings ACCGGGPIHAM, WeatherManagerSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return new WeatherManagerSettings();
		}
		WeatherManagerSettings weatherManagerSettings = ((GIANBBJADPH < 0.5f) ? (ACCGGGPIHAM ?? FMDHHEJLPML) : (FMDHHEJLPML ?? ACCGGGPIHAM));
		return new WeatherManagerSettings
		{
			weatherType = weatherManagerSettings.weatherType
		};
	}

	private static WeatherMaterialOverride JPEIDFOCLOB(WeatherMaterialOverride IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new WeatherMaterialOverride
		{
			albedoColor = IMJEPJKHLDA.albedoColor,
			emissionColor = IMJEPJKHLDA.emissionColor
		};
	}

	private static float OIBHOKCECHI(WeatherFxItemSettings OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return 0f;
		}
		return Mathf.Clamp01(OIAPNLFMIFI.intensity);
	}

	private static void LMCKIGBFHJO(ColorAdjustmentsSettings FEJNILNCPEL, ColorAdjustmentsSettings BHPNAHLMIHE, float GIANBBJADPH, ColorAdjustments FIKPLDOHGLF)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			KNHPBKANMOE(FEJNILNCPEL ?? BHPNAHLMIHE, FIKPLDOHGLF);
		}
		else if (!(FIKPLDOHGLF == null))
		{
			FBFKNHKKMHE(FIKPLDOHGLF);
			FIKPLDOHGLF.contrast.value = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.contrast, BHPNAHLMIHE.contrast, GIANBBJADPH), -100f, 100f);
			FIKPLDOHGLF.saturation.value = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.saturation, BHPNAHLMIHE.saturation, GIANBBJADPH), -100f, 100f);
			FIKPLDOHGLF.active = FIKPLDOHGLF.contrast.value != 0f || FIKPLDOHGLF.saturation.value != 0f;
		}
	}

	public static void PONOLPNFKHG()
	{
		Scene activeScene = SceneManager.GetActiveScene();
		List<JOMBPPCPFCB> list = null;
		foreach (KeyValuePair<JOMBPPCPFCB, HashSet<KBNOLLKBIIA>> item in BJCNMABHBLF)
		{
			if (item.Key.KIJHMPIDDBA != null && item.Key.KIJHMPIDDBA.PPGDKONNEKJ != activeScene)
			{
				if (list == null)
				{
					list = new List<JOMBPPCPFCB>();
				}
				list.Add(item.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (JOMBPPCPFCB item2 in list)
		{
			OJMGPKJFDND(item2);
		}
	}

	private static void KNJBEKPJCDB(JOMBPPCPFCB MFEGNJHOFCM, HashSet<string> CHFAPNDPGIL)
	{
		if (MFEGNJHOFCM == null || MFEGNJHOFCM.FLAHNAIENDL == null)
		{
			return;
		}
		for (int num = MFEGNJHOFCM.FLAHNAIENDL.Count - 1; num >= 0; num--)
		{
			LODOPNNIDJC lODOPNNIDJC = MFEGNJHOFCM.FLAHNAIENDL.get_Item(num);
			if (lODOPNNIDJC == null || CHFAPNDPGIL == null || !CHFAPNDPGIL.Contains(lODOPNNIDJC.JJHIEGJDPCP))
			{
				AHPBFLMHMMC(lODOPNNIDJC);
				MFEGNJHOFCM.FLAHNAIENDL.RemoveAt(num);
			}
		}
	}

	public static bool LPLPNJJKFJF(WeatherManagerSettings IEELGIJIDAL, string HMJBFGGCMLI)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (!CKPCJDKPNKA(HMJBFGGCMLI, out var PEHPFJJBHIH) || PEHPFJJBHIH == null)
		{
			return false;
		}
		IEELGIJIDAL.weatherType = PEHPFJJBHIH.weatherType;
		return true;
	}

	private static void NGOGGFNCKKA(MADJJJILHDA MJCKAFAFJCH, string LPCPLBPEAIK)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.DBNMEJEDGKA = HJGFMDPGGBE(LPCPLBPEAIK, out var CKCGDOKAKCG) && CKCGDOKAKCG != null;
			if (MJCKAFAFJCH.DBNMEJEDGKA)
			{
				MJCKAFAFJCH.CKCGDOKAKCG = CKCGDOKAKCG;
				MJCKAFAFJCH.MDLLJNHPCKD = CKCGDOKAKCG.FogAngleFade;
				MJCKAFAFJCH.DOHPDKNJOBM = CKCGDOKAKCG.FogColor;
				MJCKAFAFJCH.NEIEHEIIGJN = CKCGDOKAKCG._Tint;
				MJCKAFAFJCH.OKBCHCDEMHA = CKCGDOKAKCG._Exposure;
				MJCKAFAFJCH.GLEGPKOMFBH = CKCGDOKAKCG._Saturation;
				MJCKAFAFJCH.BNLLLFENDBP = CKCGDOKAKCG._Contrast;
			}
		}
	}

	public static void KCCFLHAEGFG(MADJJJILHDA MJCKAFAFJCH, List<Light> NAKDAADJGKN, List<Light> ODPGAGDPOBB, List<Light> COMMLEOLPFF)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.LOILLEENKPO)
		{
			FJCHCIFJBHH(NAKDAADJGKN, MJCKAFAFJCH.NAKDAADJGKN);
			ECOGBBDBECH(ODPGAGDPOBB, MJCKAFAFJCH.ODPGAGDPOBB);
			ECOGBBDBECH(COMMLEOLPFF, MJCKAFAFJCH.COMMLEOLPFF);
			RenderSettings.ambientLight = MJCKAFAFJCH.OIAGCKLHHCJ;
			RenderSettings.ambientSkyColor = MJCKAFAFJCH.EHKBKBPNPFC;
			RenderSettings.ambientEquatorColor = MJCKAFAFJCH.NHJBPPLPNND;
			RenderSettings.ambientGroundColor = MJCKAFAFJCH.EPBOGHJHPFE;
			LAPCICICIAJ(MJCKAFAFJCH);
			GDBMHOGELHF(MJCKAFAFJCH);
			DBAHCIFMDII(MJCKAFAFJCH);
			IDHHELJIPOA(MJCKAFAFJCH);
			LAAEOENCGII(MJCKAFAFJCH);
			COBNANIBADA(MJCKAFAFJCH);
			DIIAAPNPOEA(MJCKAFAFJCH);
			PGJEJBCHPDO(MJCKAFAFJCH);
			INLDPCLKOGF(MJCKAFAFJCH);
			CANHGKCNMMJ(MJCKAFAFJCH);
			OCJCKHHGLHN(MJCKAFAFJCH.PGKNPCDEFBM);
			LMEFOOGPODE(MJCKAFAFJCH.MNALPKAKKEI);
			ONMANDCEJIA(MJCKAFAFJCH.LDIBLKGFJLG);
			DynamicGI.UpdateEnvironment();
		}
	}

	public static void CLPKAEHJFGL(SkySettings HCNLPFJCDPH, string LPCPLBPEAIK)
	{
		if (HCNLPFJCDPH != null)
		{
			RenderSettings.ambientSkyColor = HCNLPFJCDPH.skyColor;
			RenderSettings.ambientEquatorColor = HCNLPFJCDPH.equatorColor;
			RenderSettings.ambientGroundColor = HCNLPFJCDPH.groundColor;
			if (HJGFMDPGGBE(LPCPLBPEAIK, out var CKCGDOKAKCG) && CKCGDOKAKCG != null)
			{
				PCDGFJOGCEO(HCNLPFJCDPH, CKCGDOKAKCG);
			}
		}
	}

	private static void EJHPNGNOFEM(Vignette GGHNJGDBBDL)
	{
		if (!(GGHNJGDBBDL == null))
		{
			GGHNJGDBBDL.color.overrideState = true;
			GGHNJGDBBDL.intensity.overrideState = true;
			GGHNJGDBBDL.smoothness.overrideState = true;
		}
	}

	private static void LIBBODPANCD(JOMBPPCPFCB MFEGNJHOFCM, UnityEngine.Object IEELGIJIDAL, Action OIJLMOBCFBF)
	{
		KBNOLLKBIIA kBNOLLKBIIA = new KBNOLLKBIIA
		{
			KKGEHCPMFDC = IEELGIJIDAL,
			KCCFLHAEGFG = OIJLMOBCFBF,
			FDADICAIGDD = 1
		};
		AMFMOCHEFLB.Add(IEELGIJIDAL, kBNOLLKBIIA);
		BJCNMABHBLF.get_Item(MFEGNJHOFCM).Add(kBNOLLKBIIA);
	}

	private static void DDLCIJPDOED(CloudShadow NBPAKIIFFMI)
	{
		if (!(NBPAKIIFFMI == null))
		{
			NBPAKIIFFMI.cloudColor.overrideState = true;
		}
	}

	private static ColorAdjustmentsSettings DOPCIMFNEKA(ColorAdjustmentsSettings ACCGGGPIHAM, ColorAdjustmentsSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		ColorAdjustmentsSettings colorAdjustmentsSettings = new ColorAdjustmentsSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return colorAdjustmentsSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return BCFBJMFCAEO(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return BCFBJMFCAEO(ACCGGGPIHAM);
		}
		colorAdjustmentsSettings.contrast = Mathf.Lerp(ACCGGGPIHAM.contrast, FMDHHEJLPML.contrast, GIANBBJADPH);
		colorAdjustmentsSettings.saturation = Mathf.Lerp(ACCGGGPIHAM.saturation, FMDHHEJLPML.saturation, GIANBBJADPH);
		return colorAdjustmentsSettings;
	}

	private static bool IDMBNCNNMPC(Color ACCGGGPIHAM, Color FMDHHEJLPML)
	{
		float num = ACCGGGPIHAM.r - FMDHHEJLPML.r;
		float num2 = ACCGGGPIHAM.g - FMDHHEJLPML.g;
		float num3 = ACCGGGPIHAM.b - FMDHHEJLPML.b;
		float num4 = ACCGGGPIHAM.a - FMDHHEJLPML.a;
		return num * num + num2 * num2 + num3 * num3 + num4 * num4 > 1E-06f;
	}

	public static void CLPKAEHJFGL(SkySettings HCNLPFJCDPH)
	{
		CLPKAEHJFGL(HCNLPFJCDPH, null);
	}

	private static void MHDAHENEHLM(GameSceneSettings JLGHAFBMMJN, GameScene PHECHJACMGP)
	{
		if (JLGHAFBMMJN != null && !(PHECHJACMGP == null))
		{
			PHECHJACMGP.slopeLimit = Mathf.Clamp01(JLGHAFBMMJN.slopeLimit);
		}
	}

	public static bool KAGIJHOKDPC(out Volume NGIIIJKBPKB)
	{
		return KBNLFBNGPHE("_PostEffect", out NGIIIJKBPKB);
	}

	public static bool EMHPGOKECBC(GameSceneSettings IEELGIJIDAL)
	{
		return EMHPGOKECBC(IEELGIJIDAL, "_PostEffect");
	}

	public static bool KBNLFBNGPHE(string HMJBFGGCMLI, out Volume NGIIIJKBPKB)
	{
		NGIIIJKBPKB = null;
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find(HMJBFGGCMLI);
		if (gameObject == null)
		{
			return false;
		}
		NGIIIJKBPKB = gameObject.GetComponent<Volume>();
		return NGIIIJKBPKB != null;
	}

	public static void HNLBCMJHEBI(LightingSettings IOFINOLDIJM, List<Light> NAKDAADJGKN, List<Light> ODPGAGDPOBB, List<Light> COMMLEOLPFF, List<ReflectionProbe> GMCCEHLPGAF = null)
	{
		if (IOFINOLDIJM != null)
		{
			PHHCMOMPDIF(NAKDAADJGKN, IOFINOLDIJM.directionalLightOverrides);
			OGIPFOOLCAL(ODPGAGDPOBB, IOFINOLDIJM.spotLightOverrides, LightType.Spot);
			OGIPFOOLCAL(COMMLEOLPFF, IOFINOLDIJM.pointLightOverrides, LightType.Point);
			RenderSettings.ambientLight = IOFINOLDIJM.ambientColor;
			LGHKIPEHCFO(IOFINOLDIJM.reflectionProbeOverrides, GMCCEHLPGAF);
		}
	}

	private static void GAMAJMGLPEA(LODOPNNIDJC LIIAEDJDEMG, JOMBPPCPFCB MFEGNJHOFCM, string JKJFNILNEFH, string NPMNJDMJBIO, Material KOPOILMECKG, string KKINMKAMFIH, int NIBGJDPOPJH)
	{
		string text = ((KOPOILMECKG != null) ? KOPOILMECKG.GetInstanceID().ToString() : KKINMKAMFIH);
		string item = LIIAEDJDEMG.JOKHGFMKLHL.GetInstanceID() + "|" + NPMNJDMJBIO + "|" + text;
		if (MFEGNJHOFCM.NLIBLMHLAKJ.Add(item))
		{
			string text2 = ((KOPOILMECKG != null) ? KOPOILMECKG.name : KKINMKAMFIH);
			string text3 = ((KOPOILMECKG != null && KOPOILMECKG.shader != null) ? KOPOILMECKG.shader.name : "<无 Shader>");
			Debug.LogError("[DayNightWeather] 天气特效材质缺少 _AdditionalAlpha 和 _MainColor。\nPrefab=" + LIIAEDJDEMG.JOKHGFMKLHL.name + "\n节点=" + JKJFNILNEFH + "\n材质=" + text2 + "\nShader=" + text3 + "\n材质槽位=" + NIBGJDPOPJH, LIIAEDJDEMG.JOKHGFMKLHL);
		}
	}

	public static bool NCBNNDGFNOF(string HMJBFGGCMLI, out Renderer PIKMELFJMGI)
	{
		PIKMELFJMGI = null;
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find(HMJBFGGCMLI);
		if (gameObject == null)
		{
			return false;
		}
		PIKMELFJMGI = gameObject.GetComponent<Renderer>();
		return PIKMELFJMGI != null;
	}

	private static VolumeProfile BOPKEPIBBPA(Volume NGIIIJKBPKB)
	{
		if (NGIIIJKBPKB == null)
		{
			return null;
		}
		if (!Application.isPlaying)
		{
			return NGIIIJKBPKB.sharedProfile;
		}
		return NGIIIJKBPKB.profile;
	}

	public static void DDPGACLFKLB(JOMBPPCPFCB MFEGNJHOFCM, float IACBIFNKCPK)
	{
		if (MFEGNJHOFCM != null)
		{
			MFEGNJHOFCM.FIGGPLBALPL = Mathf.Clamp01(IACBIFNKCPK);
			CHDHEEKHGIF(MFEGNJHOFCM);
		}
	}

	private static void PHHCMOMPDIF(List<Light> FEIGMFNLENB, List<DirectionalLightOverride> HABODKHJOLD)
	{
		if (FEIGMFNLENB == null || HABODKHJOLD == null)
		{
			return;
		}
		int num = Mathf.Min(FEIGMFNLENB.Count, HABODKHJOLD.Count);
		for (int i = 0; i < num; i++)
		{
			Light light = FEIGMFNLENB.get_Item(i);
			DirectionalLightOverride directionalLightOverride = HABODKHJOLD.get_Item(i);
			if (!(light == null) && directionalLightOverride != null)
			{
				light.transform.localRotation = Quaternion.Euler(directionalLightOverride.rotationX, directionalLightOverride.rotationY, directionalLightOverride.rotationZ);
				light.color = directionalLightOverride.color;
				light.intensity = directionalLightOverride.intensity;
				light.shadowStrength = directionalLightOverride.shadowStrength;
			}
		}
	}

	private static ReflectionProbeSettings NBADHOOEAIP(ReflectionProbeSettings ACCGGGPIHAM, ReflectionProbeSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		ReflectionProbeSettings reflectionProbeSettings = new ReflectionProbeSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return reflectionProbeSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return HNHFNGEMIJP(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return HNHFNGEMIJP(ACCGGGPIHAM);
		}
		reflectionProbeSettings.mode = ((GIANBBJADPH < 0.5f) ? ACCGGGPIHAM.mode : FMDHHEJLPML.mode);
		reflectionProbeSettings.customCubemap = ((GIANBBJADPH < 0.5f) ? ACCGGGPIHAM.customCubemap : FMDHHEJLPML.customCubemap);
		reflectionProbeSettings.importance = Mathf.RoundToInt(Mathf.Lerp(ACCGGGPIHAM.importance, FMDHHEJLPML.importance, GIANBBJADPH));
		reflectionProbeSettings.intensity = Mathf.Lerp(ACCGGGPIHAM.intensity, FMDHHEJLPML.intensity, GIANBBJADPH);
		return reflectionProbeSettings;
	}

	private static void PALBMJLHCNE(VignetteSettings FEJNILNCPEL, VignetteSettings BHPNAHLMIHE, float GIANBBJADPH, Vignette GGHNJGDBBDL)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			BGHNHCAGCHM(FEJNILNCPEL ?? BHPNAHLMIHE, GGHNJGDBBDL);
		}
		else if (!(GGHNJGDBBDL == null))
		{
			EJHPNGNOFEM(GGHNJGDBBDL);
			float num = Mathf.Lerp(FEJNILNCPEL.intensity, BHPNAHLMIHE.intensity, GIANBBJADPH);
			GGHNJGDBBDL.active = num > 0f;
			GGHNJGDBBDL.color.value = Color.Lerp(FEJNILNCPEL.color, BHPNAHLMIHE.color, GIANBBJADPH);
			GGHNJGDBBDL.intensity.value = Mathf.Clamp01(num);
			GGHNJGDBBDL.smoothness.value = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.smoothness, BHPNAHLMIHE.smoothness, GIANBBJADPH), 0.01f, 1f);
		}
	}

	private static List<AuxiliaryLightOverride> MGIHKOIFDMF(List<AuxiliaryLightOverride> ACCGGGPIHAM, List<AuxiliaryLightOverride> FMDHHEJLPML, float GIANBBJADPH)
	{
		int num = Mathf.Max(ACCGGGPIHAM?.Count ?? 0, FMDHHEJLPML?.Count ?? 0);
		List<AuxiliaryLightOverride> list = new List<AuxiliaryLightOverride>(num);
		for (int i = 0; i < num; i++)
		{
			AuxiliaryLightOverride aCCGGGPIHAM = ((ACCGGGPIHAM != null && i < ACCGGGPIHAM.Count) ? ACCGGGPIHAM.get_Item(i) : null);
			AuxiliaryLightOverride fMDHHEJLPML = ((FMDHHEJLPML != null && i < FMDHHEJLPML.Count) ? FMDHHEJLPML.get_Item(i) : null);
			list.Add(KMLEFDKGGNM(aCCGGGPIHAM, fMDHHEJLPML, GIANBBJADPH));
		}
		return list;
	}

	public static bool DOHGKBPNPAL(out Vignette GGHNJGDBBDL)
	{
		return DOHGKBPNPAL("_PostEffect", out GGHNJGDBBDL);
	}

	public static bool GMOBDHNFPJG(out ColorAdjustments FIKPLDOHGLF)
	{
		return GMOBDHNFPJG("_PostEffect", out FIKPLDOHGLF);
	}

	private static void EJIMKOKOKAK(GHPPOHJDNIK IEELGIJIDAL, WeatherMaterialOverride FEJNILNCPEL, WeatherMaterialOverride BHPNAHLMIHE, float GIANBBJADPH)
	{
		if (IEELGIJIDAL.MNCALEMADHL)
		{
			Color value = Color.Lerp(FEJNILNCPEL.albedoColor, BHPNAHLMIHE.albedoColor, GIANBBJADPH);
			IEELGIJIDAL.GBHHJDCNCLH.SetColor(IEELGIJIDAL.LNBCBCLOOIM, value);
		}
		if (IEELGIJIDAL.ODDDDKIFMAG)
		{
			Color value2 = Color.Lerp(FEJNILNCPEL.emissionColor, BHPNAHLMIHE.emissionColor, GIANBBJADPH);
			IEELGIJIDAL.GBHHJDCNCLH.SetColor(IEELGIJIDAL.DMGABIMGNLI, value2);
		}
	}

	private static void APEJKOFNOKM(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.KGPMCKJFOCD = GMOBDHNFPJG(out var FIKPLDOHGLF) && FIKPLDOHGLF != null;
			if (MJCKAFAFJCH.KGPMCKJFOCD)
			{
				MJCKAFAFJCH.NFPBOFHFGIM = FIKPLDOHGLF.contrast.value;
				MJCKAFAFJCH.AOELEPAEPBH = FIKPLDOHGLF.saturation.value;
			}
		}
	}

	public static void FGFAMBECKLC(WeatherFxSettings FEJNILNCPEL, WeatherFxSettings BHPNAHLMIHE, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (MFEGNJHOFCM != null)
		{
			GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
			HashSet<string> iPHPEJCLBBD = MFEGNJHOFCM.IPHPEJCLBBD;
			iPHPEJCLBBD.Clear();
			GLLKPHNOPJL(FEJNILNCPEL?.fxItems, BHPNAHLMIHE?.fxItems, GIANBBJADPH, FEJNILNCPEL != null, PAKDFHDECHM: false, MFEGNJHOFCM, iPHPEJCLBBD);
			GLLKPHNOPJL(FEJNILNCPEL?.indoorFxItems, BHPNAHLMIHE?.indoorFxItems, GIANBBJADPH, FEJNILNCPEL != null, PAKDFHDECHM: true, MFEGNJHOFCM, iPHPEJCLBBD);
			KNJBEKPJCDB(MFEGNJHOFCM, iPHPEJCLBBD);
		}
	}

	private static void KAMCDMGMHAN(LODOPNNIDJC LIIAEDJDEMG, float HKBKMKOIBMD)
	{
		for (int i = 0; i < LIIAEDJDEMG.BDICEIBBLNJ.Count; i++)
		{
			JKFIHFLFBAK jKFIHFLFBAK = LIIAEDJDEMG.BDICEIBBLNJ.get_Item(i);
			if (jKFIHFLFBAK != null && !(jKFIHFLFBAK.GBHHJDCNCLH == null))
			{
				if (jKFIHFLFBAK.DLLAMGPHCEE == BDIDGBGOPCH.MainColorAlpha)
				{
					Color gKGDOENGCCD = jKFIHFLFBAK.GKGDOENGCCD;
					gKGDOENGCCD.a = jKFIHFLFBAK.GKGDOENGCCD.a * HKBKMKOIBMD;
					jKFIHFLFBAK.GBHHJDCNCLH.SetColor(jKFIHFLFBAK.DJNFPLOFLIE, gKGDOENGCCD);
				}
				else
				{
					jKFIHFLFBAK.GBHHJDCNCLH.SetFloat(jKFIHFLFBAK.DJNFPLOFLIE, jKFIHFLFBAK.BJAANNLJNDF * HKBKMKOIBMD);
				}
			}
		}
	}

	private static void LNOOFACPNHP(ShadowsMidtonesHighlightsSettings FEJNILNCPEL, ShadowsMidtonesHighlightsSettings BHPNAHLMIHE, float GIANBBJADPH, ShadowsMidtonesHighlights EBABEJOFHHJ)
	{
		if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
		{
			AEHBBNPMCKM(FEJNILNCPEL ?? BHPNAHLMIHE, EBABEJOFHHJ);
		}
		else if (!(EBABEJOFHHJ == null))
		{
			LFDHHLDGMJM(EBABEJOFHHJ, FEJNILNCPEL.shadowsOverride || BHPNAHLMIHE.shadowsOverride, FEJNILNCPEL.midtonesOverride || BHPNAHLMIHE.midtonesOverride, FEJNILNCPEL.highlightsOverride || BHPNAHLMIHE.highlightsOverride);
			EBABEJOFHHJ.shadows.value = Vector4.Lerp(FEJNILNCPEL.shadows, BHPNAHLMIHE.shadows, GIANBBJADPH);
			EBABEJOFHHJ.midtones.value = Vector4.Lerp(FEJNILNCPEL.midtones, BHPNAHLMIHE.midtones, GIANBBJADPH);
			EBABEJOFHHJ.highlights.value = Vector4.Lerp(FEJNILNCPEL.highlights, BHPNAHLMIHE.highlights, GIANBBJADPH);
		}
	}

	private static void MLHCAIOMKPJ(SkySettings FEJNILNCPEL, SkySettings BHPNAHLMIHE, float GIANBBJADPH, GFForSkyboxPanoramic CKCGDOKAKCG)
	{
		if (!(CKCGDOKAKCG == null))
		{
			if (FEJNILNCPEL == null || BHPNAHLMIHE == null)
			{
				PCDGFJOGCEO(FEJNILNCPEL ?? BHPNAHLMIHE, CKCGDOKAKCG);
				return;
			}
			Vector2 vector = Vector2.Lerp(FEJNILNCPEL.fogAngleFade, BHPNAHLMIHE.fogAngleFade, GIANBBJADPH);
			CKCGDOKAKCG.FogAngleFade = new Vector2(Mathf.Clamp(vector.x, -1f, 1f), Mathf.Clamp(vector.y, -1f, 1f));
			CKCGDOKAKCG.FogColor = Color.Lerp(FEJNILNCPEL.fogColor, BHPNAHLMIHE.fogColor, GIANBBJADPH);
			CKCGDOKAKCG._Tint = Color.Lerp(FEJNILNCPEL.tint, BHPNAHLMIHE.tint, GIANBBJADPH);
			CKCGDOKAKCG._Exposure = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.exposure, BHPNAHLMIHE.exposure, GIANBBJADPH), 0f, 8f);
			CKCGDOKAKCG._Saturation = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.saturation, BHPNAHLMIHE.saturation, GIANBBJADPH), -1f, 1f);
			CKCGDOKAKCG._Contrast = Mathf.Clamp(Mathf.Lerp(FEJNILNCPEL.contrast, BHPNAHLMIHE.contrast, GIANBBJADPH), -1f, 1f);
			CKCGDOKAKCG.MNEKCHKEIJP();
		}
	}

	public static bool CBDPOPLNOKI(ExponentialHeightFogSettings IEELGIJIDAL)
	{
		return CBDPOPLNOKI(IEELGIJIDAL, "_PostEffect");
	}

	private static void INLDPCLKOGF(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.DCMPOJLIFNA)
		{
			WeatherManager pEHPFJJBHIH = MJCKAFAFJCH.PEHPFJJBHIH;
			if (!(pEHPFJJBHIH == null))
			{
				pEHPFJJBHIH.IFININAEECF(MJCKAFAFJCH.ANLAMJLHMDL);
			}
		}
	}

	private static void OBNKFKBMFEA(WeatherFxSettings FEJNILNCPEL, WeatherFxSettings BHPNAHLMIHE, float GIANBBJADPH, JOMBPPCPFCB MFEGNJHOFCM)
	{
		CNPEDFJOKNP(FEJNILNCPEL, BHPNAHLMIHE, GIANBBJADPH, MFEGNJHOFCM);
	}

	private static DirectionalLightOverride NFIMLFPIDPJ(DirectionalLightOverride ACCGGGPIHAM, DirectionalLightOverride FMDHHEJLPML, float GIANBBJADPH)
	{
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return new DirectionalLightOverride();
		}
		if (ACCGGGPIHAM == null)
		{
			return IALKKNDHOBI(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return IALKKNDHOBI(ACCGGGPIHAM);
		}
		return new DirectionalLightOverride
		{
			rotationX = Mathf.LerpAngle(ACCGGGPIHAM.rotationX, FMDHHEJLPML.rotationX, GIANBBJADPH),
			rotationY = Mathf.LerpAngle(ACCGGGPIHAM.rotationY, FMDHHEJLPML.rotationY, GIANBBJADPH),
			rotationZ = Mathf.LerpAngle(ACCGGGPIHAM.rotationZ, FMDHHEJLPML.rotationZ, GIANBBJADPH),
			color = Color.Lerp(ACCGGGPIHAM.color, FMDHHEJLPML.color, GIANBBJADPH),
			intensity = Mathf.Lerp(ACCGGGPIHAM.intensity, FMDHHEJLPML.intensity, GIANBBJADPH),
			shadowStrength = Mathf.Lerp(ACCGGGPIHAM.shadowStrength, FMDHHEJLPML.shadowStrength, GIANBBJADPH)
		};
	}

	private static void KFBCOJGMFDP(ReflectionProbeSettings JLGHAFBMMJN, ReflectionProbe FCDKIJEAMOF)
	{
		if (JLGHAFBMMJN != null && !(FCDKIJEAMOF == null))
		{
			ReflectionProbeMode reflectionProbeMode = (FCDKIJEAMOF.mode = KCEKEKIHPFC(JLGHAFBMMJN.mode));
			if (reflectionProbeMode == ReflectionProbeMode.Custom)
			{
				FCDKIJEAMOF.customBakedTexture = JLGHAFBMMJN.customCubemap;
			}
			FCDKIJEAMOF.importance = Mathf.Max(0, JLGHAFBMMJN.importance);
			FCDKIJEAMOF.intensity = Mathf.Max(0f, JLGHAFBMMJN.intensity);
		}
	}

	private static ShadowsMidtonesHighlightsSettings EKMHEMEJGHN(ShadowsMidtonesHighlightsSettings ACCGGGPIHAM, ShadowsMidtonesHighlightsSettings FMDHHEJLPML, float GIANBBJADPH)
	{
		ShadowsMidtonesHighlightsSettings shadowsMidtonesHighlightsSettings = new ShadowsMidtonesHighlightsSettings();
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return shadowsMidtonesHighlightsSettings;
		}
		if (ACCGGGPIHAM == null)
		{
			return EHOGHEOLOJO(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return EHOGHEOLOJO(ACCGGGPIHAM);
		}
		shadowsMidtonesHighlightsSettings.shadows = Vector4.Lerp(ACCGGGPIHAM.shadows, FMDHHEJLPML.shadows, GIANBBJADPH);
		shadowsMidtonesHighlightsSettings.midtones = Vector4.Lerp(ACCGGGPIHAM.midtones, FMDHHEJLPML.midtones, GIANBBJADPH);
		shadowsMidtonesHighlightsSettings.highlights = Vector4.Lerp(ACCGGGPIHAM.highlights, FMDHHEJLPML.highlights, GIANBBJADPH);
		return shadowsMidtonesHighlightsSettings;
	}

	private static Transform PDIBHDGFJGP()
	{
		Transform transform = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.DIMLPEDMIBI?.FMFKPIGFEJD;
		if (transform != null)
		{
			return transform;
		}
		GameObject gameObject = ((DarKovGameRoot.Ins != null) ? DarKovGameRoot.Ins.PlayerRoot : null);
		if (gameObject != null)
		{
			return gameObject.transform;
		}
		return JMEDDOLILIL("WeatherFxPreviewPlayerRoot");
	}

	private static void COBNANIBADA(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.KBLNCNAKDOG && OHAOIDIOGKK(out var PJCMJIICHCK) && !(PJCMJIICHCK == null))
		{
			PJCMJIICHCK.LinearFogColor.value = MJCKAFAFJCH.AJOEOEINALI;
			PJCMJIICHCK.LinearFogStart.value = MJCKAFAFJCH.PLIBMJOHBFE;
			PJCMJIICHCK.LinearFogEnd.value = MJCKAFAFJCH.CECDGPCGGDF;
			PJCMJIICHCK.FogDensity.value = MJCKAFAFJCH.LBODLMAKMOI;
			PJCMJIICHCK.FogHeight.value = MJCKAFAFJCH.GLJNLGMJPDI;
			PJCMJIICHCK.FogInScatteringColor.value = MJCKAFAFJCH.AMEMOBBOBDD;
			PJCMJIICHCK.FogStartDistance.value = MJCKAFAFJCH.CODIIPOOCHN;
			PJCMJIICHCK.active = PJCMJIICHCK.LinearFogEnabled.value || PJCMJIICHCK.FogDensity.value > 0f;
		}
	}

	public static bool HJGFMDPGGBE(out GFForSkyboxPanoramic CKCGDOKAKCG)
	{
		return HJGFMDPGGBE("Skybox-Panoramic Light", out CKCGDOKAKCG);
	}

	private static void JNHJKFHCJKN(ColorLookupSettings JLGHAFBMMJN, ColorLookup FMCPEALPHOO)
	{
		if (JLGHAFBMMJN != null && !(FMCPEALPHOO == null))
		{
			OBGDKFJABAK(FMCPEALPHOO);
			FMCPEALPHOO.texture.value = JLGHAFBMMJN.texture;
			FMCPEALPHOO.contribution.value = Mathf.Clamp01(JLGHAFBMMJN.contribution);
		}
	}

	public static void EGGMLHNOKGL(JOMBPPCPFCB MFEGNJHOFCM)
	{
		if (MFEGNJHOFCM != null && MFEGNJHOFCM.FLAHNAIENDL != null)
		{
			for (int num = MFEGNJHOFCM.FLAHNAIENDL.Count - 1; num >= 0; num--)
			{
				AHPBFLMHMMC(MFEGNJHOFCM.FLAHNAIENDL.get_Item(num));
			}
			MFEGNJHOFCM.FLAHNAIENDL.Clear();
		}
	}

	private static void APHGLKLCJGF(List<SharedAuxiliaryLightDefinition> PEPILPLKKOG, List<DirectionalLightOverride> HABODKHJOLD)
	{
		if (PEPILPLKKOG == null || HABODKHJOLD == null)
		{
			return;
		}
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			SharedAuxiliaryLightDefinition sharedAuxiliaryLightDefinition = PEPILPLKKOG.get_Item(i);
			if (sharedAuxiliaryLightDefinition == null || string.IsNullOrEmpty(sharedAuxiliaryLightDefinition.lightHierarchyPath))
			{
				continue;
			}
			Light light = IDIOBLICJAF(sharedAuxiliaryLightDefinition.lightHierarchyPath);
			if (!(light == null))
			{
				DirectionalLightOverride directionalLightOverride = ((i < HABODKHJOLD.Count) ? HABODKHJOLD.get_Item(i) : null);
				if (directionalLightOverride != null)
				{
					light.transform.localRotation = Quaternion.Euler(directionalLightOverride.rotationX, directionalLightOverride.rotationY, directionalLightOverride.rotationZ);
					light.color = directionalLightOverride.color;
					light.intensity = directionalLightOverride.intensity;
					light.shadowStrength = directionalLightOverride.shadowStrength;
				}
			}
		}
	}

	private static WeatherFxSettings LMECAJKDCEG(WeatherFxSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		WeatherFxSettings weatherFxSettings = new WeatherFxSettings();
		weatherFxSettings.fxPrefab = IMJEPJKHLDA.fxPrefab;
		weatherFxSettings.rainAmount = IMJEPJKHLDA.rainAmount;
		weatherFxSettings.snowAmount = IMJEPJKHLDA.snowAmount;
		weatherFxSettings.wetness = IMJEPJKHLDA.wetness;
		weatherFxSettings.windStrength = IMJEPJKHLDA.windStrength;
		weatherFxSettings.fxItems = new List<WeatherFxItemSettings>();
		if (IMJEPJKHLDA.fxItems != null)
		{
			for (int i = 0; i < IMJEPJKHLDA.fxItems.Count; i++)
			{
				weatherFxSettings.fxItems.Add(ANIEPLKCCEF(IMJEPJKHLDA.fxItems.get_Item(i)));
			}
		}
		weatherFxSettings.particleLightOverrides = DHGGFBCDMJP(IMJEPJKHLDA.particleLightOverrides);
		weatherFxSettings.indoorFxItems = new List<WeatherFxItemSettings>();
		if (IMJEPJKHLDA.indoorFxItems != null)
		{
			for (int j = 0; j < IMJEPJKHLDA.indoorFxItems.Count; j++)
			{
				weatherFxSettings.indoorFxItems.Add(ANIEPLKCCEF(IMJEPJKHLDA.indoorFxItems.get_Item(j)));
			}
		}
		return weatherFxSettings;
	}

	private static void JAHLGHHDCPC(Animator JODIKCJCEIP, string BJJOMCGHLOM, int MOOIAKONNFG, float IKALFBEIPAJ)
	{
		if (!(JODIKCJCEIP == null) && !string.IsNullOrEmpty(BJJOMCGHLOM))
		{
			if (IKALFBEIPAJ > 0f)
			{
				JODIKCJCEIP.CrossFade(BJJOMCGHLOM, IKALFBEIPAJ, MOOIAKONNFG, 0f);
			}
			else
			{
				JODIKCJCEIP.Play(BJJOMCGHLOM, MOOIAKONNFG, 0f);
			}
		}
	}

	private static AuxiliaryLightOverride KMLEFDKGGNM(AuxiliaryLightOverride ACCGGGPIHAM, AuxiliaryLightOverride FMDHHEJLPML, float GIANBBJADPH)
	{
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return new AuxiliaryLightOverride();
		}
		if (ACCGGGPIHAM == null)
		{
			return LKOOGHOOPBL(FMDHHEJLPML);
		}
		if (FMDHHEJLPML == null)
		{
			return LKOOGHOOPBL(ACCGGGPIHAM);
		}
		return new AuxiliaryLightOverride
		{
			color = Color.Lerp(ACCGGGPIHAM.color, FMDHHEJLPML.color, GIANBBJADPH),
			intensity = Mathf.Lerp(ACCGGGPIHAM.intensity, FMDHHEJLPML.intensity, GIANBBJADPH)
		};
	}

	private static void MIHAECFIIDM(JOMBPPCPFCB MFEGNJHOFCM)
	{
		OHNCFLGHGCL CS_0024_003C_003E8__locals28 = new OHNCFLGHGCL();
		CS_0024_003C_003E8__locals28.sky = MFEGNJHOFCM.CKCGDOKAKCG;
		if (!PAPGCLMIOLC(MFEGNJHOFCM, CS_0024_003C_003E8__locals28.sky))
		{
			return;
		}
		CS_0024_003C_003E8__locals28.fogAngle = CS_0024_003C_003E8__locals28.sky.FogAngleFade;
		CS_0024_003C_003E8__locals28.fogColor = CS_0024_003C_003E8__locals28.sky.FogColor;
		CS_0024_003C_003E8__locals28.tint = CS_0024_003C_003E8__locals28.sky._Tint;
		CS_0024_003C_003E8__locals28.exposure = CS_0024_003C_003E8__locals28.sky._Exposure;
		CS_0024_003C_003E8__locals28.saturation = CS_0024_003C_003E8__locals28.sky._Saturation;
		CS_0024_003C_003E8__locals28.contrast = CS_0024_003C_003E8__locals28.sky._Contrast;
		LIBBODPANCD(MFEGNJHOFCM, CS_0024_003C_003E8__locals28.sky, () =>
		{
			if (!(CS_0024_003C_003E8__locals28.sky == null))
			{
				CS_0024_003C_003E8__locals28.sky.FogAngleFade = CS_0024_003C_003E8__locals28.fogAngle;
				CS_0024_003C_003E8__locals28.sky.FogColor = CS_0024_003C_003E8__locals28.fogColor;
				CS_0024_003C_003E8__locals28.sky._Tint = CS_0024_003C_003E8__locals28.tint;
				CS_0024_003C_003E8__locals28.sky._Exposure = CS_0024_003C_003E8__locals28.exposure;
				CS_0024_003C_003E8__locals28.sky._Saturation = CS_0024_003C_003E8__locals28.saturation;
				CS_0024_003C_003E8__locals28.sky._Contrast = CS_0024_003C_003E8__locals28.contrast;
			}
		});
	}

	private static void LAPCICICIAJ(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null && MJCKAFAFJCH.DBNMEJEDGKA)
		{
			GFForSkyboxPanoramic cKCGDOKAKCG = MJCKAFAFJCH.CKCGDOKAKCG;
			if (!(cKCGDOKAKCG == null))
			{
				cKCGDOKAKCG.FogAngleFade = MJCKAFAFJCH.MDLLJNHPCKD;
				cKCGDOKAKCG.FogColor = MJCKAFAFJCH.DOHPDKNJOBM;
				cKCGDOKAKCG._Tint = MJCKAFAFJCH.NEIEHEIIGJN;
				cKCGDOKAKCG._Exposure = MJCKAFAFJCH.OKBCHCDEMHA;
				cKCGDOKAKCG._Saturation = MJCKAFAFJCH.GLEGPKOMFBH;
				cKCGDOKAKCG._Contrast = MJCKAFAFJCH.BNLLLFENDBP;
				cKCGDOKAKCG.MNEKCHKEIJP();
			}
		}
	}

	private static string DJALFMFOMGG(WeatherFxItemSettings OIAPNLFMIFI, int JFDBEBMJNEE)
	{
		int num = ((OIAPNLFMIFI != null && OIAPNLFMIFI.fxPrefab != null) ? OIAPNLFMIFI.fxPrefab.GetInstanceID() : 0);
		int num2 = (int)(OIAPNLFMIFI?.bindingType ?? DNKEGLJECOH.Camera);
		string text = ((OIAPNLFMIFI != null) ? OIAPNLFMIFI.displayName : string.Empty);
		return num2 + "|" + num + "|" + JFDBEBMJNEE + "|" + text;
	}

	private static void OGKLJKHFLJF(MADJJJILHDA MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH != null)
		{
			MJCKAFAFJCH.KBLNCNAKDOG = OHAOIDIOGKK(out var PJCMJIICHCK) && PJCMJIICHCK != null;
			if (MJCKAFAFJCH.KBLNCNAKDOG)
			{
				MJCKAFAFJCH.AJOEOEINALI = PJCMJIICHCK.LinearFogColor.value;
				MJCKAFAFJCH.PLIBMJOHBFE = PJCMJIICHCK.LinearFogStart.value;
				MJCKAFAFJCH.CECDGPCGGDF = PJCMJIICHCK.LinearFogEnd.value;
				MJCKAFAFJCH.LBODLMAKMOI = PJCMJIICHCK.FogDensity.value;
				MJCKAFAFJCH.GLJNLGMJPDI = PJCMJIICHCK.FogHeight.value;
				MJCKAFAFJCH.AMEMOBBOBDD = PJCMJIICHCK.FogInScatteringColor.value;
				MJCKAFAFJCH.CODIIPOOCHN = PJCMJIICHCK.FogStartDistance.value;
			}
		}
	}

	private static ExponentialHeightFogSettings OBLJADBBJJJ(ExponentialHeightFogSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return JsonUtility.FromJson<ExponentialHeightFogSettings>(JsonUtility.ToJson(IMJEPJKHLDA));
	}

	private static void IJIONEELOOH(SkySettings HCNLPFJCDPH)
	{
		if (HCNLPFJCDPH != null)
		{
			RenderSettings.ambientSkyColor = HCNLPFJCDPH.skyColor;
			RenderSettings.ambientEquatorColor = HCNLPFJCDPH.equatorColor;
			RenderSettings.ambientGroundColor = HCNLPFJCDPH.groundColor;
		}
	}

	private static void CLJGBCELADM(List<SharedReflectionProbeDefinition> PEPILPLKKOG, List<ReflectionProbeSettings> JLGHAFBMMJN)
	{
		if (PEPILPLKKOG == null)
		{
			return;
		}
		for (int i = 0; i < PEPILPLKKOG.Count; i++)
		{
			SharedReflectionProbeDefinition sharedReflectionProbeDefinition = PEPILPLKKOG.get_Item(i);
			if (sharedReflectionProbeDefinition != null && !string.IsNullOrEmpty(sharedReflectionProbeDefinition.probeHierarchyPath))
			{
				ReflectionProbe fCDKIJEAMOF = ((JOOOGECBJCH(sharedReflectionProbeDefinition.probeHierarchyPath, out var PJIBLJBPEAO) && PJIBLJBPEAO != null) ? PJIBLJBPEAO.GetComponent<ReflectionProbe>() : null);
				KFBCOJGMFDP((JLGHAFBMMJN != null && i < JLGHAFBMMJN.Count) ? JLGHAFBMMJN.get_Item(i) : null, fCDKIJEAMOF);
			}
		}
	}

	private static ColorLookupSettings BMHNADKCKKO(ColorLookupSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new ColorLookupSettings
		{
			texture = IMJEPJKHLDA.texture,
			contribution = IMJEPJKHLDA.contribution
		};
	}

	public static bool OHAOIDIOGKK(string ENHCJFBDMPC, out ExponentialHeightFog PJCMJIICHCK)
	{
		PJCMJIICHCK = null;
		if (!KBNLFBNGPHE(ENHCJFBDMPC, out var NGIIIJKBPKB) || NGIIIJKBPKB == null)
		{
			return false;
		}
		VolumeProfile volumeProfile = BOPKEPIBBPA(NGIIIJKBPKB);
		if (volumeProfile == null)
		{
			return false;
		}
		if (volumeProfile.TryGet<ExponentialHeightFog>(out PJCMJIICHCK))
		{
			return PJCMJIICHCK != null;
		}
		return false;
	}

	private static ShadowsMidtonesHighlightsSettings EHOGHEOLOJO(ShadowsMidtonesHighlightsSettings IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			return null;
		}
		return new ShadowsMidtonesHighlightsSettings
		{
			shadows = IMJEPJKHLDA.shadows,
			midtones = IMJEPJKHLDA.midtones,
			highlights = IMJEPJKHLDA.highlights
		};
	}

	private static Transform LJJFDLLEBGF(LODOPNNIDJC LIIAEDJDEMG, Transform NMHIDLMLBHE, out string JKJFNILNEFH, out string NPMNJDMJBIO)
	{
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		Transform transform = NMHIDLMLBHE;
		while (transform != null && transform != LIIAEDJDEMG.BJNGHCLFJAL.transform)
		{
			list.Add(transform.name);
			list2.Add(transform.GetSiblingIndex());
			transform = transform.parent;
		}
		list.Reverse();
		list2.Reverse();
		JKJFNILNEFH = ((list.Count > 0) ? string.Join("/", list) : "<根节点>");
		NPMNJDMJBIO = string.Join("/", list2);
		Transform transform2 = LIIAEDJDEMG.JOKHGFMKLHL.transform;
		for (int i = 0; i < list2.Count; i++)
		{
			int num = list2.get_Item(i);
			if (num >= transform2.childCount)
			{
				return null;
			}
			transform2 = transform2.GetChild(num);
		}
		return transform2;
	}

	private static void ONMANDCEJIA(List<IKHBFLEKPOG> CMJFNLIMDJC)
	{
		if (CMJFNLIMDJC == null)
		{
			return;
		}
		for (int i = 0; i < CMJFNLIMDJC.Count; i++)
		{
			IKHBFLEKPOG iKHBFLEKPOG = CMJFNLIMDJC.get_Item(i);
			if (iKHBFLEKPOG != null && !(iKHBFLEKPOG.FKCOPCFIADP == null))
			{
				ParticleSystem.MainModule main = iKHBFLEKPOG.FKCOPCFIADP.main;
				main.startColor = iKHBFLEKPOG.OCCJMNNAOPJ;
			}
		}
	}

	private static void MILBIPCJDDO(List<ReflectionProbeSettings> FEJNILNCPEL, List<ReflectionProbeSettings> BHPNAHLMIHE, float GIANBBJADPH, List<ReflectionProbe> PFILAKADPBF)
	{
		if (PFILAKADPBF != null)
		{
			int num = FEJNILNCPEL?.Count ?? 0;
			int num2 = BHPNAHLMIHE?.Count ?? 0;
			for (int i = 0; i < PFILAKADPBF.Count; i++)
			{
				ReflectionProbeSettings fEJNILNCPEL = ((i < num) ? FEJNILNCPEL.get_Item(i) : null);
				ReflectionProbeSettings bHPNAHLMIHE = ((i < num2) ? BHPNAHLMIHE.get_Item(i) : null);
				KFBCOJGMFDP(fEJNILNCPEL, bHPNAHLMIHE, GIANBBJADPH, PFILAKADPBF.get_Item(i));
			}
		}
	}

	private static void KEJNPFIGEBD(GrassSettings JLGHAFBMMJN, GLC_Controller OINGEAGOEFI)
	{
		if (JLGHAFBMMJN != null && !(OINGEAGOEFI == null) && !(OINGEAGOEFI.Data == null))
		{
			GLC_Data data = OINGEAGOEFI.Data;
			data.BakedLightStrength = Mathf.Clamp(JLGHAFBMMJN.BakedLightStrength, 0f, 2f);
			data.BakedLightSaturation = Mathf.Clamp01(JLGHAFBMMJN.BakedLightSaturation);
			data.ShadowBoost = Mathf.Clamp(JLGHAFBMMJN.ShadowBoost, 0f, 2f);
			data.ShadowBoostColorInfluence = Mathf.Clamp01(JLGHAFBMMJN.ShadowBoostColorInfluence);
			data.LowFreqAlbedoBlend = Mathf.Clamp01(JLGHAFBMMJN.LowFreqAlbedoBlend);
			data.ContactAOStrength = Mathf.Clamp(JLGHAFBMMJN.ContactAOStrength, 0f, 2f);
			OINGEAGOEFI.AHHGINJEBIL();
		}
	}
}
