using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDEFFAPDPFG
{
	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private LJCLNCFCLFE JOEPGICFIDG;

	private readonly List<ScrollListChild> MOHAIEJHLGB = new List<ScrollListChild>();

	public KLIHJEOJHKL BIDCOAPNEHE;

	private Action<PDEFFAPDPFG> BIFACKGDONA;

	private Action<PDEFFAPDPFG> LLDGGLICJDO;

	private int CKOJMDAONBB;

	private int CCFNJIAIHMB;

	private NPDBADNNMIJ KNFHFFLDOIH;

	private LongPressTriggerListener AFIOFNKKECK;

	private LongPressTriggerListener FKCCDHGGECC;

	private const float NIHBKGOFJOM = 0.1f;

	private float HLNOOOLDPHE;

	private const float DCFAJBFJICO = 1f;

	private bool IKCHEJPPIPE = true;

	public Transform OHFHGEIBEFP;

	private LuaBindingNew JMAFLPHDLFI;

	private Text ALECGJNLLNK;

	private GFButton EHNHHFHDFJK;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild NDBFBOOFGLP;

	private ScrollListChild MEKJGGJKFED;

	private ScrollListChild KAFCILJGNHI;

	private RectTransform MLMBNPCKMNF;

	private Animator IIELBLPBLKC;

	private RectTransform NGAHDLCHJLE;

	private Image BOGDIDAMAMK;

	private RectTransform OBOEPKHJEBJ;

	private Image NPJOHOPLACD;

	private Image CCPBCKDFJBA;

	private RectTransform MLIFOADNEJB;

	private Button DBGMIKIGDAK;

	private Text DCLHIBHKHKB;

	public uint BAKHEJABFIH => BIDCOAPNEHE.BAKHEJABFIH;

	public int PLOJGEPEHHL => CCFNJIAIHMB;

	public void JBCHNHKKINF(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		CPCHHGOFGPK.HIJJGEMFMMD(DCLHIBHKHKB, LOFOELMBDBM, "...");
	}

	[CompilerGenerated]
	private unsafe void LMADPKMGPLF(GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])/*Error near IL_0005: Stack underflow*/)[((ushort[])/*Error near IL_0004: Stack underflow*/)[*(short*)(nint)/*Error near IL_0003: Stack underflow*/]];
		/*Error near IL_0005: Invalid branch target*/;
	}

	public unsafe PDEFFAPDPFG(ScrollRect NOGDJCKFMKG, Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MOHAIEJHLGB.Add(NDBFBOOFGLP);
		MOHAIEJHLGB.Add(MEKJGGJKFED);
		MOHAIEJHLGB.Add(KAFCILJGNHI);
		MHCKECCEIAH.DCCGIKDBLPO(EHNHHFHDFJK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!(AFIOFNKKECK != null) || !AFIOFNKKECK.EHNNPOAKJCA())
			{
				JINGAMMNEPB();
			}
		};
		if (AFIOFNKKECK == null)
		{
			AFIOFNKKECK = LongPressTriggerListener.FEFCMDCNIAL(EHNHHFHDFJK.gameObject, 0.5f, JMFAECPCKND: true, NOGDJCKFMKG);
			AFIOFNKKECK.interval = 0.1f;
			AFIOFNKKECK.GIEADHDPGBM((GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL) =>
			{
				JINGAMMNEPB();
			});
			AFIOFNKKECK.longPressStart = (GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAC*/;
			};
			AFIOFNKKECK.longPressEnd = (GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAC*/;
			};
		}
		checked
		{
			DBGMIKIGDAK.ABKMCKCGHPF(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF3*/;
			});
			if (!(FKCCDHGGECC == null))
			{
				return;
			}
			FKCCDHGGECC = LongPressTriggerListener.FEFCMDCNIAL(DBGMIKIGDAK.gameObject, 0.5f, JMFAECPCKND: true, NOGDJCKFMKG);
			FKCCDHGGECC.interval = 0.1f;
			FKCCDHGGECC.GIEADHDPGBM((GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF3*/;
			});
		}
		FKCCDHGGECC.longPressStart = (GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((byte[])/*Error near IL_0005: Stack underflow*/)[((ushort[])/*Error near IL_0004: Stack underflow*/)[*(short*)(nint)/*Error near IL_0003: Stack underflow*/]];
			/*Error near IL_0005: Invalid branch target*/;
		};
		FKCCDHGGECC.longPressEnd = (GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((byte[])/*Error near IL_0005: Stack underflow*/)[((ushort[])/*Error near IL_0004: Stack underflow*/)[*(short*)(nint)/*Error near IL_0003: Stack underflow*/]];
			/*Error near IL_0005: Invalid branch target*/;
		};
	}

	private bool NOHMPBAHLDL(uint PCHAGOEKBJC, uint ECNNNCPGHBK)
	{
		if (BIDCOAPNEHE.FKCKMFIFDGD != LJCLNCFCLFE.DKOMJJBCCEL.Functional)
		{
			return false;
		}
		if (PCHAGOEKBJC == 0 && PCHAGOEKBJC == 0)
		{
			return true;
		}
		NPDBADNNMIJ nPDBADNNMIJ = FGCCDAADPOO();
		if (nPDBADNNMIJ.PCHAGOEKBJC == PCHAGOEKBJC && nPDBADNNMIJ.ECNNNCPGHBK == ECNNNCPGHBK)
		{
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private unsafe void GDDPHMHOIPN(GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAC*/;
	}

	[CompilerGenerated]
	private void ODKDMGCCMHH(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF3*/;
		}
	}

	private NPDBADNNMIJ FGCCDAADPOO()
	{
		if (KNFHFFLDOIH == null)
		{
			KNFHFFLDOIH = LKPKEOCIFAI.LBKJBMCNJAH.GetDataById(BIDCOAPNEHE.HFECNFHCGGM);
		}
		return KNFHFFLDOIH;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		OHFHGEIBEFP = IIHMKDNGOAA;
		JMAFLPHDLFI = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = JMAFLPHDLFI.GMBACJEEACH<Text>("mText_Num");
		EHNHHFHDFJK = JMAFLPHDLFI.GMBACJEEACH<GFButton>("mBtn_LobbyCookFoodItem");
		HCCCMKBBEIF = JMAFLPHDLFI.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NDBFBOOFGLP = JMAFLPHDLFI.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute1");
		MEKJGGJKFED = JMAFLPHDLFI.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute2");
		KAFCILJGNHI = JMAFLPHDLFI.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute3");
		MLMBNPCKMNF = JMAFLPHDLFI.GMBACJEEACH<RectTransform>("mTrans_Choose");
		IIELBLPBLKC = JMAFLPHDLFI.GMBACJEEACH<Animator>("mAni_Root");
		NGAHDLCHJLE = JMAFLPHDLFI.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BOGDIDAMAMK = JMAFLPHDLFI.GMBACJEEACH<Image>("mImg_Food");
		OBOEPKHJEBJ = JMAFLPHDLFI.GMBACJEEACH<RectTransform>("mTrans_None");
		NPJOHOPLACD = JMAFLPHDLFI.GMBACJEEACH<Image>("mImg_FoodRank");
		CCPBCKDFJBA = JMAFLPHDLFI.GMBACJEEACH<Image>("mImg_FoodRank1");
		MLIFOADNEJB = JMAFLPHDLFI.GMBACJEEACH<RectTransform>("mTrans_Reduce");
		DBGMIKIGDAK = JMAFLPHDLFI.GMBACJEEACH<Button>("mBtn_GrpReduce");
		DCLHIBHKHKB = JMAFLPHDLFI.GMBACJEEACH<Text>("mText_Name");
	}

	public void AJPNHAKJPKP(LJCLNCFCLFE ANDDKJAPIDB, KLIHJEOJHKL IFFLEHCKDLJ, Action<PDEFFAPDPFG> OBCBPFPFOEO = null, Action<PDEFFAPDPFG> AACKLDHHMCP = null)
	{
		KNFHFFLDOIH = null;
		BIDCOAPNEHE = IFFLEHCKDLJ;
		CCFNJIAIHMB = BIDCOAPNEHE.FEMEKNCELPI;
		IKCHEJPPIPE = !BIDCOAPNEHE.ELOLOCDMKOF;
		CAFDPJAGCHD(IKCHEJPPIPE);
		JOEPGICFIDG = ANDDKJAPIDB;
		CKOJMDAONBB = BIDCOAPNEHE.PLOJGEPEHHL;
		ALECGJNLLNK.text = IFFLEHCKDLJ.PLOJGEPEHHL.ToString();
		NPJOHOPLACD.color = KFBALINEKEE(IFFLEHCKDLJ.IILPPJKCLIO);
		CCPBCKDFJBA.color = KFBALINEKEE(IFFLEHCKDLJ.IILPPJKCLIO);
		BOGDIDAMAMK.DMDCAAIMKDO(APCFNMEIDEM.FMDKIMCMDMB($"Assets/_UI/UIRes/Atlas/Icon/Item/{IFFLEHCKDLJ.GLLOGEEICKP.MGIIGGGIDGL}.png"));
		JBCHNHKKINF(JPKBLHJDOAI.MEKONCAOKFG(BIDCOAPNEHE.HLBEMDFFEFE.LOFOELMBDBM));
		if (IFFLEHCKDLJ.FKCKMFIFDGD == LJCLNCFCLFE.DKOMJJBCCEL.Functional)
		{
			for (int i = 0; i < MOHAIEJHLGB.Count; i++)
			{
				MOHAIEJHLGB.get_Item(i).PNIJEOPHBEE();
			}
			NPDBADNNMIJ nPDBADNNMIJ = FGCCDAADPOO();
			FJEPCMPIFJH fJEPCMPIFJH = LJCLNCFCLFE.NFLEDAOCNHH(nPDBADNNMIJ.PCHAGOEKBJC, nPDBADNNMIJ.ECNNNCPGHBK);
			MOHAIEJHLGB.get_Item(0).JBJILGPFMHJ().GetComponent<LuaBindingNew>()
				.GMBACJEEACH<Image>("mImg_Icon")
				.DMDCAAIMKDO(LJCLNCFCLFE.PAFHINJCBPE.get_Item(fJEPCMPIFJH.PCHAGOEKBJC * 100 + fJEPCMPIFJH.ECNNNCPGHBK));
		}
		else if (IFFLEHCKDLJ.FKCKMFIFDGD == LJCLNCFCLFE.DKOMJJBCCEL.Heartfelt)
		{
			for (int j = 0; j < MOHAIEJHLGB.Count; j++)
			{
				MOHAIEJHLGB.get_Item(j).PNIJEOPHBEE();
			}
		}
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLMBNPCKMNF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BIFACKGDONA = OBCBPFPFOEO;
		LLDGGLICJDO = AACKLDHHMCP;
	}

	[CompilerGenerated]
	private unsafe void EHOKKPAHAHK(GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])/*Error near IL_0005: Stack underflow*/)[((ushort[])/*Error near IL_0004: Stack underflow*/)[*(short*)(nint)/*Error near IL_0003: Stack underflow*/]];
		/*Error near IL_0005: Invalid branch target*/;
	}

	[CompilerGenerated]
	private unsafe void PHGKBLFNIKG(GameObject PJIBLJBPEAO, PointerEventData EIFIGBPFOCA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAC*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		OHFHGEIBEFP.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IDHHLILEFDP()
	{
		if (CCFNJIAIHMB <= 0)
		{
			CCFNJIAIHMB = 0;
			MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: false);
			ALECGJNLLNK.text = CKOJMDAONBB.ToString();
		}
		else
		{
			MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALECGJNLLNK.text = $"{CCFNJIAIHMB}/{CKOJMDAONBB}";
		}
	}

	private void IOGIFBNGMCF(LongPressTriggerListener FKCCDHGGECC)
	{
		FKCCDHGGECC.FNPHJKMHNCC(1);
		FKCCDHGGECC.FODNHJGGLHD(0);
		FKCCDHGGECC.ECLJHLHHIEH(3);
		FKCCDHGGECC.IGLNLOMBIAG(1);
		FKCCDHGGECC.interval = 0.1f;
		FKCCDHGGECC.PDGKNKGNPGI(-1f * (float)LKPKEOCIFAI.EKOLJCJLCJM.MCNDLFKJMGI / 1000f);
		FKCCDHGGECC.KILIFFFKLCM(1f * (float)LKPKEOCIFAI.EKOLJCJLCJM.FJJEPJCBDHE / 1000f);
	}

	public void AFFEFIPHJLP(bool AEGBDPPNNHC)
	{
		MLMBNPCKMNF.KJKHOEOBEPE(AEGBDPPNNHC);
	}

	public void CPMHDLHLJKO(uint PCHAGOEKBJC, uint ECNNNCPGHBK)
	{
		if (BIDCOAPNEHE.FKCKMFIFDGD == LJCLNCFCLFE.DKOMJJBCCEL.Functional)
		{
			if (PCHAGOEKBJC == 0 && ECNNNCPGHBK == 0)
			{
				IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
				IKCHEJPPIPE = true;
				BIDCOAPNEHE.ELOLOCDMKOF = !IKCHEJPPIPE;
			}
			else if (!NOHMPBAHLDL(PCHAGOEKBJC, ECNNNCPGHBK))
			{
				IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 4);
				IKCHEJPPIPE = false;
				BIDCOAPNEHE.ELOLOCDMKOF = !IKCHEJPPIPE;
			}
		}
	}

	[CompilerGenerated]
	private void KHPBCEDDKHC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF3*/;
		}
	}

	public void PIKFPBBPKKF()
	{
		CCFNJIAIHMB--;
		if (CCFNJIAIHMB <= 0)
		{
			CCFNJIAIHMB = 0;
		}
		BIDCOAPNEHE.FEMEKNCELPI = CCFNJIAIHMB;
	}

	public void MHEEICBDOEE()
	{
	}

	public unsafe Color KFBALINEKEE(uint MFMILBNKCPM)
	{
		//IL_0007: Invalid comparison between Unknown and Obj
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = Unsafe.Read<object>((void*)checked((long)/*Error near IL_0006: Stack underflow*/));
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_000c: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (long)/*Error near IL_000d: Stack underflow*/;
			/*Error near IL_000d: ldloc 3 (out-of-bounds)*/;
			_ = 4;
			/*Error near IL_0010: Unknown opcode: 0xBD*/;
		}
	}

	[CompilerGenerated]
	private void HNOGNOCODFE(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL)
	{
		JINGAMMNEPB();
	}

	private void CAFDPJAGCHD(bool NGAKAKGEBDF)
	{
		if (BIDCOAPNEHE.FKCKMFIFDGD != LJCLNCFCLFE.DKOMJJBCCEL.Functional)
		{
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		}
		else if (NGAKAKGEBDF)
		{
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		}
		else
		{
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 4);
		}
	}

	private void JINGAMMNEPB()
	{
		if (!IKCHEJPPIPE)
		{
			HLNOOOLDPHE = Time.time;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803274)));
		}
		else
		{
			if (JOEPGICFIDG == null)
			{
				return;
			}
			if (JOEPGICFIDG.LGFOHOONDND == LJCLNCFCLFE.DKOMJJBCCEL.Functional)
			{
				NPDBADNNMIJ nPDBADNNMIJ = FGCCDAADPOO();
				if (nPDBADNNMIJ.PCHAGOEKBJC == 2 && nPDBADNNMIJ.ECNNNCPGHBK != JOEPGICFIDG.GOIGHHDIENL.FEEFMPNHIOM)
				{
					if (Time.time - HLNOOOLDPHE >= 1f)
					{
						HLNOOOLDPHE = Time.time;
						PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803274)));
					}
					return;
				}
				if (JOEPGICFIDG.FFPHDKBGDIG(nPDBADNNMIJ.PCHAGOEKBJC, nPDBADNNMIJ.ECNNNCPGHBK))
				{
					if (Time.time - HLNOOOLDPHE >= 1f)
					{
						HLNOOOLDPHE = Time.time;
						PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803256)));
					}
					return;
				}
			}
			if (CCFNJIAIHMB == CKOJMDAONBB)
			{
				if (Time.time - HLNOOOLDPHE >= 1f)
				{
					HLNOOOLDPHE = Time.time;
				}
				return;
			}
			if (JOEPGICFIDG.LGFOHOONDND == LJCLNCFCLFE.DKOMJJBCCEL.Heartfelt && !JOEPGICFIDG.DOGPBPJMODC)
			{
				if (Time.time - HLNOOOLDPHE >= 1f)
				{
					HLNOOOLDPHE = Time.time;
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803256)));
				}
				return;
			}
			if (CCFNJIAIHMB < CKOJMDAONBB)
			{
				BIFACKGDONA?.Invoke(this);
			}
			GJJMMAKNCBM();
			IDHHLILEFDP();
		}
	}

	public void GJJMMAKNCBM()
	{
		CCFNJIAIHMB++;
		if (CCFNJIAIHMB >= CKOJMDAONBB)
		{
			CCFNJIAIHMB = CKOJMDAONBB;
		}
		BIDCOAPNEHE.FEMEKNCELPI = CCFNJIAIHMB;
	}

	[CompilerGenerated]
	private void FEMHIPEMOEI(GameObject PJIBLJBPEAO)
	{
		if (!(AFIOFNKKECK != null) || !AFIOFNKKECK.EHNNPOAKJCA())
		{
			JINGAMMNEPB();
		}
	}

	private void IIJMJLANHEI()
	{
		if (JOEPGICFIDG != null)
		{
			if (CCFNJIAIHMB > 0)
			{
				LLDGGLICJDO?.Invoke(this);
			}
			PIKFPBBPKKF();
			IDHHLILEFDP();
		}
	}
}
