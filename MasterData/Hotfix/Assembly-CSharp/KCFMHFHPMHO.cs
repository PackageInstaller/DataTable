using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCFMHFHPMHO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint DAMDDNBNJMP;

	private List<DCBAJINHCNB> LOKCHABMKLM = new List<DCBAJINHCNB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private void OONPCFFJLGJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	protected override void HEIOIBOCHLK()
	{
		OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.onClick.AddListener(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF1*/;
		});
		MDOKDHOMPNJ.onClick.AddListener(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF1*/;
		});
	}

	public KCFMHFHPMHO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		object[] array = BLBAOLKJKLI.CEGOMBCLFEM as object[];
		if (array == null || array.Length != 0)
		{
			DAMDDNBNJMP = (uint)array[0];
		}
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private new void OOBMAFNFHCM()
	{
		foreach (DCBAJINHCNB item in LOKCHABMKLM)
		{
			item.FCHGPGONDMM(IDJOLHPECMD: false);
		}
		if (DAMDDNBNJMP == 0)
		{
			return;
		}
		IList<uint> list = Singleton<IPOOJMGOLIE>.Instance.HADAMGIPHKM(DAMDDNBNJMP);
		if (list == null)
		{
			return;
		}
		DGKGGJCCNMH dGKGGJCCNMH = Singleton<IPOOJMGOLIE>.Instance.KGNNIJPIBCB(DAMDDNBNJMP);
		int count = list.Count;
		for (int i = 0; i <= count - 1; i++)
		{
			DGKGGJCCNMH dataById = LKPKEOCIFAI.MLOFPJNKNAO.GetDataById(list.get_Item(i));
			if (dataById == null)
			{
				break;
			}
			if (i >= LOKCHABMKLM.Count)
			{
				Transform iIHMKDNGOAA = FAALMOIFKAC.GHHMGPGKEBD();
				LOKCHABMKLM.Add(new DCBAJINHCNB(iIHMKDNGOAA));
			}
			bool cPIEJAMGDKA = false;
			if (dGKGGJCCNMH != null)
			{
				cPIEJAMGDKA = dGKGGJCCNMH.IHCHOJFOAAJ == dataById.IHCHOJFOAAJ;
			}
			DCBAJINHCNB dCBAJINHCNB = LOKCHABMKLM.get_Item(i);
			dCBAJINHCNB.FCHGPGONDMM(IDJOLHPECMD: true);
			dCBAJINHCNB.LPGHBBNLIFA(dataById, i + 1, cPIEJAMGDKA);
			dCBAJINHCNB.OOBMAFNFHCM();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GDAFPBPJKPG.onClick.RemoveAllListeners();
		MDOKDHOMPNJ.onClick.RemoveAllListeners();
		foreach (DCBAJINHCNB item in LOKCHABMKLM)
		{
			item.MHEEICBDOEE(HBBIHLOGEDB: true);
		}
		LOKCHABMKLM.Clear();
		DAMDDNBNJMP = 0u;
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}
}
