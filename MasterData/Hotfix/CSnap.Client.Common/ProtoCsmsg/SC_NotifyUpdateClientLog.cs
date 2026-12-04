using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyUpdateClientLog : IMessage<SC_NotifyUpdateClientLog>, IMessage, IEquatable<SC_NotifyUpdateClientLog>, IDeepCloneable<SC_NotifyUpdateClientLog>
{
	private static readonly MessageParser<SC_NotifyUpdateClientLog> _parser = new MessageParser<SC_NotifyUpdateClientLog>(() => new SC_NotifyUpdateClientLog());

	private UnknownFieldSet _unknownFields;

	public const int TokenFieldNumber = 1;

	private string token_ = "";

	public const int UrlFieldNumber = 2;

	private string url_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyUpdateClientLog> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Token
	{
		get
		{
			return token_;
		}
		set
		{
			token_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Url
	{
		get
		{
			return url_;
		}
		set
		{
			url_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyUpdateClientLog()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyUpdateClientLog(SC_NotifyUpdateClientLog other)
		: this()
	{
		token_ = other.token_;
		url_ = other.url_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyUpdateClientLog Clone()
	{
		return new SC_NotifyUpdateClientLog(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyUpdateClientLog);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyUpdateClientLog other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Token != other.Token)
		{
			return false;
		}
		if (Url != other.Url)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
		}
		if (Url.Length != 0)
		{
			num ^= Url.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (Token.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Token);
		}
		if (Url.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Url);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (Url.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Url);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyUpdateClientLog other)
	{
		if (other != null)
		{
			if (other.Token.Length != 0)
			{
				Token = other.Token;
			}
			if (other.Url.Length != 0)
			{
				Url = other.Url;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				Token = input.ReadString();
				break;
			case 18u:
				Url = input.ReadString();
				break;
			}
		}
	}
}
