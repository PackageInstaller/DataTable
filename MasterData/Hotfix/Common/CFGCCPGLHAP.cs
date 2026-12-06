using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using GF2.Battle.Meta;

internal static class CFGCCPGLHAP
{
	[ThreadStatic]
	public static StringBuilder JIGGKMGINCO;

	public static StringBuilder KOFNKACNCPI
	{
		get
		{
			if (JIGGKMGINCO == null)
			{
				JIGGKMGINCO = new StringBuilder(512);
			}
			return JIGGKMGINCO;
		}
	}

	public static string NEJAGDBHALI(bool PLDNADKNAIA, ulong NCOLMEDOOPD, ulong NGEMBDAELLJ, ulong COMOPPJNCBP, bool FCKAKENJMOB, bool LCHEENAAGGA)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【BuffType检测结果为】：").Append(PLDNADKNAIA).Append("。检测过程：【ignoreType】：")
			.Append(FCKAKENJMOB)
			.Append("，配置为")
			.Append(NGEMBDAELLJ)
			.Append("实际为")
			.Append(COMOPPJNCBP)
			.Append(",【Type】：")
			.Append(LCHEENAAGGA)
			.Append("，配置为")
			.Append(NCOLMEDOOPD)
			.Append("实际为")
			.Append(COMOPPJNCBP)
			.ToString();
	}

	public static string CDFIHKEHKGD(bool PLDNADKNAIA, long GABEIIPCIGC, long MIJJKPOPDOJ)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【元素检测结果为】：").Append(PLDNADKNAIA).Append(",配置为")
			.Append(GABEIIPCIGC)
			.Append("实际为")
			.Append(MIJJKPOPDOJ)
			.ToString();
	}

	public static string CBICOFMOKKM(string MGECHKNIMJO, ENBCHGELAGL MMDGLOHFCFI, long MCECGOJNAPA, long GFOOCHEGJGC, long PAPJDGEPNMB, long HAJKJNDDNEG)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【事件类型】").Append(MGECHKNIMJO).Append("【trigger类型ID】")
			.Append(PAPJDGEPNMB)
			.Append(" 触发成功【所属buff】")
			.Append(MCECGOJNAPA)
			.Append("，【触发者】")
			.Append(MMDGLOHFCFI.PGLIFEADPLM.ToString())
			.Append("，【承受者】")
			.Append(MMDGLOHFCFI.CJFMKBOELMI.ToString())
			.ToString();
	}

	[CompilerGenerated]
	internal static void FIFHNFHIHJN(IReadOnlyList<int> KLBLOMOGOCG)
	{
		KOFNKACNCPI.Append('[');
		for (int i = 0; i < KLBLOMOGOCG.Count; i++)
		{
			KOFNKACNCPI.Append(KLBLOMOGOCG.get_Item(i));
			KOFNKACNCPI.Append(',');
		}
		KOFNKACNCPI.Append(']');
	}

	public static string NMJNMECLKHE(PLLLEGPMKCI CHLOOJCBMLD, List<int> PGMPLPNNHJD, int DFLNDEKBEJD)
	{
		KOFNKACNCPI.Clear();
		KOFNKACNCPI.Append("【Buff数量监听结果为】").Append((DFLNDEKBEJD > 0) ? "True" : "False").Append("  相关配置 【监视BuffType】:")
			.Append(CHLOOJCBMLD.PDAEPIJEKCP)
			.Append("  【忽略BuffType】:")
			.Append(CHLOOJCBMLD.BBHGGMAIJAJ)
			.Append("  【BuffClassId】:")
			.Append(CHLOOJCBMLD.HMPOILIBPBA)
			.Append("  【BuffId】:");
		FIFHNFHIHJN(CHLOOJCBMLD.MCECGOJNAPA);
		KOFNKACNCPI.Append("  【存储变量值】:").Append(CHLOOJCBMLD.JJCODHDLMKA).Append("  【赋值方式】:")
			.Append(CHLOOJCBMLD.MOPHPBCLPIB.AOGICOKKCMM())
			.AppendLine()
			.Append("  将要结算的BuffId:");
		FIFHNFHIHJN(PGMPLPNNHJD);
		KOFNKACNCPI.Append("  符合条件的Buff数量:").Append(DFLNDEKBEJD);
		return KOFNKACNCPI.ToString();
	}

	public static string LCLGPFAICMI(bool PLDNADKNAIA, long JDIOPLGDMBD, long HIIBMOPEOBI)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【BuffClass检测结果为】：").Append(PLDNADKNAIA).Append("。检测过程：【实际buffId】：")
			.Append(JDIOPLGDMBD)
			.Append("，【配置Class】：")
			.Append(HIIBMOPEOBI)
			.ToString();
	}

	public static string FIHLFKLNBLB(CHAOEKHDHFF PAPJDGEPNMB, long PACEHGNDCPD, long KENKMEECPPA, long IEELGIJIDAL, bool PLDNADKNAIA)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【Condition检测】【Type】：").Append(PAPJDGEPNMB).Append("，【TypeID】：")
			.Append(PACEHGNDCPD)
			.Append("，【ConditionID】：")
			.Append(KENKMEECPPA)
			.Append("，【最终检测结果】：")
			.Append(PLDNADKNAIA)
			.ToString();
	}

	public static string ENMAHOHKPAH(bool PLDNADKNAIA, long IHCHOJFOAAJ, long NLNIODAMACF, long AHODKMPDNEP, long HIDMHKCBMGC, bool CBCGLEHOJCP, bool CNAEFEOPFPD)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【法术场检测】:").Append(PLDNADKNAIA).Append("【检测过程】：【法术场id】：")
			.Append(IHCHOJFOAAJ)
			.Append("【法术场组类】：")
			.Append(NLNIODAMACF)
			.Append("，【范围最小值】：")
			.Append(AHODKMPDNEP)
			.Append("，【范围最大值】：")
			.Append(HIDMHKCBMGC)
			.Append("，【是否存在】：")
			.Append(CBCGLEHOJCP)
			.Append("，【实际】：")
			.Append(CNAEFEOPFPD)
			.ToString();
	}

	public static string LDNPLPOANHG(NBHGBMOLMBH OEHBJHOIKDN)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【所属skill】：").Append(OEHBJHOIKDN.AOLNEMEDBHL.PIEMDGAANNC).Append("\n【所属buff】：")
			.Append(OEHBJHOIKDN.AOLNEMEDBHL.GGFDMPGBHHE)
			.Append("\n【Maker】:")
			.Append(OEHBJHOIKDN.HDNOFLPMLOE.ToString())
			.Append("\n【Target】:")
			.Append(OEHBJHOIKDN.CJFMKBOELMI.ToString())
			.ToString();
	}

	public static string MIAKEDHJJBI(bool PLDNADKNAIA, IReadOnlyList<int> KDGILEPLEGG, long JDIOPLGDMBD)
	{
		KOFNKACNCPI.Clear();
		KOFNKACNCPI.Append("【BuffID检测结果为】：").Append(PLDNADKNAIA).Append("。检测过程：【实际】：")
			.Append(JDIOPLGDMBD)
			.Append("，【配置】：");
		for (int i = 0; i < KDGILEPLEGG.Count; i++)
		{
			KOFNKACNCPI.Append(KDGILEPLEGG.get_Item(i)).Append("/");
		}
		return KOFNKACNCPI.ToString();
	}

	public static string KJEHNNNEBGC(bool PLDNADKNAIA, bool FMDDONDECMJ, bool FGFDEEDIBAO, long GPNEDNDNELJ, long CEDMECLDPKK, string GNNNDOEBKNB, List<Unique> FIHNFFKHICD, long AAHOMNPAEOA, long MIOBHBFJFGC)
	{
		KOFNKACNCPI.Clear();
		KOFNKACNCPI.Append("【").Append(GNNNDOEBKNB).Append("范围阵营监测带summon结果为】：")
			.Append(PLDNADKNAIA)
			.Append("。检测过程：【范围检测】：")
			.Append(FMDDONDECMJ)
			.Append("，配置为")
			.Append(AAHOMNPAEOA)
			.Append(",【阵营检测】：")
			.Append(FGFDEEDIBAO)
			.Append("【")
			.Append(GNNNDOEBKNB)
			.Append("】：")
			.Append(GPNEDNDNELJ)
			.Append("，阵营：")
			.Append(MIOBHBFJFGC)
			.Append("，【owner】：")
			.Append(CEDMECLDPKK)
			.Append("，【summonID】：");
		foreach (Unique item in FIHNFFKHICD)
		{
			KOFNKACNCPI.Append(item.ToString()).Append("/");
		}
		return KOFNKACNCPI.ToString();
	}

	public static string PMCLCBKPBNC(bool PLDNADKNAIA, long DMLAAAJAFLL, long HIDMHKCBMGC)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【数量检测结果为】：").Append(PLDNADKNAIA).Append(" 配置为")
			.Append(DMLAAAJAFLL)
			.Append("实际为")
			.Append(HIDMHKCBMGC)
			.ToString();
	}

	public static string PCCCIIIPNAH(bool PLDNADKNAIA, bool GABEIIPCIGC, bool MIJJKPOPDOJ)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【掩体减伤检测结果为】：").Append(PLDNADKNAIA).Append(",配置为")
			.Append(GABEIIPCIGC)
			.Append("实际为")
			.Append(MIJJKPOPDOJ)
			.ToString();
	}

	public static string GHBGGOCOHAN(bool PLDNADKNAIA, long DPDLIBIBEPA, long OHMCCMEMEEC, bool DJDIEELCCBG, List<CGDNCFOLPIG> DPEPHAICLOO = null, long IHCHOJFOAAJ = -1L)
	{
		KOFNKACNCPI.Clear();
		KOFNKACNCPI.Append("【cd检测】:").Append(PLDNADKNAIA).Append("【检测过程】：【类型】：")
			.Append(DPDLIBIBEPA)
			.Append("【type】：")
			.Append(OHMCCMEMEEC)
			.Append(",【是否处于cd】：")
			.Append(DJDIEELCCBG)
			.Append("。实际：【检测技能】");
		if (DPEPHAICLOO != null)
		{
			foreach (CGDNCFOLPIG item in DPEPHAICLOO)
			{
				KOFNKACNCPI.Append(item.IMMLAELBCLA).Append("/");
			}
		}
		if (IHCHOJFOAAJ != -1)
		{
			KOFNKACNCPI.Append(IHCHOJFOAAJ).Append("/");
		}
		return KOFNKACNCPI.ToString();
	}

	public static string BBKFDHKMAMF(bool PLDNADKNAIA, int[] KDGILEPLEGG, long FIJKBPEJJIO)
	{
		KOFNKACNCPI.Clear();
		KOFNKACNCPI.Append("【AbilityId检测结果为】：").Append(PLDNADKNAIA).Append("。检测过程：【实际】：")
			.Append(FIJKBPEJJIO)
			.Append("，【配置】：");
		foreach (int value in KDGILEPLEGG)
		{
			KOFNKACNCPI.Append(value).Append("/");
		}
		return KOFNKACNCPI.ToString();
	}

	public static string NNLLOLEABMO(bool PLDNADKNAIA, long DMLAAAJAFLL, bool HIDMHKCBMGC)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【暴击检测结果为】：").Append(PLDNADKNAIA).Append(",配置为")
			.Append(DMLAAAJAFLL)
			.Append("实际为")
			.Append(HIDMHKCBMGC)
			.ToString();
	}

	public static string CDFIHKEHKGD(bool PLDNADKNAIA, string GABEIIPCIGC, long MIJJKPOPDOJ)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【元素检测结果为】：").Append(PLDNADKNAIA).Append(",配置为")
			.Append(GABEIIPCIGC)
			.Append("实际为")
			.Append(MIJJKPOPDOJ)
			.ToString();
	}

	public static string PBIFEINBPHD(long IHCHOJFOAAJ)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("所属BuffId:").Append(IHCHOJFOAAJ).ToString();
	}

	public static string DAMLGAAPAGN(bool PAPJDGEPNMB, long KMBKLPPPGEG, long DMDICJMKEIG, long MMNMDBMPGAN, long NOAFIFBGIOI, long MFLNODGEOPH)
	{
		KOFNKACNCPI.Clear();
		bool value = MFLNODGEOPH >= KMBKLPPPGEG && MFLNODGEOPH <= DMDICJMKEIG;
		return KOFNKACNCPI.Append("【").Append(PAPJDGEPNMB ? "周围友军数量" : "周围敌军数量").Append("】:")
			.Append(value)
			.Append("。【检测过程】：【最小值】：")
			.Append(KMBKLPPPGEG)
			.Append("，【最大值】：")
			.Append(DMDICJMKEIG)
			.Append("【范围最小值】：")
			.Append(MMNMDBMPGAN)
			.Append("，【范围最大值】：")
			.Append(NOAFIFBGIOI)
			.Append(" ,【实际数量】：")
			.Append(MFLNODGEOPH)
			.ToString();
	}

	public static string JJBOHJKFLOF(bool PLDNADKNAIA, bool FMDDONDECMJ, bool FGFDEEDIBAO, Unique GPNEDNDNELJ, Unique CEDMECLDPKK, string GNNNDOEBKNB, long AAHOMNPAEOA, long MIOBHBFJFGC)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【").Append(GNNNDOEBKNB).Append("范围阵营监测结果为】：")
			.Append(PLDNADKNAIA)
			.Append("。检测过程：【范围检测】：")
			.Append(FMDDONDECMJ)
			.Append("，配置为")
			.Append(AAHOMNPAEOA)
			.Append(",【阵营检测】：")
			.Append(FGFDEEDIBAO)
			.Append("【")
			.Append(GNNNDOEBKNB)
			.Append("】：")
			.Append(GPNEDNDNELJ.ToString())
			.Append("，阵营：")
			.Append(MIOBHBFJFGC)
			.Append("，【owner】：")
			.Append(CEDMECLDPKK.ToString())
			.ToString();
	}

	internal static string CBICOFMOKKM(string MGECHKNIMJO, ENBCHGELAGL MMDGLOHFCFI, long MCECGOJNAPA, Unique GFOOCHEGJGC, FIEGMODNALK PAPJDGEPNMB, Unique HAJKJNDDNEG)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【事件类型】").Append(MGECHKNIMJO).Append("【trigger类型ID】")
			.Append((long)PAPJDGEPNMB)
			.Append(" 触发成功【所属buff】")
			.Append(MCECGOJNAPA)
			.Append("，【触发者】")
			.Append(MMDGLOHFCFI.PGLIFEADPLM.ToString())
			.Append("，【承受者】")
			.Append(MMDGLOHFCFI.CJFMKBOELMI.ToString())
			.ToString();
	}

	public static string PKIPIIMJIEH(long MCECGOJNAPA)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【所属BuffID】").Append(MCECGOJNAPA).ToString();
	}

	public static string MDEGOGLJMOH(long GPAOPDMHHFH, Unique GFOOCHEGJGC, HOOKCBGHHLC DMOMMIEEBIO)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【技能id】").Append(GPAOPDMHHFH).Append("，【释放者】")
			.Append(GFOOCHEGJGC.ToString())
			.Append("，【封装模式】")
			.Append(DMOMMIEEBIO.IJIKJPIEEGG)
			.Append("，【技能标签】")
			.Append(DMOMMIEEBIO.LCHEENAAGGA)
			.Append("，【施法范围】")
			.Append(DMOMMIEEBIO.DCJAIDFJCGB)
			.Append("，【生效范围】")
			.Append(DMOMMIEEBIO.FJGNLLKNIHD)
			.Append("，【索敌类型】")
			.Append(DMOMMIEEBIO.ICMBLMOGINJ)
			.ToString();
	}

	public static string BFFIMIKJCIG(bool PLDNADKNAIA, bool FCKAKENJMOB, bool LCHEENAAGGA, ulong EEMBCJOEPCI, ulong FMKFFKMDHDA, ulong HIDMHKCBMGC)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【AbilityTag检测结果为】：").Append(PLDNADKNAIA).Append("。检测过程：【ignoreTag】：")
			.Append(FCKAKENJMOB)
			.Append("，配置为")
			.Append(EEMBCJOEPCI)
			.Append("实际为")
			.Append(HIDMHKCBMGC)
			.Append(",【tag】：")
			.Append(LCHEENAAGGA)
			.Append("，配置为")
			.Append(FMKFFKMDHDA)
			.Append(" 实际为")
			.Append(HIDMHKCBMGC)
			.ToString();
	}

	public static string CPPCOEEDEJH(bool PLDNADKNAIA, long MEEPBPJJGMN)
	{
		bool value = PLDNADKNAIA;
		if (MEEPBPJJGMN == -1)
		{
			value = true;
		}
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【Move检测结果为】：").Append(value).ToString();
	}

	public static string CLIFJLFGKHP(bool DMABCFMOFHP)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("【最终结果】：").Append(DMABCFMOFHP ? "成功" : "失败").ToString();
	}

	public static string COPOLGOFDLM(long IHCHOJFOAAJ)
	{
		KOFNKACNCPI.Clear();
		return KOFNKACNCPI.Append("所属技能id:").Append(IHCHOJFOAAJ).ToString();
	}
}
