using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LogicDropModule
{
	public static LogicDropModule Instance { get; } = new LogicDropModule();

	public List<RawItemData> Drop(LevelPlayer player, int dropID, int num = 1)
	{
		if (num > 1000)
		{
			LogicLog.LogFatal($"drop cnt is too much , cnt = {num}, dropID = {dropID}");
			return new List<RawItemData>();
		}
		if (dropID <= 0)
		{
			return new List<RawItemData>();
		}
		List<int> list = new List<int>();
		list.Add(dropID);
		CfgDropLibControl dropLibControl = GetDropLibControl(dropID);
		if (dropLibControl != null)
		{
			for (int i = 0; i < dropLibControl.ConditionId.Count; i++)
			{
				if (ConditionLevelLogicUtil.Check(dropLibControl.ConditionId.get_Item(i), player.region, player).Item1)
				{
					if (dropLibControl.ControlType.get_Item(i) == 1)
					{
						list.Add(dropLibControl.ExDropLibId.get_Item(i));
					}
					else if (dropLibControl.ControlType.get_Item(i) == 2)
					{
						list.Clear();
						list.Add(dropLibControl.ExDropLibId.get_Item(i));
					}
					break;
				}
			}
		}
		try
		{
			List<RawItemData> list2 = new List<RawItemData>();
			for (int j = 0; j < list.Count; j++)
			{
				for (int k = 0; k < num; k++)
				{
					list2.AddRange(InnerGetDrop(player, list.get_Item(j), 0));
				}
			}
			return list2;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
			return new List<RawItemData>();
		}
	}

	private List<RawItemData> InnerGetDrop(LevelPlayer player, int dropID, int counter)
	{
		if (++counter > 100)
		{
			throw new Exception($"Drop Error : Recursion exists. dropID = {dropID}");
		}
		List<RawItemData> list = new List<RawItemData>();
		CfgDropLib cfgDropLib = TableCenter.dropLib.Get(dropID);
		if (cfgDropLib.LoopCount > 1000)
		{
			LogicLog.LogFatal($"LoopCount is too big id = {dropID}");
			return list;
		}
		if (cfgDropLib.Weights.Count > 0 && cfgDropLib.Rates.Count == 0)
		{
			List<int> list2 = new List<int>(cfgDropLib.Weights);
			int num = 0;
			foreach (int item in list2)
			{
				num += item;
			}
			for (int i = 0; i < cfgDropLib.LoopCount; i++)
			{
				if (num == 0)
				{
					break;
				}
				int num2 = player.level.random.randomInt(num) + 1;
				for (int j = 0; j < list2.Count; j++)
				{
					int num3 = list2.get_Item(j);
					if (num2 <= num3)
					{
						int num4 = cfgDropLib.RandomIds.get_Item(j);
						int num5 = cfgDropLib.RandomCount.get_Item(j);
						int num6 = cfgDropLib.RandomType.get_Item(j);
						if (num4 != 0)
						{
							switch (num6)
							{
							case 1:
							{
								for (int k = 0; k < num5; k++)
								{
									list.AddRange(InnerGetDrop(player, num4, counter));
								}
								break;
							}
							case 2:
								if (num5 > 0)
								{
									list.Add(new RawItemData(num4, num5));
								}
								break;
							}
						}
						if (!cfgDropLib.Repeat)
						{
							num -= num3;
							list2.set_Item(j, 0);
						}
						break;
					}
					num2 -= num3;
				}
			}
		}
		else
		{
			List<float> list3 = new List<float>(cfgDropLib.Rates);
			for (int l = 0; l < cfgDropLib.LoopCount; l++)
			{
				for (int m = 0; m < cfgDropLib.RandomIds.Count; m++)
				{
					float num7 = list3.get_Item(m);
					if (!(player.level.random.randomFloat() < num7))
					{
						continue;
					}
					int num8 = cfgDropLib.RandomIds.get_Item(m);
					int num9 = cfgDropLib.RandomCount.get_Item(m);
					int num10 = cfgDropLib.RandomType.get_Item(m);
					if (num8 != 0)
					{
						switch (num10)
						{
						case 1:
						{
							for (int n = 0; n < num9; n++)
							{
								list.AddRange(InnerGetDrop(player, num8, counter));
							}
							break;
						}
						case 2:
							if (num9 > 0)
							{
								list.Add(new RawItemData(num8, num9));
							}
							break;
						}
					}
					if (!cfgDropLib.Repeat)
					{
						list3.set_Item(m, 0f);
					}
				}
			}
		}
		for (int num11 = 0; num11 < cfgDropLib.GiftItemIds.Count; num11++)
		{
			if (cfgDropLib.GiftItemIds.get_Item(num11) > 0)
			{
				list.Add(new RawItemData(cfgDropLib.GiftItemIds.get_Item(num11), cfgDropLib.GiftItemCount.get_Item(num11)));
			}
		}
		return list;
	}

	private CfgDropLibControl GetDropLibControl(int dropID)
	{
		if (TableCenter.dropLibControl.dropLibIdMap.TryGetValue(dropID, out var value))
		{
			return TableCenter.dropLibControl.Get(value);
		}
		return null;
	}
}
