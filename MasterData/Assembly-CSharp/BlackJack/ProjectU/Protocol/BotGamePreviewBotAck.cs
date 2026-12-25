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
	public BotGamePreviewBotAck(BotGamePreviewBotAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PreviewInfos_ = p1.PreviewInfos_.Clone();
		UsersSummary_ = p1.UsersSummary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePreviewBotAck Clone()
	{
		return new BotGamePreviewBotAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGamePreviewBotAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePreviewBotAck p1)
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
		if (!PreviewInfos_.Equals(p1.PreviewInfos_))
		{
			return false;
		}
		if (!UsersSummary.Equals(p1.UsersSummary))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		PreviewInfos_.WriteTo(p1, _repeated_PreviewInfos_codec);
		UsersSummary_.WriteTo(p1, _map_UsersSummary_codec);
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
		num += PreviewInfos_.CalculateSize(_repeated_PreviewInfos_codec);
		num += UsersSummary_.CalculateSize(_map_UsersSummary_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGamePreviewBotAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			PreviewInfos_.Add(p1.PreviewInfos_);
			UsersSummary_.Add(p1.UsersSummary_);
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
				PreviewInfos_.AddEntriesFrom(p1, _repeated_PreviewInfos_codec);
				break;
			case 26u:
				UsersSummary_.AddEntriesFrom(p1, _map_UsersSummary_codec);
				break;
			}
		}
	}
}
