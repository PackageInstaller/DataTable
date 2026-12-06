using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMOCHLMHCLI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<JBMCOJOIJKO.FNFAPNNDOMG.EAPPPOANJFB> OAPBCIMJGOG = new List<JBMCOJOIJKO.FNFAPNNDOMG.EAPPPOANJFB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform HFGHFMJGDEH;

	private RectTransform OOMFNDCEKIO;

	private RectTransform NFKIDPLLFGA;

	private SuperChatScrollerController MPCJMMDFFOC;

	[CompilerGenerated]
	private void DBGJFANBGJD(GameObject PJIBLJBPEAO)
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
	private void JKJBPCKDIHN(GameObject PJIBLJBPEAO)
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
		MPCJMMDFFOC.FNDPOPNPFMI = null;
		MPCJMMDFFOC.PLPAJEHLGFB = null;
	}

	public HMOCHLMHCLI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		BKLNOBHICGJ();
		BLNADMDHGNK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		MPCJMMDFFOC = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_GrpList");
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

	private void KFPHNKPNIPP(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		LFHEGDJMEEL iMBDBDFDNLH = new LFHEGDJMEEL(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void BLNADMDHGNK()
	{
		OAPBCIMJGOG.Sort((JBMCOJOIJKO.FNFAPNNDOMG.EAPPPOANJFB a, JBMCOJOIJKO.FNFAPNNDOMG.EAPPPOANJFB b) =>
		{
			HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(a.MCECGOJNAPA);
			HCPMEFFIMNA dataById2 = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(b.MCECGOJNAPA);
			if (a.CGNAHFNJAJG > 0 && b.CGNAHFNJAJG > 0)
			{
				if (a.CGNAHFNJAJG <= b.CGNAHFNJAJG)
				{
					return 1;
				}
				return -1;
			}
			if (a.CGNAHFNJAJG == -1 && b.CGNAHFNJAJG == -1)
			{
				if (dataById.PAPJDGEPNMB != dataById2.PAPJDGEPNMB)
				{
					if (dataById.PAPJDGEPNMB <= dataById2.PAPJDGEPNMB)
					{
						return 1;
					}
					return -1;
				}
				if (a.MCECGOJNAPA != b.MCECGOJNAPA)
				{
					if (a.MCECGOJNAPA <= b.MCECGOJNAPA)
					{
						return 1;
					}
					return -1;
				}
			}
			else
			{
				if (a.CGNAHFNJAJG > 0 && b.CGNAHFNJAJG == -1)
				{
					return -1;
				}
				if (a.CGNAHFNJAJG == -1 && b.CGNAHFNJAJG > 0)
				{
					return 1;
				}
			}
			return -1;
		});
		MPCJMMDFFOC.FHFAPLPACHG(OAPBCIMJGOG.Count);
		MPCJMMDFFOC.OOBMAFNFHCM();
		OOMFNDCEKIO.KJKHOEOBEPE(OAPBCIMJGOG.Count > 0);
		NFKIDPLLFGA.KJKHOEOBEPE(OAPBCIMJGOG.Count <= 0);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		((LFHEGDJMEEL)OIAPNLFMIFI.DMLAAAJAFLL).PKBKGFGNFBL(OAPBCIMJGOG.get_Item(JFDBEBMJNEE));
	}

	private void BKLNOBHICGJ()
	{
		MPCJMMDFFOC.FNDPOPNPFMI = KFPHNKPNIPP;
		MPCJMMDFFOC.PLPAJEHLGFB = IBKHNIKNMJB;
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
	}
}
