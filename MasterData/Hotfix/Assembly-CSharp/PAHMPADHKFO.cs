using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class PAHMPADHKFO : Singleton<PAHMPADHKFO>
{
	public const int DFJBDFGCMEN = 2;

	private Dictionary<uint, AJKNCHEJGEA> LPGGAHIMEID = new Dictionary<uint, AJKNCHEJGEA>();

	private bool JNEJMOLIOGC;

	public bool BACDOINBNCC => JNEJMOLIOGC;

	private void DCMHGOAMIEE(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void MANJEDLAIMN(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void EGMGMDELJJN(LCMOEJCJLPJ APGDOBGPBLP)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = (int)(APGDOBGPBLP.IAOOMKHPKAL - num + 2);
		if (LPGGAHIMEID.ContainsKey(APGDOBGPBLP.BJHIGAPDGBP))
		{
			if (num2 <= 0)
			{
				OFONCFIHOAK(APGDOBGPBLP);
				LPGGAHIMEID.Remove(APGDOBGPBLP.BJHIGAPDGBP);
			}
			else
			{
				LPGGAHIMEID.set_Item(APGDOBGPBLP.BJHIGAPDGBP, Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL((float)num2 * 1f, OFONCFIHOAK, APGDOBGPBLP));
			}
		}
		else if (num2 <= 0)
		{
			OFONCFIHOAK(APGDOBGPBLP);
		}
		else
		{
			LPGGAHIMEID.set_Item(APGDOBGPBLP.BJHIGAPDGBP, Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL((float)num2 * 1f, OFONCFIHOAK, APGDOBGPBLP));
		}
	}

	private void OFONCFIHOAK(object LLJMDMEOLKJ)
	{
		LCMOEJCJLPJ lCMOEJCJLPJ = LLJMDMEOLKJ as LCMOEJCJLPJ;
		if (LPGGAHIMEID.ContainsKey(lCMOEJCJLPJ.BJHIGAPDGBP))
		{
			LPGGAHIMEID.Remove(lCMOEJCJLPJ.BJHIGAPDGBP);
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = (int)(lCMOEJCJLPJ.IAOOMKHPKAL - num + 2);
		if (num2 >= 0)
		{
			LPGGAHIMEID.set_Item(lCMOEJCJLPJ.BJHIGAPDGBP, Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL((float)num2 * 1f, OFONCFIHOAK, lCMOEJCJLPJ));
			return;
		}
		switch ((OAABKHMOLPJ)lCMOEJCJLPJ.BJHIGAPDGBP)
		{
		case OAABKHMOLPJ.GelinnaRefresh:
			CEALEAPOLLB();
			EHEIMMLJODI();
			break;
		case OAABKHMOLPJ.SimulateBattleRefresh:
			JPOGAALFDAD();
			break;
		case OAABKHMOLPJ.DormRefresh:
			BDJMFLCBBAC();
			break;
		case OAABKHMOLPJ.DayQuery:
			LJFDBAGCDDM();
			Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB();
			break;
		case OAABKHMOLPJ.WeekQuery:
			BLMDCPPNNPE();
			Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB();
			break;
		case OAABKHMOLPJ.AdvancedTrainingRewardRefresh:
			POHJEFDBHFF();
			break;
		case OAABKHMOLPJ.GuildDailyRefresh:
			BBCJFDJILLK();
			break;
		case OAABKHMOLPJ.GuildWeeklyRefresh:
			GPAFIAKJMCA();
			break;
		case OAABKHMOLPJ.SimTrainingRefresh:
			PJHOALHOMBM();
			break;
		case OAABKHMOLPJ.RaidTimesRefresh:
			ICJEABJFBFG();
			break;
		case OAABKHMOLPJ.CheckInRefresh:
			IMEDHOBBBIP();
			break;
		case OAABKHMOLPJ.BlackmartetRefresh:
			JHCEOIMBKEM();
			break;
		}
	}

	private void JJOIHGIGCKJ(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void DDGMDHFOGGN(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(130002u, null, null));
		}
	}

	private void FIJNDGCCPID(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void BLMDCPPNNPE()
	{
		ALGHIEPOGIG(5, FOBOMINDNOF);
	}

	private void FOBOMINDNOF(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AGKJLBKOCMD>(AFKDMDMGOAJ.MsgScTimers, LCOMJLLIPNL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMMCIMCHKLJ>(AFKDMDMGOAJ.MsgScTimerRefresh, ELLGKHDEPID);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BEKMNFJMIBP>(AFKDMDMGOAJ.MsgScServerTimeForceChange, GHLKEOIDCKE);
	}

	private void ELLGKHDEPID(BMMCIMCHKLJ FJIJPJEHALB)
	{
		EGMGMDELJJN(FJIJPJEHALB.FPBLDEELLAG);
	}

	private void ICJEABJFBFG()
	{
		ALGHIEPOGIG(10, MANJEDLAIMN);
	}

	public void HIEEPMPIBJD()
	{
		JNEJMOLIOGC = false;
		LPGGAHIMEID.Clear();
	}

	public void LBNBOAMOMMO(bool KBLPNDEHMNA)
	{
		JNEJMOLIOGC = KBLPNDEHMNA;
	}

	private void PJHOALHOMBM()
	{
		ALGHIEPOGIG(9, CIKBOOOPKBD);
	}

	private void LJFDBAGCDDM()
	{
		ALGHIEPOGIG(4, MGDCMEJELPF);
	}

	private void JHCEOIMBKEM()
	{
		ALGHIEPOGIG(12, GPJEBDKHEBB);
		Singleton<OILGONAIODM>.Instance.BGGEILMNFNL();
	}

	public void ALGHIEPOGIG(byte PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DMKFNGNNKAJ dMKFNGNNKAJ = new DMKFNGNNKAJ();
		dMKFNGNNKAJ.BJHIGAPDGBP = PAPJDGEPNMB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dMKFNGNNKAJ, JJKNCOLEFOO);
	}

	private void JPMMJFOBIEL(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	public uint DEEJKOIAODA(byte PAPJDGEPNMB)
	{
		if (LPGGAHIMEID.ContainsKey(PAPJDGEPNMB))
		{
			return (uint)LPGGAHIMEID.get_Item((uint)PAPJDGEPNMB).FHGFCABIMMN;
		}
		return 0u;
	}

	private void GPJEBDKHEBB(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void EKCHLADFJNB(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void NEHGFHIPHKP(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void IMEDHOBBBIP()
	{
		if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(901053), null, (object param) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		}
		ALGHIEPOGIG(11, EKCHLADFJNB);
	}

	public void AGMHNKFFHGI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DLJPMJOJGJN dKMPBDOFJNA = new DLJPMJOJGJN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void LCOMJLLIPNL(AGKJLBKOCMD FJIJPJEHALB)
	{
		LCMOEJCJLPJ[] array = global::BNOGCDNJEAB<LCMOEJCJLPJ>.ILEAJJLLNBK(FJIJPJEHALB.OACLEKMCLAH);
		foreach (LCMOEJCJLPJ aPGDOBGPBLP in array)
		{
			EGMGMDELJJN(aPGDOBGPBLP);
		}
	}

	private void BBCJFDJILLK()
	{
		ALGHIEPOGIG(7, FIJNDGCCPID);
	}

	private void GHLKEOIDCKE(BEKMNFJMIBP IHIJNGMLPPK)
	{
		LPGGAHIMEID.Clear();
		AGMHNKFFHGI();
		Singleton<MessageSystemEx>.Instance.SendMessage(5009u, null);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AGKJLBKOCMD>(AFKDMDMGOAJ.MsgScTimers, LCOMJLLIPNL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BMMCIMCHKLJ>(AFKDMDMGOAJ.MsgScTimerRefresh, ELLGKHDEPID);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BEKMNFJMIBP>(AFKDMDMGOAJ.MsgScServerTimeForceChange, GHLKEOIDCKE);
	}

	private void BDJMFLCBBAC()
	{
		ALGHIEPOGIG(3, DCMHGOAMIEE);
	}

	private void GPAFIAKJMCA()
	{
		ALGHIEPOGIG(8, AJAJPFEOCPJ);
	}

	private void KKKDHKABCOE(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void DHEPEOCDLBI(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(5007u, null, null));
		}
	}

	private void AJAJPFEOCPJ(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void CIKBOOOPKBD(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void JPOGAALFDAD()
	{
		ALGHIEPOGIG(2, KKKDHKABCOE);
	}

	public uint PIBDFLGGBLM(uint PAPJDGEPNMB)
	{
		if (LPGGAHIMEID.ContainsKey(PAPJDGEPNMB))
		{
			AJKNCHEJGEA aJKNCHEJGEA = LPGGAHIMEID.get_Item(PAPJDGEPNMB);
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			return (uint)(((LCMOEJCJLPJ)aJKNCHEJGEA.MDOEPDEILIN).IAOOMKHPKAL - num + 2);
		}
		return 0u;
	}

	private void MGDCMEJELPF(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}
	}

	private void EHEIMMLJODI()
	{
		ALGHIEPOGIG(1, DHEPEOCDLBI);
	}

	private void CEALEAPOLLB()
	{
		ALGHIEPOGIG(1, DDGMDHFOGGN);
	}

	private void POHJEFDBHFF()
	{
		ALGHIEPOGIG(6, JJOIHGIGCKJ);
	}
}
