#define LOG_PUBLISH
using System;
using System.Reflection;
using System.Text;
using CSnap.Core;

namespace CustomGamePlay;

public static class BattleKeyInfoUtils
{
	public static void AddBattleKeyInfoNotify<T>(World world, T notify) where T : BattleKeyInfoBase
	{
		BattleKeyInfoSingletonComponent singletonComponent = world.GetSingletonComponent<BattleKeyInfoSingletonComponent>();
		BattleKeyInfoBaseOutputAnalysis<T>.AddCount(world.CommandFrame);
		singletonComponent?.CurServerFrameBattleKeyNotifyInfos.Add(notify);
	}

	public static string GetAnalysisSummary()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Type typeFromHandle = typeof(BattleKeyInfoBase);
		Type typeFromHandle2 = typeof(BattleKeyInfoBaseOutputAnalysis<>);
		stringBuilder.Append(BattleKeyInfoBaseOutputAnalysis<BattleRepPropertyNetNotifyKeyMsg>.GetPacketSummaryTitle());
		stringBuilder.AppendLine();
		try
		{
			Type[] types = typeFromHandle.Assembly.GetTypes();
			foreach (Type type in types)
			{
				if (type == typeFromHandle || !typeFromHandle.IsAssignableFrom(type) || type.IsAbstract)
				{
					continue;
				}
				MethodInfo method = typeFromHandle2.MakeGenericType(type).GetMethod("GetPacketSummary", BindingFlags.Static | BindingFlags.Public);
				if (!(method == null))
				{
					string value = method.Invoke(null, null) as string;
					if (!string.IsNullOrEmpty(value))
					{
						stringBuilder.Append(value);
						stringBuilder.AppendLine();
					}
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"[BattleKeyInfoAnalysis][exception] reflection error:{arg}");
		}
		return stringBuilder.ToString();
	}
}
