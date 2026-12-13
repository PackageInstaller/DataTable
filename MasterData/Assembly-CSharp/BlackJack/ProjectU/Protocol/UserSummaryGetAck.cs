using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UserSummaryGetAck : IMessage<UserSummaryGetAck>, IMessage, IEquatable<UserSummaryGetAck>, IDeepCloneable<UserSummaryGetAck>
{
	private static readonly MessageParser<UserSummaryGetAck> _parser = new MessageParser<UserSummaryGetAck>(() => new UserSummaryGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	public const int SummariesFieldNumber = 3;

	private static readonly FieldCodec<ProUserSummary> _repeated_Summaries_codec = FieldCodec.ForMessage(26u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Summaries_ = new RepeatedField<ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<UserSummaryGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(33);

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
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Summaries => Summaries_;

	[DebuggerNonUserCode]
	public UserSummaryGetAck()
	{
	}

	[DebuggerNonUserCode]
	public UserSummaryGetAck(UserSummaryGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserIds_ = _1.UserIds_.Clone();
		Summaries_ = _1.Summaries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSummaryGetAck Clone()
	{
		return new UserSummaryGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UserSummaryGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSummaryGetAck _1)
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
		if (!UserIds_.Equals(_1.UserIds_))
		{
			return false;
		}
		if (!Summaries_.Equals(_1.Summaries_))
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
		num ^= UserIds_.GetHashCode();
		num ^= Summaries_.GetHashCode();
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
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		Summaries_.WriteTo(_1, _repeated_Summaries_codec);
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
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		num += Summaries_.CalculateSize(_repeated_Summaries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSummaryGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			UserIds_.Add(_1.UserIds_);
			Summaries_.Add(_1.Summaries_);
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
				UserIds_.AddEntriesFrom(_1, _repeated_UserIds_codec);
				break;
			case 26u:
				Summaries_.AddEntriesFrom(_1, _repeated_Summaries_codec);
				break;
			}
		}
	}
}
