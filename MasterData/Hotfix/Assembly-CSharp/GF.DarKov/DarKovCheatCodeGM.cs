using System.Text;
using UnityEngine;

namespace GF.DarKov;

public class DarKovCheatCodeGM : DarKovMonoDebugBase
{
	private static readonly KeyCode[] EJINJNLEOFD = new KeyCode[10]
	{
		KeyCode.UpArrow,
		KeyCode.UpArrow,
		KeyCode.DownArrow,
		KeyCode.DownArrow,
		KeyCode.LeftArrow,
		KeyCode.RightArrow,
		KeyCode.LeftArrow,
		KeyCode.RightArrow,
		KeyCode.B,
		KeyCode.A
	};

	private static readonly (uint id, uint count)[] BJHLDNMOEIG = new (uint, uint)[6]
	{
		(3010105u, 10u),
		(3010205u, 10u),
		(3071025u, 100u),
		(3072025u, 100u),
		(3073025u, 100u),
		(3074025u, 100u)
	};

	private const uint BAGOIIEPFFC = 3053006u;

	private int EFININNHPHK;

	private string PLFNPPPDOOE => "连续按 ↑↑↓↓←→←→BA 触发秘籍(按错任意键从头重输)。本面板只负责秘籍，点击地图传送状态与『玩家快捷测试』及包体 GM 面板同步。";

	private string OGFHCPGLBIP
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < BJHLDNMOEIG.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(BJHLDNMOEIG[i].id).Append('×').Append(BJHLDNMOEIG[i].count);
			}
			return stringBuilder.ToString();
		}
	}

	public DarKovCheatCodeGM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarg 192 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void HDCAFGGJCJK()
	{
	}

	public static bool JNNLJMGHDEP()
	{
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持组合秘籍 GM");
		return false;
	}

	public void PKEHFFGICAC()
	{
	}

	public static bool NHOJOLKMKBL()
	{
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持大背包 GM");
		return false;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override string NFOHNMBCPAM()
	{
		return "秘籍指令集";
	}
}
