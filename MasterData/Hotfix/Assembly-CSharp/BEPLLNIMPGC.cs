using System;
using CommonFrameWork;
using GF.DarKov.AVG;

internal sealed class BEPLLNIMPGC : ANIPIMKLNGF, IDisposable
{
	private readonly Action KKOBJDGLDJF;

	private readonly OJMNPJOEMOE GKOLDPGENGJ = new OJMNPJOEMOE();

	private Action<DarKovAVGDebugOverlay> OJNLLIDKJNH;

	private Action<string> IIDLGENPNAA;

	private JMONJFCHFJH IJABHLGPCHN;

	private long FEGDEHANAHA;

	private float KCDHABCBIFB;

	private bool DIBKKHLOIFC;

	private IADNPNEBHAG LCHJEOPGGJH;

	public bool KPBAMJJPMJB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool DNGJFJKKMAF => true;

	public bool MBIOBHIEBGK => DIBKKHLOIFC;

	public DHGFHPBEKHN.CBDILAGHPPG APCHGALNNDA
	{
		get
		{
			if (!LBKIEKEGODH.KAKGOBDGHCI())
			{
				return DHGFHPBEKHN.CBDILAGHPPG.PC;
			}
			return DHGFHPBEKHN.CBDILAGHPPG.Mobile;
		}
	}

	private void HKJMBHGKHNA(string PGJKIKKCAPJ)
	{
		Action<string> iIDLGENPNAA = IIDLGENPNAA;
		IIDLGENPNAA = null;
		OJNLLIDKJNH = null;
		iIDLGENPNAA?.Invoke(PGJKIKKCAPJ);
	}

	public void Dispose()
	{
		try
		{
			ENGADFKMDHK();
		}
		finally
		{
			GKOLDPGENGJ.Dispose();
		}
	}

	public BEPLLNIMPGC(Action FNMMBOGECDA)
	{
		KKOBJDGLDJF = FNMMBOGECDA;
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (!DIBKKHLOIFC && OJNLLIDKJNH != null)
		{
			KCDHABCBIFB -= PHLIBECGKMO;
			if (KCDHABCBIFB <= 0f)
			{
				HKJMBHGKHNA("局外 AVG 面板加载超时（15 秒）");
			}
		}
	}

	public void ENGADFKMDHK()
	{
		if (!DIBKKHLOIFC)
		{
			DIBKKHLOIFC = true;
			OJNLLIDKJNH = null;
			IIDLGENPNAA = null;
			AIHGCILOFAB();
			IADNPNEBHAG lCHJEOPGGJH = LCHJEOPGGJH;
			LCHJEOPGGJH = null;
			lCHJEOPGGJH?.NICDPNMGFDC();
		}
	}

	internal void HGEDFCCBHAA(IADNPNEBHAG DOOKDDOEPED)
	{
		if (DIBKKHLOIFC || LCHJEOPGGJH != DOOKDDOEPED)
		{
			return;
		}
		Action<DarKovAVGDebugOverlay> oJNLLIDKJNH = OJNLLIDKJNH;
		Action<string> iIDLGENPNAA = IIDLGENPNAA;
		OJNLLIDKJNH = null;
		IIDLGENPNAA = null;
		try
		{
			DOOKDDOEPED.JDJDMGCJHON.OJPNKMBCNJK(GKOLDPGENGJ);
			oJNLLIDKJNH?.Invoke(DOOKDDOEPED.JDJDMGCJHON);
		}
		catch (Exception ex)
		{
			iIDLGENPNAA?.Invoke(ex.ToString());
		}
	}

	public LIDFFAJJMIN EDIGFOHFJPF()
	{
		return GKOLDPGENGJ;
	}

	internal void EGHPPCJIHKA(IADNPNEBHAG DOOKDDOEPED)
	{
		LCHJEOPGGJH = DOOKDDOEPED;
	}

	public bool HDCMPNJIAFN(DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		return MAEPMKEJFOH.DPDOMOFBFAB(NMLOGDNDIPP, out PGJKIKKCAPJ);
	}

	private void AIHGCILOFAB()
	{
		if (IJABHLGPCHN != null && IJABHLGPCHN.IKGLCCPIDLH() == FEGDEHANAHA && !IJABHLGPCHN.CHBHOPHEGHL())
		{
			IJABHLGPCHN.OFCHJEBIIKP();
		}
		IJABHLGPCHN = null;
	}

	internal void PONADDHFEOA(IADNPNEBHAG DOOKDDOEPED)
	{
		if (!DIBKKHLOIFC && DOOKDDOEPED == LCHJEOPGGJH)
		{
			KKOBJDGLDJF?.Invoke();
		}
	}

	public void PGGIPMNNIKI(Action<DarKovAVGDebugOverlay> JGOKJJCEKEH, Action<string> LEDAMGMLLHI)
	{
		if (DIBKKHLOIFC)
		{
			LEDAMGMLLHI("局外 AVG 会话已关闭");
			return;
		}
		OJNLLIDKJNH = JGOKJJCEKEH;
		IIDLGENPNAA = LEDAMGMLLHI;
		KCDHABCBIFB = 15f;
		IJABHLGPCHN = Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(41225, this, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: false);
		FEGDEHANAHA = IJABHLGPCHN?.IKGLCCPIDLH() ?? 0;
		if (DIBKKHLOIFC)
		{
			AIHGCILOFAB();
		}
		else if (IJABHLGPCHN == null)
		{
			HKJMBHGKHNA("局外 AVG 面板打开请求失败");
		}
	}

	internal void CDDLNIODIEJ(string PGJKIKKCAPJ)
	{
		HKJMBHGKHNA(PGJKIKKCAPJ);
	}
}
