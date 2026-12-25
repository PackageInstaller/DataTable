using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterStarCrystalCondenseAck : IMessage<CharacterStarCrystalCondenseAck>, IMessage, IEquatable<CharacterStarCrystalCondenseAck>, IDeepCloneable<CharacterStarCrystalCondenseAck>
{
	private static readonly MessageParser<CharacterStarCrystalCondenseAck> _parser = new MessageParser<CharacterStarCrystalCondenseAck>(() => new CharacterStarCrystalCondenseAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int SlotIdFieldNumber = 3;

	private int SlotId_;

	public const int MaterialIdFieldNumber = 4;

	private int MaterialId_;

	public const int RawStarCrystalIdFieldNumber = 5;

	private int RawStarCrystalId_;

	public const int SparkleLevelUpStarCrystalIdFieldNumber = 6;

	private int SparkleLevelUpStarCrystalId_;

	public const int SlotTypeFieldNumber = 7;

	private int SlotType_;

	public const int SlotSparkValueFieldNumber = 8;

	private int SlotSparkValue_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterStarCrystalCondenseAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(65);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public int MaterialId
	{
		get
		{
			return MaterialId_;
		}
		set
		{
			MaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RawStarCrystalId
	{
		get
		{
			return RawStarCrystalId_;
		}
		set
		{
			RawStarCrystalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SparkleLevelUpStarCrystalId
	{
		get
		{
			return SparkleLevelUpStarCrystalId_;
		}
		set
		{
			SparkleLevelUpStarCrystalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotType
	{
		get
		{
			return SlotType_;
		}
		set
		{
			SlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotSparkValue
	{
		get
		{
			return SlotSparkValue_;
		}
		set
		{
			SlotSparkValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseAck(CharacterStarCrystalCondenseAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		SlotId_ = p1.SlotId_;
		MaterialId_ = p1.MaterialId_;
		RawStarCrystalId_ = p1.RawStarCrystalId_;
		SparkleLevelUpStarCrystalId_ = p1.SparkleLevelUpStarCrystalId_;
		SlotType_ = p1.SlotType_;
		SlotSparkValue_ = p1.SlotSparkValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseAck Clone()
	{
		return new CharacterStarCrystalCondenseAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterStarCrystalCondenseAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterStarCrystalCondenseAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (MaterialId != p1.MaterialId)
		{
			return false;
		}
		if (RawStarCrystalId != p1.RawStarCrystalId)
		{
			return false;
		}
		if (SparkleLevelUpStarCrystalId != p1.SparkleLevelUpStarCrystalId)
		{
			return false;
		}
		if (SlotType != p1.SlotType)
		{
			return false;
		}
		if (SlotSparkValue != p1.SlotSparkValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (MaterialId != 0)
		{
			num ^= MaterialId.GetHashCode();
		}
		if (RawStarCrystalId != 0)
		{
			num ^= RawStarCrystalId.GetHashCode();
		}
		if (SparkleLevelUpStarCrystalId != 0)
		{
			num ^= SparkleLevelUpStarCrystalId.GetHashCode();
		}
		if (SlotType != 0)
		{
			num ^= SlotType.GetHashCode();
		}
		if (SlotSparkValue != 0)
		{
			num ^= SlotSparkValue.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SlotId);
		}
		if (MaterialId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaterialId);
		}
		if (RawStarCrystalId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RawStarCrystalId);
		}
		if (SparkleLevelUpStarCrystalId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SparkleLevelUpStarCrystalId);
		}
		if (SlotType != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SlotType);
		}
		if (SlotSparkValue != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SlotSparkValue);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (MaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialId);
		}
		if (RawStarCrystalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RawStarCrystalId);
		}
		if (SparkleLevelUpStarCrystalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SparkleLevelUpStarCrystalId);
		}
		if (SlotType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotType);
		}
		if (SlotSparkValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotSparkValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterStarCrystalCondenseAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.MaterialId != 0)
			{
				MaterialId = p1.MaterialId;
			}
			if (p1.RawStarCrystalId != 0)
			{
				RawStarCrystalId = p1.RawStarCrystalId;
			}
			if (p1.SparkleLevelUpStarCrystalId != 0)
			{
				SparkleLevelUpStarCrystalId = p1.SparkleLevelUpStarCrystalId;
			}
			if (p1.SlotType != 0)
			{
				SlotType = p1.SlotType;
			}
			if (p1.SlotSparkValue != 0)
			{
				SlotSparkValue = p1.SlotSparkValue;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CharacterId = p1.ReadInt32();
				break;
			case 24u:
				SlotId = p1.ReadInt32();
				break;
			case 32u:
				MaterialId = p1.ReadInt32();
				break;
			case 40u:
				RawStarCrystalId = p1.ReadInt32();
				break;
			case 48u:
				SparkleLevelUpStarCrystalId = p1.ReadInt32();
				break;
			case 56u:
				SlotType = p1.ReadInt32();
				break;
			case 64u:
				SlotSparkValue = p1.ReadInt32();
				break;
			}
		}
	}
}
