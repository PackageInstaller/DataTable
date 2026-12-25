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
	public UserSummaryGetAck(UserSummaryGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserIds_ = p1.UserIds_.Clone();
		Summaries_ = p1.Summaries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSummaryGetAck Clone()
	{
		return new UserSummaryGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UserSummaryGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSummaryGetAck p1)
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
		if (!UserIds_.Equals(p1.UserIds_))
		{
			return false;
		}
		if (!Summaries_.Equals(p1.Summaries_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		UserIds_.WriteTo(p1, _repeated_UserIds_codec);
		Summaries_.WriteTo(p1, _repeated_Summaries_codec);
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
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		num += Summaries_.CalculateSize(_repeated_Summaries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSummaryGetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			UserIds_.Add(p1.UserIds_);
			Summaries_.Add(p1.Summaries_);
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
				UserIds_.AddEntriesFrom(p1, _repeated_UserIds_codec);
				break;
			case 26u:
				Summaries_.AddEntriesFrom(p1, _repeated_Summaries_codec);
				break;
			}
		}
	}
}
