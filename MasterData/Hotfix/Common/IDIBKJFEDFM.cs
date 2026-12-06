using System;
using System.Collections.Generic;
using System.Text;
using GF2.Battle.Meta;
using GF2.Data;

internal static class IDIBKJFEDFM
{
	public static string CBODKGFACFL(this AKMOPIFGKBB IEELGIJIDAL, JHIPCCLDIPC EDLHCDFGJPN, bool KMDALGIBIPJ = true)
	{
		if (IEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eGrid)
		{
			string text = $"格子:{IEELGIJIDAL.BJHIGAPDGBP}";
			if (KMDALGIBIPJ)
			{
				text = text.DFPOFIMEDNN();
			}
			return text;
		}
		return IEELGIJIDAL.LHDLJFHBFHA.CBODKGFACFL(EDLHCDFGJPN);
	}

	public static string NNKAAOLBKJO(this KPMGCBPIFBH EKPJEDFPBNJ, JHIPCCLDIPC EDLHCDFGJPN, bool CKNABJCPOBK = true, bool IEOJCEPENCI = false, Action<DevelopProperty, StringBuilder> EKKHGACDHMG = null)
	{
		StringBuilder stringBuilder = EDLHCDFGJPN.CPMBOCBABCN.NOADEBEKHEE;
		stringBuilder.Clear();
		if (EDLHCDFGJPN.PFHFHCMBHBP != null && EKPJEDFPBNJ != null)
		{
			MMLFBPDHPKM AAKDAINNPBB;
			if (EDLHCDFGJPN.PFHFHCMBHBP.OMMMKJMJCDA(EKPJEDFPBNJ, out var OCMBBOHMIPN))
			{
				stringBuilder.Append("[当前生命段]:").Append(OCMBBOHMIPN.OFNKJBBOGNO).Append(" 千分比:")
					.Append(OCMBBOHMIPN.PODLKKFAKFG())
					.Append(" 剩余分段:")
					.Append(OCMBBOHMIPN.OAHDPNMNEPF)
					.Append(" \n");
			}
			else if (EKPJEDFPBNJ.CIDMEPDFGNC(out AAKDAINNPBB))
			{
				stringBuilder.Append("此单位无生命段 \n");
			}
		}
		List<PABCGBMBIHK> list = global::CBJBMMNFNCJ<List<PABCGBMBIHK>>.BPNNBLKPKGL();
		foreach (DevelopProperty item in NALGPDJGEOG.PEKIFAEDCJA)
		{
			int num = EKPJEDFPBNJ.JMJGDAGECHD(item, IEOJCEPENCI);
			list.Clear();
			EKPJEDFPBNJ.ODIKGDBLNNN(item, list);
			EKKHGACDHMG?.Invoke(item, stringBuilder);
			if (CKNABJCPOBK && num == 0 && list.Count == 0)
			{
				continue;
			}
			stringBuilder.Append("[").Append(item.MCKNADGBMFK()).Append("]:")
				.Append(num)
				.Append(" \n");
			stringBuilder.Append("加成");
			if (list.Count > 0)
			{
				foreach (PABCGBMBIHK item2 in list)
				{
					int value = item2.JAPPLGPFMGJ?.NGPABPFGPOL ?? 0;
					stringBuilder.AppendLine().Append("[Buff名称: RepBuffTitle]  ").Append("来自：")
						.Append(item2.HDNOFLPMLOE.CBODKGFACFL(EDLHCDFGJPN))
						.Append(" 提供的Buff：")
						.Append("[RepBuff]")
						.Append(item2.MCECGOJNAPA)
						.Append("[/RepBuff]")
						.Append("， 设置值类型：")
						.Append(item2.BAMMBMIOCGE.ToString())
						.Append(" 层数：")
						.Append(value)
						.Append(" 加成固定值-")
						.Append(item2.MOEPAANILKE.ToString())
						.Append(" 表达式结果:")
						.Append(item2.EAOLAHMKDDN(0, out var PLDNADKNAIA) ? PLDNADKNAIA : (-1))
						.Append("，千分比-")
						.Append(item2.LKEFNJGIDOM.ToString())
						.Append(" 表达式结果:")
						.Append(item2.EAOLAHMKDDN(1, out var PLDNADKNAIA2) ? PLDNADKNAIA2 : (-1));
					if (item2.BKJKBGOFLPJ != 0)
					{
						stringBuilder.Append("，数值提升千分比:").Append(item2.BKJKBGOFLPJ);
					}
					stringBuilder.Append("\n");
				}
			}
			else
			{
				stringBuilder.AppendLine();
			}
		}
		global::CBJBMMNFNCJ<List<PABCGBMBIHK>>.ReleaseGlobal(list);
		return stringBuilder.ToString();
	}

