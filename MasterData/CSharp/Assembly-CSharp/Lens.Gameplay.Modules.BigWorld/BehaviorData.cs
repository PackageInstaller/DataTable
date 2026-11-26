using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
[ProjectType(EBehaviorProjectType.Battle)]
public class BehaviorData : BaseBehaviorData
{
	[Serializable]
	[ProjectType(EBehaviorProjectType.Battle)]
	public class TaskData : BaseTaskData
	{
		public MyDictionary<string, MyFloat> param = new MyDictionary<string, MyFloat>();

		public MyDictionary<string, string> stringParam = new MyDictionary<string, string>();

		public override string Get(Type type, string key)
		{
			if (!param.ContainsKey(key) && !stringParam.ContainsKey(key))
			{
				return "0";
			}
			if (type == typeof(string))
			{
				if (stringParam.TryGetValueNoRef(key, out var value))
				{
					return value;
				}
				stringParam.Add(key, "");
				return "";
			}
			if (!param.ContainsKey(key))
			{
				param.Add(key, MyFloat.Zero);
			}
			if (type == typeof(bool))
			{
				return (param[key] > 0).ToString();
			}
			if (type == typeof(int))
			{
				return param[key].ToInt().ToString();
			}
			if (type == typeof(MyFloat))
			{
				return param[key].ToString();
			}
			if (type.IsEnum)
			{
				int num = 0;
				Array enumValues = type.GetEnumValues();
				for (int i = 0; i < enumValues.Length; i++)
				{
					if ((int)enumValues.GetValue(i) == param[key].ToInt())
					{
						num = i;
						break;
					}
				}
				return num.ToString();
			}
			return "";
		}

		public override List<string> GetKeys()
		{
			return param.keys.Concat(stringParam.keys).ToList();
		}

		public override void Set(string key, object value)
		{
			if (value is string value2)
			{
				stringParam[key] = value2;
			}
			else if (value is bool flag)
			{
				param[key] = (flag ? MyFloat.One : MyFloat.Zero);
			}
			else if (value is int num)
			{
				param[key] = num;
			}
			else if (value is MyFloat value3)
			{
				param[key] = value3;
			}
			else if (value is float v)
			{
				param[key] = v.ToFloat();
			}
			else if (value.GetType().IsEnum)
			{
				param[key] = (int)value;
			}
		}
	}
}
