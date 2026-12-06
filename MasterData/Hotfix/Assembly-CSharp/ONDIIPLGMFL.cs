using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov;
using GF.DarKov.LevelFlow;
using LogEngine;
using UnityEngine;

public static class ONDIIPLGMFL
{
	[CompilerGenerated]
	private sealed class BGJBLPOEPAI
	{
		public int stopIndex;

		public BGJBLPOEPAI()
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

		internal bool ECMCDLAOHGD(string[] args, out string message)
		{
			return DECDPKCFFBM(PNMOHFNFIJN: false, stopIndex, HDFEBGEDADH: true, out message);
		}
	}

	[CompilerGenerated]
	private sealed class FALNFEDLIEK
	{
		public bool done;

		public Action<DBIADKJGBHE> onFinished;

		public Action<object> _003C_003E9__2;

		internal void DPLEPOMCFCH(object _)
		{
			if (!done)
			{
				done = true;
				Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScDarkovFinished, onFinished);
			}
		}

		internal void OLDPCOCBPEC(object _)
		{
			Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScDarkovFinished, onFinished);
			bool flag = Singleton<OLOPEGPBALI>.Instance.EKJLCHBMCCL();
			LoggerHelper.Info($"[DarKovGm] WinThenCut: cut DarKov connection {1f}s after SC_DarkovFinished, cut={flag}");
		}

		internal void IPDLGNCOHFM(DBIADKJGBHE finished)
		{
			if (!done)
			{
				done = true;
				Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(1f, (object _) =>
				{
					Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScDarkovFinished, onFinished);
					bool flag = Singleton<OLOPEGPBALI>.Instance.EKJLCHBMCCL();
					LoggerHelper.Info($"[DarKovGm] WinThenCut: cut DarKov connection {1f}s after SC_DarkovFinished, cut={flag}");
				});
			}
		}

		public FALNFEDLIEK()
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
	private sealed class MKKBFIEDOPH
	{
		public bool resolved;

		public bool taken;

		internal void IPPOMFOMINC(bool result)
		{
			resolved = true;
			taken = result;
			FLBNDDJOOFH(result);
		}

		public MKKBFIEDOPH()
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

	private const string BBNPECAMAKH = "keep";

	private const int AFOOMBEGLOF = -1;

	private const string JJILIIPPJDF = "参数无效：留空=从头，keep=接着已有进度，数字=站号(0 起)或图号";

	private const int EHJNBDACDAO = 3;

	private const string CGFOCMCJKBJ = "1#Win";

	private const float BMMNOPGGLNM = 1f;

	private const float BIIPJPNJCKH = 30f;

	private static bool EDJAJAHCMNB(ref int KHBKALDNBCJ, out DarKovLevelFlowData CMNDEBBHFHG, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		CMNDEBBHFHG = DarKovLevelFlowConfig.OKJEDEBECBL(1u);
		if (CMNDEBBHFHG == null || CMNDEBBHFHG.stops.Count == 0)
		{
			DKMPBDOFJNA = "序章流程配置加载不到，无法按站号跳转";
			return false;
		}
		if (KHBKALDNBCJ < CMNDEBBHFHG.stops.Count)
		{
			return true;
		}
		for (int i = 0; i < CMNDEBBHFHG.stops.Count; i++)
		{
			if (CMNDEBBHFHG.stops.get_Item(i) != null && CMNDEBBHFHG.stops.get_Item(i).mapId == (uint)KHBKALDNBCJ)
			{
				KHBKALDNBCJ = i;
				return true;
			}
		}
		DKMPBDOFJNA = $"站号或图号对不上，本条流程只有 {CMNDEBBHFHG.stops.Count} 站（0 到 {CMNDEBBHFHG.stops.Count - 1}）";
		return false;
	}

	private static bool DECILLMGBGB(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		return DarKovCheatCodeGM.JNNLJMGHDEP();
	}

	private static bool NHPOBFKFHNO(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		string text = ((FJOHFBDLKDH.Length != 0) ? FJOHFBDLKDH[0].Trim() : string.Empty);
		if (text.Length == 0)
		{
			PCHOFADHCDA.FJHFHIEHNLC(0, 0f);
			DKMPBDOFJNA = "已恢复预设：" + DKCHJJJPNKN() + "，下次进图生效";
			return true;
		}
		string[] array = text.Split(new char[3] { ' ', ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length > 2 || !int.TryParse(array[0], out var result) || result <= 0)
		{
			DKMPBDOFJNA = "参数无效：填\"首屏在途数 首屏每帧预算ms\"，如 96 12；只填一个数只改在途数；留空恢复预设";
			return false;
		}
		float result2 = 0f;
		if (array.Length == 2 && (!float.TryParse(array[1], out result2) || result2 <= 0f))
		{
			DKMPBDOFJNA = "首屏每帧预算ms 必须是正数，如 96 12";
			return false;
		}
		PCHOFADHCDA.FJHFHIEHNLC(result, result2);
		DKMPBDOFJNA = "已设置：" + DKCHJJJPNKN() + "，下次进图生效";
		return true;
	}

	private static string JCOGCAKLIKJ()
	{
		if (!DarKovMonsterGM.darKovCantFindCharacter)
		{
			return "角色不被发现：已关闭";
		}
		return "角色不被发现：已开启";
	}

	private static bool FBHBNEENNGM(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		bool DOPNDNCHIAB;
		return DarKovMonsterGM.EHAHEFFBGBE(out DOPNDNCHIAB);
	}

	private static void BHHDCLGBCLN()
	{
		for (int i = 0; i < 3; i++)
		{
			BGJBLPOEPAI CS_0024_003C_003E8__locals2 = new BGJBLPOEPAI();
			CS_0024_003C_003E8__locals2.stopIndex = i;
			int num = i + 1;
			FDOLLMJIFDA.HBADCEFODGB("TestPrologueStop" + num, $"单测序章第{num}关（不连播）", null, null, AOECBEJPEBJ.OutOfRound, GAAHINBNDNK: true, delegate(string[] args, out string message)
			{
				return DECDPKCFFBM(PNMOHFNFIJN: false, CS_0024_003C_003E8__locals2.stopIndex, HDFEBGEDADH: true, out message);
			});
		}
	}

	private static bool OCKMLABDAHM(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		if (!DOEENJBHOOD(FJOHFBDLKDH, out var PNMOHFNFIJN, out var KHBKALDNBCJ, out DKMPBDOFJNA))
		{
			return false;
		}
		return DECDPKCFFBM(PNMOHFNFIJN, KHBKALDNBCJ, HDFEBGEDADH: false, out DKMPBDOFJNA);
	}

	private static bool GBFHFOPOIBJ(DMMAJBBAIKE OINGEAGOEFI, int KHBKALDNBCJ, bool HDFEBGEDADH, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		DarKovLevelFlowData CMNDEBBHFHG = null;
		if (((KHBKALDNBCJ > 0) | HDFEBGEDADH) && !EDJAJAHCMNB(ref KHBKALDNBCJ, out CMNDEBBHFHG, out DKMPBDOFJNA))
		{
			return false;
		}
		OINGEAGOEFI.NAEJIDJEDKH.NGMBOOFIABE();
		OINGEAGOEFI.NAEJIDJEDKH.KGMHJINBNED();
		int num = 0;
		while (CMNDEBBHFHG != null && num < CMNDEBBHFHG.stops.Count)
		{
			if (num < KHBKALDNBCJ || (HDFEBGEDADH && num > KHBKALDNBCJ))
			{
				OINGEAGOEFI.NAEJIDJEDKH.KPGHJBAGKMD(CMNDEBBHFHG.stops.get_Item(num));
			}
			num++;
		}
		return true;
	}

	private static void FLBNDDJOOFH(bool OBJLGACHDGJ)
	{
		PDOCNHDPILG.DLPJCGHFIBL(OBJLGACHDGJ ? "序章已接管，正在进关" : "序章未接管，请查看日志（[NewbieFlow] 开头）");
	}

	private static bool BECAGMCGIAH(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		bool DOPNDNCHIAB;
		return DebugDarKovFowTuning.FPBKCFMCCBH(out DOPNDNCHIAB);
	}

	private static string ONJPBOBGOJG()
	{
		if (!DarKovPlayerGM.HGFFOBFDMFG)
		{
			return "角色无敌：已关闭";
		}
		return "角色无敌：已开启";
	}

	public static void CCMIHKDCKPG()
	{
		FDOLLMJIFDA.HBADCEFODGB("EnterPrologue", "跳转新手序章（留空=从头，可填 keep 或站号）", null, "darkov#EnterPrologue@$INPUT", AOECBEJPEBJ.OutOfRound, GAAHINBNDNK: true, OCKMLABDAHM);
		BHHDCLGBCLN();
		BONHHKFMDFN();
	}

	private static string DBEGEPPGFDJ()
	{
		if (!DebugDarKovFowTuning.MHLPBNFGPCL)
		{
			return "视野迷雾：已开启";
		}
		return "视野迷雾：已关闭";
	}

	private static bool NJPJOLNACCG(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		bool DOPNDNCHIAB;
		return DarKovMonsterGM.DHBKFJPOHIB(out DOPNDNCHIAB);
	}

	private static bool IFFFKDGOCMO(DMMAJBBAIKE OINGEAGOEFI, bool PNMOHFNFIJN, int KHBKALDNBCJ, bool HDFEBGEDADH, out string DKMPBDOFJNA)
	{
		MKKBFIEDOPH CS_0024_003C_003E8__locals6 = new MKKBFIEDOPH();
		CS_0024_003C_003E8__locals6.resolved = false;
		CS_0024_003C_003E8__locals6.taken = false;
		OINGEAGOEFI.HKNMEKOCOOE((bool result) =>
		{
			CS_0024_003C_003E8__locals6.resolved = true;
			CS_0024_003C_003E8__locals6.taken = result;
			FLBNDDJOOFH(result);
		});
		if (CS_0024_003C_003E8__locals6.resolved)
		{
			DKMPBDOFJNA = null;
			return CS_0024_003C_003E8__locals6.taken;
		}
		string text;
		if (PNMOHFNFIJN)
		{
			text = "已发起跳转序章（接着已有进度）";
		}
		else if (HDFEBGEDADH)
		{
			text = $"已发起单测序章第 {KHBKALDNBCJ + 1} 关（通关后不连播）";
		}
		else
		{
			text = ((KHBKALDNBCJ > 0) ? $"已发起跳转序章（从第 {KHBKALDNBCJ + 1} 站开始）" : "已发起跳转序章（从第一站开始）");
		}
		DKMPBDOFJNA = text;
		return true;
	}

	private static bool PCMNHEPEIEB(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		bool flag = !DarKovPlayerGM.CNLEKJJCLID;
		DarKovPlayerGM.MGBGFKJKDBK(flag);
		DKMPBDOFJNA = (flag ? "已开启点击地图瞬移" : "已关闭点击地图瞬移");
		return true;
	}

	private static string JCPFEDKJJIB()
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null || !gBOPGKBJMFI.GIGCLHIKGGH)
		{
			return "下次 loading 判胜：未挂";
		}
		return "下次 loading 判胜：已挂上";
	}

	private static bool PABIAGBFNNM(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		bool DOPNDNCHIAB;
		Vector3 OPADFCOKLIM;
		return DarKovPlayerGM.FJAJEFPCHNI(out DOPNDNCHIAB, out OPADFCOKLIM);
	}

	private static bool EFEDFHBCBLP(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		if (!uint.TryParse((FJOHFBDLKDH.Length != 0) ? FJOHFBDLKDH[0].Trim() : string.Empty, out var result) || result == 0)
		{
			DKMPBDOFJNA = "请输入有效的es_enemy_levelproperty ID！";
			return false;
		}
		DKMPBDOFJNA = null;
		uint BELEJMIPJMO;
		Vector3 POBFAHKLMCM;
		return DarKovMonsterGM.GJIIKBPDJJJ(result, out BELEJMIPJMO, out POBFAHKLMCM);
	}

	private static bool DHCCNFOKMKP(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null)
		{
			DKMPBDOFJNA = "对局管理器未初始化";
			return false;
		}
		if (gBOPGKBJMFI.GIGCLHIKGGH)
		{
			gBOPGKBJMFI.DHCFPIPKANJ(null);
			DKMPBDOFJNA = "已取消：下次 loading 判胜";
			return true;
		}
		gBOPGKBJMFI.DHCFPIPKANJ(() =>
		{
			bool flag = LMPEDABGEMK.EFGJEDPMABF("1#Win");
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info(string.Format("[DarKovGm] scene load begin, send {0} sent={1}", "1#Win", flag));
			}
		});
		DKMPBDOFJNA = "已挂上：下次开始 loading 时发 1#Win（局内去点传送，或在大厅直接进局）";
		return true;
	}

	private static bool JDJCNJDAPKJ(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		if (!Singleton<OLOPEGPBALI>.Instance.EKJLCHBMCCL())
		{
			DKMPBDOFJNA = "暗区连接不在（未连接，或本局结束已收口）";
			return false;
		}
		DKMPBDOFJNA = "已掐断暗区连接：局内应约 2 秒后自动重连";
		return true;
	}

	private static string NBPMGLDFOOI()
	{
		if (!DarKovPlayerGM.CNLEKJJCLID)
		{
			return "点击地图瞬移：已关闭";
		}
		return "点击地图瞬移：已开启";
	}

	private static bool DECDPKCFFBM(bool PNMOHFNFIJN, int KHBKALDNBCJ, bool HDFEBGEDADH, out string DKMPBDOFJNA)
	{
		DMMAJBBAIKE dMMAJBBAIKE = DMAIBPDOCDD.GAHKHDMPEMM;
		if (dMMAJBBAIKE == null)
		{
			DKMPBDOFJNA = "序章流程控制器未初始化，请重登后再试";
			return false;
		}
		if (dMMAJBBAIKE.EIPLPJEMAID)
		{
			DKMPBDOFJNA = "进关流程正在进行中，请稍后再试";
			return false;
		}
		if (!PNMOHFNFIJN && !GBFHFOPOIBJ(dMMAJBBAIKE, KHBKALDNBCJ, HDFEBGEDADH, out DKMPBDOFJNA))
		{
			return false;
		}
		ICGIBJMKKJL.JDBICMFCDPD($"[NewbieFlow][GM] enter prologue requested keep={PNMOHFNFIJN} stopIndex={KHBKALDNBCJ} singleStop={HDFEBGEDADH}");
		return IFFFKDGOCMO(dMMAJBBAIKE, PNMOHFNFIJN, KHBKALDNBCJ, HDFEBGEDADH, out DKMPBDOFJNA);
	}

	private static bool JLNNHKEBGKD(string[] FJOHFBDLKDH, out string DKMPBDOFJNA)
	{
		FALNFEDLIEK CS_0024_003C_003E8__locals10 = new FALNFEDLIEK();
		if (!LMPEDABGEMK.EFGJEDPMABF("1#Win"))
		{
			DKMPBDOFJNA = "1#Win 发送失败";
			return false;
		}
		CS_0024_003C_003E8__locals10.done = false;
		CS_0024_003C_003E8__locals10.onFinished = null;
		CS_0024_003C_003E8__locals10.onFinished = (DBIADKJGBHE finished) =>
		{
			if (!CS_0024_003C_003E8__locals10.done)
			{
				CS_0024_003C_003E8__locals10.done = true;
				Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(1f, (object _) =>
				{
					Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScDarkovFinished, CS_0024_003C_003E8__locals10.onFinished);
					bool flag = Singleton<OLOPEGPBALI>.Instance.EKJLCHBMCCL();
					LoggerHelper.Info($"[DarKovGm] WinThenCut: cut DarKov connection {1f}s after SC_DarkovFinished, cut={flag}");
				});
			}
		};
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL(AFKDMDMGOAJ.MsgScDarkovFinished, CS_0024_003C_003E8__locals10.onFinished);
		Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(30f, (object _) =>
		{
			if (!CS_0024_003C_003E8__locals10.done)
			{
				CS_0024_003C_003E8__locals10.done = true;
				Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH(AFKDMDMGOAJ.MsgScDarkovFinished, CS_0024_003C_003E8__locals10.onFinished);
			}
		});
		DKMPBDOFJNA = "已发 1#Win：结算到达 1 秒后掐断暗区连接，看日志 [DarKovGm] WinThenCut cut=";
		return true;
	}

	private static string INAPDABHCNM()
	{
		return "首屏吞吐（在途数 每帧ms）：" + DKCHJJJPNKN();
	}

	private static string DKCHJJJPNKN()
	{
		PCHOFADHCDA pCHOFADHCDA = PCHOFADHCDA.CAPOIBMIJAF;
		return $"首屏在途 {pCHOFADHCDA.GDLEGEGCGLJ} / 首屏每帧 {pCHOFADHCDA.MLMILOLNOPF:0.#}ms";
	}

	private static string IHDHIJDEOFN()
	{
		if (!DarKovMonsterGM.KFDCEOAENPD)
		{
			return "敌人阵营无敌：已关闭";
		}
		return "敌人阵营无敌：已开启";
	}

	private static bool DOEENJBHOOD(string[] FJOHFBDLKDH, out bool PNMOHFNFIJN, out int KHBKALDNBCJ, out string DKMPBDOFJNA)
	{
		PNMOHFNFIJN = false;
		KHBKALDNBCJ = -1;
		DKMPBDOFJNA = null;
		if (FJOHFBDLKDH.Length == 0)
		{
			return true;
		}
		if (FJOHFBDLKDH.Length > 1)
		{
			DKMPBDOFJNA = "参数无效：留空=从头，keep=接着已有进度，数字=站号(0 起)或图号";
			return false;
		}
		string text = FJOHFBDLKDH[0].Trim();
		if (text.Length == 0)
		{
			return true;
		}
		if (string.Equals(text, "keep", StringComparison.OrdinalIgnoreCase))
		{
			PNMOHFNFIJN = true;
			return true;
		}
		if (int.TryParse(text, out var result) && result >= 0)
		{
			KHBKALDNBCJ = result;
			return true;
		}
		DKMPBDOFJNA = "参数无效：留空=从头，keep=接着已有进度，数字=站号(0 起)或图号";
		return false;
	}

	private static void BONHHKFMDFN()
	{
		FDOLLMJIFDA.HBADCEFODGB("ToggleFow", null, DBEGEPPGFDJ, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, BECAGMCGIAH);
		FDOLLMJIFDA.HBADCEFODGB("ToggleGodMode", null, ONJPBOBGOJG, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, PABIAGBFNNM);
		FDOLLMJIFDA.HBADCEFODGB("ToggleUndetectable", null, JCOGCAKLIKJ, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, NJPJOLNACCG);
		FDOLLMJIFDA.HBADCEFODGB("SpawnMonster", "召唤怪物（输入es_enemy_levelproperty ID）", null, "darkov#SpawnMonster@$INPUT", AOECBEJPEBJ.InRound, GAAHINBNDNK: true, EFEDFHBCBLP);
		FDOLLMJIFDA.HBADCEFODGB("ToggleEnemyInvincible", null, IHDHIJDEOFN, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, FBHBNEENNGM);
		FDOLLMJIFDA.HBADCEFODGB("Cheat", "血量+负重+道具+点击传送", null, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, DECILLMGBGB);
		FDOLLMJIFDA.HBADCEFODGB("ToggleMapTeleport", null, NBPMGLDFOOI, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, PCMNHEPEIEB);
		FDOLLMJIFDA.HBADCEFODGB("DarKovWinOnNextLoading", null, JCPFEDKJJIB, null, AOECBEJPEBJ.Anywhere, GAAHINBNDNK: true, DHCCNFOKMKP);
		FDOLLMJIFDA.HBADCEFODGB("DarKovSimulateServerCut", "模拟服务器掐断暗区连接", null, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, JDJCNJDAPKJ);
		FDOLLMJIFDA.HBADCEFODGB("DarKovWinThenCut", "判胜，结算后掐断暗区连接", null, null, AOECBEJPEBJ.InRound, GAAHINBNDNK: true, JLNNHKEBGKD);
		FDOLLMJIFDA.HBADCEFODGB("DarKovStreamThroughput", null, INAPDABHCNM, "darkov#DarKovStreamThroughput@$INPUT", AOECBEJPEBJ.Anywhere, GAAHINBNDNK: true, NHPOBFKFHNO);
	}
}
