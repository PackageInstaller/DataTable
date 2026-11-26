using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Azur.Gameplay.Log;
using LitJson;

namespace Lens.Framework;

public class RefCritic
{
	public enum CriticType
	{
		None,
		FastRecord,
		FullRecord
	}

	private readonly Dictionary<Type, IEnumerable<FieldInfo>> _fieldCache = new Dictionary<Type, IEnumerable<FieldInfo>>();

	private readonly Dictionary<Type, List<FieldInfo>> _nonNullFields = new Dictionary<Type, List<FieldInfo>>();

	public bool streamingLog { get; set; } = true;

	public CriticType criticType { get; set; } = CriticType.FullRecord;

	public void Critic(object target)
	{
		if (criticType == CriticType.None || target == null)
		{
			return;
		}
		Type type = target.GetType();
		if (!_nonNullFields.TryGetValue(type, out var value))
		{
			value = new List<FieldInfo>();
			_nonNullFields.Add(type, value);
		}
		else if (criticType == CriticType.FastRecord)
		{
			return;
		}
		bool flag = value.Count > 0;
		foreach (FieldInfo item in _GetAllFields(type))
		{
			if (item.FieldType.IsValueType)
			{
				continue;
			}
			try
			{
				item.SetAccessible(accessible: true);
				if (item.GetValue(target) != null)
				{
					value.Add(item);
				}
			}
			catch (Exception ex)
			{
				MJLog.LogException(ex);
			}
		}
		if (!streamingLog || flag || value.Count <= 0)
		{
			return;
		}
		string text = "[OnReset Problem] " + type.FullName + ":";
		foreach (FieldInfo item2 in value)
		{
			text = text + "  \n" + item2.Name + ": " + item2.FieldType.FullName;
		}
		MJLog.LogError(text);
	}

	public override string ToString()
	{
		var source = from f in _nonNullFields
			where f.Value.Count != 0
			select new
			{
				Class = f.Key.FullName,
				Fields = f.Value.Select((FieldInfo fieldInfo) => fieldInfo.Name + ": " + fieldInfo.FieldType.FullName).ToArray()
			};
		StringBuilder stringBuilder = new StringBuilder();
		JsonMapper.ToJson(writer: new JsonWriter(stringBuilder)
		{
			IndentValue = 2,
			PrettyPrint = true
		}, obj: new
		{
			Records = source.ToArray()
		});
		return stringBuilder.ToString();
	}

	public string ToCSV()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Class,Field Name,Field Type");
		foreach (KeyValuePair<Type, List<FieldInfo>> item in _nonNullFields.Where((KeyValuePair<Type, List<FieldInfo>> f) => f.Value.Count != 0))
		{
			string fullName = item.Key.FullName;
			bool flag = true;
			foreach (FieldInfo item2 in item.Value)
			{
				if (flag)
				{
					stringBuilder.AppendLine("\"" + fullName + "\",\"" + item2.Name + "\",\"" + item2.FieldType.FullName + "\"");
					flag = false;
				}
				else
				{
					stringBuilder.AppendLine("------------------,\"" + item2.Name + "\",\"" + item2.FieldType.FullName + "\"");
				}
			}
		}
		return stringBuilder.ToString();
	}

	private IEnumerable<FieldInfo> _GetAllFields(Type type)
	{
		if (!_fieldCache.TryGetValue(type, out var value))
		{
			value = _ReflectFields(type);
			_fieldCache.set_Item(type, value);
		}
		return value;
	}

	private IEnumerable<FieldInfo> _ReflectFields(Type type)
	{
		while (type != null)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
			for (int i = 0; i < fields.Length; i++)
			{
				yield return fields[i];
			}
			type = type.BaseType;
		}
	}
}
