using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class GEKNBHNLPFP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JEDKHCDDKKP
	{
		public GEKNBHNLPFP _003C_003E4__this;

		public int index;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.CFHIPHDPNFF(index);
		}

		public JEDKHCDDKKP()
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
	private sealed class IFHJECLCMNP
	{
		public GEKNBHNLPFP _003C_003E4__this;

		public Action callback;

		internal float FEGIOOANKNA()
		{
			return _003C_003E4__this.PAKMKIAJCOH.alpha;
		}

		internal void GAOOPNFJFHG(float value)
		{
			_003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}

		public IFHJECLCMNP()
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

		internal void FHIOKKIKCBN()
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class PBDNCLCNCOB
	{
		public GEKNBHNLPFP _003C_003E4__this;

		public uint clothID;

		public Action _003C_003E9__6;

		public Action<PAKFDMOIIFN> _003C_003E9__4;

		public Action<object> _003C_003E9__5;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__3;

		internal void NBPDNBKBHLI(object x)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
			{
			}, Ease.InOutSine);
			_003C_003E4__this.KEFGOKLANDL(2);
		}

		internal void CMADOIODJMC(PAKFDMOIIFN c)
		{
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
				_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
				_003C_003E4__this.ALDHCKCCMOP();
				LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
				ANPJKHEHOBH.PNOFIBBOFJM lCHDHKPOFMB = new ANPJKHEHOBH.PNOFIBBOFJM(_003C_003E4__this.HFFBNOLPGEK, _003C_003E4__this.KHAJFELGELA.get_Item(_003C_003E4__this.HCFNMLPNLHF), Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lounge, GDIGKKFAEJP.LoungeModelManager)
				{
					BHFMBDJADCM = true
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartChangePanel, lCHDHKPOFMB);
			});
		}

		public PBDNCLCNCOB()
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

		internal void MJCGHDOHCPE(object x)
		{
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
			_003C_003E4__this.KEFGOKLANDL(3);
		}

		internal void PONEDOFNKFE(object a)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
				_003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(clothID);
				_003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
				Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
				{
					Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
					LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
					{
						_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
						_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
						_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
						_003C_003E4__this.ALDHCKCCMOP();
						LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
						ANPJKHEHOBH.PNOFIBBOFJM lCHDHKPOFMB = new ANPJKHEHOBH.PNOFIBBOFJM(_003C_003E4__this.HFFBNOLPGEK, _003C_003E4__this.KHAJFELGELA.get_Item(_003C_003E4__this.HCFNMLPNLHF), Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lounge, GDIGKKFAEJP.LoungeModelManager)
						{
							BHFMBDJADCM = true
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartChangePanel, lCHDHKPOFMB);
					});
				});
				_003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
					{
					}, Ease.InOutSine);
					_003C_003E4__this.KEFGOKLANDL(2);
				}));
			}, Ease.InOutSine);
			_003C_003E4__this.NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object x) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
				_003C_003E4__this.KEFGOKLANDL(3);
			}));
			_003C_003E4__this.KEFGOKLANDL(1);
		}

		internal void OILGAGEHIIL()
		{
			Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
			_003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(clothID);
			_003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
				LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
				{
					_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
					_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
					_003C_003E4__this.ALDHCKCCMOP();
					LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
					ANPJKHEHOBH.PNOFIBBOFJM lCHDHKPOFMB = new ANPJKHEHOBH.PNOFIBBOFJM(_003C_003E4__this.HFFBNOLPGEK, _003C_003E4__this.KHAJFELGELA.get_Item(_003C_003E4__this.HCFNMLPNLHF), Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lounge, GDIGKKFAEJP.LoungeModelManager)
					{
						BHFMBDJADCM = true
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartChangePanel, lCHDHKPOFMB);
				});
			});
			_003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
				{
				}, Ease.InOutSine);
				_003C_003E4__this.KEFGOKLANDL(2);
			}));
		}

		internal void JIKKPCNAEEB()
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
			_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
			_003C_003E4__this.ALDHCKCCMOP();
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
			ANPJKHEHOBH.PNOFIBBOFJM lCHDHKPOFMB = new ANPJKHEHOBH.PNOFIBBOFJM(_003C_003E4__this.HFFBNOLPGEK, _003C_003E4__this.KHAJFELGELA.get_Item(_003C_003E4__this.HCFNMLPNLHF), Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lounge, GDIGKKFAEJP.LoungeModelManager)
			{
				BHFMBDJADCM = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartChangePanel, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private sealed class IBEIABOCCPG
	{
		public GEKNBHNLPFP _003C_003E4__this;

		public uint clothID;

		public Action _003C_003E9__7;

		public Action<PAKFDMOIIFN> _003C_003E9__6;

		public FPMEMJGMAJF _003C_003E9__4;

		public Action<object> _003C_003E9__5;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__3;

		internal void JKGHDCLCPHE(object a)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD((uint)_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, clothID, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
						_003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(clothID);
						_003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
						Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
						{
							Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
							LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
							{
								if (!_003C_003E4__this.GOHNBFGCOLL)
								{
									PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
								}
								_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
								_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
								_003C_003E4__this.ALDHCKCCMOP();
								LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
							});
						});
					}
				});
				_003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
					{
					}, Ease.InOutSine);
					_003C_003E4__this.KEFGOKLANDL(2);
				}));
			}, Ease.InOutSine);
			_003C_003E4__this.NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object x) =>
			{
				_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
				_003C_003E4__this.KEFGOKLANDL(3);
			}));
			_003C_003E4__this.KEFGOKLANDL(1);
		}

		internal void DLBCEAJKBMG(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
			_003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(clothID);
			_003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
				LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
				{
					if (!_003C_003E4__this.GOHNBFGCOLL)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
					}
					_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
					_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
					_003C_003E4__this.ALDHCKCCMOP();
					LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
				});
			});
		}

		internal void COMHGHBKEGO()
		{
			if (!_003C_003E4__this.GOHNBFGCOLL)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
			}
			_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
			_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
			_003C_003E4__this.ALDHCKCCMOP();
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
		}

		internal void NPADANODIIM()
		{
			Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD((uint)_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, clothID, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
					_003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(clothID);
					_003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
					Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(_003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
					{
						Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
						LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
						{
							if (!_003C_003E4__this.GOHNBFGCOLL)
							{
								PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
							}
							_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
							_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
							_003C_003E4__this.ALDHCKCCMOP();
							LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
						});
					});
				}
			});
			_003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
				{
				}, Ease.InOutSine);
				_003C_003E4__this.KEFGOKLANDL(2);
			}));
		}

		internal void GDLLGKJPAPI(PAKFDMOIIFN c)
		{
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
			{
				if (!_003C_003E4__this.GOHNBFGCOLL)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
				}
				_003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
				_003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
				_003C_003E4__this.ALDHCKCCMOP();
				LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
			});
		}

		public IBEIABOCCPG()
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

		internal void DBKLOHGMPKE(object x)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
			{
			}, Ease.InOutSine);
			_003C_003E4__this.KEFGOKLANDL(2);
		}

		internal void IOOKMODPDMK(object x)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
			_003C_003E4__this.KEFGOKLANDL(3);
		}
	}

	private NLLOAOELOLN IEMGPEGAELI;

	private List<OOEDOMCFFAM> KHAJFELGELA = new List<OOEDOMCFFAM>();

	private float HAKHMKADMOO;

	private EOICOPLMKAL HFFBNOLPGEK;

	private int HCFNMLPNLHF;

	private Dictionary<int, AJKNCHEJGEA> NAOBNCFFJJN = new Dictionary<int, AJKNCHEJGEA>();

	private int KDAAKOENDAD;

	private BBGLLGPHFPE POHCPLOPHAC;

	private bool ILLMEJIJDNE;

	private bool AFJIDCMKNMJ;

	private Dictionary<int, COPGLDBKJJM> IPBPPCJGPJN = new Dictionary<int, COPGLDBKJJM>();

	private uint KCGBHGKGMNA;

	private LDLDDKKCPLH AEMNBFLDPLA;

	private KHLHEMECDPM LIBJHDKCLGM;

	private uint KBNNPFBJMDN;

	private AJKNCHEJGEA EENMNGDMJFA;

	private Button NOMKMDPDIJP;

	private bool GOHNBFGCOLL = true;

	private bool PGGDDEJMINN;

	private bool HDLCPDJDIEG;

	private JDJKFDGCPJN GEFIEKLMCHL;

	private JDJKFDGCPJN CJHOKEMBKMF;

	private OHIHBBAEOBM EHFHBACJHIG;

	private FNHNMNFDBKA APMAENFCPAM;

	private List<KNMELKHLFEA> OKEDOONGAHA = new List<KNMELKHLFEA>();

	private List<AEBDAGHBAGO> MJCDNKLENED = new List<AEBDAGHBAGO>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController IGBLNABFKPG;

	private Button DDEOABANBJP;

	private Button KCEBIPCKHKI;

	private RectTransform OBOEPKHJEBJ;

	private ScrollListChild GPNOKACNJME;

	private Component AJJJEBPBKKH;

	private ScrollListChild JPLODOJPCBJ;

	private Component DDMMEIFCNNM;

	private Component ONMMHHADENJ;

	private RectTransform JEDCPFPIGPG;

	private Component EMEFIJFHKEM;

	private GFGridLayoutGroup DKOCJHNKGMP;

	private RectTransform NONMONDDHPL;

	private Animator KNLOEPNJDIK;

	private RectTransform KBGIIBCIKNJ;

	private GFButton FCBDAMELDGL;

	private RectTransform PKIICNJLGHL;

	private GFButton PLBJEPNIECL;

	private GFButton HNCECJCGPHD;

	private Animator BIDJKONIEIL;

	private Animator BGEDBKPHFGC;

	private Text ABPELBDGDDL;

	private Text GMDNGJAEOBJ;

	private GFButton GHDMDAPFCCB;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform AHLEIINEJOD;

	private Text GJDCICPAIFF;

	private Text NNPNNPCJLPJ;

	private RectTransform NGAHDLCHJLE;

	private Text PJOOPJLKHHJ;

	private GFButton DPKOLLJNHBE;

	private GFButton IKPDKCOKGCP;

	private RectTransform EFBGLJOAAEH;

	private RectTransform AIPBNCDFPMP;

	private Button GIFGKLIIEJM;

	private CanvasGroup KANJPLOIINH;

	private RectTransform NFJALKDPBCJ;

	private GFButton GFCBFNGJCAC;

	private Text NMCGJBOCGKI;

	private Text DBCDAMNOFEM;

	private ScrollListChild GNAPAAFLBIM;

	private HIDInputBindPage PLGIBIHDGON;

	private Button LAIGNKKEJBG;

	private Button DBHBFJCBPNJ;

	private ScrollListChild CLLEPEPAIFO;

	private Image IOOFCPOJJLG;

	private CanvasGroup PAKMKIAJCOH;

	private ScrollListChild MIOEHFINMMC;

	private ScrollListChild HHODPJANCCB;

	private ScrollListChild FPEANOALOHM;

	private RectTransform IFCOAHECJIF;

	public void FEFJMOMBBJF(uint DEEBIOFIEOO)
	{
		IBEIABOCCPG CS_0024_003C_003E8__locals18 = new IBEIABOCCPG();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.clothID = DEEBIOFIEOO;
		EHMDJBPDNHP();
		KNLOEPNJDIK.SetTrigger("FadeOut");
		NONMONDDHPL.gameObject.SetActive(value: false);
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(1);
		LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Before", () =>
		{
		});
		KEFGOKLANDL(1);
		KEFGOKLANDL(2);
		KEFGOKLANDL(3);
		NAOBNCFFJJN.set_Item(1, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.6f, (object a) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD((uint)CS_0024_003C_003E8__locals18._003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, CS_0024_003C_003E8__locals18.clothID, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
						CS_0024_003C_003E8__locals18._003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(CS_0024_003C_003E8__locals18.clothID);
						CS_0024_003C_003E8__locals18._003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
						Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(CS_0024_003C_003E8__locals18._003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
						{
							Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
							LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
							{
								if (!CS_0024_003C_003E8__locals18._003C_003E4__this.GOHNBFGCOLL)
								{
									PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
								}
								CS_0024_003C_003E8__locals18._003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
								CS_0024_003C_003E8__locals18._003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
								CS_0024_003C_003E8__locals18._003C_003E4__this.ALDHCKCCMOP();
								LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
							});
						});
					}
				});
				CS_0024_003C_003E8__locals18._003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
					{
					}, Ease.InOutSine);
					CS_0024_003C_003E8__locals18._003C_003E4__this.KEFGOKLANDL(2);
				}));
			}, Ease.InOutSine);
			CS_0024_003C_003E8__locals18._003C_003E4__this.NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object x) =>
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
				CS_0024_003C_003E8__locals18._003C_003E4__this.KEFGOKLANDL(3);
			}));
			CS_0024_003C_003E8__locals18._003C_003E4__this.KEFGOKLANDL(1);
		}));
	}

	private void KBLOCMDEMPE(GameObject PJIBLJBPEAO)
	{
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		uint gLMHFKJLMDP = HFFBNOLPGEK.OMPKIALFHKL;
		uint jACONMNICNN = oOEDOMCFFAM.IHCHOJFOAAJ;
		uint jFFCBKFJCGF = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(oOEDOMCFFAM.IHCHOJFOAAJ, 1u);
		Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(gLMHFKJLMDP, jACONMNICNN, jFFCBKFJCGF, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802806));
			}
		}, HNDLIBMKPFL: true);
	}

	[CompilerGenerated]
	private void KJAFPONNINA()
	{
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HFFBNOLPGEK.IHCHOJFOAAJ);
		if (dataById != null)
		{
			Singleton<NMNOFEHKGAE>.Instance.CBFJKKCOHHG(oOEDOMCFFAM.IHCHOJFOAAJ, dataById.FBCJAAKEGHB);
		}
	}

	public void GKIMLBAJPDC()
	{
		KHAJFELGELA.Clear();
		foreach (uint item in Singleton<CPEBOKAGMIK>.Instance.EJICDILLFFL((uint)HFFBNOLPGEK.IHCHOJFOAAJ))
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item);
			if (dataById != null && dataById.FLDHOOJKOOH == 2 && dataById.PIOBOGADHPF())
			{
				KHAJFELGELA.Add(dataById);
			}
		}
		KHAJFELGELA.Sort((OOEDOMCFFAM l, OOEDOMCFFAM r) => l.CJNEODFGAGP.CompareTo(r.CJNEODFGAGP));
		uint num = ((KCGBHGKGMNA != 0) ? KCGBHGKGMNA : HFFBNOLPGEK.BHPPBAAOGMK);
		for (int num2 = 0; num2 < KHAJFELGELA.Count; num2++)
		{
			if (KHAJFELGELA.get_Item(num2).IHCHOJFOAAJ == num)
			{
				HCFNMLPNLHF = num2;
				break;
			}
		}
	}

	public void CFHIPHDPNFF(int FBLOLLOFEGM)
	{
		if (FBLOLLOFEGM >= 0 && FBLOLLOFEGM < KHAJFELGELA.Count)
		{
			HCFNMLPNLHF = FBLOLLOFEGM;
			HNNADJGGBAD(HCFNMLPNLHF);
			NHGKGAFEIGB();
		}
	}

	[CompilerGenerated]
	private void FJFOIIANOHA()
	{
		DCGJDAHALFD();
	}

	private void ENJGFNHBCLJ()
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(KHAJFELGELA.get_Item(HCFNMLPNLHF).ICEADEAOIJM);
		if (lDLDDKKCPLH != null)
		{
			IJEJOMCEIAJ.NNHGDPLJMAL(lDLDDKKCPLH);
		}
	}

	public void ALDHCKCCMOP()
	{
		POHCPLOPHAC?.MNEMIAPDEKD();
	}

	private void OPNHAAMICGJ()
	{
		KBNNPFBJMDN = ((KBNNPFBJMDN == 0) ? LIBJHDKCLGM.LCHJEDDDPLP : 0u);
		HJIOHIEIMNE();
	}

	[CompilerGenerated]
	private void AHIIKAHKMOE(object MDLJCPCEJCM)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ <= -79)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Unknown opcode: 0xCE*/;
	}

	[CompilerGenerated]
	private void EAJDGEONMBD(GameObject MDLJCPCEJCM)
	{
		MHLBNNHMPOG(-1);
		ALDHCKCCMOP();
	}

	private void KCOOEMHDNNA(bool JMIBAFKJDJF)
	{
		GEFIEKLMCHL.PJFHEMCFMOC = JMIBAFKJDJF;
		CJHOKEMBKMF.PJFHEMCFMOC = JMIBAFKJDJF;
		APLONJLGGIF();
		HJIOHIEIMNE();
	}

	private void BLNAEEIPNAH()
	{
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		if (oOEDOMCFFAM.IHCHOJFOAAJ == HFFBNOLPGEK.BHPPBAAOGMK)
		{
			Singleton<CBKFICBBIIB>.Instance.PANCDFPLDCL(DFGFJDHNCMG: false, null, 0u);
			ANPJKHEHOBH.PNOFIBBOFJM pNOFIBBOFJM = new ANPJKHEHOBH.PNOFIBBOFJM(HFFBNOLPGEK, KHAJFELGELA.get_Item(HCFNMLPNLHF), Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lounge, GDIGKKFAEJP.LoungeModelManager);
			pNOFIBBOFJM.BHFMBDJADCM = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartChangePanel, pNOFIBBOFJM);
		}
		else
		{
			Singleton<CBKFICBBIIB>.Instance.PANCDFPLDCL(DFGFJDHNCMG: true, HFFBNOLPGEK, oOEDOMCFFAM.IHCHOJFOAAJ);
			HALLBGHNGHH(oOEDOMCFFAM.IHCHOJFOAAJ);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		DDEOABANBJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Change");
		KCEBIPCKHKI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TakeOff");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		GPNOKACNJME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SkinCard");
		AJJJEBPBKKH = EBPOFLJGDIC.GMBACJEEACH<Component>("mLoopGrid_List");
		JPLODOJPCBJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mRect_Content");
		DDMMEIFCNNM = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Icon1");
		ONMMHHADENJ = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Icon2");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		EMEFIJFHKEM = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollRect_List");
		DKOCJHNKGMP = EBPOFLJGDIC.GMBACJEEACH<GFGridLayoutGroup>("mLayoutGroup");
		NONMONDDHPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_SwitchArrow");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KBGIIBCIKNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Appearance");
		FCBDAMELDGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Appearance");
		PKIICNJLGHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Switch");
		PLBJEPNIECL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Money");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		BIDJKONIEIL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Money");
		BGEDBKPHFGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Cost");
		ABPELBDGDDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Money");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		AHLEIINEJOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Credit");
		GJDCICPAIFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Price");
		NNPNNPCJLPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BasePrice");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		PJOOPJLKHHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Locked");
		DPKOLLJNHBE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpDorm");
		IKPDKCOKGCP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpVideo");
		EFBGLJOAAEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Part");
		AIPBNCDFPMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_Part");
		GIFGKLIIEJM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_JumpToGet");
		KANJPLOIINH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpTop");
		NFJALKDPBCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BarginActivityInfo");
		GFCBFNGJCAC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_JumpToBarginActivity");
		NMCGJBOCGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BarginPrice");
		DBCDAMNOFEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BarginOriginPrice");
		GNAPAAFLBIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_DiscountTicket");
		PLGIBIHDGON = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_DormSkinChangePanel");
		LAIGNKKEJBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sync");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Dressed");
		CLLEPEPAIFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ComChrSelect");
		IOOFCPOJJLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBlack");
		PAKMKIAJCOH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgBlack");
		MIOEHFINMMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDiscount");
		HHODPJANCCB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkin");
		FPEANOALOHM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStore");
		IFCOAHECJIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpActivity");
	}

	public void KEFGOKLANDL(int JFDBEBMJNEE)
	{
		if (NAOBNCFFJJN.ContainsKey(JFDBEBMJNEE))
		{
			NAOBNCFFJJN.get_Item(JFDBEBMJNEE).OFCHJEBIIKP();
			NAOBNCFFJJN.Remove(JFDBEBMJNEE);
		}
	}

	private void BAKJLBOOAIM()
	{
		if (AEMNBFLDPLA == null || LIBJHDKCLGM == null)
		{
			return;
		}
		if (PCDLFIPIEOC.DINPLDJLGLK(AEMNBFLDPLA.IHCHOJFOAAJ) && AEMNBFLDPLA.NDNLKANMBJF().NNIGEIDJMFH == 2)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AEMNBFLDPLA.NDNLKANMBJF().EPAKHCCCINF);
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(279050), HOMJKCMHFCE.OEFJKLGKDEC(279051, ColorUtil.AddColorTag(dataById.LOFOELMBDBM.EFBNCCHMFCE, HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL))), (object NAPOICNDPCB) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)AEMNBFLDPLA.KMDJNEJNOAM);
			}, (object NAPOICNDPCB) =>
			{
				Singleton<OILGONAIODM>.Instance.GEFPKEPPIGD(AEMNBFLDPLA, () =>
				{
					if (KBNNPFBJMDN != 0)
					{
						DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(KHAJFELGELA.get_Item(HCFNMLPNLHF).IHCHOJFOAAJ, KBNNPFBJMDN)
						{
							JIKMHHMOFHD = CJHOKEMBKMF
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
					}
					else
					{
						Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(AEMNBFLDPLA.IHCHOJFOAAJ, (int BPHHALPPCME) =>
						{
							if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0005: Unknown opcode: 0xCC*/;
						}, GEFIEKLMCHL);
					}
				});
			}, (object _) =>
			{
			}, HOMJKCMHFCE.OEFJKLGKDEC(279053), HOMJKCMHFCE.OEFJKLGKDEC(279052));
			return;
		}
		if (EHFHBACJHIG != null && EHFHBACJHIG.PKHLELKHHIC != null && EHFHBACJHIG.PKHLELKHHIC.IHCHOJFOAAJ == AEMNBFLDPLA.IHCHOJFOAAJ && !AEMNBFLDPLA.ODNAMBKBKGN(GMALPIDMFKE.DiscountTicket))
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(106314), checked((object NAPOICNDPCB) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (uint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: stloc 55 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}));
			return;
		}
		if (!KNNEEFFOGOM.FMIPCCHJBDL(AEMNBFLDPLA.IHCHOJFOAAJ, out var NAFIFHCADIB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(NAFIFHCADIB);
			LMEEJILCIEE(null);
			return;
		}
		Singleton<OILGONAIODM>.Instance.GEFPKEPPIGD(AEMNBFLDPLA, () =>
		{
			if (KBNNPFBJMDN != 0)
			{
				DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(KHAJFELGELA.get_Item(HCFNMLPNLHF).IHCHOJFOAAJ, KBNNPFBJMDN)
				{
					JIKMHHMOFHD = CJHOKEMBKMF
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(AEMNBFLDPLA.IHCHOJFOAAJ, (int BPHHALPPCME) =>
				{
					if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0005: Unknown opcode: 0xCC*/;
				}, GEFIEKLMCHL);
			}
		});
	}

	protected override float JOAAKFCOFED()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	public void HALLBGHNGHH(uint DEEBIOFIEOO)
	{
		PBDNCLCNCOB CS_0024_003C_003E8__locals18 = new PBDNCLCNCOB();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.clothID = DEEBIOFIEOO;
		DLODMMBEMDK(NGADOECMJMP: false);
		LIFGEAPPCNK(LIGNLLAANKI: false);
		KNLOEPNJDIK.SetTrigger("FadeOut");
		NONMONDDHPL.gameObject.SetActive(value: false);
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(1);
		LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Before", () =>
		{
		});
		KEFGOKLANDL(1);
		KEFGOKLANDL(2);
		KEFGOKLANDL(3);
		NAOBNCFFJJN.set_Item(1, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.6f, (object a) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.GNMDMLHOAHH();
				CS_0024_003C_003E8__locals18._003C_003E4__this.HFFBNOLPGEK.OLHGCOAIJDH(CS_0024_003C_003E8__locals18.clothID);
				CS_0024_003C_003E8__locals18._003C_003E4__this.BJKJLDGBGOL(KBCMAKKEDCB: false);
				Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(CS_0024_003C_003E8__locals18._003C_003E4__this.HFFBNOLPGEK.IHCHOJFOAAJ, (PAKFDMOIIFN c) =>
				{
					Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(3);
					LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("After", () =>
					{
						CS_0024_003C_003E8__locals18._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
						CS_0024_003C_003E8__locals18._003C_003E4__this.LIFGEAPPCNK(LIGNLLAANKI: true);
						CS_0024_003C_003E8__locals18._003C_003E4__this.NONMONDDHPL.gameObject.SetActive(value: true);
						CS_0024_003C_003E8__locals18._003C_003E4__this.ALDHCKCCMOP();
						LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
						ANPJKHEHOBH.PNOFIBBOFJM lCHDHKPOFMB = new ANPJKHEHOBH.PNOFIBBOFJM(CS_0024_003C_003E8__locals18._003C_003E4__this.HFFBNOLPGEK, CS_0024_003C_003E8__locals18._003C_003E4__this.KHAJFELGELA.get_Item(CS_0024_003C_003E8__locals18._003C_003E4__this.HCFNMLPNLHF), Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM, ReplaceableModel.NCAMMDGGFNF.Dorm, ReplaceableModel.JGNODIPFEKB.Lounge, GDIGKKFAEJP.LoungeModelManager)
						{
							BHFMBDJADCM = true
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartChangePanel, lCHDHKPOFMB);
					});
				});
				CS_0024_003C_003E8__locals18._003C_003E4__this.NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
					{
					}, Ease.InOutSine);
					CS_0024_003C_003E8__locals18._003C_003E4__this.KEFGOKLANDL(2);
				}));
			}, Ease.InOutSine);
			CS_0024_003C_003E8__locals18._003C_003E4__this.NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object x) =>
			{
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
				CS_0024_003C_003E8__locals18._003C_003E4__this.KEFGOKLANDL(3);
			}));
			CS_0024_003C_003E8__locals18._003C_003E4__this.KEFGOKLANDL(1);
		}));
	}

	private void LMEEJILCIEE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIBHKKGJLFC();
		BLNADMDHGNK();
		HKCKGPICNPM(IBNEEGGFFAD: false);
	}

	private void CBFHIAIAGDP(GameObject ILBHDFODPJI)
	{
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		if (oOEDOMCFFAM != null)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)oOEDOMCFFAM.OOPANDENJAG);
		}
	}

	private void DMBFCHCCDFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KNLOEPNJDIK.SetTrigger("Switch_Out");
		FEICKKOMCGA(MCHCBNJDIDL: true, 0.5f);
	}

	[CompilerGenerated]
	private void IJNLBJOPOKL()
	{
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		Singleton<CBKFICBBIIB>.Instance.EOOODGEJEOF(oOEDOMCFFAM.AHIMLLJCLLP, oOEDOMCFFAM.IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: true);
	}

	public void HJOMJBKODMC()
	{
		MLMKNPCIAIB(MHLBHAGNBMO.ModelRemoved, DMBFCHCCDFK);
		MLMKNPCIAIB(MHLBHAGNBMO.ModelChanged, PMHPNGHHMKA);
		MLMKNPCIAIB(MHLBHAGNBMO.ChrSelectListState, AOPKEIBEJPB);
		MLMKNPCIAIB(MHLBHAGNBMO.ImmediateChangeClothes, JPKPCABECLI);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, PHDBCIJIEEO);
		Singleton<MessageSystemEx>.Instance.AddListener(1379u, LJPPFILAONI);
		Singleton<MessageSystemEx>.Instance.AddListener(1136u, JBGFNIKMEJL);
		Singleton<MessageSystemEx>.Instance.AddListener(1173u, LMEEJILCIEE);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (OMBLGEKENFA.interactable)
			{
				OMBLGEKENFA.interactable = false;
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormSkinChangePanel);
				Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			HAKHMKADMOO = 0f;
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
		};
		CPCHHGOFGPK.JPPFKIJODAG(DDEOABANBJP.gameObject, () =>
		{
			DCGJDAHALFD();
		});
		CPCHHGOFGPK.JPPFKIJODAG(KCEBIPCKHKI.gameObject, () =>
		{
			IKIIFMFLGAB();
		});
		CPCHHGOFGPK.JPPFKIJODAG(NOMKMDPDIJP.gameObject, () =>
		{
			BLNAEEIPNAH();
		});
		CPCHHGOFGPK.JPPFKIJODAG(FCBDAMELDGL.gameObject, () =>
		{
			ENJGFNHBCLJ();
		});
		CPCHHGOFGPK.JPPFKIJODAG(DPKOLLJNHBE.gameObject, () =>
		{
			OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
			Singleton<CBKFICBBIIB>.Instance.EOOODGEJEOF(oOEDOMCFFAM.AHIMLLJCLLP, oOEDOMCFFAM.IHCHOJFOAAJ);
			Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: true);
		});
		CPCHHGOFGPK.JPPFKIJODAG(IKPDKCOKGCP.gameObject, () =>
		{
			OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HFFBNOLPGEK.IHCHOJFOAAJ);
			if (dataById != null)
			{
				Singleton<NMNOFEHKGAE>.Instance.CBFJKKCOHHG(oOEDOMCFFAM.IHCHOJFOAAJ, dataById.FBCJAAKEGHB);
			}
		});
		CPCHHGOFGPK.JPPFKIJODAG(PLBJEPNIECL.gameObject, OPNHAAMICGJ);
		CPCHHGOFGPK.JPPFKIJODAG(HNCECJCGPHD.gameObject, OPNHAAMICGJ);
		CPCHHGOFGPK.JPPFKIJODAG(GHDMDAPFCCB.gameObject, BAKJLBOOAIM);
		MHCKECCEIAH.DCCGIKDBLPO(GIFGKLIIEJM).onClick = CBFHIAIAGDP;
		MHCKECCEIAH.DCCGIKDBLPO(GFCBFNGJCAC).onClick = HFFJACIJONK;
		MHCKECCEIAH.DCCGIKDBLPO(LAIGNKKEJBG).onClick = KBLOCMDEMPE;
		MHCKECCEIAH.DCCGIKDBLPO(DBHBFJCBPNJ).onClick = BPPKENDANFL;
		IGBLNABFKPG.DIHJNMIPNJM += DIHJNMIPNJM;
		MHCKECCEIAH.DCCGIKDBLPO(POHCPLOPHAC.DHMMAECJJPA.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			MHLBNNHMPOG(-1);
			ALDHCKCCMOP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(POHCPLOPHAC.KHOEHFIDBCE.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			MHLBNNHMPOG(1);
			ALDHCKCCMOP();
		};
		POHCPLOPHAC.EINGKOKPMLD(() => HCFNMLPNLHF > 0);
		POHCPLOPHAC.OCLLDACDFED(() => HCFNMLPNLHF < KDAAKOENDAD);
		CPABNECANMF(KeyCode.Escape, OMBLGEKENFA);
	}

	[CompilerGenerated]
	private void BJAJCNBKJLK(int BPHHALPPCME)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xCC*/;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LoungeHelper.OKCIGDAPKMO.isDebug = false;
		HKCKGPICNPM(IBNEEGGFFAD: false);
	}

	private void KPLJEFKLCHA()
	{
		if (IEMGPEGAELI == null)
		{
			IEMGPEGAELI = new NLLOAOELOLN(CLLEPEPAIFO.GHHMGPGKEBD());
		}
		IEMGPEGAELI.JMLBIHFIGJC();
		IEMGPEGAELI.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	private void PMHPNGHHMKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<CBKFICBBIIB>.Instance.JODKNCIENOE = true;
		ILLMEJIJDNE = true;
		CIBHKKGJLFC();
		BLNADMDHGNK();
		LoungeHelper.OKCIGDAPKMO.isDebug = false;
		HKCKGPICNPM(IBNEEGGFFAD: false);
		KNLOEPNJDIK.SetTrigger("Switch_In");
		FEICKKOMCGA(MCHCBNJDIDL: false, 0.5f);
	}

	[CompilerGenerated]
	private void NFDFFEIMNEH()
	{
		BLNAEEIPNAH();
	}

	protected override float GOHGCLHMAKJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	[CompilerGenerated]
	private void POAPLDELOFH(object MDLJCPCEJCM)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ <= -79)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Unknown opcode: 0xCE*/;
	}

	public void IKIIFMFLGAB()
	{
		if (Singleton<CBKFICBBIIB>.Instance.JIGEKCDAPMG(HFFBNOLPGEK.OMPKIALFHKL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(902061));
			return;
		}
		LIFGEAPPCNK(LIGNLLAANKI: false);
		FEFJMOMBBJF(0u);
	}

	[CompilerGenerated]
	private void OFJOIDNNIML(GameObject MDLJCPCEJCM)
	{
		MHLBNNHMPOG(1);
		ALDHCKCCMOP();
	}

	private void BLNADMDHGNK()
	{
		if (Singleton<CBKFICBBIIB>.Instance.PDPKLBOKENI)
		{
			Singleton<CBKFICBBIIB>.Instance.HPJMPCCACBG();
		}
		if (Singleton<CBKFICBBIIB>.Instance.JODKNCIENOE)
		{
			Singleton<CBKFICBBIIB>.Instance.JODKNCIENOE = false;
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.CGCJAJOBDBP();
		}
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = false;
		BJKJLDGBGOL(KBCMAKKEDCB: false, GGOAIPJMOHC: true);
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
		OMODPDLPGIE();
		if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ != null)
		{
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
			return;
		}
		EENMNGDMJFA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object MDLJCPCEJCM) =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ <= -79)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Unknown opcode: 0xCE*/;
		}, null, 10);
	}

	private void AOPKEIBEJPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HDLCPDJDIEG = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		KBGIIBCIKNJ.KJKHOEOBEPE(!HDLCPDJDIEG && KHAJFELGELA.Count > 0);
		IFCOAHECJIF.KJKHOEOBEPE(!HDLCPDJDIEG && KHAJFELGELA.Count > 0);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<IMKEPHDNLPG>.Instance.EMIKJBACGNA(JLDANEKNAAH: true);
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void FNPHLHBNPDG()
	{
		if (KBNNPFBJMDN != 0)
		{
			DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(KHAJFELGELA.get_Item(HCFNMLPNLHF).IHCHOJFOAAJ, KBNNPFBJMDN)
			{
				JIKMHHMOFHD = CJHOKEMBKMF
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
			return;
		}
		Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(AEMNBFLDPLA.IHCHOJFOAAJ, (int BPHHALPPCME) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xCC*/;
		}, GEFIEKLMCHL);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF)
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
			Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH()?.IEHELNOGDLE(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
		}
	}

	[CompilerGenerated]
	private void OBEMHLFEFJB(int BPHHALPPCME)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xCC*/;
	}

	public void HKCKGPICNPM(bool IBNEEGGFFAD)
	{
		CHMBEHKCGJE(HCFNMLPNLHF, IBNEEGGFFAD);
		NHGKGAFEIGB();
	}

	[CompilerGenerated]
	private bool OKKDOHMGGDG()
	{
		return HCFNMLPNLHF < KDAAKOENDAD;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void ADFPHGCEOIA(IINIOMANNOH BAEIAAKFLBN)
	{
		KNMELKHLFEA kNMELKHLFEA = new KNMELKHLFEA(FPEANOALOHM.JBJILGPFMHJ());
		kNMELKHLFEA.PKBKGFGNFBL(BAEIAAKFLBN);
		OKEDOONGAHA.Add(kNMELKHLFEA);
	}

	private void APLONJLGGIF()
	{
		PKIICNJLGHL.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ && GEFIEKLMCHL.NCKMBNOAKOC);
		GHDMDAPFCCB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		PLBJEPNIECL.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ && GEFIEKLMCHL.NCKMBNOAKOC);
		if (GEFIEKLMCHL.CFACBHFGIJJ && GEFIEKLMCHL.NCKMBNOAKOC)
		{
			ABPELBDGDDL.text = GEFIEKLMCHL.EHEDKCFBMOH;
			ABPELBDGDDL.color = (GEFIEKLMCHL.FPBDBBMMKPM ? IJEJOMCEIAJ.CJMOIHGINBA : Color.white);
		}
		GMDNGJAEOBJ.text = CJHOKEMBKMF.EKOENOGDBJP;
		GMDNGJAEOBJ.color = (CJHOKEMBKMF.FPBDBBMMKPM ? IJEJOMCEIAJ.CJMOIHGINBA : Color.white);
	}

	public void BJKJLDGBGOL(bool KBCMAKKEDCB, bool GGOAIPJMOHC = false)
	{
		IGBLNABFKPG.NDHGHLJMJKB = KHAJFELGELA.Count;
		IGBLNABFKPG.OOBMAFNFHCM();
		AJNFKNKPKJG();
		IEMGPEGAELI.BBAHFHJFANH();
	}

	public GEKNBHNLPFP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			object[] array = BLBAOLKJKLI.CEGOMBCLFEM as object[];
			if (array.Length != 0)
			{
				HFFBNOLPGEK = array[0] as EOICOPLMKAL;
			}
			if (array.Length > 1)
			{
				KCGBHGKGMNA = (uint)array[1];
			}
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BJKJLDGBGOL(KBCMAKKEDCB: false);
	}

	private void EHMDJBPDNHP()
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
	}

	[CompilerGenerated]
	private void LBAEJNJDAAL()
	{
		if (KBNNPFBJMDN != 0)
		{
			DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(KHAJFELGELA.get_Item(HCFNMLPNLHF).IHCHOJFOAAJ, KBNNPFBJMDN)
			{
				JIKMHHMOFHD = CJHOKEMBKMF
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
			return;
		}
		Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(AEMNBFLDPLA.IHCHOJFOAAJ, (int BPHHALPPCME) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xCC*/;
		}, GEFIEKLMCHL);
	}

	[CompilerGenerated]
	private void EDBHAFKELDE(GameObject MDLJCPCEJCM)
	{
		HAKHMKADMOO = 0f;
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
	}

	public void DCGJDAHALFD()
	{
		if (Singleton<CBKFICBBIIB>.Instance.JIGEKCDAPMG(HFFBNOLPGEK.OMPKIALFHKL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(902061));
			return;
		}
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		if (oOEDOMCFFAM == null)
		{
			return;
		}
		Singleton<CPEBOKAGMIK>.Instance.LANGNMAKJLE(oOEDOMCFFAM.IHCHOJFOAAJ);
		LIFGEAPPCNK(LIGNLLAANKI: false);
		FEFJMOMBBJF(oOEDOMCFFAM.IHCHOJFOAAJ);
		if (!GOHNBFGCOLL || !DBHBFJCBPNJ.IsActive())
		{
			return;
		}
		PGGDDEJMINN = GOHNBFGCOLL;
		uint gLMHFKJLMDP = HFFBNOLPGEK.OMPKIALFHKL;
		uint jACONMNICNN = oOEDOMCFFAM.IHCHOJFOAAJ;
		uint jFFCBKFJCGF = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(oOEDOMCFFAM.IHCHOJFOAAJ, 1u);
		Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(gLMHFKJLMDP, jACONMNICNN, jFFCBKFJCGF, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				PGGDDEJMINN = false;
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802807));
			}
		}, HNDLIBMKPFL: true);
	}

	private void OHDBPCJBJIA(OPJOLOFPLIJ PAPJDGEPNMB, OOEDOMCFFAM OKOHJMONMDH)
	{
		switch (PAPJDGEPNMB)
		{
		case OPJOLOFPLIJ.DefaultUnlock:
			HNPDKPBBNJF.EJIOKCJNFOL(DDEOABANBJP, JLDANEKNAAH: true);
			break;
		case OPJOLOFPLIJ.UnlockTips:
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJOOPJLKHHJ.text = OKOHJMONMDH.FCLBPDKILHA.EFBNCCHMFCE;
			break;
		case OPJOLOFPLIJ.Purchase:
		{
			LIBJHDKCLGM = LKPKEOCIFAI.GFPDNAOJING.GetDataById(OKOHJMONMDH.ICEADEAOIJM);
			AEMNBFLDPLA = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(OKOHJMONMDH.ICEADEAOIJM);
			if (AEMNBFLDPLA == null || !AEMNBFLDPLA.AOJLKMGGJCD())
			{
				break;
			}
			GEFIEKLMCHL = AEMNBFLDPLA.BPPHBOBFPNJ(2);
			CJHOKEMBKMF = AEMNBFLDPLA.BPPHBOBFPNJ(1);
			if (CJHOKEMBKMF.CFACBHFGIJJ && CJHOKEMBKMF.NCKMBNOAKOC)
			{
				JDJKFDGCPJN cJHOKEMBKMF = CJHOKEMBKMF;
				JDJKFDGCPJN gEFIEKLMCHL = GEFIEKLMCHL;
				GEFIEKLMCHL = cJHOKEMBKMF;
				CJHOKEMBKMF = gEFIEKLMCHL;
			}
			GMALPIDMFKE gMALPIDMFKE = AEMNBFLDPLA.KFLGEBPKECI();
			EHFHBACJHIG?.PKBKGFGNFBL(null);
			if (gMALPIDMFKE == GMALPIDMFKE.DiscountTicket)
			{
				GNAPAAFLBIM.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (EHFHBACJHIG == null)
				{
					EHFHBACJHIG = new OHIHBBAEOBM(GNAPAAFLBIM.JBJILGPFMHJ());
					EHFHBACJHIG.AKOHACININD(KCOOEMHDNNA);
				}
				EHFHBACJHIG.PKBKGFGNFBL(AEMNBFLDPLA);
				EHFHBACJHIG.NKKEJDKGIKJ(BBIDFCCAKMM: true);
				GEFIEKLMCHL.PJFHEMCFMOC = true;
				CJHOKEMBKMF.PJFHEMCFMOC = true;
			}
			else
			{
				KCOOEMHDNNA(JMIBAFKJDJF: false);
			}
			APLONJLGGIF();
			KBNNPFBJMDN = ((GEFIEKLMCHL.CFACBHFGIJJ && GEFIEKLMCHL.NCKMBNOAKOC) ? GEFIEKLMCHL.ODKBAMLOAGJ : CJHOKEMBKMF.ODKBAMLOAGJ);
			HJIOHIEIMNE();
			break;
		}
		case OPJOLOFPLIJ.JumpTo:
			HNPDKPBBNJF.EJIOKCJNFOL(GIFGKLIIEJM.transform.parent, JLDANEKNAAH: true);
			break;
		case OPJOLOFPLIJ.SkinBargainActivity:
		{
			uint lBDGPDDJFGL = OKOHJMONMDH.ICEADEAOIJM;
			uint num = Singleton<GAGOEMAOEOB>.Instance.AJGCCJJMBOE(lBDGPDDJFGL);
			uint num2 = Singleton<GAGOEMAOEOB>.Instance.GBDPLFKJECP(lBDGPDDJFGL);
			NFJALKDPBCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			NMCGJBOCGKI.text = num.ToString();
			if (num < num2)
			{
				DBCDAMNOFEM.text = num2.ToString();
				DBCDAMNOFEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				DBCDAMNOFEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			break;
		}
		}
	}

	[CompilerGenerated]
	private bool HDFDICANAJP()
	{
		return HCFNMLPNLHF > 0;
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE, bool IBNEEGGFFAD)
	{
		if (JFDBEBMJNEE >= 0)
		{
			IGBLNABFKPG.CHMBEHKCGJE(JFDBEBMJNEE, IBNEEGGFFAD);
		}
	}

	private void HFFJACIJONK(GameObject ILBHDFODPJI)
	{
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)oOEDOMCFFAM.OOPANDENJAG);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KPLJEFKLCHA();
		CIBHKKGJLFC();
		HJOMJBKODMC();
		ALDHCKCCMOP();
	}

	private void NHGKGAFEIGB()
	{
		if (HCFNMLPNLHF < 0 || HCFNMLPNLHF >= KHAJFELGELA.Count)
		{
			KMFBFIEFJHC();
			return;
		}
		uint lBDGPDDJFGL = KHAJFELGELA.get_Item(HCFNMLPNLHF).ICEADEAOIJM;
		if (APMAENFCPAM != null)
		{
			APMAENFCPAM.MHEEICBDOEE();
			APMAENFCPAM = null;
			MIOEHFINMMC.PNIJEOPHBEE();
		}
		APMAENFCPAM = DCDJCCPBKBP.NNHEADHLJIP(lBDGPDDJFGL, MIOEHFINMMC);
		MIOEHFINMMC.KJKHOEOBEPE(APMAENFCPAM != null);
		HHODPJANCCB.KJKHOEOBEPE(JLDANEKNAAH: false);
		FPEANOALOHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMFBFIEFJHC();
		List<IINIOMANNOH> list = DCDJCCPBKBP.APHPOELCJHK(lBDGPDDJFGL, 1u);
		for (int i = 0; i < list.Count; i++)
		{
			IINIOMANNOH iINIOMANNOH = list.get_Item(i);
			if (iINIOMANNOH.ALMFHFHDLOH == 2)
			{
				LKACHNKIIOB(iINIOMANNOH);
			}
			else if (iINIOMANNOH.ALMFHFHDLOH == 3)
			{
				ADFPHGCEOIA(iINIOMANNOH);
			}
		}
		HHODPJANCCB.KJKHOEOBEPE(MJCDNKLENED.Count > 0);
		FPEANOALOHM.KJKHOEOBEPE(OKEDOONGAHA.Count > 0);
	}

	private void JPKPCABECLI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AFJIDCMKNMJ = true;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BJKJLDGBGOL(KBCMAKKEDCB: false);
		Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: true);
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.CGCJAJOBDBP();
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
		OMODPDLPGIE();
		if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ != null)
		{
			LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
		}
		else
		{
			EENMNGDMJFA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object MDLJCPCEJCM) =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				if ((int)/*Error near IL_0004: Stack underflow*/ <= -79)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000b: Unknown opcode: 0xCE*/;
			}, null, 10);
		}
		if (AFJIDCMKNMJ)
		{
			DCGJDAHALFD();
			AFJIDCMKNMJ = false;
		}
	}

	private void JBGFNIKMEJL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NHGKGAFEIGB();
	}

	private void LJPPFILAONI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: stloc 55 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void PHDBCIJIEEO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BJKJLDGBGOL(KBCMAKKEDCB: false, GGOAIPJMOHC: true);
		LIFGEAPPCNK(LIGNLLAANKI: true);
		NONMONDDHPL.gameObject.SetActive(value: true);
		ALDHCKCCMOP();
		Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(2);
		LoungeHelper.JPDJAOLLJPE.KLEKJGFGOGD("Idle");
	}

	public void GNIFFODEJIG(LoopGridViewItem FJBGLHBOJJI)
	{
		COPGLDBKJJM iMBDBDFDNLH = new COPGLDBKJJM(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OMODPDLPGIE()
	{
		if (EENMNGDMJFA != null)
		{
			EENMNGDMJFA.OFCHJEBIIKP();
			EENMNGDMJFA = null;
		}
	}

	private void HJIOHIEIMNE()
	{
		PLBJEPNIECL.interactable = KBNNPFBJMDN != 0;
		HNCECJCGPHD.interactable = KBNNPFBJMDN == 0;
		BIDJKONIEIL.SetTrigger((KBNNPFBJMDN == 0) ? "Disabled" : "Normal");
		BGEDBKPHFGC.SetTrigger((KBNNPFBJMDN == 0) ? "Normal" : "Disabled");
		AHLEIINEJOD.KJKHOEOBEPE(KBNNPFBJMDN != 0);
		NNPNNPCJLPJ.KJKHOEOBEPE((KBNNPFBJMDN == 0 && GEFIEKLMCHL.FPBDBBMMKPM) || (KBNNPFBJMDN != 0 && CJHOKEMBKMF.FPBDBBMMKPM));
		if (KBNNPFBJMDN == 0)
		{
			GJDCICPAIFF.text = GEFIEKLMCHL.EHEDKCFBMOH;
		}
		else
		{
			GJDCICPAIFF.text = CJHOKEMBKMF.EKOENOGDBJP;
		}
		NNPNNPCJLPJ.text = ((KBNNPFBJMDN == 0) ? GEFIEKLMCHL.PBLEOLLEPFM : CJHOKEMBKMF.PBLEOLLEPFM);
		GJDCICPAIFF.color = ((KBNNPFBJMDN != 0 && BNGMAKOMKFF.DLLEKFKKMOH < CJHOKEMBKMF.EPGNAMCNAKN) ? OGHFECDKBND.PKGCJACBLPD : OGHFECDKBND.IMGCEMFKKDC);
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		JEDKHCDDKKP CS_0024_003C_003E8__locals8 = new JEDKHCDDKKP();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.index = JFDBEBMJNEE;
		OOEDOMCFFAM oKOHJMONMDH = KHAJFELGELA.get_Item(CS_0024_003C_003E8__locals8.index);
		COPGLDBKJJM cOPGLDBKJJM = (COPGLDBKJJM)FDMMKGKDJHI.DMLAAAJAFLL;
		if (!IPBPPCJGPJN.ContainsKey(CS_0024_003C_003E8__locals8.index))
		{
			IPBPPCJGPJN.Add(CS_0024_003C_003E8__locals8.index, cOPGLDBKJJM);
		}
		cOPGLDBKJJM.PKBKGFGNFBL(HFFBNOLPGEK, oKOHJMONMDH, () =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals8.index);
		});
		if (HCFNMLPNLHF == CS_0024_003C_003E8__locals8.index)
		{
			cOPGLDBKJJM.MLOGMAKDOEA();
		}
		else
		{
			cOPGLDBKJJM.IGHBHNGFACP();
		}
		cOPGLDBKJJM.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void IPBEICJKJFB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PGGDDEJMINN = false;
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802807));
		}
	}

	public void KIAHKHEHJMG()
	{
		OBOEPKHJEBJ.gameObject.SetActive(value: true);
		IGBLNABFKPG.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void KGOOGNIKDGH()
	{
		IKIIFMFLGAB();
	}

	[CompilerGenerated]
	private void GMDADOAPFFM()
	{
		ENJGFNHBCLJ();
	}

	public void MHLBNNHMPOG(int NLICIHAFMDA)
	{
		HCFNMLPNLHF += NLICIHAFMDA;
		if (HCFNMLPNLHF < 0)
		{
			HCFNMLPNLHF = 0;
		}
		if (HCFNMLPNLHF > KDAAKOENDAD)
		{
			HCFNMLPNLHF = KDAAKOENDAD;
		}
		CFHIPHDPNFF(HCFNMLPNLHF);
	}

	private void BPPKENDANFL(GameObject PJIBLJBPEAO)
	{
		HDABJBHJGEN(!GOHNBFGCOLL);
	}

	private void FEICKKOMCGA(bool MCHCBNJDIDL, float LMPKNNDBFFF, Action JJKNCOLEFOO = null)
	{
		IFHJECLCMNP CS_0024_003C_003E8__locals5 = new IFHJECLCMNP();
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

	public void CIBHKKGJLFC()
	{
		HAKHMKADMOO = 0.01f;
		HCFNMLPNLHF = 0;
		HFFBNOLPGEK = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		GOHNBFGCOLL = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(HFFBNOLPGEK.OMPKIALFHKL) != null;
		GKIMLBAJPDC();
		if (!Singleton<CBKFICBBIIB>.Instance.PDPKLBOKENI)
		{
			Singleton<CBKFICBBIIB>.Instance.HPJMPCCACBG();
		}
		NOMKMDPDIJP = AIPBNCDFPMP.GetComponent<UIContainer>().BAELAHFIHKD();
		OMBLGEKENFA.interactable = true;
		KDAAKOENDAD = KHAJFELGELA.Count - 1;
		POHCPLOPHAC = new BBGLLGPHFPE(NONMONDDHPL.transform);
		POHCPLOPHAC.MNEMIAPDEKD();
		IGBLNABFKPG.FNDPOPNPFMI = GNIFFODEJIG;
		IGBLNABFKPG.PLPAJEHLGFB = IBKHNIKNMJB;
		LIFGEAPPCNK(LIGNLLAANKI: true);
		if (KHAJFELGELA.Count <= 0)
		{
			KIAHKHEHJMG();
			return;
		}
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		IGBLNABFKPG.gameObject.SetActive(value: true);
		NONMONDDHPL.gameObject.SetActive(KHAJFELGELA.Count > 1);
		LAIGNKKEJBG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		DBHBFJCBPNJ.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		AEJKHIPKDNJ.KJKHOEOBEPE(KHAJFELGELA.Count > 0);
	}

	private void HDABJBHJGEN(bool GHKBODMCNCP)
	{
		GOHNBFGCOLL = GHKBODMCNCP;
		LuaBindingNew componentInChildren = DBHBFJCBPNJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		RectTransform aAKDAINNPBB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		Text text = componentInChildren.GMBACJEEACH<Text>("mText_TextName");
		aAKDAINNPBB.KJKHOEOBEPE(GOHNBFGCOLL);
		text.text = HOMJKCMHFCE.OEFJKLGKDEC(802805);
	}

	private void AJNFKNKPKJG()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(DDEOABANBJP, JLDANEKNAAH: false);
		HNPDKPBBNJF.BOCNBCKMHOI(EFBGLJOAAEH, ECACABAAFDJ: true);
		HNPDKPBBNJF.EJIOKCJNFOL(NOMKMDPDIJP, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(KCEBIPCKHKI, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(GHDMDAPFCCB.transform.parent, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(GIFGKLIIEJM.transform.parent, JLDANEKNAAH: false);
		HNPDKPBBNJF.BOCNBCKMHOI(NFJALKDPBCJ, ECACABAAFDJ: false);
		GNAPAAFLBIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBHBFJCBPNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (KHAJFELGELA.Count <= 0)
		{
			PKIICNJLGHL.KJKHOEOBEPE(JLDANEKNAAH: false);
			KBGIIBCIKNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		KBGIIBCIKNJ.KJKHOEOBEPE(!HDLCPDJDIEG);
		if (HCFNMLPNLHF >= KHAJFELGELA.Count)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(DDEOABANBJP, JLDANEKNAAH: true);
			return;
		}
		LIBJHDKCLGM = null;
		AEMNBFLDPLA = null;
		PKIICNJLGHL.KJKHOEOBEPE(JLDANEKNAAH: false);
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		bool flag = oOEDOMCFFAM.IHCHOJFOAAJ == HFFBNOLPGEK.BHPPBAAOGMK;
		bool flag2 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(oOEDOMCFFAM.IHCHOJFOAAJ);
		if (flag)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(KCEBIPCKHKI, JLDANEKNAAH: true);
			if (Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(HFFBNOLPGEK.OMPKIALFHKL) != null)
			{
				(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(HFFBNOLPGEK.OMPKIALFHKL);
				uint num = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(oOEDOMCFFAM.IHCHOJFOAAJ, 1u);
				if (!PGGDDEJMINN)
				{
					LAIGNKKEJBG.GetComponent<UITemplate>().Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(802805);
					LAIGNKKEJBG.KJKHOEOBEPE(tuple.Item1 != oOEDOMCFFAM.IHCHOJFOAAJ || tuple.Item2 != num);
				}
			}
		}
		else if (flag2)
		{
			HNPDKPBBNJF.EJIOKCJNFOL(DDEOABANBJP, JLDANEKNAAH: true);
			if (Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(HFFBNOLPGEK.OMPKIALFHKL) != null)
			{
				(uint, uint) tuple2 = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(HFFBNOLPGEK.OMPKIALFHKL);
				uint num2 = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(oOEDOMCFFAM.IHCHOJFOAAJ, 1u);
				DBHBFJCBPNJ.KJKHOEOBEPE(tuple2.Item1 != oOEDOMCFFAM.IHCHOJFOAAJ || tuple2.Item2 != num2);
				HDABJBHJGEN(tuple2.Item1 != oOEDOMCFFAM.IHCHOJFOAAJ || tuple2.Item2 != num2);
			}
		}
		else
		{
			OHDBPCJBJIA(FPPNJLAHMNC.DKHJPPIBPFM(oOEDOMCFFAM), oOEDOMCFFAM);
		}
		FCBDAMELDGL.transform.parent.KJKHOEOBEPE(oOEDOMCFFAM.DAKIMHLPEDM.Count > 0);
		DPKOLLJNHBE.transform.parent.KJKHOEOBEPE(!flag2 && oOEDOMCFFAM.FLDHOOJKOOH != 1 && oOEDOMCFFAM.DHDIDCIBCCN != 0);
		IKPDKCOKGCP.transform.parent.KJKHOEOBEPE(oOEDOMCFFAM.FLDHOOJKOOH != 1 && oOEDOMCFFAM.KKGGKKJLEFG >= 5);
		if (Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(oOEDOMCFFAM))
		{
			HNPDKPBBNJF.EJIOKCJNFOL(NOMKMDPDIJP, JLDANEKNAAH: true);
			if (flag2 & flag)
			{
				AIPBNCDFPMP.GetComponent<UIContainer>().MHLFEFBFICI(520007u);
			}
			else
			{
				AIPBNCDFPMP.GetComponent<UIContainer>().MHLFEFBFICI(520006u);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KCGBHGKGMNA = 0u;
		OMODPDLPGIE();
		IPBPPCJGPJN.Clear();
		HBOFFMCBFLO(KeyCode.Escape);
		LoungeHelper.OKCIGDAPKMO.isDebug = true;
		LIFGEAPPCNK(LIGNLLAANKI: true);
		Singleton<IMKEPHDNLPG>.Instance.EMIKJBACGNA(JLDANEKNAAH: false);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, PHDBCIJIEEO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1379u, LJPPFILAONI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1136u, JBGFNIKMEJL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1173u, LMEEJILCIEE);
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 2310)
		{
			Singleton<CBKFICBBIIB>.Instance.GJNCGEKHEFP = true;
		}
		foreach (int item in NAOBNCFFJJN.Keys.ToList())
		{
			KEFGOKLANDL(item);
		}
		if (Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF || Singleton<CBKFICBBIIB>.Instance.PDPKLBOKENI)
		{
			Singleton<CBKFICBBIIB>.Instance.PDPKLBOKENI = false;
		}
		else
		{
			if (Singleton<CBKFICBBIIB>.Instance.KFLLADBDNCA() == Singleton<CBKFICBBIIB>.Instance.MHEAOAACHEJ() && !ILLMEJIJDNE)
			{
				LoungeHelper.OKCIGDAPKMO.CameraPreObj.GGMNBFIBBAL();
			}
			else
			{
				Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
				Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
				LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
			}
			LoungeHelper.JPDJAOLLJPE.BPCEFNCMEFE();
		}
		IGBLNABFKPG.DIHJNMIPNJM -= DIHJNMIPNJM;
		if (EHFHBACJHIG != null)
		{
			EHFHBACJHIG.MHEEICBDOEE();
			GNAPAAFLBIM.HPHCNHJIOMP(EHFHBACJHIG.IIOABMACGMK);
			EHFHBACJHIG = null;
		}
	}

	private void BOCNBCKMHOI(GameObject BPNAMLNEDMJ, bool JLDANEKNAAH)
	{
		if (BPNAMLNEDMJ != null)
		{
			BPNAMLNEDMJ.SetActive(JLDANEKNAAH);
		}
	}

	[CompilerGenerated]
	private void PJPFBAECPEO(object NAPOICNDPCB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: stloc 55 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void LKACHNKIIOB(IINIOMANNOH BAEIAAKFLBN)
	{
		AEBDAGHBAGO aEBDAGHBAGO = new AEBDAGHBAGO(HHODPJANCCB.JBJILGPFMHJ());
		aEBDAGHBAGO.PKBKGFGNFBL(BAEIAAKFLBN);
		MJCDNKLENED.Add(aEBDAGHBAGO);
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL)
	{
		float num = IGBLNABFKPG.PMJBFFBCHJI;
		if (num < 0f)
		{
			num = 0f;
		}
		else if (num > 1f)
		{
			num = 1f;
		}
		int num2 = Mathf.FloorToInt(num * IGBLNABFKPG.NGKDJOAJPGD.sizeDelta.x / (DKOCJHNKGMP.spacing.x + 174f) + 0.5f) + 1;
		num2--;
		if (num2 > KDAAKOENDAD)
		{
			num2 = KDAAKOENDAD - 1;
		}
		if (num2 < 0)
		{
			num2 = 0;
		}
		CFHIPHDPNFF(num2);
		ALDHCKCCMOP();
	}

	private void LIFGEAPPCNK(bool LIGNLLAANKI)
	{
		DLODMMBEMDK(LIGNLLAANKI);
		DDEOABANBJP.interactable = LIGNLLAANKI;
		KCEBIPCKHKI.interactable = LIGNLLAANKI;
		KANJPLOIINH.interactable = LIGNLLAANKI;
		NOMKMDPDIJP.interactable = LIGNLLAANKI;
		GHDMDAPFCCB.interactable = LIGNLLAANKI;
		FCBDAMELDGL.interactable = LIGNLLAANKI;
		IKPDKCOKGCP.interactable = LIGNLLAANKI;
		DBHBFJCBPNJ.interactable = LIGNLLAANKI;
		LAIGNKKEJBG.interactable = LIGNLLAANKI;
		GIFGKLIIEJM.interactable = LIGNLLAANKI;
		IEMGPEGAELI.GHFBIPNAGJM(LIGNLLAANKI);
		IFCOAHECJIF.GetComponent<CanvasGroup>().blocksRaycasts = LIGNLLAANKI;
		if (LIGNLLAANKI)
		{
			PLGIBIHDGON.JHPBPHNNDNB();
			EBPOFLJGDIC.GPOJEDNBGIM(KBGIIBCIKNJ);
		}
		else
		{
			PLGIBIHDGON.ILLIIPANEOH();
			EBPOFLJGDIC.BKHIIOLAPEG(KBGIIBCIKNJ);
		}
		if (LIGNLLAANKI)
		{
			KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, MAOEINAPANH);
		}
		else
		{
			KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		}
	}

	[CompilerGenerated]
	private void BLLBAKBBPCE(GameObject MDLJCPCEJCM)
	{
		if (OMBLGEKENFA.interactable)
		{
			OMBLGEKENFA.interactable = false;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormSkinChangePanel);
			Singleton<CBKFICBBIIB>.Instance.PJNEALHHFCE(-1);
		}
	}

	[CompilerGenerated]
	private void GOBGFGOOPCG(object NAPOICNDPCB)
	{
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)AEMNBFLDPLA.KMDJNEJNOAM);
	}

	[CompilerGenerated]
	private void DMLCJAOLINF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			LAIGNKKEJBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802806));
		}
	}

	[CompilerGenerated]
	private void GDCMHBPODCJ(object NAPOICNDPCB)
	{
		Singleton<OILGONAIODM>.Instance.GEFPKEPPIGD(AEMNBFLDPLA, () =>
		{
			if (KBNNPFBJMDN != 0)
			{
				DPAHFGLAJGK.KMCOJAJKKKK lCHDHKPOFMB = new DPAHFGLAJGK.KMCOJAJKKKK(KHAJFELGELA.get_Item(HCFNMLPNLHF).IHCHOJFOAAJ, KBNNPFBJMDN)
				{
					JIKMHHMOFHD = CJHOKEMBKMF
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, lCHDHKPOFMB);
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL(AEMNBFLDPLA.IHCHOJFOAAJ, (int BPHHALPPCME) =>
				{
					if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0005: Unknown opcode: 0xCC*/;
				}, GEFIEKLMCHL);
			}
		});
	}

	private void KMFBFIEFJHC()
	{
		for (int i = 0; i < MJCDNKLENED.Count; i++)
		{
			MJCDNKLENED.get_Item(i).MHEEICBDOEE();
		}
		MJCDNKLENED.Clear();
		HHODPJANCCB.PNIJEOPHBEE();
		for (int j = 0; j < OKEDOONGAHA.Count; j++)
		{
			OKEDOONGAHA.get_Item(j).MHEEICBDOEE();
		}
		OKEDOONGAHA.Clear();
		FPEANOALOHM.PNIJEOPHBEE();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void HNNADJGGBAD(int DIPOHLGEJEK)
	{
		BJKJLDGBGOL(KBCMAKKEDCB: true);
		HKCKGPICNPM(IBNEEGGFFAD: true);
		OOEDOMCFFAM oOEDOMCFFAM = KHAJFELGELA.get_Item(HCFNMLPNLHF);
		if (Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(oOEDOMCFFAM.IHCHOJFOAAJ))
		{
			Singleton<CPEBOKAGMIK>.Instance.LANGNMAKJLE(oOEDOMCFFAM.IHCHOJFOAAJ);
		}
	}
}
