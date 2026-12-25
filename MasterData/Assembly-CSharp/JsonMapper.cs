using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

public class JsonMapper
{
	private static int max_nesting_depth;

	private static IFormatProvider datetime_format;

	private static IDictionary<Type, ExporterFunc> base_exporters_table;

	private static IDictionary<Type, ExporterFunc> custom_exporters_table;

	private static IDictionary<Type, IDictionary<Type, ImporterFunc>> base_importers_table;

	private static IDictionary<Type, IDictionary<Type, ImporterFunc>> custom_importers_table;

	private static IDictionary<Type, ArrayMetadata> array_metadata;

	private static readonly object array_metadata_lock;

	private static IDictionary<Type, IDictionary<Type, MethodInfo>> conv_ops;

	private static readonly object conv_ops_lock;

	private static IDictionary<Type, ObjectMetadata> object_metadata;

	private static readonly object object_metadata_lock;

	private static IDictionary<Type, IList<PropertyMetadata>> type_properties;

	private static readonly object type_properties_lock;

	private static JsonWriter static_writer;

	private static readonly object static_writer_lock;

	static JsonMapper()
	{
		array_metadata_lock = new object();
		conv_ops_lock = new object();
		object_metadata_lock = new object();
		type_properties_lock = new object();
		static_writer_lock = new object();
		max_nesting_depth = 100;
		array_metadata = new Dictionary<Type, ArrayMetadata>();
		conv_ops = new Dictionary<Type, IDictionary<Type, MethodInfo>>();
		object_metadata = new Dictionary<Type, ObjectMetadata>();
		type_properties = new Dictionary<Type, IList<PropertyMetadata>>();
		static_writer = new JsonWriter();
		datetime_format = DateTimeFormatInfo.InvariantInfo;
		base_exporters_table = new Dictionary<Type, ExporterFunc>();
		custom_exporters_table = new Dictionary<Type, ExporterFunc>();
		base_importers_table = new Dictionary<Type, IDictionary<Type, ImporterFunc>>();
		custom_importers_table = new Dictionary<Type, IDictionary<Type, ImporterFunc>>();
		RegisterBaseExporters();
		RegisterBaseImporters();
	}

