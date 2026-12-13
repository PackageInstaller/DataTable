using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistAllUsersGetAck : IMessage<BotGameAssistAllUsersGetAck>, IMessage, IEquatable<BotGameAssistAllUsersGetAck>, IDeepCloneable<BotGameAssistAllUsersGetAck>
{
	private static readonly MessageParser<BotGameAssistAllUsersGetAck> _parser = new MessageParser<BotGameAssistAllUsersGetAck>(() => new BotGameAssistAllUsersGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBotGameAssistUserInfo> _repeated_UserInfos_codec = FieldCodec.ForMessage(18u, ProBotGameAssistUserInfo.Parser);

	private readonly RepeatedField<ProBotGameAssistUserInfo> UserInfos_ = new RepeatedField<ProBotGameAssistUserInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistAllUsersGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<ProBotGameAssistUserInfo> UserInfos => UserInfos_;

	[DebuggerNonUserCode]
	public BotGameAssistAllUsersGetAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistAllUsersGetAck(BotGameAssistAllUsersGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserInfos_ = _1.UserInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistAllUsersGetAck Clone()
	{
		return new BotGameAssistAllUsersGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistAllUsersGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistAllUsersGetAck _1)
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
		if (!UserInfos_.Equals(_1.UserInfos_))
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
		num ^= UserInfos_.GetHashCode();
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
		UserInfos_.WriteTo(_1, _repeated_UserInfos_codec);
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
		num += UserInfos_.CalculateSize(_repeated_UserInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistAllUsersGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			UserInfos_.Add(_1.UserInfos_);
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
				UserInfos_.AddEntriesFrom(_1, _repeated_UserInfos_codec);
				break;
			}
		}
	}
}