	public static string NNKAAOLBKJO(this Unique DOGCJFDKLOB, JHIPCCLDIPC EDLHCDFGJPN, bool CKNABJCPOBK = true, bool IEOJCEPENCI = false, Action<DevelopProperty, StringBuilder> EKKHGACDHMG = null)
	{
		return EDLHCDFGJPN.IDHPIPJFOED.DNBBMBFIJIP(DOGCJFDKLOB).NNKAAOLBKJO(EDLHCDFGJPN, CKNABJCPOBK, IEOJCEPENCI, EKKHGACDHMG);
	}

	public static string CBODKGFACFL(this Unique DOGCJFDKLOB, JHIPCCLDIPC EDLHCDFGJPN, bool KMDALGIBIPJ = true)
	{
		KPMGCBPIFBH kPMGCBPIFBH = EDLHCDFGJPN.IDHPIPJFOED.DNBBMBFIJIP(DOGCJFDKLOB);
		if (kPMGCBPIFBH == null)
		{
			return DOGCJFDKLOB.BitId.ToString();
		}
		return kPMGCBPIFBH.CBODKGFACFL(EDLHCDFGJPN);
	}

	public static string CBODKGFACFL(this Unique DOGCJFDKLOB, INNEPKDCCGK LBAGFFMFJLC, bool KMDALGIBIPJ = true)
	{
		if (LBAGFFMFJLC.EDAKGPGPHHA is JHIPCCLDIPC jHIPCCLDIPC)
		{
			KPMGCBPIFBH kPMGCBPIFBH = jHIPCCLDIPC.IDHPIPJFOED.DNBBMBFIJIP(DOGCJFDKLOB);
			if (kPMGCBPIFBH == null)
			{
				return DOGCJFDKLOB.BitId.ToString();
			}
			return kPMGCBPIFBH.CBODKGFACFL(jHIPCCLDIPC);
		}
		return string.Empty;
	}

	public static string CBODKGFACFL(this JGLEJONPJJG FOKCCMBPPMC, JHIPCCLDIPC EDLHCDFGJPN, bool KMDALGIBIPJ = true)
	{
		if (FOKCCMBPPMC == null)
		{
			return string.Empty;
		}
		KPMGCBPIFBH kPMGCBPIFBH = EDLHCDFGJPN.IDHPIPJFOED.DNBBMBFIJIP(new Unique(FOKCCMBPPMC.GPNEDNDNELJ));
		if (kPMGCBPIFBH == null)
		{
			return FOKCCMBPPMC.GPNEDNDNELJ.ToString();
		}
		return kPMGCBPIFBH.CBODKGFACFL(EDLHCDFGJPN);
	}

	public static string CBODKGFACFL(this JGLEJONPJJG FOKCCMBPPMC, INNEPKDCCGK LBAGFFMFJLC, bool KMDALGIBIPJ = true)
	{
		if (FOKCCMBPPMC == null)
		{
			return string.Empty;
		}
		return new Unique(FOKCCMBPPMC.GPNEDNDNELJ).CBODKGFACFL(LBAGFFMFJLC, KMDALGIBIPJ);
	}

	public static string CBODKGFACFL(this KPMGCBPIFBH EKPJEDFPBNJ, JHIPCCLDIPC EDLHCDFGJPN)
	{
		return $"{EKPJEDFPBNJ.MOLMKCBPIAH}-{EKPJEDFPBNJ.LHDLJFHBFHA.BitId}";
	}
}