	private static void AddArrayMetadata(Type p1)
	{
		if (array_metadata.ContainsKey(p1))
		{
			return;
		}
		ArrayMetadata value = new ArrayMetadata
		{
			IsArray = p1.IsArray
		};
		if (p1.GetInterface("System.Collections.IList") != null)
		{
			value.IsList = true;
		}
		PropertyInfo[] properties = p1.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!(propertyInfo.Name != "Item"))
			{
				ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
				if (indexParameters.Length == 1 && indexParameters[0].ParameterType == typeof(int))
				{
					value.ElementType = propertyInfo.PropertyType;
				}
			}
		}
		lock (array_metadata_lock)
		{
			try
			{
				array_metadata.Add(p1, value);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	private static void AddObjectMetadata(Type p1)
	{
		if (object_metadata.ContainsKey(p1))
		{
			return;
		}
		ObjectMetadata value = default;
		if (p1.GetInterface("System.Collections.IDictionary") != null)
		{
			value.IsDictionary = true;
		}
		value.Properties = new Dictionary<string, PropertyMetadata>();
		PropertyInfo[] properties = p1.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.Name == "Item")
			{
				ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
				if (indexParameters.Length == 1 && indexParameters[0].ParameterType == typeof(string))
				{
					value.ElementType = propertyInfo.PropertyType;
				}
			}
			else
			{
				PropertyMetadata value2 = new PropertyMetadata
				{
					Info = propertyInfo,
					Type = propertyInfo.PropertyType
				};
				value.Properties.Add(propertyInfo.Name, value2);
			}
		}
		FieldInfo[] fields = p1.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			PropertyMetadata value3 = new PropertyMetadata
			{
				Info = fieldInfo,
				IsField = true,
				Type = fieldInfo.FieldType
			};
			value.Properties.Add(fieldInfo.Name, value3);
		}
		lock (object_metadata_lock)
		{
			try
			{
				object_metadata.Add(p1, value);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	private static void AddTypeProperties(Type p1)
	{
		if (type_properties.ContainsKey(p1))
		{
			return;
		}
		IList<PropertyMetadata> list = new List<PropertyMetadata>();
		PropertyInfo[] properties = p1.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!(propertyInfo.Name == "Item"))
			{
				list.Add(new PropertyMetadata
				{
					Info = propertyInfo,
					IsField = false
				});
			}
		}
		FieldInfo[] fields = p1.GetFields();
		foreach (FieldInfo info in fields)
		{
			list.Add(new PropertyMetadata
			{
				Info = info,
				IsField = true
			});
		}
		lock (type_properties_lock)
		{
			try
			{
				type_properties.Add(p1, list);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	private static MethodInfo GetConvOp(Type p1, Type p2)
	{
		lock (conv_ops_lock)
		{
			if (!conv_ops.ContainsKey(p1))
			{
				conv_ops.Add(p1, new Dictionary<Type, MethodInfo>());
			}
		}
		if (conv_ops.get_Item(p1).ContainsKey(p2))
		{
			return conv_ops.get_Item(p1).get_Item(p2);
		}
		MethodInfo method = p1.GetMethod("op_Implicit", new Type[1] { p2 });
		lock (conv_ops_lock)
		{
			try
			{
				conv_ops.get_Item(p1).Add(p2, method);
				return method;
			}
			catch (ArgumentException)
			{
				return conv_ops.get_Item(p1).get_Item(p2);
			}
		}
	}

	private static object ReadValue(Type p1, JsonReader p2)
	{
		p2.Read();
		if (p2.Token == JsonToken.ArrayEnd)
		{
			return null;
		}
		if (p2.Token == JsonToken.Null)
		{
			if (!p1.IsClass)
			{
				throw new JsonException($"Can't assign null to an instance of type {p1}");
			}
			return null;
		}
		if (p2.Token == JsonToken.Double || p2.Token == JsonToken.Int || p2.Token == JsonToken.Long || p2.Token == JsonToken.String || p2.Token == JsonToken.Boolean)
		{
			Type type = p2.Value.GetType();
			if (p1.IsAssignableFrom(type))
			{
				return p2.Value;
			}
			if (custom_importers_table.ContainsKey(type) && custom_importers_table.get_Item(type).ContainsKey(p1))
			{
				return custom_importers_table.get_Item(type).get_Item(p1)(p2.Value);
			}
			if (base_importers_table.ContainsKey(type) && base_importers_table.get_Item(type).ContainsKey(p1))
			{
				return base_importers_table.get_Item(type).get_Item(p1)(p2.Value);
			}
			if (p1.IsEnum)
			{
				return Enum.ToObject(p1, p2.Value);
			}
			MethodInfo convOp = GetConvOp(p1, type);
			if (convOp != null)
			{
				return convOp.Invoke(null, new object[1] { p2.Value });
			}
			throw new JsonException($"Can't assign value '{p2.Value}' (type {type}) to type {p1}");
		}
		object obj = null;
		if (p2.Token == JsonToken.ArrayStart)
		{
			AddArrayMetadata(p1);
			ArrayMetadata arrayMetadata = array_metadata.get_Item(p1);
			if (!arrayMetadata.IsArray && !arrayMetadata.IsList)
			{
				throw new JsonException($"Type {p1} can't act as an array");
			}
			IList list;
			Type elementType;
			if (!arrayMetadata.IsArray)
			{
				list = (IList)Activator.CreateInstance(p1);
				elementType = arrayMetadata.ElementType;
			}
			else
			{
				list = new ArrayList();
				elementType = p1.GetElementType();
			}
			while (true)
			{
				object value = ReadValue(elementType, p2);
				if (p2.Token == JsonToken.ArrayEnd)
				{
					break;
				}
				list.Add(value);
			}
			if (arrayMetadata.IsArray)
			{
				int count = list.Count;
				obj = Array.CreateInstance(elementType, count);
				for (int i = 0; i < count; i++)
				{
					((Array)obj).SetValue(list.get_Item(i), i);
				}
			}
			else
			{
				obj = list;
			}
		}
		else if (p2.Token == JsonToken.ObjectStart)
		{
			AddObjectMetadata(p1);
			ObjectMetadata objectMetadata = object_metadata.get_Item(p1);
			obj = Activator.CreateInstance(p1);
			while (true)
			{
				p2.Read();
				if (p2.Token == JsonToken.ObjectEnd)
				{
					break;
				}
				string text = (string)p2.Value;
				if (objectMetadata.Properties.ContainsKey(text))
				{
					PropertyMetadata propertyMetadata = objectMetadata.Properties.get_Item(text);
					if (propertyMetadata.IsField)
					{
						((FieldInfo)propertyMetadata.Info).SetValue(obj, ReadValue(propertyMetadata.Type, p2));
						continue;
					}
					PropertyInfo propertyInfo = (PropertyInfo)propertyMetadata.Info;
					if (propertyInfo.CanWrite)
					{
						propertyInfo.SetValue(obj, ReadValue(propertyMetadata.Type, p2), null);
					}
					else
					{
						ReadValue(propertyMetadata.Type, p2);
					}
				}
				else
				{
					if (!objectMetadata.IsDictionary)
					{
						throw new JsonException($"The type {p1} doesn't have the property '{text}'");
					}
					((IDictionary)obj).Add(text, ReadValue(objectMetadata.ElementType, p2));
				}
			}
		}
		return obj;
	}

	private static IJsonWrapper ReadValue(WrapperFactory p1, JsonReader p2)
	{
		p2.Read();
		if (p2.Token == JsonToken.ArrayEnd || p2.Token == JsonToken.Null)
		{
			return null;
		}
		IJsonWrapper jsonWrapper = p1();
		if (p2.Token == JsonToken.String)
		{
			jsonWrapper.SetString((string)p2.Value);
			return jsonWrapper;
		}
		if (p2.Token == JsonToken.Double)
		{
			jsonWrapper.SetDouble((double)p2.Value);
			return jsonWrapper;
		}
		if (p2.Token == JsonToken.Int)
		{
			jsonWrapper.SetInt((int)p2.Value);
			return jsonWrapper;
		}
		if (p2.Token == JsonToken.Long)
		{
			jsonWrapper.SetLong((long)p2.Value);
			return jsonWrapper;
		}
		if (p2.Token == JsonToken.Boolean)
		{
			jsonWrapper.SetBoolean((bool)p2.Value);
			return jsonWrapper;
		}
		if (p2.Token == JsonToken.ArrayStart)
		{
			jsonWrapper.SetJsonType(JsonType.Array);
			while (true)
			{
				IJsonWrapper value = ReadValue(p1, p2);
				if (p2.Token == JsonToken.ArrayEnd)
				{
					break;
				}
				jsonWrapper.Add(value);
			}
		}
		else if (p2.Token == JsonToken.ObjectStart)
		{
			jsonWrapper.SetJsonType(JsonType.Object);
			while (true)
			{
				p2.Read();
				if (p2.Token == JsonToken.ObjectEnd)
				{
					break;
				}
				string key = (string)p2.Value;
				((IDictionary)jsonWrapper).set_Item((object)key, (object)ReadValue(p1, p2));
			}
		}
		return jsonWrapper;
	}

	private static void RegisterBaseExporters()
	{
		base_exporters_table.set_Item(typeof(byte), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToInt32((byte)p1));
		}));
		base_exporters_table.set_Item(typeof(char), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToString((char)p1));
		}));
		base_exporters_table.set_Item(typeof(DateTime), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToString((DateTime)p1, datetime_format));
		}));
		base_exporters_table.set_Item(typeof(decimal), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write((decimal)p1);
		}));
		base_exporters_table.set_Item(typeof(sbyte), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToInt32((sbyte)p1));
		}));
		base_exporters_table.set_Item(typeof(short), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToInt32((short)p1));
		}));
		base_exporters_table.set_Item(typeof(ushort), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToInt32((ushort)p1));
		}));
		base_exporters_table.set_Item(typeof(uint), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write(Convert.ToUInt64((uint)p1));
		}));
		base_exporters_table.set_Item(typeof(ulong), (ExporterFunc)((object p1, JsonWriter p2) =>
		{
			p2.Write((ulong)p1);
		}));
	}

	private static void RegisterBaseImporters()
	{
		ImporterFunc p = (object obj) => Convert.ToByte((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(byte), p);
		p = (object obj) => Convert.ToUInt64((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(ulong), p);
		p = (object obj) => Convert.ToSByte((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(sbyte), p);
		p = (object obj) => Convert.ToInt16((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(short), p);
		p = (object obj) => Convert.ToUInt16((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(ushort), p);
		p = (object obj) => Convert.ToUInt32((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(uint), p);
		p = (object obj) => Convert.ToSingle((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(float), p);
		p = (object obj) => Convert.ToDouble((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(double), p);
		p = (object obj) => Convert.ToDecimal((double)obj);
		RegisterImporter(base_importers_table, typeof(double), typeof(decimal), p);
		p = (object obj) => Convert.ToUInt32((long)obj);
		RegisterImporter(base_importers_table, typeof(long), typeof(uint), p);
		p = (object obj) => Convert.ToChar((string)obj);
		RegisterImporter(base_importers_table, typeof(string), typeof(char), p);
		p = (object obj) => Convert.ToDateTime((string)obj, datetime_format);
		RegisterImporter(base_importers_table, typeof(string), typeof(DateTime), p);
	}

	private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> p1, Type p2, Type p3, ImporterFunc p4)
	{
		if (!p1.ContainsKey(p2))
		{
			p1.Add(p2, new Dictionary<Type, ImporterFunc>());
		}
		p1.get_Item(p2).set_Item(p3, p4);
	}

	private static void WriteValue(object p1, JsonWriter p2, bool p3, int p4)
	{
		if (p4 > max_nesting_depth)
		{
			throw new JsonException($"Max allowed object depth reached while trying to export from type {p1.GetType()}");
		}
		if (p1 == null)
		{
			p2.Write(null);
			return;
		}
		if (p1 is IJsonWrapper)
		{
			if (p3)
			{
				p2.TextWriter.Write(((IJsonWrapper)p1).ToJson());
			}
			else
			{
				((IJsonWrapper)p1).ToJson(p2);
			}
			return;
		}
		if (p1 is string)
		{
			p2.Write((string)p1);
			return;
		}
		if (p1 is double)
		{
			p2.Write((double)p1);
			return;
		}
		if (p1 is int)
		{
			p2.Write((int)p1);
			return;
		}
		if (p1 is bool)
		{
			p2.Write((bool)p1);
			return;
		}
		if (p1 is long)
		{
			p2.Write((long)p1);
			return;
		}
		if (p1 is Array)
		{
			p2.WriteArrayStart();
			foreach (object item in (Array)p1)
			{
				WriteValue(item, p2, p3, p4 + 1);
			}
			p2.WriteArrayEnd();
			return;
		}
		if (p1 is IList)
		{
			p2.WriteArrayStart();
			foreach (object item2 in (IList)p1)
			{
				WriteValue(item2, p2, p3, p4 + 1);
			}
			p2.WriteArrayEnd();
			return;
		}
		if (p1 is IDictionary)
		{
			p2.WriteObjectStart();
			foreach (DictionaryEntry item3 in (IDictionary)p1)
			{
				p2.WritePropertyName((string)item3.Key);
				WriteValue(item3.Value, p2, p3, p4 + 1);
			}
			p2.WriteObjectEnd();
			return;
		}
		Type type = p1.GetType();
		if (custom_exporters_table.ContainsKey(type))
		{
			custom_exporters_table.get_Item(type)(p1, p2);
			return;
		}
		if (base_exporters_table.ContainsKey(type))
		{
			base_exporters_table.get_Item(type)(p1, p2);
			return;
		}
		if (p1 is Enum)
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			if (underlyingType == typeof(long) || underlyingType == typeof(uint) || underlyingType == typeof(ulong))
			{
				p2.Write((ulong)p1);
			}
			else
			{
				p2.Write((int)p1);
			}
			return;
		}
		AddTypeProperties(type);
		IList<PropertyMetadata> list = type_properties.get_Item(type);
		p2.WriteObjectStart();
		foreach (PropertyMetadata item4 in list)
		{
			if (item4.IsField)
			{
				p2.WritePropertyName(item4.Info.Name);
				WriteValue(((FieldInfo)item4.Info).GetValue(p1), p2, p3, p4 + 1);
				continue;
			}
			PropertyInfo propertyInfo = (PropertyInfo)item4.Info;
			if (propertyInfo.CanRead)
			{
				p2.WritePropertyName(item4.Info.Name);
				WriteValue(propertyInfo.GetValue(p1, null), p2, p3, p4 + 1);
			}
		}
		p2.WriteObjectEnd();
	}

	public static string ToJson(object p1)
	{
		lock (static_writer_lock)
		{
			static_writer.Reset();
			WriteValue(p1, static_writer, p3: true, 0);
			return static_writer.ToString();
		}
	}

	public static void ToJson(object p1, JsonWriter p2)
	{
		WriteValue(p1, p2, p3: false, 0);
	}

	public static JsonData ToObject(JsonReader p1)
	{
		return (JsonData)ToWrapper(() => new JsonData(), p1);
	}

	public static JsonData ToObject(TextReader p1)
	{
		JsonReader p2 = new JsonReader(p1);
		return (JsonData)ToWrapper(() => new JsonData(), p2);
	}

	public static JsonData ToObject(string p1)
	{
		return (JsonData)ToWrapper(() => new JsonData(), p1);
	}

	public static T ToObject<T>(JsonReader p1)
	{
		return (T)ReadValue(typeof(T), p1);
	}

	public static T ToObject<T>(TextReader p1)
	{
		JsonReader p2 = new JsonReader(p1);
		return (T)ReadValue(typeof(T), p2);
	}

	public static T ToObject<T>(string p1)
	{
		JsonReader p2 = new JsonReader(p1);
		return (T)ReadValue(typeof(T), p2);
	}

	public static IJsonWrapper ToWrapper(WrapperFactory p1, JsonReader p2)
	{
		return ReadValue(p1, p2);
	}

	public static IJsonWrapper ToWrapper(WrapperFactory p1, string p2)
	{
		JsonReader p3 = new JsonReader(p2);
		return ReadValue(p1, p3);
	}

	public static void RegisterExporter<T>(ExporterFunc<T> p1)
	{
		ExporterFunc value = (object obj, JsonWriter p2) =>
		{
			p1((T)obj, p2);
		};
		custom_exporters_table.set_Item(typeof(T), value);
	}

	public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> p1)
	{
		ImporterFunc p2 = (object obj) => p1((TJson)obj);
		RegisterImporter(custom_importers_table, typeof(TJson), typeof(TValue), p2);
	}

	public static void UnregisterExporters()
	{
		custom_exporters_table.Clear();
	}

	public static void UnregisterImporters()
	{
		custom_importers_table.Clear();
	}
}
