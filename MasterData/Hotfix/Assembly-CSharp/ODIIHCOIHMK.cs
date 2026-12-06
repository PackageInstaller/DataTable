using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODIIHCOIHMK : LAFHHMMEIFI
{
	private ScrollListChild GPICNIGEFGD;

	private Transform AOEPKPEPOMG;

	private List<MJHJCPICCOD> POEDINDGEEO = new List<MJHJCPICCOD>();

	private AJKNCHEJGEA AJJGJKBEIHD;

	private JGBOPBOLMHO ONHGBHGIJGM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PAGLPGPDAFJ;

	private Text PDBODOOLDOD;

	private UICountdown PCLDJIPGNJB;

	private GFButton HPGIPKCFNAI;

	private Button CLGCPGOHAND;

	private Button MFOACPGPPMN;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect LEOHCLKBGBB;

	private RectTransform GNAENNIEAPG;

	private RectTransform BIKDNDBOLHC;

	private RectTransform CFHHCJPAGIG;

	private UIReplaceSkin OOHGBMAODPJ;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public unsafe override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		PDBODOOLDOD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		CFHHCJPAGIG.KJKHOEOBEPE(JLDANEKNAAH: true);
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ <= *(double*)(*(ulong*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0x24*/;
		};
		PCLDJIPGNJB.GMBABDPHHIL(JJCPCAMCGPJ.ONICPOLHFEP);
		ButtonEventTriggerListener.GMBACJEEACH(HPGIPKCFNAI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossAvgDialog, new HCJOGCDMOBE.LPMBECNMFKH
			{
				HADLJHNHFNC = FNGJOOCFPDL,
				LINLOOIAAAL = false
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HFKAEGCLGKO.KJHNJCLDPPK(FNGJOOCFPDL);
		};
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById2.DCKHJEPAPOG))
		{
			return;
		}
		string[] array = dataById2.DCKHJEPAPOG.Split(',');
		int num = 0;
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			uint iHCHOJFOAAJ = uint.Parse(array[num2]);
			MJHJCPICCOD mJHJCPICCOD;
			if (num >= POEDINDGEEO.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				POEDINDGEEO.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = POEDINDGEEO.get_Item(num);
			}
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
			mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		for (int num3 = num; num3 < POEDINDGEEO.Count; num3++)
		{
			POEDINDGEEO.get_Item(num3).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (ONHGBHGIJGM == null)
		{
			ONHGBHGIJGM = new JGBOPBOLMHO(BIKDNDBOLHC, FNGJOOCFPDL);
		}
		GPICNIGEFGD = MFOACPGPPMN.transform.GetComponent<LuaBindingNew>()?.GMBACJEEACH<ScrollListChild>("mScrollItem_RedPoint");
		if (GPICNIGEFGD != null)
		{
			GPICNIGEFGD.KJKHOEOBEPE(JLDANEKNAAH: true);
			AOEPKPEPOMG = GPICNIGEFGD.GHHMGPGKEBD();
			UIRedPointWatcher.FNHOIPPPNIL(AOEPKPEPOMG, "Main/Activity/WorldBoss/Result");
		}
		HFKAEGCLGKO.HODENJDBHLB(FNGJOOCFPDL, OOHGBMAODPJ);
	}

	public override void PKBKGFGNFBL(ABODIJCIPCF OBEPKIONOOC)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Unknown opcode: 0xE9*/;
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossAvgDialog, new HCJOGCDMOBE.LPMBECNMFKH
		{
			HADLJHNHFNC = FNGJOOCFPDL,
			LINLOOIAAAL = false
		});
	}

	public override void FALCDMCOLAO()
	{
		LEOHCLKBGBB.horizontalNormalizedPosition = 0f;
		GPICNIGEFGD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (AOEPKPEPOMG != null)
		{
			Object.Destroy(AOEPKPEPOMG.gameObject);
		}
		PCIKKIOHMNI();
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private unsafe void NPONELLBBMF(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ <= *(double*)(*(ulong*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in POEDINDGEEO)
		{
			item.MHEEICBDOEE();
		}
		POEDINDGEEO.Clear();
		ONHGBHGIJGM?.MHEEICBDOEE();
	}

	private void BBBMAOBOJMP()
	{
		PCIKKIOHMNI();
		AJJGJKBEIHD = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(DFENLGALDEA - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPHHALPPCME) =>
		{
			bool flag = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is IHIFABENNDK;
			if (!flag)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIActivityDialog);
			}
			int? num = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.LLODOHKONNJ.NHKPCEKHMKG;
			if (flag || num == 41086 || num == 30088)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260010));
			}
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIWorldBossAvgDialog))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWorldBossAvgDialog);
			}
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIComDescriptionDialog))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDescriptionDialog);
			}
			AOOFKKPLKKN();
		});
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject PJIBLJBPEAO)
	{
		HFKAEGCLGKO.KJHNJCLDPPK(FNGJOOCFPDL);
	}

	private void PCIKKIOHMNI()
	{
		if (AJJGJKBEIHD != null)
		{
			AJJGJKBEIHD.OFCHJEBIIKP();
			AJJGJKBEIHD = null;
		}
	}

	[CompilerGenerated]
	private void PNDPBFCHBLI(object BPHHALPPCME)
	{
		bool flag = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is IHIFABENNDK;
		if (!flag)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIActivityDialog);
		}
		int? num = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.LLODOHKONNJ.NHKPCEKHMKG;
		if (flag || num == 41086 || num == 30088)
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260010));
		}
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIWorldBossAvgDialog))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWorldBossAvgDialog);
		}
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIComDescriptionDialog))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDescriptionDialog);
		}
		AOOFKKPLKKN();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PAGLPGPDAFJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextSupport");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		PCLDJIPGNJB = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Time");
		HPGIPKCFNAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnVideo");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LEOHCLKBGBB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpRewardList");
		GNAENNIEAPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Load");
		BIKDNDBOLHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvatar");
		CFHHCJPAGIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Detail");
		OOHGBMAODPJ = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossEndItem");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		uint jGCHJNDCACB = BNDNAEHHCIL.KJCDGIMEPEC(FNGJOOCFPDL);
		HPGIPKCFNAI.KJKHOEOBEPE((HFKAEGCLGKO.DJEBABEEENL(jGCHJNDCACB, GKJLPBCKBLK.Prepare) && HFKAEGCLGKO.CMAHHJABOGK(jGCHJNDCACB, GKJLPBCKBLK.Prepare)) || (HFKAEGCLGKO.DJEBABEEENL(jGCHJNDCACB, GKJLPBCKBLK.Battle) && HFKAEGCLGKO.CMAHHJABOGK(jGCHJNDCACB, GKJLPBCKBLK.Battle)) || (HFKAEGCLGKO.DJEBABEEENL(jGCHJNDCACB, GKJLPBCKBLK.Result) && HFKAEGCLGKO.CMAHHJABOGK(jGCHJNDCACB, GKJLPBCKBLK.Result)));
		AOEPKPEPOMG = MFOACPGPPMN.transform.GetComponent<LuaBindingNew>()?.GMBACJEEACH<Transform>("mTran_RedPoint");
	}

	public override void CBNHIAGIGNK()
	{
		PCIKKIOHMNI();
		base.CBNHIAGIGNK();
	}

	public ODIIHCOIHMK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		UIRedPointWatcher.FNHOIPPPNIL(HCCCMKBBEIF.transform, "Main/Activity/WorldBoss/Result");
	}
}
