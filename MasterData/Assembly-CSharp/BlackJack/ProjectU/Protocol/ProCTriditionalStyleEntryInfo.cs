using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCTriditionalStyleEntryInfo : IMessage<ProCTriditionalStyleEntryInfo>, IMessage, IEquatable<ProCTriditionalStyleEntryInfo>, IDeepCloneable<ProCTriditionalStyleEntryInfo>
{
	private static readonly MessageParser<ProCTriditionalStyleEntryInfo> _parser = new MessageParser<ProCTriditionalStyleEntryInfo>(() => new ProCTriditionalStyleEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCTriditionalStyleLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProCTriditionalStyleLevelInfo.Parser);

	private readonly RepeatedField<ProCTriditionalStyleLevelInfo> LevelInfos_ = new RepeatedField<ProCTriditionalStyleLevelInfo>();

	public const int TotalPropsFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_TotalProps_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> TotalProps_ = new RepeatedField<ProDictionary>();

	public const int InfinitTopDamageFieldNumber = 4;

	private int InfinitTopDamage_;

	public const int StartTimeFieldNumber = 5;

	private long StartTime_;

	public const int ExtInfTopDamageFieldNumber = 6;

	private static readonly FieldCodec<ProDictionary> _repeated_ExtInfTopDamage_codec = FieldCodec.ForMessage(50u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ExtInfTopDamage_ = new RepeatedField<ProDictionary>();

	public const int ExtRewardRankFieldNumber = 7;

	private int ExtRewardRank_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCTriditionalStyleEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CTriditionalStyleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCTriditionalStyleLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> TotalProps => TotalProps_;

	[DebuggerNonUserCode]
	public int InfinitTopDamage
	{
		get
		{
			return InfinitTopDamage_;
		}
		set
		{
			InfinitTopDamage_ = value;
		}
	}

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
	public RepeatedField<ProDictionary> ExtInfTopDamage => ExtInfTopDamage_;

	[DebuggerNonUserCode]
	public int ExtRewardRank
	{
		get
		{
			return ExtRewardRank_;
		}
		set
		{
			ExtRewardRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleEntryInfo(ProCTriditionalStyleEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		LevelInfos_ = _1.LevelInfos_.Clone();
		TotalProps_ = _1.TotalProps_.Clone();
		InfinitTopDamage_ = _1.InfinitTopDamage_;
		StartTime_ = _1.StartTime_;
		ExtInfTopDamage_ = _1.ExtInfTopDamage_.Clone();
		ExtRewardRank_ = _1.ExtRewardRank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleEntryInfo Clone()
	{
		return new ProCTriditionalStyleEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCTriditionalStyleEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCTriditionalStyleEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (!TotalProps_.Equals(_1.TotalProps_))
		{
			return false;
		}
		if (InfinitTopDamage != _1.InfinitTopDamage)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (!ExtInfTopDamage_.Equals(_1.ExtInfTopDamage_))
		{
			return false;
		}
		if (ExtRewardRank != _1.ExtRewardRank)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
		num ^= TotalProps_.GetHashCode();
		if (InfinitTopDamage != 0)
		{
			num ^= InfinitTopDamage.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		num ^= ExtInfTopDamage_.GetHashCode();
		if (ExtRewardRank != 0)
		{
			num ^= ExtRewardRank.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		TotalProps_.WriteTo(_1, _repeated_TotalProps_codec);
		if (InfinitTopDamage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(InfinitTopDamage);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(StartTime);
		}
		ExtInfTopDamage_.WriteTo(_1, _repeated_ExtInfTopDamage_codec);
		if (ExtRewardRank != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ExtRewardRank);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		num += TotalProps_.CalculateSize(_repeated_TotalProps_codec);
		if (InfinitTopDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InfinitTopDamage);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		num += ExtInfTopDamage_.CalculateSize(_repeated_ExtInfTopDamage_codec);
		if (ExtRewardRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtRewardRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCTriditionalStyleEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			LevelInfos_.Add(_1.LevelInfos_);
			TotalProps_.Add(_1.TotalProps_);
			if (_1.InfinitTopDamage != 0)
			{
				InfinitTopDamage = _1.InfinitTopDamage;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			ExtInfTopDamage_.Add(_1.ExtInfTopDamage_);
			if (_1.ExtRewardRank != 0)
			{
				ExtRewardRank = _1.ExtRewardRank;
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
				Id = _1.ReadInt32();
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			case 26u:
				TotalProps_.AddEntriesFrom(_1, _repeated_TotalProps_codec);
				break;
			case 32u:
				InfinitTopDamage = _1.ReadInt32();
				break;
			case 40u:
				StartTime = _1.ReadInt64();
				break;
			case 50u:
				ExtInfTopDamage_.AddEntriesFrom(_1, _repeated_ExtInfTopDamage_codec);
				break;
			case 56u:
				ExtRewardRank = _1.ReadInt32();
				break;
			}
		}
	}
}
