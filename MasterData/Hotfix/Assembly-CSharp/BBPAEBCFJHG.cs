using System;
using System.Diagnostics;

public static class BBPAEBCFJHG
{
	private const string CLEPCENDDDA = "[DarKovBag]";

	public static bool FBPJDDNOMMK;

	internal static string FGGNMFBKLJD(OMBAEBPLJPG.BPLPGODEKHO JGKAHBPHPFO)
	{
		return JGKAHBPHPFO switch
		{
			OMBAEBPLJPG.BPLPGODEKHO.PlayerBasic => "玩家全量背包/武器", 
			OMBAEBPLJPG.BPLPGODEKHO.PlayerUpdate => "背包容量/物品/快捷栏快照", 
			OMBAEBPLJPG.BPLPGODEKHO.PlayerBag => "背包物品/货币", 
			OMBAEBPLJPG.BPLPGODEKHO.TotalInteractionObjects => "临时背包", 
			OMBAEBPLJPG.BPLPGODEKHO.PlayerEquip => "装备", 
			OMBAEBPLJPG.BPLPGODEKHO.Weapon => "武器", 
			OMBAEBPLJPG.BPLPGODEKHO.WeaponMods => "武器配件", 
			OMBAEBPLJPG.BPLPGODEKHO.PlayerActionBar => "快捷栏", 
			OMBAEBPLJPG.BPLPGODEKHO.Bullet => "武器弹药", 
			OMBAEBPLJPG.BPLPGODEKHO.NewGunUpdate => "新增武器栏", 
			OMBAEBPLJPG.BPLPGODEKHO.GunUpdate => "当前武器", 
			_ => "其他房间数据", 
		};
	}

	private static string FCKLPFKDKAN(string LCHEENAAGGA, string DKMPBDOFJNA, object[] FJOHFBDLKDH)
	{
		string text = EMIEOPEFHHC(LCHEENAAGGA, DKMPBDOFJNA);
		if (FJOHFBDLKDH == null || FJOHFBDLKDH.Length == 0)
		{
			return text;
		}
		try
		{
			return string.Format(text, FJOHFBDLKDH);
		}
		catch (FormatException)
		{
			return text + " [LogFormatError] args=" + PFAHLNPOOBK(FJOHFBDLKDH);
		}
	}

	public static void HCACLDKOOCC(string LCHEENAAGGA, string DKMPBDOFJNA, params object[] FJOHFBDLKDH)
	{
		ICGIBJMKKJL.HCACLDKOOCC(FCKLPFKDKAN(LCHEENAAGGA, DKMPBDOFJNA, FJOHFBDLKDH));
	}

	public static string NAGEBALHOFD(EKOFJMJNECE IEELGIJIDAL)
	{
		return $"槽位类型={IEELGIJIDAL.ENADOCEEBKN}, 槽位Index={IEELGIJIDAL.DMPHBCMIKDG}";
	}

	public static string LHOLDPDIPCB(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI)
	{
		return $"槽位类型={IMJEPJKHLDA}, 槽位Index={FBGBLGMJDKI}";
	}

	private static string HFNIGJFFHEC(string FGFDEEDIBAO)
	{
		return FGFDEEDIBAO switch
		{
			"RequestSubmit" => "提交拖拽操作", 
			"Dispatched" => "建立操作等待记录", 
			"ProtocolSent" => "发送背包操作协议", 
			"ProtocolSendFailed" => "背包操作协议发送失败", 
			"ProtocolReceived" => "接收操作结果协议", 
			"ServerAccepted" => "操作回调确认成功", 
			"SyncApplied" => "操作完成", 
			"ServerRejected" => "操作回调失败或请求取消", 
			"DispatchRejected" => "本地未能提交操作", 
			"TimedOut" => "等待操作结果或数据同步超时", 
			"DispatchReturn" => "本地提交返回", 
			"BagSyncReceived" => "接收背包数据同步协议", 
			"BagDataApplied" => "服务器数据已应用到本地背包", 
			"BagRefreshFinished" => "背包刷新通知已派发", 
			_ => FGFDEEDIBAO, 
		};
	}

	internal static string LGPHKMIMBNI(JMHJIGNADOP MEOJCIHJJNN)
	{
		if (MEOJCIHJJNN.GBNDMKJBCKO != null)
		{
			return "调整物品槽位(ExchangeItem) 槽位=" + KFJPNDBDKLP(MEOJCIHJJNN.GBNDMKJBCKO.JIGEFNHJBBE) + "↔" + KFJPNDBDKLP(MEOJCIHJJNN.GBNDMKJBCKO.KHCFIGIJBHG);
		}
		if (MEOJCIHJJNN.IIBLDDCKLAF != null)
		{
			return $"批量调整物品槽位(MultiExchangeItem) 交换组数={MEOJCIHJJNN.IIBLDDCKLAF.GGBBPCMJAKK.Count}";
		}
		if (MEOJCIHJJNN.EIDDONDBINN != null)
		{
			return $"丢弃物品(DropItem) uid={MEOJCIHJJNN.EIDDONDBINN.ALPBFMIOKNP} 数量={MEOJCIHJJNN.EIDDONDBINN.PLOJGEPEHHL}";
		}
		if (MEOJCIHJJNN.ONBFFBPCMEJ != null)
		{
			return "切换武器装填弹种(ChangeFillBullet) 武器ID/子弹ID=" + string.Join("/", MEOJCIHJJNN.ONBFFBPCMEJ.BJHIGAPDGBP);
		}
		if (MEOJCIHJJNN.DCAMEHGDALP != null)
		{
			return string.Format("{0}背包格位(SetBagLock) 格位数={1}", MEOJCIHJJNN.DCAMEHGDALP.AEKKIFDNCHB ? "锁定" : "解锁", MEOJCIHJJNN.DCAMEHGDALP.DMPHBCMIKDG.Count);
		}
		if (MEOJCIHJJNN.CNNAJNOGBDJ == null)
		{
			return null;
		}
		return "整理背包(SortBag)";
	}

