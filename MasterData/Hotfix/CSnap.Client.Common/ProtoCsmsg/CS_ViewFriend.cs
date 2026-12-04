using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ViewFriend : IMessage<CS_ViewFriend>, IMessage, IEquatable<CS_ViewFriend>, IDeepCloneable<CS_ViewFriend>
{
	private static readonly MessageParser<CS_ViewFriend> _parser = new MessageParser<CS_ViewFriend>(() => new CS_ViewFriend());

	private UnknownFieldSet _unknownFields;

	public const int ViewTypeFieldNumber = 1;

	private int viewType_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ViewFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ViewType
	{
		get
		{
			return viewType_;
		}
		set
		{
			viewType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ViewFriend()
	{
	}

	[DebuggerNonUserCode]
	public CS_ViewFriend(CS_ViewFriend other)
		: this()
	{
		viewType_ = other.viewType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ViewFriend Clone()
	{
		return new CS_ViewFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ViewFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ViewFriend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ViewType != other.ViewType)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ViewType != 0)
		{
			num ^= ViewType.GetHashCode();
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
		if (ViewType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ViewType);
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
		if (ViewType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ViewType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ViewFriend other)
	{
		if (other != null)
		{
			if (other.ViewType != 0)
			{
				ViewType = other.ViewType;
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
				ViewType = input.ReadInt32();
			}
		}
	}
}
