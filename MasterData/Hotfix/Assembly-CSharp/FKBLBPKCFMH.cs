using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKBLBPKCFMH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KEMMOLCPKCE
	{
		public uint enemyId;

		public FKBLBPKCFMH _003C_003E4__this;

		public KEMMOLCPKCE()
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

		internal void OJPHCKOMKAA(GameObject go)
		{
			_003C_003E4__this.CEEEJPLHKLN((int)enemyId);
		}
	}

	[CompilerGenerated]
	private sealed class BHBAIEPGIEA
	{
		public NGKIOALGDEM data;

		public bool tempFirst;

		public FKBLBPKCFMH _003C_003E4__this;

		public Action<Action, bool> _003C_003E9__1;

		internal void IOHNBNJCLNL(Action action, bool skip)
		{
			if (data.JJKNCOLEFOO != null)
			{
				data.JJKNCOLEFOO(tempFirst);
			}
		}

		public BHBAIEPGIEA()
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

		internal void NKOGAOGOIIB(int ret)
		{
			_003C_003E4__this.LKCDBAIEFKO.interactable = true;
			_003C_003E4__this.NBGDMGDLJHG();
			if (ret != -1000001)
			{
				LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
				return;
			}
			KECMOMBLHJL.MJCGJPPMLNB(_003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action action, bool skip) =>
			{
				if (data.JJKNCOLEFOO != null)
				{
					data.JJKNCOLEFOO(tempFirst);
				}
			});
			_003C_003E4__this.NLDOADIGHNG();
		}
	}

	[CompilerGenerated]
	private sealed class KOCFBOPHOAC
	{
		public HNOIJIAPLAD tempStageData;

		public NGKIOALGDEM data;

		public bool tempFirst;

		public FKBLBPKCFMH _003C_003E4__this;

		public Action<Action, bool> _003C_003E9__3;

		public Action _003C_003E9__4;

		public KOCFBOPHOAC()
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

		internal void NKKOBHCKPNJ()
		{
			if (data.JJKNCOLEFOO != null)
			{
				data.JJKNCOLEFOO(tempFirst);
			}
		}

		internal void EGPGDHJIIJD(int ret)
		{
			_003C_003E4__this.LKCDBAIEFKO.interactable = true;
			_003C_003E4__this.NBGDMGDLJHG();
			if (ret != -1000001)
			{
				LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
				return;
			}
			PMDGGCIDHGD.IEPCHPLIGJL = DateTimeOffset.Now.ToUnixTimeSeconds() + "_" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
			PMDGGCIDHGD content = new PMDGGCIDHGD(tempStageData.BJHIGAPDGBP, FNEABMPELOI.ClickAnalyze);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
			Singleton<MessageSystemEx>.Instance.SendMessage(1415u, null, false);
			KECMOMBLHJL.MJCGJPPMLNB(_003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action action, bool skip) =>
			{
				PMDGGCIDHGD content2 = new PMDGGCIDHGD(tempStageData.BJHIGAPDGBP, FNEABMPELOI.StartAVG, skip ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content2);
			});
			ELPMAJEIGFO lCHDHKPOFMB = new ELPMAJEIGFO
			{
				JHGLDELLODK = tempStageData,
				EKNGGLBKLLF = () =>
				{
					if (data.JJKNCOLEFOO != null)
					{
						data.JJKNCOLEFOO(tempFirst);
					}
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAVGPuzzleSolvingPanel, lCHDHKPOFMB);
			_003C_003E4__this.NLDOADIGHNG();
		}

		internal void NDHIFKGGOMG(Action action, bool skip)
		{
			PMDGGCIDHGD content = new PMDGGCIDHGD(tempStageData.BJHIGAPDGBP, FNEABMPELOI.StartAVG, skip ? 1 : 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
		}
	}

	[CompilerGenerated]
	private sealed class OABMOJJEHOO
	{
		public NGKIOALGDEM data;

		public bool tempFirst;

		public FKBLBPKCFMH _003C_003E4__this;

		public Action<Action, bool> _003C_003E9__1;

		internal void FIEDGJMFEEL(Action action, bool b)
		{
			if (data.JJKNCOLEFOO != null)
			{
				data.JJKNCOLEFOO(tempFirst);
			}
		}

		public OABMOJJEHOO()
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

		internal void LCGGAFOHOKA(int ret)
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			if (ret != -1000001)
			{
				LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
				return;
			}
			KECMOMBLHJL.MJCGJPPMLNB(_003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, 1, (Action action, bool b) =>
			{
				if (data.JJKNCOLEFOO != null)
				{
					data.JJKNCOLEFOO(tempFirst);
				}
			});
			_003C_003E4__this.NLDOADIGHNG();
		}
	}

	[CompilerGenerated]
	private sealed class FJILNBAHDMP
	{
		public HNOIJIAPLAD tempStageData;

		public NGKIOALGDEM data;

		public bool tempFirst;

		public FKBLBPKCFMH _003C_003E4__this;

		public Action<Action, bool> _003C_003E9__3;

		public Action _003C_003E9__4;

		internal void OMMNPEBHFBJ(int ret)
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			if (ret != -1000001)
			{
				LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
				return;
			}
			PMDGGCIDHGD.IEPCHPLIGJL = DateTimeOffset.Now.ToUnixTimeSeconds() + "_" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
			PMDGGCIDHGD content = new PMDGGCIDHGD(tempStageData.BJHIGAPDGBP, FNEABMPELOI.ClickAnalyze);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
			Singleton<MessageSystemEx>.Instance.SendMessage(1415u, null, false);
			KECMOMBLHJL.MJCGJPPMLNB(_003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, 1, (Action action, bool b) =>
			{
				PMDGGCIDHGD content2 = new PMDGGCIDHGD(tempStageData.BJHIGAPDGBP, FNEABMPELOI.StartAVG, b ? 1 : 0);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content2);
			});
			ELPMAJEIGFO lCHDHKPOFMB = new ELPMAJEIGFO
			{
				JHGLDELLODK = tempStageData,
				EKNGGLBKLLF = () =>
				{
					if (data.JJKNCOLEFOO != null)
					{
						data.JJKNCOLEFOO(tempFirst);
					}
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAVGPuzzleSolvingPanel, lCHDHKPOFMB);
			_003C_003E4__this.NLDOADIGHNG();
		}

		public FJILNBAHDMP()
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

		internal void CBACCABCMPE()
		{
			if (data.JJKNCOLEFOO != null)
			{
				data.JJKNCOLEFOO(tempFirst);
			}
		}

		internal void OLPNPKMCDGG(Action action, bool b)
		{
			PMDGGCIDHGD content = new PMDGGCIDHGD(tempStageData.BJHIGAPDGBP, FNEABMPELOI.StartAVG, b ? 1 : 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
		}
	}

	public static float LCEOGELPJIK = 420f;

	private Text HIJDGDOKJEB;

	private NGKIOALGDEM LOCOPFKAMLB;

	private BEMHCAKCPHL PAPJDGEPNMB;

	private MKMCNLGKGJO KNPGPGKIGOM;

	private bool LDIKKALICGJ;

	private HHJMIOFNAOC OJCACILGLCI;

	private int HDPNALIPAIH;

	private bool GOLBDCAIOII = true;

	private bool GPDCPLHDIMG = true;

	private bool FACAEDKKJBI = true;

	private bool OEEDAJDMKPD = true;

	private bool GMLHDPAMJBB = true;

	private Color HLPGAJJPCLI;

	private Color MBIOOMEIIGF;

	private List<AAMIONOAJFP> CFHFDPAOPNH;

	private List<MJHJCPICCOD> ANGPADBCDFA;

	private List<MJHJCPICCOD> DBCOPKEECIO;

	private List<DMHOHOIPPAF> AJDEAOJGHBK;

	private List<IKIIDPJJGGJ> KOHFCFIKJNG;

	private uint GBANACKJLMJ;

	private uint HILJNGEIOLC;

	private uint CACGIHAGBCI;

	private uint AGJIMJLACDL;

	private uint MKFGBDDLABB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button LKCDBAIEFKO;

	private Button GDAFPBPJKPG;

	private GFButton KNINCJKMALP;

	private RectTransform NCHPDJBFEPD;

	private GFButton NNECMNMADMK;

	private Animator OKPDIGJEKKB;

	private GFButton FNAICLPGFJO;

	private Animator CMAIEMOHENC;

	private GFButton NAOJIKOGCMD;

	private Animator JCBBJGAKIOL;

	private GFButton DEFEKCCEGHG;

	private Animator JICKFIDGJGK;

	private Image CMFAAAAEAMF;

	private Text EDOCBKNFKEA;

	private TextFit DCMBJCNLOPN;

	private Text AMENNAHDIBJ;

	private Text CIJNKIBPJNL;

	private Text MLDOCMPIOJP;

	private Text DCLHIBHKHKB;

	private Text AGBBIOKBAGB;

	private Text MBLNEFGPMEB;

	private Text GEMEEGPGDLC;

	private Text MIBNHBDPFHB;

	private RectTransform ADJPNNADOCP;

	private RectTransform MNIMDPJAEFF;

	private Text JDHONFBEKIM;

	private RectTransform KLGPDLHHNBH;

	private RectTransform AANNLLBCPNA;

	private RectTransform JNLBDJOCENB;

	private RectTransform KCIKHAJAENA;

	private ScrollListChild JAKBNMHKFKL;

	private RectTransform OOOBJGHAEEI;

	private RectTransform OPKAKDPBFLM;

	private RectTransform PKIPOLOAHLH;

	private RectTransform NGAHDLCHJLE;

	private RectTransform DKLLIFELCKK;

	private RectTransform FEGGLCBHDKJ;

	private RectTransform NHCHILCKDAC;

	private Image GBPKIOJKBPO;

	private RectTransform PLPKMEIJIEC;

	private RectTransform BNLMHKEMEKC;

	private Text CMOCMIIIIKD;

	private Animator IDPOFANMEII;

	private RectTransform NGNPMGJDMDH;

	private TextFit KICFFPPPMPJ;

	private GFButton HFLGLJBNFBP;

	private Animator KOCPFDNNGBF;

	private Image OFLOCGEBAJB;

	private Text NDKPHIEHIIA;

	private RectTransform GMBKDLDODFM;

	private RectTransform POMMBMKFGKD;

	private RectTransform OHOIBBHKFJL;

	private RectTransform OBANLENCAGB;

	private NGKIOALGDEM JPCDKDEOKMG => LOCOPFKAMLB;

	public uint ONMOPBIIKHF => LOCOPFKAMLB.ONMOPBIIKHF;

	public HNOIJIAPLAD PLIAKPIMEOB
	{
		get
		{
			return LOCOPFKAMLB.PLIAKPIMEOB;
		}
		set
		{
			LOCOPFKAMLB.PLIAKPIMEOB = value;
		}
	}

	public OJKLJBHFLLF LJFHMANBFNC
	{
		get
		{
			return LOCOPFKAMLB.LJFHMANBFNC;
		}
		set
		{
			LOCOPFKAMLB.LJFHMANBFNC = value;
		}
	}

	public CNIHEGJDDHA DOIHOGIHGIF
	{
		get
		{
			return LOCOPFKAMLB.DOIHOGIHGIF;
		}
		set
		{
			LOCOPFKAMLB.DOIHOGIHGIF = value;
		}
	}

	public bool KMPLDBMJEPL
	{
		get
		{
			return LOCOPFKAMLB.KMPLDBMJEPL;
		}
		set
		{
			LOCOPFKAMLB.KMPLDBMJEPL = value;
		}
	}

	public Action<bool> JJKNCOLEFOO => LOCOPFKAMLB.JJKNCOLEFOO;

	public bool JAEMDMDODPI => LOCOPFKAMLB.JAEMDMDODPI;

	public FKBLBPKCFMH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		LOCOPFKAMLB = BLBAOLKJKLI.CEGOMBCLFEM as NGKIOALGDEM;
	}

	public void KMDLPKKMIKO()
	{
		if (AJDEAOJGHBK == null)
		{
			AJDEAOJGHBK = new List<DMHOHOIPPAF>();
		}
		if (KOHFCFIKJNG == null)
		{
			KOHFCFIKJNG = new List<IKIIDPJJGGJ>();
		}
		HNPDKPBBNJF.ABABFFDGNDJ(PKIPOLOAHLH, ECACABAAFDJ: false);
		HNPDKPBBNJF.ABABFFDGNDJ(GMBKDLDODFM, ECACABAAFDJ: false);
		if (JPCDKDEOKMG.ONMOPBIIKHF == 563 || JPCDKDEOKMG.ONMOPBIIKHF == 119 || JPCDKDEOKMG.ONMOPBIIKHF == 3053 || JPCDKDEOKMG.ONMOPBIIKHF == 109)
		{
			bool flag = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JPCDKDEOKMG.JBNLGMDCFFI);
			uint num = (flag ? LJFHMANBFNC.PGDHDKJAHLN : LJFHMANBFNC.ILCLKEOEEBF);
			PKIPOLOAHLH.KJKHOEOBEPE(GOLBDCAIOII);
			GMBKDLDODFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			for (int i = 0; i < PLIAKPIMEOB.EODFAJBFABI.Count; i++)
			{
				DMHOHOIPPAF dMHOHOIPPAF = null;
				Transform transform = null;
				if (PKIPOLOAHLH.childCount > i + 1)
				{
					transform = PKIPOLOAHLH.GetChild(i);
				}
				dMHOHOIPPAF = ((!(transform == null)) ? new DMHOHOIPPAF(transform, HAJIDHAOLJF: true) : new DMHOHOIPPAF(PKIPOLOAHLH, HAJIDHAOLJF: false));
				int iHCHOJFOAAJ = (int)PLIAKPIMEOB.EODFAJBFABI[i];
				AJDEAOJGHBK.Add(dMHOHOIPPAF);
				dMHOHOIPPAF.PJAAFIACCHN().gameObject.SetActive(value: true);
				dMHOHOIPPAF.PKBKGFGNFBL(iHCHOJFOAAJ, (num & (uint)(1 << i)) != 0);
				dMHOHOIPPAF.ELDIHKOMLMD((DOIHOGIHGIF != null) & flag);
			}
		}
		else
		{
			if (JPCDKDEOKMG.ONMOPBIIKHF != 10050)
			{
				return;
			}
			PKIPOLOAHLH.KJKHOEOBEPE(JLDANEKNAAH: false);
			KLGPDLHHNBH.KJKHOEOBEPE(JLDANEKNAAH: true);
			GMBKDLDODFM.KJKHOEOBEPE(GOLBDCAIOII);
			FPNOAJFOKGN fPNOAJFOKGN = (FPNOAJFOKGN)LOCOPFKAMLB.LCHDHKPOFMB;
			if (fPNOAJFOKGN == null)
			{
				return;
			}
			List<LMGGHNEBIOA> lLFIFDBIBLI = fPNOAJFOKGN.LLFIFDBIBLI;
			for (int j = 0; j < lLFIFDBIBLI.Count; j++)
			{
				IKIIDPJJGGJ iKIIDPJJGGJ = null;
				Transform transform2 = null;
				if (GMBKDLDODFM.childCount > j + 1)
				{
					transform2 = GMBKDLDODFM.GetChild(j);
				}
				iKIIDPJJGGJ = ((!(transform2 == null)) ? new IKIIDPJJGGJ(transform2, HAJIDHAOLJF: true) : new IKIIDPJJGGJ(GMBKDLDODFM, HAJIDHAOLJF: false));
				iKIIDPJJGGJ.PJAAFIACCHN().gameObject.SetActive(value: true);
				KOHFCFIKJNG.Add(iKIIDPJJGGJ);
				iKIIDPJJGGJ.DBOOCECHAIJ(lLFIFDBIBLI.get_Item(j), fPNOAJFOKGN.FMGBEOFMIDM >= lLFIFDBIBLI.get_Item(j).DNFOLBANAFI);
			}
		}
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEF*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(LKCDBAIEFKO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
			object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/];
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(KNINCJKMALP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FMPOCHECAFN();
		};
		ButtonEventTriggerListener.GMBACJEEACH(FNAICLPGFJO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AGOIKLHPIGB(!GPDCPLHDIMG);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HFLGLJBNFBP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HNDIFJJIKBI(!FACAEDKKJBI);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NAOJIKOGCMD.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JFACNCFKAOH(!GOLBDCAIOII);
		};
		ButtonEventTriggerListener.GMBACJEEACH(DEFEKCCEGHG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EHLFJPNBMIK(!OEEDAJDMKPD);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NNECMNMADMK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NOJCDOGLMAF(!GMLHDPAMJBB);
		};
		Transform transform = LKCDBAIEFKO.transform.Find("Root/GrpText/Text_Name");
		if (null != transform)
		{
			HIJDGDOKJEB = transform.GetComponent<Text>();
		}
		HNPDKPBBNJF.EJIOKCJNFOL(OHOIBBHKFJL, JLDANEKNAAH: true);
	}

	public void EHLFJPNBMIK(bool JNFINIOCLBP)
	{
		OEEDAJDMKPD = JNFINIOCLBP;
		FPNPPHIPMGF(OOOBJGHAEEI, OEEDAJDMKPD);
		JICKFIDGJGK.SetBool("Selected", OEEDAJDMKPD);
	}

	public void HNDIFJJIKBI(bool JNFINIOCLBP)
	{
		FACAEDKKJBI = JNFINIOCLBP;
		FPNPPHIPMGF(KICFFPPPMPJ.gameObject, FACAEDKKJBI);
		KOCPFDNNGBF.SetBool("Selected", FACAEDKKJBI);
	}

	public void NMKCOHHLIGP()
	{
		bool jLDANEKNAAH = PLIAKPIMEOB.OLPLGBLGLOI != 0 && KMPLDBMJEPL;
		HNPDKPBBNJF.EJIOKCJNFOL(NHCHILCKDAC, jLDANEKNAAH);
		bool flag = Singleton<KMGAMKPNMOB>.Instance.PPDCBHLDMGC(PLIAKPIMEOB);
		IDPOFANMEII.SetBool("Lock", !flag);
	}

	private void FPNPPHIPMGF(GameObject BPHHALPPCME, bool ECACABAAFDJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	public void DAHGEMHLLEL()
	{
		List<IBHGGKEBMOB> list = new List<IBHGGKEBMOB>();
		List<IBHGGKEBMOB> list2 = new List<IBHGGKEBMOB>();
		if (ANGPADBCDFA == null)
		{
			ANGPADBCDFA = new List<MJHJCPICCOD>();
		}
		foreach (MJHJCPICCOD item2 in ANGPADBCDFA)
		{
			item2.MHEEICBDOEE();
		}
		HNPDKPBBNJF.CFNPGNKOOJG(OOOBJGHAEEI);
		if (DBCOPKEECIO == null)
		{
			DBCOPKEECIO = new List<MJHJCPICCOD>();
		}
		foreach (MJHJCPICCOD item3 in DBCOPKEECIO)
		{
			item3.MHEEICBDOEE();
		}
		HNPDKPBBNJF.CFNPGNKOOJG(OPKAKDPBFLM);
		ANGPADBCDFA.Clear();
		DBCOPKEECIO.Clear();
		if (LDIKKALICGJ)
		{
			MapField<uint, uint> mapField = PLIAKPIMEOB.DFIPPKOLGFJ;
			foreach (uint item4 in NFLACNDFKHK(mapField))
			{
				list.Add(new IBHGGKEBMOB
				{
					CICBJAGANKJ = item4,
					KPLBBCMGMKJ = mapField[item4],
					LDIKKALICGJ = true
				});
			}
		}
		MapField<uint, uint> mapField2 = PLIAKPIMEOB.POADAGNMMJL;
		if (mapField2.Count > 0)
		{
			foreach (uint item5 in NFLACNDFKHK(mapField2))
			{
				list.Add(new IBHGGKEBMOB
				{
					CICBJAGANKJ = item5,
					KPLBBCMGMKJ = mapField2[item5],
					LDIKKALICGJ = false
				});
			}
		}
		bool flag = BPNOGEEJGHH();
		if (flag)
		{
			MapField<uint, uint> mapField3 = PLIAKPIMEOB.AKMOGJKMKAM;
			if (mapField3.Count > 0)
			{
				foreach (uint item6 in NFLACNDFKHK(mapField3))
				{
					uint kPLBBCMGMKJ = mapField3[item6];
					list.Add(new IBHGGKEBMOB
					{
						CICBJAGANKJ = item6,
						KPLBBCMGMKJ = kPLBBCMGMKJ,
						LDIKKALICGJ = true
					});
				}
			}
		}
		if (LDIKKALICGJ && PLIAKPIMEOB.HKJMPPKDFGE != 0)
		{
			list.Add(new IBHGGKEBMOB
			{
				CICBJAGANKJ = 200u,
				KPLBBCMGMKJ = PLIAKPIMEOB.HKJMPPKDFGE,
				LDIKKALICGJ = true
			});
		}
		else if (PLIAKPIMEOB.GOLBJICPKEE != 0)
		{
			list.Add(new IBHGGKEBMOB
			{
				CICBJAGANKJ = 200u,
				KPLBBCMGMKJ = PLIAKPIMEOB.GOLBJICPKEE,
				LDIKKALICGJ = false
			});
		}
		if (!LDIKKALICGJ || PLIAKPIMEOB.BBGANPKCCHJ == 0)
		{
			_ = PLIAKPIMEOB.FMKLGIOCNFD;
			_ = 0;
		}
		if (LDIKKALICGJ && PLIAKPIMEOB.JFBEIMIBHPP != 0)
		{
			list.Add(new IBHGGKEBMOB
			{
				CICBJAGANKJ = 231u,
				KPLBBCMGMKJ = PLIAKPIMEOB.JFBEIMIBHPP,
				LDIKKALICGJ = true
			});
		}
		else if (PLIAKPIMEOB.NEBFFEHLCFC != 0)
		{
			list.Add(new IBHGGKEBMOB
			{
				CICBJAGANKJ = 231u,
				KPLBBCMGMKJ = PLIAKPIMEOB.NEBFFEHLCFC,
				LDIKKALICGJ = false
			});
		}
		foreach (IBHGGKEBMOB item7 in NDNKBLCLEAO(list))
		{
			MJHJCPICCOD mJHJCPICCOD = MEIOMLCAPKL((int)item7.CICBJAGANKJ, (int)item7.KPLBBCMGMKJ, item7.LDIKKALICGJ);
			ANGPADBCDFA.Add(mJHJCPICCOD);
			mJHJCPICCOD.EJPEDHAFEKI(item7.LDIKKALICGJ);
			bool iBKGIMEHCIL = item7.IBKGIMEHCIL;
			if (HOMJKCMHFCE.OMFPOKKFHHO(item7.CICBJAGANKJ).PAPJDGEPNMB != 20)
			{
				mJHJCPICCOD.IKBIKOEMPNH(iBKGIMEHCIL || (flag && item7.LDIKKALICGJ && !LDIKKALICGJ));
			}
		}
		foreach (IBHGGKEBMOB item8 in list2)
		{
			MJHJCPICCOD item = MEIOMLCAPKL((int)item8.CICBJAGANKJ, (int)item8.KPLBBCMGMKJ, item8.LDIKKALICGJ);
			DBCOPKEECIO.Add(item);
		}
		if (JPCDKDEOKMG.ONMOPBIIKHF != 10050)
		{
			return;
		}
		HNPDKPBBNJF.CFNPGNKOOJG(OPKAKDPBFLM);
		FPNPPHIPMGF(OPKAKDPBFLM, ECACABAAFDJ: false);
		FPNPPHIPMGF(KCIKHAJAENA, ECACABAAFDJ: false);
		HNPDKPBBNJF.CFNPGNKOOJG(OOOBJGHAEEI);
		FPNPPHIPMGF(OOOBJGHAEEI, ECACABAAFDJ: false);
		FPNOAJFOKGN fPNOAJFOKGN = (FPNOAJFOKGN)LOCOPFKAMLB.LCHDHKPOFMB;
		if (fPNOAJFOKGN == null)
		{
			return;
		}
		uint fMGBEOFMIDM = fPNOAJFOKGN.FMGBEOFMIDM;
		List<LMGGHNEBIOA> lLFIFDBIBLI = fPNOAJFOKGN.LLFIFDBIBLI;
		List<LMGGHNEBIOA> list3 = new List<LMGGHNEBIOA>();
		foreach (LMGGHNEBIOA item9 in lLFIFDBIBLI)
		{
			if (item9.DNFOLBANAFI > fMGBEOFMIDM)
			{
				list3.Add(item9);
			}
		}
		bool eCACABAAFDJ = false;
		foreach (LMGGHNEBIOA item10 in list3)
		{
			if (item10 == null || item10.AGENOFGHDJE == null)
			{
				continue;
			}
			string[] array = item10.AGENOFGHDJE.Split(';');
			if (array.Length == 0)
			{
				continue;
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(':');
				if (array3.Length == 2)
				{
					uint num = Convert.ToUInt32(array3[0]);
					int iNBEPFFJIJG = Convert.ToInt32(array3[1]);
					if (HOMJKCMHFCE.OMFPOKKFHHO(num) != null)
					{
						MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(OPKAKDPBFLM, OCGOGGDCOFE: true);
						mJHJCPICCOD2.OEFDOBHINHI(num, iNBEPFFJIJG, 0L);
						mJHJCPICCOD2.BPAEJGPFFHI(item10.HBAJGBJBAAD);
						eCACABAAFDJ = true;
					}
				}
			}
		}
		FPNPPHIPMGF(OPKAKDPBFLM, eCACABAAFDJ);
		FPNPPHIPMGF(KCIKHAJAENA, eCACABAAFDJ);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public void EPPDILBOIKJ()
	{
		if (LDIKKALICGJ)
		{
			foreach (KeyValuePair<uint, uint> item in PLIAKPIMEOB.DFIPPKOLGFJ)
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item.Key, (int)item.Value))
				{
					return;
				}
			}
		}
		MapField<uint, uint> mapField = PLIAKPIMEOB.POADAGNMMJL;
		if (mapField.Count > 0)
		{
			foreach (uint item2 in NFLACNDFKHK(mapField))
			{
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item2))
				{
					return;
				}
			}
		}
		if (LOCOPFKAMLB.LCHDHKPOFMB is INCLPOCEGID lEJOHMMDACK)
		{
			FOHDCEGGAHB(lEJOHMMDACK);
			return;
		}
		if (PAPJDGEPNMB == BEMHCAKCPHL.Training)
		{
			if (!Singleton<KPCJJPMADCP>.Instance.CMFEGFPLPLO())
			{
				return;
			}
		}
		else if ((MKFGBDDLABB == 0 && PLIAKPIMEOB.MFLGAMGFFAL != 0 && !Singleton<KPCJJPMADCP>.Instance.MIBOCMEPHAL(1, (int)PLIAKPIMEOB.MFLGAMGFFAL)) || !Singleton<KPCJJPMADCP>.Instance.AEHDEMEDFMI((int)CACGIHAGBCI, JMOONBCMPME: false))
		{
			return;
		}
		if (PAPJDGEPNMB == BEMHCAKCPHL.Weekly)
		{
			return;
		}
		if (PAPJDGEPNMB == BEMHCAKCPHL.Chapter || PAPJDGEPNMB == BEMHCAKCPHL.SimCombat || PAPJDGEPNMB == BEMHCAKCPHL.HideStory || PAPJDGEPNMB == BEMHCAKCPHL.Training)
		{
			if (!KMPLDBMJEPL)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(608));
				return;
			}
			if (JPCDKDEOKMG.ONMOPBIIKHF == 563 && DOIHOGIHGIF.JAOFDLKHIMD != 0)
			{
				CNIHEGJDDHA cNIHEGJDDHA = Singleton<ANLAMDLLMCM>.Instance.GMPEJHFAEHI(JPCDKDEOKMG.JBNLGMDCFFI, DOIHOGIHGIF.JAOFDLKHIMD);
				HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(cNIHEGJDDHA.AKLDKDNDKIP);
				if (hNOIJIAPLAD != null)
				{
					LJFHMANBFNC = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.IHCHOJFOAAJ);
					DOIHOGIHGIF = cNIHEGJDDHA;
					PLIAKPIMEOB = hNOIJIAPLAD;
				}
			}
			if (PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "TodayExtraTimes") == "")
			{
				_ = GBANACKJLMJ;
				EFPAFAJKLJK();
			}
			else
			{
				EFPAFAJKLJK();
			}
			NLDOADIGHNG();
		}
		else if (PAPJDGEPNMB == BEMHCAKCPHL.Story)
		{
			if (!KMPLDBMJEPL)
			{
				return;
			}
			BHBAIEPGIEA CS_0024_003C_003E8__locals22 = new BHBAIEPGIEA();
			CS_0024_003C_003E8__locals22._003C_003E4__this = this;
			_ = DOIHOGIHGIF;
			HNOIJIAPLAD hNOIJIAPLAD2 = PLIAKPIMEOB;
			CS_0024_003C_003E8__locals22.tempFirst = LDIKKALICGJ;
			CS_0024_003C_003E8__locals22.data = JPCDKDEOKMG;
			LoggerHelper.Info("[Tutorial] UIBattleDetailDialog RequestStageStart");
			LKCDBAIEFKO.interactable = false;
			OOCBIHBMDFA();
			Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(hNOIJIAPLAD2.IHCHOJFOAAJ, HAEDHHEFILE: false, null, (int ret) =>
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.LKCDBAIEFKO.interactable = true;
				CS_0024_003C_003E8__locals22._003C_003E4__this.NBGDMGDLJHG();
				if (ret != -1000001)
				{
					LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
				}
				else
				{
					KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals22._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action action, bool skip) =>
					{
						if (CS_0024_003C_003E8__locals22.data.JJKNCOLEFOO != null)
						{
							CS_0024_003C_003E8__locals22.data.JJKNCOLEFOO(CS_0024_003C_003E8__locals22.tempFirst);
						}
					});
					CS_0024_003C_003E8__locals22._003C_003E4__this.NLDOADIGHNG();
				}
			});
		}
		else if (PAPJDGEPNMB == BEMHCAKCPHL.Puzzle)
		{
			if (!KMPLDBMJEPL)
			{
				return;
			}
			KOCFBOPHOAC CS_0024_003C_003E8__locals26 = new KOCFBOPHOAC();
			CS_0024_003C_003E8__locals26._003C_003E4__this = this;
			_ = DOIHOGIHGIF;
			CS_0024_003C_003E8__locals26.tempStageData = PLIAKPIMEOB;
			CS_0024_003C_003E8__locals26.tempFirst = LDIKKALICGJ;
			CS_0024_003C_003E8__locals26.data = JPCDKDEOKMG;
			LoggerHelper.Info("[Tutorial] UIBattleDetailDialog RequestStageStart");
			LKCDBAIEFKO.interactable = false;
			OOCBIHBMDFA();
			Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(CS_0024_003C_003E8__locals26.tempStageData.IHCHOJFOAAJ, HAEDHHEFILE: false, null, (int ret) =>
			{
				CS_0024_003C_003E8__locals26._003C_003E4__this.LKCDBAIEFKO.interactable = true;
				CS_0024_003C_003E8__locals26._003C_003E4__this.NBGDMGDLJHG();
				if (ret != -1000001)
				{
					LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
				}
				else
				{
					PMDGGCIDHGD.IEPCHPLIGJL = DateTimeOffset.Now.ToUnixTimeSeconds() + "_" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
					PMDGGCIDHGD content = new PMDGGCIDHGD(CS_0024_003C_003E8__locals26.tempStageData.BJHIGAPDGBP, FNEABMPELOI.ClickAnalyze);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
					Singleton<MessageSystemEx>.Instance.SendMessage(1415u, null, false);
					KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals26._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action action, bool skip) =>
					{
						PMDGGCIDHGD content2 = new PMDGGCIDHGD(CS_0024_003C_003E8__locals26.tempStageData.BJHIGAPDGBP, FNEABMPELOI.StartAVG, skip ? 1 : 0);
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content2);
					});
					ELPMAJEIGFO lCHDHKPOFMB = new ELPMAJEIGFO
					{
						JHGLDELLODK = CS_0024_003C_003E8__locals26.tempStageData,
						EKNGGLBKLLF = () =>
						{
							if (CS_0024_003C_003E8__locals26.data.JJKNCOLEFOO != null)
							{
								CS_0024_003C_003E8__locals26.data.JJKNCOLEFOO(CS_0024_003C_003E8__locals26.tempFirst);
							}
						}
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAVGPuzzleSolvingPanel, lCHDHKPOFMB);
					CS_0024_003C_003E8__locals26._003C_003E4__this.NLDOADIGHNG();
				}
			});
		}
		else if (PAPJDGEPNMB == BEMHCAKCPHL.MultiWave)
		{
			FPNOAJFOKGN fPNOAJFOKGN = (FPNOAJFOKGN)LOCOPFKAMLB.LCHDHKPOFMB;
			Singleton<MBFIJOJKPEA>.Instance.MGMELBMBGDH(fPNOAJFOKGN.BJHIGAPDGBP);
			NLDOADIGHNG();
		}
	}

	public void NOJCDOGLMAF(bool JNFINIOCLBP)
	{
		GMLHDPAMJBB = JNFINIOCLBP;
		FPNPPHIPMGF(OPKAKDPBFLM, GMLHDPAMJBB);
		OKPDIGJEKKB.SetBool("Selected", GMLHDPAMJBB);
	}

	public void FJCKNDEFDKB()
	{
		if (JPCDKDEOKMG.ONMOPBIIKHF == 563 || JPCDKDEOKMG.ONMOPBIIKHF == 10050)
		{
			DFKLLPGLBBA(JPCDKDEOKMG.PLIAKPIMEOB, JPCDKDEOKMG.LJFHMANBFNC, JPCDKDEOKMG.DOIHOGIHGIF, JPCDKDEOKMG.KMPLDBMJEPL);
		}
		else if (JPCDKDEOKMG.ONMOPBIIKHF == 119)
		{
			OJIOENJNPGE();
		}
		else if (JPCDKDEOKMG.ONMOPBIIKHF == 3053 || JPCDKDEOKMG.ONMOPBIIKHF == 109)
		{
			LMLBHCCGMFD();
		}
	}

	public void LBCCEJJHPBL()
	{
		POMMBMKFGKD.KJKHOEOBEPE(DOIHOGIHGIF != null && Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JPCDKDEOKMG.JBNLGMDCFFI));
		GBPKIOJKBPO.sprite = APCFNMEIDEM.AHPLGKIEBKA("BattleIndexBg", PLIAKPIMEOB.HNKMHNBCDNL);
		MNAMKOALMAB();
		NDKPHIEHIIA.text = PLIAKPIMEOB.LOFOELMBDBM.EFBNCCHMFCE;
		if (PLIAKPIMEOB.LEEIOEODMJG != 0)
		{
			JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103086), PLIAKPIMEOB.LEEIOEODMJG);
		}
		else if (JPCDKDEOKMG != null && Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JPCDKDEOKMG.JBNLGMDCFFI))
		{
			JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803), Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		}
		else
		{
			JDHONFBEKIM.text = ((PLIAKPIMEOB.PLNDMPOOKLH == 0) ? "" : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803), PLIAKPIMEOB.PLNDMPOOKLH));
		}
		DCMBJCNLOPN.text = PLIAKPIMEOB.NBJGJHLOPNJ.EFBNCCHMFCE;
		if (null != HIJDGDOKJEB)
		{
			if (PAPJDGEPNMB == BEMHCAKCPHL.Story)
			{
				HIJDGDOKJEB.text = HOMJKCMHFCE.OEFJKLGKDEC(27);
				EBPOFLJGDIC.MCLAGDIJIDN(OBANLENCAGB, 27);
			}
			else if (PAPJDGEPNMB == BEMHCAKCPHL.Puzzle)
			{
				HIJDGDOKJEB.text = HOMJKCMHFCE.OEFJKLGKDEC(27);
				EBPOFLJGDIC.MCLAGDIJIDN(OBANLENCAGB, 27);
			}
			else
			{
				HIJDGDOKJEB.text = HOMJKCMHFCE.OEFJKLGKDEC(26);
				EBPOFLJGDIC.MCLAGDIJIDN(OBANLENCAGB, 26);
			}
		}
		bool flag = PLIAKPIMEOB.AKMOGJKMKAM.Count > 0 && BPNOGEEJGHH();
		bool eCACABAAFDJ = PLIAKPIMEOB.POADAGNMMJL.Count + PLIAKPIMEOB.GOLBJICPKEE + PLIAKPIMEOB.NEBFFEHLCFC > 0;
		bool flag2 = PAPJDGEPNMB != BEMHCAKCPHL.Story && PAPJDGEPNMB != BEMHCAKCPHL.Puzzle;
		if (LOCOPFKAMLB.LCHDHKPOFMB is INCLPOCEGID iNCLPOCEGID)
		{
			flag2 &= iNCLPOCEGID.ICFHOFOHAOH();
		}
		FPNPPHIPMGF(AANNLLBCPNA, flag2);
		FPNPPHIPMGF(JAKBNMHKFKL.transform, PAPJDGEPNMB != BEMHCAKCPHL.Story && PAPJDGEPNMB != BEMHCAKCPHL.Puzzle);
		FPNPPHIPMGF(PKIPOLOAHLH, PAPJDGEPNMB != BEMHCAKCPHL.Story && PAPJDGEPNMB != BEMHCAKCPHL.Training && PAPJDGEPNMB != BEMHCAKCPHL.HideStory && PAPJDGEPNMB != BEMHCAKCPHL.Puzzle);
		FPNPPHIPMGF(NCHPDJBFEPD, ECACABAAFDJ: true);
		FPNPPHIPMGF(KCIKHAJAENA, flag || LDIKKALICGJ);
		FPNPPHIPMGF(OPKAKDPBFLM, GMLHDPAMJBB);
		FPNPPHIPMGF(JNLBDJOCENB, eCACABAAFDJ);
		FPNPPHIPMGF(OOOBJGHAEEI, PLIAKPIMEOB.POADAGNMMJL.Count > 0 && OEEDAJDMKPD);
		NMKCOHHLIGP();
		if (DOIHOGIHGIF != null && (DOIHOGIHGIF.PAPJDGEPNMB == 5 || DOIHOGIHGIF.PAPJDGEPNMB == 13))
		{
			FPNPPHIPMGF(KLGPDLHHNBH, ECACABAAFDJ: false);
		}
		else
		{
			FPNPPHIPMGF(KLGPDLHHNBH, PLIAKPIMEOB.EODFAJBFABI.Count > 0);
			if (PLIAKPIMEOB.EODFAJBFABI.Count > 0)
			{
				JFACNCFKAOH(GOLBDCAIOII);
			}
		}
		KICFFPPPMPJ.text = PLIAKPIMEOB.JAHKKHCNIIK.EFBNCCHMFCE;
		FPNPPHIPMGF(NGNPMGJDMDH, PLIAKPIMEOB.CBHCDMJBLJD);
		HNDIFJJIKBI(FACAEDKKJBI);
		AGOIKLHPIGB(GPDCPLHDIMG);
		EHLFJPNBMIK(OEEDAJDMKPD);
		NOJCDOGLMAF(GMLHDPAMJBB);
	}

	[CompilerGenerated]
	private void FMIELMIJGGM(GameObject PJIBLJBPEAO)
	{
		JFACNCFKAOH(!GOLBDCAIOII);
	}

	public static void NOADJCCNJBJ(uint JBNLGMDCFFI, int ONMOPBIIKHF, HNOIJIAPLAD PLIAKPIMEOB, OJKLJBHFLLF LJFHMANBFNC, CNIHEGJDDHA DOIHOGIHGIF, bool KMPLDBMJEPL, Action<bool> JJKNCOLEFOO, bool JAEMDMDODPI, object LCHDHKPOFMB = null)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 586 && !mCCHHLJGDBF.BDMIKEEGEHP && mCCHHLJGDBF is FKBLBPKCFMH fKBLBPKCFMH)
		{
			fKBLBPKCFMH.NLDOADIGHNG();
		}
		NGKIOALGDEM lCHDHKPOFMB = new NGKIOALGDEM
		{
			JBNLGMDCFFI = JBNLGMDCFFI,
			ONMOPBIIKHF = (uint)ONMOPBIIKHF,
			PLIAKPIMEOB = PLIAKPIMEOB,
			LJFHMANBFNC = LJFHMANBFNC,
			DOIHOGIHGIF = DOIHOGIHGIF,
			KMPLDBMJEPL = KMPLDBMJEPL,
			JJKNCOLEFOO = JJKNCOLEFOO,
			JAEMDMDODPI = JAEMDMDODPI,
			LCHDHKPOFMB = LCHDHKPOFMB
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDetailDialog, lCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(1802u, null);
	}

	[CompilerGenerated]
	private void OCGHELNDMMO(GameObject PJIBLJBPEAO)
	{
		NOJCDOGLMAF(!GMLHDPAMJBB);
	}

	[CompilerGenerated]
	private void HFBDENEHNDE(GameObject PJIBLJBPEAO)
	{
		EHLFJPNBMIK(!OEEDAJDMKPD);
	}

	[CompilerGenerated]
	private void EKNHBFFGCCJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
			{
				NHGFCGPKFNB = NHGFCGPKFNB
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private void HDDKOMGKFNB(GameObject PJIBLJBPEAO)
	{
		FMPOCHECAFN();
	}

	private void FOHDCEGGAHB(INCLPOCEGID LEJOHMMDACK)
	{
		if (LEJOHMMDACK == null || !LEJOHMMDACK.IGEOKNILOCF())
		{
			return;
		}
		CNIHEGJDDHA cNIHEGJDDHA = LEJOHMMDACK.AJCPPBPLIMA();
		if (cNIHEGJDDHA != null)
		{
			if (cNIHEGJDDHA.HFBJFLFAOCI())
			{
				OABMOJJEHOO CS_0024_003C_003E8__locals20 = new OABMOJJEHOO();
				CS_0024_003C_003E8__locals20._003C_003E4__this = this;
				HNOIJIAPLAD hNOIJIAPLAD = PLIAKPIMEOB;
				CS_0024_003C_003E8__locals20.tempFirst = LDIKKALICGJ;
				CS_0024_003C_003E8__locals20.data = JPCDKDEOKMG;
				if (!ResUtils.JEIECDHIJAK(PLIAKPIMEOB.IHCHOJFOAAJ))
				{
					Singleton<GLPNLDJOLPF>.Instance.LMCFOKBMDBB(PLIAKPIMEOB.IHCHOJFOAAJ);
					return;
				}
				LoggerHelper.Info("[Tutorial] UIBattleDetailDialog RequestStageStart");
				DLODMMBEMDK(NGADOECMJMP: false);
				Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(hNOIJIAPLAD.IHCHOJFOAAJ, HAEDHHEFILE: false, null, (int ret) =>
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					if (ret != -1000001)
					{
						LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
					}
					else
					{
						KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals20._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, 1, (Action action, bool b) =>
						{
							if (CS_0024_003C_003E8__locals20.data.JJKNCOLEFOO != null)
							{
								CS_0024_003C_003E8__locals20.data.JJKNCOLEFOO(CS_0024_003C_003E8__locals20.tempFirst);
							}
						});
						CS_0024_003C_003E8__locals20._003C_003E4__this.NLDOADIGHNG();
					}
				});
			}
			else if (cNIHEGJDDHA.PAPJDGEPNMB == 13)
			{
				FJILNBAHDMP CS_0024_003C_003E8__locals24 = new FJILNBAHDMP();
				CS_0024_003C_003E8__locals24._003C_003E4__this = this;
				CS_0024_003C_003E8__locals24.tempStageData = PLIAKPIMEOB;
				CS_0024_003C_003E8__locals24.tempFirst = LDIKKALICGJ;
				CS_0024_003C_003E8__locals24.data = JPCDKDEOKMG;
				LoggerHelper.Info("[Tutorial] UIBattleDetailDialog RequestStageStart");
				DLODMMBEMDK(NGADOECMJMP: false);
				Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(CS_0024_003C_003E8__locals24.tempStageData.IHCHOJFOAAJ, HAEDHHEFILE: false, null, (int ret) =>
				{
					CS_0024_003C_003E8__locals24._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					if (ret != -1000001)
					{
						LoggerHelper.Info("[Tutorial] RequestStageStart 请求失败");
					}
					else
					{
						PMDGGCIDHGD.IEPCHPLIGJL = DateTimeOffset.Now.ToUnixTimeSeconds() + "_" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
						PMDGGCIDHGD content = new PMDGGCIDHGD(CS_0024_003C_003E8__locals24.tempStageData.BJHIGAPDGBP, FNEABMPELOI.ClickAnalyze);
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
						Singleton<MessageSystemEx>.Instance.SendMessage(1415u, null, false);
						KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals24._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, 1, (Action action, bool b) =>
						{
							PMDGGCIDHGD content2 = new PMDGGCIDHGD(CS_0024_003C_003E8__locals24.tempStageData.BJHIGAPDGBP, FNEABMPELOI.StartAVG, b ? 1 : 0);
							Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content2);
						});
						ELPMAJEIGFO lCHDHKPOFMB = new ELPMAJEIGFO
						{
							JHGLDELLODK = CS_0024_003C_003E8__locals24.tempStageData,
							EKNGGLBKLLF = () =>
							{
								if (CS_0024_003C_003E8__locals24.data.JJKNCOLEFOO != null)
								{
									CS_0024_003C_003E8__locals24.data.JJKNCOLEFOO(CS_0024_003C_003E8__locals24.tempFirst);
								}
							}
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAVGPuzzleSolvingPanel, lCHDHKPOFMB);
						CS_0024_003C_003E8__locals24._003C_003E4__this.NLDOADIGHNG();
					}
				});
			}
			else if (LEJOHMMDACK.LCDODAEMNPL())
			{
				NLDOADIGHNG();
			}
		}
		else if (LEJOHMMDACK.LCDODAEMNPL())
		{
			NLDOADIGHNG();
		}
	}

	private void JCIAHONNLGG(int HHKGPIFHNFE)
	{
		if (PLIAKPIMEOB == null)
		{
			return;
		}
		Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(PLIAKPIMEOB.BJHIGAPDGBP, (uint)HHKGPIFHNFE, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
				{
					NHGFCGPKFNB = NHGFCGPKFNB
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
			}
		});
	}

	public List<uint> NFLACNDFKHK(MapField<uint, uint> DNDGBJCNNNH)
	{
		List<uint> list = new List<uint>();
		if (DNDGBJCNNNH != null)
		{
			foreach (KeyValuePair<uint, uint> item in DNDGBJCNNNH)
			{
				list.Add(item.Key);
			}
			list.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML);
				int num = EMMECJLPLJO(dataById.PAPJDGEPNMB);
				int num2 = EMMECJLPLJO(dataById2.PAPJDGEPNMB);
				if (num == num2)
				{
					if (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL)
					{
						if (dataById.IHCHOJFOAAJ <= dataById2.IHCHOJFOAAJ)
						{
							return -1;
						}
						return 1;
					}
					if (dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL)
					{
						return -1;
					}
					return 1;
				}
				return (num < num2) ? 1 : (-1);
			});
		}
		return list;
	}

	[CompilerGenerated]
	private void CDCHDOLGKIH(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/];
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void MAHCCCONIMN(JOPIFKDFMPK EFOHIOJJCEB, OJKLJBHFLLF LJFHMANBFNC, bool KMPLDBMJEPL)
	{
		PAPJDGEPNMB = BEMHCAKCPHL.SimCombat;
		HLONHECEFGE(EFOHIOJJCEB, LJFHMANBFNC, KMPLDBMJEPL);
		if (!EFOHIOJJCEB.FNLGCMJABCJ)
		{
			CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(24);
			KMPLDBMJEPL = false;
		}
		ButtonEventTriggerListener.GMBACJEEACH(LKCDBAIEFKO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
			object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/];
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		HNPDKPBBNJF.EJIOKCJNFOL(FEGGLCBHDKJ, KMPLDBMJEPL);
		NGAHDLCHJLE.gameObject.SetActive(!KMPLDBMJEPL);
		DKLLIFELCKK.gameObject.SetActive(value: false);
		LBCCEJJHPBL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AGBBIOKBAGB.color = HLPGAJJPCLI;
		EDOCBKNFKEA.color = MBIOOMEIIGF;
		PAPJDGEPNMB = (BEMHCAKCPHL)0;
		PLIAKPIMEOB = null;
		LJFHMANBFNC = null;
		OJCACILGLCI = null;
		DOIHOGIHGIF = null;
		HDPNALIPAIH = 0;
		LDIKKALICGJ = false;
		foreach (AAMIONOAJFP item in CFHFDPAOPNH)
		{
			UnityEngine.Object.Destroy(item.PJAAFIACCHN().gameObject);
		}
		CFHFDPAOPNH.Clear();
		if (ANGPADBCDFA != null)
		{
			foreach (MJHJCPICCOD item2 in ANGPADBCDFA)
			{
				item2.MHEEICBDOEE();
			}
			ANGPADBCDFA.Clear();
		}
		if (DBCOPKEECIO != null)
		{
			foreach (MJHJCPICCOD item3 in DBCOPKEECIO)
			{
				item3.MHEEICBDOEE();
			}
			DBCOPKEECIO.Clear();
		}
		foreach (DMHOHOIPPAF item4 in AJDEAOJGHBK)
		{
			UnityEngine.Object.Destroy(item4.PJAAFIACCHN().gameObject);
		}
		AJDEAOJGHBK.Clear();
		foreach (IKIIDPJJGGJ item5 in KOHFCFIKJNG)
		{
			UnityEngine.Object.Destroy(item5.PJAAFIACCHN().gameObject);
		}
		KOHFCFIKJNG.Clear();
		CACGIHAGBCI = 0u;
		MKFGBDDLABB = 0u;
		AGJIMJLACDL = 0u;
		KNPGPGKIGOM = null;
		GBANACKJLMJ = 0u;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1393u, NLDOADIGHNG);
	}

	public void IFIICBLNEDC()
	{
		if (CFHFDPAOPNH == null)
		{
			CFHFDPAOPNH = new List<AAMIONOAJFP>();
		}
		if (CFHFDPAOPNH.Count > 0 || OJCACILGLCI == null)
		{
			return;
		}
		HHJMIOFNAOC oJCACILGLCI = OJCACILGLCI;
		IList<uint> list = null;
		if (ONMOPBIIKHF == 3053 || ONMOPBIIKHF == 109)
		{
			bool flag = false;
			foreach (uint item in oJCACILGLCI.CJMNKOPNMGO)
			{
				if (LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(item, ignoreEmpty: true) != null)
				{
					flag = true;
					break;
				}
			}
			list = ((!flag) ? HOMJKCMHFCE.NOILIBKKKNN(oJCACILGLCI.CJMNKOPNMGO) : oJCACILGLCI.CJMNKOPNMGO);
		}
		else
		{
			list = HOMJKCMHFCE.NOILIBKKKNN(oJCACILGLCI.CJMNKOPNMGO);
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			KEMMOLCPKCE CS_0024_003C_003E8__locals8 = new KEMMOLCPKCE();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.enemyId = list.get_Item(i);
			KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(CS_0024_003C_003E8__locals8.enemyId, FHJLLIHHFIA: true);
			AAMIONOAJFP aAMIONOAJFP;
			if (CFHFDPAOPNH.Count > num)
			{
				aAMIONOAJFP = CFHFDPAOPNH.get_Item(num);
			}
			else
			{
				aAMIONOAJFP = new AAMIONOAJFP(JAKBNMHKFKL.GHHMGPGKEBD());
				num++;
				CFHFDPAOPNH.Add(aAMIONOAJFP);
			}
			ButtonEventTriggerListener.GMBACJEEACH(aAMIONOAJFP.BBKNIHEPGBA.gameObject).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CEEEJPLHKLN((int)CS_0024_003C_003E8__locals8.enemyId);
			};
			if (kIGIFPPMDJM != null)
			{
				aAMIONOAJFP.PKBKGFGNFBL(kIGIFPPMDJM, (int)EEPLAOHGEHM(PLIAKPIMEOB));
				if (LJFHMANBFNC != null && LJFHMANBFNC.IGAHIEELFOG <= 0 && PLIAKPIMEOB.KFPDGCBMIFK.Contains(CS_0024_003C_003E8__locals8.enemyId))
				{
					aAMIONOAJFP.BJKPLINBBOD();
				}
				continue;
			}
			MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(CS_0024_003C_003E8__locals8.enemyId);
			aAMIONOAJFP.IAEGMKBHCBB(dataById, (int)EEPLAOHGEHM(PLIAKPIMEOB));
			if (LJFHMANBFNC != null && LJFHMANBFNC.IGAHIEELFOG <= 0 && PLIAKPIMEOB.KFPDGCBMIFK.Contains(CS_0024_003C_003E8__locals8.enemyId))
			{
				aAMIONOAJFP.BJKPLINBBOD();
			}
			if (dataById.CJHIJCCJMJG.Count <= 0)
			{
				continue;
			}
			for (int num2 = 0; num2 < dataById.CJHIJCCJMJG.Count; num2++)
			{
				HLNADPBABED dataById2 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(dataById.CJHIJCCJMJG[num2]);
				if (dataById2 != null && dataById2.HCDCPELLODK)
				{
					AAMIONOAJFP aAMIONOAJFP2;
					if (CFHFDPAOPNH.Count > num)
					{
						aAMIONOAJFP2 = CFHFDPAOPNH.get_Item(num);
					}
					else
					{
						aAMIONOAJFP2 = new AAMIONOAJFP(JAKBNMHKFKL.GHHMGPGKEBD());
						num++;
						CFHFDPAOPNH.Add(aAMIONOAJFP2);
					}
					aAMIONOAJFP2.CBFCACNNALP(dataById2, (int)EEPLAOHGEHM(PLIAKPIMEOB), PLIAKPIMEOB, (int)dataById.IHCHOJFOAAJ);
					if (LJFHMANBFNC != null && LJFHMANBFNC.IGAHIEELFOG <= 0 && PLIAKPIMEOB.KFPDGCBMIFK.Contains(dataById2.IHCHOJFOAAJ))
					{
						aAMIONOAJFP2.BJKPLINBBOD();
					}
				}
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		FPNPPHIPMGF(GDAFPBPJKPG.gameObject, ECACABAAFDJ: true);
		Singleton<MessageSystemEx>.Instance.AddListener(1393u, NLDOADIGHNG);
		GOLBDCAIOII = true;
		GPDCPLHDIMG = true;
		FACAEDKKJBI = true;
		OEEDAJDMKPD = true;
		GMLHDPAMJBB = true;
		OFLOCGEBAJB.raycastTarget = true;
		if (JAEMDMDODPI)
		{
			OFLOCGEBAJB.raycastTarget = false;
		}
		HLPGAJJPCLI = AGBBIOKBAGB.color;
		MBIOOMEIIGF = EDOCBKNFKEA.color;
	}

	[CompilerGenerated]
	private void JNLALLLOEAN(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/];
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private uint EEPLAOHGEHM(HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (DOIHOGIHGIF != null && Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JPCDKDEOKMG.JBNLGMDCFFI))
		{
			if (PLIAKPIMEOB.OECMNJCCHKC == 1)
			{
				return PLIAKPIMEOB.BDJMJJMOJBK;
			}
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JPCDKDEOKMG.JBNLGMDCFFI);
			HCIOMAKAPCO dataById2 = LKPKEOCIFAI.FAFICHJNOEC.GetDataById(dataById.LLCFCPHDLLG);
			uint num = 0u;
			if (dataById2 != null)
			{
				uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
				for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
				{
					CIIAEPABMND dataById3 = LKPKEOCIFAI.GBEBGDKLMFH.GetDataById(dataById2.BJHIGAPDGBP[i]);
					if (level == dataById3.GAKNJLEKKNA)
					{
						num = dataById3.HKCNNCKBHPM;
						break;
					}
				}
			}
			return DOIHOGIHGIF.HBLNPFHKONK + num;
		}
		return PLIAKPIMEOB.BDJMJJMOJBK;
	}

	public bool BPNOGEEJGHH()
	{
		if (GBANACKJLMJ != 0)
		{
			EHCKIANMLHP eHCKIANMLHP = Singleton<EEDEOLNDCFF>.Instance.LHIHDCMGHKL(GBANACKJLMJ);
			if (eHCKIANMLHP != null)
			{
				return eHCKIANMLHP.DLNMMODBIIJ > 0;
			}
		}
		return false;
	}

	public void CEEEJPLHKLN(int MHNEDBJJAJC)
	{
		if (LJFHMANBFNC != null && LJFHMANBFNC.IGAHIEELFOG <= 0 && PLIAKPIMEOB.KFPDGCBMIFK.Contains((uint)MHNEDBJJAJC))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(813));
			return;
		}
		KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(MHNEDBJJAJC, FHJLLIHHFIA: true);
		if (kIGIFPPMDJM != null)
		{
			Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE(MHNEDBJJAJC, (int)(EEPLAOHGEHM(PLIAKPIMEOB) + kIGIFPPMDJM.DNODFMAFGGN), (int)PLIAKPIMEOB.IHCHOJFOAAJ);
			return;
		}
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(MHNEDBJJAJC);
		if (dataById != null)
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)dataById.IHCHOJFOAAJ, (int)(EEPLAOHGEHM(PLIAKPIMEOB) + dataById.DNODFMAFGGN));
		}
	}

	public void DFKLLPGLBBA(HNOIJIAPLAD PLIAKPIMEOB, OJKLJBHFLLF LJFHMANBFNC, CNIHEGJDDHA DOIHOGIHGIF, bool KMPLDBMJEPL)
	{
		MPCNKJNKGOL(PLIAKPIMEOB, LJFHMANBFNC, KMPLDBMJEPL);
		if (DOIHOGIHGIF != null)
		{
			if (DOIHOGIHGIF.PAPJDGEPNMB == 3)
			{
				PAPJDGEPNMB = BEMHCAKCPHL.HideStory;
			}
			else if (DOIHOGIHGIF.HFBJFLFAOCI())
			{
				PAPJDGEPNMB = BEMHCAKCPHL.Story;
			}
			else if (DOIHOGIHGIF.PAPJDGEPNMB == 13)
			{
				PAPJDGEPNMB = BEMHCAKCPHL.Puzzle;
			}
			else
			{
				PAPJDGEPNMB = BEMHCAKCPHL.Chapter;
			}
			this.DOIHOGIHGIF = DOIHOGIHGIF;
		}
		if (JPCDKDEOKMG.ONMOPBIIKHF == 563)
		{
			bool flag = Singleton<ANLAMDLLMCM>.Instance.PEFGEBGDCDB(this.DOIHOGIHGIF);
			bool flag2 = Singleton<ANLAMDLLMCM>.Instance.CKGDAKEKHOD(this.DOIHOGIHGIF);
			bool flag3 = Singleton<MGAKAMGODCN>.Instance.ICBMEGOGAGN(this.DOIHOGIHGIF, out var EHLKBLKIECO) > 0;
			if (flag & flag2)
			{
				CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(103001);
				if (flag3)
				{
					CIJNKIBPJNL.text = EHLKBLKIECO;
				}
			}
			else if (!flag && !flag2 && DOIHOGIHGIF != null)
			{
				CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(600003, this.DOIHOGIHGIF.DOOMPPCCIDO);
			}
			else if (!flag)
			{
				CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(600001);
			}
			else if (!flag2 && DOIHOGIHGIF != null)
			{
				CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(600002, this.DOIHOGIHGIF.DOOMPPCCIDO);
			}
		}
		else if (JPCDKDEOKMG.ONMOPBIIKHF == 10050)
		{
			PAPJDGEPNMB = BEMHCAKCPHL.MultiWave;
			FPNOAJFOKGN fPNOAJFOKGN = (FPNOAJFOKGN)LOCOPFKAMLB.LCHDHKPOFMB;
			if (fPNOAJFOKGN != null && !(this.KMPLDBMJEPL = fPNOAJFOKGN.PCPFALMGEFF))
			{
				if (!fPNOAJFOKGN.FPHNGGPBMCH())
				{
					string format = HOMJKCMHFCE.OEFJKLGKDEC(350009);
					string arg = NJLJGIPKOMP.DPNHHMCGAOC(fPNOAJFOKGN.NNOHILKBAPC.EPLGFLLACCI);
					string text = string.Format(format, arg);
					CIJNKIBPJNL.text = text;
				}
				else
				{
					CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(350101);
				}
			}
		}
		else if (this.KMPLDBMJEPL)
		{
			if (DOIHOGIHGIF != null && DOIHOGIHGIF.PAPJDGEPNMB == 4 && DOIHOGIHGIF.ABJHPHDOJHB != 0 && Singleton<ANLAMDLLMCM>.Instance.MCOPGGAFGHL(this.DOIHOGIHGIF.IHCHOJFOAAJ) == DOIHOGIHGIF.ABJHPHDOJHB)
			{
				this.KMPLDBMJEPL = false;
				CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(103001);
			}
		}
		else
		{
			CIJNKIBPJNL.text = HOMJKCMHFCE.OEFJKLGKDEC(24);
		}
		HNPDKPBBNJF.EJIOKCJNFOL(FEGGLCBHDKJ, KMPLDBMJEPL);
		FPNPPHIPMGF(NGAHDLCHJLE, !this.KMPLDBMJEPL);
		FPNPPHIPMGF(DKLLIFELCKK, ECACABAAFDJ: false);
	}

	private void FPNPPHIPMGF(Transform PPJGFEAOAKE, bool ECACABAAFDJ)
	{
		PPJGFEAOAKE.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public int EMMECJLPLJO(int PAPJDGEPNMB)
	{
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and Obj
		//IL_0021: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)((uint[])/*Error near IL_000b: Stack underflow*/)[/*Error near IL_000b: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001a: Stack underflow*/% /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		RepeatedField<uint> repeatedField = default;
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_001f: Stack underflow*/) <= Unsafe.As<RepeatedField<uint>, UIntPtr>(ref repeatedField))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0023: Stack underflow*/ >= 54)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0028: Stack underflow*/ > /*Error near IL_0028: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private bool DNCFLDFHGNE(int ILNHDCLEADE)
	{
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(PLIAKPIMEOB.MFLGAMGFFAL, 0L) < ILNHDCLEADE * PLIAKPIMEOB.KLAEPHABIBA)
		{
			if (PLIAKPIMEOB.MFLGAMGFFAL == 2)
			{
				Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
			}
			else
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(PLIAKPIMEOB.MFLGAMGFFAL);
				if (dataById == null)
				{
					return false;
				}
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(194006, dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
			return false;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
		return true;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NCCEDEJLADO();
	}

	public void MNAMKOALMAB()
	{
		if (PLIAKPIMEOB.IMEAODHGMCO != 0)
		{
			HDPNALIPAIH = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PLIAKPIMEOB.IMEAODHGMCO, MDNIILLFDAD: false, 0L);
		}
		else
		{
			HDPNALIPAIH = 0;
		}
		if (MKFGBDDLABB == 0)
		{
			if (JPCDKDEOKMG.ONMOPBIIKHF == 563 || JPCDKDEOKMG.ONMOPBIIKHF == 657 || JPCDKDEOKMG.ONMOPBIIKHF == 3053 || JPCDKDEOKMG.ONMOPBIIKHF == 109)
			{
				if (LJFHMANBFNC.IGAHIEELFOG <= 0 && PLIAKPIMEOB.AEKEJJMGOAH != 0)
				{
					HILJNGEIOLC = PLIAKPIMEOB.AEKEJJMGOAH;
					CACGIHAGBCI = PLIAKPIMEOB.PNGLPEHOINE;
				}
				else
				{
					HILJNGEIOLC = PLIAKPIMEOB.IMEAODHGMCO;
					CACGIHAGBCI = PLIAKPIMEOB.JNELCBJGAKC;
				}
				if (HILJNGEIOLC != 0)
				{
					HDPNALIPAIH = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(HILJNGEIOLC, MDNIILLFDAD: false, 0L);
				}
				FPNPPHIPMGF(ADJPNNADOCP, HILJNGEIOLC != 0 && CACGIHAGBCI != 0);
				if (HILJNGEIOLC != 0)
				{
					HDPNALIPAIH = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(HILJNGEIOLC, MDNIILLFDAD: false, 0L);
					FPNPPHIPMGF(ADJPNNADOCP, HILJNGEIOLC != 0 && CACGIHAGBCI != 0);
					if (HILJNGEIOLC != 0)
					{
						CMFAAAAEAMF.sprite = APCFNMEIDEM.JDOODAFMHIC(HILJNGEIOLC);
						AGBBIOKBAGB.text = MHCKECCEIAH.DCGHMCOFJIE((int)CACGIHAGBCI);
						AGBBIOKBAGB.color = ((HDPNALIPAIH < CACGIHAGBCI) ? OGHFECDKBND.PKGCJACBLPD : HLPGAJJPCLI);
						EDOCBKNFKEA.color = ((HDPNALIPAIH < CACGIHAGBCI) ? OGHFECDKBND.PKGCJACBLPD : MBIOOMEIIGF);
					}
				}
			}
			else
			{
				CACGIHAGBCI = PLIAKPIMEOB.JNELCBJGAKC;
				FPNPPHIPMGF(ADJPNNADOCP, ECACABAAFDJ: false);
			}
		}
		else
		{
			CACGIHAGBCI = (uint)Mathf.Floor(PLIAKPIMEOB.JNELCBJGAKC * MKFGBDDLABB);
			FPNPPHIPMGF(ADJPNNADOCP, PLIAKPIMEOB.IMEAODHGMCO != 0 && CACGIHAGBCI != 0);
			if (PLIAKPIMEOB.IMEAODHGMCO != 0)
			{
				CMFAAAAEAMF.sprite = APCFNMEIDEM.JDOODAFMHIC(PLIAKPIMEOB.IMEAODHGMCO);
				AGBBIOKBAGB.text = MHCKECCEIAH.DCGHMCOFJIE((int)CACGIHAGBCI);
				AGBBIOKBAGB.color = ((HDPNALIPAIH < CACGIHAGBCI) ? OGHFECDKBND.PKGCJACBLPD : HLPGAJJPCLI);
				EDOCBKNFKEA.color = ((HDPNALIPAIH < CACGIHAGBCI) ? OGHFECDKBND.PKGCJACBLPD : MBIOOMEIIGF);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		FJCKNDEFDKB();
		LBCCEJJHPBL();
		KMDLPKKMIKO();
		IFIICBLNEDC();
		DAHGEMHLLEL();
	}

	private void NLDOADIGHNG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEF*/;
	}

	private void LMLBHCCGMFD()
	{
		BGLJBHADDFN bGLJBHADDFN = (BGLJBHADDFN)LOCOPFKAMLB.LCHDHKPOFMB;
		HNOIJIAPLAD hNOIJIAPLAD = bGLJBHADDFN.AFEFBLCNOHI();
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = bGLJBHADDFN.PJKHDKCDLGM();
			if (oJKLJBHFLLF != null)
			{
				bool flag = bGLJBHADDFN.IGEOKNILOCF();
				MPCNKJNKGOL(hNOIJIAPLAD, oJKLJBHFLLF, flag);
				DFKLLPGLBBA(hNOIJIAPLAD, oJKLJBHFLLF, bGLJBHADDFN.AJCPPBPLIMA(), flag);
				CIJNKIBPJNL.text = bGLJBHADDFN.FDEKOEECKGB();
				HNPDKPBBNJF.EJIOKCJNFOL(FEGGLCBHDKJ, flag);
				FPNPPHIPMGF(NGAHDLCHJLE, !flag);
				FPNPPHIPMGF(DKLLIFELCKK, ECACABAAFDJ: false);
			}
		}
	}

	public void NCCEDEJLADO()
	{
		KNPGPGKIGOM = Singleton<KILGDGPEMBF>.Instance.EDCBMGDOMME;
		_ = JPCDKDEOKMG.ONMOPBIIKHF;
		_ = 10050;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MNAMKOALMAB();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void PNNLCFCEPLF(GameObject PJIBLJBPEAO)
	{
		HNDIFJJIKBI(!FACAEDKKJBI);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNINCJKMALP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Raid");
		NCHPDJBFEPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Desc");
		NNECMNMADMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FirstDrop");
		OKPDIGJEKKB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_FirstDrop");
		FNAICLPGFJO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Enemy");
		CMAIEMOHENC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Enemy");
		NAOJIKOGCMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Target");
		JCBBJGAKIOL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Target");
		DEFEKCCEGHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Drop");
		JICKFIDGJGK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Drop");
		CMFAAAAEAMF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_StaminaIcon");
		EDOCBKNFKEA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostHint");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_Desc");
		AMENNAHDIBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FirstRewardTopTitleTittle");
		CIJNKIBPJNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockedDesc");
		MLDOCMPIOJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnLockedDesc");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AGBBIOKBAGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StaminaCost");
		MBLNEFGPMEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardTopTitleTittle");
		GEMEEGPGDLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TopTitleTittle");
		MIBNHBDPFHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TopTitleTittle1");
		ADJPNNADOCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stamina");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		KLGPDLHHNBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeContent");
		AANNLLBCPNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyContent");
		JNLBDJOCENB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropContent");
		KCIKHAJAENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FirstDropContent");
		JAKBNMHKFKL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_EnemyList");
		OOOBJGHAEEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropList");
		OPKAKDPBFLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FirstDropList");
		PKIPOLOAHLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeList");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		DKLLIFELCKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlocked");
		FEGGLCBHDKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Start");
		NHCHILCKDAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RaidBattle");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		PLPKMEIJIEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_During");
		BNLMHKEMEKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Buff");
		CMOCMIIIIKD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuffNum");
		IDPOFANMEII = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Raid");
		NGNPMGJDMDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WinTarget");
		KICFFPPPMPJ = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_WinTarget");
		HFLGLJBNFBP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WinTarget");
		KOCPFDNNGBF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_WinTarget");
		OFLOCGEBAJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mRaycast_Close");
		NDKPHIEHIIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameLayer");
		GMBKDLDODFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MultiDefenseContent");
		POMMBMKFGKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HeroMode");
		OHOIBBHKFJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnClose_PS");
		OBANLENCAGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnStart_PS");
	}

	[CompilerGenerated]
	private void HHLKBHJIABC(GameObject PJIBLJBPEAO)
	{
		AGOIKLHPIGB(!GPDCPLHDIMG);
	}

	[CompilerGenerated]
	private void AFLNALJIAAE(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEF*/;
	}

	private void NLDOADIGHNG()
	{
		if (JJKNCOLEFOO != null)
		{
			JJKNCOLEFOO(obj: false);
		}
		LOCOPFKAMLB.JJKNCOLEFOO = null;
		OBBAHOMKLNP();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HEIOIBOCHLK();
	}

	[CompilerGenerated]
	private int PPJADMAEEFA(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML);
		int num = EMMECJLPLJO(dataById.PAPJDGEPNMB);
		int num2 = EMMECJLPLJO(dataById2.PAPJDGEPNMB);
		if (num == num2)
		{
			if (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL)
			{
				if (dataById.IHCHOJFOAAJ <= dataById2.IHCHOJFOAAJ)
				{
					return -1;
				}
				return 1;
			}
			if (dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL)
			{
				return -1;
			}
			return 1;
		}
		if (num >= num2)
		{
			return -1;
		}
		return 1;
	}

	public MJHJCPICCOD MEIOMLCAPKL(int KOKKEMABOMA, int KKNJLNOCKJM, bool LDIKKALICGJ)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return null;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 20)
		{
			MJHJCPICCOD mJHJCPICCOD = ((!LDIKKALICGJ) ? new MJHJCPICCOD(OOOBJGHAEEI, OCGOGGDCOFE: true) : new MJHJCPICCOD(OPKAKDPBFLM, OCGOGGDCOFE: true));
			mJHJCPICCOD.HGPHAOJIIHC(oIJFLKHENML.FJOHFBDLKDH[0], 1, null, NCJKIJFDPJD: true, null);
			return mJHJCPICCOD;
		}
		MJHJCPICCOD mJHJCPICCOD2 = ((!LDIKKALICGJ) ? new MJHJCPICCOD(OOOBJGHAEEI, OCGOGGDCOFE: true) : new MJHJCPICCOD(OPKAKDPBFLM, OCGOGGDCOFE: true));
		mJHJCPICCOD2.OEFDOBHINHI((uint)KOKKEMABOMA, KKNJLNOCKJM, 0L);
		return mJHJCPICCOD2;
	}

	public static void GEBCHJCADBP(int ONMOPBIIKHF, JOPIFKDFMPK MMKMILOCJPA, OJKLJBHFLLF LJFHMANBFNC, bool KMPLDBMJEPL, Action<bool> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		NGKIOALGDEM lCHDHKPOFMB = new NGKIOALGDEM
		{
			ONMOPBIIKHF = (uint)ONMOPBIIKHF,
			PLIAKPIMEOB = null,
			EFOHIOJJCEB = MMKMILOCJPA,
			LJFHMANBFNC = LJFHMANBFNC,
			DOIHOGIHGIF = null,
			KMPLDBMJEPL = KMPLDBMJEPL,
			JJKNCOLEFOO = JJKNCOLEFOO,
			JAEMDMDODPI = false,
			LCHDHKPOFMB = LCHDHKPOFMB
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDetailDialog, lCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(1802u, null);
	}

	public static void MEGDCOIDKJF(int ONMOPBIIKHF, Action<bool> JJKNCOLEFOO, bool JAEMDMDODPI, INCLPOCEGID LCHDHKPOFMB)
	{
		NGKIOALGDEM lCHDHKPOFMB = new NGKIOALGDEM
		{
			ONMOPBIIKHF = (uint)ONMOPBIIKHF,
			PLIAKPIMEOB = LCHDHKPOFMB.AFEFBLCNOHI(),
			EFOHIOJJCEB = null,
			LJFHMANBFNC = LCHDHKPOFMB.PJKHDKCDLGM(),
			DOIHOGIHGIF = null,
			KMPLDBMJEPL = LCHDHKPOFMB.IGEOKNILOCF(),
			JJKNCOLEFOO = JJKNCOLEFOO,
			JAEMDMDODPI = JAEMDMDODPI,
			LCHDHKPOFMB = LCHDHKPOFMB
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDetailDialog, lCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(1802u, null);
	}

	public void JFACNCFKAOH(bool JNFINIOCLBP)
	{
		GOLBDCAIOII = JNFINIOCLBP;
		FPNPPHIPMGF(PKIPOLOAHLH, GOLBDCAIOII);
		FPNPPHIPMGF(GMBKDLDODFM, GOLBDCAIOII);
		JCBBJGAKIOL.SetBool("Selected", GOLBDCAIOII);
		KMDLPKKMIKO();
	}

	public void MPCNKJNKGOL(HNOIJIAPLAD PLIAKPIMEOB, OJKLJBHFLLF LJFHMANBFNC, bool KMPLDBMJEPL)
	{
		this.PLIAKPIMEOB = PLIAKPIMEOB;
		this.LJFHMANBFNC = LJFHMANBFNC;
		this.KMPLDBMJEPL = KMPLDBMJEPL;
		LDIKKALICGJ = this.PLIAKPIMEOB.DFIPPKOLGFJ.Count > 0 && this.LJFHMANBFNC.IGAHIEELFOG <= 0;
		OJCACILGLCI = HOMJKCMHFCE.JPIBJONFMDH(this.PLIAKPIMEOB.DABMILPHGHA);
		if (this.PLIAKPIMEOB.IMEAODHGMCO != 0)
		{
			HDPNALIPAIH = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(this.PLIAKPIMEOB.IMEAODHGMCO, MDNIILLFDAD: false, 0L);
		}
		else
		{
			HDPNALIPAIH = 0;
		}
	}

	public List<IBHGGKEBMOB> NDNKBLCLEAO(List<IBHGGKEBMOB> JPFCMHEDDEJ)
	{
		List<IBHGGKEBMOB> list = new List<IBHGGKEBMOB>();
		if (JPFCMHEDDEJ != null)
		{
			foreach (IBHGGKEBMOB item in JPFCMHEDDEJ)
			{
				list.Add(item);
			}
			list.Sort((IBHGGKEBMOB a, IBHGGKEBMOB b) =>
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.CICBJAGANKJ);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.CICBJAGANKJ);
				if (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL)
				{
					if (dataById.IHCHOJFOAAJ <= dataById2.IHCHOJFOAAJ)
					{
						return -1;
					}
					return 1;
				}
				return (dataById.LLHOLOLDGHL > dataById2.LLHOLOLDGHL) ? 1 : (-1);
			});
		}
		return list;
	}

	public void EFPAFAJKLJK()
	{
		StageOther fAGMGGJEEDO = null;
		if (LOCOPFKAMLB != null && Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JPCDKDEOKMG.JBNLGMDCFFI))
		{
			fAGMGGJEEDO = new StageOther
			{
				HeroChapter = new GNFFBFNENGG
				{
					HLGOBEKGCCA = JPCDKDEOKMG.JBNLGMDCFFI,
					BMHJNOCAMED = true,
					BAOEPAKCDLP = Singleton<AccountNetCmdHandler>.Instance.GetLevel()
				}
			};
		}
		Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(PLIAKPIMEOB, LJFHMANBFNC, (DOIHOGIHGIF != null) ? DOIHOGIHGIF.IHCHOJFOAAJ : 0u, GOLHHIBEAII: false, fAGMGGJEEDO);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void FMPOCHECAFN()
	{
		if (Singleton<KPCJJPMADCP>.Instance.PPDCBHLDMGC(PLIAKPIMEOB))
		{
			if (LOCOPFKAMLB.LCHDHKPOFMB is INCLPOCEGID iNCLPOCEGID)
			{
				iNCLPOCEGID.BBHGCOOAMNI();
			}
			else if (DOIHOGIHGIF != null)
			{
				NJICFDLKCPN();
			}
		}
	}

	private void NHGFCGPKFNB()
	{
		//IL_000c: Invalid comparison between Unknown and F4
		_ = 740631078;
		if ((float)/*Error near IL_000e: Stack underflow*/ >= 9.826605E-10f)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_000f: Unknown opcode: 0xE1*/;
	}

	public void AGOIKLHPIGB(bool JNFINIOCLBP)
	{
		GPDCPLHDIMG = JNFINIOCLBP;
		FPNPPHIPMGF(JAKBNMHKFKL.transform, GPDCPLHDIMG);
		CMAIEMOHENC.SetBool("Selected", GPDCPLHDIMG);
	}

	private void OJIOENJNPGE()
	{
		if (JPCDKDEOKMG.ONMOPBIIKHF != 119)
		{
			return;
		}
		INCLPOCEGID iNCLPOCEGID = (INCLPOCEGID)LOCOPFKAMLB.LCHDHKPOFMB;
		HNOIJIAPLAD hNOIJIAPLAD = iNCLPOCEGID.AFEFBLCNOHI();
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = iNCLPOCEGID.PJKHDKCDLGM();
			if (oJKLJBHFLLF != null)
			{
				bool kMPLDBMJEPL = iNCLPOCEGID.IGEOKNILOCF();
				MPCNKJNKGOL(hNOIJIAPLAD, oJKLJBHFLLF, kMPLDBMJEPL);
				CIJNKIBPJNL.text = iNCLPOCEGID.FDEKOEECKGB();
				HNPDKPBBNJF.EJIOKCJNFOL(FEGGLCBHDKJ, KMPLDBMJEPL);
				FPNPPHIPMGF(NGAHDLCHJLE, !KMPLDBMJEPL);
				FPNPPHIPMGF(DKLLIFELCKK, ECACABAAFDJ: false);
			}
		}
	}

	public static void FOCOEGDFKCG(uint JBNLGMDCFFI, uint ONMOPBIIKHF, Action<bool> JJKNCOLEFOO, bool JAEMDMDODPI, INCLPOCEGID LCHDHKPOFMB)
	{
		NGKIOALGDEM lCHDHKPOFMB = new NGKIOALGDEM
		{
			JBNLGMDCFFI = JBNLGMDCFFI,
			ONMOPBIIKHF = ONMOPBIIKHF,
			EFOHIOJJCEB = null,
			DOIHOGIHGIF = null,
			PLIAKPIMEOB = LCHDHKPOFMB.AFEFBLCNOHI(),
			LJFHMANBFNC = LCHDHKPOFMB.PJKHDKCDLGM(),
			KMPLDBMJEPL = LCHDHKPOFMB.IGEOKNILOCF(),
			JJKNCOLEFOO = JJKNCOLEFOO,
			JAEMDMDODPI = JAEMDMDODPI,
			LCHDHKPOFMB = LCHDHKPOFMB
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDetailDialog, lCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.SendMessage(1802u, null);
	}

	public void NJICFDLKCPN()
	{
		if (DOIHOGIHGIF == null || PLIAKPIMEOB == null)
		{
			return;
		}
		HDPFNLOBAJL.OFDKEAHPHBP oFDKEAHPHBP = new HDPFNLOBAJL.OFDKEAHPHBP();
		oFDKEAHPHBP.BNPENNEIKKM = 1u;
		uint num = (uint)Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(PLIAKPIMEOB.MFLGAMGFFAL, 0L);
		if (num == 0)
		{
			num = 1u;
		}
		oFDKEAHPHBP.MDOLOIJLDHE = num;
		oFDKEAHPHBP.BFJLACHNEHM = PLIAKPIMEOB.MFLGAMGFFAL;
		oFDKEAHPHBP.BFLFFCKNHKG = PLIAKPIMEOB.KLAEPHABIBA;
		oFDKEAHPHBP.HOLNGGADBOO = JCIAHONNLGG;
		oFDKEAHPHBP.KPFOMAHDJOL = true;
		oFDKEAHPHBP.KCPMDLDAPKL = (int ILNHDCLEADE) =>
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(PLIAKPIMEOB.MFLGAMGFFAL, 0L) < ILNHDCLEADE * PLIAKPIMEOB.KLAEPHABIBA)
			{
				if (PLIAKPIMEOB.MFLGAMGFFAL == 2)
				{
					Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
				}
				else
				{
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(PLIAKPIMEOB.MFLGAMGFFAL);
					if (dataById == null)
					{
						return false;
					}
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(194006, dataById.LOFOELMBDBM.EFBNCCHMFCE));
				}
				return false;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
			return true;
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDialog, oFDKEAHPHBP);
	}

	public void HLONHECEFGE(JOPIFKDFMPK EFOHIOJJCEB, OJKLJBHFLLF LJFHMANBFNC, bool KMPLDBMJEPL)
	{
		PLIAKPIMEOB = EFOHIOJJCEB.HPOFMLPILJM;
		this.LJFHMANBFNC = LJFHMANBFNC;
		this.KMPLDBMJEPL = KMPLDBMJEPL;
		LDIKKALICGJ = !EFOHIOJJCEB.ANCLLGMIGPE;
		OJCACILGLCI = HOMJKCMHFCE.JPIBJONFMDH(PLIAKPIMEOB.DABMILPHGHA);
		if (PLIAKPIMEOB.IMEAODHGMCO != 0)
		{
			HDPNALIPAIH = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PLIAKPIMEOB.IMEAODHGMCO, MDNIILLFDAD: false, 0L);
		}
		else
		{
			HDPNALIPAIH = 0;
		}
	}
}
