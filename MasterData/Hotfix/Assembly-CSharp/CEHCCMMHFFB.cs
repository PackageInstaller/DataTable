using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEHCCMMHFFB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class GFANHBNFPNL
	{
		public int tabIndex;

		public CEHCCMMHFFB _003C_003E4__this;

		internal void OADPFCCCEDM(int val)
		{
			_003C_003E4__this.AGDCGCBHABO(tabIndex);
		}

		public GFANHBNFPNL()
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

	private List<AGOFPLGPKPD> KOICADECPAO;

	private int CNJKOGLKGCP;

	private List<JKDALJHGKOK> HKLFBMKBBIC;

	private uint HOCFJKJDIDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private VirtualListEx JOGOJKNLNGP;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild PJELKAAHGML;

	private ScrollListChild FAALMOIFKAC;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CNJKOGLKGCP = -1;
		KOICADECPAO = new List<AGOFPLGPKPD>();
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		JOGOJKNLNGP.ABEOKLHACPO = IMEGMNLEKDE;
		JOGOJKNLNGP.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (KOICADECPAO != null)
		{
			for (int i = 0; i < KOICADECPAO.Count; i++)
			{
				KOICADECPAO.get_Item(i)?.MHEEICBDOEE();
			}
			KOICADECPAO.Clear();
		}
		HKLFBMKBBIC = null;
	}

	private List<JKDALJHGKOK> IMEKGDKOIGC()
	{
		List<JKDALJHGKOK> list = new List<JKDALJHGKOK>();
		List<uint> list2 = AKBJJOPGJOK.NEPJJFKMMAO();
		HOCFJKJDIDL = 0u;
		for (int i = 0; i < list2.Count; i++)
		{
			JKDALJHGKOK dataById = LKPKEOCIFAI.BPDJJOAJFLA.GetDataById(list2.get_Item(i));
			if (CNJKOGLKGCP == 0)
			{
				JHCFGJPMEPJ jHCFGJPMEPJ = dataById.NLKIIKFFHED;
				if (jHCFGJPMEPJ != null && jHCFGJPMEPJ.OMLJOLDNBOE?.Count == 0)
				{
					HOCFJKJDIDL++;
				}
				else
				{
					list.Add(dataById);
				}
			}
			else if (CNJKOGLKGCP == 1)
			{
				JHCFGJPMEPJ jHCFGJPMEPJ2 = dataById.JPIFFCGHOOJ;
				if (jHCFGJPMEPJ2 != null && jHCFGJPMEPJ2.OMLJOLDNBOE?.Count == 0)
				{
					HOCFJKJDIDL++;
				}
				else
				{
					list.Add(dataById);
				}
			}
		}
		return list;
	}

	private void GBLMPMMILEK(int JFDBEBMJNEE)
	{
		RectTransform component = FAALMOIFKAC.GetComponent<RectTransform>();
		GridLayoutGroup component2 = component.GetComponent<GridLayoutGroup>();
		component.anchoredPosition = new Vector2(y: (component2.spacing.y + component2.cellSize.y) * (float)(JFDBEBMJNEE - 1), x: component.anchoredPosition.x);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JOGOJKNLNGP = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_RewardList");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void EEBDGNBKAHC()
	{
		KOICADECPAO.Clear();
		List<int> list = new List<int> { 120062, 120063 };
		if (Singleton<IPEDFCLPJCD>.Instance.DNEIMDPHAFN.DJGPNFNMKKD == 1)
		{
			list = new List<int> { 120147, 120063 };
		}
		for (int i = 0; i <= 1; i++)
		{
			GFANHBNFPNL CS_0024_003C_003E8__locals4 = new GFANHBNFPNL();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.tabIndex = i;
			FADFLBJMJCN dMLAAAJAFLL = new FADFLBJMJCN
			{
				JGHOMMNALCB = i,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(i)),
				BPNKIHNBAED = (int val) =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.AGDCGCBHABO(CS_0024_003C_003E8__locals4.tabIndex);
				}
			};
			AGOFPLGPKPD item = new AGOFPLGPKPD(PJELKAAHGML.GHHMGPGKEBD(), dMLAAAJAFLL);
			KOICADECPAO.Add(item);
		}
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		PPNPHBBBEFH pPNPHBBBEFH = new PPNPHBBBEFH(FAALMOIFKAC.transform, FAALMOIFKAC.childItem);
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = pPNPHBBBEFH.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = pPNPHBBBEFH
		};
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		if (HKLFBMKBBIC != null && HKLFBMKBBIC.Count != 0)
		{
			JKDALJHGKOK dMLAAAJAFLL = HKLFBMKBBIC.get_Item(JFDBEBMJNEE);
			(FDMMKGKDJHI.DMLAAAJAFLL as PPNPHBBBEFH).PKBKGFGNFBL(dMLAAAJAFLL, CNJKOGLKGCP);
		}
	}

	private void AGDCGCBHABO(int KBELGNPGABH)
	{
		if (KBELGNPGABH != CNJKOGLKGCP && KBELGNPGABH >= 0 && KBELGNPGABH < KOICADECPAO.Count)
		{
			if (CNJKOGLKGCP >= 0 && CNJKOGLKGCP < KOICADECPAO?.Count && KOICADECPAO.get_Item(CNJKOGLKGCP) != null)
			{
				KOICADECPAO.get_Item(CNJKOGLKGCP).LIFGEAPPCNK(NGADOECMJMP: true);
			}
			CNJKOGLKGCP = KBELGNPGABH;
			if (KOICADECPAO.get_Item(CNJKOGLKGCP) != null)
			{
				KOICADECPAO.get_Item(CNJKOGLKGCP).LIFGEAPPCNK(NGADOECMJMP: false);
			}
			ADHEAJBCKNJ();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EEBDGNBKAHC();
		if (KOICADECPAO.Count > 0)
		{
			AGDCGCBHABO(0);
		}
	}

	public CEHCCMMHFFB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void ADHEAJBCKNJ()
	{
		HKLFBMKBBIC = IMEKGDKOIGC();
		JOGOJKNLNGP.NDHGHLJMJKB = HKLFBMKBBIC.Count;
		JOGOJKNLNGP.BHLFAFJOPOJ(1);
		JOGOJKNLNGP.OOBMAFNFHCM();
		MonoScrollerFadeManager component = FAALMOIFKAC.GetComponent<MonoScrollerFadeManager>();
		if (component != null)
		{
			component.enabled = false;
			component.enabled = true;
		}
		GBLMPMMILEK((int)(Singleton<IPEDFCLPJCD>.Instance.GJGAFFCOIPL - HOCFJKJDIDL));
	}
}
