using System;
using System.Collections.Generic;
using System.Text;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer.Internal;

public class fsEnumConverter : fsConverter
{
	public override bool CanProcess(Type type)
	{
		return type.IsEnum;
	}

	public override bool RequestCycleSupport(Type storageType)
	{
		return false;
	}

	public override bool RequestInheritanceSupport(Type storageType)
	{
		return false;
	}

	public override object CreateInstance(fsData data, Type storageType)
	{
		return Enum.ToObject(storageType, (object)0);
	}

	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		if (fsGlobalConfig.SerializeEnumsAsInteger)
		{
			serialized = new fsData(Convert.ToInt64(instance));
		}
		else if (storageType.RTIsDefined<FlagsAttribute>(inherited: false))
		{
			long num = Convert.ToInt64(instance);
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (object value in Enum.GetValues(storageType))
			{
				long num2 = Convert.ToInt64(value);
				if ((num & num2) == num2)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					flag = false;
					stringBuilder.Append(value.ToString());
				}
			}
			serialized = new fsData(stringBuilder.ToString());
		}
		else
		{
			serialized = new fsData(Enum.GetName(storageType, instance));
		}
		return fsResult.Success;
	}

	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		if (data.IsString)
		{
			string[] array = data.AsString.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			long num = 0L;
			foreach (string text in array)
			{
				if (!ArrayContains(Enum.GetNames(storageType), text))
				{
					return fsResult.Fail("Cannot find enum name " + text + " on type " + storageType);
				}
				long num2 = (long)Convert.ChangeType(Enum.Parse(storageType, text), typeof(long));
				num |= num2;
			}
			instance = Enum.ToObject(storageType, (object)num);
			return fsResult.Success;
		}
		if (data.IsInt64)
		{
			long asInt = data.AsInt64;
			instance = Enum.ToObject(storageType, (object)asInt);
			return fsResult.Success;
		}
		return fsResult.Fail("EnumConverter encountered an unknown JSON data type");
	}

	private static bool ArrayContains<T>(T[] values, T value)
	{
		for (int i = 0; i < values.Length; i++)
		{
			if (EqualityComparer<T>.Default.Equals(values[i], value))
			{
				return true;
			}
		}
		return false;
	}
}
