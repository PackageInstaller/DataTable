using System.Collections.Generic;
using CommonFrameWork;

internal static class JJGEFJPCBGF
{
	private static readonly HashSet<string> PCCHIIJPKMF = new HashSet<string>();

	public static List<GAOOFLGBMEG> DIIELFEDCEA(uint PAPNJOHELJJ, uint GFBACICECDP)
	{
		List<GAOOFLGBMEG> list = new List<GAOOFLGBMEG>();
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(PAPNJOHELJJ, ignoreEmpty: true);
		LFFFNDMKMHG lFFFNDMKMHG = LBKIEKEGODH.DKLNOPHLLNM(PAPNJOHELJJ, GFBACICECDP);
		if (dataById == null || dataById.AKCFCEBEBLD != 1 || lFFFNDMKMHG == null)
		{
			return list;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < lFFFNDMKMHG.JGGPDFPGMML.Count; i++)
		{
			uint num = lFFFNDMKMHG.JGGPDFPGMML[i];
			if (!hashSet.Add(num) || !JMAAHFPIFGJ.FAADLNPLJGA(num, GFBACICECDP, out var FJLPDJOIEAI))
			{
				continue;
			}
			NLPOGECFGFG dataById2 = LKPKEOCIFAI.AELAIPDMBEE.GetDataById(FJLPDJOIEAI, ignoreEmpty: true);
			if (dataById2 == null || dataById2.JOJEAODDCHL != num || dataById2.CNIAKPFKFJF != GFBACICECDP)
			{
				NHADPLDNKPF($"出生点配置缺失或等级不一致 stage={PAPNJOHELJJ}, spawn={num}, uid={FJLPDJOIEAI}");
				continue;
			}
			bool flag = JMAAHFPIFGJ.JDLHMPHBDDD(dataById2.OPADFCOKLIM, out var PLDNADKNAIA);
			if (!flag)
			{
				NHADPLDNKPF($"出生点坐标缺失 stage={PAPNJOHELJJ}, spawn={num}, uid={FJLPDJOIEAI}");
			}
			list.Add(new GAOOFLGBMEG
			{
				KNPNPCECFFF = AHLHMLDPFNL.FKEOEKIOIKN(num),
				PCHJHNEAPGG = i + 1,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(2020118, (i + 1).ToString("D2")),
				PCPFALMGEFF = Singleton<MHJIIPMGNOD>.Instance.NNLPNAOJDOJ(dataById2),
				IGPHADGBGBG = flag,
				BMPKMJAHGJB = PLDNADKNAIA
			});
		}
		if (Singleton<MHJIIPMGNOD>.Instance.FKNIONPPBME(PAPNJOHELJJ))
		{
			bool flag2 = Singleton<MHJIIPMGNOD>.Instance.IHBLALMOPHI(PAPNJOHELJJ, out var OPADFCOKLIM);
			if (!flag2)
			{
				NHADPLDNKPF("死亡点坐标缺失 stage=" + PAPNJOHELJJ);
			}
			GAOOFLGBMEG gAOOFLGBMEG = new GAOOFLGBMEG
			{
				KNPNPCECFFF = AHLHMLDPFNL.LFKNJJOCMHA,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(2020112),
				PCPFALMGEFF = true,
				IGPHADGBGBG = flag2,
				BMPKMJAHGJB = OPADFCOKLIM
			};
			foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.PBKDJDIEMAG.DCPHHGHPFED)
			{
				gAOOFLGBMEG.IBBMHJNHDDI.Add(new JGIJGAGPOJD(item.Key, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L), item.Value));
			}
			gAOOFLGBMEG.IBBMHJNHDDI.Sort((JGIJGAGPOJD a, JGIJGAGPOJD b) => a.HFECNFHCGGM.CompareTo(b.HFECNFHCGGM));
			list.Add(gAOOFLGBMEG);
		}
		KPHLJIBOOHP.IEHIOEDNFAH(list);
		return list;
	}

	private static void NHADPLDNKPF(string DKMPBDOFJNA)
	{
		PCCHIIJPKMF.Add(DKMPBDOFJNA);
	}
}
