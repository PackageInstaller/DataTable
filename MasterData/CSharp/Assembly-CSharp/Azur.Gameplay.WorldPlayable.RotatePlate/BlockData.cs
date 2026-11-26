using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable.RotatePlate;

internal class BlockData : IClass
{
	public int lastPos;

	public int curPos;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public ERotatePlateCircle circle { get; private set; }

	public int originPos { get; private set; }

	public HashSet<ERotatePlateDirection> routes { get; } = new HashSet<ERotatePlateDirection>();

	public bool hasReward { get; private set; }

	public bool isValid { get; private set; }

	public void OnReset()
	{
		isValid = false;
		circle = ERotatePlateCircle.None;
		originPos = 0;
		lastPos = 0;
		curPos = 0;
		routes.Clear();
		hasReward = false;
	}

	public void Init(ERotatePlateCircle circle, int startPos, string blockCfgStr)
	{
		if (circle <= ERotatePlateCircle.None || circle > ERotatePlateCircle.Out)
		{
			MJLog.LogError("星沙刻痕,砖块初始化失败,砖块圈配置:{0} 不合法");
			return;
		}
		this.circle = circle;
		originPos = startPos;
		curPos = startPos;
		lastPos = curPos;
		if (string.IsNullOrEmpty(blockCfgStr))
		{
			OnReset();
			return;
		}
		if (blockCfgStr.Length != 5)
		{
			MJLog.LogError("星沙刻痕,砖块初始化失败,处于{0}圈,初始位置为{1}的砖块配置: {2} 不合法", circle, startPos, blockCfgStr, ELogModule.Playable);
			OnReset();
			return;
		}
		routes.Clear();
		bool flag = false;
		int num = 0;
		for (int i = 0; i < blockCfgStr.Length; i++)
		{
			char c = blockCfgStr.get_Chars(i);
			if (!char.IsDigit(c))
			{
				MJLog.LogError("星沙刻痕,砖块初始化失败,处于{0}圈,初始位置为{1}的砖块通路配置: {2} 不合法", circle, startPos, blockCfgStr, ELogModule.Playable);
				flag = true;
				break;
			}
			if (num < 4 && c > '0')
			{
				routes.Add((ERotatePlateDirection)num);
			}
			if (num == 4)
			{
				hasReward = c > '0';
			}
			num++;
		}
		if (flag)
		{
			OnReset();
			return;
		}
		hasReward = hasReward;
		isValid = true;
	}
}
