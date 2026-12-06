using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIOLBNCDMNA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BDFEPLJDPME : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FIOLBNCDMNA _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 35 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 35 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BDFEPLJDPME(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			FIOLBNCDMNA fIOLBNCDMNA = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				fIOLBNCDMNA.CAIECOMPLCA.verticalNormalizedPosition = 0f;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private uint FHICCBIDMND;

	private List<IEPFKEEGEJL> KFPIMDGINID = new List<IEPFKEEGEJL>();

	private List<PLKECIHLBIN> HBBDJDFJOPE = new List<PLKECIHLBIN>();

	private PLKECIHLBIN OPDNMIEGHNP;

	private List<AJEBFKPKAJC> FAFAPEPEPNK = new List<AJEBFKPKAJC>();

	private int MOHLNCNMAKL = -1;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Text DCLHIBHKHKB;

	private Text POLLHGLNHMB;

	private RectTransform EBIJCPJHCGM;

	private GFButton KDOHHMMANLG;

	private ScrollListChild BCKCDCGONOM;

	private ScrollListChild LJFEDDHHIKG;

	private ScrollListChild LCNHAEFPKCK;

	private RectTransform DHHDLIMMEOJ;

	private Text ELJNGKFNPEO;

	private ScrollRect CAIECOMPLCA;

	private ScrollListChild HFOANJLMMKB;

	private RectTransform FEGGLCBHDKJ;

	private GFButton LKCDBAIEFKO;

	private RectTransform OEPILFIMIKF;

	private Button ENIHGNMFCMH;

	private RectTransform GNKBEFFADIE;

	private GFButton MFBAAJGJCAE;

	private Image GBPKIOJKBPO;

	private RectTransform HFGHFMJGDEH;

	private RectTransform MKLLFHOCHEB;

	private void AMLNJMDODAD(int JFDBEBMJNEE)
	{
		for (int i = 0; i < FAFAPEPEPNK.Count; i++)
		{
			FAFAPEPEPNK.get_Item(i).OCJHPGDFPFE(i == JFDBEBMJNEE);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		EBIJCPJHCGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Option");
		KDOHHMMANLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Return");
		BCKCDCGONOM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option1");
		LJFEDDHHIKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option2");
		LCNHAEFPKCK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Option3");
		DHHDLIMMEOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dialog");
		ELJNGKFNPEO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ContentDialog");
		CAIECOMPLCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		HFOANJLMMKB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Dialog");
		FEGGLCBHDKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Start");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Start");
		OEPILFIMIKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Next");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		MFBAAJGJCAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Finish");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = FACEKGCKGEN;
		MHCKECCEIAH.DCCGIKDBLPO(KDOHHMMANLG).onClick = FJAOBHMODCP;
		MHCKECCEIAH.DCCGIKDBLPO(ENIHGNMFCMH).onClick = MNHEJLIKPGH;
		MHCKECCEIAH.DCCGIKDBLPO(MFBAAJGJCAE).onClick = PMFPKGHKKNI;
		if (FHICCBIDMND == 0)
		{
			LoggerHelper.Error("未指定解决Id！");
			return;
		}
		KEPPEMGMLGD dataById = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(FHICCBIDMND);
		if (dataById != null)
		{
			CAIECOMPLCA.verticalNormalizedPosition = 1f;
			FEGGLCBHDKJ.gameObject.SetActive(value: true);
			OEPILFIMIKF.gameObject.SetActive(value: false);
			GNKBEFFADIE.gameObject.SetActive(value: false);
			EBIJCPJHCGM.gameObject.SetActive(value: false);
			DHHDLIMMEOJ.gameObject.SetActive(value: true);
			DCLHIBHKHKB.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
			GBPKIOJKBPO.sprite = APCFNMEIDEM.INFDKHBCLGO("Event/" + dataById.OFCGONAHHGK);
			LKGPHDMOALO dataById2 = LKPKEOCIFAI.PJAKMEMIPBK.GetDataById(dataById.PAPJDGEPNMB);
			if (dataById2 != null)
			{
				POLLHGLNHMB.text = dataById2.HFPBKKEMBMI.EFBNCCHMFCE;
			}
			if (dataById.DLLCNGAEAAN == 0)
			{
				HFGHFMJGDEH.gameObject.SetActive(value: false);
				MKLLFHOCHEB.gameObject.SetActive(value: false);
			}
			else
			{
				HFGHFMJGDEH.gameObject.SetActive(value: true);
				MKLLFHOCHEB.gameObject.SetActive(value: true);
				ELJNGKFNPEO.text = MCMDOCNFDEG.OFPLFDOMLNN(dataById.DLLCNGAEAAN);
				ELJNGKFNPEO.color = PLKECIHLBIN.JEJBOFDJGAP;
			}
			DIEEHHINILH(dataById);
			if (dataById.DLLCNGAEAAN == 0)
			{
				FACEKGCKGEN(null);
			}
		}
	}

	private void JDJLNANGFOA(FHNDJFOEFPG GMIPMGAEFIL)
	{
		FAFAPEPEPNK.Clear();
		BCKCDCGONOM.PNIJEOPHBEE();
		LJFEDDHHIKG.PNIJEOPHBEE();
		LCNHAEFPKCK.PNIJEOPHBEE();
		int num = 0;
		for (int i = 0; i < GMIPMGAEFIL.NGKDJOAJPGD.Length; i++)
		{
			if (GMIPMGAEFIL.NGKDJOAJPGD[i] != null)
			{
				Transform transform = null;
				switch (num)
				{
				case 0:
					transform = BCKCDCGONOM.JBJILGPFMHJ();
					break;
				case 1:
					transform = LJFEDDHHIKG.JBJILGPFMHJ();
					break;
				case 2:
					transform = LCNHAEFPKCK.JBJILGPFMHJ();
					break;
				default:
					continue;
				}
				AJEBFKPKAJC aJEBFKPKAJC = new AJEBFKPKAJC(transform);
				aJEBFKPKAJC.PKBKGFGNFBL(GMIPMGAEFIL.NGKDJOAJPGD[i]);
				aJEBFKPKAJC.NNDINMBJKLO(null);
				aJEBFKPKAJC.OCJHPGDFPFE(AEGBDPPNNHC: false);
				aJEBFKPKAJC.MPJLIKCKPBC(AMLNJMDODAD, KGBOHGAIOEA);
				FAFAPEPEPNK.Add(aJEBFKPKAJC);
				num++;
			}
		}
		OPDNMIEGHNP?.IOPCJKIJNOL(MBDGOKCACLG: true);
		OPDNMIEGHNP = null;
	}

	[IteratorStateMachine(typeof(BDFEPLJDPME))]
	private IEnumerator LMBDJDNOIFM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BDFEPLJDPME(0)
		{
			_003C_003E4__this = this
		};
	}

	private void MNHEJLIKPGH(GameObject PJIBLJBPEAO)
	{
		MOHLNCNMAKL++;
		if (MOHLNCNMAKL >= KFPIMDGINID.Count)
		{
			OEPILFIMIKF.gameObject.SetActive(value: false);
			GNKBEFFADIE.gameObject.SetActive(value: true);
			GameRoot.Instance.StartCoroutineSys(LMBDJDNOIFM());
			return;
		}
		OEPILFIMIKF.gameObject.SetActive(value: true);
		GNKBEFFADIE.gameObject.SetActive(value: false);
		if (KFPIMDGINID.get_Item(MOHLNCNMAKL) != null)
		{
			switch (KFPIMDGINID.get_Item(MOHLNCNMAKL).NLCEOGLCJCH)
			{
			case KDELHMBLKLJ.Dialogue:
			{
				DHHDLIMMEOJ.gameObject.SetActive(value: true);
				EBIJCPJHCGM.gameObject.SetActive(value: false);
				PLICNDBDEPL pLICNDBDEPL = KFPIMDGINID.get_Item(MOHLNCNMAKL) as PLICNDBDEPL;
				DPFCDLDALEE(pLICNDBDEPL.NGKDJOAJPGD);
				break;
			}
			case KDELHMBLKLJ.Option:
			{
				DHHDLIMMEOJ.gameObject.SetActive(value: false);
				EBIJCPJHCGM.gameObject.SetActive(value: true);
				FHNDJFOEFPG gMIPMGAEFIL = KFPIMDGINID.get_Item(MOHLNCNMAKL) as FHNDJFOEFPG;
				JDJLNANGFOA(gMIPMGAEFIL);
				break;
			}
			}
		}
	}

	private void DPFCDLDALEE(PLKECIHLBIN.BHAPJBELFAJ BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null)
		{
			PLKECIHLBIN pLKECIHLBIN = new PLKECIHLBIN(HFOANJLMMKB.JBJILGPFMHJ());
			pLKECIHLBIN.PKBKGFGNFBL(BLBAOLKJKLI);
			pLKECIHLBIN.IOPCJKIJNOL(MBDGOKCACLG: false);
			HBBDJDFJOPE.Add(pLKECIHLBIN);
			GameRoot.Instance.StartCoroutineSys(LMBDJDNOIFM());
			OPDNMIEGHNP?.IOPCJKIJNOL(MBDGOKCACLG: true);
			OPDNMIEGHNP = pLKECIHLBIN;
		}
	}

	private void DIEEHHINILH(uint EBIKBKEKOHI)
	{
		KEPPEMGMLGD dataById = LKPKEOCIFAI.EHLOAOPJPAI.GetDataById(EBIKBKEKOHI);
		if (dataById != null)
		{
			DIEEHHINILH(dataById);
		}
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		FEGGLCBHDKJ.gameObject.SetActive(value: false);
		EBIJCPJHCGM.gameObject.SetActive(value: false);
		DHHDLIMMEOJ.gameObject.SetActive(value: true);
		ELJNGKFNPEO.color = PLKECIHLBIN.ENHEPDINHNM;
		MNHEJLIKPGH(null);
	}

	public FIOLBNCDMNA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint fHICCBIDMND)
		{
			FHICCBIDMND = fHICCBIDMND;
		}
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		MOHLNCNMAKL = -1;
		KFPIMDGINID.Clear();
		FAFAPEPEPNK.Clear();
		BCKCDCGONOM.GCOIBHGFMOC();
		LJFEDDHHIKG.GCOIBHGFMOC();
		LCNHAEFPKCK.GCOIBHGFMOC();
		HFOANJLMMKB.GCOIBHGFMOC();
		HBBDJDFJOPE.Clear();
		base.FALCDMCOLAO();
	}

	private void DIEEHHINILH(KEPPEMGMLGD CKALBFGLGDL)
	{
		foreach (uint item4 in CKALBFGLGDL.MOPKCINNNCE)
		{
			IHABAGBBKKB dataById = LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(item4);
			if (dataById != null)
			{
				PLICNDBDEPL item = new PLICNDBDEPL(dataById);
				KFPIMDGINID.Add(item);
			}
		}
		if (CKALBFGLGDL.EGDBNFCGDDA.Count > 0)
		{
			FHNDJFOEFPG item2 = new FHNDJFOEFPG(CKALBFGLGDL.EAHLKOBOILN, CKALBFGLGDL.EGDBNFCGDDA, CKALBFGLGDL.ENNEGDCDJPB);
			KFPIMDGINID.Add(item2);
		}
		foreach (uint item5 in CKALBFGLGDL.PDHLIFBICGM)
		{
			IHABAGBBKKB dataById2 = LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(item5);
			if (dataById2 != null)
			{
				PLICNDBDEPL item3 = new PLICNDBDEPL(dataById2);
				KFPIMDGINID.Add(item3);
			}
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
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

	private void FJAOBHMODCP(GameObject PJIBLJBPEAO)
	{
		MOHLNCNMAKL--;
		EBIJCPJHCGM.gameObject.SetActive(value: false);
		DHHDLIMMEOJ.gameObject.SetActive(value: true);
	}

	private void KGBOHGAIOEA(int JFDBEBMJNEE)
	{
		DHHDLIMMEOJ.gameObject.SetActive(value: true);
		EBIJCPJHCGM.gameObject.SetActive(value: false);
		if (!(KFPIMDGINID.get_Item(MOHLNCNMAKL) is FHNDJFOEFPG fHNDJFOEFPG))
		{
			return;
		}
		PLKECIHLBIN.BHAPJBELFAJ bHAPJBELFAJ = fHNDJFOEFPG.KDBFDIGHFGD(JFDBEBMJNEE);
		DPFCDLDALEE(bHAPJBELFAJ);
		PLICNDBDEPL[] array = fHNDJFOEFPG.JGMAPEFDFGN(JFDBEBMJNEE);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					KFPIMDGINID.Insert(MOHLNCNMAKL + 1 + i, array[i]);
				}
			}
		}
		uint num = fHNDJFOEFPG.LFENCDKBIDN(JFDBEBMJNEE);
		if (num != 0)
		{
			DIEEHHINILH(num);
		}
		if (bHAPJBELFAJ == null)
		{
			MNHEJLIKPGH(null);
		}
	}
}
