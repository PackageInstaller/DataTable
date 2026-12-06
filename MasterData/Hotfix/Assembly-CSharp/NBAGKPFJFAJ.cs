using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBAGKPFJFAJ
{
	public uint DILCKKBCIOP;

	public PICCAADLCED FOBCKJFECND;

	private List<FLDBAJIMIJC> HPHENLNMNNG = new List<FLDBAJIMIJC>();

	private List<LBDGONIPKLP> AOGNAOCGDLH = new List<LBDGONIPKLP>();

	private DKEEPBJEECH BANDDIANIBA;

	private DKEEPBJEECH JHECIMBMKEC;

	private List<DKEEPBJEECH> GFDDGFLIAEI = new List<DKEEPBJEECH>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private RectTransform PLEOELFLJOO;

	private Text DCLHIBHKHKB;

	private ScrollListChild KMGGBPIKCFH;

	private ScrollListChild NKHHKIOODMM;

	private ScrollListChild IOGADJGAKLL;

	private RectTransform LAMOJFLCOGH;

	private void IPIHCEIKHPP()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(660147);
		List<uint> list = new List<uint>();
		list.AddRange(LKPKEOCIFAI.NOLHIAKOPNH.BDMFLEFJDJF);
		foreach (LBDGONIPKLP item in AOGNAOCGDLH)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			LBDGONIPKLP lBDGONIPKLP;
			if (i < AOGNAOCGDLH.Count)
			{
				lBDGONIPKLP = AOGNAOCGDLH.get_Item(i);
			}
			else
			{
				lBDGONIPKLP = new LBDGONIPKLP(IOGADJGAKLL.GHHMGPGKEBD());
				AOGNAOCGDLH.Add(lBDGONIPKLP);
			}
			lBDGONIPKLP.PKBKGFGNFBL(DILCKKBCIOP, list.get_Item(i));
			lBDGONIPKLP.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void DAMIOIBICOF()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(660146);
		foreach (FLDBAJIMIJC item in HPHENLNMNNG)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<FPBCEDOHOLD> source = Singleton<IKLGPGLPCHM>.Instance.LAGHDHOOIGK(FOBCKJFECND.IHCHOJFOAAJ);
		List<uint> list = new List<uint>();
		list.AddRange(FOBCKJFECND.NBGGHLPKICG);
		list.AddRange(((IEnumerable<FPBCEDOHOLD>)source).Select((Func<FPBCEDOHOLD, uint>)((FPBCEDOHOLD c) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE6*/;
		})));
		for (int num = 0; num < list.Count; num++)
		{
			FLDBAJIMIJC fLDBAJIMIJC;
			if (num < HPHENLNMNNG.Count)
			{
				fLDBAJIMIJC = HPHENLNMNNG.get_Item(num);
			}
			else
			{
				fLDBAJIMIJC = new FLDBAJIMIJC(NKHHKIOODMM.GHHMGPGKEBD());
				HPHENLNMNNG.Add(fLDBAJIMIJC);
			}
			fLDBAJIMIJC.PKBKGFGNFBL(list.get_Item(num));
			fLDBAJIMIJC.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void EHGFBDAHENF()
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(660150);
		foreach (DKEEPBJEECH item in GFDDGFLIAEI)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		List<NBGFAFICHPM> list = new List<NBGFAFICHPM>();
		AOLFEMLJIDE aOLFEMLJIDE = Singleton<IKLGPGLPCHM>.Instance.FGCFDCOAIAK(DILCKKBCIOP);
		if (aOLFEMLJIDE.NPADOJPIPLM == null)
		{
			return;
		}
		foreach (NBGFAFICHPM item2 in aOLFEMLJIDE.NPADOJPIPLM)
		{
			if (item2.CLAODKOENFB != 0)
			{
				list.Add(item2);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			DKEEPBJEECH dKEEPBJEECH;
			if (i < GFDDGFLIAEI.Count)
			{
				dKEEPBJEECH = GFDDGFLIAEI.get_Item(i);
			}
			else
			{
				dKEEPBJEECH = new DKEEPBJEECH(KMGGBPIKCFH.GHHMGPGKEBD());
				GFDDGFLIAEI.Add(dKEEPBJEECH);
			}
			dKEEPBJEECH.AGHHMENBCAK(IDJOLHPECMD: true);
			dKEEPBJEECH.PKBKGFGNFBL(DILCKKBCIOP);
			dKEEPBJEECH.JOJDGMEOKCO(list.get_Item(i));
		}
	}

	public NBAGKPFJFAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void EOIAFBCKJLF()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(660149);
		if (JHECIMBMKEC == null)
		{
			JHECIMBMKEC = new DKEEPBJEECH(KMGGBPIKCFH.GHHMGPGKEBD());
		}
		JHECIMBMKEC.PKBKGFGNFBL(DILCKKBCIOP);
		JHECIMBMKEC.EOIAFBCKJLF();
	}

	public void PKBKGFGNFBL(uint IKINDMLGBGA, APDMMFCDMAM KFKPFEIPADB)
	{
		DILCKKBCIOP = IKINDMLGBGA;
		FOBCKJFECND = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(IKINDMLGBGA);
		switch (KFKPFEIPADB)
		{
		case APDMMFCDMAM.Skill:
			if (Singleton<IKLGPGLPCHM>.Instance.LPGKJIIEAGP(DILCKKBCIOP) == 0)
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
				return;
			}
			break;
		case APDMMFCDMAM.Function:
		{
			NBGFAFICHPM nBGFAFICHPM = Singleton<IKLGPGLPCHM>.Instance.KOFIMAGJNLG(DILCKKBCIOP, PBLLDDPJBOL.FunctionA);
			NBGFAFICHPM nBGFAFICHPM2 = Singleton<IKLGPGLPCHM>.Instance.KOFIMAGJNLG(DILCKKBCIOP, PBLLDDPJBOL.FunctionB);
			if ((nBGFAFICHPM == null || nBGFAFICHPM.CLAODKOENFB == 0) && (nBGFAFICHPM2 == null || nBGFAFICHPM2.CLAODKOENFB == 0))
			{
				AGHHMENBCAK(IDJOLHPECMD: false);
				return;
			}
			break;
		}
		}
		LAMOJFLCOGH.KJKHOEOBEPE(KFKPFEIPADB != APDMMFCDMAM.Function);
		PLEOELFLJOO.KJKHOEOBEPE(KFKPFEIPADB == APDMMFCDMAM.Function);
		switch (KFKPFEIPADB)
		{
		case APDMMFCDMAM.Effect:
			DAMIOIBICOF();
			break;
		case APDMMFCDMAM.Attribute:
			IPIHCEIKHPP();
			break;
		case APDMMFCDMAM.Attack:
			ACIGOFIFDDF();
			break;
		case APDMMFCDMAM.Skill:
			EOIAFBCKJLF();
			break;
		case APDMMFCDMAM.Function:
			EHGFBDAHENF();
			break;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void ACIGOFIFDDF()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(660148);
		if (BANDDIANIBA == null)
		{
			BANDDIANIBA = new DKEEPBJEECH(KMGGBPIKCFH.GHHMGPGKEBD());
		}
		BANDDIANIBA.PKBKGFGNFBL(DILCKKBCIOP);
		BANDDIANIBA.ACIGOFIFDDF();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PLEOELFLJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpName");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KMGGBPIKCFH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Skill");
		NKHHKIOODMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Effect");
		IOGADJGAKLL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Damage");
		LAMOJFLCOGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNameOutside");
	}
}
