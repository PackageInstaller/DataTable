using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BusinessCardSetDisplayCharacterAck : IMessage<BusinessCardSetDisplayCharacterAck>, IMessage, IEquatable<BusinessCardSetDisplayCharacterAck>, IDeepCloneable<BusinessCardSetDisplayCharacterAck>
{
	private static readonly MessageParser<BusinessCardSetDisplayCharacterAck> _parser = new MessageParser<BusinessCardSetDisplayCharacterAck>(() => new BusinessCardSetDisplayCharacterAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdsFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_CharacterIds_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> CharacterIds_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<BusinessCardSetDisplayCharacterAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(38);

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
	public MapField<int, int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterAck()
	{
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterAck(BusinessCardSetDisplayCharacterAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterIds_ = p1.CharacterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDisplayCharacterAck Clone()
	{
		return new BusinessCardSetDisplayCharacterAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BusinessCardSetDisplayCharacterAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BusinessCardSetDisplayCharacterAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += CharacterIds_.CalculateSize(_map_CharacterIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BusinessCardSetDisplayCharacterAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				CharacterIds_.AddEntriesFrom(p1, _map_CharacterIds_codec);
				break;
			}
		}
	}
}
