using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class PPJADKLCJLA : PIGNBOCOGBL
{
	private NDHMMAOAIGH FNJEFADAHPE;

	private NDHMMAOAIGH ONEHEBGKNAO;

	private List<uint> KKLNCEHIIAJ;

	private IOBBKKODLHL GDOKHMHOCKH;

	private Dictionary<int, HashSet<PFACLNFAHKH>> JOHDGFCOIHP;

	private Action<IOBBKKODLHL, List<uint>> GABHIJJKEOE;

	private Action<NDHMMAOAIGH, NDHMMAOAIGH, bool, IOBBKKODLHL> JBGGGIMEAMA;

	private bool GLHCCJJBFHG(uint IIGGBACFMON, bool LOGAHEGLDCE)
	{
		if (LOGAHEGLDCE)
		{
			JABKANNGELA jABKANNGELA = ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON);
			if (jABKANNGELA.FMNMBEOGKJD(ONEHEBGKNAO))
			{
				return false;
			}
			jABKANNGELA.PEKALFFGBDG(ONEHEBGKNAO);
		}
		else
		{
			JABKANNGELA jABKANNGELA2 = ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON);
			if (jABKANNGELA2.LBOMDBEGOED(ONEHEBGKNAO, FNJEFADAHPE))
			{
				return false;
			}
			jABKANNGELA2.ODHFFAJLKCF(FNJEFADAHPE);
		}
		return true;
	}

	private bool EPHFIHOFJJF(uint GLMHFKJLMDP, bool LOGAHEGLDCE, PFACLNFAHKH BHKDNMIMMFI)
	{
		switch (BHKDNMIMMFI)
		{
		case PFACLNFAHKH.Weapon:
			return LPBGCMFAEOO(GLMHFKJLMDP, LOGAHEGLDCE);
		case PFACLNFAHKH.Talent:
			return OJBBAEHNPND(GLMHFKJLMDP, LOGAHEGLDCE);
		case PFACLNFAHKH.Pattern:
			return GLHCCJJBFHG(GLMHFKJLMDP, LOGAHEGLDCE);
		case PFACLNFAHKH.AI:
			return IJOHCBCGFJJ(GLMHFKJLMDP, LOGAHEGLDCE);
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的case, UIComChrInfoDialogPartType:{BHKDNMIMMFI}.");
			return false;
		}
	}

	public Dictionary<int, Dictionary<PFACLNFAHKH, bool>> GCKLKCDOFDL()
	{
		Dictionary<int, Dictionary<PFACLNFAHKH, bool>> dictionary = new Dictionary<int, Dictionary<PFACLNFAHKH, bool>>();
		JOHDGFCOIHP = new Dictionary<int, HashSet<PFACLNFAHKH>>();
		for (int i = 0; i < KKLNCEHIIAJ.Count; i++)
		{
			uint gLMHFKJLMDP = KKLNCEHIIAJ.get_Item(i);
			Dictionary<PFACLNFAHKH, bool> dictionary2 = new Dictionary<PFACLNFAHKH, bool>();
			HashSet<PFACLNFAHKH> hashSet = new HashSet<PFACLNFAHKH>();
			if (GDOKHMHOCKH == IOBBKKODLHL.Formation_Create)
			{
				dictionary2.Add(PFACLNFAHKH.Weapon, value: false);
				dictionary2.Add(PFACLNFAHKH.Talent, value: false);
				dictionary2.Add(PFACLNFAHKH.Pattern, value: false);
				dictionary2.Add(PFACLNFAHKH.AI, value: false);
			}
			else if (GDOKHMHOCKH == IOBBKKODLHL.Formation_Sync)
			{
				JABKANNGELA jABKANNGELA = ONEHEBGKNAO.DEHPDKDDMCN(gLMHFKJLMDP);
				bool flag = jABKANNGELA.ICEOKLECKJD();
				if (flag)
				{
					hashSet.Add(PFACLNFAHKH.Weapon);
				}
				dictionary2.Add(PFACLNFAHKH.Weapon, flag);
				flag = jABKANNGELA.JOGAFABCFMN();
				if (flag)
				{
					hashSet.Add(PFACLNFAHKH.Talent);
				}
				dictionary2.Add(PFACLNFAHKH.Talent, flag);
				flag = jABKANNGELA.GPCNMEFBLNH();
				if (flag)
				{
					hashSet.Add(PFACLNFAHKH.Pattern);
				}
				dictionary2.Add(PFACLNFAHKH.Pattern, flag);
				flag = jABKANNGELA.EDDFJBMJIIP();
				if (flag)
				{
					hashSet.Add(PFACLNFAHKH.AI);
				}
				dictionary2.Add(PFACLNFAHKH.AI, flag);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC($"预期外的case, UIComChrInfoDialogSelectMode:{GDOKHMHOCKH}.");
			}
			dictionary.Add(i, dictionary2);
			JOHDGFCOIHP.Add(i, hashSet);
		}
		return dictionary;
	}

	public override void JBNKICFEJPB()
	{
		if (GDOKHMHOCKH != IOBBKKODLHL.Formation_Sync)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"错误的触发时机! UIComChrInfoDialogSelectMode:{GDOKHMHOCKH}.");
			return;
		}
		ONEHEBGKNAO.KNKAAMEHOJG();
		JBGGGIMEAMA?.Invoke(FNJEFADAHPE, ONEHEBGKNAO, arg3: true, GDOKHMHOCKH);
	}

	public static void KPOFLDGKEOJ(NDHMMAOAIGH GNJGHNDIPMJ, JABKANNGELA HPAIIEKCBNN, PFACLNFAHKH BHKDNMIMMFI)
	{
		switch (BHKDNMIMMFI)
		{
		case PFACLNFAHKH.Weapon:
			GNJGHNDIPMJ.CMGAGFOPCJP(PBNAHOENELC: false, ref HPAIIEKCBNN);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的case, UIComChrInfoDialogPartType:{BHKDNMIMMFI}.");
			break;
		case PFACLNFAHKH.Talent:
		case PFACLNFAHKH.Pattern:
		case PFACLNFAHKH.AI:
			break;
		}
	}

	private bool BFCEPMPDJPE(uint GLMHFKJLMDP, int IMGDAMBHIND, bool PMOLGFMCCEH, ref Dictionary<PFACLNFAHKH, bool> HJKGCMEMBKD)
	{
		bool flag = true;
		if (!JOHDGFCOIHP.TryGetValue(IMGDAMBHIND, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"不应该获取不到, gunIndex:{IMGDAMBHIND}");
		}
		foreach (PFACLNFAHKH value2 in Enum.GetValues(typeof(PFACLNFAHKH)))
		{
			if (value.Contains(value2))
			{
				HJKGCMEMBKD.set_Item(value2, true);
				continue;
			}
			bool flag2 = EPHFIHOFJJF(GLMHFKJLMDP, PMOLGFMCCEH, value2);
			flag &= flag2;
			if (!flag2)
			{
				HJKGCMEMBKD.set_Item(value2, !PMOLGFMCCEH);
			}
			else
			{
				HJKGCMEMBKD.set_Item(value2, PMOLGFMCCEH);
			}
		}
		return flag;
	}

	private bool IJOHCBCGFJJ(uint IIGGBACFMON, bool LOGAHEGLDCE)
	{
		IICHMKNFKGC iICHMKNFKGC = null;
		iICHMKNFKGC = ((!LOGAHEGLDCE) ? FNJEFADAHPE.DEHPDKDDMCN(IIGGBACFMON).GCIOIBPMONH : Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IIGGBACFMON).DHANAGEHHOM.HEBPKOOKFJM);
		ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON).NCCLKIHCLEC(iICHMKNFKGC?.Clone());
		return true;
	}

	public override bool HECKMDLFCKI(int IMGDAMBHIND, PFACLNFAHKH BHKDNMIMMFI, bool PMOLGFMCCEH)
	{
		if (!GLDKNCCBEBO(IMGDAMBHIND, out var GLMHFKJLMDP))
		{
			return !PMOLGFMCCEH;
		}
		if (!EPHFIHOFJJF(GLMHFKJLMDP, PMOLGFMCCEH, BHKDNMIMMFI))
		{
			PDOCNHDPILG.JNOJPPPBCKA(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(620074), DABDMJIFKEK(BHKDNMIMMFI)));
			return !PMOLGFMCCEH;
		}
		return PMOLGFMCCEH;
	}

	private bool OJBBAEHNPND(uint IIGGBACFMON, bool LOGAHEGLDCE)
	{
		uint GLMHFKJLMDP = 0u;
		if (LOGAHEGLDCE)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IIGGBACFMON);
			RepeatedField<ulong> repeatedField = eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				ulong num = repeatedField[i];
				if (num != 0L && ONEHEBGKNAO.PMMEIIOEJNC(num, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
				{
					return false;
				}
			}
			RepeatedField<ulong> repeatedField2 = eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				ulong num2 = repeatedField2[j];
				if (num2 != 0L && ONEHEBGKNAO.NALLPABDDOL(num2, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
				{
					return false;
				}
			}
			ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON).DAJPHFCHBAA(eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL, eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA, eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL, eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO);
		}
		else
		{
			JABKANNGELA jABKANNGELA = FNJEFADAHPE.DEHPDKDDMCN(IIGGBACFMON);
			List<ulong> list = jABKANNGELA.CPODEKNMDLN;
			for (int k = 0; k < list.Count; k++)
			{
				ulong num3 = list.get_Item(k);
				if (num3 != 0L && ONEHEBGKNAO.PMMEIIOEJNC(num3, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
				{
					return false;
				}
			}
			List<ulong> list2 = jABKANNGELA.FNHBKLEJJNA;
			for (int l = 0; l < list2.Count; l++)
			{
				ulong num4 = list2.get_Item(l);
				if (num4 != 0L && ONEHEBGKNAO.NALLPABDDOL(num4, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
				{
					return false;
				}
			}
			ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON).DAJPHFCHBAA(jABKANNGELA.FEMLALMNGBI, jABKANNGELA.KJBPEPEKGFL, jABKANNGELA.FNHBKLEJJNA, jABKANNGELA.CPODEKNMDLN);
		}
		return true;
	}

	private bool LPBGCMFAEOO(uint IIGGBACFMON, bool LOGAHEGLDCE)
	{
		uint GLMHFKJLMDP = 0u;
		if (LOGAHEGLDCE)
		{
			uint num = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IIGGBACFMON).DHANAGEHHOM.HOHEFNPLCLH;
			if (ONEHEBGKNAO.FLBIBMBOBPK(num, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
			{
				return false;
			}
			CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(num);
			cCLIEPEBJPB.LNFLJEKNLOI.OEEAOPBCIIO();
			RepeatedField<uint> repeatedField = cCLIEPEBJPB.LNFLJEKNLOI.EPDHEMDJPHA();
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num2 = repeatedField[i];
				if (num2 != 0 && ONEHEBGKNAO.NAFHLCKEDAB(num2, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
				{
					return false;
				}
			}
			List<ulong> list = new List<ulong>();
			foreach (uint item in repeatedField)
			{
				list.Add(item);
			}
			ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON).PFLFKMFFHJP(num, list);
		}
		else
		{
			JABKANNGELA jABKANNGELA = FNJEFADAHPE.DEHPDKDDMCN(IIGGBACFMON);
			ulong dKNCLPFNBIN = jABKANNGELA.PPPBHNNFAHA;
			if (ONEHEBGKNAO.FLBIBMBOBPK(dKNCLPFNBIN, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
			{
				return false;
			}
			List<ulong> list2 = jABKANNGELA.MGKEDNOCNOO;
			for (int j = 0; j < list2.Count; j++)
			{
				ulong num3 = list2.get_Item(j);
				if (num3 != 0L && ONEHEBGKNAO.NAFHLCKEDAB(num3, out GLMHFKJLMDP) && GLMHFKJLMDP != IIGGBACFMON)
				{
					return false;
				}
			}
			ONEHEBGKNAO.DEHPDKDDMCN(IIGGBACFMON).PFLFKMFFHJP(dKNCLPFNBIN, list2);
		}
		return true;
	}

	private string DABDMJIFKEK(PFACLNFAHKH BHKDNMIMMFI)
	{
		int num = 0;
		switch (BHKDNMIMMFI)
		{
		case PFACLNFAHKH.Weapon:
			num = 620077;
			break;
		case PFACLNFAHKH.Talent:
			num = 620078;
			break;
		case PFACLNFAHKH.Pattern:
			num = 620079;
			break;
		case PFACLNFAHKH.AI:
			num = 620068;
			break;
		default:
			num = 620077;
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的case, UIComChrInfoDialogPartType:{BHKDNMIMMFI}.");
			break;
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(num);
	}

	public override void HOLNGGADBOO(Dictionary<int, Dictionary<PFACLNFAHKH, bool>> PLDNADKNAIA)
	{
		if (GDOKHMHOCKH == IOBBKKODLHL.Formation_Create)
		{
			bool flag = true;
			for (int i = 0; i < KKLNCEHIIAJ.Count; i++)
			{
				uint gLMHFKJLMDP = KKLNCEHIIAJ.get_Item(i);
				JABKANNGELA jABKANNGELA = ONEHEBGKNAO.DEHPDKDDMCN(gLMHFKJLMDP);
				Dictionary<PFACLNFAHKH, bool> dictionary = PLDNADKNAIA.get_Item(i);
				foreach (PFACLNFAHKH value2 in Enum.GetValues(typeof(PFACLNFAHKH)))
				{
					if (!dictionary.TryGetValue(value2, out var value))
					{
						ICGIBJMKKJL.HCACLDKOOCC($"有部分可能处理不到, UIComChrInfoDialogPartType:{value2}.");
					}
					else if (!value)
					{
						KPOFLDGKEOJ(ONEHEBGKNAO, jABKANNGELA, value2);
					}
				}
				EOICOPLMKAL hFFBNOLPGEK = EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
				IICHMKNFKGC LHLNGPHLMOB = jABKANNGELA.GCIOIBPMONH;
				if (LHLNGPHLMOB != null && !MGBILBPFPJF.PPCOPKPBGPJ(hFFBNOLPGEK, LHLNGPHLMOB))
				{
					flag = false;
					MGBILBPFPJF.IOCIJGEPBOH(hFFBNOLPGEK, ref LHLNGPHLMOB);
					jABKANNGELA.NCCLKIHCLEC(LHLNGPHLMOB.Clone());
				}
			}
			if (!flag)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(580035));
			}
		}
		JBGGGIMEAMA?.Invoke(FNJEFADAHPE, ONEHEBGKNAO, arg3: true, GDOKHMHOCKH);
	}

	public override Dictionary<int, Dictionary<PFACLNFAHKH, bool>> NBEEPNENBCM(bool PMOLGFMCCEH, Dictionary<int, Dictionary<PFACLNFAHKH, bool>> HJKGCMEMBKD)
	{
		if (GDOKHMHOCKH != IOBBKKODLHL.Formation_Create)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"错误的触发时机! UIComChrInfoDialogSelectMode:{GDOKHMHOCKH}.");
			return HJKGCMEMBKD;
		}
		for (int i = 0; i < KKLNCEHIIAJ.Count; i++)
		{
			uint gLMHFKJLMDP = KKLNCEHIIAJ.get_Item(i);
			ONEHEBGKNAO.DEHPDKDDMCN(gLMHFKJLMDP).LKKKKIEMMOO();
		}
		bool flag = true;
		for (int j = 0; j < KKLNCEHIIAJ.Count; j++)
		{
			uint gLMHFKJLMDP2 = KKLNCEHIIAJ.get_Item(j);
			Dictionary<PFACLNFAHKH, bool> HJKGCMEMBKD2 = HJKGCMEMBKD.get_Item(j);
			flag = flag && BFCEPMPDJPE(gLMHFKJLMDP2, j, PMOLGFMCCEH, ref HJKGCMEMBKD2);
		}
		if (!flag)
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(620073));
		}
		return HJKGCMEMBKD;
	}

	public override void FALCDMCOLAO()
	{
		GABHIJJKEOE?.Invoke(GDOKHMHOCKH, KKLNCEHIIAJ);
	}

	private bool GLDKNCCBEBO(int IMGDAMBHIND, out uint GLMHFKJLMDP)
	{
		if (IMGDAMBHIND < 0 || IMGDAMBHIND >= KKLNCEHIIAJ.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"索引越界! gunIndex:{IMGDAMBHIND}, showGuns.Count:{KKLNCEHIIAJ.Count}.");
			GLMHFKJLMDP = 0u;
			return false;
		}
		GLMHFKJLMDP = KKLNCEHIIAJ.get_Item(IMGDAMBHIND);
		return true;
	}

	public PPJADKLCJLA(NDHMMAOAIGH FNJEFADAHPE, NDHMMAOAIGH ONEHEBGKNAO, List<uint> KKLNCEHIIAJ, IOBBKKODLHL GDOKHMHOCKH, Action<NDHMMAOAIGH, NDHMMAOAIGH, bool, IOBBKKODLHL> JBGGGIMEAMA, Action<IOBBKKODLHL, List<uint>> GABHIJJKEOE)
	{
		this.FNJEFADAHPE = FNJEFADAHPE;
		this.ONEHEBGKNAO = ONEHEBGKNAO;
		this.KKLNCEHIIAJ = KKLNCEHIIAJ;
		this.GDOKHMHOCKH = GDOKHMHOCKH;
		this.JBGGGIMEAMA = JBGGGIMEAMA;
		this.GABHIJJKEOE = GABHIJJKEOE;
	}

	public override Dictionary<PFACLNFAHKH, bool> OLBLINKDLFJ(int IMGDAMBHIND, bool PMOLGFMCCEH, Dictionary<PFACLNFAHKH, bool> HJKGCMEMBKD)
	{
		if (!GLDKNCCBEBO(IMGDAMBHIND, out var GLMHFKJLMDP))
		{
			return HJKGCMEMBKD;
		}
		if (!BFCEPMPDJPE(GLMHFKJLMDP, IMGDAMBHIND, PMOLGFMCCEH, ref HJKGCMEMBKD))
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(620073));
		}
		return HJKGCMEMBKD;
	}
}
