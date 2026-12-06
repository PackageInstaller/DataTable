using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class ANGIIBJNGCO : NNOCOMOKKFG
{
	public const int HFMNEJPCECG = 31536000;

	public const int NLFNKMNKNPG = 2592000;

	public const int OOHDGCGCAOJ = 86400;

	public const int IKFDNDMFOGA = 3600;

	public const int AGKEGHLHJKP = 60;

	public const int OCJMOIHPJKL = 1000;

	public const int NLPLGCOPFJE = 86400000;

	public DateTime NBEJMHAFIBI = new DateTime(1970, 1, 1, 0, 0, 0);

	public static float LMPKNNDBFFF;

	public static float GCICGHHNOPN;

	public static int EKBHLHACOJD;

	public static float MDIJHOFAPFM;

	public static float PHLIBECGKMO = -1f;

	[CompilerGenerated]
	private long DACBPAFGLJJ__BackingField;

	[CompilerGenerated]
	private long DCDDPODELDL__BackingField;

	[CompilerGenerated]
	private string MNCEDDHFIPB__BackingField;

	private int ACLHJAFMIAI;

	private long AGABBMDJAHN;

	private long NHIIIPCPCDJ;

	private Stopwatch KFBFIOEABEJ = new Stopwatch();

	private const float EJOEPLJIGNI = 10f;

	private bool DHJEDCLCGMO;

	private float OKFIMMFJGCG;

	private long OCJJDDMEOML;

	private Stopwatch CEMEFHELFEL = new Stopwatch();

	private bool KCILNKKMMAA;

	public long OJPOCMDFMIN
	{
		[CompilerGenerated]
		get
		{
			return DACBPAFGLJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DACBPAFGLJJ__BackingField = value;
		}
	}

	public long ABFNBPIGDKB
	{
		[CompilerGenerated]
		get
		{
			return DCDDPODELDL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCDDPODELDL__BackingField = value;
		}
	}

	public string KJKLDBJBDJP
	{
		[CompilerGenerated]
		get
		{
			return MNCEDDHFIPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MNCEDDHFIPB__BackingField = value;
		}
	}

	public long NLKIGOMBHCK
	{
		get
		{
			if (AGABBMDJAHN > 0)
			{
				return AGABBMDJAHN + KFBFIOEABEJ.ElapsedMilliseconds;
			}
			return 0L;
		}
	}

	public long GGNNKGBNGOM
	{
		get
		{
			if (OCJJDDMEOML > 0)
			{
				return OCJJDDMEOML + CEMEFHELFEL.ElapsedMilliseconds;
			}
			return 0L;
		}
	}

	public uint PIBJDNNLLEP()
	{
		return (uint)(LHBHOPPFPMG() - NHIIIPCPCDJ);
	}

	public long DHFFIBBPEBM(int CHELPAKEKJD)
	{
		int num = 3600 * CHELPAKEKJD * 1000 % 86400000;
		long num2 = LHBHOPPFPMG() % 86400000;
		if (num2 > num)
		{
			return 86400000 - (num2 - num);
		}
		return num - num2;
	}

	protected override void OONPKLNIDAK()
	{
	}

	public static long JDNBPIFEEDM(long LJBCIJEOMPN)
	{
		long num = LJBCIJEOMPN / 1000;
		long num2 = LJBCIJEOMPN % 1000;
		return num + ((num2 > 0) ? 1 : 0);
	}

	public long LHBHOPPFPMG()
	{
		return NLKIGOMBHCK;
	}

	public DateTime PGMDKBJFEKO(long IIFDOICBDHI)
	{
		return NBEJMHAFIBI.AddMilliseconds(IIFDOICBDHI + 3600 * ACLHJAFMIAI * 1000);
	}

	public long FACJDBLALEI(int DGGJLOCIMGF, long IIFDOICBDHI, int CHELPAKEKJD, int FAANHOOCANF, int HDONKAAPFGN)
	{
		long num = IIFDOICBDHI + DGGJLOCIMGF * 3600;
		long num2 = num % 86400;
		return num - num2 - DGGJLOCIMGF * 3600 + CHELPAKEKJD * 3600 + FAANHOOCANF * 60 + HDONKAAPFGN;
	}

	public void IGNCPNFCICE(bool KCILNKKMMAA)
	{
		this.KCILNKKMMAA = KCILNKKMMAA;
		if (KCILNKKMMAA)
		{
			CEMEFHELFEL.Stop();
		}
		else
		{
			CEMEFHELFEL.Start();
		}
	}

	public void JONPPGGOPGF()
	{
		ICGIBJMKKJL.JDBICMFCDPD("发现延迟过高 执行时间修正");
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime > OKFIMMFJGCG)
		{
			OEOLOOODKJA();
			OKFIMMFJGCG = unscaledTime + 10f;
		}
	}

	public DateTime FECOMACFCLA()
	{
		return ENCAHLGAKIC(ACLHJAFMIAI, GGNNKGBNGOM);
	}

	public unsafe DateTime LIFOJDBMJJE()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: ldloc 2 (out-of-bounds)*/;
		_ = 1.8934695664653185E-52;
		_ = 4;
		/*Error near IL_000e: Invalid branch target*/;
	}

	public DateTime LBHIHKPJKKK()
	{
		return ENCAHLGAKIC(LMOIOFCHLEE(), NLKIGOMBHCK);
	}

	public DateTime CBCNNKJLJCM(long IIFDOICBDHI)
	{
		string text = KJKLDBJBDJP;
		if (!(text == "UTC"))
		{
			if (text == "CST")
			{
				return ENCAHLGAKIC(LMOIOFCHLEE(), IIFDOICBDHI);
			}
			return default;
		}
		return ENCAHLGAKIC(LMOIOFCHLEE(), IIFDOICBDHI).ToUniversalTime();
	}

	public async void HJMPLOHIMMH(long BOAHOACNDFO)
	{
		AGABBMDJAHN = BOAHOACNDFO;
		KFBFIOEABEJ.Restart();
		ICGIBJMKKJL.JDBICMFCDPD($"当前系统时间 currentSync = {BOAHOACNDFO} clientCurrent = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()} deltaTime = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - BOAHOACNDFO}");
	}

	public static long CMFECAEOBAL(long GBCDHGCNHLD)
	{
		return GBCDHGCNHLD * 1000;
	}

	public long GAOABOHLEPN()
	{
		return NLKIGOMBHCK + (long)ACLHJAFMIAI * 3600000L;
	}

	public static DateTime CBAFFMCGPNI()
	{
		WebRequest webRequest = null;
		WebResponse webResponse = null;
		WebHeaderCollection webHeaderCollection = null;
		_ = string.Empty;
		try
		{
			webRequest = WebRequest.Create("https://gf2.sunborngame.com/");
			webRequest.Timeout = 1000;
			webRequest.Credentials = CredentialCache.DefaultCredentials;
			webResponse = webRequest.GetResponse();
			webHeaderCollection = webResponse.Headers;
			string[] allKeys = webHeaderCollection.AllKeys;
			foreach (string text in allKeys)
			{
				if (text == "Date")
				{
					return DateTime.Parse(((NameValueCollection)webHeaderCollection).get_Item(text));
				}
			}
			return default;
		}
		catch (Exception)
		{
			return default;
		}
		finally
		{
			webRequest?.Abort();
			webResponse?.Close();
			webHeaderCollection?.Clear();
		}
	}

	public (int, int, int, int, int, int) LNPIALDGJAO(long IIFDOICBDHI)
	{
		float num = Mathf.Abs(NLKIGOMBHCK - IIFDOICBDHI);
		return FPMICKDLHEM((long)num);
	}

	public void OAPFHIICBMJ(long BOAHOACNDFO)
	{
		OCJJDDMEOML = BOAHOACNDFO;
		if (KCILNKKMMAA)
		{
			CEMEFHELFEL.Reset();
		}
		else
		{
			CEMEFHELFEL.Restart();
		}
		ICGIBJMKKJL.JDBICMFCDPD($"当前系统时停影响时间 currentSync = {BOAHOACNDFO} clientCurrent = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()} deltaTime = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - BOAHOACNDFO}");
	}

	public long PNNHGNDDOAE()
	{
		return (long)(DateTime.UtcNow - NBEJMHAFIBI).TotalSeconds;
	}

	private DateTime ENCAHLGAKIC(int CFABGGLCDGO, long IIFDOICBDHI)
	{
		return NBEJMHAFIBI.AddMilliseconds(IIFDOICBDHI + 3600 * CFABGGLCDGO * 1000);
	}

	private async void OEOLOOODKJA()
	{
		OAKCLMEECME oAKCLMEECME = new OAKCLMEECME();
		long currentTime = LHBHOPPFPMG();
		oAKCLMEECME.JHOIKBGPPNG = new FFJEBPMCEOM();
		oAKCLMEECME.JHOIKBGPPNG.LMGLMILCJKI = new IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM();
		BICICPEDOMD item = (await oAKCLMEECME.OGFHOPDKPGI<BICICPEDOMD, OAKCLMEECME>()).Item1;
		if (item != null)
		{
			IFILKDMKPLN.ANFEBAFKMFM.CKPCEJBAGLM cKPCEJBAGLM = item.KMJFHKHIHJC.LMGLMILCJKI;
			long num = LHBHOPPFPMG();
			long num2 = cKPCEJBAGLM.BJEOOKEKOGM.ToDateTimeOffset().ToUnixTimeMilliseconds();
			long num3 = cKPCEJBAGLM.MJDFFPGFNFC.ToDateTimeOffset().ToUnixTimeMilliseconds();
			long num4 = (num - currentTime - (num2 - num3)) / 2;
			AGABBMDJAHN = num3 + num4;
			KFBFIOEABEJ.Restart();
			ICGIBJMKKJL.JDBICMFCDPD($" rttHalf = {num4} last = {currentTime} 修正当前系统时间 currentSync = {AGABBMDJAHN} clientCurrent = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()} deltaTime = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - AGABBMDJAHN}");
		}
	}

	public long FILBKOHJFPH()
	{
		return JDNBPIFEEDM(NLKIGOMBHCK);
	}

	public long OLLONENOIAJ(long IEFLHPNJDMA)
	{
		return IEFLHPNJDMA * 1000 - LHBHOPPFPMG();
	}

	public long DJBFOIBNMOB()
	{
		return NHIIIPCPCDJ;
	}

	public unsafe DateTime LIFOJDBMJJE(long IIFDOICBDHI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: ldloc 2 (out-of-bounds)*/;
		_ = 1.8934695664653185E-52;
		_ = 4;
		/*Error near IL_000e: Invalid branch target*/;
	}

	public int OMFMEBEFKKI()
	{
		return ACLHJAFMIAI;
	}

	public static (int, int, int, int) JHBKCFGJIMI(long FNFPILMENJB)
	{
		FNFPILMENJB = (long)((float)FNFPILMENJB * 0.001f);
		int item = (int)FNFPILMENJB / 86400;
		FNFPILMENJB %= 86400;
		int item2 = (int)FNFPILMENJB / 3600;
		FNFPILMENJB %= 3600;
		int item3 = (int)FNFPILMENJB / 60;
		int item4 = (int)FNFPILMENJB % 60;
		return (item, item2, item3, item4);
	}

	public void BNCOMODFJMF(long ONMNBCGFDLA)
	{
		OJPOCMDFMIN = ONMNBCGFDLA;
	}

	public (int, int, int, int, int, int) FPMICKDLHEM(long FNFPILMENJB)
	{
		FNFPILMENJB = (long)((float)FNFPILMENJB * 0.001f);
		int item = (int)FNFPILMENJB / 31536000;
		FNFPILMENJB %= 31536000;
		int item2 = (int)FNFPILMENJB / 2592000;
		FNFPILMENJB %= 2592000;
		int item3 = (int)FNFPILMENJB / 86400;
		FNFPILMENJB %= 86400;
		int item4 = (int)FNFPILMENJB / 3600;
		FNFPILMENJB %= 3600;
		int item5 = (int)FNFPILMENJB / 60;
		int item6 = (int)FNFPILMENJB % 60;
		return (item, item2, item3, item4, item5, item6);
	}

	public void PHMLJJGHBGD(long ONMNBCGFDLA)
	{
		ABFNBPIGDKB = ONMNBCGFDLA;
	}

	public void KIAOPHLNECC(long BOAHOACNDFO, long PFMINPJLLGN)
	{
		NHIIIPCPCDJ = BOAHOACNDFO;
		KFBFIOEABEJ.Restart();
		OCJJDDMEOML = PFMINPJLLGN;
		CEMEFHELFEL.Restart();
	}

	public long PEMKKMIBNIL(int DGGJLOCIMGF, int EKCNEEEADNC, int AHJGAFOLMPA, int NPFIMMGKEMM, int CHELPAKEKJD, int FAANHOOCANF, int HDONKAAPFGN)
	{
		return (long)new DateTime(EKCNEEEADNC, AHJGAFOLMPA, NPFIMMGKEMM, CHELPAKEKJD, FAANHOOCANF, HDONKAAPFGN).AddSeconds(DGGJLOCIMGF * 3600).Subtract(NBEJMHAFIBI).TotalSeconds;
	}

	public long BDNGJOHGKGH()
	{
		return GGNNKGBNGOM;
	}

	public long DPNHHMCGAOC(long MCNGALPCIAK)
	{
		return MCNGALPCIAK - LHBHOPPFPMG();
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		LMPKNNDBFFF = Time.time;
		GCICGHHNOPN = Time.realtimeSinceStartup;
		EKBHLHACOJD = Time.frameCount;
		MDIJHOFAPFM = Time.unscaledDeltaTime;
		PHLIBECGKMO = Time.deltaTime;
	}

	public static int LMOIOFCHLEE()
	{
		return int.Parse(DateTime.Now.ToString("%z"));
	}

	public DateTime IGFMDIMCKDI(long IIFDOICBDHI)
	{
		return ENCAHLGAKIC(LMOIOFCHLEE(), IIFDOICBDHI * 1000);
	}

	public override void FAGHHFMMNLH()
	{
	}

	public bool HHMBAKMHEOP(long AIOBFCPDEMK)
	{
		long num = JDNBPIFEEDM(NLKIGOMBHCK);
		return AIOBFCPDEMK > num + 1;
	}

	public static long MLIDIELCCBF()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ - 5 < -2129185995)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Stack underflow*/;
		_ = 1.557209E-31f;
		/*Error near IL_0013: Invalid branch target*/;
	}

	public void BGNKKMBOCLJ()
	{
		LoggerHelper.Error($"ServerTimeStamp = {LHBHOPPFPMG()} " + $"lastServerTimeStamp = {AGABBMDJAHN} " + $"clientSystem = {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()} " + $"lerpTime = {OJPOCMDFMIN} " + $"lastServerTimeStamp = {AGABBMDJAHN}" + $"deltaT = {KFBFIOEABEJ.ElapsedMilliseconds}" + $"lastServerBulletTimeStamp = {OCJJDDMEOML}" + $"bulletDeltaT = {CEMEFHELFEL.ElapsedMilliseconds}");
	}
}
