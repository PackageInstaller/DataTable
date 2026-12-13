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

	private static void AddArrayMetadata(Type _1)
	{
		if (array_metadata.ContainsKey(_1))
		{
			return;
		}
		ArrayMetadata value = new ArrayMetadata
		{
			IsArray = _1.IsArray
		};
		if (_1.GetInterface("System.Collections.IList") != null)
		{
			value.IsList = true;
		}
		PropertyInfo[] properties = _1.GetProperties();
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
				array_metadata.Add(_1, value);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	private static void AddObjectMetadata(Type _1)
	{
		if (object_metadata.ContainsKey(_1))
		{
			return;
		}
		ObjectMetadata value = default;
		if (_1.GetInterface("System.Collections.IDictionary") != null)
		{
			value.IsDictionary = true;
		}
		value.Properties = new Dictionary<string, PropertyMetadata>();
		PropertyInfo[] properties = _1.GetProperties();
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
		FieldInfo[] fields = _1.GetFields();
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
				object_metadata.Add(_1, value);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	private static void AddTypeProperties(Type _1)
	{
		if (type_properties.ContainsKey(_1))
		{
			return;
		}
		IList<PropertyMetadata> list = new List<PropertyMetadata>();
		PropertyInfo[] properties = _1.GetProperties();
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
		FieldInfo[] fields = _1.GetFields();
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
				type_properties.Add(_1, list);
			}
			catch (ArgumentException)
			{
			}
		}
	}

	private static MethodInfo GetConvOp(Type _1, Type _1)
	{
		lock (conv_ops_lock)
		{
			if (!conv_ops.ContainsKey(_1))
			{
				conv_ops.Add(_1, new Dictionary<Type, MethodInfo>());
			}
		}
		if (conv_ops.get_Item(_1).ContainsKey(_1))
		{
			return conv_ops.get_Item(_1).get_Item(_1);
		}
		MethodInfo method = _1.GetMethod("op_Implicit", new Type[1] { _1 });
		lock (conv_ops_lock)
		{
			try
			{
				conv_ops.get_Item(_1).Add(_1, method);
				return method;
			}
			catch (ArgumentException)
			{
				return conv_ops.get_Item(_1).get_Item(_1);
			}
		}
	}

	private static object ReadValue(Type _1, JsonReader _1)
	{
		_1.Read();
		if (_1.Token == JsonToken.ArrayEnd)
		{
			return null;
		}
		if (_1.Token == JsonToken.Null)
		{
			if (!_1.IsClass)
			{
				throw new JsonException($"Can't assign null to an instance of type {_1}");
			}
			return null;
		}
		if (_1.Token == JsonToken.Double || _1.Token == JsonToken.Int || _1.Token == JsonToken.Long || _1.Token == JsonToken.String || _1.Token == JsonToken.Boolean)
		{
			Type type = _1.Value.GetType();
			if (_1.IsAssignableFrom(type))
			{
				return _1.Value;
			}
			if (custom_importers_table.ContainsKey(type) && custom_importers_table.get_Item(type).ContainsKey(_1))
			{
				return custom_importers_table.get_Item(type).get_Item(_1)(_1.Value);
			}
			if (base_importers_table.ContainsKey(type) && base_importers_table.get_Item(type).ContainsKey(_1))
			{
				return base_importers_table.get_Item(type).get_Item(_1)(_1.Value);
			}
			if (_1.IsEnum)
			{
				return Enum.ToObject(_1, _1.Value);
			}
			MethodInfo convOp = GetConvOp(_1, type);
			if (convOp != null)
			{
				return convOp.Invoke(null, new object[1] { _1.Value });
			}
			throw new JsonException($"Can't assign value '{_1.Value}' (type {type}) to type {_1}");
		}
		object obj = null;
		if (_1.Token == JsonToken.ArrayStart)
		{
			AddArrayMetadata(_1);
			ArrayMetadata arrayMetadata = array_metadata.get_Item(_1);
			if (!arrayMetadata.IsArray && !arrayMetadata.IsList)
			{
				throw new JsonException($"Type {_1} can't act as an array");
			}
			IList list;
			Type elementType;
			if (!arrayMetadata.IsArray)
			{
				list = (IList)Activator.CreateInstance(_1);
				elementType = arrayMetadata.ElementType;
			}
			else
			{
				list = new ArrayList();
				elementType = _1.GetElementType();
			}
			while (true)
			{
				object value = ReadValue(elementType, _1);
				if (_1.Token == JsonToken.ArrayEnd)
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
		else if (_1.Token == JsonToken.ObjectStart)
		{
			AddObjectMetadata(_1);
			ObjectMetadata objectMetadata = object_metadata.get_Item(_1);
			obj = Activator.CreateInstance(_1);
			while (true)
			{
				_1.Read();
				if (_1.Token == JsonToken.ObjectEnd)
				{
					break;
				}
				string text = (string)_1.Value;
				if (objectMetadata.Properties.ContainsKey(text))
				{
					PropertyMetadata propertyMetadata = objectMetadata.Properties.get_Item(text);
					if (propertyMetadata.IsField)
					{
						((FieldInfo)propertyMetadata.Info).SetValue(obj, ReadValue(propertyMetadata.Type, _1));
						continue;
					}
					PropertyInfo propertyInfo = (PropertyInfo)propertyMetadata.Info;
					if (propertyInfo.CanWrite)
					{
						propertyInfo.SetValue(obj, ReadValue(propertyMetadata.Type, _1), null);
					}
					else
					{
						ReadValue(propertyMetadata.Type, _1);
					}
				}
				else
				{
					if (!objectMetadata.IsDictionary)
					{
						throw new JsonException($"The type {_1} doesn't have the property '{text}'");
					}
					((IDictionary)obj).Add(text, ReadValue(objectMetadata.ElementType, _1));
				}
			}
		}
		return obj;
	}

	private static IJsonWrapper ReadValue(WrapperFactory _1, JsonReader _1)
	{
		_1.Read();
		if (_1.Token == JsonToken.ArrayEnd || _1.Token == JsonToken.Null)
		{
			return null;
		}
		IJsonWrapper jsonWrapper = _1();
		if (_1.Token == JsonToken.String)
		{
			jsonWrapper.SetString((string)_1.Value);
			return jsonWrapper;
		}
		if (_1.Token == JsonToken.Double)
		{
			jsonWrapper.SetDouble((double)_1.Value);
			return jsonWrapper;
		}
		if (_1.Token == JsonToken.Int)
		{
			jsonWrapper.SetInt((int)_1.Value);
			return jsonWrapper;
		}
		if (_1.Token == JsonToken.Long)
		{
			jsonWrapper.SetLong((long)_1.Value);
			return jsonWrapper;
		}
		if (_1.Token == JsonToken.Boolean)
		{
			jsonWrapper.SetBoolean((bool)_1.Value);
			return jsonWrapper;
		}
		if (_1.Token == JsonToken.ArrayStart)
		{
			jsonWrapper.SetJsonType(JsonType.Array);
			while (true)
			{
				IJsonWrapper value = ReadValue(_1, _1);
				if (_1.Token == JsonToken.ArrayEnd)
				{
					break;
				}
				jsonWrapper.Add(value);
			}
		}
		else if (_1.Token == JsonToken.ObjectStart)
		{
			jsonWrapper.SetJsonType(JsonType.Object);
			while (true)
			{
				_1.Read();
				if (_1.Token == JsonToken.ObjectEnd)
				{
					break;
				}
				string key = (string)_1.Value;
				((IDictionary)jsonWrapper).set_Item((object)key, (object)ReadValue(_1, _1));
			}
		}
		return jsonWrapper;
	}

	private static void RegisterBaseExporters()
	{
		base_exporters_table.set_Item(typeof(byte), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToInt32((byte)obj));
		}));
		base_exporters_table.set_Item(typeof(char), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToString((char)obj));
		}));
		base_exporters_table.set_Item(typeof(DateTime), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToString((DateTime)obj, datetime_format));
		}));
		base_exporters_table.set_Item(typeof(decimal), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write((decimal)obj);
		}));
		base_exporters_table.set_Item(typeof(sbyte), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToInt32((sbyte)obj));
		}));
		base_exporters_table.set_Item(typeof(short), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToInt32((short)obj));
		}));
		base_exporters_table.set_Item(typeof(ushort), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToInt32((ushort)obj));
		}));
		base_exporters_table.set_Item(typeof(uint), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write(Convert.ToUInt64((uint)obj));
		}));
		base_exporters_table.set_Item(typeof(ulong), (ExporterFunc)((object obj, JsonWriter jsonWriter) =>
		{
			jsonWriter.Write((ulong)obj);
		}));
	}

	private static void RegisterBaseImporters()
	{
		ImporterFunc importerFunc = (object obj) => Convert.ToByte((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(byte), importerFunc);
		importerFunc = (object obj) => Convert.ToUInt64((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(ulong), importerFunc);
		importerFunc = (object obj) => Convert.ToSByte((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(sbyte), importerFunc);
		importerFunc = (object obj) => Convert.ToInt16((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(short), importerFunc);
		importerFunc = (object obj) => Convert.ToUInt16((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(ushort), importerFunc);
		importerFunc = (object obj) => Convert.ToUInt32((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(uint), importerFunc);
		importerFunc = (object obj) => Convert.ToSingle((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(float), importerFunc);
		importerFunc = (object obj) => Convert.ToDouble((int)obj);
		RegisterImporter(base_importers_table, typeof(int), typeof(double), importerFunc);
		importerFunc = (object obj) => Convert.ToDecimal((double)obj);
		RegisterImporter(base_importers_table, typeof(double), typeof(decimal), importerFunc);
		importerFunc = (object obj) => Convert.ToUInt32((long)obj);
		RegisterImporter(base_importers_table, typeof(long), typeof(uint), importerFunc);
		importerFunc = (object obj) => Convert.ToChar((string)obj);
		RegisterImporter(base_importers_table, typeof(string), typeof(char), importerFunc);
		importerFunc = (object obj) => Convert.ToDateTime((string)obj, datetime_format);
		RegisterImporter(base_importers_table, typeof(string), typeof(DateTime), importerFunc);
	}

	private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> _1, Type _1, Type _1, ImporterFunc _1)
	{
		if (!_1.ContainsKey(_1))
		{
			_1.Add(_1, new Dictionary<Type, ImporterFunc>());
		}
		_1.get_Item(_1).set_Item(_1, _1);
	}

	private static void WriteValue(object _1, JsonWriter _1, bool _1, int _1)
	{
		if (_1 > max_nesting_depth)
		{
			throw new JsonException($"Max allowed object depth reached while trying to export from type {_1.GetType()}");
		}
		if (_1 == null)
		{
			_1.Write(null);
			return;
		}
		if (_1 is IJsonWrapper)
		{
			if (_1)
			{
				_1.TextWriter.Write(((IJsonWrapper)_1).ToJson());
			}
			else
			{
				((IJsonWrapper)_1).ToJson(_1);
			}
			return;
		}
		if (_1 is string)
		{
			_1.Write((string)_1);
			return;
		}
		if (_1 is double)
		{
			_1.Write((double)_1);
			return;
		}
		if (_1 is int)
		{
			_1.Write((int)_1);
			return;
		}
		if (_1 is bool)
		{
			_1.Write((bool)_1);
			return;
		}
		if (_1 is long)
		{
			_1.Write((long)_1);
			return;
		}
		if (_1 is Array)
		{
			_1.WriteArrayStart();
			foreach (object item in (Array)_1)
			{
				WriteValue(item, _1, _1, _1 + 1);
			}
			_1.WriteArrayEnd();
			return;
		}
		if (_1 is IList)
		{
			_1.WriteArrayStart();
			foreach (object item2 in (IList)_1)
			{
				WriteValue(item2, _1, _1, _1 + 1);
			}
			_1.WriteArrayEnd();
			return;
		}
		if (_1 is IDictionary)
		{
			_1.WriteObjectStart();
			foreach (DictionaryEntry item3 in (IDictionary)_1)
			{
				_1.WritePropertyName((string)item3.Key);
				WriteValue(item3.Value, _1, _1, _1 + 1);
			}
			_1.WriteObjectEnd();
			return;
		}
		Type type = _1.GetType();
		if (custom_exporters_table.ContainsKey(type))
		{
			custom_exporters_table.get_Item(type)(_1, _1);
			return;
		}
		if (base_exporters_table.ContainsKey(type))
		{
			base_exporters_table.get_Item(type)(_1, _1);
			return;
		}
		if (_1 is Enum)
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			if (underlyingType == typeof(long) || underlyingType == typeof(uint) || underlyingType == typeof(ulong))
			{
				_1.Write((ulong)_1);
			}
			else
			{
				_1.Write((int)_1);
			}
			return;
		}
		AddTypeProperties(type);
		IList<PropertyMetadata> list = type_properties.get_Item(type);
		_1.WriteObjectStart();
		foreach (PropertyMetadata item4 in list)
		{
			if (item4.IsField)
			{
				_1.WritePropertyName(item4.Info.Name);
				WriteValue(((FieldInfo)item4.Info).GetValue(_1), _1, _1, _1 + 1);
				continue;
			}
			PropertyInfo propertyInfo = (PropertyInfo)item4.Info;
			if (propertyInfo.CanRead)
			{
				_1.WritePropertyName(item4.Info.Name);
				WriteValue(propertyInfo.GetValue(_1, null), _1, _1, _1 + 1);
			}
		}
		_1.WriteObjectEnd();
	}

	public static string ToJson(object _1)
	{
		lock (static_writer_lock)
		{
			static_writer.Reset();
			WriteValue(_1, static_writer, _1: true, 0);
			return static_writer.ToString();
		}
	}

	public static void ToJson(object _1, JsonWriter _1)
	{
		WriteValue(_1, _1, _1: false, 0);
	}

	public static JsonData ToObject(JsonReader _1)
	{
		return (JsonData)ToWrapper(() => new JsonData(), _1);
	}

	public static JsonData ToObject(TextReader _1)
	{
		JsonReader jsonReader = new JsonReader(_1);
		return (JsonData)ToWrapper(() => new JsonData(), jsonReader);
	}

	public static JsonData ToObject(string _1)
	{
		return (JsonData)ToWrapper(() => new JsonData(), _1);
	}

	public static T ToObject<T>(JsonReader _1)
	{
		return (T)ReadValue(typeof(T), _1);
	}

	public static T ToObject<T>(TextReader _1)
	{
		JsonReader jsonReader = new JsonReader(_1);
		return (T)ReadValue(typeof(T), jsonReader);
	}

	public static T ToObject<T>(string _1)
	{
		JsonReader jsonReader = new JsonReader(_1);
		return (T)ReadValue(typeof(T), jsonReader);
	}

	public static IJsonWrapper ToWrapper(WrapperFactory _1, JsonReader _1)
	{
		return ReadValue(_1, _1);
	}

	public static IJsonWrapper ToWrapper(WrapperFactory _1, string _1)
	{
		JsonReader jsonReader = new JsonReader(_1);
		return ReadValue(_1, jsonReader);
	}

	public static void RegisterExporter<T>(ExporterFunc<T> _1)
	{
		ExporterFunc value = (object obj, JsonWriter jsonWriter) =>
		{
			_1((T)obj, jsonWriter);
		};
		custom_exporters_table.set_Item(typeof(T), value);
	}

	public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> _1)
	{
		ImporterFunc importerFunc = (object obj) => _1((TJson)obj);
		RegisterImporter(custom_importers_table, typeof(TJson), typeof(TValue), importerFunc);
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