	public static void JDBICMFCDPD(string LCHEENAAGGA, string DKMPBDOFJNA, params object[] FJOHFBDLKDH)
	{
		ICGIBJMKKJL.JDBICMFCDPD(FCKLPFKDKAN(LCHEENAAGGA, DKMPBDOFJNA, FJOHFBDLKDH));
	}

	private static string PFAHLNPOOBK(object[] FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH == null || FJOHFBDLKDH.Length == 0)
		{
			return "[]";
		}
		string[] array = new string[FJOHFBDLKDH.Length];
		for (int i = 0; i < FJOHFBDLKDH.Length; i++)
		{
			array[i] = FJOHFBDLKDH[i]?.ToString() ?? "null";
		}
		return "[" + string.Join(", ", array) + "]";
	}

	private static string KFJPNDBDKLP(JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA CJEEBPIAIHK)
	{
		if (CJEEBPIAIHK == null)
		{
			return "无槽位";
		}
		return string.Format("{0}[{1}]", CJEEBPIAIHK.NLCEOGLCJCH switch
		{
			IIMIJKPMDCF.PlayerBag => (object)"主背包", 
			IIMIJKPMDCF.PlayerLockBag => "保险箱", 
			IIMIJKPMDCF.InteractBag => "临时背包", 
			IIMIJKPMDCF.PlayerHotbar => "快捷栏", 
			IIMIJKPMDCF.EquipBag => "装备区", 
			IIMIJKPMDCF.ModBag => "武器/配件", 
			IIMIJKPMDCF.BulletBag => "武器弹药", 
			IIMIJKPMDCF.ExclusiveWeaponBag => "武器插件", 
			_ => CJEEBPIAIHK.NLCEOGLCJCH.ToString(), 
		}, CJEEBPIAIHK.DMPHBCMIKDG);
	}

	public static string BJLLFJDPIGN(HIHIFAFGBPG OEDJAIAEONJ)
	{
		LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OEDJAIAEONJ.KOKKEMABOMA);
		return "";
	}

	internal static string FMHNAKOMHMN(AEMMAGNNCEO DFLIAOLCMKP, int MFKPKHGPOCK)
	{
		string text = DFLIAOLCMKP switch
		{
			AEMMAGNNCEO.None => "无目标", 
			AEMMAGNNCEO.Equipment => "装备区", 
			AEMMAGNNCEO.Weapon => "武器区", 
			AEMMAGNNCEO.SafeBox => "保险箱", 
			AEMMAGNNCEO.QuickBar => "快捷栏", 
			AEMMAGNNCEO.MainBag => "主背包", 
			AEMMAGNNCEO.TempBag => "临时背包", 
			AEMMAGNNCEO.Discard => "丢弃区", 
			AEMMAGNNCEO.WeaponPlugin => "武器插件槽", 
			_ => DFLIAOLCMKP.ToString(), 
		};
		if (MFKPKHGPOCK < 0)
		{
			return text;
		}
		return $"{text}[{MFKPKHGPOCK}]";
	}

	public static void GNFCOGGNDKE(string LCHEENAAGGA, string DKMPBDOFJNA, params object[] FJOHFBDLKDH)
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	public static void CDJBPCBDBGM(string FGFDEEDIBAO, string GLGNFCLLIKL = "")
	{
		if (FBPJDDNOMMK)
		{
			_ = (double)Stopwatch.GetTimestamp() * 1000.0 / (double)Stopwatch.Frequency;
		}
	}

	public static string NMMJAIGFGEO(EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD != null)
		{
			return LHOLDPDIPCB(AIEBAHMNNCD.FOGGPDJOKBP, AIEBAHMNNCD.ALDJLCIHILA) + ", " + BJLLFJDPIGN(AIEBAHMNNCD.HLBEMDFFEFE);
		}
		return "dragData=null";
	}

	private static string EMIEOPEFHHC(string LCHEENAAGGA, string DKMPBDOFJNA)
	{
		if (!string.IsNullOrEmpty(LCHEENAAGGA))
		{
			return "[DarKovBag][" + LCHEENAAGGA + "] " + DKMPBDOFJNA;
		}
		return "[DarKovBag] " + DKMPBDOFJNA;
	}
}
