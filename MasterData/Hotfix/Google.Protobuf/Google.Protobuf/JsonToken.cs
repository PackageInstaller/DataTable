using System;

namespace Google.Protobuf;

internal sealed class JsonToken : Object, IEquatable<JsonToken>
{
	internal enum TokenType : Enum
	{
		Null,
		False,
		True,
		StringValue,
		Number,
		Name,
		StartObject,
		EndObject,
		StartArray,
		EndArray,
		EndDocument
	}

	private static readonly JsonToken _true = new JsonToken(TokenType.True);

	private static readonly JsonToken _false = new JsonToken(TokenType.False);

	private static readonly JsonToken _null = new JsonToken(TokenType.Null);

	private static readonly JsonToken startObject = new JsonToken(TokenType.StartObject);

	private static readonly JsonToken endObject = new JsonToken(TokenType.EndObject);

	private static readonly JsonToken startArray = new JsonToken(TokenType.StartArray);

	private static readonly JsonToken endArray = new JsonToken(TokenType.EndArray);

	private static readonly JsonToken endDocument = new JsonToken(TokenType.EndDocument);

	private readonly TokenType type;

	private readonly string stringValue;

	private readonly double numberValue;

	internal static JsonToken Null => _null;

	internal static JsonToken False => _false;

	internal static JsonToken True => _true;

	internal static JsonToken StartObject => startObject;

	internal static JsonToken EndObject => endObject;

	internal static JsonToken StartArray => startArray;

	internal static JsonToken EndArray => endArray;

	internal static JsonToken EndDocument => endDocument;

	internal TokenType Type => type;

	internal string StringValue => stringValue;

	internal double NumberValue => numberValue;

	internal static JsonToken Name(string name)
	{
		return new JsonToken(TokenType.Name, name);
	}

	internal static JsonToken Value(string value)
	{
		return new JsonToken(TokenType.StringValue, value);
	}

	internal static JsonToken Value(double value)
	{
		return new JsonToken(TokenType.Number, null, value);
	}

	private JsonToken(TokenType type, string stringValue = null, double numberValue = 0.0)
	{
		this.type = type;
		this.stringValue = stringValue;
		this.numberValue = numberValue;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as JsonToken);
	}

	public unsafe override int GetHashCode()
	{
		int num = (int)(17 * 31 + type) * 31;
		int num2 = ((String.Concat(((Int32*)(&num))->ToString(), stringValue) != null) ? ((Object)stringValue).GetHashCode() : 0) * 31;
		double num3 = numberValue;
		return num2 + ((Double*)(&num3))->GetHashCode();
	}

	public unsafe override string ToString()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case TokenType.Null:
			return "null";
		case TokenType.True:
			return "true";
		case TokenType.False:
			return "false";
		case TokenType.Name:
			return String.Concat("name (", stringValue, ")");
		case TokenType.StringValue:
			return String.Concat("value (", stringValue, ")");
		case TokenType.Number:
		{
			double num = numberValue;
			return String.Concat("number (", ((Double*)(&num))->ToString(), ")");
		}
		case TokenType.StartObject:
			return "start-object";
		case TokenType.EndObject:
			return "end-object";
		case TokenType.StartArray:
			return "start-array";
		case TokenType.EndArray:
			return "end-array";
		case TokenType.EndDocument:
			return "end-document";
		default:
			throw new InvalidOperationException(String.Concat("Token is of unknown type ", ((Object)type/*cast due to constrained. prefix*/).ToString()));
		}
	}

	public unsafe bool Equals(JsonToken other)
	{
		if (other == null)
		{
			return false;
		}
		if (other.type == type && other.stringValue == stringValue)
		{
			double num = other.numberValue;
			return ((Double*)(&num))->Equals(numberValue);
		}
		return false;
	}
}
