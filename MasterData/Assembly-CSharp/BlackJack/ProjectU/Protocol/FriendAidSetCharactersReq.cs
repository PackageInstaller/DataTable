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
	public FriendAidSetCharactersReq(FriendAidSetCharactersReq p1)
		: this()
	{
		CharIds_ = p1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidSetCharactersReq Clone()
	{
		return new FriendAidSetCharactersReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendAidSetCharactersReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidSetCharactersReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidSetCharactersReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
			}
		}
	}
}
