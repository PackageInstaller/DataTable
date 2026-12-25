using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using SimpleJson.Reflection;

namespace SimpleJson;

[GeneratedCode("simple-json", "1.0.0")]
public static class SimpleJson
{
	private const int TOKEN_NONE = 0;

	private const int TOKEN_CURLY_OPEN = 1;

	private const int TOKEN_CURLY_CLOSE = 2;

	private const int TOKEN_SQUARED_OPEN = 3;

	private const int TOKEN_SQUARED_CLOSE = 4;

	private const int TOKEN_COLON = 5;

	private const int TOKEN_COMMA = 6;

	private const int TOKEN_STRING = 7;

	private const int TOKEN_NUMBER = 8;

	private const int TOKEN_TRUE = 9;

	private const int TOKEN_FALSE = 10;

	private const int TOKEN_NULL = 11;

	private const int BUILDER_CAPACITY = 2000;

	private static readonly char[] EscapeTable;

	private static readonly char[] EscapeCharacters;

	private static IJsonSerializerStrategy _currentJsonSerializerStrategy;

	private static PocoJsonSerializerStrategy _pocoJsonSerializerStrategy;

	public static IJsonSerializerStrategy CurrentJsonSerializerStrategy
	{
		get
		{
			return _currentJsonSerializerStrategy ?? (_currentJsonSerializerStrategy = PocoJsonSerializerStrategy);
		}
		set
		{
			_currentJsonSerializerStrategy = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static PocoJsonSerializerStrategy PocoJsonSerializerStrategy => _pocoJsonSerializerStrategy ?? (_pocoJsonSerializerStrategy = new PocoJsonSerializerStrategy());

	static SimpleJson()
	{
		EscapeCharacters = new char[7] { '"', '\\', '\b', '\f', '\n', '\r', '\t' };
		EscapeTable = new char[93];
		EscapeTable[34] = '"';
		EscapeTable[92] = '\\';
		EscapeTable[8] = 'b';
		EscapeTable[12] = 'f';
		EscapeTable[10] = 'n';
		EscapeTable[13] = 'r';
		EscapeTable[9] = 't';
	}

	public static object DeserializeObject(string p1)
	{
		if (TryDeserializeObject(p1, out var p2))
		{
			return p2;
		}
		throw new SerializationException("Invalid JSON string");
	}

	public static bool TryDeserializeObject(string p1, out object p2)
	{
		bool p3 = true;
		if (p1 != null)
		{
			char[] p4 = p1.ToCharArray();
			int p5 = 0;
			p2 = ParseValue(p4, ref p5, ref p3);
		}
		else
		{
			p2 = null;
		}
		return p3;
	}

	public static object DeserializeObject(string p1, Type p2, IJsonSerializerStrategy p3)
	{
		object obj = DeserializeObject(p1);
		if (!(p2 == null) && (obj == null || !ReflectionUtils.IsAssignableFrom(obj.GetType(), p2)))
		{
			return (p3 ?? CurrentJsonSerializerStrategy).DeserializeObject(obj, p2);
		}
		return obj;
	}

	public static object DeserializeObject(string p1, Type p2)
	{
		return DeserializeObject(p1, p2, null);
	}

	public static T DeserializeObject<T>(string p1, IJsonSerializerStrategy p2)
	{
		return (T)DeserializeObject(p1, typeof(T), p2);
	}

	public static T DeserializeObject<T>(string p1)
	{
		return (T)DeserializeObject(p1, typeof(T), null);
	}

	public static string SerializeObject(object p1, IJsonSerializerStrategy p2)
	{
		StringBuilder stringBuilder = new StringBuilder(2000);
		if (!SerializeValue(p2, p1, stringBuilder))
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	public static string SerializeObject(object p1)
	{
		return SerializeObject(p1, CurrentJsonSerializerStrategy);
	}

	public static string EscapeToJavascriptString(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return p1;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		while (num < p1.Length)
		{
			char c = p1.get_Chars(num++);
			if (c == '\\')
			{
				if (p1.Length - num >= 2)
				{
					switch (p1.get_Chars(num))
					{
					case '\\':
						stringBuilder.Append('\\');
						num++;
						break;
					case '"':
						stringBuilder.Append("\"");
						num++;
						break;
					case 't':
						stringBuilder.Append('\t');
						num++;
						break;
					case 'b':
						stringBuilder.Append('\b');
						num++;
						break;
					case 'n':
						stringBuilder.Append('\n');
						num++;
						break;
					case 'r':
						stringBuilder.Append('\r');
						num++;
						break;
					}
				}
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static IDictionary<string, object> ParseObject(char[] p1, ref int p2, ref bool p3)
	{
		IDictionary<string, object> dictionary = new JsonObject();
		NextToken(p1, ref p2);
		bool flag = false;
		while (!flag)
		{
			switch (LookAhead(p1, p2))
			{
			case 0:
				p3 = false;
				return null;
			case 6:
				NextToken(p1, ref p2);
				continue;
			case 2:
				NextToken(p1, ref p2);
				return dictionary;
			}
			string key = ParseString(p1, ref p2, ref p3);
			if (!p3)
			{
				p3 = false;
				return null;
			}
			int num = NextToken(p1, ref p2);
			if (num != 5)
			{
				p3 = false;
				return null;
			}
			object value = ParseValue(p1, ref p2, ref p3);
			if (!p3)
			{
				p3 = false;
				return null;
			}
			dictionary.set_Item(key, value);
		}
		return dictionary;
	}

	private static JsonArray ParseArray(char[] p1, ref int p2, ref bool p3)
	{
		JsonArray jsonArray = new JsonArray();
		NextToken(p1, ref p2);
		bool flag = false;
		while (!flag)
		{
			switch (LookAhead(p1, p2))
			{
			case 0:
				p3 = false;
				return null;
			case 6:
				NextToken(p1, ref p2);
				continue;
			case 4:
				break;
			default:
			{
				object item = ParseValue(p1, ref p2, ref p3);
				if (!p3)
				{
					return null;
				}
				jsonArray.Add(item);
				continue;
			}
			}
			NextToken(p1, ref p2);
			break;
		}
		return jsonArray;
	}

	private static object ParseValue(char[] p1, ref int p2, ref bool p3)
	{
		switch (LookAhead(p1, p2))
		{
		case 7:
			return ParseString(p1, ref p2, ref p3);
		case 8:
			return ParseNumber(p1, ref p2, ref p3);
		case 1:
			return ParseObject(p1, ref p2, ref p3);
		case 3:
			return ParseArray(p1, ref p2, ref p3);
		case 9:
			NextToken(p1, ref p2);
			return true;
		case 10:
			NextToken(p1, ref p2);
			return false;
		case 11:
			NextToken(p1, ref p2);
			return null;
		default:
			p3 = false;
			return null;
		}
	}

	private static string ParseString(char[] p1, ref int p2, ref bool p3)
	{
		StringBuilder stringBuilder = new StringBuilder(2000);
		EatWhitespace(p1, ref p2);
		char c = p1[p2++];
		bool flag = false;
		while (!flag && p2 != p1.Length)
		{
			c = p1[p2++];
			switch (c)
			{
			case '"':
				flag = true;
				break;
			case '\\':
			{
				if (p2 == p1.Length)
				{
					break;
				}
				switch (p1[p2++])
				{
				case '"':
					stringBuilder.Append('"');
					continue;
				case '\\':
					stringBuilder.Append('\\');
					continue;
				case '/':
					stringBuilder.Append('/');
					continue;
				case 'b':
					stringBuilder.Append('\b');
					continue;
				case 'f':
					stringBuilder.Append('\f');
					continue;
				case 'n':
					stringBuilder.Append('\n');
					continue;
				case 'r':
					stringBuilder.Append('\r');
					continue;
				case 't':
					stringBuilder.Append('\t');
					continue;
				case 'u':
					break;
				default:
					continue;
				}
				if (p1.Length - p2 < 4)
				{
					break;
				}
				if (!(p3 = uint.TryParse(new string(p1, p2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result)))
				{
					return "";
				}
				if (55296 <= result && result <= 56319)
				{
					p2 += 4;
					if (p1.Length - p2 < 6 || !(new string(p1, p2, 2) == "\\u") || !uint.TryParse(new string(p1, p2 + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2) || 56320 > result2 || result2 > 57343)
					{
						p3 = false;
						return "";
					}
					stringBuilder.Append((char)result);
					stringBuilder.Append((char)result2);
					p2 += 6;
				}
				else
				{
					stringBuilder.Append(ConvertFromUtf32((int)result));
					p2 += 4;
				}
				continue;
			}
			default:
				stringBuilder.Append(c);
				continue;
			}
			break;
		}
		if (!flag)
		{
			p3 = false;
			return null;
		}
		return stringBuilder.ToString();
	}

	private static string ConvertFromUtf32(int p1)
	{
		if (p1 < 0 || p1 > 1114111)
		{
			throw new ArgumentOutOfRangeException("utf32", "The argument must be from 0 to 0x10FFFF.");
		}
		if (55296 <= p1 && p1 <= 57343)
		{
			throw new ArgumentOutOfRangeException("utf32", "The argument must not be in surrogate pair range.");
		}
		if (p1 < 65536)
		{
			return new string((char)p1, 1);
		}
		p1 -= 65536;
		return new string(new char[2]
		{
			(char)((p1 >> 10) + 55296),
			(char)(p1 % 1024 + 56320)
		});
	}

	private static object ParseNumber(char[] p1, ref int p2, ref bool p3)
	{
		EatWhitespace(p1, ref p2);
		int lastIndexOfNumber = GetLastIndexOfNumber(p1, p2);
		int length = lastIndexOfNumber - p2 + 1;
		string text = new string(p1, p2, length);
		object result2;
		if (text.IndexOf(".", StringComparison.OrdinalIgnoreCase) != -1 || text.IndexOf("e", StringComparison.OrdinalIgnoreCase) != -1)
		{
			p3 = double.TryParse(new string(p1, p2, length), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
			result2 = result;
		}
		else
		{
			p3 = long.TryParse(new string(p1, p2, length), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3);
			result2 = result3;
		}
		p2 = lastIndexOfNumber + 1;
		return result2;
	}

	private static int GetLastIndexOfNumber(char[] p1, int p2)
	{
		int i;
		for (i = p2; i < p1.Length && "0123456789+-.eE".IndexOf(p1[i]) != -1; i++)
		{
		}
		return i - 1;
	}

	private static void EatWhitespace(char[] p1, ref int p2)
	{
		while (p2 < p1.Length && " \t\n\r\b\f".IndexOf(p1[p2]) != -1)
		{
			p2++;
		}
	}

	private static int LookAhead(char[] p1, int p2)
	{
		int p3 = p2;
		return NextToken(p1, ref p3);
	}

	private static int NextToken(char[] p1, ref int p2)
	{
		EatWhitespace(p1, ref p2);
		if (p2 == p1.Length)
		{
			return 0;
		}
		char c = p1[p2];
		p2++;
		switch (c)
		{
		case '{':
			return 1;
		case '}':
			return 2;
		case '[':
			return 3;
		case ']':
			return 4;
		case ',':
			return 6;
		case '"':
			return 7;
		case '-':
		case '0':
		case '1':
		case '2':
		case '3':
		case '4':
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
			return 8;
		case ':':
			return 5;
		default:
		{
			p2--;
			int num = p1.Length - p2;
			if (num >= 5 && p1[p2] == 'f' && p1[p2 + 1] == 'a' && p1[p2 + 2] == 'l' && p1[p2 + 3] == 's' && p1[p2 + 4] == 'e')
			{
				p2 += 5;
				return 10;
			}
			if (num >= 4 && p1[p2] == 't' && p1[p2 + 1] == 'r' && p1[p2 + 2] == 'u' && p1[p2 + 3] == 'e')
			{
				p2 += 4;
				return 9;
			}
			if (num >= 4 && p1[p2] == 'n' && p1[p2 + 1] == 'u' && p1[p2 + 2] == 'l' && p1[p2 + 3] == 'l')
			{
				p2 += 4;
				return 11;
			}
			return 0;
		}
		}
	}

	private static bool SerializeValue(IJsonSerializerStrategy p1, object p2, StringBuilder p3)
	{
		bool flag = true;
		if (p2 is string p4)
		{
			flag = SerializeString(p4, p3);
		}
		else if (p2 is IDictionary<string, object> dictionary)
		{
			flag = SerializeObject(p1, dictionary.Keys, dictionary.Values, p3);
		}
		else if (p2 is IDictionary<string, string> dictionary2)
		{
			flag = SerializeObject(p1, dictionary2.Keys, dictionary2.Values, p3);
		}
		else if (p2 is IEnumerable p5)
		{
			flag = SerializeArray(p1, p5, p3);
		}
		else if (IsNumeric(p2))
		{
			flag = SerializeNumber(p2, p3);
		}
		else if (p2 is bool)
		{
			p3.Append(((bool)p2) ? "true" : "false");
		}
		else if (p2 == null)
		{
			p3.Append("null");
		}
		else
		{
			flag = p1.TrySerializeNonPrimitiveObject(p2, out var p6);
			if (flag)
			{
				SerializeValue(p1, p6, p3);
			}
		}
		return flag;
	}

	private static bool SerializeObject(IJsonSerializerStrategy p1, IEnumerable p2, IEnumerable p3, StringBuilder p4)
	{
		p4.Append("{");
		IEnumerator enumerator = p2.GetEnumerator();
		IEnumerator enumerator2 = p3.GetEnumerator();
		bool flag = true;
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			object current = enumerator.Current;
			object current2 = enumerator2.Current;
			if (!flag)
			{
				p4.Append(",");
			}
			if (current is string p5)
			{
				SerializeString(p5, p4);
			}
			else if (!SerializeValue(p1, current2, p4))
			{
				return false;
			}
			p4.Append(":");
			if (!SerializeValue(p1, current2, p4))
			{
				return false;
			}
			flag = false;
		}
		p4.Append("}");
		return true;
	}

	private static bool SerializeArray(IJsonSerializerStrategy p1, IEnumerable p2, StringBuilder p3)
	{
		p3.Append("[");
		bool flag = true;
		foreach (object item in p2)
		{
			if (!flag)
			{
				p3.Append(",");
			}
			if (!SerializeValue(p1, item, p3))
			{
				return false;
			}
			flag = false;
		}
		p3.Append("]");
		return true;
	}

	private static bool SerializeString(string p1, StringBuilder p2)
	{
		if (p1.IndexOfAny(EscapeCharacters) == -1)
		{
			p2.Append('"');
			p2.Append(p1);
			p2.Append('"');
			return true;
		}
		p2.Append('"');
		int num = 0;
		char[] array = p1.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			char c = array[i];
			if (c >= EscapeTable.Length || EscapeTable[(uint)c] == '\0')
			{
				num++;
				continue;
			}
			if (num > 0)
			{
				p2.Append(array, i - num, num);
				num = 0;
			}
			p2.Append('\\');
			p2.Append(EscapeTable[(uint)c]);
		}
		if (num > 0)
		{
			p2.Append(array, array.Length - num, num);
		}
		p2.Append('"');
		return true;
	}

	private static bool SerializeNumber(object p1, StringBuilder p2)
	{
		if (p1 is long)
		{
			p2.Append(((long)p1).ToString(CultureInfo.InvariantCulture));
		}
		else if (p1 is ulong)
		{
			p2.Append(((ulong)p1).ToString(CultureInfo.InvariantCulture));
		}
		else if (p1 is int)
		{
			p2.Append(((int)p1).ToString(CultureInfo.InvariantCulture));
		}
		else if (p1 is uint)
		{
			p2.Append(((uint)p1).ToString(CultureInfo.InvariantCulture));
		}
		else if (p1 is decimal)
		{
			p2.Append(((decimal)p1).ToString(CultureInfo.InvariantCulture));
		}
		else if (p1 is float)
		{
			p2.Append(((float)p1).ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			p2.Append(Convert.ToDouble(p1, CultureInfo.InvariantCulture).ToString("r", CultureInfo.InvariantCulture));
		}
		return true;
	}

	private static bool IsNumeric(object p1)
	{
		if (p1 is sbyte)
		{
			return true;
		}
		if (p1 is byte)
		{
			return true;
		}
		if (p1 is short)
		{
			return true;
		}
		if (p1 is ushort)
		{
			return true;
		}
		if (p1 is int)
		{
			return true;
		}
		if (p1 is uint)
		{
			return true;
		}
		if (p1 is long)
		{
			return true;
		}
		if (p1 is ulong)
		{
			return true;
		}
		if (p1 is float)
		{
			return true;
		}
		if (p1 is double)
		{
			return true;
		}
		if (p1 is decimal)
		{
			return true;
		}
		return false;
	}
}
