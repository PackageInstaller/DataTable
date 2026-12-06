using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class IAFIIOHONGP
{
	private const string FAKOFOLONOK = "DarKovLog.On";

	private static readonly string[] BBOPEHDJFPP = new string[33]
	{
		"AI / 行为树", "技能", "战斗结算（血量 / 弹药 / 受击）", "移动 / 转向", "实体 / AOI", "交互物", "NPC 对话", "新手引导", "关卡流程 / 出生", "剧情 / 过场 / AVG",
		"场景加载 / 预载", "流式加载", "寻路 / 导航网格", "网络连接 / 对时", "匹配 / 入局 / 退局", "玩家数据", "UI", "POI / 掉落", "迷雾 / 视野", "体积触发",
		"资源 / 对象池", "探针：怪物转身/移动 Console [TurnMoveProbe]", "探针：瞄准混合 [AimBlendProbe]", "探针：帧卡顿 [FrameHitch]/[FrameSample]", "动画兜底派发 OnEnd [AnimancerComp]", "探针：T-pose [TPoseProbe]/[AnimancerStripDiag]", "排查：刷怪 [DarkovMonsterSpawnTrace]", "排查：关卡配置 [DarkovLevelConfigTrace]", "探针：演出 [CutsceneProbe]", "探针：交互 [InteractProbe]",
		"排查：子弹加载 [DkBulletTrace]", "探针：施法位置 [SkillPosProbe]", "探针：射击转向 / 磁吸 [AimTurnProbe]"
	};

	public const PHKAHFNPBKO BNPBALJBGKG = PHKAHFNPBKO.TurnMoveProbe;

	private static readonly bool[] DHOCIKJOJLJ = new bool[33];

	private static bool BJANOHGBNGC;

	private static readonly HashSet<string> ALNGANGHJCE = new HashSet<string>();

	public static void EKJECPDGCDC(bool BMOHPPJLGFH, bool GACOLJOMANG)
	{
		if (!BJANOHGBNGC)
		{
			HCNACLAIJAB();
		}
		int num = (GACOLJOMANG ? DHOCIKJOJLJ.Length : 21);
		for (int i = 0; i < num; i++)
		{
			DHOCIKJOJLJ[i] = BMOHPPJLGFH;
		}
		EMIPHNEDBMN();
	}

	private static void EMIPHNEDBMN()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < DHOCIKJOJLJ.Length; i++)
		{
			if (DHOCIKJOJLJ[i])
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				PHKAHFNPBKO pHKAHFNPBKO = (PHKAHFNPBKO)i;
				stringBuilder.Append(pHKAHFNPBKO.ToString());
			}
		}
		PlayerPrefs.SetString("DarKovLog.On", stringBuilder.ToString());
		PlayerPrefs.Save();
	}

	public static void FEFCMDCNIAL(PHKAHFNPBKO KCFKFHHDBCD, bool BMOHPPJLGFH)
	{
		if (!BJANOHGBNGC)
		{
			HCNACLAIJAB();
		}
		DHOCIKJOJLJ[(int)KCFKFHHDBCD] = BMOHPPJLGFH;
		EMIPHNEDBMN();
	}

	public static bool MKAAGLIIIPI(string JJHIEGJDPCP)
	{
		lock (ALNGANGHJCE)
		{
			return ALNGANGHJCE.Add(JJHIEGJDPCP);
		}
	}

	private static void HCNACLAIJAB()
	{
		string text;
		try
		{
			text = PlayerPrefs.GetString("DarKovLog.On", string.Empty);
		}
		catch (UnityException)
		{
			return;
		}
		BJANOHGBNGC = true;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (Enum.TryParse<PHKAHFNPBKO>(array[i], out var result) && result >= PHKAHFNPBKO.AI && result < PHKAHFNPBKO.Count)
			{
				DHOCIKJOJLJ[(int)result] = true;
			}
		}
	}

	public static string IKJMFLBIDPO(PHKAHFNPBKO KCFKFHHDBCD)
	{
		return BBOPEHDJFPP[(int)KCFKFHHDBCD];
	}

	public static int EJNOIODOMGB()
	{
		int num = 0;
		for (int i = 0; i < 33; i++)
		{
			if (FMHDOCKNKHF((PHKAHFNPBKO)i))
			{
				num++;
			}
		}
		return num;
	}

	public static bool FMHDOCKNKHF(PHKAHFNPBKO KCFKFHHDBCD)
	{
		if (!BJANOHGBNGC)
		{
			HCNACLAIJAB();
		}
		return DHOCIKJOJLJ[(int)KCFKFHHDBCD];
	}
}
