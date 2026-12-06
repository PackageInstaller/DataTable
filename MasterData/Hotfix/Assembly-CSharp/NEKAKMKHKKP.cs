using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NEKAKMKHKKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DOLEHFHJEMJ
	{
		public uint PKKBGPMCCOA;

		public uint OFJABDAKEHP;

		public DOLEHFHJEMJ(uint PKKBGPMCCOA, uint OFJABDAKEHP)
		{
			this.PKKBGPMCCOA = PKKBGPMCCOA;
			this.OFJABDAKEHP = OFJABDAKEHP;
		}
	}

	private uint PKKBGPMCCOA;

	private uint OFJABDAKEHP;

	private PGHHLLCJJJH DBFNPPNBMAB;

	private FCHBBIOKNLE FMLLEMBLDKL;

	private INFPEFNEJMB LOKACAMGGJJ;

	private AOCNCHBALPK OINMKHGNNJB;

	private bool PMFNFKEPFNC = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Button GDAFPBPJKPG;

	private GFButton EIKEJBEIJJP;

	private Button GFKJCDIECBK;

	private ScrollListChild FAALMOIFKAC;

	private TextFit FBCKOLKKOOH;

	private Image ONEFDABAODP;

	private Image IICDHPMFBCA;

	private Image FOBCCEGPHCE;

	private Animator HJEIEOLKEDN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform OHAAJGPFEKE;

	private Outline FHPFHBJIKFP;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EIKEJBEIJJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TopTitle");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FBCKOLKKOOH = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Description");
		ONEFDABAODP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Frame");
		IICDHPMFBCA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NameBg");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		HJEIEOLKEDN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TopTitle");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		OHAAJGPFEKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpKeyOptions");
		FHPFHBJIKFP = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutline_Name");
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GINGKKAFKPM(GameObject PJIBLJBPEAO)
	{
		PMFNFKEPFNC = !PMFNFKEPFNC;
		GPAEHICOMEC();
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		if (OINMKHGNNJB.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed)
		{
			Singleton<ELCLECKEIGP>.Instance.JKGKEAIPIJE(PKKBGPMCCOA, OFJABDAKEHP);
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(PKKBGPMCCOA);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GPAEHICOMEC()
	{
		HJEIEOLKEDN.SetBool("Selected", PMFNFKEPFNC);
		HFGHFMJGDEH.KJKHOEOBEPE(PMFNFKEPFNC);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(GFKJCDIECBK).onClick = FACEKGCKGEN;
		ButtonEventTriggerListener.GMBACJEEACH(EIKEJBEIJJP).onClick = GINGKKAFKPM;
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBFNPPNBMAB = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		FMLLEMBLDKL = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(OFJABDAKEHP);
		LOKACAMGGJJ = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(PKKBGPMCCOA);
		OINMKHGNNJB = LOKACAMGGJJ.JGEPCCONAPJ(OFJABDAKEHP);
		if (FMLLEMBLDKL != null)
		{
			GAPBBEOBNKF.text = JPKBLHJDOAI.MEKONCAOKFG(FMLLEMBLDKL.LBACEJLBDNO);
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(FMLLEMBLDKL.IAIJNOLCJLE);
			FBCKOLKKOOH.text = JPKBLHJDOAI.MEKONCAOKFG(FMLLEMBLDKL.BCMOKBGFIMO);
			foreach (KeyValuePair<uint, uint> item in FMLLEMBLDKL.JLDPALMGCBE.OrderBy((KeyValuePair<uint, uint> kv) => kv.Key).ToDictionary((KeyValuePair<uint, uint> kv) => kv.Key, (KeyValuePair<uint, uint> kv) => kv.Value))
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
				mJHJCPICCOD.FJMNGEOGJKF(OINMKHGNNJB.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed);
			}
		}
		if (DBFNPPNBMAB != null)
		{
			BJELBPNBMGF.LBBOEIIJKMO(GAPBBEOBNKF, DBFNPPNBMAB.MJAIBEPKPJB);
			BJELBPNBMGF.LBBOEIIJKMO(DCLHIBHKHKB, DBFNPPNBMAB.FPLOIOMFLBJ);
			BJELBPNBMGF.LBBOEIIJKMO(FHPFHBJIKFP, DBFNPPNBMAB.KHKKMFEKMCP);
		}
		FOBCCEGPHCE.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Lobby/Party/" + OINMKHGNNJB.LFCEIDHJLBJ.KLJOPNGEKIC);
		Text text = GFKJCDIECBK.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name");
		if (OINMKHGNNJB.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed)
		{
			GFKJCDIECBK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(802012);
		}
		else if (!OINMKHGNNJB.EJEFHADAPBL())
		{
			GFKJCDIECBK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			AOCNCHBALPK aOCNCHBALPK = LOKACAMGGJJ.JGEPCCONAPJ(OINMKHGNNJB.PPOPEMICMGO);
			if (aOCNCHBALPK == null || aOCNCHBALPK.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed)
			{
				GFKJCDIECBK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(802011);
			}
			else
			{
				GFKJCDIECBK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		bool jLDANEKNAAH = false;
		if (DBFNPPNBMAB != null)
		{
			foreach (uint item2 in LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(OFJABDAKEHP).OMLLHNECHED)
			{
				IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(item2);
				if (dataById.MEOBLINMHAE == 1 || dataById.MEOBLINMHAE == 2 || dataById.MEOBLINMHAE == 3)
				{
					string[] array = dataById.GKDNIPBPBFM.Split(':');
					if (array.Length != 0 && uint.TryParse(array[0], out var result) && DBFNPPNBMAB.MHPJKALLJHA.Contains(result))
					{
						jLDANEKNAAH = true;
						break;
					}
				}
			}
		}
		OHAAJGPFEKE.KJKHOEOBEPE(jLDANEKNAAH);
		if (DBFNPPNBMAB != null)
		{
			ONEFDABAODP.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_ItemBgL");
			IICDHPMFBCA.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_TagL");
		}
		GPAEHICOMEC();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public NEKAKMKHKKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is DOLEHFHJEMJ dOLEHFHJEMJ)
		{
			PKKBGPMCCOA = dOLEHFHJEMJ.PKKBGPMCCOA;
			OFJABDAKEHP = dOLEHFHJEMJ.OFJABDAKEHP;
		}
	}
}
