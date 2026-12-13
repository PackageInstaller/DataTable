using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterStarCrystalReplaceAck : IMessage<CharacterStarCrystalReplaceAck>, IMessage, IEquatable<CharacterStarCrystalReplaceAck>, IDeepCloneable<CharacterStarCrystalReplaceAck>
{
	private static readonly MessageParser<CharacterStarCrystalReplaceAck> _parser = new MessageParser<CharacterStarCrystalReplaceAck>(() => new CharacterStarCrystalReplaceAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int SlotIdFieldNumber = 3;

	private int SlotId_;

	public const int FinalStarCrystalIdFieldNumber = 4;

	private int FinalStarCrystalId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterStarCrystalReplaceAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(67);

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
	public int FinalStarCrystalId
	{
		get
		{
			return FinalStarCrystalId_;
		}
		set
		{
			FinalStarCrystalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReplaceAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReplaceAck(CharacterStarCrystalReplaceAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		SlotId_ = _1.SlotId_;
		FinalStarCrystalId_ = _1.FinalStarCrystalId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReplaceAck Clone()
	{
		return new CharacterStarCrystalReplaceAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterStarCrystalReplaceAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterStarCrystalReplaceAck _1)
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
		if (FinalStarCrystalId != _1.FinalStarCrystalId)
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
		if (FinalStarCrystalId != 0)
		{
			num ^= FinalStarCrystalId.GetHashCode();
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
		if (FinalStarCrystalId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FinalStarCrystalId);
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
		if (FinalStarCrystalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinalStarCrystalId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterStarCrystalReplaceAck _1)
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
			if (_1.FinalStarCrystalId != 0)
			{
				FinalStarCrystalId = _1.FinalStarCrystalId;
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
				FinalStarCrystalId = _1.ReadInt32();
				break;
			}
		}
	}
}
