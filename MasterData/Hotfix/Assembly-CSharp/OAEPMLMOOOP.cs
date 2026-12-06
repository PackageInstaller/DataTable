using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OAEPMLMOOOP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class KGFJLGJABJF
	{
		[CompilerGenerated]
		private uint MLJJMNGIDJM__BackingField;

		public uint NEHAAJCANMG
		{
			[CompilerGenerated]
			get
			{
				return MLJJMNGIDJM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MLJJMNGIDJM__BackingField = value;
			}
		}

		public KGFJLGJABJF(uint ACOMAGONNML)
		{
			NEHAAJCANMG = ACOMAGONNML;
		}
	}

	private class KFCEBJHBPAD : global::IEHFMHJIOKH<LMNHHILMAHD>
	{
		private Text MDPHBEDHNFI;

		private Text HKBFFCPCLEB;

		private Text ODBKPPCJABF;

		private ScrollListChild KOAOKFEEHHA;

		private IHBNPFJGMGN JPBMALEENOM;

		private Action PIKHBIADNMH;

		private Action DHMNNAHJAGJ;

		private MJHJCPICCOD KIJBNCELOOG;

		public LMNHHILMAHD KLLIFLJDGGH => JPCDKDEOKMG;

		public override void OOBMAFNFHCM()
		{
			if (JPCDKDEOKMG == null)
			{
				return;
			}
			foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.OHDGDCALNGB)
			{
				uint key = item.Key;
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
				if (dataById == null)
				{
					break;
				}
				ECMAIKAJMOI eCMAIKAJMOI = PBHNNFLPLEH.GMBACJEEACH().DBLDNHLFAPJ(JPCDKDEOKMG.CBLHHMLLKCE);
				MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				Color color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
				MDPHBEDHNFI.color = color;
				HKBFFCPCLEB.text = dataById.BDMPMGPJDOH.EFBNCCHMFCE;
				string text = null;
				switch (eCMAIKAJMOI)
				{
				case ECMAIKAJMOI.NotComplete:
					text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381125), JPCDKDEOKMG.JJDBINEHHEK);
					break;
				case ECMAIKAJMOI.CanReceive:
					text = HOMJKCMHFCE.OEFJKLGKDEC(381126);
					break;
				case ECMAIKAJMOI.Received:
					text = HOMJKCMHFCE.OEFJKLGKDEC(381117);
					break;
				}
				ODBKPPCJABF.text = text;
				KIJBNCELOOG.OEFDOBHINHI(key, (int)item.Value, 0L);
				KIJBNCELOOG.FJMNGEOGJKF(eCMAIKAJMOI == ECMAIKAJMOI.Received);
			}
		}

		public void EDPDJGIADKN(Action JJKNCOLEFOO)
		{
			PIKHBIADNMH = JJKNCOLEFOO;
		}

		public void BPLDFJKIHIP(bool KGLHBNLBMMA)
		{
			JPBMALEENOM.BPLDFJKIHIP(KGLHBNLBMMA);
		}

		protected override void IBFLLHDMMKE()
		{
			KIJBNCELOOG.MHEEICBDOEE();
		}

		public KFCEBJHBPAD(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			HKBFFCPCLEB = componentInChildren.GMBACJEEACH<Text>("mText_Detail");
			ODBKPPCJABF = componentInChildren.GMBACJEEACH<Text>("mText_Tips");
			KOAOKFEEHHA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
			RectTransform iIHMKDNGOAA = componentInChildren.GMBACJEEACH<RectTransform>("mObj_GrpViewSwitch");
			JPBMALEENOM = new IHBNPFJGMGN(iIHMKDNGOAA);
			JPBMALEENOM.EDPDJGIADKN(KGMHJCIFOMP);
			JPBMALEENOM.GKBIDJLDNNP(GKIFPBIANGC);
			RectTransform iIHMKDNGOAA2 = KOAOKFEEHHA.AGKMMNILDEP();
			KIJBNCELOOG = new MJHJCPICCOD(iIHMKDNGOAA2);
		}

		private void GKIFPBIANGC()
		{
			DHMNNAHJAGJ?.Invoke();
		}

		private void KGMHJCIFOMP()
		{
			PIKHBIADNMH?.Invoke();
		}

		public void GKBIDJLDNNP(Action JJKNCOLEFOO)
		{
			DHMNNAHJAGJ = JJKNCOLEFOO;
		}

		public void OKNNKCNEFCA(bool KGLHBNLBMMA)
		{
			JPBMALEENOM.OKNNKCNEFCA(KGLHBNLBMMA);
		}
	}

	private class CIPGOADCEFE : global::IEHFMHJIOKH<(LMNHHILMAHD GradeData, int Index)>
	{
		private const string KHOLPJKJOMB = "Rewardable";

		private Text ALECGJNLLNK;

		private Animator EOBHELMIIEL;

		private ScrollListChild KOAOKFEEHHA;

		private MJHJCPICCOD KIJBNCELOOG;

		private OAEPMLMOOOP NENGOOHEDMN;

		protected override void IBFLLHDMMKE()
		{
			KIJBNCELOOG.MHEEICBDOEE();
		}

		private void OJCCDAKGFGH()
		{
			if (JPCDKDEOKMG.Item1 == null)
			{
				return;
			}
			PBHNNFLPLEH.PMLKNBCOEPP(new List<uint> { JPCDKDEOKMG.Item1.IHCHOJFOAAJ }, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					NENGOOHEDMN?.CGECMKLPJAO();
				}
			}, NENGOOHEDMN);
		}

		[CompilerGenerated]
		private void MPCEAJGKJOK(MJHJCPICCOD OIAPNLFMIFI)
		{
			OJCCDAKGFGH();
		}

		[CompilerGenerated]
		private void DNKGBECKNJC(int FBALCCPOKGO)
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				NENGOOHEDMN?.CGECMKLPJAO();
			}
		}

		public CIPGOADCEFE(RectTransform IIHMKDNGOAA, OAEPMLMOOOP DOOKDDOEPED)
			: base(IIHMKDNGOAA)
		{
			NENGOOHEDMN = DOOKDDOEPED;
			LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
			ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			KOAOKFEEHHA = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
			RectTransform iIHMKDNGOAA = KOAOKFEEHHA.AGKMMNILDEP();
			KIJBNCELOOG = new MJHJCPICCOD(iIHMKDNGOAA);
		}

		public override void OOBMAFNFHCM()
		{
			int num = JPCDKDEOKMG.Item2 + 1;
			if (num < 10)
			{
				ALECGJNLLNK.text = "0" + num;
			}
			else
			{
				ALECGJNLLNK.text = num.ToString();
			}
			foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.Item1.OHDGDCALNGB)
			{
				uint key = item.Key;
				uint value = item.Value;
				if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key) != null)
				{
					KIJBNCELOOG.OEFDOBHINHI(key, (int)value, 0L);
				}
			}
			ECMAIKAJMOI eCMAIKAJMOI = PBHNNFLPLEH.GMBACJEEACH().DBLDNHLFAPJ(JPCDKDEOKMG.Item1.CBLHHMLLKCE);
			KIJBNCELOOG.LIECKMJFODD(eCMAIKAJMOI == ECMAIKAJMOI.CanReceive);
			KIJBNCELOOG.OEHACFHOMIH(eCMAIKAJMOI == ECMAIKAJMOI.Received);
			EOBHELMIIEL.SetBool("Rewardable", eCMAIKAJMOI == ECMAIKAJMOI.CanReceive);
			if (eCMAIKAJMOI == ECMAIKAJMOI.CanReceive)
			{
				KIJBNCELOOG.PPCLPDHBEPJ((MJHJCPICCOD OIAPNLFMIFI) =>
				{
					OJCCDAKGFGH();
				});
			}
			else
			{
				KIJBNCELOOG.PPCLPDHBEPJ(null);
			}
		}
	}

	private Text GAPBBEOBNKF;

	private Text ACGLEOGCEBB;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button PPHOJFFLOEO;

	private Button NDLPPBGBFDD;

	private SmoothMask NKJJBMBLIID;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OHCPGMNGMIG;

	private RectTransform DCOANMOHCMC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private uint ACOMAGONNML;

	private KFCEBJHBPAD MJFBAFLOKHB;

	private readonly List<LMNHHILMAHD> DJCBPNHJMMA = new List<LMNHHILMAHD>();

	private readonly List<LMNHHILMAHD> DANBAHGGOIJ = new List<LMNHHILMAHD>();

	private int PEKMKCKLCPI;

	private EEPOMNDIFLL IKDLEGMFNOH;

	private void JGBPHAOJPMF(GameObject PJIBLJBPEAO)
	{
		List<uint> list = PBHNNFLPLEH.GMBACJEEACH().HOBMJIIJFNI();
		if (list.Count <= 0)
		{
			return;
		}
		PBHNNFLPLEH.PMLKNBCOEPP(list, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				CGECMKLPJAO();
			}
		}, this);
	}

	private LMNHHILMAHD CAGNHGMLOCF()
	{
		uint num = PBHNNFLPLEH.GMBACJEEACH().MAEJNHABEIN();
		LMNHHILMAHD lMNHHILMAHD = null;
		for (int i = 0; i < DANBAHGGOIJ.Count; i++)
		{
			lMNHHILMAHD = DANBAHGGOIJ.get_Item(i);
			if (lMNHHILMAHD.JJDBINEHHEK <= num)
			{
				if (PBHNNFLPLEH.GMBACJEEACH().DBLDNHLFAPJ(lMNHHILMAHD.CBLHHMLLKCE) < ECMAIKAJMOI.Received)
				{
					PEKMKCKLCPI = i;
					break;
				}
				continue;
			}
			PEKMKCKLCPI = i;
			break;
		}
		return lMNHHILMAHD;
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public OAEPMLMOOOP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private bool FGAIPLAOECD()
	{
		return PEKMKCKLCPI == 0;
	}

	[CompilerGenerated]
	private void GFBGMDCHDMF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			CGECMKLPJAO();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private void KGMHJCIFOMP()
	{
		LMNHHILMAHD dMLAAAJAFLL = KAGEIGNDAEA();
		MJFBAFLOKHB.PKBKGFGNFBL(dMLAAAJAFLL);
		MJFBAFLOKHB.OOBMAFNFHCM();
		MJFBAFLOKHB.OKNNKCNEFCA(!FGAIPLAOECD());
		MJFBAFLOKHB.BPLDFJKIHIP(!ONKBIINPAEC());
	}

	protected override void FAGHHFMMNLH()
	{
		List<LMNHHILMAHD> list = PBHNNFLPLEH.GMBACJEEACH().NHMMGNDOJAK();
		if (list == null || list.Count == 0)
		{
			return;
		}
		DJCBPNHJMMA.Clear();
		DANBAHGGOIJ.Clear();
		foreach (LMNHHILMAHD item in list)
		{
			DJCBPNHJMMA.Add(item);
			if (item.IDJOLHPECMD == 1)
			{
				DANBAHGGOIJ.Add(item);
			}
		}
		base.FAGHHFMMNLH();
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem ABLHIIDOAOP)
	{
		if (ABLHIIDOAOP.DMLAAAJAFLL is CIPGOADCEFE cIPGOADCEFE)
		{
			LMNHHILMAHD item = DJCBPNHJMMA.PIDHLKAKPIE(JFDBEBMJNEE);
			cIPGOADCEFE.PKBKGFGNFBL((item, JFDBEBMJNEE));
			cIPGOADCEFE.OOBMAFNFHCM();
		}
	}

	private LMNHHILMAHD KAGEIGNDAEA()
	{
		if (PEKMKCKLCPI > 0)
		{
			PEKMKCKLCPI--;
		}
		return DANBAHGGOIJ.get_Item(PEKMKCKLCPI);
	}

	private void GKIFPBIANGC()
	{
		LMNHHILMAHD dMLAAAJAFLL = GKGIBGFELME();
		MJFBAFLOKHB.PKBKGFGNFBL(dMLAAAJAFLL);
		MJFBAFLOKHB.OOBMAFNFHCM();
		MJFBAFLOKHB.OKNNKCNEFCA(!FGAIPLAOECD());
		MJFBAFLOKHB.BPLDFJKIHIP(!ONKBIINPAEC());
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IKDLEGMFNOH = PBHNNFLPLEH.GMBACJEEACH().FALPIHIKJBA;
		CGECMKLPJAO();
		HPJHHIHHMMB();
	}

	private LMNHHILMAHD GKGIBGFELME()
	{
		if (PEKMKCKLCPI < DANBAHGGOIJ.Count - 1)
		{
			PEKMKCKLCPI++;
		}
		return DANBAHGGOIJ.get_Item(PEKMKCKLCPI);
	}

	[CompilerGenerated]
	private void MAIOAHKNCCA(GameObject PJIBLJBPEAO)
	{
		HPJHHIHHMMB();
	}

	protected override void CGECMKLPJAO()
	{
		LMNHHILMAHD lMNHHILMAHD = BLNFOKOAGFB();
		GAPBBEOBNKF.text = IKDLEGMFNOH.CBLHHMLLKCE.ToString();
		ACGLEOGCEBB.text = ((lMNHHILMAHD == null) ? ("<color=white>" + HOMJKCMHFCE.OEFJKLGKDEC(381123) + "</color>") : $"<color=#c0a54f>{IKDLEGMFNOH.LDGIGHCJCIM}</color><color=#9c9c9c>/{lMNHHILMAHD.GOLBJICPKEE}</color>");
		NKJJBMBLIID.FillAmount = ((lMNHHILMAHD == null) ? 1f : ((float)IKDLEGMFNOH.LDGIGHCJCIM / (float)lMNHHILMAHD.GOLBJICPKEE));
		LMNHHILMAHD dMLAAAJAFLL = CAGNHGMLOCF();
		MJFBAFLOKHB.PKBKGFGNFBL(dMLAAAJAFLL);
		MJFBAFLOKHB.OOBMAFNFHCM();
		MJFBAFLOKHB.OKNNKCNEFCA(!FGAIPLAOECD());
		MJFBAFLOKHB.BPLDFJKIHIP(!ONKBIINPAEC());
		CMKMNMPAKDE.FHFAPLPACHG(DJCBPNHJMMA.Count);
		CMKMNMPAKDE.OOBMAFNFHCM();
		PPHOJFFLOEO.gameObject.SetActive(PBHNNFLPLEH.GMBACJEEACH().KEPOPGJGPDF());
	}

	private LMNHHILMAHD BLNFOKOAGFB()
	{
		uint num = IKDLEGMFNOH.CBLHHMLLKCE + 1;
		foreach (LMNHHILMAHD item in DJCBPNHJMMA)
		{
			if (item.JJDBINEHHEK == num)
			{
				return item;
			}
		}
		return null;
	}

	private int HKPDIKBMFMK()
	{
		uint num = PBHNNFLPLEH.GMBACJEEACH().MAEJNHABEIN();
		for (int i = 0; i < DJCBPNHJMMA.Count; i++)
		{
			if (DJCBPNHJMMA.get_Item(i).JJDBINEHHEK == num)
			{
				return i;
			}
		}
		return 0;
	}

	private void FNDPOPNPFMI(LoopGridViewItem ABLHIIDOAOP)
	{
		ABLHIIDOAOP.DMLAAAJAFLL = new CIPGOADCEFE(ABLHIIDOAOP.HEBBAPGFALO, this);
	}

	private void HPJHHIHHMMB()
	{
		int jFDBEBMJNEE = Mathf.Clamp(HKPDIKBMFMK() - 1, 0, DJCBPNHJMMA.Count - 1);
		CMKMNMPAKDE.CHMBEHKCGJE(jFDBEBMJNEE);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = componentInChildren.GMBACJEEACH<Text>("mText_Lv");
		ACGLEOGCEBB = componentInChildren.GMBACJEEACH<Text>("mText_Exp");
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpClose");
		PPHOJFFLOEO = componentInChildren.GMBACJEEACH<Button>("mBtn_GetAll");
		NDLPPBGBFDD = componentInChildren.GMBACJEEACH<Button>("mBtn_Locate");
		NKJJBMBLIID = componentInChildren.GMBACJEEACH<SmoothMask>("mExpProgress");
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OHCPGMNGMIG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ItemDetailRoot");
		DCOANMOHCMC = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ItemPreviewRoot");
		CMKMNMPAKDE = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = AEFFCPOCIBL;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = JGBPHAOJPMF;
		MHCKECCEIAH.DCCGIKDBLPO(NDLPPBGBFDD).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HPJHHIHHMMB();
		};
		MJFBAFLOKHB = new KFCEBJHBPAD(OHCPGMNGMIG);
		MJFBAFLOKHB.EDPDJGIADKN(KGMHJCIFOMP);
		MJFBAFLOKHB.GKBIDJLDNNP(GKIFPBIANGC);
	}

	private void AEFFCPOCIBL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private bool ONKBIINPAEC()
	{
		return PEKMKCKLCPI == DANBAHGGOIJ.Count - 1;
	}

	protected override void FALCDMCOLAO()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NDLPPBGBFDD).onClick = null;
		base.FALCDMCOLAO();
	}
}
