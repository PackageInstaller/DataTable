using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_DealAllFriendApplication : IMessage<CS_DealAllFriendApplication>, IMessage, IEquatable<CS_DealAllFriendApplication>, IDeepCloneable<CS_DealAllFriendApplication>
{
	private static readonly MessageParser<CS_DealAllFriendApplication> _parser = new MessageParser<CS_DealAllFriendApplication>(() => new CS_DealAllFriendApplication());

	private UnknownFieldSet _unknownFields;

	public const int AgreeFieldNumber = 1;

	private bool agree_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_DealAllFriendApplication> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Agree
	{
		get
		{
			return agree_;
		}
		set
		{
			agree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_DealAllFriendApplication()
	{
	}

	[DebuggerNonUserCode]
	public CS_DealAllFriendApplication(CS_DealAllFriendApplication other)
		: this()
	{
		agree_ = other.agree_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_DealAllFriendApplication Clone()
	{
		return new CS_DealAllFriendApplication(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_DealAllFriendApplication);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_DealAllFriendApplication other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Agree != other.Agree)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Agree)
		{
			num ^= Agree.GetHashCode();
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
		if (Agree)
		{
			output.WriteRawTag(8);
			output.WriteBool(Agree);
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
		if (Agree)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_DealAllFriendApplication other)
	{
		if (other != null)
		{
			if (other.Agree)
			{
				Agree = other.Agree;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				Agree = input.ReadBool();
			}
		}
	}
}
