using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class CDKEAIBCBLG : Singleton<CDKEAIBCBLG>
{
	public enum NIBOMIPKJAJ
	{
		BaseChip = 1,
		CoreChip
	}

	[CompilerGenerated]
	private sealed class HJCGPGAFDAK
	{
		public List<int> weightOrder;

		public HJCGPGAFDAK()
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

		internal int NCHKNDHDBLP(CCACJCMPLPE a, CCACJCMPLPE b)
		{
			for (int i = 0; i < weightOrder.Count; i++)
			{
				int index = weightOrder.get_Item(i) - 1;
				uint num = a.GGHLAMLOCNK[index];
				uint num2 = b.GGHLAMLOCNK[index];
				if (num != num2)
				{
					if (num <= num2)
					{
						return 1;
					}
					return -1;
				}
			}
			return 0;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DNOHAAGKBPE
	{
		public bool isLock;

		public FPMEMJGMAJF callback;
	}

	public Dictionary<uint, CCACJCMPLPE> ADOJKENBDPO = new Dictionary<uint, CCACJCMPLPE>();

	public Dictionary<uint, GFPDJEOLCMC> GDDOBNLKFIG = new Dictionary<uint, GFPDJEOLCMC>();

	public const int FNAJHCFGGIA = 2;

	private string DOIJGJBHBNK = "Support_BaseChip_New_{0}";

	private string MDLPNDPACEF = "Support_CoreChip_New_{0}";

	private DJAAAOJPPJL CIAMDOLOEPE = new DJAAAOJPPJL();

	private long DMDGGFMLAFP;

	private bool HHHKHHHJPLG = true;

	private bool OIJNIBKKKIE = true;

	public DJAAAOJPPJL EPIAAJJOEKC
	{
		get
		{
			if (CIAMDOLOEPE == null)
			{
				CIAMDOLOEPE = new DJAAAOJPPJL();
			}
			if (CIAMDOLOEPE.LAAPKKFBGKO == null)
			{
				CIAMDOLOEPE.LAAPKKFBGKO = new IPAEHFDFHKG();
			}
			if (CIAMDOLOEPE.PAHIFHJIHFK == null)
			{
				CIAMDOLOEPE.PAHIFHJIHFK = new IPAEHFDFHKG();
			}
			for (uint num = 1u; num <= 6; num++)
			{
				if (!CIAMDOLOEPE.LAAPKKFBGKO.IALIDPLOCDO.ContainsKey(num))
				{
					CIAMDOLOEPE.LAAPKKFBGKO.IALIDPLOCDO.Add(num, new NDDINPKCHDA());
				}
				if (CIAMDOLOEPE.LAAPKKFBGKO.IALIDPLOCDO[num] == null)
				{
					CIAMDOLOEPE.LAAPKKFBGKO.IALIDPLOCDO[num] = new NDDINPKCHDA();
				}
				NDDINPKCHDA nDDINPKCHDA = CIAMDOLOEPE.LAAPKKFBGKO.IALIDPLOCDO[num];
				for (int i = nDDINPKCHDA.EPFNNEOGOBN.Count; i < 2; i++)
				{
					nDDINPKCHDA.EPFNNEOGOBN.Add(new KBCDOBMMMBL());
				}
				for (int j = 0; j < 2; j++)
				{
					if (nDDINPKCHDA.EPFNNEOGOBN[j] == null)
					{
						nDDINPKCHDA.EPFNNEOGOBN[j] = new KBCDOBMMMBL();
					}
				}
			}
			foreach (uint item in LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD)
			{
				if (!CIAMDOLOEPE.PAHIFHJIHFK.IALIDPLOCDO.ContainsKey(item))
				{
					CIAMDOLOEPE.PAHIFHJIHFK.IALIDPLOCDO.Add(item, new NDDINPKCHDA());
				}
				if (CIAMDOLOEPE.PAHIFHJIHFK.IALIDPLOCDO[item] == null)
				{
					CIAMDOLOEPE.PAHIFHJIHFK.IALIDPLOCDO[item] = new NDDINPKCHDA();
				}
				NDDINPKCHDA nDDINPKCHDA2 = CIAMDOLOEPE.PAHIFHJIHFK.IALIDPLOCDO[item];
				for (int k = nDDINPKCHDA2.EPFNNEOGOBN.Count; k < 2; k++)
				{
					nDDINPKCHDA2.EPFNNEOGOBN.Add(new KBCDOBMMMBL());
				}
				for (int l = 0; l < 2; l++)
				{
					if (nDDINPKCHDA2.EPFNNEOGOBN[l] == null)
					{
						nDDINPKCHDA2.EPFNNEOGOBN[l] = new KBCDOBMMMBL();
					}
				}
			}
			return CIAMDOLOEPE;
		}
	}

	public bool EKHMINBJNDC => EPIAAJJOEKC.LAAPKKFBGKO.PGGIPMNNIKI;

	public bool LOEKGMCGPPL => EPIAAJJOEKC.PAHIFHJIHFK.PGGIPMNNIKI;

	public void ALMCBHAJELM(FHCMDBBMGCL IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.OIICIOBFDIN == 1 && ADOJKENBDPO != null)
		{
			foreach (uint item in IHIJNGMLPPK.AILLJFKNAEJ)
			{
				if (ADOJKENBDPO.ContainsKey(item))
				{
					ADOJKENBDPO.Remove(item);
				}
			}
			return;
		}
		if (IHIJNGMLPPK.OIICIOBFDIN != 2)
		{
			return;
		}
		foreach (uint item2 in IHIJNGMLPPK.AILLJFKNAEJ)
		{
			if (GDDOBNLKFIG.ContainsKey(item2))
			{
				GDDOBNLKFIG.Remove(item2);
			}
		}
	}

	private void DPHHOHMFPNB(LMICIBLPMGO BPNAMLNEDMJ)
	{
		int num = (int)BPNAMLNEDMJ.GKCIGCHBGCD;
		if (BPNAMLNEDMJ.JFDCJHCLCCB == 1)
		{
			if (EPIAAJJOEKC.LAAPKKFBGKO.IALIDPLOCDO.ContainsKey(BPNAMLNEDMJ.DIBGGMDKABI))
			{
				NDDINPKCHDA nDDINPKCHDA = EPIAAJJOEKC.LAAPKKFBGKO.IALIDPLOCDO[BPNAMLNEDMJ.DIBGGMDKABI];
				if (num < nDDINPKCHDA.EPFNNEOGOBN.Count)
				{
					nDDINPKCHDA.EPFNNEOGOBN[num] = new KBCDOBMMMBL();
				}
			}
		}
		else if (BPNAMLNEDMJ.JFDCJHCLCCB == 2 && EPIAAJJOEKC.PAHIFHJIHFK.IALIDPLOCDO.ContainsKey(BPNAMLNEDMJ.DIBGGMDKABI))
		{
			NDDINPKCHDA nDDINPKCHDA2 = EPIAAJJOEKC.PAHIFHJIHFK.IALIDPLOCDO[BPNAMLNEDMJ.DIBGGMDKABI];
			if (num < nDDINPKCHDA2.EPFNNEOGOBN.Count)
			{
				nDDINPKCHDA2.EPFNNEOGOBN[num] = new KBCDOBMMMBL();
			}
		}
	}

	public List<CCACJCMPLPE> LLALBKHGJFJ(uint KFFADGEBFCD, uint KODPHKIEEJA, List<int> FMMBCBHLCJJ = null, List<CCACJCMPLPE> KECPAHCJPGA = null)
	{
		HJCGPGAFDAK CS_0024_003C_003E8__locals4 = new HJCGPGAFDAK();
		CS_0024_003C_003E8__locals4.weightOrder = FMMBCBHLCJJ;
		List<CCACJCMPLPE> list = ((KECPAHCJPGA == null) ? new List<CCACJCMPLPE>() : KECPAHCJPGA);
		list.Clear();
		foreach (KeyValuePair<uint, CCACJCMPLPE> item in ADOJKENBDPO)
		{
			KJJCMBGPOAE kJJCMBGPOAE = item.Value.INPCDELNIBI();
			if (kJJCMBGPOAE.HOGLEHGEDLB == KODPHKIEEJA && kJJCMBGPOAE.JHAOFFICMBK == KFFADGEBFCD)
			{
				list.Add(item.Value);
			}
		}
		if (CS_0024_003C_003E8__locals4.weightOrder != null)
		{
			list.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
			{
				for (int i = 0; i < CS_0024_003C_003E8__locals4.weightOrder.Count; i++)
				{
					int index = CS_0024_003C_003E8__locals4.weightOrder.get_Item(i) - 1;
					uint num = a.GGHLAMLOCNK[index];
					uint num2 = b.GGHLAMLOCNK[index];
					if (num != num2)
					{
						if (num <= num2)
						{
							return 1;
						}
						return -1;
					}
				}
				return 0;
			});
		}
		return list;
	}

	public List<GFPDJEOLCMC> ILBDJIMGILC(uint CMIJCFHPPEM)
	{
		HashSet<GFPDJEOLCMC> hashSet = new HashSet<GFPDJEOLCMC>();
		IPAEHFDFHKG iPAEHFDFHKG = EPIAAJJOEKC.PAHIFHJIHFK;
		if (!iPAEHFDFHKG.IALIDPLOCDO.ContainsKey(CMIJCFHPPEM) || iPAEHFDFHKG.IALIDPLOCDO[CMIJCFHPPEM] == null)
		{
			return new List<GFPDJEOLCMC>();
		}
		foreach (KBCDOBMMMBL item in iPAEHFDFHKG.IALIDPLOCDO[CMIJCFHPPEM].EPFNNEOGOBN)
		{
			if (item == null || item.ACICCCDGLIF() || item.IBMDJBHLJBM.Count < item.FPKMLNMLAIN)
			{
				continue;
			}
			foreach (GFPDJEOLCMC value in GDDOBNLKFIG.Values)
			{
				if (value == null || value.GMAAODLDPNI)
				{
					continue;
				}
				EGAJENCNBJL eGAJENCNBJL = value.INPCDELNIBI();
				DJLMPMPJEBI dJLMPMPJEBI = value.BMHDJIOLBML();
				if (eGAJENCNBJL == null || dJLMPMPJEBI == null || dJLMPMPJEBI.BJHCINKIEBB != CMIJCFHPPEM)
				{
					continue;
				}
				int num = 0;
				foreach (uint item2 in item.IBMDJBHLJBM)
				{
					if (DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI.NJAPFKJDJBP, (DevelopProperty)item2) != 0)
					{
						num++;
					}
				}
				if (num >= item.FPKMLNMLAIN)
				{
					hashSet.Add(value);
				}
			}
		}
		return new List<GFPDJEOLCMC>(hashSet);
	}

	public NDDINPKCHDA HOCMPAJNJCJ(uint CMIJCFHPPEM)
	{
		if (!EPIAAJJOEKC.PAHIFHJIHFK.IALIDPLOCDO.ContainsKey(CMIJCFHPPEM))
		{
			return null;
		}
		return EPIAAJJOEKC.PAHIFHJIHFK.IALIDPLOCDO[CMIJCFHPPEM];
	}

	public void CDJHLIFPBNJ()
	{
		HHHKHHHJPLG = false;
	}

	public string IADNFDFDJCH(uint IHCHOJFOAAJ)
	{
		return string.Format(DOIJGJBHBNK, IHCHOJFOAAJ);
	}

	public CCACJCMPLPE BGHEIDDKDMP(uint IHCHOJFOAAJ)
	{
		if (ADOJKENBDPO.ContainsKey(IHCHOJFOAAJ))
		{
			return ADOJKENBDPO.get_Item(IHCHOJFOAAJ);
		}
		return null;
	}

	private void CGBGKFLJNLG(CDMEEBNIBLM BPNAMLNEDMJ)
	{
		foreach (CCACJCMPLPE item in BPNAMLNEDMJ.MBGFAMDIEBJ)
		{
			if (ADOJKENBDPO.TryGetValue(item.BJHIGAPDGBP, out var _))
			{
				ADOJKENBDPO.set_Item(item.BJHIGAPDGBP, item);
			}
			else
			{
				ADOJKENBDPO.Add(item.BJHIGAPDGBP, item);
			}
		}
		foreach (GFPDJEOLCMC item2 in BPNAMLNEDMJ.FIIBMIKDFLK)
		{
			if (GDDOBNLKFIG.TryGetValue(item2.BJHIGAPDGBP, out var _))
			{
				GDDOBNLKFIG.set_Item(item2.BJHIGAPDGBP, item2);
			}
			else
			{
				GDDOBNLKFIG.Add(item2.BJHIGAPDGBP, item2);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29104u);
	}

	private void CPNDCBPEIJA(GLKCHBNEDJP BPNAMLNEDMJ)
	{
		HOELKAKAAKO(BPNAMLNEDMJ.BJHIGAPDGBP).ABNCCEFKMDP = BPNAMLNEDMJ.ABNCCEFKMDP;
		foreach (uint item in BPNAMLNEDMJ.CDOBFIIKILP)
		{
			GDDOBNLKFIG.Remove(item);
		}
		foreach (ALFOOBAFOFO item2 in Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE)
		{
			for (int i = 1; i <= 3; i++)
			{
				if (BPNAMLNEDMJ.CDOBFIIKILP.Contains(item2.FIIBMIKDFLK[i - 1]))
				{
					item2.FIIBMIKDFLK[i - 1] = 0u;
				}
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		Singleton<MessageSystemEx>.Instance.SendMessage(29104u);
		Singleton<MessageSystemEx>.Instance.SendMessage(29108u);
	}

	public string KPJOKKJMNHH(uint IHCHOJFOAAJ)
	{
		return string.Format(MDLPNDPACEF, IHCHOJFOAAJ);
	}

	public void CAKAKPCLEPK(bool IJGFEIPLPLK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new EIKEJIFIAAF
		{
			OIICIOBFDIN = 2u,
			PGGIPMNNIKI = IJGFEIPLPLK
		}, JJKNCOLEFOO);
	}

	public List<CCACJCMPLPE> KAKFPHEGJPC()
	{
		List<CCACJCMPLPE> list = new List<CCACJCMPLPE>();
		foreach (CCACJCMPLPE value in ADOJKENBDPO.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public void HIEEPMPIBJD()
	{
		ADOJKENBDPO.Clear();
		GDDOBNLKFIG.Clear();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CDMEEBNIBLM>(AFKDMDMGOAJ.MsgScSupportChip, CGBGKFLJNLG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HEHIIBALCAE>(AFKDMDMGOAJ.MsgScAddSupportChip, CIOPIGADAFO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IKFJLFJAEAI>(AFKDMDMGOAJ.MsgScSupportChipLockUnlock, EKNGKNCFIEJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GLKCHBNEDJP>(AFKDMDMGOAJ.MsgScSupportChipBreak, CPNDCBPEIJA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OACBGNKPHOL>(AFKDMDMGOAJ.MsgScGetSupportChipLockPlan, EGEJJDIIMKM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFHDGGGPGBP>(AFKDMDMGOAJ.MsgScSupportChipLockPlan, BKAHCHGFPAO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LMICIBLPMGO>(AFKDMDMGOAJ.MsgScSupportChipDelLockPlan, DPHHOHMFPNB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JGGGDLBGBOA>(AFKDMDMGOAJ.MsgScSupportChipSetLockPlan, GNOHLHEAKON);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILKNDGGHPOF>(AFKDMDMGOAJ.MsgScSupportChipBatchLockUnlock, FMGMKGBAKPI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FHCMDBBMGCL>(AFKDMDMGOAJ.MsgScSupportChipDecompose, ALMCBHAJELM);
	}

	public void EIKOBBLDNAN()
	{
		if (HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.SupportTeam) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100079) != 0)
		{
			CIAMDOLOEPE = new DJAAAOJPPJL();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new IOJPMBANHHO());
		}
	}

	public List<CCACJCMPLPE> AOPFOEAFADC(uint CMIJCFHPPEM)
	{
		HashSet<CCACJCMPLPE> hashSet = new HashSet<CCACJCMPLPE>();
		IPAEHFDFHKG iPAEHFDFHKG = EPIAAJJOEKC.LAAPKKFBGKO;
		if (!iPAEHFDFHKG.IALIDPLOCDO.ContainsKey(CMIJCFHPPEM) || iPAEHFDFHKG.IALIDPLOCDO[CMIJCFHPPEM] == null)
		{
			return new List<CCACJCMPLPE>();
		}
		foreach (KBCDOBMMMBL item in iPAEHFDFHKG.IALIDPLOCDO[CMIJCFHPPEM].EPFNNEOGOBN)
		{
			if (item == null || item.ACICCCDGLIF() || item.IBMDJBHLJBM.Count < item.FPKMLNMLAIN)
			{
				continue;
			}
			foreach (CCACJCMPLPE value in ADOJKENBDPO.Values)
			{
				if (value == null || value.GMAAODLDPNI)
				{
					continue;
				}
				KJJCMBGPOAE kJJCMBGPOAE = value.INPCDELNIBI();
				if (kJJCMBGPOAE == null || kJJCMBGPOAE.IBLMIIKGGJM != CMIJCFHPPEM)
				{
					continue;
				}
				int num = 0;
				for (int i = 0; i < value.GGHLAMLOCNK.Count; i++)
				{
					int num2 = i + 1;
					if (value.GGHLAMLOCNK[i] != 0 && num2 != kJJCMBGPOAE.IBLMIIKGGJM && item.IBMDJBHLJBM.Contains((uint)num2))
					{
						num++;
					}
				}
				if (num >= item.FPKMLNMLAIN)
				{
					hashSet.Add(value);
				}
			}
		}
		return new List<CCACJCMPLPE>(hashSet);
	}

	public GFPDJEOLCMC HOELKAKAAKO(uint IHCHOJFOAAJ)
	{
		if (GDDOBNLKFIG.ContainsKey(IHCHOJFOAAJ))
		{
			return GDDOBNLKFIG.get_Item(IHCHOJFOAAJ);
		}
		return null;
	}

	public NDDINPKCHDA HNDMKEEDKAC(uint CMIJCFHPPEM)
	{
		if (!EPIAAJJOEKC.LAAPKKFBGKO.IALIDPLOCDO.ContainsKey(CMIJCFHPPEM))
		{
			return null;
		}
		return EPIAAJJOEKC.LAAPKKFBGKO.IALIDPLOCDO[CMIJCFHPPEM];
	}

	public static BJIFMCKNCFA IOPIKANCCFF(uint KAMPEHPAGPD)
	{
		LKPKEOCIFAI.JLDGAACLDCE.ForcePreLoadAll();
		foreach (BJIFMCKNCFA item in LKPKEOCIFAI.JLDGAACLDCE.GetList())
		{
			if (item != null && item.NLNLMMJKFDF == KAMPEHPAGPD)
			{
				return item;
			}
		}
		return null;
	}

	public void BLMHPPFIAOB(bool IJGFEIPLPLK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new EIKEJIFIAAF
		{
			OIICIOBFDIN = 1u,
			PGGIPMNNIKI = IJGFEIPLPLK
		}, JJKNCOLEFOO);
	}

	public List<GFPDJEOLCMC> JKOBLLPIHGN(uint CMIJCFHPPEM)
	{
		List<GFPDJEOLCMC> list = new List<GFPDJEOLCMC>();
		if (GDDOBNLKFIG == null)
		{
			return list;
		}
		foreach (GFPDJEOLCMC value in GDDOBNLKFIG.Values)
		{
			if (value != null && value.GMAAODLDPNI)
			{
				DJLMPMPJEBI dJLMPMPJEBI = value.BMHDJIOLBML();
				if (dJLMPMPJEBI != null && dJLMPMPJEBI.BJHCINKIEBB == CMIJCFHPPEM)
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	[CompilerGenerated]
	internal static void DIFDKFEPINM(List<GFPDJEOLCMC> INAJPHEODCD, ref DNOHAAGKBPE P_1)
	{
		PLDCPNALOIC pLDCPNALOIC = new PLDCPNALOIC
		{
			OIICIOBFDIN = 2u,
			GMAAODLDPNI = P_1.isLock
		};
		for (int i = 0; i < INAJPHEODCD.Count; i++)
		{
			if (INAJPHEODCD.get_Item(i) != null)
			{
				pLDCPNALOIC.AILLJFKNAEJ.Add(INAJPHEODCD.get_Item(i).BJHIGAPDGBP);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLDCPNALOIC, P_1.callback);
	}

	public bool KAKBEKDDDHA(uint IHCHOJFOAAJ)
	{
		if (ADOJKENBDPO == null)
		{
			return false;
		}
		RepeatedField<ALFOOBAFOFO> gDGPGPFDLCE = Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE;
		if (gDGPGPFDLCE == null)
		{
			return false;
		}
		foreach (ALFOOBAFOFO item in gDGPGPFDLCE)
		{
			if (item == null)
			{
				continue;
			}
			for (int i = 1; i <= 6; i++)
			{
				RepeatedField<uint> repeatedField = item.BCOOJBANGLL((uint)i);
				if (repeatedField != null && repeatedField.Count != 0 && repeatedField.Contains(IHCHOJFOAAJ))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static GGAMLFCKKAC MONEKEBEKCI(uint KAMPEHPAGPD)
	{
		LKPKEOCIFAI.EEOALCICHIH.ForcePreLoadAll();
		foreach (GGAMLFCKKAC item in LKPKEOCIFAI.EEOALCICHIH.GetList())
		{
			if (item != null && item.NLNLMMJKFDF == KAMPEHPAGPD)
			{
				return item;
			}
		}
		return null;
	}

	public List<CCACJCMPLPE> MIIONABNBBO()
	{
		List<CCACJCMPLPE> list = new List<CCACJCMPLPE>();
		if (ADOJKENBDPO == null)
		{
			return list;
		}
		RepeatedField<ALFOOBAFOFO> gDGPGPFDLCE = Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE;
		if (gDGPGPFDLCE == null)
		{
			return KAKFPHEGJPC();
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (ALFOOBAFOFO item in gDGPGPFDLCE)
		{
			if (item == null)
			{
				continue;
			}
			for (int i = 1; i <= 6; i++)
			{
				RepeatedField<uint> repeatedField = item.BCOOJBANGLL((uint)i);
				if (repeatedField == null || repeatedField.Count == 0)
				{
					continue;
				}
				foreach (uint item2 in repeatedField)
				{
					hashSet.Add(item2);
				}
			}
		}
		foreach (KeyValuePair<uint, CCACJCMPLPE> item3 in ADOJKENBDPO)
		{
			if (!hashSet.Contains(item3.Key))
			{
				list.Add(item3.Value);
			}
		}
		return list;
	}

	public void LLLMFLNJJMD(uint JFDBEBMJNEE, uint KAMPEHPAGPD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new BHPCCJJIJFK
		{
			JFDCJHCLCCB = 1u,
			GKCIGCHBGCD = JFDBEBMJNEE,
			DIBGGMDKABI = KAMPEHPAGPD
		}, JJKNCOLEFOO);
	}

	public void LOPJLJCEIGA(int OGDJMLEPNMA, uint CMIJCFHPPEM, KBCDOBMMMBL OBEPKIONOOC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OBEPKIONOOC == null)
		{
			return;
		}
		IPGHKLJPNDD iPGHKLJPNDD = new IPGHKLJPNDD();
		iPGHKLJPNDD.JFDCJHCLCCB = 2u;
		iPGHKLJPNDD.GKCIGCHBGCD = (uint)OGDJMLEPNMA;
		iPGHKLJPNDD.DIBGGMDKABI = CMIJCFHPPEM;
		foreach (uint item in OBEPKIONOOC.IBMDJBHLJBM)
		{
			iPGHKLJPNDD.DCNPFHNDPMN.Add(item);
		}
		iPGHKLJPNDD.FLHGPCNCBDJ = OBEPKIONOOC.FPKMLNMLAIN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iPGHKLJPNDD, JJKNCOLEFOO);
	}

	public void PGKHCPNBKDL()
	{
		OIJNIBKKKIE = false;
	}

	public CCACJCMPLPE OFDLJNBINMJ(uint IHCHOJFOAAJ)
	{
		if (ADOJKENBDPO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public bool JAJIJLGPKKC()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (DMDGGFMLAFP == 0L || num >= DMDGGFMLAFP + 6)
		{
			DMDGGFMLAFP = num;
			return true;
		}
		return false;
	}

	public bool IOFPDCPPKLC(uint IHCHOJFOAAJ)
	{
		if (GDDOBNLKFIG == null)
		{
			return false;
		}
		RepeatedField<ALFOOBAFOFO> gDGPGPFDLCE = Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE;
		if (gDGPGPFDLCE == null)
		{
			return false;
		}
		foreach (ALFOOBAFOFO item in gDGPGPFDLCE)
		{
			if (item != null && item.FIIBMIKDFLK != null && item.FIIBMIKDFLK.Count != 0 && item.FIIBMIKDFLK.Contains(IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public void GNOKKLGIAHM(uint IHCHOJFOAAJ, bool OLNJLCGMCGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NAMHNMMIOCM dKMPBDOFJNA = new NAMHNMMIOCM
		{
			OIICIOBFDIN = 2u,
			BJHIGAPDGBP = IHCHOJFOAAJ,
			GMAAODLDPNI = OLNJLCGMCGL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool DKJEGPJGKMJ()
	{
		return OIJNIBKKKIE;
	}

	private void BKAHCHGFPAO(IFHDGGGPGBP BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.OIICIOBFDIN == 1)
		{
			EPIAAJJOEKC.LAAPKKFBGKO.PGGIPMNNIKI = BPNAMLNEDMJ.PGGIPMNNIKI;
		}
		if (BPNAMLNEDMJ.OIICIOBFDIN == 2)
		{
			EPIAAJJOEKC.PAHIFHJIHFK.PGGIPMNNIKI = BPNAMLNEDMJ.PGGIPMNNIKI;
		}
	}

	public static List<HDPPIIOOJIA> DCOKEIOEKOF(CCACJCMPLPE IHMBAAPJBLD, ScrollListChild NMMILDIJDLE)
	{
		List<HDPPIIOOJIA> list = new List<HDPPIIOOJIA>();
		if (NMMILDIJDLE == null || IHMBAAPJBLD == null)
		{
			return list;
		}
		KJJCMBGPOAE kJJCMBGPOAE = IHMBAAPJBLD.INPCDELNIBI();
		if (kJJCMBGPOAE == null)
		{
			return list;
		}
		int childCount = NMMILDIJDLE.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = NMMILDIJDLE.transform.GetChild(i).gameObject;
			if (!(gameObject == null) && gameObject.activeSelf)
			{
				Object.Destroy(gameObject);
			}
		}
		int num = (int)kJJCMBGPOAE.IBLMIIKGGJM;
		if (num - 1 >= 0 && num - 1 < IHMBAAPJBLD.GGHLAMLOCNK.Count)
		{
			uint iMBDBDFDNLH = IHMBAAPJBLD.GGHLAMLOCNK[num - 1];
			HDPPIIOOJIA hDPPIIOOJIA = new HDPPIIOOJIA(NMMILDIJDLE.GHHMGPGKEBD());
			hDPPIIOOJIA.HIEGOIPGMAI(num, iMBDBDFDNLH);
			list.Add(hDPPIIOOJIA);
		}
		for (int j = 0; j < IHMBAAPJBLD.GGHLAMLOCNK.Count; j++)
		{
			int num2 = j + 1;
			if (num2 != num && IHMBAAPJBLD.GGHLAMLOCNK[j] != 0)
			{
				HDPPIIOOJIA hDPPIIOOJIA2 = new HDPPIIOOJIA(NMMILDIJDLE.GHHMGPGKEBD());
				hDPPIIOOJIA2.HIEGOIPGMAI(num2, IHMBAAPJBLD.GGHLAMLOCNK[j]);
				list.Add(hDPPIIOOJIA2);
			}
		}
		return list;
	}

	public static List<MIJLJPAACOI> DEPNOIDIMHC(GFPDJEOLCMC HICBOOHIKEH, ScrollListChild NMMILDIJDLE)
	{
		List<MIJLJPAACOI> list = new List<MIJLJPAACOI>();
		if (HICBOOHIKEH == null || NMMILDIJDLE == null)
		{
			return list;
		}
		if (HICBOOHIKEH.INPCDELNIBI() == null)
		{
			return list;
		}
		DJLMPMPJEBI dJLMPMPJEBI = HICBOOHIKEH.BMHDJIOLBML();
		if (dJLMPMPJEBI == null)
		{
			return list;
		}
		DJLMPMPJEBI dJLMPMPJEBI2 = HICBOOHIKEH.JIEKDHBDPCB();
		if (dJLMPMPJEBI2 == null)
		{
			return list;
		}
		int childCount = NMMILDIJDLE.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Object.Destroy(NMMILDIJDLE.transform.GetChild(i).gameObject);
		}
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty developProperty in array)
		{
			int num = DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI.NJAPFKJDJBP, developProperty);
			int num2 = DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI2.NJAPFKJDJBP, developProperty);
			if (num2 != 0)
			{
				DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.OCIGKCMKFJN());
				if (dOJMNCEFIOO != null)
				{
					MIJLJPAACOI mIJLJPAACOI = new MIJLJPAACOI();
					mIJLJPAACOI.BIPHEMFGAFD(null, NMMILDIJDLE.GHHMGPGKEBD().gameObject);
					mIJLJPAACOI.BONDPCLDPLC(dOJMNCEFIOO, num);
					float iMBDBDFDNLH = (float)num / (float)num2;
					mIJLJPAACOI.GHPLKMGDNFG(iMBDBDFDNLH);
					list.Add(mIJLJPAACOI);
				}
			}
		}
		return list;
	}

	public void MDLDIHCANJM()
	{
		if (HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.SupportTeam) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100079) != 0)
		{
			ADOJKENBDPO.Clear();
			GDDOBNLKFIG.Clear();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new BDEEHGCCBEB());
		}
	}

	public void NFHPBCPJBOM(List<uint> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OAFNABOHDJA oAFNABOHDJA = new OAFNABOHDJA
		{
			OIICIOBFDIN = 2u
		};
		oAFNABOHDJA.AILLJFKNAEJ.AddRange(CJNGNFKPNBF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oAFNABOHDJA, JJKNCOLEFOO);
	}

	public uint AAHOFAGDKGJ(uint CMIJCFHPPEM)
	{
		if (ADOJKENBDPO == null)
		{
			return 0u;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, CCACJCMPLPE> item in ADOJKENBDPO)
		{
			CCACJCMPLPE value = item.Value;
			if (value != null)
			{
				KJJCMBGPOAE kJJCMBGPOAE = value.INPCDELNIBI();
				if (kJJCMBGPOAE != null && kJJCMBGPOAE.IBLMIIKGGJM == CMIJCFHPPEM)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<GFPDJEOLCMC> JKOBLLPIHGN(HashSet<uint> HOGNMPHKFCO)
	{
		List<GFPDJEOLCMC> list = new List<GFPDJEOLCMC>();
		if (GDDOBNLKFIG == null || HOGNMPHKFCO == null)
		{
			return list;
		}
		foreach (GFPDJEOLCMC value in GDDOBNLKFIG.Values)
		{
			if (value != null && value.GMAAODLDPNI)
			{
				DJLMPMPJEBI dJLMPMPJEBI = value.BMHDJIOLBML();
				if (dJLMPMPJEBI != null && HOGNMPHKFCO.Contains(dJLMPMPJEBI.BJHCINKIEBB))
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public void NLJHENHNHMF(List<CCACJCMPLPE> ADOJKENBDPO, List<GFPDJEOLCMC> GDDOBNLKFIG, bool OLNJLCGMCGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DNOHAAGKBPE dNOHAAGKBPE = default;
		dNOHAAGKBPE.isLock = OLNJLCGMCGL;
		dNOHAAGKBPE.callback = JJKNCOLEFOO;
		if (ADOJKENBDPO != null && ADOJKENBDPO.Count > 0)
		{
			for (int i = 0; i < ADOJKENBDPO.Count; i += 500)
			{
				int count = Mathf.Min(500, ADOJKENBDPO.Count - i);
				PDAMAEDIEHA(ADOJKENBDPO.GetRange(i, count), ref dNOHAAGKBPE);
			}
		}
		if (GDDOBNLKFIG != null && GDDOBNLKFIG.Count > 0)
		{
			for (int j = 0; j < GDDOBNLKFIG.Count; j += 500)
			{
				int count2 = Mathf.Min(500, GDDOBNLKFIG.Count - j);
				DIFDKFEPINM(GDDOBNLKFIG.GetRange(j, count2), ref dNOHAAGKBPE);
			}
		}
	}

	private void EGEJJDIIMKM(OACBGNKPHOL BPNAMLNEDMJ)
	{
		CIAMDOLOEPE = BPNAMLNEDMJ.BBCIAJBEPJH;
	}

	public uint FBPKLABOCNE(uint CMIJCFHPPEM)
	{
		if (GDDOBNLKFIG == null)
		{
			return 0u;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, GFPDJEOLCMC> item in GDDOBNLKFIG)
		{
			GFPDJEOLCMC value = item.Value;
			if (value != null)
			{
				EGAJENCNBJL eGAJENCNBJL = value.INPCDELNIBI();
				DJLMPMPJEBI dJLMPMPJEBI = value.BMHDJIOLBML();
				if (eGAJENCNBJL != null && dJLMPMPJEBI != null && dJLMPMPJEBI.BJHCINKIEBB == CMIJCFHPPEM)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void DAIMMDMNKKE(List<uint> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OAFNABOHDJA oAFNABOHDJA = new OAFNABOHDJA
		{
			OIICIOBFDIN = 1u
		};
		oAFNABOHDJA.AILLJFKNAEJ.AddRange(CJNGNFKPNBF);
		oAFNABOHDJA.JMGBPHJKAFO = true;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oAFNABOHDJA, JJKNCOLEFOO);
	}

	public void NKKNKAEAIEO(uint IHCHOJFOAAJ, List<uint> ADFOIFIKBIP, bool GDAADPHHMEF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DJIDBDIINMN dJIDBDIINMN = new DJIDBDIINMN();
		dJIDBDIINMN.BJHIGAPDGBP = IHCHOJFOAAJ;
		dJIDBDIINMN.CDOBFIIKILP.AddRange(ADFOIFIKBIP);
		dJIDBDIINMN.JMGBPHJKAFO = GDAADPHHMEF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dJIDBDIINMN, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	internal static void PDAMAEDIEHA(List<CCACJCMPLPE> INAJPHEODCD, ref DNOHAAGKBPE P_1)
	{
		PLDCPNALOIC pLDCPNALOIC = new PLDCPNALOIC
		{
			OIICIOBFDIN = 1u,
			GMAAODLDPNI = P_1.isLock
		};
		for (int i = 0; i < INAJPHEODCD.Count; i++)
		{
			if (INAJPHEODCD.get_Item(i) != null)
			{
				pLDCPNALOIC.AILLJFKNAEJ.Add(INAJPHEODCD.get_Item(i).BJHIGAPDGBP);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLDCPNALOIC, P_1.callback);
	}

	public List<GFPDJEOLCMC> ONEJHODEJKN()
	{
		List<GFPDJEOLCMC> list = new List<GFPDJEOLCMC>();
		if (GDDOBNLKFIG == null)
		{
			return list;
		}
		RepeatedField<ALFOOBAFOFO> gDGPGPFDLCE = Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE;
		if (gDGPGPFDLCE == null)
		{
			return PJLKEKFBLOK();
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (ALFOOBAFOFO item in gDGPGPFDLCE)
		{
			if (item == null || item.FIIBMIKDFLK == null || item.FIIBMIKDFLK.Count == 0)
			{
				continue;
			}
			foreach (uint item2 in item.FIIBMIKDFLK)
			{
				hashSet.Add(item2);
			}
		}
		foreach (KeyValuePair<uint, GFPDJEOLCMC> item3 in GDDOBNLKFIG)
		{
			if (!hashSet.Contains(item3.Key))
			{
				list.Add(item3.Value);
			}
		}
		return list;
	}

	private void CIOPIGADAFO(HEHIIBALCAE BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.FFABLNNICMH != null)
		{
			ADOJKENBDPO.Add(BPNAMLNEDMJ.FFABLNNICMH.BJHIGAPDGBP, BPNAMLNEDMJ.FFABLNNICMH);
			PGCDLFJOLEL.JLMFMPLFJFL(IADNFDFDJCH(BPNAMLNEDMJ.FFABLNNICMH.BJHIGAPDGBP), 1);
		}
		if (BPNAMLNEDMJ.EFAPDNEDEAF != null)
		{
			GDDOBNLKFIG.Add(BPNAMLNEDMJ.EFAPDNEDEAF.BJHIGAPDGBP, BPNAMLNEDMJ.EFAPDNEDEAF);
			PGCDLFJOLEL.JLMFMPLFJFL(KPJOKKJMNHH(BPNAMLNEDMJ.EFAPDNEDEAF.BJHIGAPDGBP), 1);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29104u);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public List<GFPDJEOLCMC> PJLKEKFBLOK()
	{
		List<GFPDJEOLCMC> list = new List<GFPDJEOLCMC>();
		foreach (GFPDJEOLCMC value in GDDOBNLKFIG.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<CCACJCMPLPE> GBEJJHCGDCB(uint CMIJCFHPPEM)
	{
		List<CCACJCMPLPE> list = new List<CCACJCMPLPE>();
		if (ADOJKENBDPO == null)
		{
			return list;
		}
		foreach (CCACJCMPLPE value in ADOJKENBDPO.Values)
		{
			if (value != null && value.GMAAODLDPNI)
			{
				KJJCMBGPOAE kJJCMBGPOAE = value.INPCDELNIBI();
				if (kJJCMBGPOAE != null && kJJCMBGPOAE.IBLMIIKGGJM == CMIJCFHPPEM)
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public void GNOHLHEAKON(JGGGDLBGBOA IHIJNGMLPPK)
	{
		if (EPIAAJJOEKC == null)
		{
			return;
		}
		IPAEHFDFHKG iPAEHFDFHKG = null;
		if (IHIJNGMLPPK.JFDCJHCLCCB == 1)
		{
			iPAEHFDFHKG = EPIAAJJOEKC.LAAPKKFBGKO;
		}
		else if (IHIJNGMLPPK.JFDCJHCLCCB == 2)
		{
			iPAEHFDFHKG = EPIAAJJOEKC.PAHIFHJIHFK;
		}
		if (iPAEHFDFHKG == null || !iPAEHFDFHKG.IALIDPLOCDO.ContainsKey(IHIJNGMLPPK.DIBGGMDKABI) || iPAEHFDFHKG.IALIDPLOCDO[IHIJNGMLPPK.DIBGGMDKABI] == null)
		{
			return;
		}
		NDDINPKCHDA nDDINPKCHDA = iPAEHFDFHKG.IALIDPLOCDO[IHIJNGMLPPK.DIBGGMDKABI];
		if (IHIJNGMLPPK.GKCIGCHBGCD < nDDINPKCHDA.EPFNNEOGOBN.Count)
		{
			KBCDOBMMMBL kBCDOBMMMBL = nDDINPKCHDA.EPFNNEOGOBN[(int)IHIJNGMLPPK.GKCIGCHBGCD];
			if (kBCDOBMMMBL != null)
			{
				kBCDOBMMMBL.IBMDJBHLJBM.Clear();
				kBCDOBMMMBL.IBMDJBHLJBM.AddRange(IHIJNGMLPPK.DCNPFHNDPMN);
				kBCDOBMMMBL.FPKMLNMLAIN = IHIJNGMLPPK.FLHGPCNCBDJ;
			}
		}
	}

	public List<CCACJCMPLPE> GBEJJHCGDCB(HashSet<uint> HOGNMPHKFCO)
	{
		List<CCACJCMPLPE> list = new List<CCACJCMPLPE>();
		if (ADOJKENBDPO == null || HOGNMPHKFCO == null)
		{
			return list;
		}
		foreach (CCACJCMPLPE value in ADOJKENBDPO.Values)
		{
			if (value != null && value.GMAAODLDPNI)
			{
				KJJCMBGPOAE kJJCMBGPOAE = value.INPCDELNIBI();
				if (kJJCMBGPOAE != null && HOGNMPHKFCO.Contains(kJJCMBGPOAE.IBLMIIKGGJM))
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public void GFPAMCCCPLD(int OGDJMLEPNMA, uint CMIJCFHPPEM, KBCDOBMMMBL OBEPKIONOOC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OBEPKIONOOC == null)
		{
			return;
		}
		IPGHKLJPNDD iPGHKLJPNDD = new IPGHKLJPNDD();
		iPGHKLJPNDD.JFDCJHCLCCB = 1u;
		iPGHKLJPNDD.GKCIGCHBGCD = (uint)OGDJMLEPNMA;
		iPGHKLJPNDD.DIBGGMDKABI = CMIJCFHPPEM;
		foreach (uint item in OBEPKIONOOC.IBMDJBHLJBM)
		{
			iPGHKLJPNDD.DCNPFHNDPMN.Add(item);
		}
		iPGHKLJPNDD.FLHGPCNCBDJ = OBEPKIONOOC.FPKMLNMLAIN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iPGHKLJPNDD, JJKNCOLEFOO);
	}

	public void LPGGAHBACIJ(uint IHCHOJFOAAJ, bool OLNJLCGMCGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NAMHNMMIOCM dKMPBDOFJNA = new NAMHNMMIOCM
		{
			OIICIOBFDIN = 1u,
			BJHIGAPDGBP = IHCHOJFOAAJ,
			GMAAODLDPNI = OLNJLCGMCGL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool OKPMMFNAFAN()
	{
		return HHHKHHHJPLG;
	}

	public void KKFPCHGANFJ(uint JFDBEBMJNEE, uint KAMPEHPAGPD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new BHPCCJJIJFK
		{
			JFDCJHCLCCB = 2u,
			GKCIGCHBGCD = JFDBEBMJNEE,
			DIBGGMDKABI = KAMPEHPAGPD
		}, JJKNCOLEFOO);
	}

	public GFPDJEOLCMC OKEGHHHDBAM(uint IHCHOJFOAAJ)
	{
		if (GDDOBNLKFIG.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public void FMGMKGBAKPI(ILKNDGGHPOF IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.OIICIOBFDIN == 1 && ADOJKENBDPO != null)
		{
			foreach (uint item in IHIJNGMLPPK.AILLJFKNAEJ)
			{
				if (ADOJKENBDPO.TryGetValue(item, out var value) && value != null)
				{
					value.GMAAODLDPNI = IHIJNGMLPPK.GMAAODLDPNI;
				}
			}
			return;
		}
		if (IHIJNGMLPPK.OIICIOBFDIN != 2 || GDDOBNLKFIG == null)
		{
			return;
		}
		foreach (uint item2 in IHIJNGMLPPK.AILLJFKNAEJ)
		{
			if (GDDOBNLKFIG.TryGetValue(item2, out var value2) && value2 != null)
			{
				value2.GMAAODLDPNI = IHIJNGMLPPK.GMAAODLDPNI;
			}
		}
	}

	public void IDFCOJLKFON()
	{
		foreach (KeyValuePair<uint, CCACJCMPLPE> item in ADOJKENBDPO)
		{
			if (PGCDLFJOLEL.OOCOIBFDPPE(IADNFDFDJCH(item.Key)) == 1)
			{
				PGCDLFJOLEL.JPCNGMNFEIE(IADNFDFDJCH(item.Key));
			}
		}
	}

	public void MGEEBGJJCBJ()
	{
		foreach (KeyValuePair<uint, GFPDJEOLCMC> item in GDDOBNLKFIG)
		{
			if (PGCDLFJOLEL.OOCOIBFDPPE(KPJOKKJMNHH(item.Key)) == 1)
			{
				PGCDLFJOLEL.JPCNGMNFEIE(KPJOKKJMNHH(item.Key));
			}
		}
	}

	private void EKNGKNCFIEJ(IKFJLFJAEAI IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.OIICIOBFDIN == 1)
		{
			CCACJCMPLPE cCACJCMPLPE = OFDLJNBINMJ(IHIJNGMLPPK.BJHIGAPDGBP);
			if (cCACJCMPLPE == null)
			{
				return;
			}
			cCACJCMPLPE.GMAAODLDPNI = IHIJNGMLPPK.GMAAODLDPNI;
			Singleton<MessageSystemEx>.Instance.SendMessage(29106u, IHIJNGMLPPK.BJHIGAPDGBP);
		}
		else if (IHIJNGMLPPK.OIICIOBFDIN == 2)
		{
			GFPDJEOLCMC gFPDJEOLCMC = OKEGHHHDBAM(IHIJNGMLPPK.BJHIGAPDGBP);
			if (gFPDJEOLCMC == null)
			{
				return;
			}
			gFPDJEOLCMC.GMAAODLDPNI = IHIJNGMLPPK.GMAAODLDPNI;
			Singleton<MessageSystemEx>.Instance.SendMessage(29107u, IHIJNGMLPPK.BJHIGAPDGBP);
		}
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(IHIJNGMLPPK.GMAAODLDPNI ? 102272 : 102273));
	}
}
