using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelHistoryInfo : IMessage<ProHomeTravelHistoryInfo>, IMessage, IEquatable<ProHomeTravelHistoryInfo>, IDeepCloneable<ProHomeTravelHistoryInfo>
{
	private static readonly MessageParser<ProHomeTravelHistoryInfo> _parser = new MessageParser<ProHomeTravelHistoryInfo>(() => new ProHomeTravelHistoryInfo());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int CharacterIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CharacterIds_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 3;

	private long StartTime_;

	public const int EndTimeFieldNumber = 4;

	private long EndTime_;

	public const int CityExpFieldNumber = 5;

	private int CityExp_;

	public const int CharacterExpFieldNumber = 6;

	private int CharacterExp_;

	public const int EventTextInfosFieldNumber = 7;

	private static readonly FieldCodec<ProHomeTravelEventTextHistoryInfo> _repeated_EventTextInfos_codec = FieldCodec.ForMessage(58u, ProHomeTravelEventTextHistoryInfo.Parser);

	private readonly RepeatedField<ProHomeTravelEventTextHistoryInfo> EventTextInfos_ = new RepeatedField<ProHomeTravelEventTextHistoryInfo>();

	public const int CityRewardFieldNumber = 8;

	private static readonly FieldCodec<ProItemInfo> _repeated_CityReward_codec = FieldCodec.ForMessage(66u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> CityReward_ = new RepeatedField<ProItemInfo>();

	public const int CitySpecialRewardFieldNumber = 9;

	private static readonly FieldCodec<ProItemInfo> _repeated_CitySpecialReward_codec = FieldCodec.ForMessage(74u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> CitySpecialReward_ = new RepeatedField<ProItemInfo>();

	public const int CustomIdFieldNumber = 10;

	private int CustomId_;

	public const int FoodIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_FoodIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> FoodIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelHistoryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(291);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityExp
	{
		get
		{
			return CityExp_;
		}
		set
		{
			CityExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelEventTextHistoryInfo> EventTextInfos => EventTextInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> CityReward => CityReward_;

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> CitySpecialReward => CitySpecialReward_;

	[DebuggerNonUserCode]
	public int CustomId
	{
		get
		{
			return CustomId_;
		}
		set
		{
			CustomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FoodIds => FoodIds_;

	[DebuggerNonUserCode]
	public ProHomeTravelHistoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelHistoryInfo(ProHomeTravelHistoryInfo _1)
		: this()
	{
		CityId_ = _1.CityId_;
		CharacterIds_ = _1.CharacterIds_.Clone();
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		CityExp_ = _1.CityExp_;
		CharacterExp_ = _1.CharacterExp_;
		EventTextInfos_ = _1.EventTextInfos_.Clone();
		CityReward_ = _1.CityReward_.Clone();
		CitySpecialReward_ = _1.CitySpecialReward_.Clone();
		CustomId_ = _1.CustomId_;
		FoodIds_ = _1.FoodIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelHistoryInfo Clone()
	{
		return new ProHomeTravelHistoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeTravelHistoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelHistoryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (!CharacterIds_.Equals(_1.CharacterIds_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (CityExp != _1.CityExp)
		{
			return false;
		}
		if (CharacterExp != _1.CharacterExp)
		{
			return false;
		}
		if (!EventTextInfos_.Equals(_1.EventTextInfos_))
		{
			return false;
		}
		if (!CityReward_.Equals(_1.CityReward_))
		{
			return false;
		}
		if (!CitySpecialReward_.Equals(_1.CitySpecialReward_))
		{
			return false;
		}
		if (CustomId != _1.CustomId)
		{
			return false;
		}
		if (!FoodIds_.Equals(_1.FoodIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= CharacterIds_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (CityExp != 0)
		{
			num ^= CityExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		num ^= EventTextInfos_.GetHashCode();
		num ^= CityReward_.GetHashCode();
		num ^= CitySpecialReward_.GetHashCode();
		if (CustomId != 0)
		{
			num ^= CustomId.GetHashCode();
		}
		num ^= FoodIds_.GetHashCode();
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
		if (CityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CityId);
		}
		CharacterIds_.WriteTo(_1, _repeated_CharacterIds_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(EndTime);
		}
		if (CityExp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CityExp);
		}
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharacterExp);
		}
		EventTextInfos_.WriteTo(_1, _repeated_EventTextInfos_codec);
		CityReward_.WriteTo(_1, _repeated_CityReward_codec);
		CitySpecialReward_.WriteTo(_1, _repeated_CitySpecialReward_codec);
		if (CustomId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CustomId);
		}
		FoodIds_.WriteTo(_1, _repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (CityExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityExp);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		num += EventTextInfos_.CalculateSize(_repeated_EventTextInfos_codec);
		num += CityReward_.CalculateSize(_repeated_CityReward_codec);
		num += CitySpecialReward_.CalculateSize(_repeated_CitySpecialReward_codec);
		if (CustomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomId);
		}
		num += FoodIds_.CalculateSize(_repeated_FoodIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeTravelHistoryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CityId != 0)
			{
				CityId = _1.CityId;
			}
			CharacterIds_.Add(_1.CharacterIds_);
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			if (_1.CityExp != 0)
			{
				CityExp = _1.CityExp;
			}
			if (_1.CharacterExp != 0)
			{
				CharacterExp = _1.CharacterExp;
			}
			EventTextInfos_.Add(_1.EventTextInfos_);
			CityReward_.Add(_1.CityReward_);
			CitySpecialReward_.Add(_1.CitySpecialReward_);
			if (_1.CustomId != 0)
			{
				CustomId = _1.CustomId;
			}
			FoodIds_.Add(_1.FoodIds_);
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
				CityId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
				break;
			case 24u:
				StartTime = _1.ReadInt64();
				break;
			case 32u:
				EndTime = _1.ReadInt64();
				break;
			case 40u:
				CityExp = _1.ReadInt32();
				break;
			case 48u:
				CharacterExp = _1.ReadInt32();
				break;
			case 58u:
				EventTextInfos_.AddEntriesFrom(_1, _repeated_EventTextInfos_codec);
				break;
			case 66u:
				CityReward_.AddEntriesFrom(_1, _repeated_CityReward_codec);
				break;
			case 74u:
				CitySpecialReward_.AddEntriesFrom(_1, _repeated_CitySpecialReward_codec);
				break;
			case 80u:
				CustomId = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
				FoodIds_.AddEntriesFrom(_1, _repeated_FoodIds_codec);
				break;
			}
		}
	}
}
