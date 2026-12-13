using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenDataSectionNtf : IMessage<SouShenDataSectionNtf>, IMessage, IEquatable<SouShenDataSectionNtf>, IDeepCloneable<SouShenDataSectionNtf>
{
	private static readonly MessageParser<SouShenDataSectionNtf> _parser = new MessageParser<SouShenDataSectionNtf>(() => new SouShenDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int GuildHallFieldNumber = 2;

	private ProSouShenGuildHallInfo GuildHall_;

	public const int AchieveTypeInfosFieldNumber = 3;

	private static readonly FieldCodec<ProSouShenAchieveTypeInfo> _repeated_AchieveTypeInfos_codec = FieldCodec.ForMessage(26u, ProSouShenAchieveTypeInfo.Parser);

	private readonly RepeatedField<ProSouShenAchieveTypeInfo> AchieveTypeInfos_ = new RepeatedField<ProSouShenAchieveTypeInfo>();

	public const int FinishedExploreEventsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FinishedExploreEvents_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> FinishedExploreEvents_ = new RepeatedField<int>();

	public const int ExploreEventStartTimesFieldNumber = 5;

	private static readonly FieldCodec<ProInt2LongPair> _repeated_ExploreEventStartTimes_codec = FieldCodec.ForMessage(42u, ProInt2LongPair.Parser);

	private readonly RepeatedField<ProInt2LongPair> ExploreEventStartTimes_ = new RepeatedField<ProInt2LongPair>();

	public const int ExploreClientDataFieldNumber = 6;

	private static readonly FieldCodec<ProSouShenExploreClientData> _repeated_ExploreClientData_codec = FieldCodec.ForMessage(50u, ProSouShenExploreClientData.Parser);

	private readonly RepeatedField<ProSouShenExploreClientData> ExploreClientData_ = new RepeatedField<ProSouShenExploreClientData>();

	public const int SelectCardInfoFieldNumber = 7;

	private ProSouShenSelectCardInfo SelectCardInfo_;

	public const int ActiveTaskInfoFieldNumber = 8;

	private ProSouShenActiveTaskInfo ActiveTaskInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(71);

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
	public ProSouShenGuildHallInfo GuildHall
	{
		get
		{
			return GuildHall_;
		}
		set
		{
			GuildHall_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenAchieveTypeInfo> AchieveTypeInfos => AchieveTypeInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedExploreEvents => FinishedExploreEvents_;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2LongPair> ExploreEventStartTimes => ExploreEventStartTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenExploreClientData> ExploreClientData => ExploreClientData_;

	[DebuggerNonUserCode]
	public ProSouShenSelectCardInfo SelectCardInfo
	{
		get
		{
			return SelectCardInfo_;
		}
		set
		{
			SelectCardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenActiveTaskInfo ActiveTaskInfo
	{
		get
		{
			return ActiveTaskInfo_;
		}
		set
		{
			ActiveTaskInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SouShenDataSectionNtf(SouShenDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		GuildHall_ = ((_1.GuildHall_ != null) ? _1.GuildHall_.Clone() : null);
		AchieveTypeInfos_ = _1.AchieveTypeInfos_.Clone();
		FinishedExploreEvents_ = _1.FinishedExploreEvents_.Clone();
		ExploreEventStartTimes_ = _1.ExploreEventStartTimes_.Clone();
		ExploreClientData_ = _1.ExploreClientData_.Clone();
		SelectCardInfo_ = ((_1.SelectCardInfo_ != null) ? _1.SelectCardInfo_.Clone() : null);
		ActiveTaskInfo_ = ((_1.ActiveTaskInfo_ != null) ? _1.ActiveTaskInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenDataSectionNtf Clone()
	{
		return new SouShenDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenDataSectionNtf _1)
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
		if (!object.Equals(GuildHall, _1.GuildHall))
		{
			return false;
		}
		if (!AchieveTypeInfos_.Equals(_1.AchieveTypeInfos_))
		{
			return false;
		}
		if (!FinishedExploreEvents_.Equals(_1.FinishedExploreEvents_))
		{
			return false;
		}
		if (!ExploreEventStartTimes_.Equals(_1.ExploreEventStartTimes_))
		{
			return false;
		}
		if (!ExploreClientData_.Equals(_1.ExploreClientData_))
		{
			return false;
		}
		if (!object.Equals(SelectCardInfo, _1.SelectCardInfo))
		{
			return false;
		}
		if (!object.Equals(ActiveTaskInfo, _1.ActiveTaskInfo))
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
		if (GuildHall_ != null)
		{
			num ^= GuildHall.GetHashCode();
		}
		num ^= AchieveTypeInfos_.GetHashCode();
		num ^= FinishedExploreEvents_.GetHashCode();
		num ^= ExploreEventStartTimes_.GetHashCode();
		num ^= ExploreClientData_.GetHashCode();
		if (SelectCardInfo_ != null)
		{
			num ^= SelectCardInfo.GetHashCode();
		}
		if (ActiveTaskInfo_ != null)
		{
			num ^= ActiveTaskInfo.GetHashCode();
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
		if (GuildHall_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GuildHall);
		}
		AchieveTypeInfos_.WriteTo(_1, _repeated_AchieveTypeInfos_codec);
		FinishedExploreEvents_.WriteTo(_1, _repeated_FinishedExploreEvents_codec);
		ExploreEventStartTimes_.WriteTo(_1, _repeated_ExploreEventStartTimes_codec);
		ExploreClientData_.WriteTo(_1, _repeated_ExploreClientData_codec);
		if (SelectCardInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(SelectCardInfo);
		}
		if (ActiveTaskInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(ActiveTaskInfo);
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
		if (GuildHall_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildHall);
		}
		num += AchieveTypeInfos_.CalculateSize(_repeated_AchieveTypeInfos_codec);
		num += FinishedExploreEvents_.CalculateSize(_repeated_FinishedExploreEvents_codec);
		num += ExploreEventStartTimes_.CalculateSize(_repeated_ExploreEventStartTimes_codec);
		num += ExploreClientData_.CalculateSize(_repeated_ExploreClientData_codec);
		if (SelectCardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SelectCardInfo);
		}
		if (ActiveTaskInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ActiveTaskInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.GuildHall_ != null)
		{
			if (GuildHall_ == null)
			{
				GuildHall_ = new ProSouShenGuildHallInfo();
			}
			GuildHall.MergeFrom(_1.GuildHall);
		}
		AchieveTypeInfos_.Add(_1.AchieveTypeInfos_);
		FinishedExploreEvents_.Add(_1.FinishedExploreEvents_);
		ExploreEventStartTimes_.Add(_1.ExploreEventStartTimes_);
		ExploreClientData_.Add(_1.ExploreClientData_);
		if (_1.SelectCardInfo_ != null)
		{
			if (SelectCardInfo_ == null)
			{
				SelectCardInfo_ = new ProSouShenSelectCardInfo();
			}
			SelectCardInfo.MergeFrom(_1.SelectCardInfo);
		}
		if (_1.ActiveTaskInfo_ != null)
		{
			if (ActiveTaskInfo_ == null)
			{
				ActiveTaskInfo_ = new ProSouShenActiveTaskInfo();
			}
			ActiveTaskInfo.MergeFrom(_1.ActiveTaskInfo);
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
				if (GuildHall_ == null)
				{
					GuildHall_ = new ProSouShenGuildHallInfo();
				}
				_1.ReadMessage(GuildHall_);
				break;
			case 26u:
				AchieveTypeInfos_.AddEntriesFrom(_1, _repeated_AchieveTypeInfos_codec);
				break;
			case 32u:
			case 34u:
				FinishedExploreEvents_.AddEntriesFrom(_1, _repeated_FinishedExploreEvents_codec);
				break;
			case 42u:
				ExploreEventStartTimes_.AddEntriesFrom(_1, _repeated_ExploreEventStartTimes_codec);
				break;
			case 50u:
				ExploreClientData_.AddEntriesFrom(_1, _repeated_ExploreClientData_codec);
				break;
			case 58u:
				if (SelectCardInfo_ == null)
				{
					SelectCardInfo_ = new ProSouShenSelectCardInfo();
				}
				_1.ReadMessage(SelectCardInfo_);
				break;
			case 66u:
				if (ActiveTaskInfo_ == null)
				{
					ActiveTaskInfo_ = new ProSouShenActiveTaskInfo();
				}
				_1.ReadMessage(ActiveTaskInfo_);
				break;
			}
		}
	}
}
