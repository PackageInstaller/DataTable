using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;

public class AOCNCHBALPK
{
	public enum NNJBNKIHJJB
	{
		Locked = 0,
		InProgress = 2,
		Completed = 3
	}

	public uint MBPEKCKBCAC;

	[CompilerGenerated]
	private NNJBNKIHJJB KLDFCFEDLBC__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, KGMCKCGNLHH> NLDIBCOGENH__BackingField = new Dictionary<uint, KGMCKCGNLHH>();

	[CompilerGenerated]
	private FCHBBIOKNLE FFHHMNMPDMA__BackingField;

	[CompilerGenerated]
	private DPMDPKJJOIC HICDIMGENKF__BackingField;

	[CompilerGenerated]
	private bool HJPOFMJMMME__BackingField;

	[CompilerGenerated]
	private uint PEDFKLGKANA__BackingField;

	[CompilerGenerated]
	private uint IAHGBKEADPL__BackingField;

	[CompilerGenerated]
	private uint KCJKAALEAFC__BackingField;

	[CompilerGenerated]
	private uint GCCHFPJLLIB__BackingField;

	[CompilerGenerated]
	private uint PIACFMJBPNO__BackingField;

	public bool CHGDJPAHHGH
	{
		get
		{
			if (INGKKACELNO == 0)
			{
				return PPOPEMICMGO == 0;
			}
			return false;
		}
	}

	public bool DGFAMHGNNIL => MBPEKCKBCAC == 0;

	public NNJBNKIHJJB HKDJKMBBANP
	{
		[CompilerGenerated]
		get
		{
			return KLDFCFEDLBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLDFCFEDLBC__BackingField = value;
		}
	}

	public Dictionary<uint, KGMCKCGNLHH> NCMEIHFIDKA
	{
		[CompilerGenerated]
		get
		{
			return NLDIBCOGENH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLDIBCOGENH__BackingField = value;
		}
	}

	public FCHBBIOKNLE LFCEIDHJLBJ
	{
		[CompilerGenerated]
		get
		{
			return FFHHMNMPDMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFHHMNMPDMA__BackingField = value;
		}
	}

	public DPMDPKJJOIC AMKMKEOMPMN
	{
		[CompilerGenerated]
		get
		{
			return HICDIMGENKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HICDIMGENKF__BackingField = value;
		}
	}

	public bool CPJGDLIENFE
	{
		[CompilerGenerated]
		get
		{
			return HJPOFMJMMME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJPOFMJMMME__BackingField = value;
		}
	}

	public uint HLONONMPEDJ
	{
		[CompilerGenerated]
		get
		{
			return PEDFKLGKANA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDFKLGKANA__BackingField = value;
		}
	}

	public uint BBANDAPNOLB
	{
		[CompilerGenerated]
		get
		{
			return IAHGBKEADPL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IAHGBKEADPL__BackingField = value;
		}
	}

	public uint INGKKACELNO
	{
		[CompilerGenerated]
		get
		{
			return KCJKAALEAFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCJKAALEAFC__BackingField = value;
		}
	}

	public uint PPOPEMICMGO
	{
		[CompilerGenerated]
		get
		{
			return GCCHFPJLLIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCCHFPJLLIB__BackingField = value;
		}
	}

	public uint EKOGLCCPAPK
	{
		[CompilerGenerated]
		get
		{
			return PIACFMJBPNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIACFMJBPNO__BackingField = value;
		}
	}

	public long GLLPFMAIMAG
	{
		get
		{
			if (CPJGDLIENFE)
			{
				MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(EKOGLCCPAPK);
				if (dataById != null)
				{
					return Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(dataById.AMDJDDPDGED).INGKKACELNO + AMKMKEOMPMN.AONOBFFFPFK;
				}
				return 0L;
			}
			INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.PKCBINGLDLA.get_Item(EKOGLCCPAPK);
			if (iNFPEFNEJMB != null)
			{
				return iNFPEFNEJMB.GLLPFMAIMAG + LFCEIDHJLBJ.PJGLDKEOBNI;
			}
			return 0L;
		}
	}

	public long KGLHHLFFGJJ
	{
		get
		{
			if (CPJGDLIENFE)
			{
				MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(EKOGLCCPAPK);
				if (dataById != null)
				{
					return Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(dataById.AMDJDDPDGED).ONICPOLHFEP;
				}
				return 0L;
			}
			return Singleton<ELCLECKEIGP>.Instance.PKCBINGLDLA.get_Item(EKOGLCCPAPK)?.OILMIAFPGAC ?? 0;
		}
	}

	private void LONHLJPACFB(string LGCDHDLHDMD, string PODNNEJLNDA, NNJBNKIHJJB BMIPMKCIHPM)
	{
		LoggerHelper.Info("[LobbyPartyMission] [Section] " + LGCDHDLHDMD + " " + $"SectionId: {HLONONMPEDJ} {PODNNEJLNDA} " + "OldStatus: " + HKDJKMBBANP.ToString() + ", NewStatus: " + BMIPMKCIHPM.ToString() + ".");
	}

