using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FKFBKLPKHDB : Singleton<FKFBKLPKHDB>
{
	private List<uint> BDAIILECCPF = new List<uint>();

	private CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE GECMBLEDNMD;

	private List<CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE> KOFBEBIFEIF = new List<CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE>();

	private bool IJHAPPDBLLB;

	private uint DOADHECIBEE;

	private uint NHEMEONOGGG;

	private AJKNCHEJGEA DKMMIGFOINO;

	private AJKNCHEJGEA DAHEKPAEJIC;

	private const uint NHNKMBPDIMJ = 5u;

	public List<uint> KNDNJCPNBEN => BDAIILECCPF;

	public CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE ECHEPHFKBFB => GECMBLEDNMD;

	public List<CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE> KGEFKLPMOOD => KOFBEBIFEIF;

	public bool IHNLLJBCHIH => IJHAPPDBLLB;

	public uint FIHGCDNEOJA => DOADHECIBEE;

	public uint KJLEDNFPDCP => NHEMEONOGGG;

	public void FKLNCEIJEOF(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!MPFHFOPAMMD(IHCHOJFOAAJ))
		{
			GPDEBOFPDIA gPDEBOFPDIA = new GPDEBOFPDIA();
			gPDEBOFPDIA.PCILPNCKCPP = IHCHOJFOAAJ;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gPDEBOFPDIA, JJKNCOLEFOO);
		}
	}

	public bool IGEOKNILOCF()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(40001u);
	}

	public bool KMADHELAHJC(CLMHBFJCHPH.BKKMHJKDGPG.ODAKJEIPEDE DMLAAAJAFLL)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < DMLAAAJAFLL.ONICPOLHFEP)
		{
			return num >= DMLAAAJAFLL.INGKKACELNO;
		}
		return false;
	}

	public bool BLOKMGNPOPO(uint EKJGADMFLCP)
	{
		long hAKHMKADMOO = GBKMIEGOIBN(EKJGADMFLCP);
		return PlayerPrefs.GetInt(DIHKPGBKMMG(EKJGADMFLCP, hAKHMKADMOO), 0) == 1;
	}

	public void MKAMHBIIKHO(uint EKJGADMFLCP)
	{
		long hAKHMKADMOO = GBKMIEGOIBN(EKJGADMFLCP);
		PlayerPrefs.SetInt(DIHKPGBKMMG(EKJGADMFLCP, hAKHMKADMOO), 1);
	}

	public void CKNEDIBHJPK(uint IHCHOJFOAAJ)
	{
		NHEMEONOGGG = IHCHOJFOAAJ;
	}

	private string DIHKPGBKMMG(uint EKJGADMFLCP, long HAKHMKADMOO)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_CareFestival_{EKJGADMFLCP}_{HAKHMKADMOO}";
	}

	public bool KMADHELAHJC(uint EKJGADMFLCP)
	{
		if (GECMBLEDNMD != null && GECMBLEDNMD.BJHIGAPDGBP == EKJGADMFLCP)
		{
			return KMADHELAHJC(GECMBLEDNMD);
		}
		for (int i = 0; i < KOFBEBIFEIF.Count; i++)
		{
			if (KOFBEBIFEIF.get_Item(i).BJHIGAPDGBP == EKJGADMFLCP)
			{
				return KMADHELAHJC(KOFBEBIFEIF.get_Item(i));
			}
		}
		return false;
	}

	public void HCEEMGIDNGF(uint IHCHOJFOAAJ)
	{
		DOADHECIBEE = IHCHOJFOAAJ;
	}

	public void HIEEPMPIBJD()
	{
		BDAIILECCPF.Clear();
		GECMBLEDNMD = null;
		KOFBEBIFEIF.Clear();
		IJHAPPDBLLB = false;
		DOADHECIBEE = 0u;
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		if (DAHEKPAEJIC != null)
		{
			DAHEKPAEJIC.OFCHJEBIIKP();
			DAHEKPAEJIC = null;
		}
	}

	public bool DFPPMBMNPDF(uint GLMHFKJLMDP)
	{
		uint num = GLMHFKJLMDP % 1000;
		uint num2 = num / 32;
		uint oPADFCOKLIM = num % 32;
		string text = PlayerPrefs.GetString(EOPPKPBAIEJ(), string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(',');
			if (array.Length > num2)
			{
				return KBEBLHEANKM.KMNEKFMAEJL(uint.Parse(array[num2]), (int)oPADFCOKLIM) == 1;
			}
		}
		return false;
	}

	public void LAENPEDPEMM()
	{
		if (IGEOKNILOCF())
		{
			MJBEKHLIHCD dKMPBDOFJNA = new MJBEKHLIHCD();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		}
	}

	private void LEBIIELMMHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/| /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public bool MPFHFOPAMMD(uint IKFDAONOKLM)
	{
		for (int i = 0; i < KNDNJCPNBEN.Count; i++)
		{
			if (KNDNJCPNBEN.get_Item(i) == IKFDAONOKLM)
			{
				return true;
			}
		}
		return false;
	}

	private long GBKMIEGOIBN(uint EKJGADMFLCP)
	{
		long result = 0L;
		if (GECMBLEDNMD != null && GECMBLEDNMD.BJHIGAPDGBP == EKJGADMFLCP)
		{
			return GECMBLEDNMD.ONICPOLHFEP;
		}
		for (int i = 0; i < KOFBEBIFEIF.Count; i++)
		{
			if (KOFBEBIFEIF.get_Item(i).BJHIGAPDGBP == EKJGADMFLCP)
			{
				return KOFBEBIFEIF.get_Item(i).ONICPOLHFEP;
			}
		}
		return result;
	}

	private void FOCIOKMBPOD(CLMHBFJCHPH FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null)
		{
			return;
		}
		BDAIILECCPF.Clear();
		for (int i = 0; i < FJIJPJEHALB.HLDHDAEBLLE.Count; i++)
		{
			BDAIILECCPF.Add(FJIJPJEHALB.HLDHDAEBLLE[i]);
		}
		GECMBLEDNMD = null;
		KOFBEBIFEIF.Clear();
		for (int j = 0; j < FJIJPJEHALB.AANNPDJKDCL.Count; j++)
		{
			if (FJIJPJEHALB.AANNPDJKDCL[j] == null)
			{
				continue;
			}
			uint num = FJIJPJEHALB.AANNPDJKDCL[j].GAGFDKCIFKI;
			DFKIFNDGCDC dataById = LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(num);
			if (dataById != null)
			{
				if (dataById.PAPJDGEPNMB == 101)
				{
					GECMBLEDNMD = FJIJPJEHALB.AANNPDJKDCL[j];
				}
				else
				{
					KOFBEBIFEIF.Add(FJIJPJEHALB.AANNPDJKDCL[j]);
				}
			}
		}
		IJHAPPDBLLB = FJIJPJEHALB.GDHOGOBBAPD;
		Singleton<MessageSystemEx>.Instance.SendMessage(41101u, null);
		if (DAHEKPAEJIC != null)
		{
			DAHEKPAEJIC.OFCHJEBIIKP();
			DAHEKPAEJIC = null;
		}
		DAHEKPAEJIC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(3f, (object BPHHALPPCME) =>
		{
			EGMGMDELJJN();
		});
	}

	public AIBHALMFJAM EPNFAFBIBBC(uint DPBPDPNOHGB, uint GLMHFKJLMDP)
	{
		JFCNNMHJLMP dataById = LKPKEOCIFAI.MBMIPKLPDAJ.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				AIBHALMFJAM dataById2 = LKPKEOCIFAI.DHCELDPEEBN.GetDataById(item);
				if (dataById2 != null && dataById2.OLOJKOEMGAK == DPBPDPNOHGB)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	public void DHANMJGGAFN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, AHHLOJLFPGH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5009u, LEBIIELMMHI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLMHBFJCHPH>(AFKDMDMGOAJ.MsgScCareInfo, FOCIOKMBPOD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLPDDODFABJ>(AFKDMDMGOAJ.MsgScGetCareRewards, BMLDGGIFNMF);
	}

	public uint DKKBFJDODBO()
	{
		if (DOADHECIBEE != 0)
		{
			CELONHEICEF dataById = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(DOADHECIBEE);
			if (dataById != null)
			{
				DFKIFNDGCDC dataById2 = LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(dataById.EOBBHLLGECD);
				if (dataById2 != null)
				{
					return dataById2.INOBHKDOBAO;
				}
			}
		}
		return 0u;
	}

	private void EGMGMDELJJN()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Festival))
		{
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = NJLJGIPKOMP.MLKPLLMDONJ();
		uint num3 = NAMNFMGDLBP();
		num3 = ((num3 != 0) ? num3 : num2);
		uint num4 = (uint)((int)Math.Min(num2, num3) + UnityEngine.Random.Range(2, 5)) - num;
		DKMMIGFOINO = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num4, (object BPHHALPPCME) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/| /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		});
	}

	private void AHHLOJLFPGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is uint)
		{
			uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			if (num != 0 && num == 40001)
			{
				LAENPEDPEMM();
			}
		}
	}

	[CompilerGenerated]
	private void LJBOLFJALAI(object BPHHALPPCME)
	{
		EGMGMDELJJN();
	}

	private string EOPPKPBAIEJ()
	{
		long num = GBKMIEGOIBN(DOADHECIBEE);
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_CareFestivalGun_{DOADHECIBEE}_{num}";
	}

	private void BMLDGGIFNMF(CLPDDODFABJ FJIJPJEHALB)
	{
		if (!BDAIILECCPF.Contains(FJIJPJEHALB.PCILPNCKCPP))
		{
			BDAIILECCPF.Add(FJIJPJEHALB.PCILPNCKCPP);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41101u, null);
	}

	public uint NAMNFMGDLBP()
	{
		uint num = uint.MaxValue;
		if (GECMBLEDNMD != null)
		{
			num = Math.Min(num, (uint)GECMBLEDNMD.ONICPOLHFEP);
		}
		for (int i = 0; i < KOFBEBIFEIF.Count; i++)
		{
			num = Math.Min(num, (uint)KOFBEBIFEIF.get_Item(i).ONICPOLHFEP);
		}
		if (num == uint.MaxValue)
		{
			return 0u;
		}
		return num;
	}

	[CompilerGenerated]
	private void EPNHECJFJGN(object BPHHALPPCME)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/| /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, AHHLOJLFPGH);
		Singleton<MessageSystemEx>.Instance.AddListener(5009u, LEBIIELMMHI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLMHBFJCHPH>(AFKDMDMGOAJ.MsgScCareInfo, FOCIOKMBPOD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLPDDODFABJ>(AFKDMDMGOAJ.MsgScGetCareRewards, BMLDGGIFNMF);
	}

	public void GDMBDDEDOGE(uint GLMHFKJLMDP)
	{
		uint num = GLMHFKJLMDP % 1000;
		uint num2 = num / 32;
		uint oPADFCOKLIM = num % 32;
		string key = EOPPKPBAIEJ();
		string text = PlayerPrefs.GetString(key, string.Empty);
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(',');
			if (num2 < array.Length)
			{
				uint value = KBEBLHEANKM.MKNCHLIILMH(uint.Parse(array[num2]), (int)oPADFCOKLIM, 1);
				for (int i = 0; i < array.Length; i++)
				{
					if (i == num2)
					{
						stringBuilder.Append(value);
					}
					else
					{
						stringBuilder.Append(array[i]);
					}
					if (i < array.Length - 1)
					{
						stringBuilder.Append(',');
					}
				}
			}
			else
			{
				uint value = KBEBLHEANKM.MKNCHLIILMH(0u, (int)oPADFCOKLIM, 1);
				for (int j = 0; j < num2 + 1; j++)
				{
					if (j == num2)
					{
						stringBuilder.Append(value);
					}
					else if (j < array.Length)
					{
						stringBuilder.Append(array[j]);
					}
					else
					{
						stringBuilder.Append(0);
					}
					if (j < num2)
					{
						stringBuilder.Append(',');
					}
				}
			}
		}
		else
		{
			uint value = KBEBLHEANKM.MKNCHLIILMH(0u, (int)oPADFCOKLIM, 1);
			for (int k = 0; k < num2 + 1; k++)
			{
				if (k == num2)
				{
					stringBuilder.Append(value);
				}
				else
				{
					stringBuilder.Append(0);
				}
				if (k < num2)
				{
					stringBuilder.Append(',');
				}
			}
		}
		PlayerPrefs.SetString(key, stringBuilder.ToString());
	}

	public int HMEEHDOJGED()
	{
		return KOFBEBIFEIF.Count;
	}
}
