using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class AppointDropPair : IMessage<AppointDropPair>, IMessage, IEquatable<AppointDropPair>, IDeepCloneable<AppointDropPair>
{
	private static readonly MessageParser<AppointDropPair> _parser = new MessageParser<AppointDropPair>(() => new AppointDropPair());

	private UnknownFieldSet _unknownFields;

	public const int PropertyFieldNumber = 1;

	private int Property_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointDropPair> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Property
	{
		get
		{
			return Property_;
		}
		set
		{
			Property_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointDropPair()
	{
	}

	[DebuggerNonUserCode]
	public AppointDropPair(AppointDropPair _1)
		: this()
	{
		Property_ = _1.Property_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointDropPair Clone()
	{
		return new AppointDropPair(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointDropPair);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointDropPair _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Property != _1.Property)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Property != 0)
		{
			num ^= Property.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Property != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Property);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Property != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Property);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointDropPair _1)
	{
		if (_1 != null)
		{
			if (_1.Property != 0)
			{
				Property = _1.Property;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Property = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
