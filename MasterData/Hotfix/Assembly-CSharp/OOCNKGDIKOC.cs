using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOCNKGDIKOC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JBCKPLFJGAE
	{
		public uint AIHEPMBNIJA;

		public JBCKPLFJGAE()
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

	private class JEFJDMFPIJC
	{
		private readonly Transform IIOABMACGMK;

		private readonly Text DCLHIBHKHKB;

		private readonly Text GAPBBEOBNKF;

		private static readonly Color HGJILCEIPLJ = Color.white;

		private readonly Color ADIFNMBFCGP;

		public void AGHHMENBCAK(bool IDJOLHPECMD)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}

		public void PKBKGFGNFBL(IKFBOMNOADN IHOHJAFLLBB, bool CLGJJBOLFFB)
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = ((IHOHJAFLLBB != null) ? (IHOHJAFLLBB.MOLMKCBPIAH ?? string.Empty) : string.Empty);
			}
			if (GAPBBEOBNKF != null)
			{
				GAPBBEOBNKF.text = ((IHOHJAFLLBB != null) ? (IHOHJAFLLBB.KCPECHFCGDA ?? string.Empty) : string.Empty);
				if (IHOHJAFLLBB != null && IHOHJAFLLBB.KHLJFDFLJDI)
				{
					GAPBBEOBNKF.color = IHOHJAFLLBB.HPDMKGMPCFA;
				}
				else
				{
					GAPBBEOBNKF.color = (CLGJJBOLFFB ? ADIFNMBFCGP : HGJILCEIPLJ);
				}
			}
		}

		public void MHEEICBDOEE()
		{
			if (IIOABMACGMK != null)
			{
				Object.Destroy(IIOABMACGMK.gameObject);
			}
		}

		public JEFJDMFPIJC(Transform IIHMKDNGOAA)
		{
			IIOABMACGMK = IIHMKDNGOAA;
			DCLHIBHKHKB = IIHMKDNGOAA.Find("Text_Name")?.GetComponent<Text>();
			GAPBBEOBNKF = IIHMKDNGOAA.Find("Text_Lv")?.GetComponent<Text>();
			ADIFNMBFCGP = ((GAPBBEOBNKF != null) ? GAPBBEOBNKF.color : Color.white);
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	[CompilerGenerated]
	private sealed class IFCGJIFLLPI
	{
		public OOCNKGDIKOC _003C_003E4__this;

		public int targetIndex;

		internal void DLGNBIDCNOP(object o)
		{
			_003C_003E4__this.NHKCCABOAEG.BAKMEAMJNJG(targetIndex, IBNEEGGFFAD: false);
			_003C_003E4__this.IACCBHBNPOA.get_Item(targetIndex).MHHAIOOLKFK();
			_003C_003E4__this.MJCAJHJGEEN = targetIndex;
			_003C_003E4__this.NNCAAHNFHHJ(_003C_003E4__this.IACCBHBNPOA.get_Item(targetIndex).JJDBINEHHEK);
			_003C_003E4__this.PPPPEEDGOND();
		}

		public IFCGJIFLLPI()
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

	private uint AIHEPMBNIJA;

	private readonly List<FJCENKHEPAK> IACCBHBNPOA = new List<FJCENKHEPAK>();

	private readonly List<JEFJDMFPIJC> LJPPMKNENJE = new List<JEFJDMFPIJC>();

	private FJCENKHEPAK DNLNLMKHHNM;

	private FJCENKHEPAK CGKPIAFMKHO;

	private int MJCAJHJGEEN;

	private AJKNCHEJGEA EFAIGMCHBIF;

	private ScrollListChild IMJDIDMCACD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FJIDKKMPLCK;

	private ScrollRectWrap NHKCCABOAEG;

	private Text DCMBJCNLOPN;

	private Button MDOKDHOMPNJ;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private void BFMHLKECEPM()
	{
		INFDCCBFCNM();
		if (IMJDIDMCACD == null)
		{
			return;
		}
		uint num = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(AIHEPMBNIJA);
		uint num2 = PDJCJKCBEOC.FADCOIMLLAP(AIHEPMBNIJA);
		if (num2 != 0)
		{
			DNLNLMKHHNM = new FJCENKHEPAK(IMJDIDMCACD.GHHMGPGKEBD());
			DNLNLMKHHNM.BNMIMODLHDJ();
			for (uint num3 = 1u; num3 <= num2; num3++)
			{
				FJCENKHEPAK fJCENKHEPAK = new FJCENKHEPAK(IMJDIDMCACD.GHHMGPGKEBD());
				fJCENKHEPAK.PKBKGFGNFBL(num3, num3 == num);
				IACCBHBNPOA.Add(fJCENKHEPAK);
			}
			CGKPIAFMKHO = new FJCENKHEPAK(IMJDIDMCACD.GHHMGPGKEBD());
			CGKPIAFMKHO.BNMIMODLHDJ();
			float num4 = ((IACCBHBNPOA.Count > 0) ? IACCBHBNPOA.get_Item(0).OIHEOPDMIIO() : DNLNLMKHHNM.OIHEOPDMIIO()) / 2f;
			float num5 = 0f;
			HorizontalLayoutGroup component = NHKCCABOAEG.content.GetComponent<HorizontalLayoutGroup>();
			if (component != null)
			{
				num5 = component.spacing;
			}
			float fGCMPAFPBJP = NHKCCABOAEG.viewport.rect.width / 2f - num4 - num5;
			DNLNLMKHHNM.PNKHBCMAHLG(fGCMPAFPBJP);
			CGKPIAFMKHO.PNKHBCMAHLG(fGCMPAFPBJP);
			LayoutRebuilder.ForceRebuildLayoutImmediate(NHKCCABOAEG.content);
		}
	}

	private void PPPPEEDGOND()
	{
		NDHJMEADGPD.KJKHOEOBEPE(MJCAJHJGEEN > 0);
		NMLPJKFKOEG.KJKHOEOBEPE(MJCAJHJGEEN >= 0 && MJCAJHJGEEN < IACCBHBNPOA.Count - 1);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public OOCNKGDIKOC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JBCKPLFJGAE jBCKPLFJGAE)
		{
			AIHEPMBNIJA = jBCKPLFJGAE.AIHEPMBNIJA;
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

	private void PJCPJAHBOAC(int MKEMAJFGGCH)
	{
		if (IACCBHBNPOA.Count != 0)
		{
			int num = Mathf.Clamp(MJCAJHJGEEN + MKEMAJFGGCH, 0, IACCBHBNPOA.Count - 1);
			if (num != MJCAJHJGEEN)
			{
				NHKCCABOAEG.BAKMEAMJNJG(num, IBNEEGGFFAD: true, 0.5f);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FJIDKKMPLCK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AttrContent");
		NHKCCABOAEG = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWrap>("mScrollRectWrap_GrpListLv");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
	}

	private void EKIDKBFHDMB()
	{
		IFCGJIFLLPI CS_0024_003C_003E8__locals13 = new IFCGJIFLLPI();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (IACCBHBNPOA.Count == 0)
		{
			return;
		}
		uint num = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(AIHEPMBNIJA);
		CS_0024_003C_003E8__locals13.targetIndex = 0;
		if (num != 0)
		{
			for (int i = 0; i < IACCBHBNPOA.Count; i++)
			{
				if (IACCBHBNPOA.get_Item(i).JJDBINEHHEK == num)
				{
					CS_0024_003C_003E8__locals13.targetIndex = i;
					break;
				}
			}
		}
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.NHKCCABOAEG.BAKMEAMJNJG(CS_0024_003C_003E8__locals13.targetIndex, IBNEEGGFFAD: false);
			CS_0024_003C_003E8__locals13._003C_003E4__this.IACCBHBNPOA.get_Item(CS_0024_003C_003E8__locals13.targetIndex).MHHAIOOLKFK();
			CS_0024_003C_003E8__locals13._003C_003E4__this.MJCAJHJGEEN = CS_0024_003C_003E8__locals13.targetIndex;
			CS_0024_003C_003E8__locals13._003C_003E4__this.NNCAAHNFHHJ(CS_0024_003C_003E8__locals13._003C_003E4__this.IACCBHBNPOA.get_Item(CS_0024_003C_003E8__locals13.targetIndex).JJDBINEHHEK);
			CS_0024_003C_003E8__locals13._003C_003E4__this.PPPPEEDGOND();
		});
	}

	private void NNCAAHNFHHJ(uint JJDBINEHHEK)
	{
		if (!(FJIDKKMPLCK == null))
		{
			List<IKFBOMNOADN> list = PDJCJKCBEOC.NEPCOKEAHMK(AIHEPMBNIJA, JJDBINEHHEK, KILJCMEFJEE: true);
			bool cLGJJBOLFFB = JJDBINEHHEK == Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(AIHEPMBNIJA);
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				NEGPDPJHLBH(num).PKBKGFGNFBL(list.get_Item(i), cLGJJBOLFFB);
				num++;
			}
			for (int j = num; j < LJPPMKNENJE.Count; j++)
			{
				LJPPMKNENJE.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
	}

	private void INFDCCBFCNM()
	{
		foreach (FJCENKHEPAK item in IACCBHBNPOA)
		{
			item?.MHEEICBDOEE();
		}
		IACCBHBNPOA.Clear();
		DNLNLMKHHNM?.MHEEICBDOEE();
		CGKPIAFMKHO?.MHEEICBDOEE();
		DNLNLMKHHNM = null;
		CGKPIAFMKHO = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LIBGJONFFPN()
	{
		foreach (JEFJDMFPIJC item in LJPPMKNENJE)
		{
			item?.MHEEICBDOEE();
		}
		LJPPMKNENJE.Clear();
	}

	private void NAGKJHMEFBB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			NHKCCABOAEG.BAKMEAMJNJG(0, IBNEEGGFFAD: true, 0.5f);
			JFDBEBMJNEE = 0;
		}
		if (JFDBEBMJNEE >= IACCBHBNPOA.Count)
		{
			NHKCCABOAEG.BAKMEAMJNJG(IACCBHBNPOA.Count - 1, IBNEEGGFFAD: true, 0.5f);
			JFDBEBMJNEE = IACCBHBNPOA.Count - 1;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= IACCBHBNPOA.Count)
		{
			LoggerHelper.Error($"invalid index {JFDBEBMJNEE}, levelItems count {IACCBHBNPOA.Count}");
			return;
		}
		if (MJCAJHJGEEN != JFDBEBMJNEE)
		{
			if (MJCAJHJGEEN >= 0 && MJCAJHJGEEN < IACCBHBNPOA.Count)
			{
				IACCBHBNPOA.get_Item(MJCAJHJGEEN).JKDLKCHHEPE();
			}
			MJCAJHJGEEN = JFDBEBMJNEE;
		}
		IACCBHBNPOA.get_Item(JFDBEBMJNEE).IJGHNMOIMIA();
		NNCAAHNFHHJ(IACCBHBNPOA.get_Item(JFDBEBMJNEE).JJDBINEHHEK);
		PPPPEEDGOND();
	}

	[CompilerGenerated]
	private void HHMEDIFGHEE(GameObject BPHHALPPCME)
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

	private JEFJDMFPIJC NEGPDPJHLBH(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < LJPPMKNENJE.Count)
		{
			return LJPPMKNENJE.get_Item(JFDBEBMJNEE);
		}
		JEFJDMFPIJC jEFJDMFPIJC = new JEFJDMFPIJC(FJIDKKMPLCK.GHHMGPGKEBD());
		LJPPMKNENJE.Add(jEFJDMFPIJC);
		return jEFJDMFPIJC;
	}

	[CompilerGenerated]
	private void JEPFFIOMLEP(GameObject BPHHALPPCME)
	{
		PJCPJAHBOAC(1);
	}

	[CompilerGenerated]
	private void AKIIEFIOJPL(GameObject BPHHALPPCME)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = (GameObject BPHHALPPCME) =>
		{
			PJCPJAHBOAC(1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = (GameObject BPHHALPPCME) =>
		{
			PJCPJAHBOAC(-1);
		};
		DCMBJCNLOPN.text = HOMJKCMHFCE.OEFJKLGKDEC(2018045);
		IMJDIDMCACD = NHKCCABOAEG.content.GetComponent<ScrollListChild>();
		NHKCCABOAEG.LPGHBBNLIFA();
		NHKCCABOAEG.NAGKJHMEFBB += NAGKJHMEFBB;
		BFMHLKECEPM();
		EKIDKBFHDMB();
	}

	[CompilerGenerated]
	private void NKDKKHDINEA(GameObject BPHHALPPCME)
	{
		PJCPJAHBOAC(-1);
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

	protected override void FALCDMCOLAO()
	{
		NHKCCABOAEG.NAGKJHMEFBB -= NAGKJHMEFBB;
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = null;
		LIBGJONFFPN();
		INFDCCBFCNM();
		base.FALCDMCOLAO();
	}
}
