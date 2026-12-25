using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityCampDataSectionNtf : IMessage<ActivityCampDataSectionNtf>, IMessage, IEquatable<ActivityCampDataSectionNtf>, IDeepCloneable<ActivityCampDataSectionNtf>
{
	private static readonly MessageParser<ActivityCampDataSectionNtf> _parser = new MessageParser<ActivityCampDataSectionNtf>(() => new ActivityCampDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CampInfosFieldNumber = 2;

	private static readonly FieldCodec<ProActivityCampInfo> _repeated_CampInfos_codec = FieldCodec.ForMessage(18u, ProActivityCampInfo.Parser);

	private readonly RepeatedField<ProActivityCampInfo> CampInfos_ = new RepeatedField<ProActivityCampInfo>();

	public const int TimelineId2PlayTimesFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_TimelineId2PlayTimes_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> TimelineId2PlayTimes_ = new RepeatedField<ProDictionary>();

	public const int OperationInfosFieldNumber = 4;

	private static readonly FieldCodec<ProActivityOperationInfo> _repeated_OperationInfos_codec = FieldCodec.ForMessage(34u, ProActivityOperationInfo.Parser);

	private readonly RepeatedField<ProActivityOperationInfo> OperationInfos_ = new RepeatedField<ProActivityOperationInfo>();

	public const int RewardReceivedCollectionFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RewardReceivedCollection_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> RewardReceivedCollection_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ActivityCampDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(42);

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
	public RepeatedField<ProActivityCampInfo> CampInfos => CampInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> TimelineId2PlayTimes => TimelineId2PlayTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<ProActivityOperationInfo> OperationInfos => OperationInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardReceivedCollection => RewardReceivedCollection_;

	[DebuggerNonUserCode]
	public ActivityCampDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ActivityCampDataSectionNtf(ActivityCampDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		CampInfos_ = p1.CampInfos_.Clone();
		TimelineId2PlayTimes_ = p1.TimelineId2PlayTimes_.Clone();
		OperationInfos_ = p1.OperationInfos_.Clone();
		RewardReceivedCollection_ = p1.RewardReceivedCollection_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCampDataSectionNtf Clone()
	{
		return new ActivityCampDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActivityCampDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCampDataSectionNtf p1)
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
		if (!CampInfos_.Equals(p1.CampInfos_))
		{
			return false;
		}
		if (!TimelineId2PlayTimes_.Equals(p1.TimelineId2PlayTimes_))
		{
			return false;
		}
		if (!OperationInfos_.Equals(p1.OperationInfos_))
		{
			return false;
		}
		if (!RewardReceivedCollection_.Equals(p1.RewardReceivedCollection_))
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
		num ^= CampInfos_.GetHashCode();
		num ^= TimelineId2PlayTimes_.GetHashCode();
		num ^= OperationInfos_.GetHashCode();
		num ^= RewardReceivedCollection_.GetHashCode();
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
		CampInfos_.WriteTo(p1, _repeated_CampInfos_codec);
		TimelineId2PlayTimes_.WriteTo(p1, _repeated_TimelineId2PlayTimes_codec);
		OperationInfos_.WriteTo(p1, _repeated_OperationInfos_codec);
		RewardReceivedCollection_.WriteTo(p1, _repeated_RewardReceivedCollection_codec);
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
		num += CampInfos_.CalculateSize(_repeated_CampInfos_codec);
		num += TimelineId2PlayTimes_.CalculateSize(_repeated_TimelineId2PlayTimes_codec);
		num += OperationInfos_.CalculateSize(_repeated_OperationInfos_codec);
		num += RewardReceivedCollection_.CalculateSize(_repeated_RewardReceivedCollection_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityCampDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			CampInfos_.Add(p1.CampInfos_);
			TimelineId2PlayTimes_.Add(p1.TimelineId2PlayTimes_);
			OperationInfos_.Add(p1.OperationInfos_);
			RewardReceivedCollection_.Add(p1.RewardReceivedCollection_);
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				CampInfos_.AddEntriesFrom(p1, _repeated_CampInfos_codec);
				break;
			case 26u:
				TimelineId2PlayTimes_.AddEntriesFrom(p1, _repeated_TimelineId2PlayTimes_codec);
				break;
			case 34u:
				OperationInfos_.AddEntriesFrom(p1, _repeated_OperationInfos_codec);
				break;
			case 40u:
			case 42u:
				RewardReceivedCollection_.AddEntriesFrom(p1, _repeated_RewardReceivedCollection_codec);
				break;
			}
		}
	}
}
