using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameDataSectionNtf : IMessage<BotGameDataSectionNtf>, IMessage, IEquatable<BotGameDataSectionNtf>, IDeepCloneable<BotGameDataSectionNtf>
{
	private static readonly MessageParser<BotGameDataSectionNtf> _parser = new MessageParser<BotGameDataSectionNtf>(() => new BotGameDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntryInfosFieldNumber = 2;

	private static readonly MapField<int, ProBotGameGSEntryInfo>.Codec _map_EntryInfos_codec = new MapField<int, ProBotGameGSEntryInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBotGameGSEntryInfo.Parser), 18u);

	private readonly MapField<int, ProBotGameGSEntryInfo> EntryInfos_ = new MapField<int, ProBotGameGSEntryInfo>();

	public const int BottedInfoRTFieldNumber = 3;

	private ProBotGameBottedInfo BottedInfoRT_;

	public const int SeasonInfoRTFieldNumber = 4;

	private ProBotGameSeasonRedisInfo SeasonInfoRT_;

	public const int AidLogInfosFieldNumber = 5;

	private static readonly FieldCodec<ProBotGameAidLogInfo> _repeated_AidLogInfos_codec = FieldCodec.ForMessage(42u, ProBotGameAidLogInfo.Parser);

	private readonly RepeatedField<ProBotGameAidLogInfo> AidLogInfos_ = new RepeatedField<ProBotGameAidLogInfo>();

	public const int AidLogIndexFieldNumber = 6;

	private int AidLogIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(96);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProBotGameGSEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo BottedInfoRT
	{
		get
		{
			return BottedInfoRT_;
		}
		set
		{
			BottedInfoRT_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameSeasonRedisInfo SeasonInfoRT
	{
		get
		{
			return SeasonInfoRT_;
		}
		set
		{
			SeasonInfoRT_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBotGameAidLogInfo> AidLogInfos => AidLogInfos_;

	[DebuggerNonUserCode]
	public int AidLogIndex
	{
		get
		{
			return AidLogIndex_;
		}
		set
		{
			AidLogIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BotGameDataSectionNtf(BotGameDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		EntryInfos_ = _1.EntryInfos_.Clone();
		BottedInfoRT_ = ((_1.BottedInfoRT_ != null) ? _1.BottedInfoRT_.Clone() : null);
		SeasonInfoRT_ = ((_1.SeasonInfoRT_ != null) ? _1.SeasonInfoRT_.Clone() : null);
		AidLogInfos_ = _1.AidLogInfos_.Clone();
		AidLogIndex_ = _1.AidLogIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameDataSectionNtf Clone()
	{
		return new BotGameDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!EntryInfos.Equals(_1.EntryInfos))
		{
			return false;
		}
		if (!object.Equals(BottedInfoRT, _1.BottedInfoRT))
		{
			return false;
		}
		if (!object.Equals(SeasonInfoRT, _1.SeasonInfoRT))
		{
			return false;
		}
		if (!AidLogInfos_.Equals(_1.AidLogInfos_))
		{
			return false;
		}
		if (AidLogIndex != _1.AidLogIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= EntryInfos.GetHashCode();
		if (BottedInfoRT_ != null)
		{
			num ^= BottedInfoRT.GetHashCode();
		}
		if (SeasonInfoRT_ != null)
		{
			num ^= SeasonInfoRT.GetHashCode();
		}
		num ^= AidLogInfos_.GetHashCode();
		if (AidLogIndex != 0)
		{
			num ^= AidLogIndex.GetHashCode();
		}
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		EntryInfos_.WriteTo(_1, _map_EntryInfos_codec);
		if (BottedInfoRT_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BottedInfoRT);
		}
		if (SeasonInfoRT_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(SeasonInfoRT);
		}
		AidLogInfos_.WriteTo(_1, _repeated_AidLogInfos_codec);
		if (AidLogIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AidLogIndex);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += EntryInfos_.CalculateSize(_map_EntryInfos_codec);
		if (BottedInfoRT_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BottedInfoRT);
		}
		if (SeasonInfoRT_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SeasonInfoRT);
		}
		num += AidLogInfos_.CalculateSize(_repeated_AidLogInfos_codec);
		if (AidLogIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AidLogIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		EntryInfos_.Add(_1.EntryInfos_);
		if (_1.BottedInfoRT_ != null)
		{
			if (BottedInfoRT_ == null)
			{
				BottedInfoRT_ = new ProBotGameBottedInfo();
			}
			BottedInfoRT.MergeFrom(_1.BottedInfoRT);
		}
		if (_1.SeasonInfoRT_ != null)
		{
			if (SeasonInfoRT_ == null)
			{
				SeasonInfoRT_ = new ProBotGameSeasonRedisInfo();
			}
			SeasonInfoRT.MergeFrom(_1.SeasonInfoRT);
		}
		AidLogInfos_.Add(_1.AidLogInfos_);
		if (_1.AidLogIndex != 0)
		{
			AidLogIndex = _1.AidLogIndex;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				EntryInfos_.AddEntriesFrom(_1, _map_EntryInfos_codec);
				break;
			case 26u:
				if (BottedInfoRT_ == null)
				{
					BottedInfoRT_ = new ProBotGameBottedInfo();
				}
				_1.ReadMessage(BottedInfoRT_);
				break;
			case 34u:
				if (SeasonInfoRT_ == null)
				{
					SeasonInfoRT_ = new ProBotGameSeasonRedisInfo();
				}
				_1.ReadMessage(SeasonInfoRT_);
				break;
			case 42u:
				AidLogInfos_.AddEntriesFrom(_1, _repeated_AidLogInfos_codec);
				break;
			case 48u:
				AidLogIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
