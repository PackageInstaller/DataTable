using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Google.Protobuf;

internal abstract class JsonTokenizer : Object
{
	private class JsonReplayTokenizer : JsonTokenizer
	{
		private readonly IList<JsonToken> tokens;

		private readonly JsonTokenizer nextTokenizer;

		private int nextTokenIndex;

		internal JsonReplayTokenizer(IList<JsonToken> tokens, JsonTokenizer nextTokenizer)
		{
			this.tokens = tokens;
			this.nextTokenizer = nextTokenizer;
		}

		protected override JsonToken NextImpl()
		{
			if (nextTokenIndex >= ((ICollection<JsonToken>)(object)tokens).Count)
			{
				return nextTokenizer.Next();
			}
			return tokens[nextTokenIndex++];
		}
	}

	private sealed class JsonTextTokenizer : JsonTokenizer
	{
		private enum ContainerType : Enum
		{
			Document,
			Object,
			Array
		}

		[Flags]
		private enum State : Enum
		{
			StartOfDocument = 1,
			ExpectedEndOfDocument = 2,
			ReaderExhausted = 4,
			ObjectStart = 8,
			ObjectBeforeColon = 0x10,
			ObjectAfterColon = 0x20,
			ObjectAfterProperty = 0x40,
			ObjectAfterComma = 0x80,
			ArrayStart = 0x100,
			ArrayAfterValue = 0x200,
			ArrayAfterComma = 0x400
		}

		private class PushBackReader : Object
		{
			private readonly TextReader reader;

			private Nullable<char> nextChar;

			internal PushBackReader(TextReader reader)
			{
				this.reader = reader;
			}

			internal Nullable<char> Read()
			{
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				if (nextChar.HasValue)
				{
					Nullable<char> result = nextChar;
					nextChar = default;
					return result;
				}
				int num = reader.Read();
				if (num != -1)
				{
					return new Nullable<char>((char)num);
				}
				return default;
			}

			internal char ReadOrFail(string messageOnFailure)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				Nullable<char> val = Read();
				if (!val.HasValue)
				{
					throw CreateException(messageOnFailure);
				}
				return val.Value;
			}

			internal void PushBack(char c)
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				if (nextChar.HasValue)
				{
					throw new InvalidOperationException("Cannot push back when already buffering a character");
				}
				nextChar = new Nullable<char>(c);
			}

