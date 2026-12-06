using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Google.Protobuf;

public sealed class JsonParser : Object
{
	public sealed class Settings : Object
	{
		public static Settings Default { get; }

		public int RecursionLimit { get; }

		public TypeRegistry TypeRegistry { get; }

		public bool IgnoreUnknownFields { get; }

		static Settings()
		{
			Default = new Settings(100);
		}

		private Settings(int recursionLimit, TypeRegistry typeRegistry, bool ignoreUnknownFields)
		{
			RecursionLimit = recursionLimit;
			TypeRegistry = ProtoPreconditions.CheckNotNull(typeRegistry, "typeRegistry");
			IgnoreUnknownFields = ignoreUnknownFields;
		}

		public Settings(int recursionLimit)
			: this(recursionLimit, TypeRegistry.Empty)
		{
		}

		public Settings(int recursionLimit, TypeRegistry typeRegistry)
			: this(recursionLimit, typeRegistry, ignoreUnknownFields: false)
		{
		}

		public Settings WithIgnoreUnknownFields(bool ignoreUnknownFields)
		{
			return new Settings(RecursionLimit, TypeRegistry, ignoreUnknownFields);
		}

		public Settings WithRecursionLimit(int recursionLimit)
		{
			return new Settings(recursionLimit, TypeRegistry, IgnoreUnknownFields);
		}

		public Settings WithTypeRegistry(TypeRegistry typeRegistry)
		{
			return new Settings(RecursionLimit, ProtoPreconditions.CheckNotNull(typeRegistry, "typeRegistry"), IgnoreUnknownFields);
		}
	}

	private static readonly Regex TimestampRegex = new Regex("^(?<datetime>[0-9]{4}-[01][0-9]-[0-3][0-9]T[012][0-9]:[0-5][0-9]:[0-5][0-9])(?<subseconds>\\.[0-9]{1,9})?(?<offset>(Z|[+-][0-1][0-9]:[0-5][0-9]))$", FrameworkPortability.CompiledRegexWhereAvailable);

	private static readonly Regex DurationRegex = new Regex("^(?<sign>-)?(?<int>[0-9]{1,12})(?<subseconds>\\.[0-9]{1,9})?s$", FrameworkPortability.CompiledRegexWhereAvailable);

	private static readonly int[] SubsecondScalingFactors;

	private static readonly char[] FieldMaskPathSeparators;

	private static readonly EnumDescriptor NullValueDescriptor;

	private static readonly JsonParser defaultInstance;

	private static readonly Dictionary<string, Action<JsonParser, IMessage, JsonTokenizer>> WellKnownTypeHandlers;

	private readonly Settings settings;

	public static JsonParser Default => defaultInstance;

	private static void MergeWrapperField(JsonParser parser, IMessage message, JsonTokenizer tokenizer)
	{
		parser.MergeField(message, message.Descriptor.Fields[1], tokenizer);
	}

	public JsonParser(Settings settings)
	{
		this.settings = ProtoPreconditions.CheckNotNull(settings, "settings");
	}

