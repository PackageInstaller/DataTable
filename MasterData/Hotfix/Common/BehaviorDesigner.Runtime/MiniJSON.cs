using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace BehaviorDesigner.Runtime;

public static class MiniJSON
{
	private sealed class Parser : IDisposable
	{
		private enum TOKEN
		{
			NONE,
			CURLY_OPEN,
			CURLY_CLOSE,
			SQUARED_OPEN,
			SQUARED_CLOSE,
			COLON,
			COMMA,
			STRING,
			NUMBER,
			INFINITY,
			NEGINFINITY,
			TRUE,
			FALSE,
			NULL
		}

		private const string WORD_BREAK = "{}[],:\"";

		private StringReader json;

		private static Dictionary<string, int> otherSwitch;

		private char PeekChar => Convert.ToChar(json.Peek());

		private char NextChar => Convert.ToChar(json.Read());

		private string NextWord
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (!IsWordBreak(PeekChar))
				{
					stringBuilder.Append(NextChar);
					if (json.Peek() == -1)
					{
						break;
					}
				}
				return stringBuilder.ToString();
			}
		}

		private TOKEN NextToken
		{
			get
			{
				EatWhitespace();
				if (json.Peek() == -1)
				{
					return TOKEN.NONE;
				}
				switch (PeekChar)
				{
				case '"':
					return TOKEN.STRING;
				case ',':
					json.Read();
					return TOKEN.COMMA;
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
					return TOKEN.NUMBER;
				case ':':
					return TOKEN.COLON;
				case '[':
					return TOKEN.SQUARED_OPEN;
				case ']':
					json.Read();
					return TOKEN.SQUARED_CLOSE;
				case '{':
					return TOKEN.CURLY_OPEN;
				case '}':
					json.Read();
					return TOKEN.CURLY_CLOSE;
				default:
				{
					string nextWord = NextWord;
					if (nextWord != null)
					{
						if (otherSwitch == null)
						{
							otherSwitch = new Dictionary<string, int>(5)
							{
								{ "false", 0 },
								{ "true", 1 },
								{ "null", 2 },
								{ "Infinity", 3 },
								{ "-Infinity", 4 }
							};
						}
						if (otherSwitch.TryGetValue(nextWord, out var value))
						{
							switch (value)
							{
							case 0:
								return TOKEN.FALSE;
							case 1:
								return TOKEN.TRUE;
							case 2:
								return TOKEN.NULL;
							case 3:
								return TOKEN.INFINITY;
							case 4:
								return TOKEN.NEGINFINITY;
							}
						}
					}
					return TOKEN.NONE;
				}
				}
			}
		}

		private Parser(string jsonString)
		{
			json = new StringReader(jsonString);
		}

		public static bool IsWordBreak(char c)
		{
			if (!char.IsWhiteSpace(c))
			{
				return "{}[],:\"".IndexOf(c) != -1;
			}
			return true;
		}

		public static object Parse(string jsonString)
		{
			using Parser parser = new Parser(jsonString);
			return parser.ParseValue();
		}

		public void Dispose()
		{
			json.Dispose();
			json = null;
		}

		private Dictionary<string, object> ParseObject()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			json.Read();
			while (true)
			{
				switch (NextToken)
				{
				case TOKEN.COMMA:
					continue;
				case TOKEN.NONE:
					return null;
				case TOKEN.CURLY_CLOSE:
					return dictionary;
				}
				string text = ParseString();
				if (text != null)
				{
					if (NextToken != TOKEN.COLON)
					{
						return null;
					}
					goto IL_0037;
				}
				return null;
				IL_0037:
				json.Read();
				dictionary.set_Item(text, ParseValue());
			}
		}

		private List<object> ParseArray()
		{
			List<object> list = new List<object>();
			json.Read();
			bool flag = true;
			while (flag)
			{
				TOKEN nextToken = NextToken;
				switch (nextToken)
				{
				case TOKEN.SQUARED_CLOSE:
					flag = false;
					break;
				case TOKEN.NONE:
					return null;
				default:
				{
					object item = ParseByToken(nextToken);
					list.Add(item);
					break;
				}
				case TOKEN.COMMA:
					break;
				}
			}
			return list;
		}

		private object ParseValue()
		{
			return ParseByToken(NextToken);
		}

		private object ParseByToken(TOKEN token)
		{
			return token switch
			{
				TOKEN.CURLY_OPEN => ParseObject(), 
				TOKEN.SQUARED_OPEN => ParseArray(), 
				TOKEN.STRING => ParseString(), 
				TOKEN.NUMBER => ParseNumber(), 
				TOKEN.INFINITY => float.PositiveInfinity, 
				TOKEN.NEGINFINITY => float.NegativeInfinity, 
				TOKEN.TRUE => true, 
				TOKEN.FALSE => false, 
				TOKEN.NULL => null, 
				_ => null, 
			};
		}

		private string ParseString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			json.Read();
			bool flag = true;
			while (flag && json.Peek() != -1)
			{
				char nextChar = NextChar;
				switch (nextChar)
				{
				case '"':
					flag = false;
					break;
				case '\\':
				{
					if (json.Peek() == -1)
					{
						flag = false;
						break;
					}
					char nextChar2 = NextChar;
					switch (nextChar2)
					{
					case 'n':
						stringBuilder.Append('\n');
						break;
					case 'r':
						stringBuilder.Append('\r');
						break;
					case 't':
						stringBuilder.Append('\t');
						break;
					case 'u':
					{
						char[] array = new char[4];
						for (int i = 0; i < 4; i++)
						{
							array[i] = NextChar;
						}
						stringBuilder.Append((char)Convert.ToInt32(new string(array), 16));
						break;
					}
					case 'b':
						stringBuilder.Append('\b');
						break;
					case 'f':
						stringBuilder.Append('\f');
						break;
					case '"':
					case '/':
					case '\\':
						stringBuilder.Append(nextChar2);
						break;
					}
					break;
				}
				default:
					stringBuilder.Append(nextChar);
					break;
				}
			}
			return stringBuilder.ToString();
		}

		private object ParseNumber()
		{
			string nextWord = NextWord;
			if (nextWord.IndexOf('.') == -1)
			{
				long.TryParse(nextWord, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
				return result;
			}
			double.TryParse(nextWord, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2);
			return result2;
		}

		private void EatWhitespace()
		{
			while (char.IsWhiteSpace(PeekChar))
			{
				json.Read();
				if (json.Peek() == -1)
				{
					break;
				}
			}
		}
	}

	private sealed class Serializer
	{
		private StringBuilder builder;

		private Serializer()
		{
			builder = new StringBuilder();
		}

		public static string Serialize(object obj)
		{
			Serializer serializer = new Serializer();
			serializer.SerializeValue(obj);
			return serializer.builder.ToString();
		}

		private void SerializeValue(object value)
		{
			if (value != null)
			{
				if (!(value is string text))
				{
					if (!(value is bool flag))
					{
						if (!(value is IList list))
						{
							if (!(value is IDictionary dictionary))
							{
								if (value is char c)
								{
									char c2 = c;
									SerializeString(new string(c2, 1));
								}
								else
								{
									SerializeOther(value);
								}
							}
							else
							{
								IDictionary obj = dictionary;
								SerializeObject(obj);
							}
						}
						else
						{
							IList anArray = list;
							SerializeArray(anArray);
						}
					}
					else
					{
						bool flag2 = flag;
						builder.Append((!flag2) ? "false" : "true");
					}
				}
				else
				{
					string str = text;
					SerializeString(str);
				}
			}
			else
			{
				builder.Append("null");
			}
		}

		private void SerializeObject(IDictionary obj)
		{
			bool flag = true;
			builder.Append('{');
			foreach (object key in obj.Keys)
			{
				if (!flag)
				{
					builder.Append(',');
				}
				SerializeString(key.ToString());
				builder.Append(':');
				SerializeValue(obj.get_Item(key));
				flag = false;
			}
			builder.Append('}');
		}

		private void SerializeArray(IList anArray)
		{
			builder.Append('[');
			bool flag = true;
			for (int i = 0; i < anArray.Count; i++)
			{
				object value = anArray.get_Item(i);
				if (!flag)
				{
					builder.Append(',');
				}
				SerializeValue(value);
				flag = false;
			}
			builder.Append(']');
		}

		private void SerializeString(string str)
		{
			builder.Append('"');
			char[] array = str.ToCharArray();
			foreach (char c in array)
			{
				switch (c)
				{
				case '\b':
					builder.Append("\\b");
					continue;
				case '\t':
					builder.Append("\\t");
					continue;
				case '\n':
					builder.Append("\\n");
					continue;
				case '\f':
					builder.Append("\\f");
					continue;
				case '\r':
					builder.Append("\\r");
					continue;
				case '"':
					builder.Append("\\\"");
					continue;
				case '\\':
					builder.Append("\\\\");
					continue;
				}
				int num = Convert.ToInt32(c);
				if (num >= 32 && num <= 126)
				{
					builder.Append(c);
					continue;
				}
				builder.Append("\\u");
				builder.Append(num.ToString("x4"));
			}
			builder.Append('"');
		}

		private void SerializeOther(object value)
		{
			if (value != null)
			{
				if (!(value is float num))
				{
					object obj;
					if ((obj = value) is int)
					{
						_ = (int)obj;
					}
					else if ((obj = value) is uint)
					{
						_ = (uint)obj;
					}
					else if ((obj = value) is long)
					{
						_ = (long)obj;
					}
					else if ((obj = value) is sbyte)
					{
						_ = (sbyte)obj;
					}
					else if ((obj = value) is byte)
					{
						_ = (byte)obj;
					}
					else if ((obj = value) is short)
					{
						_ = (short)obj;
					}
					else if ((obj = value) is ushort)
					{
						_ = (ushort)obj;
					}
					else
					{
						if (!((obj = value) is ulong))
						{
							if ((obj = value) is double)
							{
								_ = (double)obj;
							}
							else
							{
								if (!((obj = value) is decimal))
								{
									if (value is Vector2 vector)
									{
										Vector2 vector2 = vector;
										builder.Append("\"(" + vector2.x.ToString("R", CultureInfo.InvariantCulture) + "," + vector2.y.ToString("R", CultureInfo.InvariantCulture) + ")\"");
										return;
									}
									goto IL_01d5;
								}
								_ = (decimal)obj;
							}
							builder.Append(Convert.ToDouble(value).ToString("R", CultureInfo.InvariantCulture));
							return;
						}
						_ = (ulong)obj;
					}
					builder.Append(value);
				}
				else
				{
					float num2 = num;
					builder.Append(num2.ToString("R", CultureInfo.InvariantCulture));
				}
				return;
			}
			goto IL_01d5;
			IL_01d5:
			SerializeString(value.ToString());
		}
	}

	public static object Deserialize(string json)
	{
		if (json != null)
		{
			return Parser.Parse(json);
		}
		return null;
	}

	public static string Serialize(object obj)
	{
		return Serializer.Serialize(obj);
	}
}
