using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJLOEEOKPLN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<AODFIJKINIM> PNDIEEHJKCG = new List<AODFIJKINIM>();

	private AAAPLMCDAAL POHAGMMCJLP;

	private AODFIJKINIM EMOMFHLLNCC;

	private DEBDEJBLFDG LLIGAPIIAPM;

	private int NMJGIKODDBJ;

	private bool ODCHKALNANL;

	private IdToIndexMapper CEBAFKMKGNO;

	private List<DDBDMKCGECO> GIDNCJBLDNI = new List<DDBDMKCGECO>();

	private LMAIIFAKIDH.CAIGMFBNPEB LKEPOLCMELE;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GDAFPBPJKPG;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text ALECGJNLLNK;

	private Image DEAACEKKILK;

	private Text DCLHIBHKHKB;

	private RectTransform FPAAHPEGGEP;

	private Text MOEDAPCIJMG;

	private RectTransform NLBHANFIGKJ;

	private Text JLANDIPLNBF;

	private Image APHHEIOHOAA;

	private Text IANABMABCJD;

	private Button GHDMDAPFCCB;

	private RectTransform AMFCLGDPDGI;

	private Image IHOKAIMKAEC;

	private Text IENCGFDJODJ;

	private RectTransform ODDAPEMABAE;

	private Text OEHLALKJKGD;

	private GFButton BMJIEFINFDM;

	private ScrollListChild KLMDGFJHELA;

	private RectTransform KLINPGCDKGO;

	private Image IIFOGNJODMD;

	private Button MDOKDHOMPNJ;

	private GFButton NLBKCMICHPB;

	private Button CFDJBAALJBG;

	private RectTransform GFCKDDFIPGE;

	private void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		int num = 0;
		Transform transform = KLMDGFJHELA.transform;
		foreach (LMAIIFAKIDH.CAIGMFBNPEB value in Enum.GetValues(typeof(LMAIIFAKIDH.CAIGMFBNPEB)))
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? KLMDGFJHELA.GHHMGPGKEBD() : transform.GetChild(num));
			DDBDMKCGECO dDBDMKCGECO = null;
			if (num < GIDNCJBLDNI.Count)
			{
				dDBDMKCGECO = GIDNCJBLDNI.get_Item(num);
			}
			else
			{
				dDBDMKCGECO = new DDBDMKCGECO(transform2);
				GIDNCJBLDNI.Add(dDBDMKCGECO);
			}
			dDBDMKCGECO.PKBKGFGNFBL(new DDBDMKCGECO.FGMOBPBKGEF(num, value));
			dDBDMKCGECO.JPDDHOHOPGN(MIEADLCCNCL);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			dDBDMKCGECO.NKKEJDKGIKJ(LKEPOLCMELE == value);
			num++;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnGetNewCat, FEOKGDDIPBL);
		if (LLIGAPIIAPM != null)
		{
			LLIGAPIIAPM.GCOIBHGFMOC();
			LLIGAPIIAPM = null;
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		AAAPLMCDAAL aAAPLMCDAAL = OIAPNLFMIFI.DMLAAAJAFLL as AAAPLMCDAAL;
		aAAPLMCDAAL.PKBKGFGNFBL(new AAAPLMCDAAL.ICOONMLEEPF(JFDBEBMJNEE, PNDIEEHJKCG.get_Item(JFDBEBMJNEE)), GCLLLFMNACG: true);
		aAAPLMCDAAL.PPKIBAHKPPD();
		aAAPLMCDAAL.NAKFNBKDFAF(POLEOMBEIDG);
		aAAPLMCDAAL.NKKEJDKGIKJ(JGOFOKFGDKI: false);
		CEBAFKMKGNO.FKFAJOLPNKL(PNDIEEHJKCG.get_Item(JFDBEBMJNEE).ODOOGKNMLHD, JFDBEBMJNEE, aAAPLMCDAAL.IIOABMACGMK.gameObject);
		if (NMJGIKODDBJ == JFDBEBMJNEE)
		{
			POLEOMBEIDG(aAAPLMCDAAL, new AAAPLMCDAAL.ICOONMLEEPF(JFDBEBMJNEE, PNDIEEHJKCG.get_Item(JFDBEBMJNEE)));
		}
	}

	private void BKHADIHEJKF()
	{
		uint num = 0u;
		foreach (AODFIJKINIM item in PNDIEEHJKCG)
		{
			if (item.PCPFALMGEFF)
			{
				num++;
			}
		}
		ALECGJNLLNK.text = $"{num}/{PNDIEEHJKCG.Count}";
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		AEONFEPKJEI();
		FOOICOPJICC();
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void JFACFJDGGGB(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void JAHPONKIFJI(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafe2CatGetDialog, EMOMFHLLNCC);
		}
	}

	[CompilerGenerated]
	private void LEIDCHDOAPK(GameObject PJIBLJBPEAO)
	{
		KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
		CFDJBAALJBG.KJKHOEOBEPE(KLINPGCDKGO.gameObject.activeSelf);
		if (KLINPGCDKGO.gameObject.activeSelf)
		{
			AIKOOBOIANL();
		}
	}

	private void FEOKGDDIPBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num != 0)
		{
			if (EMOMFHLLNCC != null && EMOMFHLLNCC.ODOOGKNMLHD == num)
			{
				AAGHHFDCDDL();
				CMKMNMPAKDE.GDHKJHHKLAN(NMJGIKODDBJ);
			}
			BKHADIHEJKF();
		}
	}

	private void BLNADMDHGNK()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = PNDIEEHJKCG.Count;
		CMKMNMPAKDE.ABIEAFHLELM = 1f;
		CMKMNMPAKDE.OOBMAFNFHCM();
		BKHADIHEJKF();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MIEADLCCNCL(DDBDMKCGECO.FGMOBPBKGEF BLBAOLKJKLI)
	{
		int gMOECIFONLL = BLBAOLKJKLI.GMOECIFONLL;
		for (int i = 0; i < GIDNCJBLDNI.Count; i++)
		{
			if (i == gMOECIFONLL)
			{
				GIDNCJBLDNI.get_Item(i).NKKEJDKGIKJ(JGOFOKFGDKI: true);
			}
			else
			{
				GIDNCJBLDNI.get_Item(i).NKKEJDKGIKJ(JGOFOKFGDKI: false);
			}
		}
		LKEPOLCMELE = BLBAOLKJKLI.IGMMJGIAPCA;
		OEHLALKJKGD.text = JIJPKODOOEP.ENLOBLFMNKM(LKEPOLCMELE);
		KLINPGCDKGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		CFDJBAALJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
		PNDIEEHJKCG.Clear();
		foreach (AODFIJKINIM item in Singleton<LMAIIFAKIDH>.Instance.BCLLNAIKEJM(Singleton<LMAIIFAKIDH>.Instance.HOFLHLKELLE))
		{
			if (item.LBMALCOBPLO <= Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB)
			{
				if (LKEPOLCMELE == LMAIIFAKIDH.CAIGMFBNPEB.None)
				{
					PNDIEEHJKCG.Add(item);
				}
				else if (item.NCDOFJMKNEO.LPJIPKBBGEL == (uint)LKEPOLCMELE)
				{
					PNDIEEHJKCG.Add(item);
				}
			}
		}
		BLNADMDHGNK();
	}

	public EJLOEEOKPLN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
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

	private void AEONFEPKJEI()
	{
		PNDIEEHJKCG.Clear();
		foreach (AODFIJKINIM item in Singleton<LMAIIFAKIDH>.Instance.HOFLHLKELLE)
		{
			if (item.LBMALCOBPLO <= Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB)
			{
				PNDIEEHJKCG.Add(item);
			}
		}
		PNDIEEHJKCG = Singleton<LMAIIFAKIDH>.Instance.BCLLNAIKEJM(PNDIEEHJKCG);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor ");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FPAAHPEGGEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkill");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		NLBHANFIGKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cat");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		APHHEIOHOAA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BuyIcon");
		IANABMABCJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyNum");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		AMFCLGDPDGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPurchased");
		IHOKAIMKAEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostIcon");
		IENCGFDJODJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Currency");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		OEHLALKJKGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DropdownName");
		BMJIEFINFDM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dropdown");
		KLMDGFJHELA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SortContent");
		KLINPGCDKGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreenList");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		NLBKCMICHPB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Curreny");
		CFDJBAALJBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseMask");
		GFCKDDFIPGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Blocker");
	}

	protected override void HEKGDJBHLCE()
	{
		uint kOKKEMABOMA = Singleton<LMAIIFAKIDH>.Instance.MHKACDHELAI.BECFPODMHFC;
		IENCGFDJODJ.text = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA, MDNIILLFDAD: false, 0L).ToString();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void CJBMIDJMAKF(GameObject PJIBLJBPEAO)
	{
		if (EMOMFHLLNCC == null || EMOMFHLLNCC.PCPFALMGEFF)
		{
			return;
		}
		if (!ODCHKALNANL)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(271033));
			return;
		}
		Singleton<LMAIIFAKIDH>.Instance.NMEBHGKLIAD(EMOMFHLLNCC.ODOOGKNMLHD, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafe2CatGetDialog, EMOMFHLLNCC);
			}
		});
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

	private void POLEOMBEIDG(AAAPLMCDAAL OIAPNLFMIFI, AAAPLMCDAAL.ICOONMLEEPF BLBAOLKJKLI)
	{
		if (POHAGMMCJLP != null)
		{
			POHAGMMCJLP.NHNDFJBFEBK(JGOFOKFGDKI: false);
		}
		POHAGMMCJLP = OIAPNLFMIFI;
		POHAGMMCJLP.NHNDFJBFEBK(JGOFOKFGDKI: true);
		NMJGIKODDBJ = BLBAOLKJKLI.GMOECIFONLL;
		EMOMFHLLNCC = PNDIEEHJKCG.get_Item(NMJGIKODDBJ);
		EMOMFHLLNCC.JHPFGHMDKMB();
		AAGHHFDCDDL();
	}

	private unsafe void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((/*Error near IL_0004: Stack underflow*/ ^ /*Error near IL_0004: Stack underflow*/) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_000a: Stack underflow*/ - /*Error near IL_000a: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private void FOOICOPJICC()
	{
		OEHLALKJKGD.text = JIJPKODOOEP.ENLOBLFMNKM(LKEPOLCMELE);
		KLINPGCDKGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(BMJIEFINFDM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
			CFDJBAALJBG.KJKHOEOBEPE(KLINPGCDKGO.gameObject.activeSelf);
			if (KLINPGCDKGO.gameObject.activeSelf)
			{
				AIKOOBOIANL();
			}
		};
		RectTransform component = CFDJBAALJBG.GetComponent<RectTransform>();
		component.SetParent(MDOKDHOMPNJ.AJCPPGBMDJO(), worldPositionStays: false);
		component.anchorMin = Vector3.zero;
		component.anchorMax = Vector3.one;
		component.sizeDelta = Vector2.zero;
		component.anchoredPosition = Vector2.zero;
		component.SetParent(GFCKDDFIPGE, worldPositionStays: true);
	}

	[CompilerGenerated]
	private void EHNLOHBAKJA(GameObject PJIBLJBPEAO)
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

	private void AAGHHFDCDDL()
	{
		if (EMOMFHLLNCC == null)
		{
			return;
		}
		JIJPKODOOEP.IPPHEICEFJM(DEAACEKKILK, (LMAIIFAKIDH.CAIGMFBNPEB)EMOMFHLLNCC.NCDOFJMKNEO.LPJIPKBBGEL);
		if (LLIGAPIIAPM == null)
		{
			LLIGAPIIAPM = JIJPKODOOEP.BDJFCGOGBHO(EMOMFHLLNCC.ODOOGKNMLHD, NLBHANFIGKJ);
		}
		else if (LLIGAPIIAPM.KPNKJDAOFJN != EMOMFHLLNCC.ODOOGKNMLHD)
		{
			LLIGAPIIAPM.PBEDHJLFBHF(EMOMFHLLNCC.ODOOGKNMLHD);
		}
		DCLHIBHKHKB.text = EMOMFHLLNCC.NCDOFJMKNEO.LDDFOPIDMDE.EFBNCCHMFCE;
		bool flag = !string.IsNullOrEmpty(EMOMFHLLNCC.NCDOFJMKNEO.DKONGDENPIF.EFBNCCHMFCE);
		FPAAHPEGGEP.KJKHOEOBEPE(flag);
		JLANDIPLNBF.text = "";
		if (flag)
		{
			IIFOGNJODMD.sprite = APCFNMEIDEM.MACCCIEPAOO(EMOMFHLLNCC.NCDOFJMKNEO.MBLGFAHCJKB);
			MOEDAPCIJMG.text = EMOMFHLLNCC.NCDOFJMKNEO.DKONGDENPIF.EFBNCCHMFCE;
			JLANDIPLNBF.text = string.Format(EMOMFHLLNCC.NCDOFJMKNEO.FLEDMCFELLE.EFBNCCHMFCE, EMOMFHLLNCC.NCDOFJMKNEO.MJBGOAHCLND);
		}
		ODDAPEMABAE.KJKHOEOBEPE(!EMOMFHLLNCC.PCPFALMGEFF);
		GHDMDAPFCCB.transform.parent.KJKHOEOBEPE(!EMOMFHLLNCC.PCPFALMGEFF);
		AMFCLGDPDGI.KJKHOEOBEPE(EMOMFHLLNCC.PCPFALMGEFF);
		if (!EMOMFHLLNCC.PCPFALMGEFF)
		{
			foreach (KeyValuePair<uint, uint> item in EMOMFHLLNCC.NCDOFJMKNEO.DLMBDCBCDKP)
			{
				APHHEIOHOAA.sprite = APCFNMEIDEM.NKNPPPJIJLH(item.Key);
				IANABMABCJD.text = item.Value.ToString();
				ODCHKALNANL = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.Key, MDNIILLFDAD: false, 0L) >= item.Value;
				IANABMABCJD.color = (ODCHKALNANL ? BJELBPNBMGF.JPDCCPKBBJJ("54494A") : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
			}
		}
		uint kOKKEMABOMA = Singleton<LMAIIFAKIDH>.Instance.MHKACDHELAI.BECFPODMHFC;
		IHOKAIMKAEC.sprite = APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA);
		IENCGFDJODJ.text = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA, MDNIILLFDAD: false, 0L).ToString();
	}

	private void BFODLAFCLJK()
	{
		Transform transform = KLMDGFJHELA.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void EAIELJDFLDI()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnGetNewCat, FEOKGDDIPBL);
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		GHDMDAPFCCB.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (EMOMFHLLNCC != null && !EMOMFHLLNCC.PCPFALMGEFF)
			{
				if (!ODCHKALNANL)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(271033));
				}
				else
				{
					Singleton<LMAIIFAKIDH>.Instance.NMEBHGKLIAD(EMOMFHLLNCC.ODOOGKNMLHD, (int JDDALMNFPKL) =>
					{
						if (JDDALMNFPKL == -1000001)
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafe2CatGetDialog, EMOMFHLLNCC);
						}
					});
				}
			}
		});
		NLBKCMICHPB.HNHNMLLJGOI((GameObject go) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(Singleton<LMAIIFAKIDH>.Instance.MHKACDHELAI.BECFPODMHFC, GCKPICGHAPN: true), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		});
		CFDJBAALJBG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
			CFDJBAALJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
		CFDJBAALJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
		CEBAFKMKGNO = CMKMNMPAKDE.gameObject.GGIKAPJFCNL<IdToIndexMapper>();
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	[CompilerGenerated]
	private void PEKFELLPJAL(GameObject PJIBLJBPEAO)
	{
		KLINPGCDKGO.KJKHOEOBEPE(!KLINPGCDKGO.gameObject.activeSelf);
		CFDJBAALJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