	internal void Merge(IMessage message, string json)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		Merge(message, (TextReader)new StringReader(json));
	}

	internal void Merge(IMessage message, TextReader jsonReader)
	{
		JsonTokenizer jsonTokenizer = JsonTokenizer.FromTextReader(jsonReader);
		Merge(message, jsonTokenizer);
		if (jsonTokenizer.Next() != JsonToken.EndDocument)
		{
			throw new InvalidProtocolBufferException("Expected end of JSON after object");
		}
	}

	private void Merge(IMessage message, JsonTokenizer tokenizer)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (tokenizer.ObjectDepth > settings.RecursionLimit)
		{
			throw InvalidProtocolBufferException.JsonRecursionLimitExceeded();
		}
		Action<JsonParser, IMessage, JsonTokenizer> val = default;
		if (message.Descriptor.IsWellKnownType && WellKnownTypeHandlers.TryGetValue(message.Descriptor.FullName, ref val))
		{
			val.Invoke(this, message, tokenizer);
			return;
		}
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.StartObject)
		{
			throw new InvalidProtocolBufferException("Expected an object");
		}
		IDictionary<string, FieldDescriptor> val2 = message.Descriptor.Fields.ByJsonName();
		HashSet<OneofDescriptor> val3 = null;
		string stringValue;
		FieldDescriptor fieldDescriptor = default;
		while (true)
		{
			jsonToken = tokenizer.Next();
			if (jsonToken.Type == JsonToken.TokenType.EndObject)
			{
				return;
			}
			if (jsonToken.Type != JsonToken.TokenType.Name)
			{
				throw new InvalidOperationException(String.Concat("Unexpected token type ", ((Object)jsonToken.Type/*cast due to constrained. prefix*/).ToString()));
			}
			stringValue = jsonToken.StringValue;
			if (val2.TryGetValue(stringValue, ref fieldDescriptor))
			{
				if (fieldDescriptor.ContainingOneof != null)
				{
					if (val3 == null)
					{
						val3 = new HashSet<OneofDescriptor>();
					}
					if (!val3.Add(fieldDescriptor.ContainingOneof))
					{
						throw new InvalidProtocolBufferException(String.Concat("Multiple values specified for oneof ", fieldDescriptor.ContainingOneof.Name));
					}
				}
				MergeField(message, fieldDescriptor, tokenizer);
			}
			else
			{
				if (!settings.IgnoreUnknownFields)
				{
					break;
				}
				tokenizer.SkipValue();
			}
		}
		throw new InvalidProtocolBufferException(String.Concat("Unknown field: ", stringValue));
	}

	private void MergeField(IMessage message, FieldDescriptor field, JsonTokenizer tokenizer)
	{
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type == JsonToken.TokenType.Null && (field.IsMap || field.IsRepeated || (!IsGoogleProtobufValueField(field) && !IsGoogleProtobufNullValueField(field))))
		{
			field.Accessor.Clear(message);
			return;
		}
		tokenizer.PushBack(jsonToken);
		if (field.IsMap)
		{
			MergeMapField(message, field, tokenizer);
			return;
		}
		if (field.IsRepeated)
		{
			MergeRepeatedField(message, field, tokenizer);
			return;
		}
		object value = ParseSingleValue(field, tokenizer);
		field.Accessor.SetValue(message, value);
	}

	private void MergeRepeatedField(IMessage message, FieldDescriptor field, JsonTokenizer tokenizer)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.StartArray)
		{
			throw new InvalidProtocolBufferException(String.Concat("Repeated field value was not an array. Token type: ", ((Object)jsonToken.Type/*cast due to constrained. prefix*/).ToString()));
		}
		IList val = (IList)field.Accessor.GetValue(message);
		while (true)
		{
			jsonToken = tokenizer.Next();
			if (jsonToken.Type == JsonToken.TokenType.EndArray)
			{
				return;
			}
			tokenizer.PushBack(jsonToken);
			object obj = ParseSingleValue(field, tokenizer);
			if (obj == null)
			{
				break;
			}
			val.Add(obj);
		}
		throw new InvalidProtocolBufferException("Repeated field elements cannot be null");
	}

	private void MergeMapField(IMessage message, FieldDescriptor field, JsonTokenizer tokenizer)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.StartObject)
		{
			throw new InvalidProtocolBufferException("Expected an object to populate a map");
		}
		MessageDescriptor messageType = field.MessageType;
		FieldDescriptor fieldDescriptor = messageType.FindFieldByNumber(1);
		FieldDescriptor fieldDescriptor2 = messageType.FindFieldByNumber(2);
		if (fieldDescriptor == null || fieldDescriptor2 == null)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid map field: ", field.FullName));
		}
		IDictionary val = (IDictionary)field.Accessor.GetValue(message);
		while (true)
		{
			jsonToken = tokenizer.Next();
			if (jsonToken.Type == JsonToken.TokenType.EndObject)
			{
				return;
			}
			object obj = ParseMapKey(fieldDescriptor, jsonToken.StringValue);
			object obj2 = ParseSingleValue(fieldDescriptor2, tokenizer);
			if (obj2 == null)
			{
				break;
			}
			val[obj] = obj2;
		}
		throw new InvalidProtocolBufferException("Map values must not be null");
	}

	private static bool IsGoogleProtobufValueField(FieldDescriptor field)
	{
		if (field.FieldType == FieldType.Message)
		{
			return field.MessageType.FullName == Value.Descriptor.FullName;
		}
		return false;
	}

	private static bool IsGoogleProtobufNullValueField(FieldDescriptor field)
	{
		if (field.FieldType == FieldType.Enum)
		{
			return field.EnumType.FullName == NullValueDescriptor.FullName;
		}
		return false;
	}

	private object ParseSingleValue(FieldDescriptor field, JsonTokenizer tokenizer)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type == JsonToken.TokenType.Null)
		{
			if (IsGoogleProtobufValueField(field))
			{
				return Value.ForNull();
			}
			if (IsGoogleProtobufNullValueField(field))
			{
				return NullValue.NullValue;
			}
			return null;
		}
		FieldType fieldType = field.FieldType;
		if (fieldType == FieldType.Message)
		{
			if (!field.MessageType.IsWrapperType)
			{
				tokenizer.PushBack(jsonToken);
				IMessage message = NewMessageForField(field);
				Merge(message, tokenizer);
				return message;
			}
			field = field.MessageType.Fields[1];
			fieldType = field.FieldType;
		}
		switch (jsonToken.Type)
		{
		case JsonToken.TokenType.False:
		case JsonToken.TokenType.True:
			if (fieldType == FieldType.Bool)
			{
				return jsonToken.Type == JsonToken.TokenType.True;
			}
			break;
		case JsonToken.TokenType.StringValue:
			return ParseSingleStringValue(field, jsonToken.StringValue);
		case JsonToken.TokenType.Number:
			return ParseSingleNumberValue(field, jsonToken);
		case JsonToken.TokenType.Null:
			throw new NotImplementedException("Haven't worked out what to do for null yet");
		}
		throw new InvalidProtocolBufferException(String.Concat("Unsupported JSON token type ", ((Object)jsonToken.Type/*cast due to constrained. prefix*/).ToString(), " for field type ", ((Object)fieldType/*cast due to constrained. prefix*/).ToString()));
	}

	public T Parse<T>(string json) where T : IMessage, new()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		ProtoPreconditions.CheckNotNull(json, "json");
		return Parse<T>((TextReader)new StringReader(json));
	}

	public T Parse<T>(TextReader jsonReader) where T : IMessage, new()
	{
		ProtoPreconditions.CheckNotNull<TextReader>(jsonReader, "jsonReader");
		T val = new T();
		Merge(val, jsonReader);
		return val;
	}

	public IMessage Parse(string json, MessageDescriptor descriptor)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		ProtoPreconditions.CheckNotNull(json, "json");
		ProtoPreconditions.CheckNotNull(descriptor, "descriptor");
		return Parse((TextReader)new StringReader(json), descriptor);
	}

	public IMessage Parse(TextReader jsonReader, MessageDescriptor descriptor)
	{
		ProtoPreconditions.CheckNotNull<TextReader>(jsonReader, "jsonReader");
		ProtoPreconditions.CheckNotNull(descriptor, "descriptor");
		IMessage message = descriptor.Parser.CreateTemplate();
		Merge(message, jsonReader);
		return message;
	}

	private void MergeStructValue(IMessage message, JsonTokenizer tokenizer)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		JsonToken jsonToken = tokenizer.Next();
		MessageDescriptor.FieldCollection fields = message.Descriptor.Fields;
		switch (jsonToken.Type)
		{
		case JsonToken.TokenType.Null:
			fields[1].Accessor.SetValue(message, 0);
			break;
		case JsonToken.TokenType.StringValue:
			fields[3].Accessor.SetValue(message, jsonToken.StringValue);
			break;
		case JsonToken.TokenType.Number:
			fields[2].Accessor.SetValue(message, jsonToken.NumberValue);
			break;
		case JsonToken.TokenType.False:
		case JsonToken.TokenType.True:
			fields[4].Accessor.SetValue(message, jsonToken.Type == JsonToken.TokenType.True);
			break;
		case JsonToken.TokenType.StartObject:
		{
			FieldDescriptor fieldDescriptor2 = fields[5];
			IMessage message3 = NewMessageForField(fieldDescriptor2);
			tokenizer.PushBack(jsonToken);
			Merge(message3, tokenizer);
			fieldDescriptor2.Accessor.SetValue(message, message3);
			break;
		}
		case JsonToken.TokenType.StartArray:
		{
			FieldDescriptor fieldDescriptor = fields[6];
			IMessage message2 = NewMessageForField(fieldDescriptor);
			tokenizer.PushBack(jsonToken);
			Merge(message2, tokenizer);
			fieldDescriptor.Accessor.SetValue(message, message2);
			break;
		}
		default:
			throw new InvalidOperationException(String.Concat("Unexpected token type: ", ((Object)jsonToken.Type/*cast due to constrained. prefix*/).ToString()));
		}
	}

	private void MergeStruct(IMessage message, JsonTokenizer tokenizer)
	{
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.StartObject)
		{
			throw new InvalidProtocolBufferException("Expected object value for Struct");
		}
		tokenizer.PushBack(jsonToken);
		FieldDescriptor field = message.Descriptor.Fields[1];
		MergeMapField(message, field, tokenizer);
	}

	private void MergeAny(IMessage message, JsonTokenizer tokenizer)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		List<JsonToken> val = new List<JsonToken>();
		JsonToken jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.StartObject)
		{
			throw new InvalidProtocolBufferException("Expected object value for Any");
		}
		int objectDepth = tokenizer.ObjectDepth;
		while (jsonToken.Type != JsonToken.TokenType.Name || jsonToken.StringValue != "@type" || tokenizer.ObjectDepth != objectDepth)
		{
			val.Add(jsonToken);
			jsonToken = tokenizer.Next();
			if (tokenizer.ObjectDepth < objectDepth)
			{
				throw new InvalidProtocolBufferException("Any message with no @type");
			}
		}
		jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.StringValue)
		{
			throw new InvalidProtocolBufferException("Expected string value for Any.@type");
		}
		string stringValue = jsonToken.StringValue;
		string typeName = Any.GetTypeName(stringValue);
		MessageDescriptor messageDescriptor = settings.TypeRegistry.Find(typeName) ?? throw new InvalidOperationException(String.Concat("Type registry has no descriptor for type name '", typeName, "'"));
		JsonTokenizer tokenizer2 = JsonTokenizer.FromReplayedTokens((IList<JsonToken>)(object)val, tokenizer);
		IMessage message2 = messageDescriptor.Parser.CreateTemplate();
		if (messageDescriptor.IsWellKnownType)
		{
			MergeWellKnownTypeAnyBody(message2, tokenizer2);
		}
		else
		{
			Merge(message2, tokenizer2);
		}
		ByteString value = message2.ToByteString();
		message.Descriptor.Fields[1].Accessor.SetValue(message, stringValue);
		message.Descriptor.Fields[2].Accessor.SetValue(message, value);
	}

	private void MergeWellKnownTypeAnyBody(IMessage body, JsonTokenizer tokenizer)
	{
		JsonToken jsonToken = tokenizer.Next();
		jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.Name || jsonToken.StringValue != "value")
		{
			throw new InvalidProtocolBufferException("Expected 'value' property for well-known type Any body");
		}
		Merge(body, tokenizer);
		jsonToken = tokenizer.Next();
		if (jsonToken.Type != JsonToken.TokenType.EndObject)
		{
			throw new InvalidProtocolBufferException("Expected end-object token after @type/value for well-known type");
		}
	}

	private static object ParseMapKey(FieldDescriptor field, string keyText)
	{
		switch (field.FieldType)
		{
		case FieldType.Bool:
			if (keyText == "true")
			{
				return (object)(Boolean)1;
			}
			if (keyText == "false")
			{
				return (object)(Boolean)0;
			}
			throw new InvalidProtocolBufferException(String.Concat("Invalid string for bool map key: ", keyText));
		case FieldType.String:
			return keyText;
		case FieldType.Int32:
		case FieldType.SFixed32:
		case FieldType.SInt32:
			return ParseNumericString<int>(keyText, Int32.Parse);
		case FieldType.Fixed32:
		case FieldType.UInt32:
			return ParseNumericString<uint>(keyText, UInt32.Parse);
		case FieldType.Int64:
		case FieldType.SFixed64:
		case FieldType.SInt64:
			return ParseNumericString<long>(keyText, Int64.Parse);
		case FieldType.UInt64:
		case FieldType.Fixed64:
			return ParseNumericString<ulong>(keyText, UInt64.Parse);
		default:
			throw new InvalidProtocolBufferException(String.Concat("Invalid field type for map: ", ((Object)field.FieldType/*cast due to constrained. prefix*/).ToString()));
		}
	}

	private static object ParseSingleNumberValue(FieldDescriptor field, JsonToken token)
	{
		double numberValue = token.NumberValue;
		checked
		{
			try
			{
				switch (field.FieldType)
				{
				case FieldType.Int32:
				case FieldType.SFixed32:
				case FieldType.SInt32:
					CheckInteger(numberValue);
					return (int)numberValue;
				case FieldType.Fixed32:
				case FieldType.UInt32:
					CheckInteger(numberValue);
					return (uint)numberValue;
				case FieldType.Int64:
				case FieldType.SFixed64:
				case FieldType.SInt64:
					CheckInteger(numberValue);
					return (long)numberValue;
				case FieldType.UInt64:
				case FieldType.Fixed64:
					CheckInteger(numberValue);
					return (ulong)numberValue;
				case FieldType.Double:
					return numberValue;
				case FieldType.Float:
					if (Double.IsNaN(numberValue))
					{
						return float.NaN;
					}
					if (numberValue > 3.4028234663852886E+38 || numberValue < -3.4028234663852886E+38)
					{
						if (Double.IsPositiveInfinity(numberValue))
						{
							return float.PositiveInfinity;
						}
						if (Double.IsNegativeInfinity(numberValue))
						{
							return float.NegativeInfinity;
						}
						throw new InvalidProtocolBufferException(String.Format("Value out of range: {0}", (object)numberValue));
					}
					return (float)numberValue;
				case FieldType.Enum:
					CheckInteger(numberValue);
					return (int)numberValue;
				default:
					throw new InvalidProtocolBufferException(String.Format("Unsupported conversion from JSON number for field type {0}", (object)field.FieldType));
				}
			}
			catch (OverflowException)
			{
				throw new InvalidProtocolBufferException(String.Format("Value out of range: {0}", (object)numberValue));
			}
		}
	}

	private static void CheckInteger(double value)
	{
		if (Double.IsInfinity(value) || Double.IsNaN(value))
		{
			throw new InvalidProtocolBufferException(String.Format("Value not an integer: {0}", (object)value));
		}
		if (value != Math.Floor(value))
		{
			throw new InvalidProtocolBufferException(String.Format("Value not an integer: {0}", (object)value));
		}
	}

	private static object ParseSingleStringValue(FieldDescriptor field, string text)
	{
		//IL_006e: Expected Obj, but got Unknown
		switch (field.FieldType)
		{
		case FieldType.String:
			return text;
		case FieldType.Bytes:
			try
			{
				return ByteString.FromBase64(text);
			}
			catch (FormatException ex)
			{
				throw InvalidProtocolBufferException.InvalidBase64((Exception)ex);
			}
		case FieldType.Int32:
		case FieldType.SFixed32:
		case FieldType.SInt32:
			return ParseNumericString<int>(text, Int32.Parse);
		case FieldType.Fixed32:
		case FieldType.UInt32:
			return ParseNumericString<uint>(text, UInt32.Parse);
		case FieldType.Int64:
		case FieldType.SFixed64:
		case FieldType.SInt64:
			return ParseNumericString<long>(text, Int64.Parse);
		case FieldType.UInt64:
		case FieldType.Fixed64:
			return ParseNumericString<ulong>(text, UInt64.Parse);
		case FieldType.Double:
		{
			double num2 = ParseNumericString<double>(text, Double.Parse);
			ValidateInfinityAndNan(text, Double.IsPositiveInfinity(num2), Double.IsNegativeInfinity(num2), Double.IsNaN(num2));
			return num2;
		}
		case FieldType.Float:
		{
			float num = ParseNumericString<float>(text, Single.Parse);
			ValidateInfinityAndNan(text, Single.IsPositiveInfinity(num), Single.IsNegativeInfinity(num), Single.IsNaN(num));
			return num;
		}
		case FieldType.Enum:
			return (field.EnumType.FindValueByName(text) ?? throw new InvalidProtocolBufferException(String.Concat("Invalid enum value: ", text, " for enum type: ", field.EnumType.FullName))).Number;
		default:
			throw new InvalidProtocolBufferException(String.Format("Unsupported conversion from JSON string for field type {0}", (object)field.FieldType));
		}
	}

	private static IMessage NewMessageForField(FieldDescriptor field)
	{
		return field.MessageType.Parser.CreateTemplate();
	}

	private static T ParseNumericString<T>(string text, Func<string, NumberStyles, IFormatProvider, T> parser)
	{
		if (text.StartsWith("+"))
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid numeric value: ", text));
		}
		if (text.StartsWith("0") && text.Length > 1)
		{
			if (text[1] >= '0' && text[1] <= '9')
			{
				throw new InvalidProtocolBufferException(String.Concat("Invalid numeric value: ", text));
			}
		}
		else if (text.StartsWith("-0") && text.Length > 2 && text[2] >= '0' && text[2] <= '9')
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid numeric value: ", text));
		}
		try
		{
			return parser.Invoke(text, (NumberStyles)164, (IFormatProvider)(object)CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid numeric value for type: ", text));
		}
		catch (OverflowException)
		{
			throw new InvalidProtocolBufferException(String.Concat("Value out of range: ", text));
		}
	}

	private static void ValidateInfinityAndNan(string text, bool isPositiveInfinity, bool isNegativeInfinity, bool isNaN)
	{
		if ((isPositiveInfinity && text != "Infinity") || (isNegativeInfinity && text != "-Infinity") || (isNaN && text != "NaN"))
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid numeric value: ", text));
		}
	}

	private static void MergeTimestamp(IMessage message, JsonToken token)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (token.Type != JsonToken.TokenType.StringValue)
		{
			throw new InvalidProtocolBufferException("Expected string value for Timestamp");
		}
		Match val = TimestampRegex.Match(token.StringValue);
		if (!((Group)val).Success)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid Timestamp value: ", token.StringValue));
		}
		string value = ((Capture)val.Groups["datetime"]).Value;
		string value2 = ((Capture)val.Groups["subseconds"]).Value;
		string value3 = ((Capture)val.Groups["offset"]).Value;
		try
		{
			Timestamp timestamp = Timestamp.FromDateTime(DateTime.ParseExact(value, "yyyy-MM-dd'T'HH:mm:ss", (IFormatProvider)(object)CultureInfo.InvariantCulture, (DateTimeStyles)80));
			int num = 0;
			if (value2 != "")
			{
				num = Int32.Parse(value2.Substring(1), (IFormatProvider)(object)CultureInfo.InvariantCulture) * SubsecondScalingFactors[value2.Length];
			}
			int num2 = 0;
			if (value3 != "Z")
			{
				int num3 = ((value3[0] == '-') ? 1 : (-1));
				int num4 = Int32.Parse(value3.Substring(1, 2), (IFormatProvider)(object)CultureInfo.InvariantCulture);
				int num5 = Int32.Parse(value3.Substring(4, 2));
				int num6 = num4 * 60 + num5;
				if (num6 > 1080)
				{
					throw new InvalidProtocolBufferException(String.Concat("Invalid Timestamp value: ", token.StringValue));
				}
				if (num6 == 0 && num3 == 1)
				{
					throw new InvalidProtocolBufferException(String.Concat("Invalid Timestamp value: ", token.StringValue));
				}
				num2 = num3 * num6 * 60;
			}
			if (num2 < 0 && num > 0)
			{
				num2++;
				num -= 1000000000;
			}
			if (num2 != 0 || num != 0)
			{
				timestamp += new Duration
				{
					Nanos = num,
					Seconds = num2
				};
				if (timestamp.Seconds < -62135596800L || timestamp.Seconds > 253402300799L)
				{
					throw new InvalidProtocolBufferException(String.Concat("Invalid Timestamp value: ", token.StringValue));
				}
			}
			message.Descriptor.Fields[1].Accessor.SetValue(message, timestamp.Seconds);
			message.Descriptor.Fields[2].Accessor.SetValue(message, timestamp.Nanos);
		}
		catch (FormatException)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid Timestamp value: ", token.StringValue));
		}
	}

	private static void MergeDuration(IMessage message, JsonToken token)
	{
		if (token.Type != JsonToken.TokenType.StringValue)
		{
			throw new InvalidProtocolBufferException("Expected string value for Duration");
		}
		Match val = DurationRegex.Match(token.StringValue);
		if (!((Group)val).Success)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid Duration value: ", token.StringValue));
		}
		string value = ((Capture)val.Groups["sign"]).Value;
		string value2 = ((Capture)val.Groups["int"]).Value;
		if (value2[0] == '0' && value2.Length > 1)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid Duration value: ", token.StringValue));
		}
		string value3 = ((Capture)val.Groups["subseconds"]).Value;
		int num = ((!(value == "-")) ? 1 : (-1));
		try
		{
			long num2 = Int64.Parse(value2, (IFormatProvider)(object)CultureInfo.InvariantCulture) * num;
			int num3 = 0;
			if (value3 != "")
			{
				num3 = Int32.Parse(value3.Substring(1)) * SubsecondScalingFactors[value3.Length] * num;
			}
			if (!Duration.IsNormalized(num2, num3))
			{
				throw new InvalidProtocolBufferException(String.Concat("Invalid Duration value: ", token.StringValue));
			}
			message.Descriptor.Fields[1].Accessor.SetValue(message, num2);
			message.Descriptor.Fields[2].Accessor.SetValue(message, num3);
		}
		catch (FormatException)
		{
			throw new InvalidProtocolBufferException(String.Concat("Invalid Duration value: ", token.StringValue));
		}
	}

	private static void MergeFieldMask(IMessage message, JsonToken token)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if (token.Type != JsonToken.TokenType.StringValue)
		{
			throw new InvalidProtocolBufferException("Expected string value for FieldMask");
		}
		string[] array = token.StringValue.Split(FieldMaskPathSeparators, (StringSplitOptions)1);
		IList val = (IList)message.Descriptor.Fields[1].Accessor.GetValue(message);
		string[] array2 = array;
		foreach (string text in array2)
		{
			val.Add((object)ToSnakeCase(text));
		}
	}

	private static string ToSnakeCase(string text)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		StringBuilder val = new StringBuilder(text.Length * 2);
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c >= 'A' && c <= 'Z')
			{
				if (flag && (flag2 || (i + 1 < text.Length && text[i + 1] >= 'a' && text[i + 1] <= 'z')))
				{
					val.Append('_');
				}
				val.Append((char)(c + 97 - 65));
				flag = true;
				flag2 = false;
			}
			else
			{
				val.Append(c);
				if (c == '_')
				{
					throw new InvalidProtocolBufferException(String.Concat("Invalid field mask: ", text));
				}
				flag = true;
				flag2 = true;
			}
		}
		return ((Object)val).ToString();
	}

	static JsonParser()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		Int32[] array = new Int32[11];
		RuntimeHelpers.InitializeArray((Array)(object)array, __ldtoken(_003CPrivateImplementationDetails_003E._1EFF1891409D680B30DE202BD7A16F945ED09F02601C0E7B90FD917BE1162300));
		SubsecondScalingFactors = (int[])(object)array;
		FieldMaskPathSeparators = (char[])(object)new Char[1] { (Char)44 };
		NullValueDescriptor = Enumerable.Single<EnumDescriptor>((IEnumerable<EnumDescriptor>)(object)StructReflection.Descriptor.EnumTypes, (Func<EnumDescriptor, bool>)((EnumDescriptor ed) => ed.ClrType == typeof(NullValue)));
		defaultInstance = new JsonParser(Settings.Default);
		Dictionary<string, Action<JsonParser, IMessage, JsonTokenizer>> val = new Dictionary<string, Action<JsonParser, IMessage, JsonTokenizer>>();
		val.Add(Timestamp.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			MergeTimestamp(message, tokenizer.Next());
		}));
		val.Add(Duration.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			MergeDuration(message, tokenizer.Next());
		}));
		val.Add(Value.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			parser.MergeStructValue(message, tokenizer);
		}));
		val.Add(ListValue.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			parser.MergeRepeatedField(message, message.Descriptor.Fields[1], tokenizer);
		}));
		val.Add(Struct.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			parser.MergeStruct(message, tokenizer);
		}));
		val.Add(Any.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			parser.MergeAny(message, tokenizer);
		}));
		val.Add(FieldMask.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)((JsonParser parser, IMessage message, JsonTokenizer tokenizer) =>
		{
			MergeFieldMask(message, tokenizer.Next());
		}));
		val.Add(Int32Value.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(Int64Value.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(UInt32Value.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(UInt64Value.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(FloatValue.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(DoubleValue.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(BytesValue.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(StringValue.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		val.Add(BoolValue.Descriptor.FullName, (Action<JsonParser, IMessage, JsonTokenizer>)MergeWrapperField);
		WellKnownTypeHandlers = val;
	}
}
