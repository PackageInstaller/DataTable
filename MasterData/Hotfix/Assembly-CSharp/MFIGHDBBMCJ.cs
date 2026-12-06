using System;
using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using UnityEngine;

public class MFIGHDBBMCJ
{
	public const char JHHJMBGDIJN = '/';

	private static StringBuilder JIGGKMGINCO = new StringBuilder(100);

	private bool IPMOEKJNBNN;

	private int AIEPMKPPPME;

	private int LFABFHHICFI;

	private int CJPBFFJCGGM;

	private bool AJGMHNHBBNH;

	private List<Action<string, int>> EGJDCODJFBK;

	private Dictionary<string, MFIGHDBBMCJ> DGPGNMMDGAM;

	public string IDCDGIOHPGO;

	public bool HAJIDHAOLJF;

	public string LAIGGDHAOMK;

	public MFIGHDBBMCJ NMMILDIJDLE;

	public Func<MFIGHDBBMCJ, int> GLOMABFJPLO;

	public uint ACLCIKLAFPD;

	public bool BPKBEEDKILM;

	public object LCHDHKPOFMB;

	public int CAFFOFCAJFM;

	public long NEBKDCHAHCG;

	public float FCHIGLJAMEH;

	public float GBFIFEENHNL;

	public Dictionary<string, MFIGHDBBMCJ> DPOGGFKLJLI => DGPGNMMDGAM;

	public bool HLOEDEFKPEA
	{
		get
		{
			if (DGPGNMMDGAM != null)
			{
				return DGPGNMMDGAM.Count > 0;
			}
			return false;
		}
	}

	public bool NFFDALKHCBI
	{
		get
		{
			if (EGJDCODJFBK != null)
			{
				return EGJDCODJFBK.Count > 0;
			}
			return false;
		}
	}

	public bool FLBPHLBFBFO
	{
		get
		{
			if (GLOMABFJPLO == null && !HLOEDEFKPEA)
			{
				return !NFFDALKHCBI;
			}
			return false;
		}
	}

	public bool LNJIBHAJNFB
	{
		get
		{
			return IPMOEKJNBNN;
		}
		set
		{
			if (value)
			{
				FCHIGLJAMEH = Time.time;
				Singleton<EDKIFPKEJCF>.Instance.PNIILJALJIK(LAIGGDHAOMK);
			}
			if (IPMOEKJNBNN != value)
			{
				IPMOEKJNBNN = value;
				if (IPMOEKJNBNN)
				{
					GBFIFEENHNL = Time.time;
				}
			}
		}
	}

	public int INADLADDJKH()
	{
		if (!LNJIBHAJNFB)
		{
			return AIEPMKPPPME;
		}
		LNJIBHAJNFB = false;
		if (!AJGMHNHBBNH)
		{
			JGJIODNDMON();
			return AIEPMKPPPME;
		}
		long ticks = DateTime.Now.Ticks;
		JGJIODNDMON();
		NEBKDCHAHCG += DateTime.Now.Ticks - ticks;
		CAFFOFCAJFM++;
		return AIEPMKPPPME;
	}

	public void JGJIODNDMON(bool KAFPNLFOCHP = true, bool HGINAFNHHAC = true)
	{
		if (KAFPNLFOCHP)
		{
			CJPBFFJCGGM = 0;
			if (DGPGNMMDGAM != null)
			{
				Dictionary<string, MFIGHDBBMCJ>.Enumerator enumerator = DGPGNMMDGAM.GetEnumerator();
				while (enumerator.MoveNext())
				{
					MFIGHDBBMCJ value = enumerator.Current.Value;
					CJPBFFJCGGM += value.INADLADDJKH();
				}
			}
		}
		if (HGINAFNHHAC)
		{
			LFABFHHICFI = 0;
			if (ACLCIKLAFPD == 0 || Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(ACLCIKLAFPD))
			{
				if (GLOMABFJPLO != null)
				{
					try
					{
						LFABFHHICFI = GLOMABFJPLO(this);
					}
					catch (Exception message)
					{
						Debug.LogError(message);
					}
				}
				LFABFHHICFI += (GGHBPPOLGAP() ? 1 : 0);
			}
		}
		AIEPMKPPPME = LFABFHHICFI + CJPBFFJCGGM;
	}

