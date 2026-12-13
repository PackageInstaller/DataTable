using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WeaponInlaySoulReq : IMessage<WeaponInlaySoulReq>, IMessage, IEquatable<WeaponInlaySoulReq>, IDeepCloneable<WeaponInlaySoulReq>
{
	private static readonly MessageParser<WeaponInlaySoulReq> _parser = new MessageParser<WeaponInlaySoulReq>(() => new WeaponInlaySoulReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SoulInstanceIdFieldNumber = 2;

	private long SoulInstanceId_;

	public const int SlotIndexFieldNumber = 3;

	private int SlotIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<WeaponInlaySoulReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(20);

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
	public WeaponInlaySoulReq()
	{
	}

	[DebuggerNonUserCode]
	public WeaponInlaySoulReq(WeaponInlaySoulReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SoulInstanceId_ = _1.SoulInstanceId_;
		SlotIndex_ = _1.SlotIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WeaponInlaySoulReq Clone()
	{
		return new WeaponInlaySoulReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WeaponInlaySoulReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WeaponInlaySoulReq _1)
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
		if (SoulInstanceId != _1.SoulInstanceId)
		{
			return false;
		}
		if (SlotIndex != _1.SlotIndex)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SoulInstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SoulInstanceId);
		}
		if (SlotIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotIndex);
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
	public void MergeFrom(WeaponInlaySoulReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SoulInstanceId != 0L)
			{
				SoulInstanceId = _1.SoulInstanceId;
			}
			if (_1.SlotIndex != 0)
			{
				SlotIndex = _1.SlotIndex;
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
				SoulInstanceId = _1.ReadInt64();
				break;
			case 24u:
				SlotIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
