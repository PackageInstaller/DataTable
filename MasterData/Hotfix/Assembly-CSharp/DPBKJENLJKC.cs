using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPBKJENLJKC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class PLCKCAJEPCG
	{
		public BCNMFICECEA item;

		public DPBKJENLJKC _003C_003E4__this;

		public PLCKCAJEPCG()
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

		internal void PACMGOCKCJG(GameObject o)
		{
			_003C_003E4__this.CFHIPHDPNFF(item);
		}
	}

	private List<BCNMFICECEA> KNCOMHDPHMF = new List<BCNMFICECEA>();

	private BCNMFICECEA HIHBEPEMEPN;

	private List<int> INFLGIMLDOI = new List<int> { 410211, 410215, 410217 };

	private List<DABKOCNNJJI> LCFEFOBOPML = new List<DABKOCNNJJI>();

	private List<List<Tuple<LAPEEEBLNEP, Tuple<int, string>>>> ODMCBGLPLLM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild OOFABCBKAND;

	private RectTransform NMAFOLNPGIB;

	private RectTransform JEBCEHIOMLB;

	private Text IADLJMFMNIA;

	private RectTransform EMIBACPOLIB;

	private Text LAIGELNLMIO;

	private ScrollListChild BBGPCFDLODF;

	private RectTransform ILPFIDLMBNB;

	private RectTransform FOCPABDJDHJ;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform OOMFNDCEKIO;

	private SuperChatScrollerController BAGNFINAPIH;

	private SuperChatScrollerController HEPPMDBIOPO;

	private RectTransform DALLIKKLMGL;

	[CompilerGenerated]
	private void GHFDAINLKOB(GameObject PJIBLJBPEAO)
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

	private void IDJGOLPOECH(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < Singleton<HNODGCDADKL>.Instance.GMGHHEOHDJP.Count && OIAPNLFMIFI.DMLAAAJAFLL is JNIKCPNJFGK jNIKCPNJFGK)
		{
			uint eFKMMJGPOED = Singleton<HNODGCDADKL>.Instance.GMGHHEOHDJP.get_Item(JFDBEBMJNEE);
			jNIKCPNJFGK.PKBKGFGNFBL(eFKMMJGPOED);
		}
	}

	private void BLNADMDHGNK()
	{
		AGOKPEHJKJG();
	}

	private void KLFLMFDDIIE(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		JNIKCPNJFGK iMBDBDFDNLH = new JNIKCPNJFGK(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		OOFABCBKAND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabContent");
		NMAFOLNPGIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfoList");
		JEBCEHIOMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuff");
		IADLJMFMNIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buff");
		EMIBACPOLIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDebuff");
		LAIGELNLMIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DeBuff");
		BBGPCFDLODF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_InfoContent");
		ILPFIDLMBNB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReportList");
		FOCPABDJDHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuffList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		BAGNFINAPIH = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_BuffGrpList");
		HEPPMDBIOPO = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_ReportGrpList");
		DALLIKKLMGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReportNone");
	}

	private void MGKOLMDIEEN()
	{
		ILPFIDLMBNB.KJKHOEOBEPE(JLDANEKNAAH: true);
		ODMCBGLPLLM = Singleton<AIMDECDAPLD>.Instance.AFOHDCMAAPI();
		if (ODMCBGLPLLM.get_Item(0).Count <= 1)
		{
			ODMCBGLPLLM.RemoveAt(0);
		}
		if (ODMCBGLPLLM != null && ODMCBGLPLLM.Count > 0)
		{
			DALLIKKLMGL.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEPPMDBIOPO.NDHGHLJMJKB = ODMCBGLPLLM.Count;
			HEPPMDBIOPO.CHMBEHKCGJE(0, 0f);
			HEPPMDBIOPO.OOBMAFNFHCM();
		}
		else
		{
			DALLIKKLMGL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void EAIELJDFLDI()
	{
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
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		EAIELJDFLDI();
		PEFEECLIDJG();
		BLNADMDHGNK();
	}

	private void POCHJOGKNPL(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		NBPPALPHLLH iMBDBDFDNLH = new NBPPALPHLLH(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void LDNMOAFHJPK()
	{
		NMAFOLNPGIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		IIPNIKLEMEM dataById = LKPKEOCIFAI.JLMCEBIPGDF.GetDataById(Singleton<HNODGCDADKL>.Instance.PAPNJOHELJJ);
		if (dataById.PAPJDGEPNMB == 2)
		{
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: false);
			EMIBACPOLIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			LAIGELNLMIO.text = HOMJKCMHFCE.OEFJKLGKDEC(410175);
		}
		else
		{
			HCPMEFFIMNA dataById2 = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(dataById.INEFIDJFIOM);
			if (dataById2 != null)
			{
				JEBCEHIOMLB.KJKHOEOBEPE(dataById2.PAPJDGEPNMB == 1);
				EMIBACPOLIB.KJKHOEOBEPE(dataById2.PAPJDGEPNMB == 2);
				IADLJMFMNIA.text = dataById2.CKDEHPPKOEB.EFBNCCHMFCE;
				LAIGELNLMIO.text = dataById2.CKDEHPPKOEB.EFBNCCHMFCE;
			}
		}
		for (int i = 0; i < Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP.Count; i++)
		{
			DABKOCNNJJI dABKOCNNJJI = ((i < LCFEFOBOPML.Count) ? LCFEFOBOPML.get_Item(i) : new DABKOCNNJJI(BBGPCFDLODF.GHHMGPGKEBD()));
			dABKOCNNJJI.PKBKGFGNFBL(i);
			LCFEFOBOPML.Add(dABKOCNNJJI);
		}
		BBGPCFDLODF.GetComponent<AutoScrollFade>()?.JIIOAIEHLDE();
	}

	public DPBKJENLJKC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	[CompilerGenerated]
	private void MHGHJCJLAJJ(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (BCNMFICECEA item in KNCOMHDPHMF)
		{
			item.MHEEICBDOEE();
		}
		KNCOMHDPHMF.Clear();
		foreach (DABKOCNNJJI item2 in LCFEFOBOPML)
		{
			item2.MHEEICBDOEE();
		}
		LCFEFOBOPML.Clear();
	}

	private void PEFEECLIDJG()
	{
		BAGNFINAPIH.FNDPOPNPFMI = KLFLMFDDIIE;
		BAGNFINAPIH.PLPAJEHLGFB = IDJGOLPOECH;
		HEPPMDBIOPO.FNDPOPNPFMI = POCHJOGKNPL;
		HEPPMDBIOPO.PLPAJEHLGFB = EKKFALBBNGI;
	}

	private void AGOKPEHJKJG()
	{
		for (int i = 0; i < INFLGIMLDOI.Count; i++)
		{
			PLCKCAJEPCG CS_0024_003C_003E8__locals9 = new PLCKCAJEPCG();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			if (i >= KNCOMHDPHMF.Count)
			{
				Transform iIHMKDNGOAA = OOFABCBKAND.GHHMGPGKEBD();
				CS_0024_003C_003E8__locals9.item = new BCNMFICECEA(iIHMKDNGOAA);
				KNCOMHDPHMF.Add(CS_0024_003C_003E8__locals9.item);
			}
			else
			{
				CS_0024_003C_003E8__locals9.item = KNCOMHDPHMF.get_Item(i);
			}
			CS_0024_003C_003E8__locals9.item.JFDBEBMJNEE = i;
			CS_0024_003C_003E8__locals9.item.MGGIGOAKGDD(HOMJKCMHFCE.OEFJKLGKDEC(INFLGIMLDOI.get_Item(i)), i);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals9.item.ALCHCJOGCJF).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals9.item);
			};
		}
		CFHIPHDPNFF(KNCOMHDPHMF.get_Item(0));
	}

	private void CFHIPHDPNFF(BCNMFICECEA OIAPNLFMIFI)
	{
		if (HIHBEPEMEPN != null)
		{
			HIHBEPEMEPN.CHCPAPEHNOG(GFDABLKFBKG: false);
		}
		HIHBEPEMEPN = OIAPNLFMIFI;
		HIHBEPEMEPN.CHCPAPEHNOG(GFDABLKFBKG: true);
		NMAFOLNPGIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		ILPFIDLMBNB.KJKHOEOBEPE(JLDANEKNAAH: false);
		FOCPABDJDHJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (HIHBEPEMEPN.JFDBEBMJNEE)
		{
		case 0:
			LDNMOAFHJPK();
			break;
		case 1:
			MGKOLMDIEEN();
			break;
		case 2:
			EGEHLPDEONI();
			break;
		}
	}

	private void EGEHLPDEONI()
	{
		FOCPABDJDHJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (Singleton<HNODGCDADKL>.Instance.GMGHHEOHDJP.Count > 0)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			OOMFNDCEKIO.KJKHOEOBEPE(JLDANEKNAAH: true);
			BAGNFINAPIH.NDHGHLJMJKB = Singleton<HNODGCDADKL>.Instance.GMGHHEOHDJP.Count;
			BAGNFINAPIH.CHMBEHKCGJE(0, 0f);
			BAGNFINAPIH.OOBMAFNFHCM();
		}
		else
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			OOMFNDCEKIO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void EKKFALBBNGI(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < ODMCBGLPLLM.Count && OIAPNLFMIFI.DMLAAAJAFLL is NBPPALPHLLH nBPPALPHLLH)
		{
			nBPPALPHLLH.PKBKGFGNFBL(ODMCBGLPLLM.get_Item(JFDBEBMJNEE));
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
}
