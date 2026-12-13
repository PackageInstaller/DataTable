using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterStarCrystalCondenseSparkleUpAck : IMessage<CharacterStarCrystalCondenseSparkleUpAck>, IMessage, IEquatable<CharacterStarCrystalCondenseSparkleUpAck>, IDeepCloneable<CharacterStarCrystalCondenseSparkleUpAck>
{
	private static readonly MessageParser<CharacterStarCrystalCondenseSparkleUpAck> _parser = new MessageParser<CharacterStarCrystalCondenseSparkleUpAck>(() => new CharacterStarCrystalCondenseSparkleUpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int SlotIdFieldNumber = 3;

	private int SlotId_;

	public const int MaterialIdFieldNumber = 4;

	private int MaterialId_;

	public const int LowMaterialItemsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_LowMaterialItems_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> LowMaterialItems_ = new RepeatedField<ProBagItemInfo>();

	public const int RawStarCrystalIdFieldNumber = 6;

	private int RawStarCrystalId_;

	public const int SparkleLevelUpStarCrystalIdFieldNumber = 7;

	private int SparkleLevelUpStarCrystalId_;

	public const int SlotTypeFieldNumber = 8;

	private int SlotType_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterStarCrystalCondenseSparkleUpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(87);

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
	public RepeatedField<ProBagItemInfo> LowMaterialItems => LowMaterialItems_;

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
	public CharacterStarCrystalCondenseSparkleUpAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseSparkleUpAck(CharacterStarCrystalCondenseSparkleUpAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		SlotId_ = _1.SlotId_;
		MaterialId_ = _1.MaterialId_;
		LowMaterialItems_ = _1.LowMaterialItems_.Clone();
		RawStarCrystalId_ = _1.RawStarCrystalId_;
		SparkleLevelUpStarCrystalId_ = _1.SparkleLevelUpStarCrystalId_;
		SlotType_ = _1.SlotType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseSparkleUpAck Clone()
	{
		return new CharacterStarCrystalCondenseSparkleUpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterStarCrystalCondenseSparkleUpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterStarCrystalCondenseSparkleUpAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (MaterialId != _1.MaterialId)
		{
			return false;
		}
		if (!LowMaterialItems_.Equals(_1.LowMaterialItems_))
		{
			return false;
		}
		if (RawStarCrystalId != _1.RawStarCrystalId)
		{
			return false;
		}
		if (SparkleLevelUpStarCrystalId != _1.SparkleLevelUpStarCrystalId)
		{
			return false;
		}
		if (SlotType != _1.SlotType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		num ^= LowMaterialItems_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharacterId);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotId);
		}
		if (MaterialId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaterialId);
		}
		LowMaterialItems_.WriteTo(_1, _repeated_LowMaterialItems_codec);
		if (RawStarCrystalId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RawStarCrystalId);
		}
		if (SparkleLevelUpStarCrystalId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SparkleLevelUpStarCrystalId);
		}
		if (SlotType != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SlotType);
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
		num += LowMaterialItems_.CalculateSize(_repeated_LowMaterialItems_codec);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterStarCrystalCondenseSparkleUpAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.MaterialId != 0)
			{
				MaterialId = _1.MaterialId;
			}
			LowMaterialItems_.Add(_1.LowMaterialItems_);
			if (_1.RawStarCrystalId != 0)
			{
				RawStarCrystalId = _1.RawStarCrystalId;
			}
			if (_1.SparkleLevelUpStarCrystalId != 0)
			{
				SparkleLevelUpStarCrystalId = _1.SparkleLevelUpStarCrystalId;
			}
			if (_1.SlotType != 0)
			{
				SlotType = _1.SlotType;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CharacterId = _1.ReadInt32();
				break;
			case 24u:
				SlotId = _1.ReadInt32();
				break;
			case 32u:
				MaterialId = _1.ReadInt32();
				break;
			case 42u:
				LowMaterialItems_.AddEntriesFrom(_1, _repeated_LowMaterialItems_codec);
				break;
			case 48u:
				RawStarCrystalId = _1.ReadInt32();
				break;
			case 56u:
				SparkleLevelUpStarCrystalId = _1.ReadInt32();
				break;
			case 64u:
				SlotType = _1.ReadInt32();
				break;
			}
		}
	}
}
