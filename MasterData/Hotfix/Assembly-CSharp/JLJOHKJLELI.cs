using System;
using System.Collections.Generic;

public static class JLJOHKJLELI
{
	private const string MBACPLJEGHI = "";

	private const string NDJEDAAIEON = "path:";

	public static readonly BPEKIJBDEFE[] PLLDDCKALDD;

	public static readonly NGOPGLCMNNN[] NAFMLNDGLNP;

	public static readonly int LHNLMDGKFEL;

	public static readonly LECJFHMHIPM[] IPNHALNLBLO;

	public static readonly LECJFHMHIPM[] ECJAKAEBFPC;

	private static readonly BPEKIJBDEFE[] AFJHINAAHBC;

	private static readonly bool[][] DEEKJKABOHB;

	public static bool PFKIIOHFNNC(LECJFHMHIPM FEEFMPNHIOM)
	{
		return GMBACJEEACH(FEEFMPNHIOM)?.PFKIIOHFNNC ?? false;
	}

	public static string ENFJAGDPNLN(LECJFHMHIPM FEEFMPNHIOM)
	{
		BPEKIJBDEFE bPEKIJBDEFE = GMBACJEEACH(FEEFMPNHIOM);
		if (bPEKIJBDEFE == null)
		{
			return FEEFMPNHIOM.ToString();
		}
		return bPEKIJBDEFE.MOLMKCBPIAH;
	}

