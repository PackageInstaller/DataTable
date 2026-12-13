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

	public static object DeserializeObject(string _1)
	{
		if (TryDeserializeObject(_1, out var _2))
		{
			return _2;
		}
		throw new SerializationException("Invalid JSON string");
	}

	public static bool TryDeserializeObject(string _1, out object _1)
	{
		bool _2 = true;
		if (_1 != null)
		{
			char[] array = _1.ToCharArray();
			int _3 = 0;
			_1 = ParseValue(array, ref _3, ref _2);
		}
		else
		{
			_1 = null;
		}
		return _2;
	}

	public static object DeserializeObject(string _1, Type _1, IJsonSerializerStrategy _1)
	{
		object obj = DeserializeObject(_1);
		if (!(_1 == null) && (obj == null || !ReflectionUtils.IsAssignableFrom(obj.GetType(), _1)))
		{
			return (_1 ?? CurrentJsonSerializerStrategy).DeserializeObject(obj, _1);
		}
		return obj;
	}

	public static object DeserializeObject(string _1, Type _1)
	{
		return DeserializeObject(_1, _1, null);
	}

	public static T DeserializeObject<T>(string _1, IJsonSerializerStrategy _1)
	{
		return (T)DeserializeObject(_1, typeof(T), _1);
	}

	public static T DeserializeObject<T>(string _1)
	{
		return (T)DeserializeObject(_1, typeof(T), null);
	}

	public static string SerializeObject(object _1, IJsonSerializerStrategy _1)
	{
		StringBuilder stringBuilder = new StringBuilder(2000);
		if (!SerializeValue(_1, _1, stringBuilder))
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	public static string SerializeObject(object _1)
	{
		return SerializeObject(_1, CurrentJsonSerializerStrategy);
	}

	public static string EscapeToJavascriptString(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		while (num < _1.Length)
		{
			char c = _1.get_Chars(num++);
			if (c == '\\')
			{
				if (_1.Length - num >= 2)
				{
					switch (_1.get_Chars(num))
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

	private static IDictionary<string, object> ParseObject(char[] _1, ref int _1, ref bool _1)
	{
		IDictionary<string, object> dictionary = new JsonObject();
		NextToken(_1, ref _1);
		bool flag = false;
		while (!flag)
		{
			switch (LookAhead(_1, _1))
			{
			case 0:
				_1 = false;
				return null;
			case 6:
				NextToken(_1, ref _1);
				continue;
			case 2:
				NextToken(_1, ref _1);
				return dictionary;
			}
			string key = ParseString(_1, ref _1, ref _1);
			if (!_1)
			{
				_1 = false;
				return null;
			}
			int num = NextToken(_1, ref _1);
			if (num != 5)
			{
				_1 = false;
				return null;
			}
			object value = ParseValue(_1, ref _1, ref _1);
			if (!_1)
			{
				_1 = false;
				return null;
			}
			dictionary.set_Item(key, value);
		}
		return dictionary;
	}

	private static JsonArray ParseArray(char[] _1, ref int _1, ref bool _1)
	{
		JsonArray jsonArray = new JsonArray();
		NextToken(_1, ref _1);
		bool flag = false;
		while (!flag)
		{
			switch (LookAhead(_1, _1))
			{
			case 0:
				_1 = false;
				return null;
			case 6:
				NextToken(_1, ref _1);
				continue;
			case 4:
				break;
			default:
			{
				object item = ParseValue(_1, ref _1, ref _1);
				if (!_1)
				{
					return null;
				}
				jsonArray.Add(item);
				continue;
			}
			}
			NextToken(_1, ref _1);
			break;
		}
		return jsonArray;
	}

	private static object ParseValue(char[] _1, ref int _1, ref bool _1)
	{
		switch (LookAhead(_1, _1))
		{
		case 7:
			return ParseString(_1, ref _1, ref _1);
		case 8:
			return ParseNumber(_1, ref _1, ref _1);
		case 1:
			return ParseObject(_1, ref _1, ref _1);
		case 3:
			return ParseArray(_1, ref _1, ref _1);
		case 9:
			NextToken(_1, ref _1);
			return true;
		case 10:
			NextToken(_1, ref _1);
			return false;
		case 11:
			NextToken(_1, ref _1);
			return null;
		default:
			_1 = false;
			return null;
		}
	}

	private static string ParseString(char[] _1, ref int _1, ref bool _1)
	{
		StringBuilder stringBuilder = new StringBuilder(2000);
		EatWhitespace(_1, ref _1);
		char c = _1[_1++];
		bool flag = false;
		while (!flag && _1 != _1.Length)
		{
			c = _1[_1++];
			switch (c)
			{
			case '"':
				flag = true;
				break;
			case '\\':
			{
				if (_1 == _1.Length)
				{
					break;
				}
				switch (_1[_1++])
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
				if (_1.Length - _1 < 4)
				{
					break;
				}
				if (!(_1 = uint.TryParse(new string(_1, _1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result)))
				{
					return "";
				}
				if (55296 <= result && result <= 56319)
				{
					_1 += 4;
					if (_1.Length - _1 < 6 || !(new string(_1, _1, 2) == "\\u") || !uint.TryParse(new string(_1, _1 + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2) || 56320 > result2 || result2 > 57343)
					{
						_1 = false;
						return "";
					}
					stringBuilder.Append((char)result);
					stringBuilder.Append((char)result2);
					_1 += 6;
				}
				else
				{
					stringBuilder.Append(ConvertFromUtf32((int)result));
					_1 += 4;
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
			_1 = false;
			return null;
		}
		return stringBuilder.ToString();
	}

	private static string ConvertFromUtf32(int _1)
	{
		if (_1 < 0 || _1 > 1114111)
		{
			throw new ArgumentOutOfRangeException("utf32", "The argument must be from 0 to 0x10FFFF.");
		}
		if (55296 <= _1 && _1 <= 57343)
		{
			throw new ArgumentOutOfRangeException("utf32", "The argument must not be in surrogate pair range.");
		}
		if (_1 < 65536)
		{
			return new string((char)_1, 1);
		}
		_1 -= 65536;
		return new string(new char[2]
		{
			(char)((_1 >> 10) + 55296),
			(char)(_1 % 1024 + 56320)
		});
	}

	private static object ParseNumber(char[] _1, ref int _1, ref bool _1)
	{
		EatWhitespace(_1, ref _1);
		int lastIndexOfNumber = GetLastIndexOfNumber(_1, _1);
		int length = lastIndexOfNumber - _1 + 1;
		string text = new string(_1, _1, length);
		object result2;
		if (text.IndexOf(".", StringComparison.OrdinalIgnoreCase) != -1 || text.IndexOf("e", StringComparison.OrdinalIgnoreCase) != -1)
		{
			_1 = double.TryParse(new string(_1, _1, length), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
			result2 = result;
		}
		else
		{
			_1 = long.TryParse(new string(_1, _1, length), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3);
			result2 = result3;
		}
		_1 = lastIndexOfNumber + 1;
		return result2;
	}

	private static int GetLastIndexOfNumber(char[] _1, int _1)
	{
		int i;
		for (i = _1; i < _1.Length && "0123456789+-.eE".IndexOf(_1[i]) != -1; i++)
		{
		}
		return i - 1;
	}

	private static void EatWhitespace(char[] _1, ref int _1)
	{
		while (_1 < _1.Length && " \t\n\r\b\f".IndexOf(_1[_1]) != -1)
		{
			_1++;
		}
	}

	private static int LookAhead(char[] _1, int _1)
	{
		int _2 = _1;
		return NextToken(_1, ref _2);
	}

	private static int NextToken(char[] _1, ref int _1)
	{
		EatWhitespace(_1, ref _1);
		if (_1 == _1.Length)
		{
			return 0;
		}
		char c = _1[_1];
		_1++;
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
			_1--;
			int num = _1.Length - _1;
			if (num >= 5 && _1[_1] == 'f' && _1[_1 + 1] == 'a' && _1[_1 + 2] == 'l' && _1[_1 + 3] == 's' && _1[_1 + 4] == 'e')
			{
				_1 += 5;
				return 10;
			}
			if (num >= 4 && _1[_1] == 't' && _1[_1 + 1] == 'r' && _1[_1 + 2] == 'u' && _1[_1 + 3] == 'e')
			{
				_1 += 4;
				return 9;
			}
			if (num >= 4 && _1[_1] == 'n' && _1[_1 + 1] == 'u' && _1[_1 + 2] == 'l' && _1[_1 + 3] == 'l')
			{
				_1 += 4;
				return 11;
			}
			return 0;
		}
		}
	}

	private static bool SerializeValue(IJsonSerializerStrategy _1, object _1, StringBuilder _1)
	{
		bool flag = true;
		if (_1 is string text)
		{
			flag = SerializeString(text, _1);
		}
		else if (_1 is IDictionary<string, object> dictionary)
		{
			flag = SerializeObject(_1, dictionary.Keys, dictionary.Values, _1);
		}
		else if (_1 is IDictionary<string, string> dictionary2)
		{
			flag = SerializeObject(_1, dictionary2.Keys, dictionary2.Values, _1);
		}
		else if (_1 is IEnumerable enumerable)
		{
			flag = SerializeArray(_1, enumerable, _1);
		}
		else if (IsNumeric(_1))
		{
			flag = SerializeNumber(_1, _1);
		}
		else if (_1 is bool)
		{
			_1.Append(((bool)_1) ? "true" : "false");
		}
		else if (_1 == null)
		{
			_1.Append("null");
		}
		else
		{
			flag = _1.TrySerializeNonPrimitiveObject(_1, out var _2);
			if (flag)
			{
				SerializeValue(_1, _2, _1);
			}
		}
		return flag;
	}

	private static bool SerializeObject(IJsonSerializerStrategy _1, IEnumerable _1, IEnumerable _1, StringBuilder _1)
	{
		_1.Append("{");
		IEnumerator enumerator = _1.GetEnumerator();
		IEnumerator enumerator2 = _1.GetEnumerator();
		bool flag = true;
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			object current = enumerator.Current;
			object current2 = enumerator2.Current;
			if (!flag)
			{
				_1.Append(",");
			}
			if (current is string text)
			{
				SerializeString(text, _1);
			}
			else if (!SerializeValue(_1, current2, _1))
			{
				return false;
			}
			_1.Append(":");
			if (!SerializeValue(_1, current2, _1))
			{
				return false;
			}
			flag = false;
		}
		_1.Append("}");
		return true;
	}

	private static bool SerializeArray(IJsonSerializerStrategy _1, IEnumerable _1, StringBuilder _1)
	{
		_1.Append("[");
		bool flag = true;
		foreach (object item in _1)
		{
			if (!flag)
			{
				_1.Append(",");
			}
			if (!SerializeValue(_1, item, _1))
			{
				return false;
			}
			flag = false;
		}
		_1.Append("]");
		return true;
	}

	private static bool SerializeString(string _1, StringBuilder _1)
	{
		if (_1.IndexOfAny(EscapeCharacters) == -1)
		{
			_1.Append('"');
			_1.Append(_1);
			_1.Append('"');
			return true;
		}
		_1.Append('"');
		int num = 0;
		char[] array = _1.ToCharArray();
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
				_1.Append(array, i - num, num);
				num = 0;
			}
			_1.Append('\\');
			_1.Append(EscapeTable[(uint)c]);
		}
		if (num > 0)
		{
			_1.Append(array, array.Length - num, num);
		}
		_1.Append('"');
		return true;
	}

	private static bool SerializeNumber(object _1, StringBuilder _1)
	{
		if (_1 is long)
		{
			_1.Append(((long)_1).ToString(CultureInfo.InvariantCulture));
		}
		else if (_1 is ulong)
		{
			_1.Append(((ulong)_1).ToString(CultureInfo.InvariantCulture));
		}
		else if (_1 is int)
		{
			_1.Append(((int)_1).ToString(CultureInfo.InvariantCulture));
		}
		else if (_1 is uint)
		{
			_1.Append(((uint)_1).ToString(CultureInfo.InvariantCulture));
		}
		else if (_1 is decimal)
		{
			_1.Append(((decimal)_1).ToString(CultureInfo.InvariantCulture));
		}
		else if (_1 is float)
		{
			_1.Append(((float)_1).ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			_1.Append(Convert.ToDouble(_1, CultureInfo.InvariantCulture).ToString("r", CultureInfo.InvariantCulture));
		}
		return true;
	}

	private static bool IsNumeric(object _1)
	{
		if (_1 is sbyte)
		{
			return true;
		}
		if (_1 is byte)
		{
			return true;
		}
		if (_1 is short)
		{
			return true;
		}
		if (_1 is ushort)
		{
			return true;
		}
		if (_1 is int)
		{
			return true;
		}
		if (_1 is uint)
		{
			return true;
		}
		if (_1 is long)
		{
			return true;
		}
		if (_1 is ulong)
		{
			return true;
		}
		if (_1 is float)
		{
			return true;
		}
		if (_1 is double)
		{
			return true;
		}
		if (_1 is decimal)
		{
			return true;
		}
		return false;
	}
}
