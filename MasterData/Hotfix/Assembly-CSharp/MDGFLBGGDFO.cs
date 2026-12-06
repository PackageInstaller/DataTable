using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.EventSystems;

public class MDGFLBGGDFO : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public enum OPJHIDONIBK
	{
		None,
		B,
		A,
		S,
		Sp,
		firstDrop,
		challenge,
		normal,
		extra,
		treasureBox,
		actDropUp,
		lobbyStaminaTransfer
	}

	[CompilerGenerated]
	private sealed class JDBDMIAEAIH
	{
		public HOLDFJCGOMP weeklyData;

		public MDGFLBGGDFO _003C_003E4__this;

		internal void DJFOHBONKJO(object obj)
		{
			object[] bLBAOLKJKLI = new object[1] { weeklyData.ONOJMFBFPFL.IHCHOJFOAAJ };
			Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(_003C_003E4__this.JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: false);
			Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(_003C_003E4__this.JPAPDACHEFJ, bLBAOLKJKLI);
		}

		public JDBDMIAEAIH()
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
	}

	[CompilerGenerated]
	private sealed class HDOMHMFDACC
	{
		public HOLDFJCGOMP weeklyData;

		public object[] paramList;

		public MDGFLBGGDFO _003C_003E4__this;

		public HDOMHMFDACC()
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
	}

	[CompilerGenerated]
	private sealed class FBGOIPFBJHN
	{
		public CEGMFEDDFFH weeklyStage;

		public HDOMHMFDACC CS_0024_003C_003E8__locals1;

		internal void OPFDBKINKMN(int o)
		{
			CS_0024_003C_003E8__locals1.weeklyData.AAGLDGKBNJA = ((weeklyStage.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB) ? KIKCLDAPMJK.CustomBoss : KIKCLDAPMJK.Normal);
			CS_0024_003C_003E8__locals1.weeklyData.EHAHINJHIMH = weeklyStage.AKNBEFCHJDP;
			if (weeklyStage.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
			{
				if (CS_0024_003C_003E8__locals1.paramList != null && CS_0024_003C_003E8__locals1.paramList.Length >= 1)
				{
					EOAADOGBIJA.JHAMDELGKEA lCHDHKPOFMB = (EOAADOGBIJA.JHAMDELGKEA)CS_0024_003C_003E8__locals1.paramList[0];
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklySettlementPanel, lCHDHKPOFMB);
				}
				else if (Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK())
				{
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
				}
				else
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.OBBAHOMKLNP();
				}
			}
			else if (CS_0024_003C_003E8__locals1.weeklyData != null && CS_0024_003C_003E8__locals1.weeklyData.MHEKPJHNAGO(weeklyStage.OFCHBADIANN, weeklyStage.AKNBEFCHJDP))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyRankPromotionDialog);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyModeBSettlementPanel);
			}
		}

		public FBGOIPFBJHN()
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
	}

	[CompilerGenerated]
	private sealed class NPOENPOMLKJ
	{
		public EventSystem eventSystem;

		public NPOENPOMLKJ()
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

		internal void JHBLCMMHPIP(object o)
		{
			eventSystem.enabled = true;
		}
	}

	public HashSet<int> GGNBCBBEBGA = new HashSet<int>();

	public HashSet<int> PAMNCMPEDFH = new HashSet<int>();

	public HashSet<int> JJEKKNJLJCA = new HashSet<int>();

	protected IIFLCHOAPCK JKOOGDAJGEE;

	protected object[] MMDHPEANCCK;

	protected HNOIJIAPLAD JPAPDACHEFJ;

	protected PCOILLAMMGA PJGHDCBAPCJ;

	protected IPHBEHDEJNM EGHADHBGELB;

	protected FPBJCEDENFE HIIEEKEFDAD;

	protected DDGJKDGNNNK MAFFLMBCKEJ;

	protected HHJMIOFNAOC BCBKBJOMFPC;

	protected IPJEBGDPLAL CECJHNFPEKF;

	protected CNIHEGJDDHA MHOIEJPLCMF;

	protected CNIHEGJDDHA FMPJCHGFKHB;

	protected uint PKBCIIPGKJG;

	protected NAFDJLFBKBI[] FAKIMENNBCG;

	protected bool BHPCHPJMABK;

	protected bool CIIKMJNDKON;

	private List<uint> ILBAGFGFMEA = new List<uint>(32);

	private List<OBLKDALNBPJ> MLFFJBIOBEP = new List<OBLKDALNBPJ>(32);

	private readonly List<PGCEMCDNEJI> FBJBGMEEHNE = new List<PGCEMCDNEJI>();

	private AJKNCHEJGEA LJOCPOLPOBC;

	protected AJKNCHEJGEA PCKJPNMNFNA;

	[CompilerGenerated]
	private void CNDOCCELMIM(object NAPOICNDPCB)
	{
		Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: false);
		if (MAFFLMBCKEJ is HILDLPDJJJN hILDLPDJJJN)
		{
			if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(hILDLPDJJJN.BPGBGHNBPBI.WorldBoss.KPHCPDGPJBC))
			{
				KLIKAKFHHHP kLIKAKFHHHP = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(hILDLPDJJJN.BPGBGHNBPBI.WorldBoss.KPHCPDGPJBC);
				HNOIJIAPLAD dMLAAAJAFLL = hILDLPDJJJN.PLIAKPIMEOB;
				if (kLIKAKFHHHP != null)
				{
					hILDLPDJJJN.BPGBGHNBPBI.WorldBoss.PHFCPKNENHD = kLIKAKFHHHP.BILCKKLCHJO();
					uint num = kLIKAKFHHHP.KPNEGCKGCKA();
					dMLAAAJAFLL = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
				}
				Singleton<FBMILMFLJFI>.Instance.EFBJOCDDKAM(dMLAAAJAFLL, hILDLPDJJJN.MEFJMGAHFDG, hILDLPDJJJN.BPGBGHNBPBI);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
			}
		}
		else
		{
			LoggerHelper.Error("[Debug]状态错误，无法重新开始战斗");
		}
	}

	protected bool CNEDKFOFEHP(int IHCHOJFOAAJ)
	{
		return GGNBCBBEBGA.Contains(IHCHOJFOAAJ);
	}

	protected bool NDLNKDOMKAG(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		HDOMHMFDACC hDOMHMFDACC = new HDOMHMFDACC();
		hDOMHMFDACC.paramList = NOKFLIKKJAF;
		hDOMHMFDACC._003C_003E4__this = this;
		hDOMHMFDACC.weeklyData = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
		if ((FICFDCELJHE() != null && hDOMHMFDACC.weeklyData != null && hDOMHMFDACC.weeklyData.PLIPDKCFPDD() == hDOMHMFDACC.weeklyData.MHFMOCFNFJN().PLDAKKNIMNB.Count) & LFAFCNAEHPO)
		{
			FBGOIPFBJHN CS_0024_003C_003E8__locals17 = new FBGOIPFBJHN();
			CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1 = hDOMHMFDACC;
			CS_0024_003C_003E8__locals17.weeklyStage = MAFFLMBCKEJ as CEGMFEDDFFH;
			Singleton<KILGDGPEMBF>.Instance.EPDAPDMKJAD(CS_0024_003C_003E8__locals17.weeklyStage.OFCHBADIANN, CS_0024_003C_003E8__locals17.weeklyStage.AKNBEFCHJDP, (int o) =>
			{
				CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.weeklyData.AAGLDGKBNJA = ((CS_0024_003C_003E8__locals17.weeklyStage.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.StepB) ? KIKCLDAPMJK.CustomBoss : KIKCLDAPMJK.Normal);
				CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.weeklyData.EHAHINJHIMH = CS_0024_003C_003E8__locals17.weeklyStage.AKNBEFCHJDP;
				if (CS_0024_003C_003E8__locals17.weeklyStage.OFCHBADIANN == MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.Final)
				{
					if (CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.paramList != null && CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.paramList.Length >= 1)
					{
						EOAADOGBIJA.JHAMDELGKEA lCHDHKPOFMB = (EOAADOGBIJA.JHAMDELGKEA)CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.paramList[0];
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklySettlementPanel, lCHDHKPOFMB);
					}
					else if (Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK())
					{
						Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
					}
					else
					{
						CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1._003C_003E4__this.OBBAHOMKLNP();
					}
				}
				else if (CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.weeklyData != null && CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals1.weeklyData.MHEKPJHNAGO(CS_0024_003C_003E8__locals17.weeklyStage.OFCHBADIANN, CS_0024_003C_003E8__locals17.weeklyStage.AKNBEFCHJDP))
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyRankPromotionDialog);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyModeBSettlementPanel);
				}
			});
			return true;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PEDGCHGFPEJ)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattleDefeatPanel);
			return true;
		}
		if (CECJHNFPEKF == IPJEBGDPLAL.PartyStage)
		{
			OFHIIGJNAPD oFHIIGJNAPD = new OFHIIGJNAPD();
			oFHIIGJNAPD.GICFPAGICGE = JPAPDACHEFJ.IHCHOJFOAAJ;
			if (PJGHDCBAPCJ == null)
			{
				oFHIIGJNAPD.AKKIOHAPEMJ = EGAHAJMOIEO.Lose;
			}
			else
			{
				oFHIIGJNAPD.AKKIOHAPEMJ = PJGHDCBAPCJ.AKKIOHAPEMJ;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeBattleEnd, this, oFHIIGJNAPD);
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			return true;
		}
		if (CECJHNFPEKF == IPJEBGDPLAL.PartyStage)
		{
			OFHIIGJNAPD oFHIIGJNAPD2 = new OFHIIGJNAPD();
			oFHIIGJNAPD2.GICFPAGICGE = JPAPDACHEFJ.IHCHOJFOAAJ;
			if (PJGHDCBAPCJ == null)
			{
				oFHIIGJNAPD2.AKKIOHAPEMJ = EGAHAJMOIEO.Lose;
			}
			else
			{
				oFHIIGJNAPD2.AKKIOHAPEMJ = PJGHDCBAPCJ.AKKIOHAPEMJ;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeBattleEnd, this, oFHIIGJNAPD2);
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			return true;
		}
		return false;
	}

	private void JJLIGDHMHEB()
	{
		if (MAFFLMBCKEJ is FHGGJCMAKPP fHGGJCMAKPP)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
			object[] bLBAOLKJKLI = new object[3] { oJKLJBHFLLF, fHGGJCMAKPP.JFHENJJPPGE, fHGGJCMAKPP.MNLOBDNHMLN };
			Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
		}
	}

	protected void EEFIOPNJNMM()
	{
		IHNMOEOLPGL.NBALAEIFIEO().KABFGAGGGIN(OENNHHMNBJE: true);
	}

	private void KOBOFMBHBJJ()
	{
		if (MAFFLMBCKEJ is JGMDPBACENB jGMDPBACENB)
		{
			object[] bLBAOLKJKLI = new object[3] { jGMDPBACENB.DONIJOKCEHD, jGMDPBACENB.JJDBINEHHEK, jGMDPBACENB.MLEEBIJAMKI };
			Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
		}
	}

	private void EJMIKODKDFP()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
			if (gGCJNLGIJMO != null && gGCJNLGIJMO.BJIPADJCAAE == 4)
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
				return;
			}
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
		}
	}

	private void CJPFDHOMLKI(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ != null)
		{
			foreach (PGCEMCDNEJI item in PJGHDCBAPCJ.EOMELKALGDE)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item);
			}
		}
		if (EGHADHBGELB != null)
		{
			foreach (KeyValuePair<uint, uint> item2 in EGHADHBGELB.NLDIEBOKMDP)
			{
				PGCEMCDNEJI pGCEMCDNEJI = new PGCEMCDNEJI();
				pGCEMCDNEJI.HFECNFHCGGM = item2.Key;
				pGCEMCDNEJI.MBDABOECGJH = item2.Value;
				KHMOHJMDGFM(MLFFJBIOBEP, pGCEMCDNEJI);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item3 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item3, GLKGIAKJEKN, OPJHIDONIBK.normal, (IPJEBGDPLAL)JPAPDACHEFJ.NLCEOGLCJCH);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item3);
		}
		MLFFJBIOBEP.Clear();
	}

	private void DBGBKKCJMOA(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ == null || PJGHDCBAPCJ.BGOBEEDFHOL == null)
		{
			return;
		}
		foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in PJGHDCBAPCJ.BGOBEEDFHOL.OJAKCAPLHAF.DGBHBMJONMJ)
		{
			if (item.PGCIBMAGMCI != CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.LobbyStaminaTransfer)
			{
				continue;
			}
			foreach (PGCEMCDNEJI item2 in item.HKHNLAKKMGC)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item2);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item3 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item3, GLKGIAKJEKN, OPJHIDONIBK.lobbyStaminaTransfer, CECJHNFPEKF);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item3);
		}
		MLFFJBIOBEP.Clear();
	}

	protected void KHMOHJMDGFM(List<OBLKDALNBPJ> JPFCMHEDDEJ, PGCEMCDNEJI NDAPCHJMBGA)
	{
		if (NDAPCHJMBGA.MBDABOECGJH != 0)
		{
			OBLKDALNBPJ oBLKDALNBPJ = new OBLKDALNBPJ();
			oBLKDALNBPJ.HFECNFHCGGM = (int)NDAPCHJMBGA.HFECNFHCGGM;
			oBLKDALNBPJ.MBDABOECGJH = (int)NDAPCHJMBGA.MBDABOECGJH;
			oBLKDALNBPJ.ABKBJNOANEB = (long)NDAPCHJMBGA.DADPFNOEOJC;
			oBLKDALNBPJ.FOJAOKKJJPJ = NDAPCHJMBGA.MDDFBDBEDLO != 0;
			oBLKDALNBPJ.IMIEJBJMMJP = false;
			if (NDAPCHJMBGA.EMFJIGCCBJK.Count > 0)
			{
				oBLKDALNBPJ.JAEDOOLNAIE = new MPCAEBJJGFD();
				foreach (KeyValuePair<uint, uint> item in NDAPCHJMBGA.EMFJIGCCBJK)
				{
					oBLKDALNBPJ.JAEDOOLNAIE.IMJMMNPMIEH = (int)item.Key;
					oBLKDALNBPJ.JAEDOOLNAIE.INBEPFFJIJG = (int)item.Value;
				}
			}
			JPFCMHEDDEJ.Add(oBLKDALNBPJ);
		}
		if (NDAPCHJMBGA.MHKEFAALEGD.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item2 in NDAPCHJMBGA.MHKEFAALEGD)
			{
				OBLKDALNBPJ oBLKDALNBPJ2 = new OBLKDALNBPJ();
				oBLKDALNBPJ2.HFECNFHCGGM = (int)item2.Key;
				oBLKDALNBPJ2.MBDABOECGJH = (int)item2.Value;
				oBLKDALNBPJ2.ABKBJNOANEB = 0L;
				oBLKDALNBPJ2.FOJAOKKJJPJ = false;
				oBLKDALNBPJ2.IMIEJBJMMJP = true;
				JPFCMHEDDEJ.Add(oBLKDALNBPJ2);
			}
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(NDAPCHJMBGA.HFECNFHCGGM);
		if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 10)
		{
			FBJBGMEEHNE.Add(NDAPCHJMBGA);
		}
		if (NDAPCHJMBGA.MDDFBDBEDLO != 0)
		{
			ILBAGFGFMEA.Add(NDAPCHJMBGA.HFECNFHCGGM);
		}
	}

	private void GKBIFKLOPFG(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ != null)
		{
			foreach (PGCEMCDNEJI item in PJGHDCBAPCJ.ICEAAHMCNGM)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item2 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item2, GLKGIAKJEKN, OPJHIDONIBK.firstDrop, (IPJEBGDPLAL)JPAPDACHEFJ.NLCEOGLCJCH);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item2);
		}
		MLFFJBIOBEP.Clear();
	}

	private void HIJPGFAKPDN()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(3300047), null, (object BPNAMLNEDMJ) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	private Dictionary<IPJEBGDPLAL, Action> DHAPEAGAGLM()
	{
		return new Dictionary<IPJEBGDPLAL, Action> { 
		{
			IPJEBGDPLAL.DarkzoneStage,
			MGKNOCEJLLC
		} };
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected Dictionary<IPJEBGDPLAL, Action> NAEHDEKEFAB()
	{
		return new Dictionary<IPJEBGDPLAL, Action>
		{
			{
				IPJEBGDPLAL.InfiniteStage,
				KBCBNPPHKCF
			},
			{
				IPJEBGDPLAL.RogueStage,
				DPAIEGFLHND
			},
			{
				IPJEBGDPLAL.RougeStageV2,
				DPAIEGFLHND
			},
			{
				IPJEBGDPLAL.WorldBossStage,
				EHDDEBAOMKO
			}
		};
	}

	protected override void FAGHHFMMNLH()
	{
		MMDHPEANCCK = MDOEPDEILIN as object[];
		MAFFLMBCKEJ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
		if (MMDHPEANCCK != null)
		{
			JPAPDACHEFJ = MMDHPEANCCK[1] as HNOIJIAPLAD;
			PJGHDCBAPCJ = MMDHPEANCCK[2] as PCOILLAMMGA;
			PKBCIIPGKJG = ((MMDHPEANCCK.Length > 4) ? ((uint)MMDHPEANCCK[4]) : 0u);
			EGHADHBGELB = ((MMDHPEANCCK.Length > 5 && MMDHPEANCCK[5] is IPHBEHDEJNM iPHBEHDEJNM) ? iPHBEHDEJNM : null);
			HIIEEKEFDAD = ((MMDHPEANCCK.Length > 6 && MMDHPEANCCK[6] is FPBJCEDENFE fPBJCEDENFE) ? fPBJCEDENFE : null);
			CECJHNFPEKF = (IPJEBGDPLAL)JPAPDACHEFJ.PAPJDGEPNMB;
			if (MAFFLMBCKEJ.JJPFELPADHE && EIDNMJOFNFF.PCBDPMJFDGN(JPAPDACHEFJ))
			{
				CECJHNFPEKF = IPJEBGDPLAL.BlankStage;
			}
			FMPJCHGFKHB = NPBAOANLMPC(PKBCIIPGKJG);
			MHOIEJPLCMF = BFKNODAKDKC.DIEADPPPIGK(PKBCIIPGKJG);
			Singleton<MGAKAMGODCN>.Instance.FNIPIOPDMIG(JPAPDACHEFJ);
			CJEDNALMJIE();
			KOKPLHIOKOJ();
		}
		BHPCHPJMABK = false;
		NGHOELNANMG = true;
		NOICDENFELJ();
		if (CECJHNFPEKF == IPJEBGDPLAL.MythicHardStage)
		{
			MLMKNPCIAIB(1857u, NPLOICMJEBF);
		}
	}

	protected bool MLOBMBOGJNK(int IHCHOJFOAAJ)
	{
		return JJEKKNJLJCA.Contains(IHCHOJFOAAJ);
	}

	protected bool FOFEAPIDGLN(HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (PLIAKPIMEOB == null)
		{
			return true;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(FMPJCHGFKHB.AKLDKDNDKIP);
		if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(PLIAKPIMEOB.AEKEJJMGOAH);
			if (oIJFLKHENML == null)
			{
				return true;
			}
			if (oIJFLKHENML.PAPJDGEPNMB == 2)
			{
				if (PLIAKPIMEOB.PNGLPEHOINE > BNGMAKOMKFF.HGFLMPLBCBD(PLIAKPIMEOB.AEKEJJMGOAH))
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
					return false;
				}
			}
			else if (oIJFLKHENML.PAPJDGEPNMB == 130 && PLIAKPIMEOB.PNGLPEHOINE > Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PLIAKPIMEOB.AEKEJJMGOAH, MDNIILLFDAD: false, 0L))
			{
				PDOCNHDPILG.CBBIHBMBHCF(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(194006L).EIMFKKINHMG), oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE));
				return false;
			}
		}
		else
		{
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(PLIAKPIMEOB.IMEAODHGMCO);
			if (oIJFLKHENML2 == null)
			{
				return true;
			}
			if (oIJFLKHENML2.PAPJDGEPNMB == 2)
			{
				if (PLIAKPIMEOB.JNELCBJGAKC > BNGMAKOMKFF.HGFLMPLBCBD(PLIAKPIMEOB.IMEAODHGMCO))
				{
					PDOCNHDPILG.CBBIHBMBHCF(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(194006L).EIMFKKINHMG), oIJFLKHENML2.MOLMKCBPIAH.EFBNCCHMFCE));
					return false;
				}
			}
			else if (oIJFLKHENML2.PAPJDGEPNMB == 130 && PLIAKPIMEOB.JNELCBJGAKC > Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PLIAKPIMEOB.IMEAODHGMCO, MDNIILLFDAD: false, 0L))
			{
				PDOCNHDPILG.CBBIHBMBHCF(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(194006L).EIMFKKINHMG), oIJFLKHENML2.MOLMKCBPIAH.EFBNCCHMFCE));
				return false;
			}
		}
		return true;
	}

	private void EEMGNLHBMDE()
	{
		if (MAFFLMBCKEJ is BOMIGPKFMMI bOMIGPKFMMI)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
			object[] bLBAOLKJKLI = new object[9] { oJKLJBHFLLF, bOMIGPKFMMI.JFHENJJPPGE, bOMIGPKFMMI.MNLOBDNHMLN, bOMIGPKFMMI.INAMGLMBJLK, bOMIGPKFMMI.GKFGNLDMGMD, bOMIGPKFMMI.BLKFJPCJEMJ, bOMIGPKFMMI.JLNIDNOPOLG, bOMIGPKFMMI.BAGKICDNMPD, bOMIGPKFMMI.OFJJPEFOPKH };
			Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (LJOCPOLPOBC != null)
		{
			LJOCPOLPOBC.OFCHJEBIIKP();
			LJOCPOLPOBC = null;
		}
		if (PCKJPNMNFNA != null)
		{
			PCKJPNMNFNA.OFCHJEBIIKP();
			PCKJPNMNFNA = null;
		}
		GBAGAGLJNAD.GCOIBHGFMOC();
	}

	[CompilerGenerated]
	private void JJHKAEGDPFG(object BPHHALPPCME)
	{
		for (int i = 0; i < ILBAGFGFMEA.Count; i++)
		{
			PDOCNHDPILG.DPKEEBEJHHK(ILBAGFGFMEA.get_Item(i));
		}
		ILBAGFGFMEA.Clear();
	}

	private void GAAJBKFIHLG(Transform GLKGIAKJEKN)
	{
		foreach (AJJCJPCAAHL.CJLNMHCKGKD.BNMPOGAJIGB item in IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.MKIHGGEICGG())
		{
			if (item.EMCJAECHMIJ == AJJCJPCAAHL.CGLHCCMKIMN.RogueCoinItem || item.EMCJAECHMIJ == AJJCJPCAAHL.CGLHCCMKIMN.RogueGradePoint)
			{
				PGCEMCDNEJI nDAPCHJMBGA = new PGCEMCDNEJI
				{
					MBDABOECGJH = (uint)item.DLNMMODBIIJ,
					HFECNFHCGGM = item.BJHIGAPDGBP
				};
				KHMOHJMDGFM(MLFFJBIOBEP, nDAPCHJMBGA);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item2 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item2, GLKGIAKJEKN, OPJHIDONIBK.normal, CECJHNFPEKF);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item2);
		}
		MLFFJBIOBEP.Clear();
	}

	protected virtual void DLMJPLHAHOP(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
	}

	protected void EHDDEBAOMKO()
	{
		if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(PJGHDCBAPCJ.HANLLKICLBO.WorldBoss.KPHCPDGPJBC))
		{
			Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(PJGHDCBAPCJ.HANLLKICLBO.WorldBoss.KPHCPDGPJBC).BGPPLNPPDNF(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI);
			Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: true, checked((int errorCode) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					_ = (ulong)(ushort)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC7*/;
				}
				if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_001c: Read out of bounds.*/;
			}));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
		}
	}

	private void EHNHCACAKAP()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void MGKNOCEJLLC()
	{
		DMAIBPDOCDD.BNNAOFANOEO.IIKAEOHBFFD(NNJJLHHLMCB: false, ACGKHACLKNN: false);
	}

	private void LFGMOKAEMDN()
	{
		object[] bLBAOLKJKLI = new object[1] { PKBCIIPGKJG };
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
	}

	protected void BGJLADJDPDA()
	{
		Dictionary<IPJEBGDPLAL, Action> dictionary = DHAPEAGAGLM();
		if (dictionary.ContainsKey(CECJHNFPEKF))
		{
			dictionary.get_Item(CECJHNFPEKF)();
		}
		else
		{
			if (Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
			{
				return;
			}
			if (JPAPDACHEFJ.IMEAODHGMCO != 0)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(JPAPDACHEFJ.IMEAODHGMCO);
				if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 2 && JPAPDACHEFJ.JNELCBJGAKC > BNGMAKOMKFF.HGFLMPLBCBD(JPAPDACHEFJ.IMEAODHGMCO))
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
					return;
				}
			}
			CriWareAudioController.AHLADIMICNF();
			if (MAFFLMBCKEJ.JJPFELPADHE)
			{
				Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(JPAPDACHEFJ, GOLHHIBEAII: true);
				return;
			}
			Dictionary<IPJEBGDPLAL, Action> dictionary2 = KLBOAMFMHBA();
			if (dictionary2.ContainsKey(CECJHNFPEKF))
			{
				dictionary2.get_Item(CECJHNFPEKF)();
				return;
			}
			MFPBCEEADJK dataById = LKPKEOCIFAI.JJLJKOKFEAD.GetDataById(JPAPDACHEFJ.NLCEOGLCJCH, ignoreEmpty: true);
			if (dataById != null)
			{
				NJFKHEODNKB(dataById);
			}
			KNMGLPIPNFA();
		}
	}

	protected void JCCPKGOKGMB()
	{
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(LODPNJFOIBN.UIGuildWarCombatLoadingPanel, KLPOLAPCBLG: false);
	}

	private void GCOFBMBJEKD()
	{
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
		StageOther stageOther = new StageOther();
		stageOther.Score = new FIDKAFHNDBM();
		if (PJGHDCBAPCJ == null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP { KNJHDJNCIJH: IOPFGAFMMPO iOPFGAFMMPO })
			{
				stageOther.Score.FHIJJKLFAHG = iOPFGAFMMPO.FHIJJKLFAHG;
				stageOther.Score.NDCNCJIHOED = iOPFGAFMMPO.NNBEKCIJEKK;
			}
		}
		else
		{
			stageOther.Score.FHIJJKLFAHG = PJGHDCBAPCJ.HANLLKICLBO.Score.FHIJJKLFAHG;
			stageOther.Score.NDCNCJIHOED = PJGHDCBAPCJ.HANLLKICLBO.Score.NDCNCJIHOED;
		}
		object[] bLBAOLKJKLI = new object[2] { oJKLJBHFLLF, stageOther };
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
	}

	private void HGNDPHDHIMH()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void NJFKHEODNKB(MFPBCEEADJK GHIBHHMOPPN)
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(GHIBHHMOPPN.AKEPCIAHMJC);
		if (dataById == null)
		{
			return;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(GHIBHHMOPPN.CICBJAGANKJ, KAFGHMIAFED: true, 0L);
		dataById.LNGFOILBKBF.TryGetValue(GHIBHHMOPPN.CICBJAGANKJ, out var value);
		if (value != 0 && num <= 0)
		{
			int num2 = 0;
			if (JPAPDACHEFJ.NLCEOGLCJCH == 20)
			{
				num2 = 194002;
			}
			else if (JPAPDACHEFJ.NLCEOGLCJCH == 21)
			{
				num2 = 194003;
			}
			else if (JPAPDACHEFJ.NLCEOGLCJCH == 22)
			{
				num2 = 194004;
			}
			else if (JPAPDACHEFJ.NLCEOGLCJCH == 31)
			{
				num2 = 194005;
			}
			if (num2 != 0)
			{
				string arg = HOMJKCMHFCE.OEFJKLGKDEC(num2);
				arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(194006), arg);
				PDOCNHDPILG.DLPJCGHFIBL(arg);
			}
		}
	}

	protected void CEDLKFEOJAL()
	{
		if (!(MAFFLMBCKEJ is BOMIGPKFMMI bOMIGPKFMMI))
		{
			AHGGIFMAKAB();
			return;
		}
		RepeatedField<EGHEMKJJCAM> repeatedField = PJGHDCBAPCJ?.HANLLKICLBO?.Unite?.BJJGALGICKD;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			AHGGIFMAKAB();
		}
		else
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			uint eMOAEIIAJCD = bOMIGPKFMMI.JFHENJJPPGE;
			if (LOBNOFEDINE(eMOAEIIAJCD, JPAPDACHEFJ.BJHIGAPDGBP))
			{
				Singleton<KILGDGPEMBF>.Instance.JHBPOFNNHEK(eMOAEIIAJCD, (int errorCode) =>
				{
					if (errorCode == -1000001)
					{
						Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int infoErrorCode) =>
						{
							Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(infoErrorCode != -1000001);
						});
					}
					else
					{
						Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
					}
				});
			}
			else
			{
				bOMIGPKFMMI.LJBOCBHJPFL();
			}
		}
	}

	private void DGKLPOLBPIH()
	{
		Singleton<DBMPJMJFMBJ>.Instance.ILICJACHFJA();
		KNMGLPIPNFA();
	}

	[CompilerGenerated]
	private void IOHMDLCEBKJ(object BPNAMLNEDMJ)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected CNIHEGJDDHA NPBAOANLMPC(uint IHCHOJFOAAJ)
	{
		return BFKNODAKDKC.NMAABJDIGLD(CECJHNFPEKF, IHCHOJFOAAJ, out CIIKMJNDKON);
	}

	[CompilerGenerated]
	private void FIMHMCLCEEL(object BPNAMLNEDMJ)
	{
		DDGJKDGNNNK mAFFLMBCKEJ = MAFFLMBCKEJ;
		if (mAFFLMBCKEJ != null && mAFFLMBCKEJ.JMGIPECJDGI)
		{
			List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			list.Clear();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.DBGMCFJCLMG(list);
			foreach (HCMEGELGGDA item in list)
			{
				if (item is IMIPKEGHHMP iMIPKEGHHMP && iMIPKEGHHMP.IPNFGGCODCH != 0)
				{
					Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(iMIPKEGHHMP.IPNFGGCODCH, 2);
					break;
				}
			}
			global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobalObject(list);
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
		object[] bLBAOLKJKLI = new object[2] { oJKLJBHFLLF, MAFFLMBCKEJ.BPGBGHNBPBI };
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
	}

	private void JBPACOMFCEP(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ == null || PJGHDCBAPCJ.BGOBEEDFHOL == null)
		{
			return;
		}
		foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in PJGHDCBAPCJ.BGOBEEDFHOL.OJAKCAPLHAF.DGBHBMJONMJ)
		{
			if (item.PGCIBMAGMCI != CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtralUpAct)
			{
				continue;
			}
			foreach (PGCEMCDNEJI item2 in item.HKHNLAKKMGC)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item2);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item3 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item3, GLKGIAKJEKN, OPJHIDONIBK.actDropUp, CECJHNFPEKF);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item3);
		}
		MLFFJBIOBEP.Clear();
	}

	private void NAAJLBGPMNK()
	{
		StageOther stageOther = (MAFFLMBCKEJ as IGMFKDGBGND).JDGHLPHNHGC;
		if (stageOther == null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is IGMFKDGBGND iGMFKDGBGND)
		{
			stageOther = iGMFKDGBGND.JDGHLPHNHGC;
		}
		if (stageOther == null)
		{
			stageOther = Singleton<AccountNetCmdHandler>.Instance.JJFFBKHJBHF()?.BPGBGHNBPBI;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
		object[] bLBAOLKJKLI = new object[2] { oJKLJBHFLLF, stageOther };
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
	}

	protected void NNMIBPLDDBD(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		if (Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
		{
			return;
		}
		if (JPAPDACHEFJ.IHCHOJFOAAJ == 10103 && ResUtils.BDHJAKNLDDJ())
		{
			Singleton<AccountNetCmdHandler>.Instance.Logout();
		}
		else if (Singleton<PAHMPADHKFO>.Instance.BACDOINBNCC && MHOIEJPLCMF != null && !LKPKEOCIFAI.NFHGNKKDPII.DGEFCFFDLKL.Contains(MHOIEJPLCMF.IHCHOJFOAAJ))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1429u, null);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(901053), null, (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			Singleton<KIENJEIHOOM>.Instance.IJLOBKNAMBJ();
		}
		else
		{
			DLMJPLHAHOP(LFAFCNAEHPO, NOKFLIKKJAF);
		}
	}

	private void FLJLGLIIDMP()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(570186), null, (object NAPOICNDPCB) =>
		{
			Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: false);
			if (MAFFLMBCKEJ is HILDLPDJJJN hILDLPDJJJN)
			{
				if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(hILDLPDJJJN.BPGBGHNBPBI.WorldBoss.KPHCPDGPJBC))
				{
					KLIKAKFHHHP kLIKAKFHHHP = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(hILDLPDJJJN.BPGBGHNBPBI.WorldBoss.KPHCPDGPJBC);
					HNOIJIAPLAD dMLAAAJAFLL = hILDLPDJJJN.PLIAKPIMEOB;
					if (kLIKAKFHHHP != null)
					{
						hILDLPDJJJN.BPGBGHNBPBI.WorldBoss.PHFCPKNENHD = kLIKAKFHHHP.BILCKKLCHJO();
						uint num = kLIKAKFHHHP.KPNEGCKGCKA();
						dMLAAAJAFLL = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
					}
					Singleton<FBMILMFLJFI>.Instance.EFBJOCDDKAM(dMLAAAJAFLL, hILDLPDJJJN.MEFJMGAHFDG, hILDLPDJJJN.BPGBGHNBPBI);
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
				}
			}
			else
			{
				LoggerHelper.Error("[Debug]状态错误，无法重新开始战斗");
			}
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	protected void KBCBNPPHKCF()
	{
	}

	protected CEGMFEDDFFH FICFDCELJHE()
	{
		if (JPAPDACHEFJ.PAPJDGEPNMB == 24 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH)
		{
			return Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
		}
		return null;
	}

	protected void FIGAEPEAOKO(OBLKDALNBPJ KBCLEDBADHK, Transform GLBFMEOGCKC, OPJHIDONIBK LMHAKMJOBEO, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.NormalStage)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KBCLEDBADHK.HFECNFHCGGM);
		if (FHHHHHIMABG == IPJEBGDPLAL.EventTogetherStage)
		{
			GBAGAGLJNAD.FIGAEPEAOKO(KBCLEDBADHK, GLBFMEOGCKC, LMHAKMJOBEO, FHHHHHIMABG);
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HJEOEEHIBHG.FGFNMCNCKHB;
		if (oIJFLKHENML == null || !repeatedField.Contains((uint)oIJFLKHENML.PAPJDGEPNMB))
		{
			GBAGAGLJNAD.FIGAEPEAOKO(KBCLEDBADHK, GLBFMEOGCKC, LMHAKMJOBEO, FHHHHHIMABG);
		}
	}

	private bool CFPHLMEHLNC(ulong FLHJHNHEODB)
	{
		if (!Singleton<PCJKIFLOMPO>.Instance.CPFDFBDLDFF)
		{
			return false;
		}
		PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(FLHJHNHEODB);
		if (pACDLCIAFCK != null)
		{
			return Singleton<PCJKIFLOMPO>.Instance.FHIPFDHBNCI(pACDLCIAFCK);
		}
		return false;
	}

	protected bool ODPPHLNCABF(int IHCHOJFOAAJ)
	{
		if (MLOBMBOGJNK(IHCHOJFOAAJ))
		{
			return false;
		}
		NAFDJLFBKBI[] fAKIMENNBCG = FAKIMENNBCG;
		for (int i = 0; i < fAKIMENNBCG.Length; i++)
		{
			NAFDJLFBKBI nAFDJLFBKBI = fAKIMENNBCG[i];
			if (nAFDJLFBKBI.KPJGNNOMFAE == 1 && nAFDJLFBKBI.GLMHFKJLMDP == IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	protected void BPCKNBCBGCL(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		NPOENPOMLKJ CS_0024_003C_003E8__locals3 = new NPOENPOMLKJ();
		NNMIBPLDDBD(LFAFCNAEHPO, NOKFLIKKJAF);
		CS_0024_003C_003E8__locals3.eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
		CS_0024_003C_003E8__locals3.eventSystem.enabled = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals3.eventSystem.enabled = true;
		});
	}

	protected void AHGGIFMAKAB()
	{
		if (Singleton<ANLAMDLLMCM>.Instance.EABJPFAKDGC)
		{
			int num = Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL("UIBattleIndexPanelV2");
			FBMILMFLJFI.DNEMEEEFBHE dNEMEEEFBHE = Singleton<FBMILMFLJFI>.Instance.KPKIGHFCJMA(OPAIOHOAACK.CommandCenter);
			bool flag = false;
			for (int i = 0; i < dNEMEEEFBHE.KEFIJBLEDOJ.Count; i++)
			{
				if (dNEMEEEFBHE.KEFIJBLEDOJ.get_Item(i).NHKPCEKHMKG == num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				int num2 = dNEMEEEFBHE.KEFIJBLEDOJ.Count - 1;
				while (num2 >= 0 && dNEMEEEFBHE.KEFIJBLEDOJ.get_Item(num2).NHKPCEKHMKG != num)
				{
					dNEMEEEFBHE.KEFIJBLEDOJ.RemoveAt(num2);
					num2--;
				}
			}
		}
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
	}

	private void BPMHEGKDEBH()
	{
		object[] bLBAOLKJKLI = new object[2] { null, MAFFLMBCKEJ.BPGBGHNBPBI };
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
	}

	[CompilerGenerated]
	internal static MPCAEBJJGFD LMJFMOIKMIB(MPCAEBJJGFD FPCBBCBABEO, MPCAEBJJGFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return FPCBBCBABEO;
		}
		if (FPCBBCBABEO == null)
		{
			FPCBBCBABEO = FAGMGGJEEDO;
		}
		else if (FPCBBCBABEO.IMJMMNPMIEH == FAGMGGJEEDO.IMJMMNPMIEH)
		{
			FPCBBCBABEO.INBEPFFJIJG += FAGMGGJEEDO.INBEPFFJIJG;
		}
		else
		{
			LoggerHelper.Error($"配件转化的道具不统一({FPCBBCBABEO.IMJMMNPMIEH}!={FAGMGGJEEDO.IMJMMNPMIEH})，将无法合并，请确定配置");
		}
		return FPCBBCBABEO;
	}

	private void KFEOGCEABIF()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(3300047), null, (object BPNAMLNEDMJ) =>
		{
			DDGJKDGNNNK mAFFLMBCKEJ = MAFFLMBCKEJ;
			if (mAFFLMBCKEJ != null && mAFFLMBCKEJ.JMGIPECJDGI)
			{
				List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
				list.Clear();
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.DBGMCFJCLMG(list);
				foreach (HCMEGELGGDA item in list)
				{
					if (item is IMIPKEGHHMP iMIPKEGHHMP && iMIPKEGHHMP.IPNFGGCODCH != 0)
					{
						Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(iMIPKEGHHMP.IPNFGGCODCH, 2);
						break;
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobalObject(list);
			}
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
			object[] bLBAOLKJKLI = new object[2] { oJKLJBHFLLF, MAFFLMBCKEJ.BPGBGHNBPBI };
			Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	protected void CJEDNALMJIE()
	{
		if (JPAPDACHEFJ == null)
		{
			return;
		}
		BCBKBJOMFPC = JPAPDACHEFJ.OPHCNFHPCBI;
		FAKIMENNBCG = BCBKBJOMFPC.PFOPKNPOBIA;
		List<uint> list = BCBKBJOMFPC.JHIDBJMKECC.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != 0)
			{
				GGNBCBBEBGA.Add((int)list.get_Item(i));
			}
		}
		List<uint> list2 = BCBKBJOMFPC.AOGJKLHMMBF.ToList();
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2.get_Item(j) != 0)
			{
				PAMNCMPEDFH.Add((int)list2.get_Item(j));
			}
		}
		foreach (NAFDJLFBKBI item in FAKIMENNBCG.ToList())
		{
			if (item.GLMHFKJLMDP > 0 && (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.GLMHFKJLMDP) != null || item.KPJGNNOMFAE == 1) && item.KPJGNNOMFAE != 1)
			{
				JJEKKNJLJCA.Add(item.GLMHFKJLMDP);
			}
		}
	}

	protected virtual void NOICDENFELJ()
	{
	}

	private Dictionary<IPJEBGDPLAL, Action> KLBOAMFMHBA()
	{
		return new Dictionary<IPJEBGDPLAL, Action>
		{
			{
				IPJEBGDPLAL.WeeklyStage,
				GBGEKPCAFAG
			},
			{
				IPJEBGDPLAL.MythicStage,
				KOBOFMBHBJJ
			},
			{
				IPJEBGDPLAL.ExpandStage,
				EEMGNLHBMDE
			},
			{
				IPJEBGDPLAL.NormalStage,
				LFGMOKAEMDN
			},
			{
				IPJEBGDPLAL.EventStage,
				HMBLIKJINFB
			},
			{
				IPJEBGDPLAL.EventScoreStage,
				GCOFBMBJEKD
			},
			{
				IPJEBGDPLAL.EventPazzleStage,
				NAAJLBGPMNK
			},
			{
				IPJEBGDPLAL.GuildOutpostStage,
				HIJPGFAKPDN
			},
			{
				IPJEBGDPLAL.GuildBossStage,
				KFEOGCEABIF
			},
			{
				IPJEBGDPLAL.DungeonStage,
				EHNHCACAKAP
			},
			{
				IPJEBGDPLAL.EventTogetherStage,
				KIOCONPEGMA
			},
			{
				IPJEBGDPLAL.RogueStage,
				HGNDPHDHIMH
			},
			{
				IPJEBGDPLAL.RougeStageV2,
				HGNDPHDHIMH
			},
			{
				IPJEBGDPLAL.StakeScoreStage,
				DGKLPOLBPIH
			},
			{
				IPJEBGDPLAL.MythicHardStage,
				JJLIGDHMHEB
			},
			{
				IPJEBGDPLAL.WorldBossStage,
				FLJLGLIIDMP
			},
			{
				IPJEBGDPLAL.EndlessTowerStage,
				BPMHEGKDEBH
			}
		};
	}

	public MDGFLBGGDFO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	protected void DPAIEGFLHND()
	{
		IHNMOEOLPGL.NBALAEIFIEO().KABFGAGGGIN(OENNHHMNBJE: false);
	}

	protected void LCPLMCLEMML(Transform GLBFMEOGCKC, Transform GLKGIAKJEKN)
	{
		FBJBGMEEHNE.Clear();
		if (GLKGIAKJEKN == null)
		{
			return;
		}
		if (CECJHNFPEKF == IPJEBGDPLAL.RougeStageV2)
		{
			GAAJBKFIHLG(GLKGIAKJEKN);
		}
		else
		{
			GKBIFKLOPFG(GLKGIAKJEKN);
			LPCJGAODBJI(GLKGIAKJEKN);
			HEINFOKEHCH(GLKGIAKJEKN);
			CJPFDHOMLKI(GLKGIAKJEKN);
			NOHMEHCDDNC(GLKGIAKJEKN);
			BGCJBFNGKLH(GLKGIAKJEKN);
			JBPACOMFCEP(GLKGIAKJEKN);
			DBGBKKCJMOA(GLKGIAKJEKN);
		}
		if (ILBAGFGFMEA.Count <= 0)
		{
			return;
		}
		LJOCPOLPOBC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			for (int i = 0; i < ILBAGFGFMEA.Count; i++)
			{
				PDOCNHDPILG.DPKEEBEJHHK(ILBAGFGFMEA.get_Item(i));
			}
			ILBAGFGFMEA.Clear();
		});
	}

	private void KIOCONPEGMA()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private int OLEBHCLNFGB(OBLKDALNBPJ ACCGGGPIHAM, OBLKDALNBPJ FMDHHEJLPML)
	{
		if (CFPHLMEHLNC((ulong)ACCGGGPIHAM.ABKBJNOANEB) == CFPHLMEHLNC((ulong)FMDHHEJLPML.ABKBJNOANEB))
		{
			if (DDFAEHBFDEJ((ulong)ACCGGGPIHAM.ABKBJNOANEB) == DDFAEHBFDEJ((ulong)FMDHHEJLPML.ABKBJNOANEB))
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(ACCGGGPIHAM.HFECNFHCGGM);
				OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(FMDHHEJLPML.HFECNFHCGGM);
				if (oIJFLKHENML != null && oIJFLKHENML2 != null && oIJFLKHENML.LLHOLOLDGHL < oIJFLKHENML2.LLHOLOLDGHL)
				{
					return 1;
				}
				if (ACCGGGPIHAM.HFECNFHCGGM < FMDHHEJLPML.HFECNFHCGGM)
				{
					return 1;
				}
				return -1;
			}
			if (!DDFAEHBFDEJ((ulong)ACCGGGPIHAM.ABKBJNOANEB))
			{
				return 1;
			}
			return -1;
		}
		if (!CFPHLMEHLNC((ulong)ACCGGGPIHAM.ABKBJNOANEB))
		{
			return 1;
		}
		return -1;
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	protected virtual void KNMGLPIPNFA()
	{
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ);
	}

	private void NOHMEHCDDNC(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ == null || PJGHDCBAPCJ.BGOBEEDFHOL == null)
		{
			return;
		}
		foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in PJGHDCBAPCJ.BGOBEEDFHOL.OJAKCAPLHAF.DGBHBMJONMJ)
		{
			if (item.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraCoin || item.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraExpBook || item.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraDropPackage || item.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.LobbyStaminaTransfer || item.PGCIBMAGMCI == CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtralUpAct)
			{
				continue;
			}
			foreach (PGCEMCDNEJI item2 in item.HKHNLAKKMGC)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item2);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item3 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item3, GLKGIAKJEKN, OPJHIDONIBK.normal, (IPJEBGDPLAL)JPAPDACHEFJ.NLCEOGLCJCH);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item3);
		}
		MLFFJBIOBEP.Clear();
	}

	protected bool LOBNOFEDINE(uint EMOAEIIAJCD, uint PAPNJOHELJJ)
	{
		Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(EMOAEIIAJCD, out var value);
		FJCGPAFIHFP fJCGPAFIHFP = ((value != null) ? LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(value.PHFCPKNENHD) : LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(EMOAEIIAJCD));
		if (fJCGPAFIHFP == null)
		{
			return false;
		}
		for (int i = 0; i < fJCGPAFIHFP.LFDIBLKCBNJ.Count; i++)
		{
			IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(fJCGPAFIHFP.LFDIBLKCBNJ[i]);
			if (dataById != null && dataById.KKOJIKIGGNO != 0 && dataById.KKOJIKIGGNO == PAPNJOHELJJ)
			{
				return true;
			}
		}
		return false;
	}

	private void LPCJGAODBJI(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ == null || PJGHDCBAPCJ.BGOBEEDFHOL == null)
		{
			return;
		}
		foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in PJGHDCBAPCJ.BGOBEEDFHOL.OJAKCAPLHAF.DGBHBMJONMJ)
		{
			if (item.PGCIBMAGMCI != CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraCoin && item.PGCIBMAGMCI != CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraExpBook && item.PGCIBMAGMCI != CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.ExtraDropPackage)
			{
				continue;
			}
			foreach (PGCEMCDNEJI item2 in item.HKHNLAKKMGC)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item2);
			}
		}
		foreach (OBLKDALNBPJ item3 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item3, GLKGIAKJEKN, OPJHIDONIBK.extra, (IPJEBGDPLAL)JPAPDACHEFJ.NLCEOGLCJCH);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item3);
		}
		MLFFJBIOBEP.Clear();
	}

	private void HEINFOKEHCH(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ != null)
		{
			foreach (PGCEMCDNEJI item in PJGHDCBAPCJ.HECEPHGNKBN)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item);
			}
		}
		MLFFJBIOBEP.Sort(OLEBHCLNFGB);
		foreach (OBLKDALNBPJ item2 in MLFFJBIOBEP)
		{
			FIGAEPEAOKO(item2, GLKGIAKJEKN, OPJHIDONIBK.challenge, (IPJEBGDPLAL)JPAPDACHEFJ.NLCEOGLCJCH);
			Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item2);
		}
		MLFFJBIOBEP.Clear();
	}

	private void GBGEKPCAFAG()
	{
		JDBDMIAEAIH CS_0024_003C_003E8__locals10 = new JDBDMIAEAIH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.weeklyData = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
		if (CS_0024_003C_003E8__locals10.weeklyData == null)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals10.weeklyData.PIPAKAOHMPP())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(180182), null, (object obj) =>
			{
				object[] bLBAOLKJKLI = new object[1] { CS_0024_003C_003E8__locals10.weeklyData.ONOJMFBFPFL.IHCHOJFOAAJ };
				Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(CS_0024_003C_003E8__locals10._003C_003E4__this.JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: false);
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(CS_0024_003C_003E8__locals10._003C_003E4__this.JPAPDACHEFJ, bLBAOLKJKLI);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(180181), null, (object obj) =>
			{
				object[] bLBAOLKJKLI = new object[1] { CS_0024_003C_003E8__locals10.weeklyData.ONOJMFBFPFL.IHCHOJFOAAJ };
				Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(CS_0024_003C_003E8__locals10._003C_003E4__this.JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: false);
				Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(CS_0024_003C_003E8__locals10._003C_003E4__this.JPAPDACHEFJ, bLBAOLKJKLI);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		}
	}

	protected void EPKDKLOPHLG(Transform MAIJDDOPMHG)
	{
		if (PJGHDCBAPCJ == null)
		{
			MAIJDDOPMHG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MPCAEBJJGFD fPCBBCBABEO = null;
		MPCAEBJJGFD fAGMGGJEEDO = AJBFPGDBNPC.IFIMJMDINGI(PJGHDCBAPCJ.ICEAAHMCNGM);
		fPCBBCBABEO = LMJFMOIKMIB(fPCBBCBABEO, fAGMGGJEEDO);
		if (PJGHDCBAPCJ.BGOBEEDFHOL != null)
		{
			foreach (CIPNJNHFNCC.AALEKPINFDK.DFDIKPNIIPF item in PJGHDCBAPCJ.BGOBEEDFHOL.OJAKCAPLHAF.DGBHBMJONMJ)
			{
				fAGMGGJEEDO = AJBFPGDBNPC.IFIMJMDINGI(item.HKHNLAKKMGC);
				fPCBBCBABEO = LMJFMOIKMIB(fPCBBCBABEO, fAGMGGJEEDO);
			}
		}
		if (PJGHDCBAPCJ.GGGKHFFLNAH != null)
		{
			foreach (GCEHAIOGOMN item2 in PJGHDCBAPCJ.GGGKHFFLNAH.BGOBEEDFHOL)
			{
				fAGMGGJEEDO = AJBFPGDBNPC.IFIMJMDINGI(item2.HKHNLAKKMGC);
				fPCBBCBABEO = LMJFMOIKMIB(fPCBBCBABEO, fAGMGGJEEDO);
			}
		}
		fAGMGGJEEDO = AJBFPGDBNPC.IFIMJMDINGI(PJGHDCBAPCJ.HECEPHGNKBN);
		fPCBBCBABEO = LMJFMOIKMIB(fPCBBCBABEO, fAGMGGJEEDO);
		fAGMGGJEEDO = AJBFPGDBNPC.IFIMJMDINGI(PJGHDCBAPCJ.EOMELKALGDE);
		fPCBBCBABEO = LMJFMOIKMIB(fPCBBCBABEO, fAGMGGJEEDO);
		if (fPCBBCBABEO != null)
		{
			MAIJDDOPMHG.KJKHOEOBEPE(JLDANEKNAAH: true);
			new ONDMEPKKOKJ(MAIJDDOPMHG).DFEDDMOIDAH(fPCBBCBABEO);
		}
		else
		{
			MAIJDDOPMHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void BGCJBFNGKLH(Transform GLKGIAKJEKN)
	{
		if (PJGHDCBAPCJ == null || PJGHDCBAPCJ.GGGKHFFLNAH == null)
		{
			return;
		}
		List<GCEHAIOGOMN> list = new List<GCEHAIOGOMN>();
		foreach (GCEHAIOGOMN item in PJGHDCBAPCJ.GGGKHFFLNAH.BGOBEEDFHOL)
		{
			list.Add(item);
		}
		list.Sort((GCEHAIOGOMN a, GCEHAIOGOMN b) => (a.FGEKFKPFBBB < b.FGEKFKPFBBB) ? 1 : (-1));
		foreach (GCEHAIOGOMN item2 in list)
		{
			foreach (PGCEMCDNEJI item3 in item2.HKHNLAKKMGC)
			{
				KHMOHJMDGFM(MLFFJBIOBEP, item3);
				MLFFJBIOBEP.Sort(OLEBHCLNFGB);
				foreach (OBLKDALNBPJ item4 in MLFFJBIOBEP)
				{
					if (CECJHNFPEKF == IPJEBGDPLAL.CashStage)
					{
						List<uint> list2 = Singleton<KCNFHMGJJHM>.Instance.BJKJKOANIMC(JPAPDACHEFJ.IHCHOJFOAAJ);
						OPJHIDONIBK lMHAKMJOBEO = (OPJHIDONIBK)item2.FGEKFKPFBBB;
						if (!list2.Contains((uint)item4.HFECNFHCGGM))
						{
							lMHAKMJOBEO = OPJHIDONIBK.None;
						}
						FIGAEPEAOKO(item4, GLKGIAKJEKN, lMHAKMJOBEO, (IPJEBGDPLAL)JPAPDACHEFJ.NLCEOGLCJCH);
						Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item4);
					}
					else if (CECJHNFPEKF == IPJEBGDPLAL.EventScoreStage)
					{
						FIGAEPEAOKO(item4, GLKGIAKJEKN, (OPJHIDONIBK)item2.FGEKFKPFBBB, CECJHNFPEKF);
						Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item4);
					}
					else
					{
						OPJHIDONIBK lMHAKMJOBEO2 = OPJHIDONIBK.treasureBox;
						FIGAEPEAOKO(item4, GLKGIAKJEKN, lMHAKMJOBEO2, CECJHNFPEKF);
						Singleton<KMGAMKPNMOB>.Instance.KMDOACPHMJL(item4);
					}
				}
				MLFFJBIOBEP.Clear();
			}
		}
	}

	protected Dictionary<IPJEBGDPLAL, Action> HFAKGBGLJCO()
	{
		return new Dictionary<IPJEBGDPLAL, Action>
		{
			{
				IPJEBGDPLAL.RogueStage,
				EEFIOPNJNMM
			},
			{
				IPJEBGDPLAL.RougeStageV2,
				EEFIOPNJNMM
			},
			{
				IPJEBGDPLAL.WorldBossStage,
				EHDDEBAOMKO
			},
			{
				IPJEBGDPLAL.GuildwarBossrushStage,
				EJMIKODKDFP
			},
			{
				IPJEBGDPLAL.GuildwarSearchStage,
				JCCPKGOKGMB
			},
			{
				IPJEBGDPLAL.ExpandStage,
				CEDLKFEOJAL
			}
		};
	}

	protected bool ANNEIMGHPBO(int IHCHOJFOAAJ)
	{
		return PAMNCMPEDFH.Contains(IHCHOJFOAAJ);
	}

	private void HMBLIKJINFB()
	{
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
		object[] bLBAOLKJKLI = new object[2] { oJKLJBHFLLF, MAFFLMBCKEJ.BPGBGHNBPBI };
		Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, bLBAOLKJKLI, PKBCIIPGKJG);
	}

	private void KOKPLHIOKOJ()
	{
		JKOOGDAJGEE = new IIFLCHOAPCK(JPAPDACHEFJ, PJGHDCBAPCJ, MAFFLMBCKEJ, BCBKBJOMFPC, CECJHNFPEKF, MHOIEJPLCMF, FMPJCHGFKHB, PKBCIIPGKJG);
	}

	private bool DDFAEHBFDEJ(ulong FLHJHNHEODB)
	{
		PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(FLHJHNHEODB);
		if (pACDLCIAFCK != null && pACDLCIAFCK.AJNDDJCCPAL)
		{
			return true;
		}
		return false;
	}

	private void NPLOICMJEBF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}
}
