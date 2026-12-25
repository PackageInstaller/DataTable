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
	public BusinessCardSetDisplayCharacterReq(BusinessCardSetDisplayCharacterReq p1)
		: this()
	{
		CharacterIds_ = p1.CharacterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterReq Clone()
	{
		return new BusinessCardSetDisplayCharacterReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BusinessCardSetDisplayCharacterReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BusinessCardSetDisplayCharacterReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharacterIds.Equals(p1.CharacterIds))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		CharacterIds_.WriteTo(p1, _map_CharacterIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(BusinessCardSetDisplayCharacterReq p1)
	{
		if (p1 != null)
		{
			CharacterIds_.Add(p1.CharacterIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CharacterIds_.AddEntriesFrom(p1, _map_CharacterIds_codec);
			}
		}
	}
}
