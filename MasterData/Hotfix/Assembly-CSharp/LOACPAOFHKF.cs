using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOACPAOFHKF : LAFHHMMEIFI
{
	private ScrollListChild GPICNIGEFGD;

	private Transform AOEPKPEPOMG;

	private List<MJHJCPICCOD> POEDINDGEEO = new List<MJHJCPICCOD>();

	private AJKNCHEJGEA AJJGJKBEIHD;

	private bool PKMOINEKCNC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private Button CLGCPGOHAND;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect LEOHCLKBGBB;

	private UICountdown FOHHFLLEDNO;

	private UICountdown IEDAMBOBOGE;

	private Text BALPIFAECBK;

	private GFButton HPGIPKCFNAI;

	private UIReplaceSkin KGEEHOEHKHI;

	public override void PKBKGFGNFBL(ABODIJCIPCF OBEPKIONOOC)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Unknown opcode: 0xE9*/;
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in POEDINDGEEO)
		{
			item.MHEEICBDOEE();
		}
		POEDINDGEEO.Clear();
	}

	public override void CBNHIAGIGNK()
	{
		PCIKKIOHMNI();
		base.CBNHIAGIGNK();
	}

	public LOACPAOFHKF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void PCIKKIOHMNI()
	{
		if (AJJGJKBEIHD != null)
		{
			AJJGJKBEIHD.OFCHJEBIIKP();
			AJJGJKBEIHD = null;
		}
	}

	public override void FALCDMCOLAO()
	{
		GPICNIGEFGD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (AOEPKPEPOMG != null)
		{
			Object.Destroy(AOEPKPEPOMG.gameObject);
		}
		PCIKKIOHMNI();
		base.FALCDMCOLAO();
	}

	public unsafe override void FAGHHFMMNLH()
	{
		if (PKMOINEKCNC)
		{
			return;
		}
		PKMOINEKCNC = true;
		DCLHIBHKHKB.text = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
		CLGCPGOHAND.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (CLGCPGOHAND != null)
		{
			CLGCPGOHAND.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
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
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<BNDNAEHHCIL>.Instance.GJBDFLIKACE(FNGJOOCFPDL, (int ACLKPJIAEPK) =>
				{
					if (ACLKPJIAEPK == -1000001)
					{
						if (BNDNAEHHCIL.FBGJMJOALOO(FNGJOOCFPDL) == GKJLPBCKBLK.Prepare)
						{
							JCNCKLAHKLE jCNCKLAHKLE = Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(FNGJOOCFPDL);
							if (jCNCKLAHKLE.IFJFCMHELAI() != 0)
							{
								jCNCKLAHKLE.KEBDIJLHDGD();
							}
							else
							{
								jCNCKLAHKLE.LGGBOLKJLPE();
							}
							JCNCKLAHKLE.DNNNEGKGPPF(FNGJOOCFPDL);
						}
						else
						{
							LoggerHelper.Error($"activityId[{FNGJOOCFPDL}] 不是应援期活动，不该由应援期汇聚页入口进入");
						}
					}
				});
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(HPGIPKCFNAI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HFKAEGCLGKO.OOFHCHMOAKF(FNGJOOCFPDL);
			HFKAEGCLGKO.APNLHCGAMCF(FNGJOOCFPDL);
		};
		uint jGCHJNDCACB = HFKAEGCLGKO.HBECPFFJHJI(FNGJOOCFPDL).IHCHOJFOAAJ;
		if (LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(HFKAEGCLGKO.PCIEIPDLPGP(jGCHJNDCACB, GKJLPBCKBLK.Result)) == null)
		{
			IEDAMBOBOGE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			IEDAMBOBOGE.KJKHOEOBEPE(JLDANEKNAAH: true);
			IEDAMBOBOGE.GMBABDPHHIL(DFENLGALDEA);
		}
		BALPIFAECBK.text = $"{DKPKAKAEJLO.ODOGCFLNIEM(DFENLGALDEA):yyyy.MM.dd}\n{HOMJKCMHFCE.OEFJKLGKDEC(570008)}";
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById.DCKHJEPAPOG))
		{
			return;
		}
		string[] array = dataById.DCKHJEPAPOG.Split(',');
		LEOHCLKBGBB.horizontalNormalizedPosition = 0f;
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
		UIRedPointWatcher.FNHOIPPPNIL(AOEPKPEPOMG, "Main/Activity/WorldBoss/Prepare");
		HFKAEGCLGKO.HODENJDBHLB(FNGJOOCFPDL, KGEEHOEHKHI);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	[CompilerGenerated]
	private void ONGMNDALGAK(GameObject PJIBLJBPEAO)
	{
		HFKAEGCLGKO.OOFHCHMOAKF(FNGJOOCFPDL);
		HFKAEGCLGKO.APNLHCGAMCF(FNGJOOCFPDL);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		GPICNIGEFGD = MFOACPGPPMN.transform.GetComponent<LuaBindingNew>()?.GMBACJEEACH<ScrollListChild>("mScrollItem_RedPoint");
		if (GPICNIGEFGD != null)
		{
			GPICNIGEFGD.KJKHOEOBEPE(JLDANEKNAAH: true);
			AOEPKPEPOMG = GPICNIGEFGD.GHHMGPGKEBD();
			UIRedPointWatcher.FNHOIPPPNIL(AOEPKPEPOMG, "Main/Activity/WorldBoss/Prepare");
		}
		uint jGCHJNDCACB = HFKAEGCLGKO.HBECPFFJHJI(FNGJOOCFPDL).IHCHOJFOAAJ;
		HPGIPKCFNAI.KJKHOEOBEPE(HFKAEGCLGKO.DJEBABEEENL(jGCHJNDCACB, GKJLPBCKBLK.Prepare) && HFKAEGCLGKO.CMAHHJABOGK(jGCHJNDCACB, GKJLPBCKBLK.Prepare));
		BBBMAOBOJMP();
	}

	[CompilerGenerated]
	private void CCIIMBLCEPO(object BPHHALPPCME)
	{
		bool flag = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is IHIFABENNDK;
		if (!flag)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIActivityDialog);
		}
		if (!flag)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 41086)
			{
				goto IL_005c;
			}
		}
		PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260010));
		goto IL_005c;
		IL_005c:
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIComDescriptionDialog))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDescriptionDialog);
		}
		AOOFKKPLKKN();
	}

	[CompilerGenerated]
	private void HGFFMHIFDCD(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<BNDNAEHHCIL>.Instance.GJBDFLIKACE(FNGJOOCFPDL, (int ACLKPJIAEPK) =>
		{
			if (ACLKPJIAEPK == -1000001)
			{
				if (BNDNAEHHCIL.FBGJMJOALOO(FNGJOOCFPDL) == GKJLPBCKBLK.Prepare)
				{
					JCNCKLAHKLE jCNCKLAHKLE = Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(FNGJOOCFPDL);
					if (jCNCKLAHKLE.IFJFCMHELAI() != 0)
					{
						jCNCKLAHKLE.KEBDIJLHDGD();
					}
					else
					{
						jCNCKLAHKLE.LGGBOLKJLPE();
					}
					JCNCKLAHKLE.DNNNEGKGPPF(FNGJOOCFPDL);
				}
				else
				{
					LoggerHelper.Error($"activityId[{FNGJOOCFPDL}] 不是应援期活动，不该由应援期汇聚页入口进入");
				}
			}
		});
	}

	[CompilerGenerated]
	private void JDDNPMBDFIO(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK != -1000001)
		{
			return;
		}
		if (BNDNAEHHCIL.FBGJMJOALOO(FNGJOOCFPDL) == GKJLPBCKBLK.Prepare)
		{
			JCNCKLAHKLE jCNCKLAHKLE = Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(FNGJOOCFPDL);
			if (jCNCKLAHKLE.IFJFCMHELAI() != 0)
			{
				jCNCKLAHKLE.KEBDIJLHDGD();
			}
			else
			{
				jCNCKLAHKLE.LGGBOLKJLPE();
			}
			JCNCKLAHKLE.DNNNEGKGPPF(FNGJOOCFPDL);
		}
		else
		{
			LoggerHelper.Error($"activityId[{FNGJOOCFPDL}] 不是应援期活动，不该由应援期汇聚页入口进入");
		}
	}

	[CompilerGenerated]
	private unsafe void HDKCCCCLDPL(GameObject PJIBLJBPEAO)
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
			if (!flag)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 41086)
				{
					goto IL_005c;
				}
			}
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260010));
			goto IL_005c;
			IL_005c:
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIComDescriptionDialog))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDescriptionDialog);
			}
			AOOFKKPLKKN();
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LEOHCLKBGBB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpRewardList");
		FOHHFLLEDNO = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Des");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		HPGIPKCFNAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnVideo");
		KGEEHOEHKHI = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossSupportItem");
	}
}