	public bool EJEFHADAPBL()
	{
		bool flag = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= GLLPFMAIMAG;
		if (flag)
		{
			LONHLJPACFB("CheckSectionTimeOpen", "Success", HKDJKMBBANP);
			return flag;
		}
		LONHLJPACFB("CheckSectionTimeOpen", "Failed", HKDJKMBBANP);
		return flag;
	}

	public void NGNHMPOIACE(KGMCKCGNLHH NMHIDLMLBHE)
	{
		NCMEIHFIDKA.set_Item(NMHIDLMLBHE.OMLLHNECHED, NMHIDLMLBHE);
	}

	private void JAFAOGLHCED()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object ACCGGGPIHAM) =>
		{
			LoggerHelper.Info($"[LobbyPartyMission] [Section] ShowSectionCompletedDialog SectionId: {HLONONMPEDJ}");
			if (CPJGDLIENFE)
			{
				IHLEPMICPFF.JMEANHLPFOL lCHDHKPOFMB = new IHLEPMICPFF.JMEANHLPFOL
				{
					JDOAEINPJFL = Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF,
					JBMMCODIEGF = Singleton<BNCAOIBMLMO>.Instance.LOONMFJGDJG
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoWishTipsDialog, lCHDHKPOFMB);
			}
			else
			{
				LODPNJFOIBN gLNJNOOOMHP = LobbyHelper.EPJPHOGFLPE(Singleton<ELCLECKEIGP>.Instance.PKCBINGLDLA.get_Item(EKOGLCCPAPK).NAHEPDAHGII);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(gLNJNOOOMHP, this);
			}
		});
	}

	public void BECIBPDDHNL()
	{
		if (HKDJKMBBANP == NNJBNKIHJJB.InProgress)
		{
			LONHLJPACFB("CompletedSection", "Success", NNJBNKIHJJB.Completed);
			HKDJKMBBANP = NNJBNKIHJJB.Completed;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartySectionFinish, null, HLONONMPEDJ);
			JAFAOGLHCED();
			GLDIPKBNMMK();
		}
		else
		{
			LONHLJPACFB("CompletedSection", "Failed", HKDJKMBBANP);
		}
	}

	private void GLDIPKBNMMK()
	{
		LoggerHelper.Info($"[LobbyPartyMission] [Section] SendSectionReward SectionId: {HLONONMPEDJ}");
	}

	public AOCNCHBALPK(uint OFJABDAKEHP, uint CJJKMPMJOGB)
	{
		EKOGLCCPAPK = CJJKMPMJOGB;
		HLONONMPEDJ = OFJABDAKEHP;
		LFCEIDHJLBJ = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(OFJABDAKEHP);
		BBANDAPNOLB = LFCEIDHJLBJ.BBANDAPNOLB;
		INGKKACELNO = LFCEIDHJLBJ.INGKKACELNO;
		PPOPEMICMGO = LFCEIDHJLBJ.CBNBLLBHFNP;
		HKDJKMBBANP = ((PPOPEMICMGO == 0 && EJEFHADAPBL()) ? NNJBNKIHJJB.InProgress : NNJBNKIHJJB.Locked);
	}

	[CompilerGenerated]
	private void EIPAPHPOFHI(object ACCGGGPIHAM)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [Section] ShowSectionStartDialog SectionId: {HLONONMPEDJ}");
		if (!CPJGDLIENFE)
		{
			LODPNJFOIBN gLNJNOOOMHP = LobbyHelper.JKLJIPDJINM(Singleton<ELCLECKEIGP>.Instance.PKCBINGLDLA.get_Item(EKOGLCCPAPK).NAHEPDAHGII);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(gLNJNOOOMHP, this);
		}
	}

	public bool NIDOEACANED(List<uint> BPCOHEFJGAD)
	{
		if (CHGDJPAHHGH)
		{
			LONHLJPACFB("CheckAllPreSectionCompleted", "Success IsFirstSection", HKDJKMBBANP);
			return true;
		}
		bool flag = BPCOHEFJGAD.Contains(PPOPEMICMGO);
		if (flag)
		{
			LONHLJPACFB("CheckAllPreSectionCompleted", "Success", HKDJKMBBANP);
			return flag;
		}
		LONHLJPACFB("CheckAllPreSectionCompleted", "Failed", HKDJKMBBANP);
		return flag;
	}

	public void LLCOFDPGIFE(NNJBNKIHJJB ILNNHDBMNMF, HJBICEPFOKJ AOAHMHEPNLI)
	{
		HKDJKMBBANP = ILNNHDBMNMF;
		foreach (KeyValuePair<uint, NDOLFDMGNHD> item in AOAHMHEPNLI.CONMKNPOAPA)
		{
			if (NCMEIHFIDKA.ContainsKey(item.Key))
			{
				NCMEIHFIDKA.get_Item(item.Key).JOKCNLLPJHK(KGMCKCGNLHH.LJHICHKABBF.Completed, item.Value);
			}
		}
		foreach (NDOLFDMGNHD item2 in AOAHMHEPNLI.HADINCFPJCC)
		{
			if (NCMEIHFIDKA.ContainsKey(item2.BJHIGAPDGBP))
			{
				NCMEIHFIDKA.get_Item(item2.BJHIGAPDGBP).JOKCNLLPJHK(KGMCKCGNLHH.LJHICHKABBF.InProgress, item2);
			}
		}
	}

	[CompilerGenerated]
	private void FEHCEGHJJON(object ACCGGGPIHAM)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [Section] ShowSectionCompletedDialog SectionId: {HLONONMPEDJ}");
		if (CPJGDLIENFE)
		{
			IHLEPMICPFF.JMEANHLPFOL lCHDHKPOFMB = new IHLEPMICPFF.JMEANHLPFOL
			{
				JDOAEINPJFL = Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF,
				JBMMCODIEGF = Singleton<BNCAOIBMLMO>.Instance.LOONMFJGDJG
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoWishTipsDialog, lCHDHKPOFMB);
		}
		else
		{
			LODPNJFOIBN gLNJNOOOMHP = LobbyHelper.EPJPHOGFLPE(Singleton<ELCLECKEIGP>.Instance.PKCBINGLDLA.get_Item(EKOGLCCPAPK).NAHEPDAHGII);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(gLNJNOOOMHP, this);
		}
	}

	private void EKPILONAKCC()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object ACCGGGPIHAM) =>
		{
			LoggerHelper.Info($"[LobbyPartyMission] [Section] ShowSectionStartDialog SectionId: {HLONONMPEDJ}");
			if (!CPJGDLIENFE)
			{
				LODPNJFOIBN gLNJNOOOMHP = LobbyHelper.JKLJIPDJINM(Singleton<ELCLECKEIGP>.Instance.PKCBINGLDLA.get_Item(EKOGLCCPAPK).NAHEPDAHGII);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(gLNJNOOOMHP, this);
			}
		});
	}

	public bool ALDEGNPEDKB()
	{
		bool flag = NCMEIHFIDKA.Values.All((KGMCKCGNLHH preNode) => preNode.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.Completed);
		if (flag)
		{
			LONHLJPACFB("CheckAllNodeCompleted", "Success", HKDJKMBBANP);
			return flag;
		}
		LONHLJPACFB("CheckAllNodeCompleted", "Failed", HKDJKMBBANP);
		return flag;
	}

	public AOCNCHBALPK(uint JBMMCODIEGF, uint HLOPDBPOJAI, bool CCFPDJBKFBM)
	{
		EKOGLCCPAPK = HLOPDBPOJAI;
		HLONONMPEDJ = JBMMCODIEGF;
		CPJGDLIENFE = CCFPDJBKFBM;
		AMKMKEOMPMN = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(JBMMCODIEGF);
		BBANDAPNOLB = AMKMKEOMPMN.BPNFFFEEKIF;
		INGKKACELNO = AMKMKEOMPMN.AONOBFFFPFK;
		PPOPEMICMGO = AMKMKEOMPMN.FHGHOBHELNK;
		HKDJKMBBANP = ((PPOPEMICMGO == 0 && EJEFHADAPBL()) ? NNJBNKIHJJB.InProgress : NNJBNKIHJJB.Locked);
	}

	public KGMCKCGNLHH HBHPEJABANN(uint LCOENBNFJBE)
	{
		if (NCMEIHFIDKA.ContainsKey(LCOENBNFJBE))
		{
			return NCMEIHFIDKA.get_Item(LCOENBNFJBE);
		}
		return null;
	}

	public void LLCOFDPGIFE(NNJBNKIHJJB ILNNHDBMNMF, List<uint> JJHLDJAOBEJ)
	{
		HKDJKMBBANP = ILNNHDBMNMF;
		foreach (uint item in JJHLDJAOBEJ)
		{
			if (NCMEIHFIDKA.ContainsKey(item))
			{
				NCMEIHFIDKA.get_Item(item).JOKCNLLPJHK(KGMCKCGNLHH.LJHICHKABBF.Completed);
			}
		}
	}

	public void LFFPMHHJEAF()
	{
		if (HKDJKMBBANP == NNJBNKIHJJB.Locked)
		{
			LONHLJPACFB("StartSection", "Success", NNJBNKIHJJB.InProgress);
			HKDJKMBBANP = NNJBNKIHJJB.InProgress;
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartySectionStart, null, HLONONMPEDJ);
			EKPILONAKCC();
		}
		else
		{
			LONHLJPACFB("StartSection", "Failed", HKDJKMBBANP);
		}
	}
}
