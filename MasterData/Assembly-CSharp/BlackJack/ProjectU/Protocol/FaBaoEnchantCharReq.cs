using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoEnchantCharReq : IMessage<FaBaoEnchantCharReq>, IMessage, IEquatable<FaBaoEnchantCharReq>, IDeepCloneable<FaBaoEnchantCharReq>
{
	private static readonly MessageParser<FaBaoEnchantCharReq> _parser = new MessageParser<FaBaoEnchantCharReq>(() => new FaBaoEnchantCharReq());

	private UnknownFieldSet _unknownFields;

	public const int FaBaoIdFieldNumber = 1;

	private int FaBaoId_;

	public const int SlotIdFieldNumber = 2;

	private int SlotId_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoEnchantCharReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoEnchantCharReq()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoEnchantCharReq(FaBaoEnchantCharReq p1)
		: this()
	{
		FaBaoId_ = p1.FaBaoId_;
		SlotId_ = p1.SlotId_;
		CharacterId_ = p1.CharacterId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoEnchantCharReq Clone()
	{
		return new FaBaoEnchantCharReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoEnchantCharReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoEnchantCharReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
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
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FaBaoId);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SlotId);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterId);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoEnchantCharReq p1)
	{
		if (p1 != null)
		{
			if (p1.FaBaoId != 0)
			{
				FaBaoId = p1.FaBaoId;
			}
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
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
				FaBaoId = p1.ReadInt32();
				break;
			case 16u:
				SlotId = p1.ReadInt32();
				break;
			case 24u:
				CharacterId = p1.ReadInt32();
				break;
			}
		}
	}
}
