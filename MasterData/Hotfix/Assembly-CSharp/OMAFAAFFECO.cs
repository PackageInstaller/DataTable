using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OMAFAAFFECO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DECMGHKCKML
	{
		public uint NIGNAOPNOIE;

		public bool HHDHJNNDNHM;

		public DECMGHKCKML()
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

	private uint FGPLKPDODEB;

	private bool DNJKHODJANO;

	private NMACGCLCIBL MNLOAINACEJ;

	private List<uint> DKKBGJDOCMC = new List<uint>();

	private List<uint> NEBOMNDALAG = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DMNOKOKKABM;

	private RectTransform KDHJJGNBEHH;

	private ScrollListChild IENDKHBFPFI;

	private ScrollListChild MCJLLCMGCBC;

	private Text IDELPIJMEEI;

	private Image FOBCCEGPHCE;

	private Text DCLHIBHKHKB;

	private Text AMFPGGLMNAH;

	private SuperGridScrollerController ANOIOHOOKPJ;

	private SuperGridScrollerController FFPAMOPGEIL;

	private Button NLHEFBAELJH;

	private void ENCCEMFBGEI()
	{
		ANOIOHOOKPJ.FNDPOPNPFMI = JFKIANHFGAA;
		ANOIOHOOKPJ.PLPAJEHLGFB = CEGFPADFNKI;
		FFPAMOPGEIL.FNDPOPNPFMI = EGDOJJPMIOA;
		FFPAMOPGEIL.PLPAJEHLGFB = GLAKOEAMOJG;
	}

	private void FEMOFCKIJEA()
	{
		int num = Singleton<DJPFBGFCPHG>.Instance.JOGLPMKOBID(FGPLKPDODEB);
		int num2 = Singleton<DJPFBGFCPHG>.Instance.CFFLEJOFACF(FGPLKPDODEB);
		AMFPGGLMNAH.text = $"<color=#ebb72c>{num}</color>/{num2}";
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		FEMOFCKIJEA();
		HOEONJGOGON();
	}

	private void HOEONJGOGON()
	{
		bool flag = MNLOAINACEJ.PAPJDGEPNMB == 5;
		List<uint> list = (flag ? NEBOMNDALAG : DKKBGJDOCMC);
		list.Clear();
		HGGMMFFGIFF dataById = LKPKEOCIFAI.NNLJPMMNFHJ.GetDataById(FGPLKPDODEB);
		if (dataById != null)
		{
			list.AddRange(dataById.BJHIGAPDGBP);
		}
		list.Sort((uint id1, uint id2) =>
		{
			bool value = Singleton<DJPFBGFCPHG>.Instance.BICKGLIAIHA(id1);
			int num = Singleton<DJPFBGFCPHG>.Instance.BICKGLIAIHA(id2).CompareTo(value);
			return (num == 0) ? id1.CompareTo(id2) : num;
		});
		DMNOKOKKABM.KJKHOEOBEPE(!flag);
		KDHJJGNBEHH.KJKHOEOBEPE(flag);
		SuperGridScrollerController superGridScrollerController = (flag ? FFPAMOPGEIL : ANOIOHOOKPJ);
		superGridScrollerController.NDHGHLJMJKB = list.Count;
		superGridScrollerController.OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DMNOKOKKABM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Intelligence");
		KDHJJGNBEHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CollectionList");
		IENDKHBFPFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Intelligence");
		MCJLLCMGCBC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Collection");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ANOIOHOOKPJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_Intelligence");
		FFPAMOPGEIL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_CollectionList");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
	}

	private void BNIKEJEGCGO()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
	}

	private void EGDOJJPMIOA(LoopGridViewItem BPNAMLNEDMJ)
	{
		ENCADOKPDID iMBDBDFDNLH = new ENCADOKPDID(BPNAMLNEDMJ.transform, DNJKHODJANO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void HEOIBJNKKJO(GameObject BPHHALPPCME)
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

	private void JFKIANHFGAA(LoopGridViewItem BPNAMLNEDMJ)
	{
		LMJJFMDHDJC iMBDBDFDNLH = new LMJJFMDHDJC(BPNAMLNEDMJ.transform, DNJKHODJANO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void GLAKOEAMOJG(int JFDBEBMJNEE, LoopGridViewItem BKHFIGODBBD)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < NEBOMNDALAG.Count && BKHFIGODBBD.DMLAAAJAFLL is ENCADOKPDID eNCADOKPDID)
		{
			eNCADOKPDID.PKBKGFGNFBL(JFDBEBMJNEE + 1, NEBOMNDALAG.get_Item(JFDBEBMJNEE));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BNIKEJEGCGO();
		HCFBCLJIPLC();
		ENCCEMFBGEI();
		OOBMAFNFHCM();
	}

	public OMAFAAFFECO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is DECMGHKCKML dECMGHKCKML)
		{
			FGPLKPDODEB = dECMGHKCKML.NIGNAOPNOIE;
			DNJKHODJANO = dECMGHKCKML.HHDHJNNDNHM;
		}
	}

	private void HCFBCLJIPLC()
	{
		MNLOAINACEJ = LKPKEOCIFAI.HIDKGKDLDKL.GetDataById(FGPLKPDODEB);
		IDELPIJMEEI.text = Singleton<DJPFBGFCPHG>.Instance.KFAINGNGEIN((DJPFBGFCPHG.MHPDHOEOGKF)MNLOAINACEJ.PAPJDGEPNMB);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.GNJPECGNGKP(MNLOAINACEJ.PKLDANNOAMF);
		DCLHIBHKHKB.text = MNLOAINACEJ.LOFOELMBDBM.EFBNCCHMFCE;
	}

	private void CEGFPADFNKI(int JFDBEBMJNEE, LoopGridViewItem BKHFIGODBBD)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < DKKBGJDOCMC.Count && BKHFIGODBBD.DMLAAAJAFLL is LMJJFMDHDJC lMJJFMDHDJC)
		{
			lMJJFMDHDJC.PKBKGFGNFBL(JFDBEBMJNEE + 1, DKKBGJDOCMC.get_Item(JFDBEBMJNEE));
		}
	}
}
