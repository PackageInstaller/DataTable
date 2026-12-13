using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendSuggestedAck : IMessage<FriendSuggestedAck>, IMessage, IEquatable<FriendSuggestedAck>, IDeepCloneable<FriendSuggestedAck>
{
	private static readonly MessageParser<FriendSuggestedAck> _parser = new MessageParser<FriendSuggestedAck>(() => new FriendSuggestedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SuggestedUsersFieldNumber = 2;

	private static readonly FieldCodec<ProUserSummary> _repeated_SuggestedUsers_codec = FieldCodec.ForMessage(18u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> SuggestedUsers_ = new RepeatedField<ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<FriendSuggestedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(21);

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
	public RepeatedField<ProUserSummary> SuggestedUsers => SuggestedUsers_;

	[DebuggerNonUserCode]
	public FriendSuggestedAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendSuggestedAck(FriendSuggestedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SuggestedUsers_ = _1.SuggestedUsers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendSuggestedAck Clone()
	{
		return new FriendSuggestedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendSuggestedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendSuggestedAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!SuggestedUsers_.Equals(_1.SuggestedUsers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= SuggestedUsers_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		SuggestedUsers_.WriteTo(_1, _repeated_SuggestedUsers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		num += SuggestedUsers_.CalculateSize(_repeated_SuggestedUsers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendSuggestedAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			SuggestedUsers_.Add(_1.SuggestedUsers_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				SuggestedUsers_.AddEntriesFrom(_1, _repeated_SuggestedUsers_codec);
				break;
			}
		}
	}
}
