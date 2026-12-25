using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCelebrityStoryGameInfo : IMessage<ProCelebrityStoryGameInfo>, IMessage, IEquatable<ProCelebrityStoryGameInfo>, IDeepCloneable<ProCelebrityStoryGameInfo>
{
	private static readonly MessageParser<ProCelebrityStoryGameInfo> _parser = new MessageParser<ProCelebrityStoryGameInfo>(() => new ProCelebrityStoryGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int OriginIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_OriginIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> OriginIds_ = new RepeatedField<int>();

	public const int OriginPropsFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_OriginProps_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> OriginProps_ = new MapField<int, int>();

	public const int EventHisInfosFieldNumber = 3;

	private static readonly FieldCodec<ProCelebrityStoryEventInfo> _repeated_EventHisInfos_codec = FieldCodec.ForMessage(26u, ProCelebrityStoryEventInfo.Parser);

	private readonly RepeatedField<ProCelebrityStoryEventInfo> EventHisInfos_ = new RepeatedField<ProCelebrityStoryEventInfo>();

	public const int CelebrityPropsFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_CelebrityProps_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> CelebrityProps_ = new MapField<int, int>();

	public const int EventRatesFieldNumber = 5;

	private static readonly MapField<int, int>.Codec _map_EventRates_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 42u);

	private readonly MapField<int, int> EventRates_ = new MapField<int, int>();

	public const int EventGroupRatesFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_EventGroupRates_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> EventGroupRates_ = new MapField<int, int>();

	public const int AgeForceEventsFieldNumber = 7;

	private static readonly MapField<int, int>.Codec _map_AgeForceEvents_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 58u);

	private readonly MapField<int, int> AgeForceEvents_ = new MapField<int, int>();

	public const int BackgroupPicFieldNumber = 8;

	private int BackgroupPic_;

	public const int SpineIdFieldNumber = 9;

	private int SpineId_;

	public const int SpineGroupIdFieldNumber = 10;

	private int SpineGroupId_;

	public const int CurAgeFieldNumber = 11;

	private int CurAge_;

	public const int LastEndIdFieldNumber = 12;

	private int LastEndId_;

	public const int IsGameOverFieldNumber = 13;

	private bool IsGameOver_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCelebrityStoryGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> OriginIds => OriginIds_;

	[DebuggerNonUserCode]
	public MapField<int, int> OriginProps => OriginProps_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCelebrityStoryEventInfo> EventHisInfos => EventHisInfos_;

	[DebuggerNonUserCode]
	public MapField<int, int> CelebrityProps => CelebrityProps_;

	[DebuggerNonUserCode]
	public MapField<int, int> EventRates => EventRates_;

	[DebuggerNonUserCode]
	public MapField<int, int> EventGroupRates => EventGroupRates_;

	[DebuggerNonUserCode]
	public MapField<int, int> AgeForceEvents => AgeForceEvents_;

	[DebuggerNonUserCode]
	public int BackgroupPic
	{
		get
		{
			return BackgroupPic_;
		}
		set
		{
			BackgroupPic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpineId
	{
		get
		{
			return SpineId_;
		}
		set
		{
			SpineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpineGroupId
	{
		get
		{
			return SpineGroupId_;
		}
		set
		{
			SpineGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurAge
	{
		get
		{
			return CurAge_;
		}
		set
		{
			CurAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastEndId
	{
		get
		{
			return LastEndId_;
		}
		set
		{
			LastEndId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGameOver
	{
		get
		{
			return IsGameOver_;
		}
		set
		{
			IsGameOver_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryGameInfo(ProCelebrityStoryGameInfo p1)
		: this()
	{
		OriginIds_ = p1.OriginIds_.Clone();
		OriginProps_ = p1.OriginProps_.Clone();
		EventHisInfos_ = p1.EventHisInfos_.Clone();
		CelebrityProps_ = p1.CelebrityProps_.Clone();
		EventRates_ = p1.EventRates_.Clone();
		EventGroupRates_ = p1.EventGroupRates_.Clone();
		AgeForceEvents_ = p1.AgeForceEvents_.Clone();
		BackgroupPic_ = p1.BackgroupPic_;
		SpineId_ = p1.SpineId_;
		SpineGroupId_ = p1.SpineGroupId_;
		CurAge_ = p1.CurAge_;
		LastEndId_ = p1.LastEndId_;
		IsGameOver_ = p1.IsGameOver_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryGameInfo Clone()
	{
		return new ProCelebrityStoryGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCelebrityStoryGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCelebrityStoryGameInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!OriginIds_.Equals(p1.OriginIds_))
		{
			return false;
		}
		if (!OriginProps.Equals(p1.OriginProps))
		{
			return false;
		}
		if (!EventHisInfos_.Equals(p1.EventHisInfos_))
		{
			return false;
		}
		if (!CelebrityProps.Equals(p1.CelebrityProps))
		{
			return false;
		}
		if (!EventRates.Equals(p1.EventRates))
		{
			return false;
		}
		if (!EventGroupRates.Equals(p1.EventGroupRates))
		{
			return false;
		}
		if (!AgeForceEvents.Equals(p1.AgeForceEvents))
		{
			return false;
		}
		if (BackgroupPic != p1.BackgroupPic)
		{
			return false;
		}
		if (SpineId != p1.SpineId)
		{
			return false;
		}
		if (SpineGroupId != p1.SpineGroupId)
		{
			return false;
		}
		if (CurAge != p1.CurAge)
		{
			return false;
		}
		if (LastEndId != p1.LastEndId)
		{
			return false;
		}
		if (IsGameOver != p1.IsGameOver)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OriginIds_.GetHashCode();
		num ^= OriginProps.GetHashCode();
		num ^= EventHisInfos_.GetHashCode();
		num ^= CelebrityProps.GetHashCode();
		num ^= EventRates.GetHashCode();
		num ^= EventGroupRates.GetHashCode();
		num ^= AgeForceEvents.GetHashCode();
		if (BackgroupPic != 0)
		{
			num ^= BackgroupPic.GetHashCode();
		}
		if (SpineId != 0)
		{
			num ^= SpineId.GetHashCode();
		}
		if (SpineGroupId != 0)
		{
			num ^= SpineGroupId.GetHashCode();
		}
		if (CurAge != 0)
		{
			num ^= CurAge.GetHashCode();
		}
		if (LastEndId != 0)
		{
			num ^= LastEndId.GetHashCode();
		}
		if (IsGameOver)
		{
			num ^= IsGameOver.GetHashCode();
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
		OriginIds_.WriteTo(p1, _repeated_OriginIds_codec);
		OriginProps_.WriteTo(p1, _map_OriginProps_codec);
		EventHisInfos_.WriteTo(p1, _repeated_EventHisInfos_codec);
		CelebrityProps_.WriteTo(p1, _map_CelebrityProps_codec);
		EventRates_.WriteTo(p1, _map_EventRates_codec);
		EventGroupRates_.WriteTo(p1, _map_EventGroupRates_codec);
		AgeForceEvents_.WriteTo(p1, _map_AgeForceEvents_codec);
		if (BackgroupPic != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BackgroupPic);
		}
		if (SpineId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SpineId);
		}
		if (SpineGroupId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SpineGroupId);
		}
		if (CurAge != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CurAge);
		}
		if (LastEndId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(LastEndId);
		}
		if (IsGameOver)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsGameOver);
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
		num += OriginIds_.CalculateSize(_repeated_OriginIds_codec);
		num += OriginProps_.CalculateSize(_map_OriginProps_codec);
		num += EventHisInfos_.CalculateSize(_repeated_EventHisInfos_codec);
		num += CelebrityProps_.CalculateSize(_map_CelebrityProps_codec);
		num += EventRates_.CalculateSize(_map_EventRates_codec);
		num += EventGroupRates_.CalculateSize(_map_EventGroupRates_codec);
		num += AgeForceEvents_.CalculateSize(_map_AgeForceEvents_codec);
		if (BackgroupPic != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackgroupPic);
		}
		if (SpineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineId);
		}
		if (SpineGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineGroupId);
		}
		if (CurAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurAge);
		}
		if (LastEndId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastEndId);
		}
		if (IsGameOver)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCelebrityStoryGameInfo p1)
	{
		if (p1 != null)
		{
			OriginIds_.Add(p1.OriginIds_);
			OriginProps_.Add(p1.OriginProps_);
			EventHisInfos_.Add(p1.EventHisInfos_);
			CelebrityProps_.Add(p1.CelebrityProps_);
			EventRates_.Add(p1.EventRates_);
			EventGroupRates_.Add(p1.EventGroupRates_);
			AgeForceEvents_.Add(p1.AgeForceEvents_);
			if (p1.BackgroupPic != 0)
			{
				BackgroupPic = p1.BackgroupPic;
			}
			if (p1.SpineId != 0)
			{
				SpineId = p1.SpineId;
			}
			if (p1.SpineGroupId != 0)
			{
				SpineGroupId = p1.SpineGroupId;
			}
			if (p1.CurAge != 0)
			{
				CurAge = p1.CurAge;
			}
			if (p1.LastEndId != 0)
			{
				LastEndId = p1.LastEndId;
			}
			if (p1.IsGameOver)
			{
				IsGameOver = p1.IsGameOver;
			}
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
			case 10u:
				OriginIds_.AddEntriesFrom(p1, _repeated_OriginIds_codec);
				break;
			case 18u:
				OriginProps_.AddEntriesFrom(p1, _map_OriginProps_codec);
				break;
			case 26u:
				EventHisInfos_.AddEntriesFrom(p1, _repeated_EventHisInfos_codec);
				break;
			case 34u:
				CelebrityProps_.AddEntriesFrom(p1, _map_CelebrityProps_codec);
				break;
			case 42u:
				EventRates_.AddEntriesFrom(p1, _map_EventRates_codec);
				break;
			case 50u:
				EventGroupRates_.AddEntriesFrom(p1, _map_EventGroupRates_codec);
				break;
			case 58u:
				AgeForceEvents_.AddEntriesFrom(p1, _map_AgeForceEvents_codec);
				break;
			case 64u:
				BackgroupPic = p1.ReadInt32();
				break;
			case 72u:
				SpineId = p1.ReadInt32();
				break;
			case 80u:
				SpineGroupId = p1.ReadInt32();
				break;
			case 88u:
				CurAge = p1.ReadInt32();
				break;
			case 96u:
				LastEndId = p1.ReadInt32();
				break;
			case 104u:
				IsGameOver = p1.ReadBool();
				break;
			}
		}
	}
}
