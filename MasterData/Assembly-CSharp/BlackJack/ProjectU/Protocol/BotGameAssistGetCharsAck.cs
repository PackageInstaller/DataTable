using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistGetCharsAck : IMessage<BotGameAssistGetCharsAck>, IMessage, IEquatable<BotGameAssistGetCharsAck>, IDeepCloneable<BotGameAssistGetCharsAck>
{
	private static readonly MessageParser<BotGameAssistGetCharsAck> _parser = new MessageParser<BotGameAssistGetCharsAck>(() => new BotGameAssistGetCharsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBotGameAssistCharInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(18u, ProBotGameAssistCharInfo.Parser);

	private readonly RepeatedField<ProBotGameAssistCharInfo> CharInfos_ = new RepeatedField<ProBotGameAssistCharInfo>();

	public const int UserInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBotGameAssistUserInfo> _repeated_UserInfos_codec = FieldCodec.ForMessage(26u, ProBotGameAssistUserInfo.Parser);

	private readonly RepeatedField<ProBotGameAssistUserInfo> UserInfos_ = new RepeatedField<ProBotGameAssistUserInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistGetCharsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProBotGameAssistCharInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBotGameAssistUserInfo> UserInfos => UserInfos_;

	[DebuggerNonUserCode]
	public BotGameAssistGetCharsAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistGetCharsAck(BotGameAssistGetCharsAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharInfos_ = p1.CharInfos_.Clone();
		UserInfos_ = p1.UserInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistGetCharsAck Clone()
	{
		return new BotGameAssistGetCharsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameAssistGetCharsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistGetCharsAck p1)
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
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (!UserInfos_.Equals(p1.UserInfos_))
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
		num ^= CharInfos_.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		UserInfos_.WriteTo(p1, _repeated_UserInfos_codec);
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
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		num += UserInfos_.CalculateSize(_repeated_UserInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistGetCharsAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CharInfos_.Add(p1.CharInfos_);
			UserInfos_.Add(p1.UserInfos_);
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
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 26u:
				UserInfos_.AddEntriesFrom(p1, _repeated_UserInfos_codec);
				break;
			}
		}
	}
}
