using System;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CommonFrameWork;
using LogEngine;
using MICASDK;
using UnityEngine;

public class KBEBLHEANKM : CICBDNJLIBA
{
	public delegate void FAOLKKCBCBI(object MPKNKOHEBDC);

	public static int LCGIJANGKPM = DHEOCPONLHG.PPOMFPJJPFJ("Ignore Raycast");

	public static int MFOGGPNOFLM = DHEOCPONLHG.PPOMFPJJPFJ("Cover");

	public static int JMFLNCCFENO = DHEOCPONLHG.PPOMFPJJPFJ("Default");

	public static int KADPELEIJMG = DHEOCPONLHG.PPOMFPJJPFJ("Water");

	public static int AKMOFLDCHOE = DHEOCPONLHG.PPOMFPJJPFJ("UI");

	public static int ALLDNHAAGKK = DHEOCPONLHG.PPOMFPJJPFJ("TransparentFX");

	public static int EPIMNDFOBJG = DHEOCPONLHG.PPOMFPJJPFJ("Ground");

	public static int HNPNBGMMHPI = DHEOCPONLHG.PPOMFPJJPFJ("MapPoint");

	public static int OJHHBLEJCJG = DHEOCPONLHG.PPOMFPJJPFJ("HighLandForShow");

	public static int HFBHJCMDEBI = DHEOCPONLHG.PPOMFPJJPFJ("Friend");

	public static int EKCHDEJJGGA = DHEOCPONLHG.PPOMFPJJPFJ("Enemy");

	public static int BKPIPMMIKKK = DHEOCPONLHG.PPOMFPJJPFJ("Summon");

	public static int CBJDKPMKFCI = DHEOCPONLHG.PPOMFPJJPFJ("Environment");

	public static int ACOOEENMFPF = DHEOCPONLHG.PPOMFPJJPFJ("SkillRange");

	public static int DMJGHMNCFKN = DHEOCPONLHG.PPOMFPJJPFJ("MirrorObject");

	public static int GDFHLAADJHN = DHEOCPONLHG.PPOMFPJJPFJ("TransparentEnvironment");

	public static int DACEOKOGHOD = DHEOCPONLHG.PPOMFPJJPFJ("TransparentHighEnvironment");

	public static int KPDAGMPMJAM = DHEOCPONLHG.PPOMFPJJPFJ("DynamicEnvironment");

	public static int FPNKAKCJJOI = DHEOCPONLHG.PPOMFPJJPFJ("3DUI");

	public static int HAPHCEENDBO = DHEOCPONLHG.PPOMFPJJPFJ("TargetPicker");

	public static int CPKNJKFCCCL = DHEOCPONLHG.PPOMFPJJPFJ("SkillSelecte");

	public static string GNPAEMMGBGP = "Ground";

	public static int FEMKKEEHJNJ = DHEOCPONLHG.PPOMFPJJPFJ("Hit");

	public static int HICMEDNOCNN = DHEOCPONLHG.PPOMFPJJPFJ("Ragdoll");

	public static int FMNGMMCJEMC = DHEOCPONLHG.PPOMFPJJPFJ("DarkItem");

	public static int KAGANPKMELA = DHEOCPONLHG.PPOMFPJJPFJ("VictoryPerfomance");

	public static Collider[] DFJGEJEAIEB = new Collider[512];

	public static RaycastHit[] LBLMIENIEDM = new RaycastHit[256];

	public static float DMABJIMCPGK = 0.01f;

	public static float FDAGBEFEOBG = 0.01f;

	public static float BLJOMCNOAHG = 0.1f;

	public static float CAEDJJCOIMP = 2f;

	private static int GPMFGLBHNHJ = 0;

	private static float ICCEDAJBDDG = 0f;

	private const int HFAJJDGIABF = 100;

	private const int KPBJKDLJKDE = 50;

	private const double DDDJFIGFEEC = 0.1;

	private const int PDKBEOEBAME = 40;

	private const int APHCPPNODOO = 1;

	private static System.Random BGGAHBNFLLI = new System.Random((int)(DateTime.Now.Ticks / 10000));

	private static AppsflyerScript FDKLNFAKDKJ;

