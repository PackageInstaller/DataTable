using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF.DarKov;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBEJOPNGIBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KPIADIOEEKD
	{
		public List<OIJFLKHENML> BAAFFGEDLBK;

		public KPIADIOEEKD()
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

	private const float PKCIBOMEANH = 1.5f;

	private AJKNCHEJGEA NBDDONJMAGG;

	private List<OIJFLKHENML> BAAFFGEDLBK;

	private Sequence BHLDFIGIMBM;

	private readonly List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEHGEJNKGHF;

	private Text ALECGJNLLNK;

	private Text BMMKDFJOHKN;

	private Text BGLDFPCFPHD;

	private Text GLCGMDOKHBL;

	private Text KDPGLLEHFCF;

	private Text OENDECLFFCL;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ABDALNLHEPI;

	private RectTransform MJLOAODDHIJ;

	private RectTransform MOGLMFEJPPB;

	private RectTransform KBCNFEJEDPL;

	private RectTransform HMIENALOHDI;

	private Image AGOKBDPADPF;

	private Image BNLEHOCDDHL;

	private Text EHIPDFBGNKP;

	private RectTransform BJDKKBHOBPJ;

	private Text EBDOLHEBKAO;

	private RectTransform ICCJDMOBLCM;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OPHDMAMLECJ();
		AFDMBDHAJEP();
		MCONOOJFFKB();
	}

	private void AFDMBDHAJEP()
	{
		BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		ICCJDMOBLCM.KJKHOEOBEPE(JLDANEKNAAH: false);
		List<OIJFLKHENML> list = new List<OIJFLKHENML>();
		int count = list.Count;
		EBDOLHEBKAO.text = "搜刮物资";
		HFGHFMJGDEH.gameObject.BOCNBCKMHOI(count != 0);
		ABDALNLHEPI.gameObject.BOCNBCKMHOI(count == 0);
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (OIJFLKHENML item in list)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num + 1) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num + 1));
			MJHJCPICCOD mJHJCPICCOD = null;
			if (num >= CANOAFMBLPC.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(transform2);
				CANOAFMBLPC.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = CANOAFMBLPC.get_Item(num);
			}
			mJHJCPICCOD.AGBIEHDPONB(item, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<JDLIKLIDHNC>()?.DAAAHOFFMEL(KGLHBNLBMMA: false);
		DarKovGameRoot.Ins.EffectRoot.SetActive(value: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEHGEJNKGHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SubTitle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BMMKDFJOHKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumAdd");
		BGLDFPCFPHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumEgg");
		GLCGMDOKHBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumGold");
		KDPGLLEHFCF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumPurple");
		OENDECLFFCL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBlue");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		MJLOAODDHIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardEgg");
		MOGLMFEJPPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardGold");
		KBCNFEJEDPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardPurple");
		HMIENALOHDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardBlue");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		BNLEHOCDDHL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressAdd");
		EHIPDFBGNKP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MainTitle");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
		EBDOLHEBKAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Gain");
		ICCJDMOBLCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGoods");
	}

	[CompilerGenerated]
	private void GDHOFCFILBA(object BPNAMLNEDMJ)
	{
		EFMGEPKPACL();
	}

	private unsafe void EFMGEPKPACL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		};
	}

	public HBEJOPNGIBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		OIHOGBPKLCN = false;
		NIJBHLMPMMB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			KPIADIOEEKD kPIADIOEEKD = (KPIADIOEEKD)MMCIMBBDCPD.CEGOMBCLFEM;
			if (kPIADIOEEKD != null)
			{
				BAAFFGEDLBK = kPIADIOEEKD.BAAFFGEDLBK;
			}
			else
			{
				Debug.LogError("param == null in UIDarkzoneExploreSpecialSettlementPanel.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIDarkzoneExploreSpecialSettlementPanel.OnInit()!");
		}
	}

	private void OPHDMAMLECJ()
	{
		EHIPDFBGNKP.text = "成功撤离";
		AEHGEJNKGHF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void MCONOOJFFKB()
	{
		if (NBDDONJMAGG != null)
		{
			NBDDONJMAGG.OFCHJEBIIKP();
			NBDDONJMAGG = null;
		}
		NBDDONJMAGG = JMNKAHAFJKC(1.5f, (object BPNAMLNEDMJ) =>
		{
			EFMGEPKPACL();
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (NBDDONJMAGG != null)
		{
			NBDDONJMAGG.OFCHJEBIIKP();
			NBDDONJMAGG = null;
		}
		if (BHLDFIGIMBM != null)
		{
			BHLDFIGIMBM.Kill();
			BHLDFIGIMBM = null;
		}
		CANOAFMBLPC.Clear();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}
}
