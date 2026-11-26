using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua;

public static class LuaMemoryLeakChecker
{
	public class Data
	{
		internal int Memroy;

		internal Dictionary<IntPtr, int> TableSizes = new Dictionary<IntPtr, int>();

		internal RelationShip relationship;

		public int PotentialLeakCount => TableSizes.Count;

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("memroy:{0} KB, table count:{1}", Memroy, TableSizes.Count);
			return stringBuilder.ToString();
		}

		public SizeReport GetTableSizeReport(int maxLevel = 8)
		{
			return GetSizeReport(this, maxLevel);
		}
	}

	public struct RefInfo : IEquatable<RefInfo>
	{
		public string Key;

		public IntPtr Parent;

		public IntPtr Child;

		public bool HasParent;

		public RelationshipType Type;

		public bool Equals(RefInfo other)
		{
			if (Parent == other.Parent && Child == other.Child && Type == other.Type)
			{
				return Key == other.Key;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Parent, Child, Type);
		}
	}

	public class RelationShip
	{
		public Dictionary<IntPtr, HashSet<RefInfo>> childrenRef;

		public Dictionary<IntPtr, HashSet<RefInfo>> parentRef;

		public void TryAddRelationship(RefInfo info)
		{
			if (!childrenRef.TryGetValue(info.Parent, out var value))
			{
				value = new HashSet<RefInfo>();
				childrenRef.Add(info.Parent, value);
			}
			if (!parentRef.TryGetValue(info.Child, out var value2))
			{
				value2 = new HashSet<RefInfo>();
				parentRef.Add(info.Child, value2);
			}
			value.Add(info);
			value2.Add(info);
		}
	}

	public struct SizeInfo
	{
		public IntPtr parent;

		public byte type;

		public int depth;

		public int size;
	}

	public class SizeReport
	{
		public Dictionary<string, NameToSize> nameToSize;

		public StringBuilder PrintReport(int sizeLimit = 200)
		{
			StringBuilder stringBuilder = new StringBuilder();
			BuildTree(stringBuilder, nameToSize, sizeLimit, 0);
			return stringBuilder;
		}

		private static void BuildTree(StringBuilder sb, Dictionary<string, NameToSize> nameToSize, int sizeLimit, int depth)
		{
			string text = new string(' ', depth * 2);
			bool flag = false;
			foreach (KeyValuePair<string, NameToSize> item in nameToSize.OrderByDescending((KeyValuePair<string, NameToSize> kv) => kv.Value.size))
			{
				NameToSize value = item.Value;
				if (value.size < sizeLimit)
				{
					if (flag)
					{
						sb.AppendLine(text + "...");
					}
					break;
				}
				sb.Append($"{text}{item.Key}: {value.size}");
				if (value.count != 1)
				{
					sb.AppendLine($"({value.count})");
				}
				else
				{
					sb.AppendLine();
				}
				flag = true;
				if (value.children != null)
				{
					BuildTree(sb, value.children, sizeLimit, depth + 1);
				}
			}
		}
	}

	public class NameToSize
	{
		public int size;

		public int count;

		public Dictionary<string, NameToSize> children;
	}

	private const string UNKNOW_KEY = "???";

	private const string METATABLE_KEY = "__metatable";

	private const string KEY_OF_TABLE = "!KEY!";

	private static Data GetSizeData(LuaEnv env)
	{
		Data data = new Data();
		data.Memroy = env.Memory;
		LuaRef.xlua_report_table_size(env.L, (IntPtr p, int size) =>
		{
			data.TableSizes.Add(p, size);
		}, 0);
		data.relationship = GetRelationship(env);
		return data;
	}

	public static Data StartMemoryLeakCheck(this LuaEnv env)
	{
		env.FullGc();
		GC.Collect();
		env.FullGc();
		return GetSizeData(env);
	}

	private static Data FindGrowing(Data from, Data to)
	{
		Data data = new Data();
		data.Memroy = to.Memroy - from.Memroy;
		data.relationship = to.relationship;
		foreach (KeyValuePair<IntPtr, int> tableSize in to.TableSizes)
		{
			if (from.TableSizes.TryGetValue(tableSize.Key, out var value) && value < tableSize.Value)
			{
				data.TableSizes.Add(tableSize.Key, tableSize.Value - value);
			}
		}
		return data;
	}

	public static Data MemoryLeakCheck(this LuaEnv env, Data last)
	{
		env.FullGc();
		GC.Collect();
		env.FullGc();
		return FindGrowing(last, GetSizeData(env));
	}

	public static string MemoryLeakReport(Data data, int maxLevel = 10, int maxPathsPerTable = 20)
	{
		RelationShip relationship = data.relationship;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"memory diff: {data.Memroy} KB");
		foreach (KeyValuePair<IntPtr, int> item in data.TableSizes.OrderByDescending((KeyValuePair<IntPtr, int> kv) => kv.Value))
		{
			List<string> list = BuildPath(relationship, item.Key, maxLevel, maxPathsPerTable);
			if (list != null)
			{
				stringBuilder.AppendLine(string.Format("potential leak({0}) in {{{1}}}", item.Value, string.Join(",", list)));
			}
		}
		return stringBuilder.ToString();
	}

	private static List<string> BuildPath(RelationShip relationshipInfo, IntPtr ptr, int maxLevel = 10, int maxPathsPerTable = 20)
	{
		if (!relationshipInfo.parentRef.TryGetValue(ptr, out var value))
		{
			return null;
		}
		bool flag = false;
		if (value.Count > maxPathsPerTable)
		{
			flag = true;
			value = value.Take(maxPathsPerTable).ToHashSet();
		}
		List<string> list = new List<string>();
		for (int i = 0; i <= maxLevel; i++)
		{
			int count = list.Count;
			list.AddRange(from info in value
				where !info.HasParent
				select info.Key);
			if (i == maxLevel || list.Count - count == value.Count)
			{
				break;
			}
			value = value.Where((RefInfo info) => info.HasParent).SelectMany((RefInfo info) => (!relationshipInfo.parentRef.TryGetValue(info.Parent, out var value2)) ? new HashSet<RefInfo>() : (from pinfo in value2.Take(maxPathsPerTable)
				select new RefInfo
				{
					HasParent = pinfo.HasParent,
					Key = GetFormatedString(info.Type, pinfo.Key, info.Key),
					Parent = pinfo.Parent,
					Type = pinfo.Type
				})).ToHashSet();
			if (value.Count + count > maxPathsPerTable)
			{
				flag = true;
				value = value.Take(maxPathsPerTable - count).ToHashSet();
			}
		}
		list.AddRange(from info in value
			where info.HasParent
			select "..." + info.Key);
		if (flag)
		{
			list.Add("...");
		}
		return list;
	}

	private static string GetFormatedString(RelationshipType type, string key1, string key2)
	{
		return type switch
		{
			RelationshipType.Upvalue => key1 + ":" + key2, 
			RelationshipType.NumberKeyTableValue => key1 + key2, 
			_ => key1 + "." + key2, 
		};
	}

	private static string MakeKey(RelationshipType type, string key, double d, string key2)
	{
		switch (type)
		{
		case RelationshipType.TableValue:
			if (key != null)
			{
				return key;
			}
			return ((LuaTypes)d/*cast due to constrained. prefix*/).ToString();
		case RelationshipType.NumberKeyTableValue:
			return $"[{d}]";
		case RelationshipType.KeyOfTable:
			return "!KEY!";
		case RelationshipType.Metatable:
			return "__metatable";
		case RelationshipType.Upvalue:
			return "local " + key2;
		default:
			return "???";
		}
	}

	private static RelationShip GetRelationship(LuaEnv env)
	{
		RelationShip relationship = new RelationShip
		{
			childrenRef = new Dictionary<IntPtr, HashSet<RefInfo>>(),
			parentRef = new Dictionary<IntPtr, HashSet<RefInfo>>()
		};
		int newTop = LuaRef.lua_gettop(env.L);
		IntPtr registryPointer = LuaRef.xlua_registry_pointer(env.L);
		IntPtr globalPointer = LuaRef.xlua_global_pointer(env.L);
		LuaRef.xlua_report_object_relationship(env.L, (IntPtr parent, IntPtr child, RelationshipType type, string key, double d, string key2) =>
		{
			try
			{
				string key3 = MakeKey(type, key, d, key2);
				RefInfo info = new RefInfo
				{
					Key = key3,
					HasParent = true,
					Parent = parent,
					Child = child,
					Type = type
				};
				relationship.TryAddRelationship(info);
				bool flag = type == RelationshipType.Upvalue;
				string key4 = key;
				if (!flag)
				{
					if (parent == registryPointer)
					{
						key4 = "_R";
						flag = true;
					}
					else if (parent == globalPointer)
					{
						key4 = "_G";
						flag = true;
					}
				}
				if (flag)
				{
					RefInfo info2 = new RefInfo
					{
						Key = key4,
						HasParent = false,
						Parent = IntPtr.Zero,
						Child = parent
					};
					relationship.TryAddRelationship(info2);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
			}
		});
		LuaRef.lua_settop(env.L, newTop);
		return relationship;
	}

	private static byte GetValueType(RefInfo info)
	{
		if (info.Key == "_G")
		{
			return 0;
		}
		if (info.Key == "_R")
		{
			return 1;
		}
		return 2;
	}

	private static SizeReport GetSizeReport(Data data, int maxLevel)
	{
		RelationShip relationship = data.relationship;
		SizeReport sizeReport = new SizeReport();
		Dictionary<IntPtr, SizeInfo> dictionary = new Dictionary<IntPtr, SizeInfo> { [IntPtr.Zero] = new SizeInfo
		{
			depth = -1,
			size = 0,
			type = byte.MaxValue
		} };
		Dictionary<IntPtr, HashSet<RefInfo>> childrenRef = relationship.childrenRef;
		Dictionary<IntPtr, SizeInfo> dictionary2 = new Dictionary<IntPtr, SizeInfo>();
		Dictionary<IntPtr, SizeInfo> dictionary3 = dictionary.ToDictionary((KeyValuePair<IntPtr, SizeInfo> kv) => kv.Key, (KeyValuePair<IntPtr, SizeInfo> kv) => kv.Value);
		int depth = 0;
		int num = 0;
		for (; depth < maxLevel; depth++)
		{
			foreach (KeyValuePair<IntPtr, SizeInfo> item in dictionary3)
			{
				if (!childrenRef.TryGetValue(item.Key, out var value))
				{
					continue;
				}
				foreach (RefInfo item2 in value)
				{
					if (!dictionary.ContainsKey(item2.Child))
					{
						if (data.TableSizes.TryGetValue(item2.Child, out var value2))
						{
							num++;
						}
						byte b = ((depth == 0) ? GetValueType(item2) : item.Value.type);
						if (dictionary2.TryGetValue(item2.Child, out var value3) && b < value3.type)
						{
							dictionary2.set_Item(item2.Child, new SizeInfo
							{
								parent = item.Key,
								type = b,
								depth = depth,
								size = value2
							});
						}
						else
						{
							dictionary2.TryAdd(item2.Child, new SizeInfo
							{
								parent = item.Key,
								type = b,
								depth = depth,
								size = value2
							});
						}
					}
				}
			}
			Debug.LogWarning($"第 {depth + 1} 层, {dictionary2.Count} 个节点");
			if (dictionary2.Count == 0)
			{
				break;
			}
			foreach (KeyValuePair<IntPtr, SizeInfo> item3 in dictionary2)
			{
				dictionary.TryAdd(item3.Key, item3.Value);
			}
			dictionary3.Clear();
			Dictionary<IntPtr, SizeInfo> dictionary4 = dictionary2;
			Dictionary<IntPtr, SizeInfo> dictionary5 = dictionary3;
			dictionary3 = dictionary4;
			dictionary2 = dictionary5;
		}
		Debug.LogWarning($"剩余 {data.TableSizes.Count - num} 个节点");
		for (; depth >= 0; depth--)
		{
			foreach (KeyValuePair<IntPtr, SizeInfo> item4 in dictionary.Where((KeyValuePair<IntPtr, SizeInfo> kv) => kv.Value.depth == depth).ToList())
			{
				SizeInfo value4 = item4.Value;
				if (dictionary.TryGetValue(value4.parent, out var value5))
				{
					value5.size += value4.size;
					dictionary.set_Item(value4.parent, value5);
				}
			}
		}
		GetSizeByName(sizeReport.nameToSize = new Dictionary<string, NameToSize>(), dictionary, IntPtr.Zero, relationship, 0, maxLevel);
		return sizeReport;
	}

	private static void GetSizeByName(Dictionary<string, NameToSize> nameToSize, Dictionary<IntPtr, SizeInfo> ptrToSize, IntPtr root, RelationShip relationship, int depth, int maxLevel)
	{
		if (depth == maxLevel || !relationship.childrenRef.TryGetValue(root, out var value))
		{
			return;
		}
		foreach (RefInfo item in value)
		{
			if (ptrToSize.TryGetValue(item.Child, out var value2) && !(value2.parent != root) && value2.size != 0 && value2.depth >= depth)
			{
				if (nameToSize.TryGetValue(item.Key, out var value3))
				{
					value3.size += value2.size;
					value3.count++;
				}
				else
				{
					value3 = new NameToSize
					{
						size = value2.size,
						count = 1,
						children = new Dictionary<string, NameToSize>()
					};
					nameToSize.TryAdd(item.Key, value3);
				}
				GetSizeByName(value3.children, ptrToSize, item.Child, relationship, depth + 1, maxLevel);
			}
		}
	}

	public static Dictionary<string, NameToSize> DiffNameToSize(Dictionary<string, NameToSize> from, Dictionary<string, NameToSize> to)
	{
		if (to == null)
		{
			return null;
		}
		Dictionary<string, NameToSize> dictionary = new Dictionary<string, NameToSize>();
		foreach (KeyValuePair<string, NameToSize> item in to)
		{
			if (from != null && from.TryGetValue(item.Key, out var value))
			{
				if (value.size < item.Value.size)
				{
					dictionary.TryAdd(item.Key, new NameToSize
					{
						size = item.Value.size - value.size,
						count = item.Value.count - value.count,
						children = DiffNameToSize(value.children, item.Value.children)
					});
				}
			}
			else
			{
				dictionary.TryAdd(item.Key, new NameToSize
				{
					size = item.Value.size,
					count = item.Value.count,
					children = DiffNameToSize(null, item.Value.children)
				});
			}
		}
		return dictionary;
	}
}
