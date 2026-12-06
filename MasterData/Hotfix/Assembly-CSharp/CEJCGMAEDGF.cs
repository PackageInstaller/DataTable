using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class CEJCGMAEDGF : ECBEDNOMCAB
{
	private Dictionary<int, INHMPGLAMAO> JHNJBGEOMKO;

	private INHMPGLAMAO INFPLDDFNHO;

	private AFGEFMIOIBP JOGNHEEIIJF = new AFGEFMIOIBP();

	public INHMPGLAMAO FMMKLFMDLEN => INFPLDDFNHO;

	private void KFDPMKCCBFP()
	{
		if (JHNJBGEOMKO == null)
		{
			JHNJBGEOMKO = new Dictionary<int, INHMPGLAMAO>(10);
			JHNJBGEOMKO.set_Item(1, (INHMPGLAMAO)new CDDHFFCOGOB());
			JHNJBGEOMKO.set_Item(2, (INHMPGLAMAO)new ECDNAGCAFOB());
			JHNJBGEOMKO.set_Item(4, (INHMPGLAMAO)new OFNOHANPEIF());
			JHNJBGEOMKO.set_Item(7, (INHMPGLAMAO)new GODGDALJJPB());
			JHNJBGEOMKO.set_Item(9, (INHMPGLAMAO)new FFFGJBPJCBF());
			JHNJBGEOMKO.set_Item(11, (INHMPGLAMAO)new EABDBMMOALC());
			JHNJBGEOMKO.set_Item(12, (INHMPGLAMAO)new JPLKCLAMPEP());
			JHNJBGEOMKO.set_Item(13, (INHMPGLAMAO)new ELFFKIELANB());
			JHNJBGEOMKO.set_Item(15, (INHMPGLAMAO)new PNOKHLCIHBG());
			JHNJBGEOMKO.set_Item(16, (INHMPGLAMAO)new GBFAHIDBABB());
			JHNJBGEOMKO.set_Item(17, (INHMPGLAMAO)new NOIPFOOMOJB());
			JHNJBGEOMKO.set_Item(18, (INHMPGLAMAO)new GMOBHIJOMFC());
			JHNJBGEOMKO.set_Item(19, (INHMPGLAMAO)new NMCCDNCDKFI());
			JHNJBGEOMKO.set_Item(20, (INHMPGLAMAO)new LLGGPFLBPJJ());
			JHNJBGEOMKO.set_Item(21, (INHMPGLAMAO)new ODBCNFNADEM());
			JHNJBGEOMKO.set_Item(22, (INHMPGLAMAO)new KDCOPNEBJLB());
			JHNJBGEOMKO.set_Item(23, (INHMPGLAMAO)new IBFJDPCGGPF());
			JHNJBGEOMKO.set_Item(24, (INHMPGLAMAO)new ELAPCAJFFAH());
			JHNJBGEOMKO.set_Item(25, (INHMPGLAMAO)new DPMGIIKMEOD());
			JHNJBGEOMKO.set_Item(26, (INHMPGLAMAO)new DBPJKPLFJCG());
			JHNJBGEOMKO.set_Item(27, (INHMPGLAMAO)new IHKFMOMFMKH());
			JHNJBGEOMKO.set_Item(28, (INHMPGLAMAO)new FLOJKCBJLJJ());
			JHNJBGEOMKO.set_Item(31, (INHMPGLAMAO)new JHEPNJGLHIM());
			JHNJBGEOMKO.set_Item(32, (INHMPGLAMAO)new PIEEIHLJCOM());
			JHNJBGEOMKO.set_Item(33, (INHMPGLAMAO)new JGNIOOFJLPI());
			JHNJBGEOMKO.set_Item(34, (INHMPGLAMAO)new KKMCIBBCJPF());
			JHNJBGEOMKO.set_Item(35, (INHMPGLAMAO)new KBFOEFLEHKF());
		}
	}

	private void HMKBDDMPDJN()
	{
		if (INFPLDDFNHO != null)
		{
			JPEAOPCAEDK.EBPLGDHFGAM("当前有正在执行的Event：" + INFPLDDFNHO.GetType());
			return;
		}
		if (!Singleton<HNODGCDADKL>.Instance.EHFLBBBHAKN(out var AKLHBKCMLKG))
		{
			JPEAOPCAEDK.EBPLGDHFGAM("所有事件全部处理完毕！");
			return;
		}
		if (AKLHBKCMLKG.ADBCFPCOCBP != JBMCOJOIJKO.FNFAPNNDOMG.JKLEEFFGAGM.BBFDOJAIBDH.None)
		{
			Singleton<HNODGCDADKL>.Instance.POMBGEAALGM(AKLHBKCMLKG.JMKIBEBPCIL);
			HMKBDDMPDJN();
			return;
		}
		INFPLDDFNHO = COJFMEEAMIF(AKLHBKCMLKG.PAPJDGEPNMB);
		if (INFPLDDFNHO == null)
		{
			HMKBDDMPDJN();
			return;
		}
		INFPLDDFNHO.DGFCIHCNDKP(AKLHBKCMLKG, JOGNHEEIIJF);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnControlDiceHide, null, null);
	}

	public static bool MGGKCHOAANE<T>() where T : INHMPGLAMAO
	{
		if (!(Singleton<JPEAOPCAEDK>.Instance.ABANDHNPMCN() is CEJCGMAEDGF cEJCGMAEDGF))
		{
			return false;
		}
		return cEJCGMAEDGF.FMMKLFMDLEN is T;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, global::LKIEDBJHDOG<JPEAOPCAEDK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnReceiveRichManEvent, LOGCMGJCHFH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnFinishedRichManEvent, NKNKGCCIKJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnRecordRichManEvent, GKMLIDKEEOH);
		if (INFPLDDFNHO != null)
		{
			INFPLDDFNHO.HOBJOPKIAIN();
			INFPLDDFNHO = null;
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnReceiveRichManEvent, LOGCMGJCHFH);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnFinishedRichManEvent, NKNKGCCIKJC);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnRecordRichManEvent, GKMLIDKEEOH);
		INFPLDDFNHO = null;
		Singleton<HNODGCDADKL>.Instance.DAFCHJDIHNG();
		Singleton<HAPJHGJPHMA>.Instance.MPHEOAJBPKB(0u, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
	}

	public override void OONPKLNIDAK(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		if (INFPLDDFNHO != null)
		{
			INFPLDDFNHO.HOBJOPKIAIN();
			INFPLDDFNHO = null;
		}
		if (JHNJBGEOMKO == null)
		{
			return;
		}
		foreach (KeyValuePair<int, INHMPGLAMAO> item in JHNJBGEOMKO)
		{
			item.Value.GCOIBHGFMOC();
		}
		JHNJBGEOMKO = null;
	}

	private INHMPGLAMAO COJFMEEAMIF(JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.OKGJFEPLFNP PAPJDGEPNMB)
	{
		if (JHNJBGEOMKO == null || !JHNJBGEOMKO.TryGetValue((int)PAPJDGEPNMB, out var value))
		{
			JPEAOPCAEDK.MLMGJKIELBH("不支持的RichManEvent：" + PAPJDGEPNMB);
			return null;
		}
		return value;
	}

	public static T NBGMBGPHAJP<T>() where T : INHMPGLAMAO
	{
		if (!(Singleton<JPEAOPCAEDK>.Instance.ABANDHNPMCN() is CEJCGMAEDGF cEJCGMAEDGF))
		{
			return null;
		}
		return cEJCGMAEDGF.FMMKLFMDLEN as T;
	}

	private void GKMLIDKEEOH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EAPNDGIMHNM iKDKPBFGCLO = (EAPNDGIMHNM)DKMPBDOFJNA.PGLIFEADPLM;
		COJFMEEAMIF(iKDKPBFGCLO.PAPJDGEPNMB)?.CFAGEAGKLIM(iKDKPBFGCLO, JOGNHEEIIJF);
	}

	private void NKNKGCCIKJC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INFPLDDFNHO = null;
		HMKBDDMPDJN();
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		KFDPMKCCBFP();
	}

	[CompilerGenerated]
	private void JMCHJKGCJJP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void LOGCMGJCHFH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
