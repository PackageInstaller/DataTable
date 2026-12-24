namespace FrameSync.Utils
{
	public class ObjectDumpUtils
	{
		public static void Dump(string name, object obj, StringBuilder result, string prefix = "")
		{
			if (obj == null)
			{
				return;
			}
			Type type = obj.GetType();
			if (type == typeof(int) || type == typeof(uint) || type == typeof(short) || type == typeof(ushort) || type == typeof(long) || type == typeof(ulong) || type == typeof(byte) || type == typeof(float) || type == typeof(double) || type == typeof(string) || type == typeof(bool))
			{
				result.AppendFormat("{0}{1}:{2}\n", prefix, name, obj);
				return;
			}
			result.AppendFormat("{0}{1}:\n", prefix, name);
			if (obj is IList)
			{
				IList list = obj as IList;
				for (int i = 0; i < list.Count; i++)
				{
					object obj2 = list[i];
					Dump("[" + i + "]", obj2, result, prefix + "    ");
				}
				return;
			}
			FieldInfo[] fields = type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				object value = fieldInfo.GetValue(obj);
				if (!(fieldInfo.Name == "MaxValue") && !(fieldInfo.Name == "MinValue"))
				{
					Dump(fieldInfo.Name, value, result, prefix + "    ");
				}
			}
		}
	}
}