	public void GFPAMDNHMFG(string IDCDGIOHPGO)
	{
		if (!string.IsNullOrEmpty(IDCDGIOHPGO) && DGPGNMMDGAM != null)
		{
			DGPGNMMDGAM.Remove(IDCDGIOHPGO);
		}
	}

	public bool GGHBPPOLGAP()
	{
		if (ACLCIKLAFPD == 0 || !BPKBEEDKILM)
		{
			return false;
		}
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GKADDKCAKHN($"red_point_watch_{ACLCIKLAFPD}"), 0) == 0;
	}

	public MFIGHDBBMCJ NOAFENKALJC(string GOPEPKAOADD, bool CPHIFOPJLLM = true)
	{
		if (DGPGNMMDGAM != null && DGPGNMMDGAM.TryGetValue(GOPEPKAOADD, out var value))
		{
			return value;
		}
		if (!CPHIFOPJLLM)
		{
			return null;
		}
		return OGGJBHGOCNC(GOPEPKAOADD);
	}

	public void FMLMHBDEDPL(Action<string, int> LBMGENDDBAI)
	{
		if (EGJDCODJFBK != null)
		{
			int num = EGJDCODJFBK.IndexOf(LBMGENDDBAI);
			if (num >= 0)
			{
				EGJDCODJFBK.ENLPLKELCGK(num);
			}
		}
	}

	public void POCNHPBALGK()
	{
		if (ACLCIKLAFPD != 0 && BPKBEEDKILM)
		{
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GKADDKCAKHN($"red_point_watch_{ACLCIKLAFPD}"), 1);
			LNJIBHAJNFB = true;
		}
	}

	public MFIGHDBBMCJ LONAFOFADDI(string GOPEPKAOADD)
	{
		return NOAFENKALJC(GOPEPKAOADD, CPHIFOPJLLM: false);
	}

	public void IGIKOLDFCDG(Action<string, int> LBMGENDDBAI)
	{
		if (EGJDCODJFBK == null)
		{
			EGJDCODJFBK = new List<Action<string, int>>(10);
		}
		if (EGJDCODJFBK.IndexOf(LBMGENDDBAI) >= 0)
		{
			Debug.LogError("RedPoint Can Not Bind Same CallBack");
		}
		else
		{
			EGJDCODJFBK.Add(LBMGENDDBAI);
		}
	}

	public MFIGHDBBMCJ()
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

	public void EEPPDLNBIKJ()
	{
		if (EGJDCODJFBK == null)
		{
			return;
		}
		for (int i = 0; i < EGJDCODJFBK.Count; i++)
		{
			try
			{
				EGJDCODJFBK.get_Item(i)?.Invoke(IDCDGIOHPGO, INADLADDJKH());
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("RedPoint Execute Change CallBack Error：{0}  {1}", LAIGGDHAOMK, ex);
			}
		}
	}

	public MFIGHDBBMCJ OGGJBHGOCNC(string GOPEPKAOADD)
	{
		if (DGPGNMMDGAM == null)
		{
			DGPGNMMDGAM = new Dictionary<string, MFIGHDBBMCJ>(10);
		}
		DGPGNMMDGAM.Remove(GOPEPKAOADD);
		JIGGKMGINCO.Clear();
		if (!HAJIDHAOLJF)
		{
			JIGGKMGINCO.Append(LAIGGDHAOMK);
			JIGGKMGINCO.Append('/');
		}
		JIGGKMGINCO.Append(GOPEPKAOADD);
		MFIGHDBBMCJ mFIGHDBBMCJ = new MFIGHDBBMCJ();
		mFIGHDBBMCJ.LAIGGDHAOMK = JIGGKMGINCO.ToString();
		mFIGHDBBMCJ.IDCDGIOHPGO = GOPEPKAOADD;
		mFIGHDBBMCJ.CAFFOFCAJFM = 0;
		mFIGHDBBMCJ.NEBKDCHAHCG = 0L;
		mFIGHDBBMCJ.LNJIBHAJNFB = true;
		mFIGHDBBMCJ.AIEPMKPPPME = 0;
		mFIGHDBBMCJ.NMMILDIJDLE = this;
		DGPGNMMDGAM.set_Item(GOPEPKAOADD, mFIGHDBBMCJ);
		return mFIGHDBBMCJ;
	}
}
