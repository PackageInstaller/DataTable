using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGamePlayerInfoGetAck : IMessage<BotGamePlayerInfoGetAck>, IMessage, IEquatable<BotGamePlayerInfoGetAck>, IDeepCloneable<BotGamePlayerInfoGetAck>
{
	private static readonly MessageParser<BotGamePlayerInfoGetAck> _parser = new MessageParser<BotGamePlayerInfoGetAck>(() => new BotGamePlayerInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	public const int UserInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBotGameDisplayInfo> _repeated_UserInfos_codec = FieldCodec.ForMessage(26u, ProBotGameDisplayInfo.Parser);

	private readonly RepeatedField<ProBotGameDisplayInfo> UserInfos_ = new RepeatedField<ProBotGameDisplayInfo>();

	public const int UserReportIdsFieldNumber = 4;

	private static readonly MapField<string, ulong>.Codec _map_UserReportIds_codec = new MapField<string, ulong>.Codec(FieldCodec.ForString(10u), FieldCodec.ForUInt64(16u), 34u);

	private readonly MapField<string, ulong> UserReportIds_ = new MapField<string, ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGamePlayerInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(23);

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
	public RepeatedField<ProBotGameDisplayInfo> UserInfos => UserInfos_;

	[DebuggerNonUserCode]
	public MapField<string, ulong> UserReportIds => UserReportIds_;

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetAck(BotGamePlayerInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserIds_ = _1.UserIds_.Clone();
		UserInfos_ = _1.UserInfos_.Clone();
		UserReportIds_ = _1.UserReportIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetAck Clone()
	{
		return new BotGamePlayerInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGamePlayerInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePlayerInfoGetAck _1)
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
		if (!UserInfos_.Equals(_1.UserInfos_))
		{
			return false;
		}
		if (!UserReportIds.Equals(_1.UserReportIds))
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
		num ^= UserInfos_.GetHashCode();
		num ^= UserReportIds.GetHashCode();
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
		UserInfos_.WriteTo(_1, _repeated_UserInfos_codec);
		UserReportIds_.WriteTo(_1, _map_UserReportIds_codec);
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
		num += UserInfos_.CalculateSize(_repeated_UserInfos_codec);
		num += UserReportIds_.CalculateSize(_map_UserReportIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGamePlayerInfoGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			UserIds_.Add(_1.UserIds_);
			UserInfos_.Add(_1.UserInfos_);
			UserReportIds_.Add(_1.UserReportIds_);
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
				UserInfos_.AddEntriesFrom(_1, _repeated_UserInfos_codec);
				break;
			case 34u:
				UserReportIds_.AddEntriesFrom(_1, _map_UserReportIds_codec);
				break;
			}
		}
	}
}
