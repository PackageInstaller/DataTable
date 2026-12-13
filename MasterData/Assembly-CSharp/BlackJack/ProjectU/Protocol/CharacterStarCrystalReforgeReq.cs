using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterStarCrystalReforgeReq : IMessage<CharacterStarCrystalReforgeReq>, IMessage, IEquatable<CharacterStarCrystalReforgeReq>, IDeepCloneable<CharacterStarCrystalReforgeReq>
{
	private static readonly MessageParser<CharacterStarCrystalReforgeReq> _parser = new MessageParser<CharacterStarCrystalReforgeReq>(() => new CharacterStarCrystalReforgeReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int SlotIdFieldNumber = 2;

	private int SlotId_;

	public const int StarCrystalIdFieldNumber = 3;

	private int StarCrystalId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterStarCrystalReforgeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(98);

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
	public int StarCrystalId
	{
		get
		{
			return StarCrystalId_;
		}
		set
		{
			StarCrystalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReforgeReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReforgeReq(CharacterStarCrystalReforgeReq _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		SlotId_ = _1.SlotId_;
		StarCrystalId_ = _1.StarCrystalId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReforgeReq Clone()
	{
		return new CharacterStarCrystalReforgeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterStarCrystalReforgeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterStarCrystalReforgeReq _1)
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
		if (StarCrystalId != _1.StarCrystalId)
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
		if (StarCrystalId != 0)
		{
			num ^= StarCrystalId.GetHashCode();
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
		if (StarCrystalId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StarCrystalId);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (StarCrystalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterStarCrystalReforgeReq _1)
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
			if (_1.StarCrystalId != 0)
			{
				StarCrystalId = _1.StarCrystalId;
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
				CharacterId = _1.ReadInt32();
				break;
			case 16u:
				SlotId = _1.ReadInt32();
				break;
			case 24u:
				StarCrystalId = _1.ReadInt32();
				break;
			}
		}
	}
}
