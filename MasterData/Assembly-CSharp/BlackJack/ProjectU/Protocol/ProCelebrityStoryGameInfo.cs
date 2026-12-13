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
	public ProCelebrityStoryGameInfo(ProCelebrityStoryGameInfo _1)
		: this()
	{
		OriginIds_ = _1.OriginIds_.Clone();
		OriginProps_ = _1.OriginProps_.Clone();
		EventHisInfos_ = _1.EventHisInfos_.Clone();
		CelebrityProps_ = _1.CelebrityProps_.Clone();
		EventRates_ = _1.EventRates_.Clone();
		EventGroupRates_ = _1.EventGroupRates_.Clone();
		AgeForceEvents_ = _1.AgeForceEvents_.Clone();
		BackgroupPic_ = _1.BackgroupPic_;
		SpineId_ = _1.SpineId_;
		SpineGroupId_ = _1.SpineGroupId_;
		CurAge_ = _1.CurAge_;
		LastEndId_ = _1.LastEndId_;
		IsGameOver_ = _1.IsGameOver_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryGameInfo Clone()
	{
		return new ProCelebrityStoryGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCelebrityStoryGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCelebrityStoryGameInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!OriginIds_.Equals(_1.OriginIds_))
		{
			return false;
		}
		if (!OriginProps.Equals(_1.OriginProps))
		{
			return false;
		}
		if (!EventHisInfos_.Equals(_1.EventHisInfos_))
		{
			return false;
		}
		if (!CelebrityProps.Equals(_1.CelebrityProps))
		{
			return false;
		}
		if (!EventRates.Equals(_1.EventRates))
		{
			return false;
		}
		if (!EventGroupRates.Equals(_1.EventGroupRates))
		{
			return false;
		}
		if (!AgeForceEvents.Equals(_1.AgeForceEvents))
		{
			return false;
		}
		if (BackgroupPic != _1.BackgroupPic)
		{
			return false;
		}
		if (SpineId != _1.SpineId)
		{
			return false;
		}
		if (SpineGroupId != _1.SpineGroupId)
		{
			return false;
		}
		if (CurAge != _1.CurAge)
		{
			return false;
		}
		if (LastEndId != _1.LastEndId)
		{
			return false;
		}
		if (IsGameOver != _1.IsGameOver)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		OriginIds_.WriteTo(_1, _repeated_OriginIds_codec);
		OriginProps_.WriteTo(_1, _map_OriginProps_codec);
		EventHisInfos_.WriteTo(_1, _repeated_EventHisInfos_codec);
		CelebrityProps_.WriteTo(_1, _map_CelebrityProps_codec);
		EventRates_.WriteTo(_1, _map_EventRates_codec);
		EventGroupRates_.WriteTo(_1, _map_EventGroupRates_codec);
		AgeForceEvents_.WriteTo(_1, _map_AgeForceEvents_codec);
		if (BackgroupPic != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BackgroupPic);
		}
		if (SpineId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SpineId);
		}
		if (SpineGroupId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SpineGroupId);
		}
		if (CurAge != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CurAge);
		}
		if (LastEndId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(LastEndId);
		}
		if (IsGameOver)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(IsGameOver);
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
	public void MergeFrom(ProCelebrityStoryGameInfo _1)
	{
		if (_1 != null)
		{
			OriginIds_.Add(_1.OriginIds_);
			OriginProps_.Add(_1.OriginProps_);
			EventHisInfos_.Add(_1.EventHisInfos_);
			CelebrityProps_.Add(_1.CelebrityProps_);
			EventRates_.Add(_1.EventRates_);
			EventGroupRates_.Add(_1.EventGroupRates_);
			AgeForceEvents_.Add(_1.AgeForceEvents_);
			if (_1.BackgroupPic != 0)
			{
				BackgroupPic = _1.BackgroupPic;
			}
			if (_1.SpineId != 0)
			{
				SpineId = _1.SpineId;
			}
			if (_1.SpineGroupId != 0)
			{
				SpineGroupId = _1.SpineGroupId;
			}
			if (_1.CurAge != 0)
			{
				CurAge = _1.CurAge;
			}
			if (_1.LastEndId != 0)
			{
				LastEndId = _1.LastEndId;
			}
			if (_1.IsGameOver)
			{
				IsGameOver = _1.IsGameOver;
			}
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
			case 10u:
				OriginIds_.AddEntriesFrom(_1, _repeated_OriginIds_codec);
				break;
			case 18u:
				OriginProps_.AddEntriesFrom(_1, _map_OriginProps_codec);
				break;
			case 26u:
				EventHisInfos_.AddEntriesFrom(_1, _repeated_EventHisInfos_codec);
				break;
			case 34u:
				CelebrityProps_.AddEntriesFrom(_1, _map_CelebrityProps_codec);
				break;
			case 42u:
				EventRates_.AddEntriesFrom(_1, _map_EventRates_codec);
				break;
			case 50u:
				EventGroupRates_.AddEntriesFrom(_1, _map_EventGroupRates_codec);
				break;
			case 58u:
				AgeForceEvents_.AddEntriesFrom(_1, _map_AgeForceEvents_codec);
				break;
			case 64u:
				BackgroupPic = _1.ReadInt32();
				break;
			case 72u:
				SpineId = _1.ReadInt32();
				break;
			case 80u:
				SpineGroupId = _1.ReadInt32();
				break;
			case 88u:
				CurAge = _1.ReadInt32();
				break;
			case 96u:
				LastEndId = _1.ReadInt32();
				break;
			case 104u:
				IsGameOver = _1.ReadBool();
				break;
			}
		}
	}
}
