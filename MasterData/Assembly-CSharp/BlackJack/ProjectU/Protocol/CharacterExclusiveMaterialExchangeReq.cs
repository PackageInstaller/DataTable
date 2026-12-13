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
	public CharacterExclusiveMaterialExchangeReq(CharacterExclusiveMaterialExchangeReq _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		ExclusiveMaterialId_ = _1.ExclusiveMaterialId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterExclusiveMaterialExchangeReq Clone()
	{
		return new CharacterExclusiveMaterialExchangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterExclusiveMaterialExchangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterExclusiveMaterialExchangeReq _1)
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
		if (ExclusiveMaterialId != _1.ExclusiveMaterialId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (ExclusiveMaterialId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ExclusiveMaterialId);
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
	public void MergeFrom(CharacterExclusiveMaterialExchangeReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.ExclusiveMaterialId != 0)
			{
				ExclusiveMaterialId = _1.ExclusiveMaterialId;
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
				ExclusiveMaterialId = _1.ReadInt32();
				break;
			}
		}
	}
}
