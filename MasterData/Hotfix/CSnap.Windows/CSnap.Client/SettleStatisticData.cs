using UnityEngine;

namespace CSnap.Client;

public struct SettleStatisticData
{
	public ulong statisticName;

	public long statisticValue;

	public bool useColor;

	public Color32 color;

	public SettleStatisticData(ulong name, long value)
	{
		statisticName = name;
		statisticValue = value;
		useColor = false;
		color = default;
	}

	public SettleStatisticData(ulong name, long value, Color32 color)
	{
		statisticName = name;
		statisticValue = value;
		useColor = true;
		this.color = color;
	}
}
