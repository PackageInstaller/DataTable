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
	public CharacterStarCrystalReforgeReq(CharacterStarCrystalReforgeReq p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		SlotId_ = p1.SlotId_;
		StarCrystalId_ = p1.StarCrystalId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterStarCrystalReforgeReq Clone()
	{
		return new CharacterStarCrystalReforgeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterStarCrystalReforgeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterStarCrystalReforgeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (StarCrystalId != p1.StarCrystalId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharacterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterId);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SlotId);
		}
		if (StarCrystalId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StarCrystalId);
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
	public void MergeFrom(CharacterStarCrystalReforgeReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.StarCrystalId != 0)
			{
				StarCrystalId = p1.StarCrystalId;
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
				CharacterId = p1.ReadInt32();
				break;
			case 16u:
				SlotId = p1.ReadInt32();
				break;
			case 24u:
				StarCrystalId = p1.ReadInt32();
				break;
			}
		}
	}
}
