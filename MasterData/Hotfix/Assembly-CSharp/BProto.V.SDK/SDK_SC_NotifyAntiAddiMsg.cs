using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.SDK;

public sealed class SDK_SC_NotifyAntiAddiMsg : IMessage<SDK_SC_NotifyAntiAddiMsg>, IMessage, IEquatable<SDK_SC_NotifyAntiAddiMsg>, IDeepCloneable<SDK_SC_NotifyAntiAddiMsg>
{
	private static readonly MessageParser<SDK_SC_NotifyAntiAddiMsg> _parser = new MessageParser<SDK_SC_NotifyAntiAddiMsg>(() => new SDK_SC_NotifyAntiAddiMsg());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int type_;

	[DebuggerNonUserCode]
	public static MessageParser<SDK_SC_NotifyAntiAddiMsg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SDKReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SDK_SC_NotifyAntiAddiMsg()
	{
	}

	[DebuggerNonUserCode]
	public SDK_SC_NotifyAntiAddiMsg(SDK_SC_NotifyAntiAddiMsg other)
		: this()
	{
		type_ = other.type_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SDK_SC_NotifyAntiAddiMsg Clone()
	{
		return new SDK_SC_NotifyAntiAddiMsg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SDK_SC_NotifyAntiAddiMsg);
	}

	[DebuggerNonUserCode]
	public bool Equals(SDK_SC_NotifyAntiAddiMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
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
		if (Type != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Type);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SDK_SC_NotifyAntiAddiMsg other)
	{
		if (other != null)
		{
			if (other.Type != 0)
			{
				Type = other.Type;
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
				Type = input.ReadInt32();
			}
		}
	}
}
