using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterStarCrystalCondenseSparkleUpReq : IMessage<CharacterStarCrystalCondenseSparkleUpReq>, IMessage, IEquatable<CharacterStarCrystalCondenseSparkleUpReq>, IDeepCloneable<CharacterStarCrystalCondenseSparkleUpReq>
{
	private static readonly MessageParser<CharacterStarCrystalCondenseSparkleUpReq> _parser = new MessageParser<CharacterStarCrystalCondenseSparkleUpReq>(() => new CharacterStarCrystalCondenseSparkleUpReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int SlotIdFieldNumber = 2;

	private int SlotId_;

	public const int MaterialIdFieldNumber = 3;

	private int MaterialId_;

	public const int LowMaterialItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_LowMaterialItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> LowMaterialItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CharacterStarCrystalCondenseSparkleUpReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(86);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CharacterStarCrystalCondenseSparkleUpReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseSparkleUpReq(CharacterStarCrystalCondenseSparkleUpReq _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		SlotId_ = _1.SlotId_;
		MaterialId_ = _1.MaterialId_;
		LowMaterialItems_ = _1.LowMaterialItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalCondenseSparkleUpReq Clone()
	{
		return new CharacterStarCrystalCondenseSparkleUpReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterStarCrystalCondenseSparkleUpReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterStarCrystalCondenseSparkleUpReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SlotId);
		}
		if (MaterialId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaterialId);
		}
		LowMaterialItems_.WriteTo(_1, _repeated_LowMaterialItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterStarCrystalCondenseSparkleUpReq _1)
	{
		if (_1 != null)
		{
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
				CharacterId = _1.ReadInt32();
				break;
			case 16u:
				SlotId = _1.ReadInt32();
				break;
			case 24u:
				MaterialId = _1.ReadInt32();
				break;
			case 34u:
				LowMaterialItems_.AddEntriesFrom(_1, _repeated_LowMaterialItems_codec);
				break;
			}
		}
	}
}
