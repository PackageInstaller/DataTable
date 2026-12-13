using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidSetCharactersReq : IMessage<FriendAidSetCharactersReq>, IMessage, IEquatable<FriendAidSetCharactersReq>, IDeepCloneable<FriendAidSetCharactersReq>
{
	private static readonly MessageParser<FriendAidSetCharactersReq> _parser = new MessageParser<FriendAidSetCharactersReq>(() => new FriendAidSetCharactersReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidSetCharactersReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public FriendAidSetCharactersReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidSetCharactersReq(FriendAidSetCharactersReq _1)
		: this()
	{
		CharIds_ = _1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidSetCharactersReq Clone()
	{
		return new FriendAidSetCharactersReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAidSetCharactersReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidSetCharactersReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharIds_.Equals(_1.CharIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidSetCharactersReq _1)
	{
		if (_1 != null)
		{
			CharIds_.Add(_1.CharIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
			}
		}
	}
}
