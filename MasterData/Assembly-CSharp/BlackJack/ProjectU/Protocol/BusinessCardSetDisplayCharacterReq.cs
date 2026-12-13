using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BusinessCardSetDisplayCharacterReq : IMessage<BusinessCardSetDisplayCharacterReq>, IMessage, IEquatable<BusinessCardSetDisplayCharacterReq>, IDeepCloneable<BusinessCardSetDisplayCharacterReq>
{
	private static readonly MessageParser<BusinessCardSetDisplayCharacterReq> _parser = new MessageParser<BusinessCardSetDisplayCharacterReq>(() => new BusinessCardSetDisplayCharacterReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdsFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_CharacterIds_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> CharacterIds_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<BusinessCardSetDisplayCharacterReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterReq()
	{
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterReq(BusinessCardSetDisplayCharacterReq _1)
		: this()
	{
		CharacterIds_ = _1.CharacterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterReq Clone()
	{
		return new BusinessCardSetDisplayCharacterReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BusinessCardSetDisplayCharacterReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BusinessCardSetDisplayCharacterReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharacterIds.Equals(_1.CharacterIds))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharacterIds.GetHashCode();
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
		CharacterIds_.WriteTo(_1, _map_CharacterIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharacterIds_.CalculateSize(_map_CharacterIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BusinessCardSetDisplayCharacterReq _1)
	{
		if (_1 != null)
		{
			CharacterIds_.Add(_1.CharacterIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CharacterIds_.AddEntriesFrom(_1, _map_CharacterIds_codec);
			}
		}
	}
}
