using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterExclusiveMaterialExchangeReq : IMessage<CharacterExclusiveMaterialExchangeReq>, IMessage, IEquatable<CharacterExclusiveMaterialExchangeReq>, IDeepCloneable<CharacterExclusiveMaterialExchangeReq>
{
	private static readonly MessageParser<CharacterExclusiveMaterialExchangeReq> _parser = new MessageParser<CharacterExclusiveMaterialExchangeReq>(() => new CharacterExclusiveMaterialExchangeReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int ExclusiveMaterialIdFieldNumber = 2;

	private int ExclusiveMaterialId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterExclusiveMaterialExchangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(88);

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
	public int ExclusiveMaterialId
	{
		get
		{
			return ExclusiveMaterialId_;
		}
		set
		{
			ExclusiveMaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeReq(CharacterExclusiveMaterialExchangeReq p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		ExclusiveMaterialId_ = p1.ExclusiveMaterialId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeReq Clone()
	{
		return new CharacterExclusiveMaterialExchangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterExclusiveMaterialExchangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterExclusiveMaterialExchangeReq p1)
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
		if (ExclusiveMaterialId != p1.ExclusiveMaterialId)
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
		if (ExclusiveMaterialId != 0)
		{
			num ^= ExclusiveMaterialId.GetHashCode();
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
		if (ExclusiveMaterialId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ExclusiveMaterialId);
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
		if (ExclusiveMaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExclusiveMaterialId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterExclusiveMaterialExchangeReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.ExclusiveMaterialId != 0)
			{
				ExclusiveMaterialId = p1.ExclusiveMaterialId;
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
				ExclusiveMaterialId = p1.ReadInt32();
				break;
			}
		}
	}
}
