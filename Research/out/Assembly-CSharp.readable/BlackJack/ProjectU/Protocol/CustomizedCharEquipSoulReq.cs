using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharEquipSoulReq : IMessage<CustomizedCharEquipSoulReq>, IMessage, IEquatable<CustomizedCharEquipSoulReq>, IDeepCloneable<CustomizedCharEquipSoulReq>
{
	private static readonly MessageParser<CustomizedCharEquipSoulReq> _parser = new MessageParser<CustomizedCharEquipSoulReq>(() => new CustomizedCharEquipSoulReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SoulInstanceIdFieldNumber = 2;

	private long SoulInstanceId_;

	public const int SlotIndexFieldNumber = 3;

	private int SlotIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharEquipSoulReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(16);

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
	public long SoulInstanceId
	{
		get
		{
			return SoulInstanceId_;
		}
		set
		{
			SoulInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotIndex
	{
		get
		{
			return SlotIndex_;
		}
		set
		{
			SlotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomizedCharEquipSoulReq()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharEquipSoulReq(CustomizedCharEquipSoulReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SoulInstanceId_ = p1.SoulInstanceId_;
		SlotIndex_ = p1.SlotIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharEquipSoulReq Clone()
	{
		return new CustomizedCharEquipSoulReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CustomizedCharEquipSoulReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharEquipSoulReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SoulInstanceId != p1.SoulInstanceId)
		{
			return false;
		}
		if (SlotIndex != p1.SlotIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SoulInstanceId != 0L)
		{
			num ^= SoulInstanceId.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (SoulInstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(SoulInstanceId);
		}
		if (SlotIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SlotIndex);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (SoulInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SoulInstanceId);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharEquipSoulReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SoulInstanceId != 0L)
			{
				SoulInstanceId = p1.SoulInstanceId;
			}
			if (p1.SlotIndex != 0)
			{
				SlotIndex = p1.SlotIndex;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				SoulInstanceId = p1.ReadInt64();
				break;
			case 24u:
				SlotIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
