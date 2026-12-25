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
	public SouShenDataSectionNtf(SouShenDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		GuildHall_ = ((p1.GuildHall_ != null) ? p1.GuildHall_.Clone() : null);
		AchieveTypeInfos_ = p1.AchieveTypeInfos_.Clone();
		FinishedExploreEvents_ = p1.FinishedExploreEvents_.Clone();
		ExploreEventStartTimes_ = p1.ExploreEventStartTimes_.Clone();
		ExploreClientData_ = p1.ExploreClientData_.Clone();
		SelectCardInfo_ = ((p1.SelectCardInfo_ != null) ? p1.SelectCardInfo_.Clone() : null);
		ActiveTaskInfo_ = ((p1.ActiveTaskInfo_ != null) ? p1.ActiveTaskInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenDataSectionNtf Clone()
	{
		return new SouShenDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!object.Equals(GuildHall, p1.GuildHall))
		{
			return false;
		}
		if (!AchieveTypeInfos_.Equals(p1.AchieveTypeInfos_))
		{
			return false;
		}
		if (!FinishedExploreEvents_.Equals(p1.FinishedExploreEvents_))
		{
			return false;
		}
		if (!ExploreEventStartTimes_.Equals(p1.ExploreEventStartTimes_))
		{
			return false;
		}
		if (!ExploreClientData_.Equals(p1.ExploreClientData_))
		{
			return false;
		}
		if (!object.Equals(SelectCardInfo, p1.SelectCardInfo))
		{
			return false;
		}
		if (!object.Equals(ActiveTaskInfo, p1.ActiveTaskInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (GuildHall_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(GuildHall);
		}
		AchieveTypeInfos_.WriteTo(p1, _repeated_AchieveTypeInfos_codec);
		FinishedExploreEvents_.WriteTo(p1, _repeated_FinishedExploreEvents_codec);
		ExploreEventStartTimes_.WriteTo(p1, _repeated_ExploreEventStartTimes_codec);
		ExploreClientData_.WriteTo(p1, _repeated_ExploreClientData_codec);
		if (SelectCardInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(SelectCardInfo);
		}
		if (ActiveTaskInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(ActiveTaskInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SouShenDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.GuildHall_ != null)
		{
			if (GuildHall_ == null)
			{
				GuildHall_ = new ProSouShenGuildHallInfo();
			}
			GuildHall.MergeFrom(p1.GuildHall);
		}
		AchieveTypeInfos_.Add(p1.AchieveTypeInfos_);
		FinishedExploreEvents_.Add(p1.FinishedExploreEvents_);
		ExploreEventStartTimes_.Add(p1.ExploreEventStartTimes_);
		ExploreClientData_.Add(p1.ExploreClientData_);
		if (p1.SelectCardInfo_ != null)
		{
			if (SelectCardInfo_ == null)
			{
				SelectCardInfo_ = new ProSouShenSelectCardInfo();
			}
			SelectCardInfo.MergeFrom(p1.SelectCardInfo);
		}
		if (p1.ActiveTaskInfo_ != null)
		{
			if (ActiveTaskInfo_ == null)
			{
				ActiveTaskInfo_ = new ProSouShenActiveTaskInfo();
			}
			ActiveTaskInfo.MergeFrom(p1.ActiveTaskInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				if (GuildHall_ == null)
				{
					GuildHall_ = new ProSouShenGuildHallInfo();
				}
				p1.ReadMessage(GuildHall_);
				break;
			case 26u:
				AchieveTypeInfos_.AddEntriesFrom(p1, _repeated_AchieveTypeInfos_codec);
				break;
			case 32u:
			case 34u:
				FinishedExploreEvents_.AddEntriesFrom(p1, _repeated_FinishedExploreEvents_codec);
				break;
			case 42u:
				ExploreEventStartTimes_.AddEntriesFrom(p1, _repeated_ExploreEventStartTimes_codec);
				break;
			case 50u:
				ExploreClientData_.AddEntriesFrom(p1, _repeated_ExploreClientData_codec);
				break;
			case 58u:
				if (SelectCardInfo_ == null)
				{
					SelectCardInfo_ = new ProSouShenSelectCardInfo();
				}
				p1.ReadMessage(SelectCardInfo_);
				break;
			case 66u:
				if (ActiveTaskInfo_ == null)
				{
					ActiveTaskInfo_ = new ProSouShenActiveTaskInfo();
				}
				p1.ReadMessage(ActiveTaskInfo_);
				break;
			}
		}
	}
}