	public static void EJOPADEPLCH(byte[] CBGJPGEAHKH, string EFBNCCHMFCE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_0008: Unknown opcode: 0xEA*/;
		}
		/*Error near IL_0017: Read out of bounds.*/;
	}

	public static int DFGFIEMOIFN()
	{
		return (1 << EKCHDEJJGGA) | (1 << HFBHJCMDEBI) | (1 << EPIMNDFOBJG);
	}

	public static uint FCOPNNLAKLG(uint MDLJCPCEJCM)
	{
		return (MDLJCPCEJCM & 0xFF00) >> 8;
	}

	public static bool JMCMDBIOGOP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static int JJEPCOPKKDC()
	{
		return (1 << HAPHCEENDBO) | (1 << EKCHDEJJGGA) | (1 << HFBHJCMDEBI) | (1 << EPIMNDFOBJG);
	}

	public static int PFFFIPBMDJH(Vector3 IKHLMFFFDNL, float PPIOGCLHFFA, int OBBICPDEHIK, Vector3 NNPJDFNAOIN, RaycastHit[] PFMMHOHNIAA)
	{
		return Physics.RaycastNonAlloc(new Ray(IKHLMFFFDNL, NNPJDFNAOIN), PFMMHOHNIAA, PPIOGCLHFFA, OBBICPDEHIK);
	}

	public static List<int> ECIABHPNMOL(int LGBKMADJNPD)
	{
		List<int> list = new List<int>();
		int num = 0;
		for (int num2 = 1; num2 <= LGBKMADJNPD; num2 <<= 1)
		{
			if ((LGBKMADJNPD & num2) != 0)
			{
				list.Add(num2);
			}
			num++;
		}
		return list;
	}

	public static int KHCGIOCPMDN()
	{
		return ~((1 << HNPNBGMMHPI) | (1 << EKCHDEJJGGA));
	}

	public static bool FNDHHNMBBIP(string FBIHLBMACFJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	public static int IHGJADMJEFC(int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		return (int)(new System.Random().NextDouble() * (double)(HIDMHKCBMGC - AHODKMPDNEP)) + AHODKMPDNEP;
	}

	public static void BGEOHDGJPOC(GameObject JKMODABLHPC)
	{
		if (!Application.isPlaying)
		{
			UnityEngine.Object.DestroyImmediate(JKMODABLHPC);
		}
		else
		{
			UnityEngine.Object.Destroy(JKMODABLHPC);
		}
	}

	public static int AJNBOICKLOG()
	{
		return 1 << MFOGGPNOFLM;
	}

	public static Rect IDOFDAFIHEC(Rect ECDLCEGDIBB, Rect OMDNFCENGPO)
	{
		Rect result = new Rect(0f, 0f, 1f, 1f);
		if (ECDLCEGDIBB.width <= 0f || ECDLCEGDIBB.height <= 0f)
		{
			return OMDNFCENGPO;
		}
		if (OMDNFCENGPO.width <= 0f || OMDNFCENGPO.height <= 0f)
		{
			return ECDLCEGDIBB;
		}
		result.xMin = ((ECDLCEGDIBB.xMin < OMDNFCENGPO.xMin) ? ECDLCEGDIBB.xMin : OMDNFCENGPO.xMin);
		result.yMin = ((ECDLCEGDIBB.yMin < OMDNFCENGPO.yMin) ? ECDLCEGDIBB.yMin : OMDNFCENGPO.yMin);
		result.xMax = ((ECDLCEGDIBB.xMax > OMDNFCENGPO.xMax) ? ECDLCEGDIBB.xMax : OMDNFCENGPO.xMax);
		result.yMax = ((ECDLCEGDIBB.yMax > OMDNFCENGPO.yMax) ? ECDLCEGDIBB.yMax : OMDNFCENGPO.yMax);
		return result;
	}

	public static bool CEIGOIHHCLN(char EPCMFJADIGC)
	{
		if (EPCMFJADIGC < '\u3040' || EPCMFJADIGC > 'ゟ')
		{
			if (EPCMFJADIGC >= '゠')
			{
				return EPCMFJADIGC <= 'ヿ';
			}
			return false;
		}
		return true;
	}

	public static uint KMNEKFMAEJL(uint IMBDBDFDNLH, int OPADFCOKLIM)
	{
		uint num = (uint)(1 << OPADFCOKLIM);
		return (IMBDBDFDNLH & num) >> OPADFCOKLIM;
	}

	public static int CLHJIHFHPBO()
	{
		return 1 << FPNKAKCJJOI;
	}

	public static int NMPBJOEJFHN()
	{
		return (1 << EPIMNDFOBJG) | (1 << HNPNBGMMHPI) | (1 << GDFHLAADJHN) | (1 << JMFLNCCFENO) | (1 << CBJDKPMKFCI);
	}

	public new static Vector3 OKJAINPAFEM(string CPFMCLAGOKB, char AAHNLIKANLP = ',')
	{
		string[] array = CPFMCLAGOKB.Split(AAHNLIKANLP);
		if (array == null || array.Length == 0)
		{
			LoggerHelper.Error("Vector3数据不能为空 ID=" + CPFMCLAGOKB);
			return Vector3.zero;
		}
		if (array.Length != 3)
		{
			LoggerHelper.Error("Vector3数据格式不规范 ID=" + CPFMCLAGOKB);
			return Vector3.zero;
		}
		Vector3 result = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			switch (i)
			{
			case 0:
				result.x = Convert.ToSingle(array[i]);
				break;
			case 1:
				result.y = Convert.ToSingle(array[i]);
				break;
			case 2:
				result.z = Convert.ToSingle(array[i]);
				break;
			}
		}
		return result;
	}

	public static string FAOCDAJKMMD(string LLJFFGKNBNM)
	{
		if (LLJFFGKNBNM == null)
		{
			return "";
		}
		string text = LLJFFGKNBNM;
		if (GLMAKHPMLHL(text) > 16)
		{
			do
			{
				text = LLJFFGKNBNM.Substring(0, text.Length - 1);
			}
			while (GLMAKHPMLHL(text) > 16);
		}
		return text;
	}

	public static double MOIKHGCLHJI(double AHODKMPDNEP, double HIDMHKCBMGC)
	{
		int minValue = (int)(AHODKMPDNEP * 10000.0);
		int maxValue = (int)(HIDMHKCBMGC * 10000.0);
		return (double)BGGAHBNFLLI.Next(minValue, maxValue) / 10000.0;
	}

	public static int PCACMDKDIJG()
	{
		return 1 << CBJDKPMKFCI;
	}

	public static bool CKOOBPLPBKE(string NJLELAOLJLP)
	{
		return Regex.IsMatch(NJLELAOLJLP, "^[’-？ ー'¡！¿\\u3005\\u4E00-\\u9FA5\\u3040-\\u309F\\u30A0-\\u30FF\\uAC00-\\uD7AF\\u0021-\\u007E\\u00A0-\\u00FF\\u0100-\\u017F\\u0180-\\u024F\\u0E00-\\u0E7F\\u1EA0–\\u1EF1\\u1E00-\\u1EFF\\u0300-\\u036F\\u20ABA-Za-z0-9_]+$");
	}

	public static bool BAIAHLONOJC(byte[] JIPMDGGENJI, byte[] DEBCEGOBGFE)
	{
		if (JIPMDGGENJI.Length != DEBCEGOBGFE.Length)
		{
			return true;
		}
		for (int i = 0; i < DEBCEGOBGFE.Length; i++)
		{
			if (DEBCEGOBGFE[i] != JIPMDGGENJI[i])
			{
				return true;
			}
		}
		return false;
	}

	public static bool PIDFMHOPBMK(string NGMBEEJELAL)
	{
		for (int i = 0; i < NGMBEEJELAL.Length; i++)
		{
			char ePCMFJADIGC = NGMBEEJELAL.get_Chars(i);
			if (CEIGOIHHCLN(ePCMFJADIGC) || ECJIHKMFJCD(ePCMFJADIGC) || BBELAOMLMPK(ePCMFJADIGC))
			{
				return true;
			}
		}
		return false;
	}

	public static string FHDFFBBGLAL(string PDGPOEDOOPE, string CLPIBAHMDDP)
	{
		//Discarded unreachable code: IL_000d
		//IL_001e: Invalid comparison between Obj and Unknown
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Unknown opcode: 0xC1*/;
	}

	public static float DNCLALNIKLH()
	{
		if (GPMFGLBHNHJ != Time.frameCount)
		{
			ICCEDAJBDDG = Time.realtimeSinceStartup;
			GPMFGLBHNHJ = Time.frameCount;
		}
		return ICCEDAJBDDG;
	}

	public static string OAINGDIFPBP(string ILNNHDBMNMF)
	{
		int num = ILNNHDBMNMF.IndexOf('[');
		if (num == -1)
		{
			return ILNNHDBMNMF;
		}
		int num2 = ILNNHDBMNMF.IndexOf(']', num);
		if (num2 == -1)
		{
			return ILNNHDBMNMF;
		}
		return OAINGDIFPBP(ILNNHDBMNMF.Remove(num, num2 - num));
	}

	[CompilerGenerated]
	internal static Rect APHOMIKPJIL(RectTransform ODKMBEEDKME, RectTransform NMMILDIJDLE)
	{
		Vector3[] array = new Vector3[4];
		ODKMBEEDKME.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array[i] = NMMILDIJDLE.InverseTransformPoint(array[i]);
		}
		Vector2 vector = array[0];
		Vector2 vector2 = array[2];
		return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	public static int GFJCCOEIJJN(Camera IGDNDKGPKKB, Vector3 HLGOMBEFJGN, float FLFFOBIOCPG, int MOOIAKONNFG, RaycastHit[] PFMMHOHNIAA)
	{
		Vector3 position = IGDNDKGPKKB.transform.position;
		return Physics.RaycastNonAlloc(new Ray(HLGOMBEFJGN, (position - HLGOMBEFJGN).normalized), PFMMHOHNIAA, MOOIAKONNFG);
	}

	public static int HELJMEKKMII()
	{
		return 1 << EKCHDEJJGGA;
	}

	public static int KAELPOHMDKC()
	{
		return (1 << HFBHJCMDEBI) | (1 << EKCHDEJJGGA);
	}

	public static string KFFDNDEIPHM(byte[] CBGJPGEAHKH)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	public static int IDIACLMJAIH()
	{
		return 1 << FEMKKEEHJNJ;
	}

	public static Color GAPIONBDINJ(string CPFMCLAGOKB)
	{
		int[] array = CICBDNJLIBA.KPHHGDBFBEB(CPFMCLAGOKB);
		if (array.Length != 4)
		{
			Debug.LogError("错误/没填的颜色 ： " + CPFMCLAGOKB);
			return Color.white;
		}
		return new Color((float)array[0] / 255f, (float)array[1] / 255f, (float)array[2] / 255f, (float)array[3] / 255f);
	}

	public static NCPMOGADLGO IIDCLDLCHIP(int LGDMOBJGENG)
	{
		if ((int)/*Error: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: starg 200 (out-of-bounds)*/;
		/*Error near IL_000a: Unknown opcode: 0xEA*/;
	}

	public static bool CGJGFFBKOBL(Camera IGDNDKGPKKB, Vector3 MAFGBGEHLBJ, float FLFFOBIOCPG, int MOOIAKONNFG, out RaycastHit COFKPGBJBMG)
	{
		if (IGDNDKGPKKB == null)
		{
			COFKPGBJBMG = default;
			return false;
		}
		return Physics.Raycast(new Ray(IGDNDKGPKKB.transform.position, MAFGBGEHLBJ), out COFKPGBJBMG, FLFFOBIOCPG, MOOIAKONNFG);
	}

	public static bool IBGLEIJKDGN(Camera IGDNDKGPKKB, Vector3 HLGOMBEFJGN, float FLFFOBIOCPG, int MOOIAKONNFG, out RaycastHit PFMMHOHNIAA)
	{
		Vector3 position = IGDNDKGPKKB.transform.position;
		return Physics.Raycast(new Ray(HLGOMBEFJGN, (position - HLGOMBEFJGN).normalized), out PFMMHOHNIAA, FLFFOBIOCPG, MOOIAKONNFG);
	}

	public static bool LHPJEEKKJCE()
	{
		if (GameRoot.Instance.OriginRegionServerType == PlatformSetting.RegionServerType.OverSeas)
		{
			return true;
		}
		return false;
	}

	public static bool INDIGNBMJMP()
	{
		if (GameRoot.Instance.OriginRegionServerType == PlatformSetting.RegionServerType.CN)
		{
			return true;
		}
		return false;
	}

	public static string DMKKCHJKNJJ()
	{
		if (Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI != null && Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.currentSelectedGameObject != null)
		{
			return Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.currentSelectedGameObject.ToString();
		}
		return string.Empty;
	}

	public static string JOBHCKPJMJI()
	{
		string text = "";
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (networkInterface.Description.Equals("en0"))
			{
				text = networkInterface.GetPhysicalAddress().ToString();
				break;
			}
			text = networkInterface.GetPhysicalAddress().ToString();
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
		}
		return text;
	}

	public static int HOPJCLDGAFC()
	{
		return 1 << ACOOEENMFPF;
	}

	public static bool BBELAOMLMPK(char EPCMFJADIGC)
	{
		if (EPCMFJADIGC >= '가')
		{
			return EPCMFJADIGC <= '\ud7af';
		}
		return false;
	}

	public static int KLBGBBIBFDK()
	{
		return 1 << HNPNBGMMHPI;
	}

	public static int JLIGOHMLICC()
	{
		return (1 << HAPHCEENDBO) | (1 << BKPIPMMIKKK);
	}

	public unsafe static int LNJIDJEFONH()
	{
		_ = *(sbyte*)(nint)/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	public static void NHIHGBJAPMN(RectTransform KFDHPCJLIPL, RectTransform FCMKJABEDAA, RectTransform OIAPNLFMIFI)
	{
		Rect rect = KFDHPCJLIPL.rect;
		Rect rect2 = FCMKJABEDAA.rect;
		Vector3[] array = new Vector3[4];
		OIAPNLFMIFI.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array[i] = KFDHPCJLIPL.InverseTransformPoint(array[i]);
		}
		Vector2 center = new Rect(array[0].x, array[0].y, array[2].x - array[0].x, array[2].y - array[0].y).center;
		Vector2 vector = rect.center - center;
		Vector2 vector2 = FCMKJABEDAA.localPosition;
		vector2.x += vector.x;
		vector2.y += vector.y;
		float num = rect.xMin - rect2.xMin;
		float num2 = rect.xMax - rect2.xMax;
		float num3 = rect.yMin - rect2.yMin;
		float num4 = rect.yMax - rect2.yMax;
		if (rect2.width <= rect.width)
		{
			vector2.x = (num + num2) / 2f;
		}
		else
		{
			vector2.x = Mathf.Clamp(vector2.x, num2, num);
		}
		if (rect2.height <= rect.height)
		{
			vector2.y = (num3 + num4) / 2f;
		}
		else
		{
			vector2.y = Mathf.Clamp(vector2.y, num4, num3);
		}
		FCMKJABEDAA.localPosition = vector2;
	}

	public static int ONHOOBPKCNH(string PGHJODDHEID, int LPICDBNGGNO)
	{
		if (string.IsNullOrEmpty(PGHJODDHEID))
		{
			return 0;
		}
		int num = 0;
		int result = PGHJODDHEID.Length;
		for (int i = 0; i < PGHJODDHEID.Length; i++)
		{
			char ePCMFJADIGC = PGHJODDHEID.get_Chars(i);
			num = ((!CEIGOIHHCLN(ePCMFJADIGC) && !ECJIHKMFJCD(ePCMFJADIGC) && !BBELAOMLMPK(ePCMFJADIGC)) ? (num + 1) : (num + 2));
			if (num > LPICDBNGGNO)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static string LOGJEAAPFNM(string EFBNCCHMFCE)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: starg 235 (out-of-bounds)*/;
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (nuint)/*Error near IL_000d: Stack underflow*/;
				/*Error near IL_000d: starg 57 (out-of-bounds)*/;
				if (/*Error near IL_0014: Stack underflow*/ == /*Error near IL_0014: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0014: Unknown opcode: 0xE8*/;
			}
		}
		catch (Exception ex)
		{
			_ = /*Error near IL_0064: Stack underflow*/% ex;
			/*Error near IL_0064: Unknown opcode: 0xF1*/;
		}
	}

	public unsafe static void NPLHDJANGAI(string IMJEPJKHLDA, string IHGGDAAAJIO)
	{
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0062->IL004f: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/) > -1)
			{
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (*(int*)(nint)/*Error near IL_000c: Stack underflow*/ == 1)
				{
					if (/*Error near IL_0014: Stack underflow*/ <= /*Error near IL_0014: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001b: Stack underflow*/ < /*Error near IL_001b: Stack underflow*/)
					{
						/*Error near IL_0056: Invalid branch target*/;
					}
					if (/*Error near IL_001d: Stack underflow*/ <= /*Error near IL_001d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_003d: Stack underflow*/ <= (int)(*(sbyte*)(nint)/*Error near IL_003b: Stack underflow*/))
					{
						/*Error near IL_003d: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
				}
				else
				{
					if ((int)/*Error near IL_0049: Stack underflow*/ <= 6)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004b: Stack underflow*/ != /*Error near IL_004b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_004c: Stack underflow*/ = /*Error near IL_004c: Stack underflow*/;
				}
				goto IL_004d;
			}
		}
		else
		{
			if ((int)/*Error near IL_0027: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0029: Stack underflow*/ <= /*Error near IL_0029: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ >= /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0030: Stack underflow*/ < /*Error near IL_0030: Stack underflow*/)
			{
				/*Error near IL_0030: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
			{
				goto IL_0063;
			}
		}
		if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(sbyte*)(nint)/*Error near IL_0045: Stack underflow*/ != 0)
		{
			if (/*Error near IL_0049: Stack underflow*/ <= /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ != /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_004c: Stack underflow*/ = /*Error near IL_004c: Stack underflow*/;
			goto IL_004d;
		}
		goto IL_0063;
		IL_0063:
		if (/*Error near IL_0065: Stack underflow*/ < /*Error near IL_0065: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
		IL_004d:
		_003F val = /*Error near IL_004d: ldloca 49 (out-of-bounds)*/;
		do
		{
			if (/*Error near IL_0054: Stack underflow*/ > val)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0055: Stack underflow*/ = /*Error near IL_0055: Stack underflow*/;
			if (/*Error near IL_005a: Stack underflow*/ <= /*Error near IL_005a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_005a: Stack underflow*/ < 5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0060: Stack underflow*/ <= /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		while (/*Error near IL_0062: Stack underflow*/ > /*Error near IL_0062: Stack underflow*/);
		if (/*Error near IL_0064: Stack underflow*/ < /*Error near IL_0064: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public static string IEBJMHPDBMB(string PGHJODDHEID, int LPICDBNGGNO)
	{
		if (string.IsNullOrEmpty(PGHJODDHEID))
		{
			return string.Empty;
		}
		int num = ONHOOBPKCNH(PGHJODDHEID, LPICDBNGGNO);
		if (num < 0)
		{
			return string.Empty;
		}
		if (num >= PGHJODDHEID.Length)
		{
			return PGHJODDHEID;
		}
		return PGHJODDHEID.Substring(0, num);
	}

	public static int GDFBPDDPABL()
	{
		return (1 << CBJDKPMKFCI) | (1 << EPIMNDFOBJG) | (1 << EKCHDEJJGGA);
	}

	public static bool CGLJKDLGDGH(float GDDLNICEEON)
	{
		return UnityEngine.Random.Range(0f, 1f) <= GDDLNICEEON;
	}

	public static HBLOAPNMMHD MEAODLGAGCJ(FEAOJHGABFL ENIPNLNMCMH)
	{
		long iHCHOJFOAAJ = ENIPNLNMCMH.GPNEDNDNELJ;
		KJJGJOKJEMG pAPJDGEPNMB;
		if (ENIPNLNMCMH is HCMEGELGGDA)
		{
			pAPJDGEPNMB = KJJGJOKJEMG.eRole;
		}
		else
		{
			if (!(ENIPNLNMCMH is OAPGPFCGHPA))
			{
				throw new ArgumentException("未实现的类别");
			}
			pAPJDGEPNMB = KJJGJOKJEMG.eBodyPart;
		}
		return new HBLOAPNMMHD(iHCHOJFOAAJ, pAPJDGEPNMB);
	}

	public unsafe static int PLOOBDJHDLL()
	{
		_ = *(sbyte*)(nint)/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	public static double DEOEJCBECBD(double HELPALJHHGE, double LMPKNNDBFFF)
	{
		int num = 0;
		while (true)
		{
			LMPKNNDBFFF -= AOEDANMMOEP(HELPALJHHGE);
			if (!(LMPKNNDBFFF > 0.0))
			{
				break;
			}
			num++;
		}
		return num;
	}

	public static int FKGPCKDEAIC()
	{
		return 1 << CPKNJKFCCCL;
	}

	public static void KIAJENBMJAB(byte[] CBGJPGEAHKH, string EFBNCCHMFCE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_0008: Unknown opcode: 0xEA*/;
		}
		/*Error near IL_0017: Read out of bounds.*/;
	}

	public static int FPCJEJNBAOL()
	{
		return 1 << HFBHJCMDEBI;
	}

	public static uint EFEAFFDGFCD(uint ACCGGGPIHAM, uint JEOBKKJDPFE, uint JLFPBEAAJPL, uint FMDHHEJLPML)
	{
		return ((ACCGGGPIHAM & 0xFF) << 24) | ((JEOBKKJDPFE & 0xFF) << 16) | ((JLFPBEAAJPL & 0xFF) << 8) | (FMDHHEJLPML & 0xFF);
	}

	public static int CIDMGNDGFBI()
	{
		return (1 << JMFLNCCFENO) | (1 << CBJDKPMKFCI) | (1 << MFOGGPNOFLM) | (1 << EKCHDEJJGGA);
	}

	public static Vector3 NNCBPBJJFCM(Camera IGDNDKGPKKB, out RaycastHit OBOAPHGIHHI)
	{
		Vector2 vector = new Vector2(Screen.width / 2, Screen.height / 2);
		Vector3 vector2;
		if (ACKGOLJHOED(IGDNDKGPKKB, vector, 500f, ~((1 << HFBHJCMDEBI) | (1 << CBJDKPMKFCI)), out var PFMMHOHNIAA))
		{
			vector2 = PFMMHOHNIAA.point;
		}
		else
		{
			vector2 = IGDNDKGPKKB.transform.TransformPoint(Vector3.forward * 200f);
			OBOAPHGIHHI = default;
		}
		OBOAPHGIHHI = PFMMHOHNIAA;
		Debug.DrawLine(Camera.main.ScreenToWorldPoint(vector), vector2, Color.green, 5f);
		return vector2;
	}

	public static int JDILOHFCAGM()
	{
		return (1 << CBJDKPMKFCI) | (1 << EPIMNDFOBJG);
	}

	public static string KMCCCAPNBAJ(byte[] CBGJPGEAHKH)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	public static bool GGKJGEMJJLO(Vector2 IGMLPMEPABC, float FLFFOBIOCPG, int MOOIAKONNFG, out RaycastHit PFMMHOHNIAA)
	{
		return Physics.Raycast(Camera.main.ScreenPointToRay(IGMLPMEPABC), out PFMMHOHNIAA, FLFFOBIOCPG, MOOIAKONNFG);
	}

	public unsafe static int GLMAKHPMLHL(string EFBNCCHMFCE)
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			int num = default;
			if (*(byte*)(nint)/*Error near IL_0008: Stack underflow*/ > num)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ == /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0012: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		_ = 4;
		/*Error near IL_0018: Unknown opcode: 0x24*/;
	}

	public static int AHDDOCOOOEG()
	{
		return 1 << AKMOFLDCHOE;
	}

	public static long DDAHIDKDDCI()
	{
		/*Error: starg 200 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public static uint IMFEPNDCFDN(uint MDLJCPCEJCM)
	{
		return MDLJCPCEJCM & 0xFF;
	}

	public static int OGACPOBDEPO()
	{
		return (1 << EPIMNDFOBJG) | (1 << HNPNBGMMHPI) | (1 << GDFHLAADJHN) | (1 << JMFLNCCFENO) | (1 << CBJDKPMKFCI) | (1 << DACEOKOGHOD);
	}

	public static int ENEBJNLAHAL()
	{
		return (1 << EPIMNDFOBJG) | (1 << GDFHLAADJHN) | (1 << CBJDKPMKFCI) | (1 << DACEOKOGHOD) | (1 << MFOGGPNOFLM);
	}

	public new static float[] NOJGLEINOLA(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		float[] result = new float[0];
		if (string.IsNullOrEmpty(CPFMCLAGOKB))
		{
			return result;
		}
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		result = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float result2 = 0f;
			if (!string.IsNullOrEmpty(array[i]) && float.TryParse(array[i], out result2))
			{
				result[i] = result2;
			}
		}
		return result;
	}

	public static uint MKNCHLIILMH(uint IMBDBDFDNLH, int OPADFCOKLIM, int MJPAPBEMOBC)
	{
		uint num = (uint)(1 << OPADFCOKLIM);
		IMBDBDFDNLH = ((MJPAPBEMOBC != 1) ? (IMBDBDFDNLH & ~num) : (IMBDBDFDNLH | num));
		return IMBDBDFDNLH;
	}

	public static int PMDOBLMEHIK()
	{
		return 1 << HAPHCEENDBO;
	}

	public static int OCPPCANHMNG(int[] EIIPCONCDKP)
	{
		int num = 0;
		foreach (int num2 in EIIPCONCDKP)
		{
			num += num2;
		}
		int num3 = UnityEngine.Random.Range(0, num);
		int result = 0;
		int num4 = 0;
		for (int j = 0; j < EIIPCONCDKP.Length; j++)
		{
			num4 += EIIPCONCDKP[j];
			if (num4 > num3)
			{
				result = j;
				break;
			}
		}
		return result;
	}

	public static Vector3 CIIPMDFEGAD(Camera FIDKFDAAMKD, Vector3 HIBJHKBGELE, float MMLBDJNGBPE)
	{
		Vector3 result = FIDKFDAAMKD.WorldToScreenPoint(HIBJHKBGELE);
		float num = Screen.width / 2;
		float num2 = Screen.height / 2;
		result.x -= num;
		result.y -= num2;
		result.x *= MMLBDJNGBPE;
		result.y *= MMLBDJNGBPE;
		return result;
	}

	public static GameObject LICEMBENBIM(GameObject BPNAMLNEDMJ, string LOFOELMBDBM)
	{
		GameObject result = null;
		Transform[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == LOFOELMBDBM)
			{
				result = transform.gameObject;
				break;
			}
		}
		return result;
	}

	public static string DKGODJFHGNL(Transform NMMILDIJDLE, Transform JOCLPKEJGPM)
	{
		if (JOCLPKEJGPM == null)
		{
			return string.Empty;
		}
		if (NMMILDIJDLE == null)
		{
			NMMILDIJDLE = JOCLPKEJGPM.root;
		}
		if (NMMILDIJDLE == null || !JOCLPKEJGPM.IsChildOf(NMMILDIJDLE))
		{
			return JOCLPKEJGPM.name;
		}
		int num = 0;
		string text = JOCLPKEJGPM.name;
		Transform parent = JOCLPKEJGPM.parent;
		while (parent != null && !(parent == NMMILDIJDLE))
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
			if (++num > 10000)
			{
				break;
			}
		}
		return text;
	}

	public static void LKCMDMFCKKK(string HHLCFINHJIC, string OKDMLILPCCJ, List<string> IKHEEECFKHB)
	{
		if (!Directory.Exists(OKDMLILPCCJ))
		{
			Directory.CreateDirectory(OKDMLILPCCJ);
		}
		try
		{
			string[] directories = Directory.GetDirectories(HHLCFINHJIC);
			string[] files = Directory.GetFiles(HHLCFINHJIC);
			if (files.Length != 0)
			{
				string[] array = files;
				for (int i = 0; i < array.Length; i++)
				{
					string fileName = Path.GetFileName(array[i]);
					string text = "";
					text = ((OKDMLILPCCJ.get_Chars(OKDMLILPCCJ.Length - 1) != '/') ? (OKDMLILPCCJ + "/" + fileName) : (OKDMLILPCCJ + fileName));
					File.Exists(text);
					File.Copy(HHLCFINHJIC + "/" + fileName, text, overwrite: true);
					File.Exists(text);
					IKHEEECFKHB.Add(text);
				}
			}
			if (directories.Length != 0)
			{
				string[] array = directories;
				foreach (string path in array)
				{
					string text2 = OKDMLILPCCJ + "/" + Path.GetFileName(path);
					IKHEEECFKHB.Add(text2);
					LKCMDMFCKKK(HHLCFINHJIC + "/" + Path.GetFileName(path), text2, IKHEEECFKHB);
				}
			}
		}
		catch (Exception)
		{
			Debug.LogError("One or more error happened when copy files from: " + HHLCFINHJIC + "  to: " + OKDMLILPCCJ);
		}
	}

	public static bool PIILJKHLLAJ(string NGMBEEJELAL)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ == /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public static bool ODABFHOCNNL(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		return (byte)((/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/) + 5) != 0;
	}

	public static Color IDHKDJCANNO(uint EOMJMPCOMAJ)
	{
		uint num = ICGBIIAHEMP(EOMJMPCOMAJ);
		uint num2 = JGLDAKJNAEG(EOMJMPCOMAJ);
		uint num3 = FCOPNNLAKLG(EOMJMPCOMAJ);
		return new Color(b: (float)IMFEPNDCFDN(EOMJMPCOMAJ) / 255f, r: (float)num2 / 255f, g: (float)num3 / 255f, a: (float)num / 255f);
	}

	public static void MJDJGCKFIPP(string FBIHLBMACFJ)
	{
		//Discarded unreachable code: IL_002c
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/>> (int)checked((uint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000c: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
	}

	public static void ECPEBPLLJIL(GameObject JPMDGDCNAON, int EGMNGJHACHK)
	{
		int num = 200;
		num = EGMNGJHACHK switch
		{
			0 => 100, 
			1 => 200, 
			2 => 300, 
			_ => 200, 
		};
		Renderer[] componentsInChildren = JPMDGDCNAON.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if ((bool)renderer.sharedMaterial && (bool)renderer.sharedMaterial.shader)
			{
				renderer.sharedMaterial.shader.maximumLOD = num;
			}
		}
	}

	public static List<string> IJKDHGLCMOM(string CPFMCLAGOKB, char MGCLHLKDPGF = ',')
	{
		List<string> list = new List<string>();
		string[] array = CPFMCLAGOKB.Split(MGCLHLKDPGF);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				list.Add(array[i]);
			}
		}
		return list;
	}

	public unsafe static string AGNALHGOCFC(int INBEPFFJIJG)
	{
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_003d: Invalid comparison between Unknown and F4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0011: starg 209 (out-of-bounds)*/;
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				if (/*Error near IL_0017: Stack underflow*/ != /*Error near IL_0017: Stack underflow*/)
				{
					/*Error near IL_0019: Not a type handle*/;
				}
				if (/*Error near IL_005a: Stack underflow*/ % /*Error near IL_005a: Stack underflow*/> (int)(*(short*)(nint)/*Error near IL_005a: ldloc 35 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0064: Stack underflow*/ <= /*Error near IL_0064: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0068: Stack underflow*/ != (/*Error near IL_0066: Stack underflow*/ ^ 5))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0069: Stack underflow*/ == /*Error near IL_0069: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0069: Read out of bounds.*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ < /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004d: Stack underflow*/ <= /*Error near IL_004d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_004d: starg 58 (out-of-bounds)*/;
			if ((int)/*Error near IL_0054: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0056: Stack underflow*/ < /*Error near IL_0056: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_005b: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0068: Stack underflow*/ != (3.3156378472102045E-33 ^ 5))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0069: Stack underflow*/ == /*Error near IL_0069: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0069: Read out of bounds.*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ == /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0025: Stack underflow*/ > 8)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0026: Stack underflow*/ == 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_002d: ldloc 1 (out-of-bounds)*/;
		if (false)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_003f: Stack underflow*/ < (float)val)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_003f: Invalid branch target*/;
	}

	public static bool LNAGOHKIIJN(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		return (byte)((/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/) + 5) != 0;
	}

	public static double MPBBCHCAPGJ(double INNMBJMPOFM, double KIOMFKGBJML, double AHODKMPDNEP, double HIDMHKCBMGC)
	{
		double num;
		double num2;
		double num3;
		do
		{
			num = MOIKHGCLHJI(AHODKMPDNEP, HIDMHKCBMGC);
			num2 = FKEOEKIOIKN(num, INNMBJMPOFM, KIOMFKGBJML);
			num3 = MOIKHGCLHJI(0.0, FKEOEKIOIKN(INNMBJMPOFM, INNMBJMPOFM, KIOMFKGBJML));
		}
		while (num3 > num2);
		return num;
	}

	public static double EIGKLCCIMFB(double GMBCNMLPKFL)
	{
		System.Random random = new System.Random(Guid.NewGuid().GetHashCode());
		if (GMBCNMLPKFL != 0.0)
		{
			double num = 1.0 / GMBCNMLPKFL;
			double num2;
			do
			{
				num2 = random.NextDouble();
			}
			while (!(num2 < GMBCNMLPKFL));
			return (0.0 - num) * Math.Log(num * num2, Math.E);
		}
		throw new InvalidOperationException("除数不能为零！不能产生参数为零的指数分布！");
	}

	public static int HFKPJPICBDF()
	{
		return (1 << CBJDKPMKFCI) | (1 << EPIMNDFOBJG) | (1 << EKCHDEJJGGA) | (1 << HFBHJCMDEBI);
	}

	public static void HLHBEMKMDEC(RectTransform KFDHPCJLIPL, RectTransform FCMKJABEDAA, RectTransform OIAPNLFMIFI)
	{
		Rect rect = APHOMIKPJIL(OIAPNLFMIFI, KFDHPCJLIPL);
		Rect rect2 = KFDHPCJLIPL.rect;
		Vector2 vector = FCMKJABEDAA.localPosition;
		if (rect.width <= rect2.width)
		{
			if (rect.xMin < rect2.xMin)
			{
				vector.x += rect2.xMin - rect.xMin;
			}
			else if (rect.xMax > rect2.xMax)
			{
				vector.x += rect2.xMax - rect.xMax;
			}
		}
		else
		{
			vector.x += rect2.xMin - rect.xMin;
		}
		if (rect.height <= rect2.height)
		{
			if (rect.yMin < rect2.yMin)
			{
				vector.y += rect2.yMin - rect.yMin;
			}
			else if (rect.yMax > rect2.yMax)
			{
				vector.y += rect2.yMax - rect.yMax;
			}
		}
		else
		{
			vector.y += rect2.yMax - rect.yMax;
		}
		FCMKJABEDAA.localPosition = vector;
	}

	public static int GKFGONPJJND()
	{
		return (1 << GDFHLAADJHN) | (1 << DACEOKOGHOD) | (1 << KPDAGMPMJAM);
	}

	public static bool CEECFGOLBOA(string NGMBEEJELAL)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ == /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public static bool CCAIBPDBFHG(string NJLELAOLJLP)
	{
		return Regex.IsMatch(NJLELAOLJLP, "^[’-？ ー'¡！¿\\u4E00-\\u9FA5\\u3040-\\u309F\\u30A0-\\u30FF\\uAC00-\\uD7AF\\u0021-\\u007E\\u00A0-\\u00FF\\u0100-\\u017F\\u0180-\\u024F\\u0E00-\\u0E7FA-Za-z0-9_]+$");
	}

	public static bool CMHFNFBJDOF()
	{
		if (GameRoot.Instance.LoginServerType == -1)
		{
			return true;
		}
		return false;
	}

	public static double FKEOEKIOIKN(double MDLJCPCEJCM, double INNMBJMPOFM, double KIOMFKGBJML)
	{
		return 1.0 / (MDLJCPCEJCM * Math.Sqrt(Math.PI * 2.0) * KIOMFKGBJML) * Math.Exp(-1.0 * (Math.Log(MDLJCPCEJCM) - INNMBJMPOFM) * (Math.Log(MDLJCPCEJCM) - INNMBJMPOFM) / (2.0 * KIOMFKGBJML * KIOMFKGBJML));
	}

	public static void DNCLHCFKLDJ(object IMJEPJKHLDA, object DCPJCKFKKAP)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			_ = (ushort)/*Error near IL_0008: Stack underflow*/;
			_ = 8;
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if (/*Error near IL_0057: Stack underflow*/ <= /*Error near IL_0052: Stack underflow*/% /*Error near IL_0052: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0058: Stack underflow*/| /*Error near IL_0058: Stack underflow*/;
		_ = 0.013131914f;
		/*Error near IL_005d: Unknown opcode: 0xE8*/;
	}

	public static void CKHENGIOEJI(Transform IIHMKDNGOAA, int MOOIAKONNFG)
	{
		Stack<Transform> stack = new Stack<Transform>();
		stack.Push(IIHMKDNGOAA);
		while (stack.Count != 0)
		{
			Transform transform = stack.Pop();
			transform.gameObject.layer = MOOIAKONNFG;
			foreach (Transform item in transform)
			{
				stack.Push(item);
			}
		}
	}

	public static bool BGFCEOICANL(string PGHJODDHEID, int LPICDBNGGNO)
	{
		if (PBDEGIGGHEM(PGHJODDHEID) > LPICDBNGGNO)
		{
			return true;
		}
		return false;
	}

	public static int BCEMDJJBFOL()
	{
		return (1 << EPIMNDFOBJG) | (1 << HNPNBGMMHPI);
	}

	public static void DENMHKOCBMB(GameObject AHIMLLJCLLP, int JJDBINEHHEK)
	{
		Material material = Singleton<JIHMNDGPNMF>.Instance.BDEHNJBIPPJ("DigitalNoise/Material/NoiseLevel_" + JJDBINEHHEK + ".mat") as Material;
		Renderer[] componentsInChildren = AHIMLLJCLLP.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if ((bool)renderer.sharedMaterial && (bool)renderer.sharedMaterial.shader)
			{
				Material[] array = new Material[renderer.materials.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = material;
				}
				renderer.sharedMaterials = array;
			}
		}
	}

	public static bool GDIEGFDNEMJ(string NJLELAOLJLP)
	{
		return Regex.IsMatch(NJLELAOLJLP, "^[\\u4E00-\\u9FA5A-Za-z0-9_]+$");
	}

	public static bool OKNPILEHHAG()
	{
		if (GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay)
		{
			return true;
		}
		return false;
	}

	public static bool CGLJKDLGDGH(int GDDLNICEEON, int HIDMHKCBMGC)
	{
		return UnityEngine.Random.Range(0, HIDMHKCBMGC) <= GDDLNICEEON;
	}

	public static int KEJONMBAMFM()
	{
		return (1 << GDFHLAADJHN) | (1 << DACEOKOGHOD) | (1 << KPDAGMPMJAM) | (1 << HFBHJCMDEBI) | (1 << EKCHDEJJGGA);
	}

	public static int JIMGCKPPBOJ()
	{
		return (1 << JMFLNCCFENO) | (1 << CBJDKPMKFCI) | (1 << MFOGGPNOFLM) | (1 << GDFHLAADJHN) | (1 << KPDAGMPMJAM);
	}

	public static int JONEAPCJMLJ(string IECOJCANKKM)
	{
		if (LHPJEEKKJCE())
		{
			if (PIDFMHOPBMK(IECOJCANKKM))
			{
				return 7;
			}
			return 14;
		}
		return 7;
	}

	public static int BFLOPCKGOMB()
	{
		return (1 << CBJDKPMKFCI) | (1 << EPIMNDFOBJG) | (1 << MFOGGPNOFLM) | (1 << GDFHLAADJHN) | (1 << KPDAGMPMJAM);
	}

	public static bool PJIEKKCBIHF(string IECOJCANKKM)
	{
		if (LHPJEEKKJCE())
		{
			if (BAJCCPMCAIN())
			{
				return CKOOBPLPBKE(IECOJCANKKM);
			}
			return CCAIBPDBFHG(IECOJCANKKM);
		}
		return GDIEGFDNEMJ(IECOJCANKKM);
	}

	public static int JFLDCKIIDFH()
	{
		return (1 << HFBHJCMDEBI) | (1 << EKCHDEJJGGA) | (1 << MFOGGPNOFLM) | (1 << GDFHLAADJHN) | (1 << KPDAGMPMJAM);
	}

	public static string IJMMBKODEOF(Color DEMILDDLMBN)
	{
		return string.Format("#{0}{1}{2}", ((int)(DEMILDDLMBN.r * 255f)).ToString("x2"), ((int)(DEMILDDLMBN.g * 255f)).ToString("x2"), ((int)(DEMILDDLMBN.b * 255f)).ToString("x2"));
	}

	public unsafe static bool KLBPDDKEIKG(string BFCLKNPLCJF)
	{
		//IL_0004: Invalid comparison between Unknown and F8
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and Obj
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ < (double)(long)checked((ulong)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		sbyte b = *(sbyte*)(nint)/*Error near IL_0007: Stack underflow*/;
		if (3u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ > (int)b)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)checked(/*Error near IL_0012: Stack underflow*/ + /*Error near IL_0012: Stack underflow*/) == null)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0016: Stack underflow*/& /*Error near IL_0016: Stack underflow*/;
		/*Error near IL_0016: Invalid calli metadata token*/;
	}

	public static uint JGLDAKJNAEG(uint MDLJCPCEJCM)
	{
		return (MDLJCPCEJCM & 0xFF0000) >> 16;
	}

	public static string JOCCEIDBFON(string LJOKKHADJFE)
	{
		long num = 0L;
		int num2 = -1;
		string[] files = Directory.GetFiles(LJOKKHADJFE);
		for (int i = 0; i < files.Length; i++)
		{
			DateTime creationTime = File.GetCreationTime(LJOKKHADJFE);
			if (num < creationTime.ToFileTime())
			{
				num = creationTime.ToFileTime();
				num2 = i;
			}
		}
		if (num2 != -1)
		{
			return files[num2];
		}
		return string.Empty;
	}

	public static void PPCFHJPCAHI(string ACCPPFCJFKG)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/) <= -1)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ > -1)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public static bool BAJCCPMCAIN()
	{
		try
		{
			Type type = Type.GetType("GF2.SDK.PlatformLoginManager, MICASDK");
			if (type == null)
			{
				return false;
			}
			PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if (property == null)
			{
				return false;
			}
			object value = property.GetValue(null);
			if (value == null)
			{
				return false;
			}
			MethodInfo method = type.GetMethod("IsVNServer", BindingFlags.Instance | BindingFlags.Public);
			if (method == null)
			{
				return false;
			}
			return (bool)method.Invoke(value, null);
		}
		catch
		{
			return false;
		}
	}

	public static void LGDDEBMJAOD(string LJOKKHADJFE)
	{
		if (!Directory.Exists(LJOKKHADJFE))
		{
			return;
		}
		string[] files = Directory.GetFiles(LJOKKHADJFE);
		string[] directories = Directory.GetDirectories(LJOKKHADJFE);
		if (files.Length != 0)
		{
			string[] array = files;
			for (int i = 0; i < array.Length; i++)
			{
				File.Delete(array[i]);
			}
		}
		if (directories.Length != 0)
		{
			string[] array = directories;
			for (int i = 0; i < array.Length; i++)
			{
				LGDDEBMJAOD(array[i]);
			}
		}
		Directory.Delete(LJOKKHADJFE);
	}

	public static void PENDJFCDIKA<T>(Dictionary<string, T> IMJEPJKHLDA, object DCPJCKFKKAP)
	{
		//Discarded unreachable code: IL_001f, IL_0035, IL_0037, IL_0039, IL_0077, IL_0079, IL_00a0, IL_00a2, IL_00a7, IL_00a9, IL_00b1, IL_00b9, IL_00bc, IL_00ca, IL_00db
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_0037: Invalid comparison between Unknown and F8
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and F8
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_0035*/;
			}
			_ = 3;
			/*Error near IL_0005: Invalid branch target*/;
		}
		/*Error near IL_001d: Invalid branch target*/;
	}

	public static double AOEDANMMOEP(double HELPALJHHGE)
	{
		System.Random random = new System.Random();
		double num;
		for (num = random.NextDouble(); num == 0.0; num = random.NextDouble())
		{
		}
		return (0.0 - Math.Log(num)) / HELPALJHHGE;
	}

	public static bool ECJIHKMFJCD(char EPCMFJADIGC)
	{
		if (EPCMFJADIGC >= '一')
		{
			return EPCMFJADIGC <= '鿿';
		}
		return false;
	}

	public static string KOBDHLCCOCB(string LJOKKHADJFE)
	{
		using FileStream fileStream = new FileStream(LJOKKHADJFE, FileMode.Open, FileAccess.Read, FileShare.Read);
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(fileStream);
		fileStream.Close();
		return BitConverter.ToString(array).Replace("-", "");
	}

	public static int CPJHEMPCLGK()
	{
		return 1 << KADPELEIJMG;
	}

	public static int PBDEGIGGHEM(string PGHJODDHEID)
	{
		if (string.IsNullOrEmpty(PGHJODDHEID))
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < PGHJODDHEID.Length; i++)
		{
			char ePCMFJADIGC = PGHJODDHEID.get_Chars(i);
			num = ((!CEIGOIHHCLN(ePCMFJADIGC) && !ECJIHKMFJCD(ePCMFJADIGC) && !BBELAOMLMPK(ePCMFJADIGC)) ? (num + 1) : (num + 2));
		}
		return num;
	}

	public static uint ICGBIIAHEMP(uint MDLJCPCEJCM)
	{
		return (MDLJCPCEJCM & 0xFF000000u) >> 24;
	}

	public static string LFABLBHJIIM(string PLCBPNIOECB)
	{
		if (PLCBPNIOECB.EndsWith("/"))
		{
			return PLCBPNIOECB;
		}
		return PLCBPNIOECB + "/";
	}

	public static int LAEALMMHGOL()
	{
		return (1 << HAPHCEENDBO) | (1 << HFBHJCMDEBI) | (1 << EKCHDEJJGGA);
	}

	public static bool GFEKCFKIKHP(Vector3 IKHLMFFFDNL, float PPIOGCLHFFA, int OBBICPDEHIK, Vector3 NNPJDFNAOIN, out RaycastHit PFMMHOHNIAA)
	{
		return Physics.Raycast(new Ray(IKHLMFFFDNL, NNPJDFNAOIN), out PFMMHOHNIAA, PPIOGCLHFFA, OBBICPDEHIK);
	}

	public static int AKJFDIKEHHG()
	{
		return (1 << HAPHCEENDBO) | (1 << HNPNBGMMHPI);
	}

	public static bool BMFEIGNDHHH()
	{
		if (LHPJEEKKJCE() && !CMHFNFBJDOF())
		{
			return true;
		}
		return false;
	}

	public static bool ACKGOLJHOED(Camera IGDNDKGPKKB, Vector3 IKHLMFFFDNL, float PPIOGCLHFFA, int OBBICPDEHIK, out RaycastHit PFMMHOHNIAA, bool IAKDLKGODBA = true)
	{
		if (IGDNDKGPKKB == null)
		{
			PFMMHOHNIAA = default;
			return false;
		}
		Ray ray = IGDNDKGPKKB.ScreenPointToRay(IKHLMFFFDNL);
		if (IAKDLKGODBA)
		{
			Debug.DrawRay(ray.origin, ray.direction * PPIOGCLHFFA, Color.yellow, 20f);
		}
		return Physics.Raycast(ray, out PFMMHOHNIAA, PPIOGCLHFFA, OBBICPDEHIK);
	}

	public static bool POJKNIKOEMA()
	{
		try
		{
			Type type = Type.GetType("GF2.SDK.PlatformLoginManager, MICASDK");
			if (type == null)
			{
				return false;
			}
			PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if (property == null)
			{
				return false;
			}
			object value = property.GetValue(null);
			if (value == null)
			{
				return false;
			}
			MethodInfo method = type.GetMethod("isGooglePackage", BindingFlags.Instance | BindingFlags.Public);
			if (method == null)
			{
				return false;
			}
			return (bool)method.Invoke(value, null);
		}
		catch
		{
			return false;
		}
	}
}
