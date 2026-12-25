using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidSetCharactersAck : IMessage<FriendAidSetCharactersAck>, IMessage, IEquatable<FriendAidSetCharactersAck>, IDeepCloneable<FriendAidSetCharactersAck>
{
	private static readonly MessageParser<FriendAidSetCharactersAck> _parser = new MessageParser<FriendAidSetCharactersAck>(() => new FriendAidSetCharactersAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidSetCharactersAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(54);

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
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public FriendAidSetCharactersAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidSetCharactersAck(FriendAidSetCharactersAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharIds_ = p1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidSetCharactersAck Clone()
	{
		return new FriendAidSetCharactersAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendAidSetCharactersAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidSetCharactersAck p1)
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
		if (!CharIds_.Equals(p1.CharIds_))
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
		num ^= CharIds_.GetHashCode();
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
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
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
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidSetCharactersAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CharIds_.Add(p1.CharIds_);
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
			case 16u:
			case 18u:
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				break;
			}
		}
	}
}
