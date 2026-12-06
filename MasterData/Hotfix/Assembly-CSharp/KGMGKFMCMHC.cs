using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGMGKFMCMHC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BBEEHDCKCAN
	{
		public KGMGKFMCMHC _003C_003E4__this;

		public Action callback;

		public BBEEHDCKCAN()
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

		internal float FEGIOOANKNA()
		{
			return _003C_003E4__this.PAKMKIAJCOH.alpha;
		}

		internal void FHIOKKIKCBN()
		{
			callback?.Invoke();
		}

		internal void GAOOPNFJFHG(float value)
		{
			_003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}
	}

	[CompilerGenerated]
	private sealed class KNICMCAHPOC
	{
		public EAELIEJPMAJ item;

		public KGMGKFMCMHC _003C_003E4__this;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__1;

		internal void LAGPDEMEJKP()
		{
			_003C_003E4__this.OGALCECGAJI = false;
			LoungeHelper.OKCIGDAPKMO.CameraObj.APHKBIDHBGI(NMBFAHLNFFF: true);
		}

		internal void MLKIMKIACOL(object obj)
		{
			Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
			LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
			LoungeHelper.MPLBKIPOCNF();
			Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(item.BICOPMKOPIK.IHCHOJFOAAJ);
			LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
			_003C_003E4__this.LPHNBAFKILC = item;
			_003C_003E4__this.LPHNBAFKILC.KBHKCIHMBBK(GFDABLKFBKG: true);
			_003C_003E4__this.FEICKKOMCGA(MCHCBNJDIDL: false, 0.4f, () =>
			{
				_003C_003E4__this.OGALCECGAJI = false;
				LoungeHelper.OKCIGDAPKMO.CameraObj.APHKBIDHBGI(NMBFAHLNFFF: true);
			});
		}

		public KNICMCAHPOC()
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

		internal void NLMKDICBGAJ()
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object obj) =>
			{
				Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
				LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
				LoungeHelper.MPLBKIPOCNF();
				Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(item.BICOPMKOPIK.IHCHOJFOAAJ);
				LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
				_003C_003E4__this.LPHNBAFKILC = item;
				_003C_003E4__this.LPHNBAFKILC.KBHKCIHMBBK(GFDABLKFBKG: true);
				_003C_003E4__this.FEICKKOMCGA(MCHCBNJDIDL: false, 0.4f, () =>
				{
					_003C_003E4__this.OGALCECGAJI = false;
					LoungeHelper.OKCIGDAPKMO.CameraObj.APHKBIDHBGI(NMBFAHLNFFF: true);
				});
			});
		}
	}

	private NLLOAOELOLN IEMGPEGAELI;

	private List<EAELIEJPMAJ> PAFMGHBNNHL = new List<EAELIEJPMAJ>();

	private CLHFHGJABNF CBNKLIMPCHG;

	private List<uint> GDOOOEAJNJC;

	private EAELIEJPMAJ LPHNBAFKILC;

	private float HAKHMKADMOO = 0.01f;

	private bool OGALCECGAJI;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Button OMBLGEKENFA;

	private GFButton KCJKGAOLOFC;

	private Animator KNLOEPNJDIK;

	private Button EOEFCKDNDBN;

	private TouchPad MOGMAAEJBAB;

	private RectTransform HAEGLHJDGDA;

	private RectTransform NNNCEPOKLIG;

	private ScrollListChild CLLEPEPAIFO;

	private Image IOOFCPOJJLG;

	private CanvasGroup PAKMKIAJCOH;

	private void KPLJEFKLCHA()
	{
		if (IEMGPEGAELI == null)
		{
			IEMGPEGAELI = new NLLOAOELOLN(CLLEPEPAIFO.GHHMGPGKEBD());
		}
		IEMGPEGAELI.JMLBIHFIGJC();
		IEMGPEGAELI.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	public bool FLAKMCGMODO(uint IHCHOJFOAAJ)
	{
		bool result = true;
		LNBJJEKLKHM dataById = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(IHCHOJFOAAJ);
		if (dataById.AKJFLNJEBCF == 1 && dataById.GCGALJKGBCI != 0)
		{
			result = Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.GCGALJKGBCI);
		}
		else if (dataById.AKJFLNJEBCF == 2)
		{
			result = Singleton<CBKFICBBIIB>.Instance.EBHCIGHNKMH(dataById.IHCHOJFOAAJ);
		}
		return result;
	}

	protected unsafe override float JOAAKFCOFED()
	{
		//IL_0004: Expected F8, but got I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(double*)(nint)/*Error near IL_0004: Stack underflow*/ = (long)(ulong)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EBPOFLJGDIC.BOMPAAMLPKN();
		for (int i = 0; i < PAFMGHBNNHL.Count; i++)
		{
			PAFMGHBNNHL.get_Item(i).MHEEICBDOEE();
		}
		PAFMGHBNNHL.Clear();
	}

	public void KGCDJMMLHPB(EAELIEJPMAJ OIAPNLFMIFI)
	{
		KNICMCAHPOC CS_0024_003C_003E8__locals8 = new KNICMCAHPOC();
		CS_0024_003C_003E8__locals8.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (OGALCECGAJI)
		{
			return;
		}
		if (LPHNBAFKILC != null)
		{
			LPHNBAFKILC.KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		OGALCECGAJI = true;
		LoungeHelper.OKCIGDAPKMO.CameraObj.APHKBIDHBGI(NMBFAHLNFFF: false);
		Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
		FEICKKOMCGA(MCHCBNJDIDL: true, 0.4f, () =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object obj) =>
			{
				Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
				LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
				LoungeHelper.MPLBKIPOCNF();
				Singleton<CBKFICBBIIB>.Instance.HKNCGGICMOB(CS_0024_003C_003E8__locals8.item.BICOPMKOPIK.IHCHOJFOAAJ);
				LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
				CS_0024_003C_003E8__locals8._003C_003E4__this.LPHNBAFKILC = CS_0024_003C_003E8__locals8.item;
				CS_0024_003C_003E8__locals8._003C_003E4__this.LPHNBAFKILC.KBHKCIHMBBK(GFDABLKFBKG: true);
				CS_0024_003C_003E8__locals8._003C_003E4__this.FEICKKOMCGA(MCHCBNJDIDL: false, 0.4f, () =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.OGALCECGAJI = false;
					LoungeHelper.OKCIGDAPKMO.CameraObj.APHKBIDHBGI(NMBFAHLNFFF: true);
				});
			});
		});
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

	public void PMFPKGHKKNI()
	{
		if (!OGALCECGAJI)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrBehaviourPanel);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		KCJKGAOLOFC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Visual");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		MOGMAAEJBAB = EBPOFLJGDIC.GMBACJEEACH<TouchPad>("mTouchPad");
		HAEGLHJDGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Inter");
		NNNCEPOKLIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NavigableGrid");
		CLLEPEPAIFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ComChrSelect");
		IOOFCPOJJLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBlack");
		PAKMKIAJCOH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgBlack");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BLNADMDHGNK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		IEMGPEGAELI?.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	private void PMHPNGHHMKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PGMOBNCMINA();
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch_In");
		FEICKKOMCGA(MCHCBNJDIDL: false, 0.5f);
	}

	public void OAIHDIFDOGD()
	{
		Singleton<CBKFICBBIIB>.Instance.EMKDBNAFNNJ = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVisualHPanel);
	}

	[CompilerGenerated]
	private void OBGMJBFPFHG(GameObject MDLJCPCEJCM)
	{
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
		HAKHMKADMOO = 0f;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	public KGMGKFMCMHC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private int CLJFLNFPEKP(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		bool flag = FLAKMCGMODO(ACCGGGPIHAM);
		bool flag2 = FLAKMCGMODO(FMDHHEJLPML);
		if (!flag & flag2)
		{
			return 1;
		}
		if (flag && !flag2)
		{
			return -1;
		}
		return ACCGGGPIHAM.CompareTo(FMDHHEJLPML);
	}

	public void HJOMJBKODMC()
	{
		MLMKNPCIAIB(MHLBHAGNBMO.ModelRemoved, DMBFCHCCDFK);
		MLMKNPCIAIB(MHLBHAGNBMO.ModelChanged, PMHPNGHHMKA);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject MDLJCPCEJCM) =>
		{
			PMFPKGHKKNI();
		};
		HNPDKPBBNJF.BOCNBCKMHOI(KCJKGAOLOFC, ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(KCJKGAOLOFC).onClick = (GameObject MDLJCPCEJCM) =>
		{
			OAIHDIFDOGD();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			HAKHMKADMOO = 0f;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		MOGMAAEJBAB.PointerDownHandler = (PointerEventData eventData) =>
		{
			Singleton<IMKEPHDNLPG>.Instance.CPIKNGNMFGK(eventData);
		};
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, HAEGLHJDGDA, OCIFBHCGKJD);
	}

	[CompilerGenerated]
	private void JNLICKEBHOC(EAELIEJPMAJ MDLJCPCEJCM)
	{
		KGCDJMMLHPB(MDLJCPCEJCM);
	}

	private void OCIFBHCGKJD()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void DMBFCHCCDFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KNLOEPNJDIK.SetTrigger("Switch_Out");
		FEICKKOMCGA(MCHCBNJDIDL: true, 0.5f);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		KPLJEFKLCHA();
		PGMOBNCMINA();
	}

	private void FEICKKOMCGA(bool MCHCBNJDIDL, float LMPKNNDBFFF, Action JJKNCOLEFOO = null)
	{
		BBEEHDCKCAN CS_0024_003C_003E8__locals5 = new BBEEHDCKCAN();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		DLODMMBEMDK(!MCHCBNJDIDL);
		IOOFCPOJJLG.raycastTarget = MCHCBNJDIDL;
		DOTween.To(() => CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha, (float value) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}, MCHCBNJDIDL ? 1 : 0, LMPKNNDBFFF).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke();
		});
	}

	[CompilerGenerated]
	private void MEJAFJCDAIN(GameObject MDLJCPCEJCM)
	{
		OAIHDIFDOGD();
	}

	public void PGMOBNCMINA()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		CBNKLIMPCHG = eOICOPLMKAL.FFHKAFDGNAD;
		uint num = CBNKLIMPCHG.NMELFILMEOH[0];
		List<uint> list = new List<uint>();
		HGJGOLEJDJI dataById = LKPKEOCIFAI.EDPEDOKNIHC.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
			int count = repeatedField.Count;
			List<uint> list2 = Singleton<CPEBOKAGMIK>.Instance.EJICDILLFFL((uint)eOICOPLMKAL.IHCHOJFOAAJ);
			for (int i = 0; i < count; i++)
			{
				uint num2 = repeatedField[i];
				LNBJJEKLKHM dataById2 = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(num2);
				if (dataById2 != null && (dataById2.LCGJGHODNLB == 0 || list2.Contains(dataById2.LCGJGHODNLB)))
				{
					list.Add(num2);
				}
			}
		}
		list.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
		{
			bool flag = FLAKMCGMODO(ACCGGGPIHAM);
			bool flag2 = FLAKMCGMODO(FMDHHEJLPML);
			if (!flag & flag2)
			{
				return 1;
			}
			return (flag && !flag2) ? (-1) : ACCGGGPIHAM.CompareTo(FMDHHEJLPML);
		});
		GDOOOEAJNJC = list;
		HAKHMKADMOO = 0.01f;
	}

	private void BLNADMDHGNK()
	{
		foreach (EAELIEJPMAJ item in PAFMGHBNNHL)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		uint num = Singleton<CBKFICBBIIB>.Instance.MHEAOAACHEJ();
		for (int i = 0; i < GDOOOEAJNJC.Count; i++)
		{
			uint num2 = GDOOOEAJNJC.get_Item(i);
			EAELIEJPMAJ eAELIEJPMAJ;
			if (PAFMGHBNNHL.Count > i)
			{
				eAELIEJPMAJ = PAFMGHBNNHL.get_Item(i);
			}
			else
			{
				eAELIEJPMAJ = new EAELIEJPMAJ(FAALMOIFKAC.GHHMGPGKEBD());
				PAFMGHBNNHL.Add(eAELIEJPMAJ);
			}
			eAELIEJPMAJ.BAIMCHGAJMC((EAELIEJPMAJ MDLJCPCEJCM) =>
			{
				KGCDJMMLHPB(MDLJCPCEJCM);
			});
			eAELIEJPMAJ.PKBKGFGNFBL(num2, CBNKLIMPCHG.NMELFILMEOH[0]);
			eAELIEJPMAJ.AGHHMENBCAK(IDJOLHPECMD: true);
			if (num == num2)
			{
				LPHNBAFKILC = eAELIEJPMAJ;
				LPHNBAFKILC.KBHKCIHMBBK(GFDABLKFBKG: true);
				EBPOFLJGDIC.JDDIIOKDCEM(NNNCEPOKLIG, eAELIEJPMAJ.IIOABMACGMK);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void LKCMMOJKHFD(GameObject MDLJCPCEJCM)
	{
		PMFPKGHKKNI();
	}

	protected unsafe override float GOHGCLHMAKJ()
	{
		//IL_0004: Expected F8, but got I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(double*)(nint)/*Error near IL_0004: Stack underflow*/ = (long)(ulong)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
