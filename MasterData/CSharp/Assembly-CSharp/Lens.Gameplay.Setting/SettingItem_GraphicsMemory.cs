using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Device;

namespace Lens.Gameplay.Setting;

public class SettingItem_GraphicsMemory : SettingItemFill
{
	private int lastDisplayLevel = -1;

	private int lastMemory = -1;

	public override float GetFillValue(out string leftStr, out string rightStr, out int colorLevel)
	{
		int graphicsMemorySize = UnityEngine.Device.SystemInfo.graphicsMemorySize;
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("SETTING_MEMORY_PC"));
		if (AppConfigManager.IsMobilePlatform)
		{
			readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("SETTING_MEMORY_MOBILE"));
		}
		int valueOrTemp = GameSettingManager.GetSettingData<SettingItem_TextureQuality>(SettingType.TextureQuality).GetValueOrTemp();
		int num = valueOrTemp - 1;
		if (num >= readOnlyList.Count)
		{
			num = readOnlyList.Count - 1;
		}
		int num2 = 0;
		if (valueOrTemp == lastDisplayLevel && lastMemory != -1)
		{
			num2 = lastMemory;
		}
		else
		{
			IReadOnlyList<int> readOnlyList2 = readOnlyList.get_Item(num);
			num2 = UnityEngine.Random.Range(readOnlyList2.get_Item(0), readOnlyList2.get_Item(1));
		}
		lastDisplayLevel = valueOrTemp;
		lastMemory = num2;
		num2 = Math.Min(num2, graphicsMemorySize);
		leftStr = $"{num2}M";
		rightStr = $"{graphicsMemorySize}M";
		float num3 = (float)num2 / (float)graphicsMemorySize;
		float num4 = num3 * 10000f;
		IReadOnlyList<int> readOnlyList3 = TDGameExtend.listVal(TDGameTable.GetData("option_graphic_memory_bar"));
		int num5 = readOnlyList3.get_Item(0);
		int num6 = readOnlyList3.get_Item(1);
		if (num4 <= (float)num5)
		{
			colorLevel = 1;
			return num3;
		}
		if (num4 <= (float)num6)
		{
			colorLevel = 2;
			return num3;
		}
		colorLevel = 3;
		return num3;
	}
}
