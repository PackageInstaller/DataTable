using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class SType
{
	public const byte NULL = 0;

	public const byte BOOLEAN = 16;

	public const byte BYTE = 32;

	public const byte UBYTE = 48;

	public const byte SHORT = 64;

	public const byte USHORT = 80;

	public const byte INT = 96;

	public const byte UINT = 112;

	public const byte FLOAT = 128;

	public const byte DOUBLE = 144;

	public const byte LONG = 160;

	public const byte STRING = 176;

	public const byte BYTES = 192;

	public const byte MAP = 208;

	public const byte LIST = 224;

	public const byte POD = 240;

	private static Dictionary<string, string> GetTypeMap()
	{
		return new Dictionary<string, string>
		{
			{ "boolean", "bool" },
			{ "byte", "sbyte" },
			{ "ubyte", "byte" },
			{ "short", "short" },
			{ "ushort", "ushort" },
			{ "int", "int" },
			{ "uint", "uint" },
			{ "float", "float" },
			{ "double", "double" },
			{ "long", "long" },
			{ "string", "string" },
			{ "bytes", "byte[]" }
		};
	}

	public static string CodeGenSOutputStream()
	{
		string text = "";
		string text2 = "\n                public void Write_map_{k}_{v}(Dictionary<{K}, {V}> value)\n                {\n                    if (value == null)\n                    {\n                        _buffer.WriteNull();\n                        return;\n                    }\n                    _buffer.WriteSize((uint)value.Count, SType.MAP);\n                    if (value.Count > 0)\n                    {\n                        foreach (KeyValuePair<{K}, {V}> entry in value)\n                        {\n                            _buffer.Write_{k}(entry.Key);\n                            _buffer.Write_{v}(entry.Value);\n                        }\n                    }\n                }\n                ";
		foreach (KeyValuePair<string, string> item in GetTypeMap())
		{
			foreach (KeyValuePair<string, string> item2 in GetTypeMap())
			{
				string text3 = text2;
				text3 = text3.Replace("{k}", item.Key);
				text3 = text3.Replace("{v}", item2.Key);
				text3 = text3.Replace("{K}", item.Value);
				text3 = text3.Replace("{V}", item2.Value);
				text += text3;
			}
		}
		string text4 = "\n                public void Write_map_{t}_pod<V>(Dictionary<{T}, V> map) where V : IPOD\n                {\n                    if (map == null)\n                    {\n                        _buffer.WriteNull();\n                        return;\n                    }\n                    _buffer.WriteSize((uint)map.Count, SType.MAP);\n                    if (map.Count > 0)\n                    {\n                        foreach (KeyValuePair<{T}, V> entry in map)\n                        {\n                            _buffer.Write_{t}(entry.Key);\n                            Write_pod(entry.Value);\n                        }\n                    }\n                }\n                ";
		foreach (KeyValuePair<string, string> item3 in GetTypeMap())
		{
			string text5 = text4;
			text5 = text5.Replace("{t}", item3.Key);
			text5 = text5.Replace("{T}", item3.Value);
			text += text5;
		}
		string text6 = "\n                public void Write_map_pod_{t}<K>(Dictionary<K, {T}> map) where K : IPOD\n                {\n                    if (map == null)\n                    {\n                        _buffer.WriteNull();\n                        return;\n                    }\n                    _buffer.WriteSize((uint)map.Count, SType.MAP);\n                    if (map.Count > 0)\n                    {\n                        foreach (KeyValuePair<K, {T}> entry in map)\n                        {\n                            Write_pod(entry.Key);\n                            _buffer.Write_{t}(entry.Value);\n                        }\n                    }\n                }\n                ";
		foreach (KeyValuePair<string, string> item4 in GetTypeMap())
		{
			string text7 = text6;
			text7 = text7.Replace("{t}", item4.Key);
			text7 = text7.Replace("{T}", item4.Value);
			text += text7;
		}
		string text8 = "\n                public void Write_list_{t}(List<{T}> value)\n                {\n                    if (value == null)\n                    {\n                        _buffer.WriteNull();\n                        return;\n                    }\n                    _buffer.WriteSize((uint)value.Count, SType.LIST);\n                    if (value.Count > 0)\n                    {\n                        foreach ({T} v in value)\n                        {\n                            _buffer.Write_{t}(v);\n                        }\n                    }\n                }\n                ";
		foreach (KeyValuePair<string, string> item5 in GetTypeMap())
		{
			string text9 = text8;
			text9 = text9.Replace("{t}", item5.Key);
			text9 = text9.Replace("{T}", item5.Value);
			text += text9;
		}
		return text;
	}

	public static string CodeGenSInputStream()
	{
		string text = "";
		string text2 = "\n                public Dictionary<{K}, {V}> Read_map_{k}_{v}()\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n\n                    if ((byte)(identity & 0xf0) != SType.MAP)\n                    {\n                        throw new Exception(\"can't convert to map\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    Dictionary<{K}, {V}> map = new Dictionary<{K}, {V}>((int)length);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        map.Add(_buffer.Read_{k}(), _buffer.Read_{v}());\n                    }\n                    return map;\n                }\n                ";
		foreach (KeyValuePair<string, string> item in GetTypeMap())
		{
			foreach (KeyValuePair<string, string> item2 in GetTypeMap())
			{
				string text3 = text2;
				text3 = text3.Replace("{k}", item.Key);
				text3 = text3.Replace("{v}", item2.Key);
				text3 = text3.Replace("{K}", item.Value);
				text3 = text3.Replace("{V}", item2.Value);
				text += text3;
			}
		}
		string text4 = "\n                public Dictionary<{K}, {V}> Read_map_{k}_{v}(Dictionary<{K}, {V}> map)\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n\n                    if ((byte)(identity & 0xf0) != SType.MAP)\n                    {\n                        throw new Exception(\"can't convert to map\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        map.Add(_buffer.Read_{k}(), _buffer.Read_{v}());\n                    }\n                    return map;\n                }\n                ";
		foreach (KeyValuePair<string, string> item3 in GetTypeMap())
		{
			foreach (KeyValuePair<string, string> item4 in GetTypeMap())
			{
				string text5 = text4;
				text5 = text5.Replace("{k}", item3.Key);
				text5 = text5.Replace("{v}", item4.Key);
				text5 = text5.Replace("{K}", item3.Value);
				text5 = text5.Replace("{V}", item4.Value);
				text += text5;
			}
		}
		string text6 = "\n                public List<{T}> Read_list_{t}()\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n                    if ((byte)(identity & 0xf0) != SType.LIST)\n                    {\n                        throw new Exception(\"can't convert to list\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    List<{T}> list = new List<{T}>((int)length);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        list.Add(_buffer.Read_{t}());\n                    }\n                    return list;\n                }\n                ";
		foreach (KeyValuePair<string, string> item5 in GetTypeMap())
		{
			string text7 = text6;
			text7 = text7.Replace("{t}", item5.Key);
			text7 = text7.Replace("{T}", item5.Value);
			text += text7;
		}
		string text8 = "\n                public List<{T}> Read_list_{t}(List<{T}> list)\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n                    if ((byte)(identity & 0xf0) != SType.LIST)\n                    {\n                        throw new Exception(\"can't convert to list\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        list.Add(_buffer.Read_{t}());\n                    }\n                    return list;\n                }\n                ";
		foreach (KeyValuePair<string, string> item6 in GetTypeMap())
		{
			string text9 = text8;
			text9 = text9.Replace("{t}", item6.Key);
			text9 = text9.Replace("{T}", item6.Value);
			text += text9;
		}
		string text10 = "\n                public Dictionary<{T}, V> Read_map_{t}_pod<V>(Func<V> factory) where V : IPOD\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n                    if ((byte)(identity & 0xf0) != SType.MAP)\n                    {\n                        throw new Exception(\"can't convert to map\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    Dictionary<{T}, V> map = new Dictionary<{T}, V>((int)length);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        map.Add(_buffer.Read_{t}(), Read_pod<V>(factory));\n                    }\n                    return map;\n                }\n                ";
		foreach (KeyValuePair<string, string> item7 in GetTypeMap())
		{
			string text11 = text10;
			text11 = text11.Replace("{t}", item7.Key);
			text11 = text11.Replace("{T}", item7.Value);
			text += text11;
		}
		string text12 = "\n                public Dictionary<{T}, V> Read_map_{t}_pod<V>(Dictionary<{T}, V> map, Func<V> factory) where V : IPOD\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n                    if ((byte)(identity & 0xf0) != SType.MAP)\n                    {\n                        throw new Exception(\"can't convert to map\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        map.Add(_buffer.Read_{t}(), Read_pod<V>(factory));\n                    }\n                    return map;\n                }\n                ";
		foreach (KeyValuePair<string, string> item8 in GetTypeMap())
		{
			string text13 = text12;
			text13 = text13.Replace("{t}", item8.Key);
			text13 = text13.Replace("{T}", item8.Value);
			text += text13;
		}
		string text14 = "\n                public Dictionary<K, {T}> Read_map_pod_{t}<K>(Func<K> factory) where K : IPOD\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n                    if ((byte)(identity & 0xf0) != SType.MAP)\n                    {\n                        throw new Exception(\"can't convert to map\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    Dictionary<K, {T}> map = new Dictionary<K, {T}>((int)length);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        map.Add(Read_pod<K>(factory), _buffer.Read_{t}());\n                    }\n                    return map;\n                }\n                ";
		foreach (KeyValuePair<string, string> item9 in GetTypeMap())
		{
			string text15 = text14;
			text15 = text15.Replace("{t}", item9.Key);
			text15 = text15.Replace("{T}", item9.Value);
			text += text15;
		}
		string text16 = "\n                public Dictionary<K, {T}> Read_map_pod_{t}<K>(Dictionary<K, {T}> map, Func<K> factory) where K : IPOD\n                {\n                    byte identity = _buffer.Read();\n                    if (identity == SType.NULL)\n                    {\n                        return null;\n                    }\n                    if ((byte)(identity & 0xf0) != SType.MAP)\n                    {\n                        throw new Exception(\"can't convert to map\");\n                    }\n                    uint length = _buffer.ReadSize(identity);\n                    for (uint i = 0; i < length; i++)\n                    {\n                        map.Add(Read_pod<K>(factory), _buffer.Read_{t}());\n                    }\n                    return map;\n                }\n                ";
		foreach (KeyValuePair<string, string> item10 in GetTypeMap())
		{
			string text17 = text16;
			text17 = text17.Replace("{t}", item10.Key);
			text17 = text17.Replace("{T}", item10.Value);
			text += text17;
		}
		return text;
	}
}
