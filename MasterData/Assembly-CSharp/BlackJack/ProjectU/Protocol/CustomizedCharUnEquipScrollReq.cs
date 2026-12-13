using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharUnEquipScrollReq : IMessage<CustomizedCharUnEquipScrollReq>, IMessage, IEquatable<CustomizedCharUnEquipScrollReq>, IDeepCloneable<CustomizedCharUnEquipScrollReq>
{
	private static readonly MessageParser<CustomizedCharUnEquipScrollReq> _parser = new MessageParser<CustomizedCharUnEquipScrollReq>(() => new CustomizedCharUnEquipScrollReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int EquipTypeFieldNumber = 2;

	private int EquipType_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharUnEquipScrollReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipType
	{
		get
		{
			return EquipType_;
		}
		set
		{
			EquipType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipScrollReq()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipScrollReq(CustomizedCharUnEquipScrollReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		EquipType_ = _1.EquipType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharUnEquipScrollReq Clone()
	{
		return new CustomizedCharUnEquipScrollReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CustomizedCharUnEquipScrollReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharUnEquipScrollReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (EquipType != _1.EquipType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (EquipType != 0)
		{
			num ^= EquipType.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (EquipType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EquipType);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (EquipType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharUnEquipScrollReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.EquipType != 0)
			{
				EquipType = _1.EquipType;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				EquipType = _1.ReadInt32();
				break;
			}
		}
	}
}