			internal InvalidJsonException CreateException(string message)
			{
				return new InvalidJsonException(message);
			}
		}

		private static readonly State ValueStates = State.StartOfDocument | State.ObjectAfterColon | State.ArrayStart | State.ArrayAfterComma;

		private readonly Stack<ContainerType> containerStack = new Stack<ContainerType>();

		private readonly PushBackReader reader;

		private State state;

		internal JsonTextTokenizer(TextReader reader)
		{
			this.reader = new PushBackReader(reader);
			state = State.StartOfDocument;
			containerStack.Push(ContainerType.Document);
		}

		protected unsafe override JsonToken NextImpl()
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (state == State.ReaderExhausted)
			{
				throw new InvalidOperationException("Next() called after end of document");
			}
			while (true)
			{
				Nullable<char> val = reader.Read();
				if (!val.HasValue)
				{
					break;
				}
				switch (val.Value)
				{
				case '\t':
				case '\n':
				case '\r':
				case ' ':
					break;
				case ':':
					ValidateState(State.ObjectBeforeColon, "Invalid state to read a colon: ");
					state = State.ObjectAfterColon;
					break;
				case ',':
					ValidateState(State.ObjectAfterProperty | State.ArrayAfterValue, "Invalid state to read a comma: ");
					state = ((state == State.ObjectAfterProperty) ? State.ObjectAfterComma : State.ArrayAfterComma);
					break;
				case '"':
				{
					string text = ReadString();
					if ((state & (State.ObjectStart | State.ObjectAfterComma)) != 0)
					{
						state = State.ObjectBeforeColon;
						return JsonToken.Name(text);
					}
					ValidateAndModifyStateForValue("Invalid state to read a double quote: ");
					return JsonToken.Value(text);
				}
				case '{':
					ValidateState(ValueStates, "Invalid state to read an open brace: ");
					state = State.ObjectStart;
					containerStack.Push(ContainerType.Object);
					return JsonToken.StartObject;
				case '}':
					ValidateState(State.ObjectStart | State.ObjectAfterProperty, "Invalid state to read a close brace: ");
					PopContainer();
					return JsonToken.EndObject;
				case '[':
					ValidateState(ValueStates, "Invalid state to read an open square bracket: ");
					state = State.ArrayStart;
					containerStack.Push(ContainerType.Array);
					return JsonToken.StartArray;
				case ']':
					ValidateState(State.ArrayStart | State.ArrayAfterValue, "Invalid state to read a close square bracket: ");
					PopContainer();
					return JsonToken.EndArray;
				case 'n':
					ConsumeLiteral("null");
					ValidateAndModifyStateForValue("Invalid state to read a null literal: ");
					return JsonToken.Null;
				case 't':
					ConsumeLiteral("true");
					ValidateAndModifyStateForValue("Invalid state to read a true literal: ");
					return JsonToken.True;
				case 'f':
					ConsumeLiteral("false");
					ValidateAndModifyStateForValue("Invalid state to read a false literal: ");
					return JsonToken.False;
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
				{
					double value2 = ReadNumber(val.Value);
					ValidateAndModifyStateForValue("Invalid state to read a number token: ");
					return JsonToken.Value(value2);
				}
				default:
				{
					char value = val.Value;
					throw new InvalidJsonException(String.Concat("Invalid first character of token: ", ((Char*)(&value))->ToString()));
				}
				}
			}
			ValidateState(State.ExpectedEndOfDocument, "Unexpected end of document in state: ");
			state = State.ReaderExhausted;
			return JsonToken.EndDocument;
		}

		private void ValidateState(State validStates, string errorPrefix)
		{
			if ((validStates & state) == 0)
			{
				throw reader.CreateException(String.Concat(errorPrefix, ((Object)state/*cast due to constrained. prefix*/).ToString()));
			}
		}

		private string ReadString()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			StringBuilder val = new StringBuilder();
			bool flag = false;
			while (true)
			{
				char c = reader.ReadOrFail("Unexpected end of text while reading string");
				if (c < ' ')
				{
					throw reader.CreateException(String.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "Invalid character in string literal: U+{0:x4}", (object)(Int32)c));
				}
				switch (c)
				{
				case '"':
					if (flag)
					{
						throw reader.CreateException("Invalid use of surrogate pair code units");
					}
					return ((Object)val).ToString();
				case '\\':
					c = ReadEscapedCharacter();
					break;
				}
				if (flag != Char.IsLowSurrogate(c))
				{
					break;
				}
				flag = Char.IsHighSurrogate(c);
				val.Append(c);
			}
			throw reader.CreateException("Invalid use of surrogate pair code units");
		}

		private char ReadEscapedCharacter()
		{
			char c = reader.ReadOrFail("Unexpected end of text while reading character escape sequence");
			return c switch
			{
				'n' => '\n', 
				'\\' => '\\', 
				'b' => '\b', 
				'f' => '\f', 
				'r' => '\r', 
				't' => '\t', 
				'"' => '"', 
				'/' => '/', 
				'u' => ReadUnicodeEscape(), 
				_ => throw reader.CreateException(String.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "Invalid character in character escape sequence: U+{0:x4}", (object)(Int32)c)), 
			};
		}

		private char ReadUnicodeEscape()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				char c = reader.ReadOrFail("Unexpected end of text while reading Unicode escape sequence");
				int num2;
				if (c >= '0' && c <= '9')
				{
					num2 = c - 48;
				}
				else if (c >= 'a' && c <= 'f')
				{
					num2 = c - 97 + 10;
				}
				else
				{
					if (c < 'A' || c > 'F')
					{
						throw reader.CreateException(String.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "Invalid character in character escape sequence: U+{0:x4}", (object)(Int32)c));
					}
					num2 = c - 65 + 10;
				}
				num = (num << 4) + num2;
			}
			return (char)num;
		}

		private void ConsumeLiteral(string text)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 1; i < text.Length; i++)
			{
				Nullable<char> val = reader.Read();
				if (!val.HasValue)
				{
					throw reader.CreateException(String.Concat("Unexpected end of text while reading literal token ", text));
				}
				if (val.Value != text[i])
				{
					throw reader.CreateException(String.Concat("Unexpected character while reading literal token ", text));
				}
			}
		}

		private double ReadNumber(char initialCharacter)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			StringBuilder val = new StringBuilder();
			if (initialCharacter == '-')
			{
				val.Append("-");
			}
			else
			{
				reader.PushBack(initialCharacter);
			}
			Nullable<char> val2 = ReadInt(val);
			Nullable<char> val3 = val2;
			Nullable<int> val4 = (val3.HasValue ? new Nullable<int>((int)val3.GetValueOrDefault()) : default(Nullable<int>));
			int num = 46;
			if ((val4.GetValueOrDefault() == num) & val4.HasValue)
			{
				val2 = ReadFrac(val);
			}
			val3 = val2;
			val4 = (val3.HasValue ? new Nullable<int>((int)val3.GetValueOrDefault()) : default(Nullable<int>));
			num = 101;
			if (!((val4.GetValueOrDefault() == num) & val4.HasValue))
			{
				val3 = val2;
				val4 = (val3.HasValue ? new Nullable<int>((int)val3.GetValueOrDefault()) : default(Nullable<int>));
				num = 69;
				if (!((val4.GetValueOrDefault() == num) & val4.HasValue))
				{
					goto IL_00f1;
				}
			}
			val2 = ReadExp(val);
			goto IL_00f1;
			IL_00f1:
			if (val2.HasValue)
			{
				reader.PushBack(val2.Value);
			}
			try
			{
				double num2 = Double.Parse(((Object)val).ToString(), (NumberStyles)164, (IFormatProvider)(object)CultureInfo.InvariantCulture);
				if (Double.IsInfinity(num2))
				{
					throw reader.CreateException(String.Concat("Numeric value out of range: ", (val != null) ? ((Object)val).ToString() : null));
				}
				return num2;
			}
			catch (OverflowException)
			{
				throw reader.CreateException(String.Concat("Numeric value out of range: ", (val != null) ? ((Object)val).ToString() : null));
			}
		}

		private Nullable<char> ReadInt(StringBuilder builder)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			char c = reader.ReadOrFail("Invalid numeric literal");
			if (c < '0' || c > '9')
			{
				throw reader.CreateException("Invalid numeric literal");
			}
			builder.Append(c);
			Nullable<char> result = ConsumeDigits(builder, out var count);
			if (c == '0' && count != 0)
			{
				throw reader.CreateException("Invalid numeric literal: leading 0 for non-zero value.");
			}
			return result;
		}

		private Nullable<char> ReadFrac(StringBuilder builder)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			builder.Append('.');
			Nullable<char> result = ConsumeDigits(builder, out var count);
			if (count == 0)
			{
				throw reader.CreateException("Invalid numeric literal: fraction with no trailing digits");
			}
			return result;
		}

		private Nullable<char> ReadExp(StringBuilder builder)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			builder.Append('E');
			Nullable<char> val = reader.Read();
			if (!val.HasValue)
			{
				throw reader.CreateException("Invalid numeric literal: exponent with no trailing digits");
			}
			Nullable<char> val2 = val;
			Nullable<int> val3 = (val2.HasValue ? new Nullable<int>((int)val2.GetValueOrDefault()) : default(Nullable<int>));
			int num = 45;
			if (!((val3.GetValueOrDefault() == num) & val3.HasValue))
			{
				val2 = val;
				val3 = (val2.HasValue ? new Nullable<int>((int)val2.GetValueOrDefault()) : default(Nullable<int>));
				num = 43;
				if (!((val3.GetValueOrDefault() == num) & val3.HasValue))
				{
					reader.PushBack(val.Value);
					goto IL_00c9;
				}
			}
			builder.Append(val.Value);
			goto IL_00c9;
			IL_00c9:
			val = ConsumeDigits(builder, out var count);
			if (count == 0)
			{
				throw reader.CreateException("Invalid numeric literal: exponent without value");
			}
			return val;
		}

		private Nullable<char> ConsumeDigits(StringBuilder builder, out int count)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			count = 0;
			Nullable<char> result;
			while (true)
			{
				result = reader.Read();
				if (!result.HasValue || result.Value < '0' || result.Value > '9')
				{
					break;
				}
				count++;
				builder.Append(result.Value);
			}
			return result;
		}

		private void ValidateAndModifyStateForValue(string errorPrefix)
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			ValidateState(ValueStates, errorPrefix);
			switch (state)
			{
			case State.StartOfDocument:
				state = State.ExpectedEndOfDocument;
				break;
			case State.ObjectAfterColon:
				state = State.ObjectAfterProperty;
				break;
			case State.ArrayStart:
			case State.ArrayAfterComma:
				state = State.ArrayAfterValue;
				break;
			default:
				throw new InvalidOperationException("ValidateAndModifyStateForValue does not handle all value states (and should)");
			}
		}

		private void PopContainer()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			containerStack.Pop();
			ContainerType containerType = containerStack.Peek();
			switch (containerType)
			{
			case ContainerType.Object:
				state = State.ObjectAfterProperty;
				break;
			case ContainerType.Array:
				state = State.ArrayAfterValue;
				break;
			case ContainerType.Document:
				state = State.ExpectedEndOfDocument;
				break;
			default:
				throw new InvalidOperationException(String.Concat("Unexpected container type: ", ((Object)containerType/*cast due to constrained. prefix*/).ToString()));
			}
		}
	}

	private JsonToken bufferedToken;

	internal int ObjectDepth { get; private set; }

	internal static JsonTokenizer FromTextReader(TextReader reader)
	{
		return new JsonTextTokenizer(reader);
	}

	internal static JsonTokenizer FromReplayedTokens(IList<JsonToken> tokens, JsonTokenizer continuation)
	{
		return new JsonReplayTokenizer(tokens, continuation);
	}

	internal void PushBack(JsonToken token)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (bufferedToken != null)
		{
			throw new InvalidOperationException("Can't push back twice");
		}
		bufferedToken = token;
		if (token.Type == JsonToken.TokenType.StartObject)
		{
			ObjectDepth--;
		}
		else if (token.Type == JsonToken.TokenType.EndObject)
		{
			ObjectDepth++;
		}
	}

	internal JsonToken Next()
	{
		JsonToken jsonToken;
		if (bufferedToken != null)
		{
			jsonToken = bufferedToken;
			bufferedToken = null;
		}
		else
		{
			jsonToken = NextImpl();
		}
		if (jsonToken.Type == JsonToken.TokenType.StartObject)
		{
			ObjectDepth++;
		}
		else if (jsonToken.Type == JsonToken.TokenType.EndObject)
		{
			ObjectDepth--;
		}
		return jsonToken;
	}

	protected abstract JsonToken NextImpl();

	internal void SkipValue()
	{
		int num = 0;
		do
		{
			switch (Next().Type)
			{
			case JsonToken.TokenType.EndObject:
			case JsonToken.TokenType.EndArray:
				num--;
				break;
			case JsonToken.TokenType.StartObject:
			case JsonToken.TokenType.StartArray:
				num++;
				break;
			}
		}
		while (num != 0);
	}

	protected JsonTokenizer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}
}
