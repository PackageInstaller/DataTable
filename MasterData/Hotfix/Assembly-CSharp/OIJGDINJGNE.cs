using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DarkSpace;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIJGDINJGNE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LBMNKGFMMNC
	{
		public DHIAMOMOGMN DILMBFJOKNL;

		public LBMNKGFMMNC(DHIAMOMOGMN CCOLLJIDBJB)
		{
			DILMBFJOKNL = CCOLLJIDBJB;
		}
	}

	[CompilerGenerated]
	private sealed class FAOALIFCDOP
	{
		public float startFillAmount;

		public float endFillAmount;

		public OIJGDINJGNE _003C_003E4__this;

		public FAOALIFCDOP()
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

		internal void CPDNIIIOPCF(object obj)
		{
			FLDPHCBCHLC.DPBDBGFCOCJ(_003C_003E4__this.AGOKBDPADPF, startFillAmount, endFillAmount, 0.6f);
		}
	}

	[CompilerGenerated]
	private sealed class NHHGAEPJBCJ
	{
		public float startFillAmount;

		public float endFillAmount;

		public OIJGDINJGNE _003C_003E4__this;

		internal void HAEEGLELJOP(object obj)
		{
			FLDPHCBCHLC.DPBDBGFCOCJ(_003C_003E4__this.AGOKBDPADPF, startFillAmount, endFillAmount, 0.6f);
		}

		public NHHGAEPJBCJ()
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
	private sealed class PPDMCDAIADF
	{
		public PGCEMCDNEJI targetRewardData;

		public PPDMCDAIADF()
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

		internal void COOGDPONJKN()
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(targetRewardData.HFECNFHCGGM), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	[CompilerGenerated]
	private sealed class EDNIFFOKHBM
	{
		public FKLGDKPLALF chip;

		internal void FGEJJFHGPLM()
		{
			NLMJDPDDGON.DKHPDKOECKH(chip);
		}

		public EDNIFFOKHBM()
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

	private const float PKCIBOMEANH = 1.5f;

	private AJKNCHEJGEA NBDDONJMAGG;

	private DHIAMOMOGMN GELLLFFPKKM;

	private Sequence BHLDFIGIMBM;

	private readonly List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEHGEJNKGHF;

	private Text ALECGJNLLNK;

	private Text BMMKDFJOHKN;

	private Text BGLDFPCFPHD;

	private Text GLCGMDOKHBL;

	private Text KDPGLLEHFCF;

	private Text OENDECLFFCL;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ABDALNLHEPI;

	private RectTransform MJLOAODDHIJ;

	private RectTransform MOGLMFEJPPB;

	private RectTransform KBCNFEJEDPL;

	private RectTransform HMIENALOHDI;

	private Image AGOKBDPADPF;

	private Image BNLEHOCDDHL;

	private Text EHIPDFBGNKP;

	private void EFMGEPKPACL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (DarkGameRoot.Ins == null)
			{
				OBBAHOMKLNP();
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEHGEJNKGHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SubTitle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BMMKDFJOHKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAdd");
		BGLDFPCFPHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumEgg");
		GLCGMDOKHBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumGold");
		KDPGLLEHFCF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumPurple");
		OENDECLFFCL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBlue");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		MJLOAODDHIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardEgg");
		MOGLMFEJPPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardGold");
		KBCNFEJEDPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardPurple");
		HMIENALOHDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardBlue");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		BNLEHOCDDHL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressAdd");
		EHIPDFBGNKP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MainTitle");
	}

	[CompilerGenerated]
	private void LOJOONAKBLA(GameObject PJIBLJBPEAO)
	{
		if (DarkGameRoot.Ins == null)
		{
			OBBAHOMKLNP();
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}
	}

	private void MCONOOJFFKB()
	{
		if (NBDDONJMAGG != null)
		{
			NBDDONJMAGG.OFCHJEBIIKP();
			NBDDONJMAGG = null;
		}
		NBDDONJMAGG = JMNKAHAFJKC(1.5f, (object BPNAMLNEDMJ) =>
		{
			EFMGEPKPACL();
		});
	}

	private int HAKMCENIAJE(PGCEMCDNEJI KEICOCCKMNG, PGCEMCDNEJI HEGECDAFIBO)
	{
		int num = PNMAGHPIBFF(KEICOCCKMNG);
		int num2 = PNMAGHPIBFF(HEGECDAFIBO);
		int value = PNMAGHPIBFF(KEICOCCKMNG);
		int num3 = PNMAGHPIBFF(HEGECDAFIBO);
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		return num3.CompareTo(value);
	}

	private void OPHDMAMLECJ()
	{
		EHIPDFBGNKP.text = ((GELLLFFPKKM.BFNMHCFDELN == CMJAILHEAFH.DarkZoneFinishWin) ? HOMJKCMHFCE.OEFJKLGKDEC(540053) : HOMJKCMHFCE.OEFJKLGKDEC(540054));
		KILFIHGDDBN dataById = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(GELLLFFPKKM.BJJDGJBHGNC);
		if (dataById != null)
		{
			AEHGEJNKGHF.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MIDICNNMIPO(Dictionary<NDEFOAFPFPE, int> AEAHECODDMK, RectTransform NBDCJEFOPML, Text GNEKILMCAMG, NDEFOAFPFPE PAPJDGEPNMB)
	{
		if (AEAHECODDMK != null && AEAHECODDMK.ContainsKey(PAPJDGEPNMB) && AEAHECODDMK.get_Item(PAPJDGEPNMB) != 0)
		{
			NBDCJEFOPML.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNEKILMCAMG.text = AEAHECODDMK.get_Item(PAPJDGEPNMB).ToString();
		}
		else
		{
			NBDCJEFOPML.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private int PNMAGHPIBFF(PGCEMCDNEJI CNHPEMECIPD)
	{
		_ = 4;
		/*Error near IL_0001: Not a type handle*/;
	}

	private void MBKJMCHIMMD(PGCEMCDNEJI CNHPEMECIPD, MJHJCPICCOD HMAGLJGIBPF)
	{
		PPDMCDAIADF CS_0024_003C_003E8__locals26 = new PPDMCDAIADF();
		CS_0024_003C_003E8__locals26.targetRewardData = CNHPEMECIPD;
		NIBDDEKOMCL dataById = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM, ignoreEmpty: true);
		EHNIBHBBONK dataById2 = LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM, ignoreEmpty: true);
		if (dataById != null)
		{
			MJHJCPICCOD.KGBALLOEHNG nLAAMLBEDBF = MJHJCPICCOD.LAMMHPFMGNJ(dataById, CS_0024_003C_003E8__locals26.targetRewardData.MBDABOECGJH);
			HMAGLJGIBPF.BFDNIMKCBJB(nLAAMLBEDBF, null);
			return;
		}
		PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(CS_0024_003C_003E8__locals26.targetRewardData.DADPFNOEOJC);
		if (pACDLCIAFCK != null && pACDLCIAFCK.CCHKHABFNNM == CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM)
		{
			PACDLCIAFCK mMPKPAEKMHG = new PACDLCIAFCK((uint)HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM).FJOHFBDLKDH[0]);
			HMAGLJGIBPF.EDBLIIGIEDE(mMPKPAEKMHG, FEGCIFHONOH: false);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(HMAGLJGIBPF.IBLKJPFNKJE.gameObject, HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM), (int)CS_0024_003C_003E8__locals26.targetRewardData.MBDABOECGJH, FHLACNJDNDM: false, NIIFDJDJMNP: false, CS_0024_003C_003E8__locals26.targetRewardData.DADPFNOEOJC);
		}
		else if (dataById2 != null)
		{
			EDNIFFOKHBM CS_0024_003C_003E8__locals25 = new EDNIFFOKHBM();
			CS_0024_003C_003E8__locals25.chip = Singleton<LIKELBFEHGG>.Instance.NNCKKPJHFAB(CS_0024_003C_003E8__locals26.targetRewardData.DADPFNOEOJC);
			if (CS_0024_003C_003E8__locals25.chip != null)
			{
				HMAGLJGIBPF.ANNIBBKJHLA(CS_0024_003C_003E8__locals25.chip.EJNJEKKMDMC, CS_0024_003C_003E8__locals25.chip.EEIHHPDOLBF, CS_0024_003C_003E8__locals25.chip.NLCEOGLCJCH, 0u, CS_0024_003C_003E8__locals25.chip.CJDBGAAANPA, () =>
				{
					NLMJDPDDGON.DKHPDKOECKH(CS_0024_003C_003E8__locals25.chip);
				});
				HMAGLJGIBPF.OLFBJKKJLAN(KGLHBNLBMMA: false);
			}
			else
			{
				HMAGLJGIBPF.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM), (int)CS_0024_003C_003E8__locals26.targetRewardData.MDDFBDBEDLO, (long)CS_0024_003C_003E8__locals26.targetRewardData.DADPFNOEOJC, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
				{
					NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
				}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}
		else
		{
			HMAGLJGIBPF.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals26.targetRewardData.HFECNFHCGGM), (int)CS_0024_003C_003E8__locals26.targetRewardData.MBDABOECGJH, (long)CS_0024_003C_003E8__locals26.targetRewardData.DADPFNOEOJC, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IIOGOAAHIJH>()?.DAAAHOFFMEL(KGLHBNLBMMA: false);
		if (DarkGameRoot.Ins != null)
		{
			DarkGameRoot.Ins.EffectRoot.SetActive(value: false);
		}
	}

	private void OFCKHDDFPLI()
	{
		ALECGJNLLNK.text = EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE + "/" + EDHAMJHELMD.IMEHFOJFKKB.AFGLKMAIGNB;
		BMMKDFJOHKN.gameObject.JMHGAPHAOEO(GELLLFFPKKM.FMGBEOFMIDM > 0);
		BMMKDFJOHKN.text = "+" + GELLLFFPKKM.FMGBEOFMIDM;
		if (DMAIBPDOCDD.CNEGNMJOJDI == null)
		{
			FAOALIFCDOP CS_0024_003C_003E8__locals14 = new FAOALIFCDOP();
			CS_0024_003C_003E8__locals14._003C_003E4__this = this;
			CS_0024_003C_003E8__locals14.startFillAmount = ((float)EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE - (float)GELLLFFPKKM.FMGBEOFMIDM) / (float)EDHAMJHELMD.IMEHFOJFKKB.AFGLKMAIGNB;
			CS_0024_003C_003E8__locals14.endFillAmount = (float)EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE / (float)EDHAMJHELMD.IMEHFOJFKKB.AFGLKMAIGNB;
			AGOKBDPADPF.fillAmount = CS_0024_003C_003E8__locals14.startFillAmount;
			BNLEHOCDDHL.fillAmount = CS_0024_003C_003E8__locals14.endFillAmount;
			if (GELLLFFPKKM.FMGBEOFMIDM != 0)
			{
				JMNKAHAFJKC(1.5f, (object obj) =>
				{
					FLDPHCBCHLC.DPBDBGFCOCJ(CS_0024_003C_003E8__locals14._003C_003E4__this.AGOKBDPADPF, CS_0024_003C_003E8__locals14.startFillAmount, CS_0024_003C_003E8__locals14.endFillAmount, 0.6f);
				});
			}
			return;
		}
		NHHGAEPJBCJ CS_0024_003C_003E8__locals17 = new NHHGAEPJBCJ();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.startFillAmount = (float)EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE / (float)EDHAMJHELMD.IMEHFOJFKKB.AFGLKMAIGNB;
		CS_0024_003C_003E8__locals17.endFillAmount = (float)(EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE + GELLLFFPKKM.FMGBEOFMIDM) / (float)EDHAMJHELMD.IMEHFOJFKKB.AFGLKMAIGNB;
		AGOKBDPADPF.fillAmount = CS_0024_003C_003E8__locals17.startFillAmount;
		BNLEHOCDDHL.fillAmount = CS_0024_003C_003E8__locals17.endFillAmount;
		if (GELLLFFPKKM.FMGBEOFMIDM != 0)
		{
			JMNKAHAFJKC(1.5f, (object obj) =>
			{
				FLDPHCBCHLC.DPBDBGFCOCJ(CS_0024_003C_003E8__locals17._003C_003E4__this.AGOKBDPADPF, CS_0024_003C_003E8__locals17.startFillAmount, CS_0024_003C_003E8__locals17.endFillAmount, 0.6f);
			});
		}
	}

	private void AFDMBDHAJEP()
	{
		List<PGCEMCDNEJI> list = new List<PGCEMCDNEJI>();
		foreach (PGCEMCDNEJI item in GELLLFFPKKM.OJAKCAPLHAF)
		{
			list.Add(item);
		}
		list.Sort(HAKMCENIAJE);
		List<PGCEMCDNEJI> list2 = new List<PGCEMCDNEJI>();
		foreach (PGCEMCDNEJI item2 in GELLLFFPKKM.LAPPJAEGAHA)
		{
			list2.Add(item2);
		}
		list2.Sort(HAKMCENIAJE);
		int num = list.Count + list2.Count;
		HFGHFMJGDEH.gameObject.BOCNBCKMHOI(num != 0);
		ABDALNLHEPI.gameObject.BOCNBCKMHOI(num == 0);
		List<PGCEMCDNEJI> list3 = list.Concat(list2).ToList();
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num2 = 0;
		foreach (PGCEMCDNEJI item3 in list3)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num2 + 1) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num2 + 1));
			MJHJCPICCOD mJHJCPICCOD = null;
			if (num2 >= CANOAFMBLPC.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(transform2);
				CANOAFMBLPC.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = CANOAFMBLPC.get_Item(num2);
			}
			MBKJMCHIMMD(item3, mJHJCPICCOD);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num2++;
		}
	}

	private void OONCLJECGCF()
	{
		Dictionary<NDEFOAFPFPE, int> dictionary = ((DMAIBPDOCDD.CNEGNMJOJDI == null) ? EDHAMJHELMD.IMEHFOJFKKB.KAEAMHLIOCE() : DMAIBPDOCDD.CNEGNMJOJDI.BNLONOOIAMJ());
		if (dictionary != null)
		{
			MIDICNNMIPO(dictionary, MJLOAODDHIJ, BGLDFPCFPHD, NDEFOAFPFPE.Egg);
			MIDICNNMIPO(dictionary, MOGLMFEJPPB, GLCGMDOKHBL, NDEFOAFPFPE.Gold);
			MIDICNNMIPO(dictionary, KBCNFEJEDPL, KDPGLLEHFCF, NDEFOAFPFPE.Purple);
			MIDICNNMIPO(dictionary, HMIENALOHDI, OENDECLFFCL, NDEFOAFPFPE.Blue);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OPHDMAMLECJ();
		OFCKHDDFPLI();
		OONCLJECGCF();
		AFDMBDHAJEP();
		MCONOOJFFKB();
	}

	[CompilerGenerated]
	private void NAGGCLCDHLC(object BPNAMLNEDMJ)
	{
		EFMGEPKPACL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (NBDDONJMAGG != null)
		{
			NBDDONJMAGG.OFCHJEBIIKP();
			NBDDONJMAGG = null;
		}
		if (BHLDFIGIMBM != null)
		{
			BHLDFIGIMBM.Kill();
			BHLDFIGIMBM = null;
		}
		CANOAFMBLPC.Clear();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}

	public OIJGDINJGNE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		OIHOGBPKLCN = false;
		NIJBHLMPMMB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			LBMNKGFMMNC lBMNKGFMMNC = (LBMNKGFMMNC)MMCIMBBDCPD.CEGOMBCLFEM;
			if (lBMNKGFMMNC != null)
			{
				GELLLFFPKKM = lBMNKGFMMNC.DILMBFJOKNL;
			}
			else
			{
				Debug.LogError("param == null in UIDarkzoneExploreSpecialSettlementPanel.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIDarkzoneExploreSpecialSettlementPanel.OnInit()!");
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
