using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UserSummaryGetReq : IMessage<UserSummaryGetReq>, IMessage, IEquatable<UserSummaryGetReq>, IDeepCloneable<UserSummaryGetReq>
{
	private static readonly MessageParser<UserSummaryGetReq> _parser = new MessageParser<UserSummaryGetReq>(() => new UserSummaryGetReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<UserSummaryGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public UserSummaryGetReq()
	{
	}

	[DebuggerNonUserCode]
	public UserSummaryGetReq(UserSummaryGetReq p1)
		: this()
	{
		UserIds_ = p1.UserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSummaryGetReq Clone()
	{
		return new UserSummaryGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UserSummaryGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSummaryGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(p1.UserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserIds_.GetHashCode();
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
		UserIds_.WriteTo(p1, _repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSummaryGetReq p1)
	{
		if (p1 != null)
		{
			UserIds_.Add(p1.UserIds_);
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
				UserIds_.AddEntriesFrom(p1, _repeated_UserIds_codec);
			}
		}
	}
}