	private static void CJCMHKBDPDP()
	{
		for (int i = 0; i < PLLDDCKALDD.Length; i++)
		{
			BPEKIJBDEFE bPEKIJBDEFE = PLLDDCKALDD[i];
			int bJHIGAPDGBP = (int)bPEKIJBDEFE.BJHIGAPDGBP;
			if (bJHIGAPDGBP < 0 || bJHIGAPDGBP >= LHNLMDGKFEL)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog element out of range id={1}", "[DarKovGuide]", bPEKIJBDEFE.BJHIGAPDGBP));
			}
			else if (AFJHINAAHBC[bJHIGAPDGBP] != null)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog duplicated element id={1}", "[DarKovGuide]", bPEKIJBDEFE.BJHIGAPDGBP));
			}
			else
			{
				AFJHINAAHBC[bJHIGAPDGBP] = bPEKIJBDEFE;
			}
		}
		for (int j = 0; j < LHNLMDGKFEL; j++)
		{
			if (AFJHINAAHBC[j] == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog missing element id={1}", "[DarKovGuide]", (LECJFHMHIPM)j) + "(枚举加了值但清单没加行)");
			}
		}
	}

	private static void CNINIJOBAGO()
	{
		bool[] array = new bool[LHNLMDGKFEL];
		int num = 0;
		for (int i = 0; i < NAFMLNDGLNP.Length; i++)
		{
			NGOPGLCMNNN nGOPGLCMNNN = NAFMLNDGLNP[i];
			if ((int)nGOPGLCMNNN.MKFKIGOPDGB <= num)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud stage order broken stage={1}", "[DarKovGuide]", nGOPGLCMNNN.MKFKIGOPDGB) + $" row={i}(档表行序必须按档位值严格递增,否则本档会把后续档位的元素一起提前放出)");
			}
			num = (int)nGOPGLCMNNN.MKFKIGOPDGB;
			LECJFHMHIPM[] pCPFALMGEFF = nGOPGLCMNNN.PCPFALMGEFF;
			int num2 = 0;
			while (pCPFALMGEFF != null && num2 < pCPFALMGEFF.Length)
			{
				int num3 = (int)pCPFALMGEFF[num2];
				if (num3 < 0 || num3 >= LHNLMDGKFEL)
				{
					ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud stage unlock out of range stage={1}", "[DarKovGuide]", nGOPGLCMNNN.MKFKIGOPDGB));
				}
				else
				{
					array[num3] = true;
				}
				num2++;
			}
			int mKFKIGOPDGB = (int)nGOPGLCMNNN.MKFKIGOPDGB;
			if (mKFKIGOPDGB <= 0 || mKFKIGOPDGB >= DEEKJKABOHB.Length)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud stage out of range stage={1}", "[DarKovGuide]", nGOPGLCMNNN.MKFKIGOPDGB));
				continue;
			}
			bool[] array2 = new bool[LHNLMDGKFEL];
			for (int j = 0; j < LHNLMDGKFEL; j++)
			{
				array2[j] = array[j];
			}
			DEEKJKABOHB[mKFKIGOPDGB] = array2;
		}
	}

	private static int OPDPAFGABKC()
	{
		int num = 0;
		DNBJPELLDBG[] array = (DNBJPELLDBG[])Enum.GetValues(typeof(DNBJPELLDBG));
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = (int)array[i];
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public static bool DKGPLDDLPLE(string JJHIEGJDPCP, out string LJOKKHADJFE)
	{
		LJOKKHADJFE = null;
		if (string.IsNullOrEmpty(JJHIEGJDPCP) || !JJHIEGJDPCP.StartsWith("path:", StringComparison.Ordinal))
		{
			return false;
		}
		LJOKKHADJFE = JJHIEGJDPCP.Substring("path:".Length);
		return true;
	}

	private static void MNGEINADDCJ()
	{
		DNBJPELLDBG[] array = (DNBJPELLDBG[])Enum.GetValues(typeof(DNBJPELLDBG));
		foreach (DNBJPELLDBG dNBJPELLDBG in array)
		{
			int num = (int)dNBJPELLDBG;
			if (dNBJPELLDBG != DNBJPELLDBG.None && (num <= 0 || num >= DEEKJKABOHB.Length || DEEKJKABOHB[num] == null))
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog missing stage stage={1}", "[DarKovGuide]", dNBJPELLDBG) + "(枚举加了档位但档表没加行,该档接管会回落成不接管,按钮显隐将由业务自己决定)");
			}
		}
	}

	public static bool KDDFPGDNMOA(LECJFHMHIPM FEEFMPNHIOM, bool ECHPONAECLP, out string JJHIEGJDPCP)
	{
		JJHIEGJDPCP = null;
		BPEKIJBDEFE bPEKIJBDEFE = GMBACJEEACH(FEEFMPNHIOM);
		if (bPEKIJBDEFE == null)
		{
			return false;
		}
		JJHIEGJDPCP = (ECHPONAECLP ? bPEKIJBDEFE.PAFEKMMIBHE : bPEKIJBDEFE.GLEBLAEFKKH);
		return !string.IsNullOrEmpty(JJHIEGJDPCP);
	}

	static JLJOHKJLELI()
	{
		PLLDDCKALDD = new BPEKIJBDEFE[61]
		{
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.MoveStick,
				MOLMKCBPIAH = "移动摇杆",
				PAFEKMMIBHE = "mBind_Move",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.CameraStick,
				MOLMKCBPIAH = "视角摇杆",
				PAFEKMMIBHE = "mStick_CameraMove",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Run,
				MOLMKCBPIAH = "奔跑按钮",
				PAFEKMMIBHE = "mBtn_Run",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Roll,
				MOLMKCBPIAH = "翻滚按钮",
				PAFEKMMIBHE = "mBtn_Roll",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Aim,
				MOLMKCBPIAH = "瞄准按钮",
				PAFEKMMIBHE = "",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = false
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.FireMain,
				MOLMKCBPIAH = "主开火按钮",
				PAFEKMMIBHE = "mBtn_RightShoot",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.FireSecondary,
				MOLMKCBPIAH = "副开火按钮",
				PAFEKMMIBHE = "mBtn_LeftShoot",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Reload,
				MOLMKCBPIAH = "换弹按钮",
				PAFEKMMIBHE = "mBtn_Reload",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.QuickBar,
				MOLMKCBPIAH = "道具快捷栏",
				PAFEKMMIBHE = "mBtn_UseItem",
				GLEBLAEFKKH = "mChild_Item",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Skill,
				MOLMKCBPIAH = "人形技能按钮",
				PAFEKMMIBHE = "mBind_Skill",
				GLEBLAEFKKH = "mBind_Skill",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Package,
				MOLMKCBPIAH = "背包按钮",
				PAFEKMMIBHE = "mBind_Package",
				GLEBLAEFKKH = "mBind_Package",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Interact,
				MOLMKCBPIAH = "条件交互框",
				PAFEKMMIBHE = "mBind_Interactive",
				GLEBLAEFKKH = "mBind_Interactive",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.RadialMenu,
				MOLMKCBPIAH = "道具轮盘",
				PAFEKMMIBHE = "mChild_RadialMenu",
				GLEBLAEFKKH = "mChild_RadialMenu",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.FireCancel,
				MOLMKCBPIAH = "取消投掷按钮",
				PAFEKMMIBHE = "mBtn_ShootCanel",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = false
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.SkillCancel,
				MOLMKCBPIAH = "取消技能按钮",
				PAFEKMMIBHE = "mBtn_SkillCancel",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = false
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.AimDirection,
				MOLMKCBPIAH = "瞄准方向按钮",
				PAFEKMMIBHE = "mBtn_AimDirection",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = false
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.CameraDistance,
				MOLMKCBPIAH = "视距切换按钮",
				PAFEKMMIBHE = "",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Pause,
				MOLMKCBPIAH = "暂停按钮",
				PAFEKMMIBHE = "mBtn_Pause",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Weapon,
				MOLMKCBPIAH = "武器栏",
				PAFEKMMIBHE = "mChild_Gun",
				GLEBLAEFKKH = "mBind_Gun",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Crosshair,
				MOLMKCBPIAH = "准星",
				PAFEKMMIBHE = "mChild_Aim",
				GLEBLAEFKKH = "mChild_Aim",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.CharInfo,
				MOLMKCBPIAH = "角色血盾信息",
				PAFEKMMIBHE = "mBind_CharInfo",
				GLEBLAEFKKH = "mBind_CharInfo",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Endurance,
				MOLMKCBPIAH = "体力条",
				PAFEKMMIBHE = "mChild_Endurance",
				GLEBLAEFKKH = "mChild_Endurance",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Buff,
				MOLMKCBPIAH = "增益条",
				PAFEKMMIBHE = "mChild_Buff",
				GLEBLAEFKKH = "mChild_Buff",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.HealthWarn,
				MOLMKCBPIAH = "低血量警告",
				PAFEKMMIBHE = "mChild_HealthWarn",
				GLEBLAEFKKH = "mChild_HealthWarn",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.WorldHud,
				MOLMKCBPIAH = "世界HUD根",
				PAFEKMMIBHE = "mChild_HUDRoot",
				GLEBLAEFKKH = "mChild_HUDRoot",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.HeadHpBar,
				MOLMKCBPIAH = "头顶血条根",
				PAFEKMMIBHE = "mChild_HpRoot",
				GLEBLAEFKKH = "mChild_HpRoot",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.InteractDot,
				MOLMKCBPIAH = "交互点位",
				PAFEKMMIBHE = "mTran_InteractiveItemRoot",
				GLEBLAEFKKH = "mTran_InteractiveItemRoot",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Map,
				MOLMKCBPIAH = "地图按钮",
				PAFEKMMIBHE = "mScrollListChild_BtnMap",
				GLEBLAEFKKH = "mScrollListChild_BtnMap",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.ExploreLv,
				MOLMKCBPIAH = "探索等级",
				PAFEKMMIBHE = "mChild_ExploreLv",
				GLEBLAEFKKH = "mChild_ExploreLv",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Voiceprint,
				MOLMKCBPIAH = "声纹",
				PAFEKMMIBHE = "mChild_Voiceprint",
				GLEBLAEFKKH = "mChild_Voiceprint",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.ExtractionPoint,
				MOLMKCBPIAH = "撤离点",
				PAFEKMMIBHE = "mChild_ExtractionPoint",
				GLEBLAEFKKH = "mChild_ExtractionPoint",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Clock,
				MOLMKCBPIAH = "时间",
				PAFEKMMIBHE = "mChild_Time",
				GLEBLAEFKKH = "mChild_Time",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.Weather,
				MOLMKCBPIAH = "天气",
				PAFEKMMIBHE = "mChild_Weather",
				GLEBLAEFKKH = "mChild_Weather",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.LeftTime,
				MOLMKCBPIAH = "剩余时间",
				PAFEKMMIBHE = "mBind_LeftTime",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = false
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.PcKeyTips,
				MOLMKCBPIAH = "按键提示条",
				PAFEKMMIBHE = "",
				GLEBLAEFKKH = "mBind_Keys",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.AmmoTypeTip,
				MOLMKCBPIAH = "子弹类型提示",
				PAFEKMMIBHE = "",
				GLEBLAEFKKH = "mTrans_Reload",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.QuestTrack,
				MOLMKCBPIAH = "任务追踪",
				PAFEKMMIBHE = "mChild_Quest",
				GLEBLAEFKKH = "mChild_Quest",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.QuestProgress,
				MOLMKCBPIAH = "任务进度",
				PAFEKMMIBHE = "mChild_QuestProgress",
				GLEBLAEFKKH = "mChild_QuestProgress",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.QuestStartTip,
				MOLMKCBPIAH = "任务开始提示",
				PAFEKMMIBHE = "mChild_QuestStart",
				GLEBLAEFKKH = "mChild_QuestStart",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.FamousWeaponQuestTip,
				MOLMKCBPIAH = "名枪任务完成提示",
				PAFEKMMIBHE = "mChild_FamousWeaponQuest",
				GLEBLAEFKKH = "mChild_FamousWeaponQuest",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.NoTrackQuestTip,
				MOLMKCBPIAH = "未追踪任务弹窗",
				PAFEKMMIBHE = "mChild_NoTrackQuestPopTip",
				GLEBLAEFKKH = "mChild_NoTrackQuestPopTip",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.EventTip,
				MOLMKCBPIAH = "事件提示",
				PAFEKMMIBHE = "mChild_Event",
				GLEBLAEFKKH = "mChild_Event",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.RewardTip,
				MOLMKCBPIAH = "获得奖励提示",
				PAFEKMMIBHE = "mChild_WeaponReceive",
				GLEBLAEFKKH = "mChild_WeaponReceive",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.PuzzleTimeStart,
				MOLMKCBPIAH = "解谜计时开始",
				PAFEKMMIBHE = "mChild_PuzzleTimeStart",
				GLEBLAEFKKH = "mChild_PuzzleTimeStart",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.PuzzleTime,
				MOLMKCBPIAH = "解谜计时",
				PAFEKMMIBHE = "mChild_PuzzleTime",
				GLEBLAEFKKH = "mChild_PuzzleTime",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.PuzzleTimeTip,
				MOLMKCBPIAH = "解谜计时提示",
				PAFEKMMIBHE = "mChild_PuzzleTimeTip",
				GLEBLAEFKKH = "mChild_PuzzleTimeTip",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.PuzzleTimeEnd,
				MOLMKCBPIAH = "解谜计时结束",
				PAFEKMMIBHE = "mChild_PuzzleTimeEnd",
				GLEBLAEFKKH = "mChild_PuzzleTimeEnd",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.UseLoading,
				MOLMKCBPIAH = "使用进度条",
				PAFEKMMIBHE = "mChild_UseLoading",
				GLEBLAEFKKH = "mChild_UseLoading",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.KillEffect,
				MOLMKCBPIAH = "击杀特效",
				PAFEKMMIBHE = "mChild_KillRoot",
				GLEBLAEFKKH = "mChild_KillRoot",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.BossHud,
				MOLMKCBPIAH = "首领血条",
				PAFEKMMIBHE = "mChild_BossHUD",
				GLEBLAEFKKH = "mChild_BossHUD",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.RecoverText,
				MOLMKCBPIAH = "属性恢复跳字",
				PAFEKMMIBHE = "mChild_PlayerAdd",
				GLEBLAEFKKH = "mChild_PlayerAdd",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.MapTrack,
				MOLMKCBPIAH = "地图标记追踪",
				PAFEKMMIBHE = "mScrollListChild_TrackRoot",
				GLEBLAEFKKH = "mScrollListChild_TrackRoot",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.WeatherChange,
				MOLMKCBPIAH = "天气变化提示",
				PAFEKMMIBHE = "mChild_WeatherChange",
				GLEBLAEFKKH = "mChild_WeatherChange",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.ExtractionForbidden,
				MOLMKCBPIAH = "撤离禁止提示",
				PAFEKMMIBHE = "mChild_ExtractionPointForbiddenRoot",
				GLEBLAEFKKH = "mChild_ExtractionPointForbiddenRoot",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.HealthNumBtn,
				MOLMKCBPIAH = "饱食水分按钮",
				PAFEKMMIBHE = "path:Root/Trans_Main/GrpStateInfo/GrpHealthNum",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.StateHp,
				MOLMKCBPIAH = "状态区血量条",
				PAFEKMMIBHE = "path:Root/Trans_Main/GrpStateInfo/GrpStateCenter/GrpHP",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.StateCondition,
				MOLMKCBPIAH = "状态区部位状态",
				PAFEKMMIBHE = "path:Root/Trans_Main/GrpStateInfo/GrpStateCenter/GrpCondition",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.StateLine,
				MOLMKCBPIAH = "状态区分隔线",
				PAFEKMMIBHE = "path:Root/Trans_Main/GrpStateInfo/GrpStateCenter/GrpLine",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.MainDeco,
				MOLMKCBPIAH = "主界面装饰",
				PAFEKMMIBHE = "",
				GLEBLAEFKKH = "path:Root/Trans_Main/GrpDeco",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true,
				LDIHGFOELCM = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.StateArmor,
				MOLMKCBPIAH = "状态区护甲条",
				PAFEKMMIBHE = "path:Root/Trans_Main/GrpStateInfo/GrpStateCenter/GrpArmorRoot",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = false,
				HPPCNIPEIPA = true
			},
			new BPEKIJBDEFE
			{
				BJHIGAPDGBP = LECJFHMHIPM.QuickBarSecondary,
				MOLMKCBPIAH = "第二道具快捷按钮",
				PAFEKMMIBHE = "mBtn_UseItem2",
				GLEBLAEFKKH = "",
				PFKIIOHFNNC = true,
				HPPCNIPEIPA = true
			}
		};
		NAFMLNDGLNP = new NGOPGLCMNNN[9]
		{
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud00,
				MOLMKCBPIAH = "仅摇杆可操作",
				PCPFALMGEFF = new LECJFHMHIPM[2]
				{
					LECJFHMHIPM.MoveStick,
					LECJFHMHIPM.CameraStick
				}
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud01,
				MOLMKCBPIAH = "解锁奔跑",
				PCPFALMGEFF = new LECJFHMHIPM[1] { LECJFHMHIPM.Run }
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud02,
				MOLMKCBPIAH = "解锁条件交互框",
				PCPFALMGEFF = new LECJFHMHIPM[1] { LECJFHMHIPM.Interact }
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud03,
				MOLMKCBPIAH = "解锁背包",
				PCPFALMGEFF = new LECJFHMHIPM[1] { LECJFHMHIPM.Package }
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud06,
				MOLMKCBPIAH = "解锁换弹",
				PCPFALMGEFF = new LECJFHMHIPM[1] { LECJFHMHIPM.Reload }
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud07,
				MOLMKCBPIAH = "解锁翻滚",
				PCPFALMGEFF = new LECJFHMHIPM[1] { LECJFHMHIPM.Roll }
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud08,
				MOLMKCBPIAH = "解锁瞄准与双开火",
				PCPFALMGEFF = new LECJFHMHIPM[3]
				{
					LECJFHMHIPM.Aim,
					LECJFHMHIPM.FireMain,
					LECJFHMHIPM.FireSecondary
				}
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud10,
				MOLMKCBPIAH = "解锁快捷栏",
				PCPFALMGEFF = new LECJFHMHIPM[2]
				{
					LECJFHMHIPM.QuickBar,
					LECJFHMHIPM.QuickBarSecondary
				}
			},
			new NGOPGLCMNNN
			{
				MKFKIGOPDGB = DNBJPELLDBG.Hud11,
				MOLMKCBPIAH = "解锁人形技能",
				PCPFALMGEFF = new LECJFHMHIPM[1] { LECJFHMHIPM.Skill }
			}
		};
		LHNLMDGKFEL = 61;
		IPNHALNLBLO = HGJABEBJALI(MEODACFNHFG: false);
		ECJAKAEBFPC = HGJABEBJALI(MEODACFNHFG: true);
		AFJHINAAHBC = new BPEKIJBDEFE[61];
		DEEKJKABOHB = new bool[OPDPAFGABKC() + 1][];
		CJCMHKBDPDP();
		CNINIJOBAGO();
		MNGEINADDCJ();
		PEOCAMJNFHC();
		CLFNMOJDFID();
	}

	public static bool KJEGPFMAEKH(DNBJPELLDBG FGFDEEDIBAO, LECJFHMHIPM FEEFMPNHIOM)
	{
		if (FEEFMPNHIOM < LECJFHMHIPM.MoveStick || (int)FEEFMPNHIOM >= LHNLMDGKFEL)
		{
			return false;
		}
		if (FGFDEEDIBAO <= DNBJPELLDBG.None || (int)FGFDEEDIBAO >= DEEKJKABOHB.Length || DEEKJKABOHB[(int)FGFDEEDIBAO] == null)
		{
			return HPPCNIPEIPA(FEEFMPNHIOM);
		}
		return DEEKJKABOHB[(int)FGFDEEDIBAO][(int)FEEFMPNHIOM];
	}

	private static void CLFNMOJDFID()
	{
		for (int i = 0; i < PLLDDCKALDD.Length; i++)
		{
			BPEKIJBDEFE bPEKIJBDEFE = PLLDDCKALDD[i];
			if (DKGPLDDLPLE(bPEKIJBDEFE.PAFEKMMIBHE, out var LJOKKHADJFE) && string.IsNullOrEmpty(LJOKKHADJFE))
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog empty node path id={1} end=mobile", "[DarKovGuide]", bPEKIJBDEFE.BJHIGAPDGBP) + "(路径写法前缀后不能为空,运行期按取不到处理)");
			}
			if (DKGPLDDLPLE(bPEKIJBDEFE.GLEBLAEFKKH, out var LJOKKHADJFE2) && string.IsNullOrEmpty(LJOKKHADJFE2))
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog empty node path id={1} end=pc", "[DarKovGuide]", bPEKIJBDEFE.BJHIGAPDGBP) + "(路径写法前缀后不能为空,运行期按取不到处理)");
			}
		}
	}

	private static LECJFHMHIPM[] HGJABEBJALI(bool MEODACFNHFG)
	{
		bool[] array = new bool[LHNLMDGKFEL];
		for (int i = 0; i < PLLDDCKALDD.Length; i++)
		{
			int bJHIGAPDGBP = (int)PLLDDCKALDD[i].BJHIGAPDGBP;
			if (bJHIGAPDGBP >= 0 && bJHIGAPDGBP < LHNLMDGKFEL && PLLDDCKALDD[i].LDIHGFOELCM)
			{
				array[bJHIGAPDGBP] = true;
			}
		}
		List<LECJFHMHIPM> list = new List<LECJFHMHIPM>(LHNLMDGKFEL);
		for (int j = 0; j < LHNLMDGKFEL; j++)
		{
			if (MEODACFNHFG || !array[j])
			{
				list.Add((LECJFHMHIPM)j);
			}
		}
		return list.ToArray();
	}

	public static BPEKIJBDEFE GMBACJEEACH(LECJFHMHIPM FEEFMPNHIOM)
	{
		if (FEEFMPNHIOM < LECJFHMHIPM.MoveStick || (int)FEEFMPNHIOM >= LHNLMDGKFEL)
		{
			return null;
		}
		return AFJHINAAHBC[(int)FEEFMPNHIOM];
	}

	private static void PEOCAMJNFHC()
	{
		for (int i = 0; i < PLLDDCKALDD.Length; i++)
		{
			BPEKIJBDEFE bPEKIJBDEFE = PLLDDCKALDD[i];
			if (bPEKIJBDEFE.LDIHGFOELCM && bPEKIJBDEFE.PFKIIOHFNNC)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} hud catalog cover-only element in stage id={1}", "[DarKovGuide]", bPEKIJBDEFE.BJHIGAPDGBP) + "(只归资源遮画面的元素不能受解锁档管辖,InStageSequence 须为 false)");
			}
		}
	}

	public static string GIJKEOCDPIN(DNBJPELLDBG FGFDEEDIBAO)
	{
		if (FGFDEEDIBAO == DNBJPELLDBG.None)
		{
			return "不接管";
		}
		for (int i = 0; i < NAFMLNDGLNP.Length; i++)
		{
			if (NAFMLNDGLNP[i].MKFKIGOPDGB == FGFDEEDIBAO)
			{
				return NAFMLNDGLNP[i].MOLMKCBPIAH;
			}
		}
		return FGFDEEDIBAO.ToString();
	}

	public static bool HPPCNIPEIPA(LECJFHMHIPM FEEFMPNHIOM)
	{
		return GMBACJEEACH(FEEFMPNHIOM)?.HPPCNIPEIPA ?? true;
	}
}
