using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NEAKMLHBILK
{
	private readonly List<ScrollListChild> MOHAIEJHLGB = new List<ScrollListChild>();

	public DIBHIKMOANN JECDILPGLID;

	public BDPBNDNFJPO BDPBNDNFJPO;

	public JHPDIBAJOBL JHPDIBAJOBL;

	private Action<NEAKMLHBILK> BIFACKGDONA;

	private Action<NEAKMLHBILK> BEANIFLIOHN;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private int CKOJMDAONBB;

	private int CCFNJIAIHMB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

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

	private RectTransform DFECAADCPAH;

	private RectTransform BFNLHMLHABD;

	private Image PECOHJBOCGA;

	private Text DCLHIBHKHKB;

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

	public int BGGMGDINAJH()
	{
		return CCFNJIAIHMB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void IAEGKMMCOLH(JHPDIBAJOBL JJJNLGDNFHJ, List<uint> LBPCMPBFGAM, Action<NEAKMLHBILK> OBCBPFPFOEO = null, Action<NEAKMLHBILK> CALAGLALGLJ = null)
	{
		JECDILPGLID = null;
		BDPBNDNFJPO = null;
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JJJNLGDNFHJ.BJHIGAPDGBP, 0L);
		BOGDIDAMAMK.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(JJJNLGDNFHJ.BJHIGAPDGBP));
		NPJOHOPLACD.color = KFBALINEKEE(JJJNLGDNFHJ.AJMMNLAEJDP);
		CCPBCKDFJBA.color = KFBALINEKEE(JJJNLGDNFHJ.AJMMNLAEJDP);
		CKOJMDAONBB = num;
		JHPDIBAJOBL = JJJNLGDNFHJ;
		BIFACKGDONA = OBCBPFPFOEO;
		BEANIFLIOHN = CALAGLALGLJ;
		MLIFOADNEJB.KJKHOEOBEPE(LBPCMPBFGAM.Contains(JJJNLGDNFHJ.BJHIGAPDGBP));
		CCFNJIAIHMB = num;
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		DFECAADCPAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (ScrollListChild item in MOHAIEJHLGB)
		{
			item.PNIJEOPHBEE();
		}
		foreach (uint item2 in LBPCMPBFGAM)
		{
			if (JJJNLGDNFHJ.BJHIGAPDGBP == item2)
			{
				CCFNJIAIHMB--;
			}
		}
		CCFNJIAIHMB = Math.Max(0, CCFNJIAIHMB);
		ALECGJNLLNK.text = $"{CKOJMDAONBB - CCFNJIAIHMB}/{CKOJMDAONBB}";
		JBCHNHKKINF(JJJNLGDNFHJ.MOLMKCBPIAH);
	}

	public void JFMDOEFBFGM(BDPBNDNFJPO PDNKENOEABP, Action<NEAKMLHBILK> OBCBPFPFOEO = null)
	{
		BDPBNDNFJPO = PDNKENOEABP;
		JECDILPGLID = null;
		JHPDIBAJOBL = null;
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		KeyValuePair<uint, uint> keyValuePair = PDNKENOEABP.BKFANBEDHJN.First();
		BOGDIDAMAMK.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(PDNKENOEABP.BJHIGAPDGBP));
		ALECGJNLLNK.text = (PDNKENOEABP.IGEOKNILOCF ? keyValuePair.Value.ToString() : HOMJKCMHFCE.OEFJKLGKDEC(103050));
		ALECGJNLLNK.KJKHOEOBEPE(!PDNKENOEABP.AKDLELACIFF);
		JBCHNHKKINF(BDPBNDNFJPO.MOLMKCBPIAH);
		NPJOHOPLACD.color = Color.grey;
		CCPBCKDFJBA.color = Color.grey;
		DFECAADCPAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MOHAIEJHLGB.get_Item(0).PNIJEOPHBEE();
		HCCCMKBBEIF.KJKHOEOBEPE(!PDNKENOEABP.AKDLELACIFF && PDNKENOEABP.IGEOKNILOCF);
		HCCCMKBBEIF.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		NGAHDLCHJLE.KJKHOEOBEPE(!PDNKENOEABP.IGEOKNILOCF);
		BFNLHMLHABD.KJKHOEOBEPE(BDPBNDNFJPO.IGEOKNILOCF && !PDNKENOEABP.AKDLELACIFF);
		PECOHJBOCGA.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(keyValuePair.Key));
		NGAHDLCHJLE.KJKHOEOBEPE(PDNKENOEABP.CJDBGAAANPA);
		if (PDNKENOEABP.CJDBGAAANPA)
		{
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 2);
			EHNHHFHDFJK.ABKMCKCGHPF(() =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(803231));
			});
			return;
		}
		if (PDNKENOEABP.AKDLELACIFF)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(PDNKENOEABP.BJHIGAPDGBP);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(EHNHHFHDFJK.gameObject, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 5);
			return;
		}
		BIFACKGDONA = OBCBPFPFOEO;
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		EHNHHFHDFJK.ABKMCKCGHPF(() =>
		{
			//IL_0004: Invalid comparison between Unknown and I8
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ <= (long)(int)(ushort)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000d: Stack underflow*// /*Error near IL_000a: ldloca 54 (out-of-bounds)*/;
			/*Error near IL_000d: Invalid branch target*/;
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public void JBCHNHKKINF(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		CPCHHGOFGPK.HIJJGEMFMMD(DCLHIBHKHKB, LOFOELMBDBM, "...");
	}

	public Color KFBALINEKEE(uint MFMILBNKCPM)
	{
		return APCFNMEIDEM.ONJGAEDNGAH((int)MFMILBNKCPM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EHNHHFHDFJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyCookFoodItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NDBFBOOFGLP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute1");
		MEKJGGJKFED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute2");
		KAFCILJGNHI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute3");
		MLMBNPCKMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Choose");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BOGDIDAMAMK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Food");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		NPJOHOPLACD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FoodRank");
		CCPBCKDFJBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FoodRank1");
		MLIFOADNEJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reduce");
		DBGMIKIGDAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpReduce");
		DFECAADCPAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFocus");
		BFNLHMLHABD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardIcon");
		PECOHJBOCGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RewardIcon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void MBKJPGINHFJ()
	{
		ALECGJNLLNK.text = $"{CKOJMDAONBB - CCFNJIAIHMB}/{CKOJMDAONBB}";
		MLIFOADNEJB.KJKHOEOBEPE(CCFNJIAIHMB < CKOJMDAONBB);
	}

	public void GOMOFFDBHBM(BDPBNDNFJPO PDNKENOEABP, Action<NEAKMLHBILK> OBCBPFPFOEO = null)
	{
		BDPBNDNFJPO = PDNKENOEABP;
		JECDILPGLID = null;
		JHPDIBAJOBL = null;
		IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		BOGDIDAMAMK.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(PDNKENOEABP.BJHIGAPDGBP));
		Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(PDNKENOEABP.BJHIGAPDGBP, 0L);
		ALECGJNLLNK.text = ((PDNKENOEABP.OENBIMHBMAG < 3) ? HOMJKCMHFCE.OEFJKLGKDEC(803212) : HOMJKCMHFCE.OEFJKLGKDEC(803213));
		NPJOHOPLACD.color = Color.grey;
		CCPBCKDFJBA.color = Color.grey;
		JBCHNHKKINF(BDPBNDNFJPO.MOLMKCBPIAH);
		MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		BIFACKGDONA = OBCBPFPFOEO;
		MOHAIEJHLGB.get_Item(0).PNIJEOPHBEE();
		if (!string.IsNullOrEmpty(PDNKENOEABP.AKJKPPFFHOF))
		{
			MOHAIEJHLGB.get_Item(0).JBJILGPFMHJ().GetComponent<LuaBindingNew>()
				.GMBACJEEACH<Image>("mImg_Icon")
				.DMDCAAIMKDO(APCFNMEIDEM.EDNEPIAHFOO(PDNKENOEABP.AKJKPPFFHOF));
		}
		DFECAADCPAH.KJKHOEOBEPE(PDNKENOEABP.AMOAPPGEFKK);
	}

	public int OLDOLOILBAG()
	{
		return CKOJMDAONBB - CCFNJIAIHMB;
	}

	public void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		EHNHHFHDFJK.interactable = LIGNLLAANKI;
	}

	public void GJJMMAKNCBM()
	{
		CCFNJIAIHMB++;
		if (CCFNJIAIHMB >= CKOJMDAONBB)
		{
			CCFNJIAIHMB = CKOJMDAONBB;
		}
	}

	[CompilerGenerated]
	private void NBPJKCFHBPD()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ <= (long)(int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000d: Stack underflow*// /*Error near IL_000a: ldloca 54 (out-of-bounds)*/;
		/*Error near IL_000d: Invalid branch target*/;
	}

	public void PIKFPBBPKKF()
	{
		CCFNJIAIHMB--;
		if (CCFNJIAIHMB <= 0)
		{
			CCFNJIAIHMB = 0;
		}
	}

	public NEAKMLHBILK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CCFNJIAIHMB = 0;
		MOHAIEJHLGB.Add(NDBFBOOFGLP);
		MOHAIEJHLGB.Add(MEKJGGJKFED);
		MOHAIEJHLGB.Add(KAFCILJGNHI);
		EHNHHFHDFJK.ABKMCKCGHPF(() =>
		{
			//IL_0004: Invalid comparison between Unknown and I8
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ <= (long)(int)(ushort)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000d: Stack underflow*// /*Error near IL_000a: ldloca 54 (out-of-bounds)*/;
			/*Error near IL_000d: Invalid branch target*/;
		});
		DBGMIKIGDAK.ABKMCKCGHPF(() =>
		{
			PIKFPBBPKKF();
			IDHHLILEFDP();
			BEANIFLIOHN?.Invoke(this);
		});
	}

	[CompilerGenerated]
	private void OINNOHFCMOD()
	{
		PIKFPBBPKKF();
		IDHHLILEFDP();
		BEANIFLIOHN?.Invoke(this);
	}

	public void AFFEFIPHJLP(bool AEGBDPPNNHC)
	{
		MLMBNPCKMNF.KJKHOEOBEPE(AEGBDPPNNHC);
		EHNHHFHDFJK.interactable = !AEGBDPPNNHC;
	}

	public void AJPNHAKJPKP(DIBHIKMOANN IFFLEHCKDLJ, Action<NEAKMLHBILK> OBCBPFPFOEO = null)
	{
		JECDILPGLID = IFFLEHCKDLJ;
		BDPBNDNFJPO = null;
		JHPDIBAJOBL = null;
		string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
		if (IFFLEHCKDLJ.IDGJGFOCDPD)
		{
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(800775);
		}
		else
		{
			ALECGJNLLNK.text = text + ((IFFLEHCKDLJ.CBLHHMLLKCE == 0) ? 1u : IFFLEHCKDLJ.CBLHHMLLKCE);
		}
		JBCHNHKKINF(IFFLEHCKDLJ.MOLMKCBPIAH);
		NPJOHOPLACD.color = KFBALINEKEE(IFFLEHCKDLJ.IILPPJKCLIO);
		CCPBCKDFJBA.color = KFBALINEKEE(IFFLEHCKDLJ.IILPPJKCLIO);
		DFECAADCPAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BOGDIDAMAMK.DMDCAAIMKDO(APCFNMEIDEM.FMDKIMCMDMB(string.Format(MMINMKOMMIA.LLNEIHGAKDG, IFFLEHCKDLJ.OCLJNEHJJDN)));
		for (int i = 0; i < MOHAIEJHLGB.Count; i++)
		{
			MOHAIEJHLGB.get_Item(i).PNIJEOPHBEE();
			if (IFFLEHCKDLJ.PNOFHCOEBPP.Count > i)
			{
				uint num = IFFLEHCKDLJ.PNOFHCOEBPP.get_Item(i);
				AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num);
				MOHAIEJHLGB.get_Item(i).JBJILGPFMHJ().GetComponent<LuaBindingNew>()
					.GMBACJEEACH<Image>("mImg_Icon")
					.DMDCAAIMKDO(APCFNMEIDEM.EDNEPIAHFOO(dataById.LOKLNIFDLHI));
			}
		}
		if (IFFLEHCKDLJ.CJDBGAAANPA)
		{
			int num2 = 0;
			if (IFFLEHCKDLJ.GALOLIBPMNF != 0)
			{
				num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(IFFLEHCKDLJ.GALOLIBPMNF, 0L);
			}
			bool flag = IFFLEHCKDLJ.HKKAEOOHDDH != 0 && num2 >= IFFLEHCKDLJ.HKKAEOOHDDH;
			if (IFFLEHCKDLJ.FGNBELOMJEB)
			{
				IIELBLPBLKC.SetInteger(GGKJCGLJEKO, flag ? 3 : 2);
			}
			else
			{
				IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 1);
			}
			NGAHDLCHJLE.KJKHOEOBEPE(IFFLEHCKDLJ.FGNBELOMJEB);
		}
		else
		{
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
		}
		BIFACKGDONA = OBCBPFPFOEO;
		MLIFOADNEJB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void NLNAJAICMGD()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ <= (long)(int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000d: Stack underflow*// /*Error near IL_000a: ldloca 54 (out-of-bounds)*/;
		/*Error near IL_000d: Invalid branch target*/;
	}

	public void EHEOFKFFGAB()
	{
		IIELBLPBLKC.Play("UnLock");
	}
}
