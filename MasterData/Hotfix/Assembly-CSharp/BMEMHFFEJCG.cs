using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMEMHFFEJCG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EAPMABGIMMP
	{
		public BMEMHFFEJCG _003C_003E4__this;

		public MDFIIILLOFK item;

		public EAPMABGIMMP()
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

		internal void LBPCBMGKOMA(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			foreach (LoopGridViewItem item in _003C_003E4__this.DFJJBDGADEK.MPMPDFCPKKC())
			{
				((MDFIIILLOFK)item.DMLAAAJAFLL).OCJHPGDFPFE(JGOFOKFGDKI: false);
			}
			this.item.OCJHPGDFPFE(JGOFOKFGDKI: true);
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(this.item.FNLJDLKIKKN.IGFMMBDNPIB);
			if (dataById != null)
			{
				CGBMGEDJEOK.PEFGABHKBJH(dataById.OALBLBHCHJH);
			}
		}
	}

	private List<PLOJKOEJAOA> MIOJHOOFLKJ = new List<PLOJKOEJAOA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private SuperGridScrollerController DFJJBDGADEK;

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void ANCFMKDKFHO()
	{
		MIOJHOOFLKJ.Clear();
		foreach (uint item in LKPKEOCIFAI.LLLOCNKHGLC.GetDataById(0L).BJHIGAPDGBP)
		{
			PLOJKOEJAOA dataById = LKPKEOCIFAI.MMHBENPDBGK.GetDataById(item);
			MIOJHOOFLKJ.Add(dataById);
		}
		MIOJHOOFLKJ.OrderBy((PLOJKOEJAOA s) => s.DGHHDPMHDAG);
		DFJJBDGADEK.NDHGHLJMJKB = MIOJHOOFLKJ.Count;
		DFJJBDGADEK.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		DFJJBDGADEK.FNDPOPNPFMI = IMEGMNLEKDE;
		DFJJBDGADEK.PLPAJEHLGFB = IBKHNIKNMJB;
		ANCFMKDKFHO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		DFJJBDGADEK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Music");
	}

	public BMEMHFFEJCG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -1;
		/*Error near IL_0009: Invalid branch target*/;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MIOJHOOFLKJ.Count && OIAPNLFMIFI.DMLAAAJAFLL is MDFIIILLOFK mDFIIILLOFK)
		{
			PLOJKOEJAOA pLOJKOEJAOA = MIOJHOOFLKJ.get_Item(JFDBEBMJNEE);
			mDFIIILLOFK.CNOJEBGJKCK(JFDBEBMJNEE, pLOJKOEJAOA, HEILKBKFABI);
			mDFIIILLOFK.OCJHPGDFPFE(pLOJKOEJAOA.IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.JPPCOGOEHBP);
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

	private void HEILKBKFABI(MDFIIILLOFK OIAPNLFMIFI)
	{
		EAPMABGIMMP CS_0024_003C_003E8__locals8 = new EAPMABGIMMP();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.item = OIAPNLFMIFI;
		if (CS_0024_003C_003E8__locals8.item.JGHOMMNALCB < 0 || CS_0024_003C_003E8__locals8.item.JGHOMMNALCB >= MIOJHOOFLKJ.Count)
		{
			return;
		}
		Singleton<EBENCENPCAO>.Instance.NDNMIGGAKEP(CS_0024_003C_003E8__locals8.item.FNLJDLKIKKN.IHCHOJFOAAJ, (int ret) =>
		{
			if (ret == -1000001)
			{
				foreach (LoopGridViewItem item in CS_0024_003C_003E8__locals8._003C_003E4__this.DFJJBDGADEK.MPMPDFCPKKC())
				{
					((MDFIIILLOFK)item.DMLAAAJAFLL).OCJHPGDFPFE(JGOFOKFGDKI: false);
				}
				CS_0024_003C_003E8__locals8.item.OCJHPGDFPFE(JGOFOKFGDKI: true);
				PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(CS_0024_003C_003E8__locals8.item.FNLJDLKIKKN.IGFMMBDNPIB);
				if (dataById != null)
				{
					CGBMGEDJEOK.PEFGABHKBJH(dataById.OALBLBHCHJH);
				}
			}
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
