using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCNDBJPFHJJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private sealed class DMKDOPDKOFF
	{
		public MPHIDDEJKGE PBHMOKHBOJH;

		public IIGDHHJMJBH FLCCGACBNMB;

		public bool BGLIGDKPKKL;

		public string POIIINPOLAK;

		public DMKDOPDKOFF()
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
	private sealed class MLDBLIILMHG
	{
		public List<MPHIDDEJKGE> ratingRules;

		public MCLOGLIHKEN record;

		public MLDBLIILMHG()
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

		internal bool HFGFMPKFOKB(MPHIDDEJKGE rule)
		{
			return rule.DDNHJMHGBNL == record.OJFCKKAHFIA;
		}

		internal int FJCHOMKHNBL(IIGDHHJMJBH left, IIGDHHJMJBH right)
		{
			LPKLGJFLIIF CS_0024_003C_003E8__locals6 = new LPKLGJFLIIF();
			CS_0024_003C_003E8__locals6.left = left;
			CS_0024_003C_003E8__locals6.right = right;
			MPHIDDEJKGE mPHIDDEJKGE = ratingRules.Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals6.left.DDNHJMHGBNL);
			MPHIDDEJKGE mPHIDDEJKGE2 = ratingRules.Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals6.right.DDNHJMHGBNL);
			int num = ((uint)(((int?)mPHIDDEJKGE?.DEKOOBFMHFD) ?? (-1))).CompareTo((uint)(((int?)mPHIDDEJKGE2?.DEKOOBFMHFD) ?? (-1)));
			if (num == 0)
			{
				return CS_0024_003C_003E8__locals6.left.DDNHJMHGBNL.CompareTo(CS_0024_003C_003E8__locals6.right.DDNHJMHGBNL);
			}
			return num;
		}
	}

	[CompilerGenerated]
	private sealed class LPKLGJFLIIF
	{
		public IIGDHHJMJBH left;

		public IIGDHHJMJBH right;

		internal bool KGPMPIJDMPC(MPHIDDEJKGE rule)
		{
			return rule.DDNHJMHGBNL == left.DDNHJMHGBNL;
		}

		internal bool DGLCKDIMCMG(MPHIDDEJKGE rule)
		{
			return rule.DDNHJMHGBNL == right.DDNHJMHGBNL;
		}

		public LPKLGJFLIIF()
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
	private sealed class MDOCBKCMJKP
	{
		public IIGDHHJMJBH rewardConfig;

		public MDOCBKCMJKP()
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

		internal bool BBHBHNLFEHF(MPHIDDEJKGE rule)
		{
			return rule.DDNHJMHGBNL == rewardConfig.DDNHJMHGBNL;
		}
	}

	private readonly BOIFGJEPIPJ JPCDKDEOKMG;

	private readonly List<DMKDOPDKOFF> NPKKHFDJMJP = new List<DMKDOPDKOFF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController CMKMNMPAKDE;

	protected override void FALCDMCOLAO()
	{
		if (CMKMNMPAKDE != null)
		{
			CMKMNMPAKDE.FNDPOPNPFMI = null;
			CMKMNMPAKDE.PLPAJEHLGFB = null;
			CMKMNMPAKDE.NBMOCKPCHGI();
			CMKMNMPAKDE.FHFAPLPACHG(0);
		}
		NPKKHFDJMJP.Clear();
		base.FALCDMCOLAO();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private static string CFLFNPLCEGB(MPHIDDEJKGE MOAJIEMGNMA, List<MPHIDDEJKGE> IEFIBAAOFJA)
	{
		if (MOAJIEMGNMA == null)
		{
			return string.Empty;
		}
		uint num = uint.MaxValue;
		if (IEFIBAAOFJA != null)
		{
			foreach (MPHIDDEJKGE item in IEFIBAAOFJA)
			{
				if (item != null && item.DEKOOBFMHFD > MOAJIEMGNMA.DEKOOBFMHFD && item.DEKOOBFMHFD < num)
				{
					num = item.DEKOOBFMHFD;
				}
			}
		}
		if (num != uint.MaxValue)
		{
			return $"{MOAJIEMGNMA.DEKOOBFMHFD}-{num - 1}";
		}
		return $"{MOAJIEMGNMA.DEKOOBFMHFD}+";
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void NFLKPGBCBDO()
	{
		NPKKHFDJMJP.Clear();
		if (!(CMKMNMPAKDE == null))
		{
			CMKMNMPAKDE.NBMOCKPCHGI();
			CMKMNMPAKDE.FHFAPLPACHG(0);
		}
	}

	public OCNDBJPFHJJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JPCDKDEOKMG = BLBAOLKJKLI.CEGOMBCLFEM as BOIFGJEPIPJ;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
		if (CMKMNMPAKDE != null)
		{
			CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		}
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		MLDBLIILMHG CS_0024_003C_003E8__locals22 = new MLDBLIILMHG();
		NFLKPGBCBDO();
		if (JPCDKDEOKMG == null || JPCDKDEOKMG.BHHGAOODPKH == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals22.ratingRules = Singleton<MHJIIPMGNOD>.Instance.KNHKOEKDCBI();
		List<IIGDHHJMJBH> list = Singleton<MHJIIPMGNOD>.Instance.GHCCPALIIPM(JPCDKDEOKMG.BHHGAOODPKH.OCEIGDEEDEI);
		if (CS_0024_003C_003E8__locals22.ratingRules == null || list == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals22.ratingRules.Sort((MPHIDDEJKGE left, MPHIDDEJKGE right) =>
		{
			int num3 = ((uint)(((int?)left?.DEKOOBFMHFD) ?? (-1))).CompareTo((uint)(((int?)right?.DEKOOBFMHFD) ?? (-1)));
			return (num3 == 0) ? ((uint)(((int?)left?.DDNHJMHGBNL) ?? (-1))).CompareTo((uint)(((int?)right?.DDNHJMHGBNL) ?? (-1))) : num3;
		});
		list.Sort((IIGDHHJMJBH left, IIGDHHJMJBH right) =>
		{
			LPKLGJFLIIF CS_0024_003C_003E8__locals25 = new LPKLGJFLIIF();
			CS_0024_003C_003E8__locals25.left = left;
			CS_0024_003C_003E8__locals25.right = right;
			MPHIDDEJKGE mPHIDDEJKGE3 = CS_0024_003C_003E8__locals22.ratingRules.Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals25.left.DDNHJMHGBNL);
			MPHIDDEJKGE mPHIDDEJKGE4 = CS_0024_003C_003E8__locals22.ratingRules.Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals25.right.DDNHJMHGBNL);
			int num3 = ((uint)(((int?)mPHIDDEJKGE3?.DEKOOBFMHFD) ?? (-1))).CompareTo((uint)(((int?)mPHIDDEJKGE4?.DEKOOBFMHFD) ?? (-1)));
			return (num3 == 0) ? CS_0024_003C_003E8__locals25.left.DDNHJMHGBNL.CompareTo(CS_0024_003C_003E8__locals25.right.DDNHJMHGBNL) : num3;
		});
		uint num = JPCDKDEOKMG.OOPCDMFNNIE;
		CS_0024_003C_003E8__locals22.record = Singleton<MHJIIPMGNOD>.Instance.LFDCPPBAELM(JPCDKDEOKMG.BHHGAOODPKH.PLICOCCGIGE);
		if (CS_0024_003C_003E8__locals22.record != null && CS_0024_003C_003E8__locals22.record.BFABGBLGGKE > num)
		{
			num = CS_0024_003C_003E8__locals22.record.BFABGBLGGKE;
		}
		uint num2 = 0u;
		if (CS_0024_003C_003E8__locals22.record != null)
		{
			MPHIDDEJKGE mPHIDDEJKGE = CS_0024_003C_003E8__locals22.ratingRules.Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals22.record.OJFCKKAHFIA);
			if (mPHIDDEJKGE != null)
			{
				num2 = mPHIDDEJKGE.DEKOOBFMHFD;
			}
		}
		using (List<IIGDHHJMJBH>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				MDOCBKCMJKP CS_0024_003C_003E8__locals23 = new MDOCBKCMJKP();
				CS_0024_003C_003E8__locals23.rewardConfig = enumerator.Current;
				MPHIDDEJKGE mPHIDDEJKGE2 = CS_0024_003C_003E8__locals22.ratingRules.Find((MPHIDDEJKGE rule) => rule.DDNHJMHGBNL == CS_0024_003C_003E8__locals23.rewardConfig.DDNHJMHGBNL);
				if (mPHIDDEJKGE2 != null)
				{
					NPKKHFDJMJP.Add(new DMKDOPDKOFF
					{
						PBHMOKHBOJH = mPHIDDEJKGE2,
						FLCCGACBNMB = CS_0024_003C_003E8__locals23.rewardConfig,
						BGLIGDKPKKL = (num >= mPHIDDEJKGE2.DEKOOBFMHFD || num2 >= mPHIDDEJKGE2.DEKOOBFMHFD),
						POIIINPOLAK = CFLFNPLCEGB(mPHIDDEJKGE2, CS_0024_003C_003E8__locals22.ratingRules)
					});
				}
			}
		}
		if (!(CMKMNMPAKDE == null))
		{
			CMKMNMPAKDE.FHFAPLPACHG(NPKKHFDJMJP.Count);
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem ABLHIIDOAOP)
	{
		if (ABLHIIDOAOP?.DMLAAAJAFLL is GPDOLCKBOOJ gPDOLCKBOOJ)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= NPKKHFDJMJP.Count)
			{
				gPDOLCKBOOJ.AGHHMENBCAK(IDJOLHPECMD: false);
				return;
			}
			DMKDOPDKOFF dMKDOPDKOFF = NPKKHFDJMJP.get_Item(JFDBEBMJNEE);
			gPDOLCKBOOJ.AGHHMENBCAK(IDJOLHPECMD: true);
			gPDOLCKBOOJ.PKBKGFGNFBL(dMKDOPDKOFF.PBHMOKHBOJH, dMKDOPDKOFF.FLCCGACBNMB, dMKDOPDKOFF.BGLIGDKPKKL, dMKDOPDKOFF.POIIINPOLAK);
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem ABLHIIDOAOP)
	{
		if (!(ABLHIIDOAOP == null) && !(ABLHIIDOAOP.HEBBAPGFALO == null))
		{
			ABLHIIDOAOP.DMLAAAJAFLL = new GPDOLCKBOOJ(ABLHIIDOAOP.HEBBAPGFALO);
		}
	}
}
