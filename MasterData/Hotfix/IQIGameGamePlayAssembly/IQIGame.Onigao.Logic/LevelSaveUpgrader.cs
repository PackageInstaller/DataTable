using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public static class LevelSaveUpgrader
{
	private static readonly Dictionary<int, Type[]> Scripts = BuildScripts(typeof(LevelSaveUpgrader).Assembly.GetTypes());

	private static readonly Dictionary<Type, ILevelSaveUpgradeScript> Instances = new Dictionary<Type, ILevelSaveUpgradeScript>();

	private static bool _initialized;

	public static void Initialize()
	{
		if (_initialized)
		{
			return;
		}
		foreach (KeyValuePair<int, Type[]> item in Scripts.OrderBy((KeyValuePair<int, Type[]> entry) => entry.Key))
		{
			for (int num = 0; num < item.Value.Length; num++)
			{
				Type type = item.Value[num];
				LogInfo($"关卡升级脚本已注册: levelCid={item.Key}, version={num + 1}, script={type.FullName}");
			}
		}
		_initialized = true;
	}

	private static Dictionary<int, Type[]> BuildScripts(IEnumerable<Type> types)
	{
		Dictionary<int, SortedDictionary<int, Type>> dictionary = new Dictionary<int, SortedDictionary<int, Type>>();
		foreach (Type item in types.OrderBy((Type type) => type.FullName, StringComparer.Ordinal))
		{
			if (item.IsClass && !item.IsAbstract && typeof(ILevelSaveUpgradeScript).IsAssignableFrom(item))
			{
				if (item.ContainsGenericParameters || item.GetConstructor(Type.EmptyTypes) == null)
				{
					throw new InvalidOperationException("升级脚本必须是非泛型类并提供公共无参构造函数: " + item.FullName);
				}
				Match match = Regex.Match(item.Name, "^.+_([0-9]+)_([0-9]+)$", RegexOptions.CultureInvariant);
				if (!match.Success || !int.TryParse(match.Groups.get_Item(1).Value, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 0 || !int.TryParse(match.Groups.get_Item(2).Value, NumberStyles.None, CultureInfo.InvariantCulture, out var result2) || result2 <= 0)
				{
					throw new InvalidOperationException("升级脚本命名错误: " + item.FullName + "，必须为说明_关卡配置ID_目标版本（如 FixEntity_101_1），ID 必须非负（0 仅用于示例），版本必须为正整数");
				}
				if (!dictionary.TryGetValue(result, out var value))
				{
					dictionary.Add(result, value = new SortedDictionary<int, Type>());
				}
				if (!value.TryAdd(result2, item))
				{
					throw new InvalidOperationException($"重复关卡升级版本: level={result}, version={result2}, scripts={value.get_Item(result2).FullName}, {item.FullName}");
				}
			}
		}
		Dictionary<int, Type[]> dictionary2 = new Dictionary<int, Type[]>();
		foreach (KeyValuePair<int, SortedDictionary<int, Type>> item2 in dictionary)
		{
			Type[] array = new Type[item2.Value.Count];
			int num = 1;
			foreach (KeyValuePair<int, Type> item3 in item2.Value)
			{
				if (item3.Key != num)
				{
					throw new InvalidOperationException($"缺少关卡升级脚本: level={item2.Key}, version={num}");
				}
				array[num - 1] = item3.Value;
				num++;
			}
			dictionary2.Add(item2.Key, array);
		}
		return dictionary2;
	}

	private static void LogInfo(string message)
	{
		LogicLog.Log(message);
	}

	public static int GetLatestVersion(int levelCid)
	{
		if (!Scripts.TryGetValue(levelCid, out var value))
		{
			return 0;
		}
		return value.Length;
	}

	public static LevelSavePOD Upgrade(int levelCid, LevelSavePOD original)
	{
		if (original == null)
		{
			return null;
		}
		if (!Scripts.TryGetValue(levelCid, out var value))
		{
			value = Array.Empty<Type>();
		}
		if (original.saveVersion < 0 || original.saveVersion > value.Length)
		{
			throw new InvalidOperationException($"关卡存档版本异常: pid={original.hostPlayerId}, levelId={original.id}, level={levelCid}, save={original.saveVersion}, latest={value.Length}");
		}
		if (original.saveVersion == value.Length)
		{
			return original;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		LevelSavePOD levelSavePOD = original.Clone();
		while (levelSavePOD.saveVersion < value.Length)
		{
			int saveVersion = levelSavePOD.saveVersion;
			Type type = value[saveVersion];
			ILevelSaveUpgradeScript value2 = null;
			try
			{
				if (!Instances.TryGetValue(type, out value2))
				{
					value2 = (ILevelSaveUpgradeScript)Activator.CreateInstance(type);
					Instances.Add(type, value2);
				}
				value2.Upgrade(levelSavePOD);
				if (levelSavePOD.saveVersion != saveVersion)
				{
					throw new InvalidOperationException("升级脚本不能修改 saveVersion");
				}
				levelSavePOD.saveVersion = saveVersion + 1;
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException($"关卡存档升级失败: pid={original.hostPlayerId}, levelId={original.id}, level={levelCid}, startVersion={original.saveVersion}, {saveVersion}->{saveVersion + 1}, elapsedMs={stopwatch.ElapsedMilliseconds}, script={type.FullName}, description={value2?.Description}", innerException);
			}
		}
		LogInfo($"关卡存档内存升级完成: pid={original.hostPlayerId}, levelId={original.id}, levelCid={levelCid}, fromVersion={original.saveVersion}, toVersion={levelSavePOD.saveVersion}, elapsedMs={stopwatch.ElapsedMilliseconds}");
		return levelSavePOD;
	}
}
