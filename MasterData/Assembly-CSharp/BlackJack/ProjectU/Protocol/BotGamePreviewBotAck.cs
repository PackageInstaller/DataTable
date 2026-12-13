using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGamePreviewBotAck : IMessage<BotGamePreviewBotAck>, IMessage, IEquatable<BotGamePreviewBotAck>, IDeepCloneable<BotGamePreviewBotAck>
{
	private static readonly MessageParser<BotGamePreviewBotAck> _parser = new MessageParser<BotGamePreviewBotAck>(() => new BotGamePreviewBotAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PreviewInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBotGamePreviewBotItemInfo> _repeated_PreviewInfos_codec = FieldCodec.ForMessage(18u, ProBotGamePreviewBotItemInfo.Parser);

	private readonly RepeatedField<ProBotGamePreviewBotItemInfo> PreviewInfos_ = new RepeatedField<ProBotGamePreviewBotItemInfo>();

	public const int UsersSummaryFieldNumber = 3;

	private static readonly MapField<string, ProUserSummary>.Codec _map_UsersSummary_codec = new MapField<string, ProUserSummary>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProUserSummary.Parser), 26u);

	private readonly MapField<string, ProUserSummary> UsersSummary_ = new MapField<string, ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGamePreviewBotAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(27);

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
	public RepeatedField<ProBotGamePreviewBotItemInfo> PreviewInfos => PreviewInfos_;

	[DebuggerNonUserCode]
	public MapField<string, ProUserSummary> UsersSummary => UsersSummary_;

	[DebuggerNonUserCode]
	public BotGamePreviewBotAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGamePreviewBotAck(BotGamePreviewBotAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PreviewInfos_ = _1.PreviewInfos_.Clone();
		UsersSummary_ = _1.UsersSummary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePreviewBotAck Clone()
	{
		return new BotGamePreviewBotAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGamePreviewBotAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePreviewBotAck _1)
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
		if (!PreviewInfos_.Equals(_1.PreviewInfos_))
		{
			return false;
		}
		if (!UsersSummary.Equals(_1.UsersSummary))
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
		num ^= PreviewInfos_.GetHashCode();
		num ^= UsersSummary.GetHashCode();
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
		PreviewInfos_.WriteTo(_1, _repeated_PreviewInfos_codec);
		UsersSummary_.WriteTo(_1, _map_UsersSummary_codec);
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
		num += PreviewInfos_.CalculateSize(_repeated_PreviewInfos_codec);
		num += UsersSummary_.CalculateSize(_map_UsersSummary_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGamePreviewBotAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			PreviewInfos_.Add(_1.PreviewInfos_);
			UsersSummary_.Add(_1.UsersSummary_);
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
				PreviewInfos_.AddEntriesFrom(_1, _repeated_PreviewInfos_codec);
				break;
			case 26u:
				UsersSummary_.AddEntriesFrom(_1, _map_UsersSummary_codec);
				break;
			}
		}
	}
}
