using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBuddhaUnitInfo : IMessage<ProBuddhaUnitInfo>, IMessage, IEquatable<ProBuddhaUnitInfo>, IDeepCloneable<ProBuddhaUnitInfo>
{
	private static readonly MessageParser<ProBuddhaUnitInfo> _parser = new MessageParser<ProBuddhaUnitInfo>(() => new ProBuddhaUnitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int NextRefreshTimeFieldNumber = 2;

	private long NextRefreshTime_;

	public const int TodayDailyLevelIdFieldNumber = 3;

	private int TodayDailyLevelId_;

	public const int SupportPointFieldNumber = 4;

	private int SupportPoint_;

	public const int BoughtAffixIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BoughtAffixIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> BoughtAffixIds_ = new RepeatedField<int>();

	public const int LevelGroupInfosFieldNumber = 6;

	private static readonly FieldCodec<ProBuddhaLevelGroupInfo> _repeated_LevelGroupInfos_codec = FieldCodec.ForMessage(50u, ProBuddhaLevelGroupInfo.Parser);

	private readonly RepeatedField<ProBuddhaLevelGroupInfo> LevelGroupInfos_ = new RepeatedField<ProBuddhaLevelGroupInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBuddhaUnitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(10);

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
	public long NextRefreshTime
	{
		get
		{
			return NextRefreshTime_;
		}
		set
		{
			NextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TodayDailyLevelId
	{
		get
		{
			return TodayDailyLevelId_;
		}
		set
		{
			TodayDailyLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SupportPoint
	{
		get
		{
			return SupportPoint_;
		}
		set
		{
			SupportPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BoughtAffixIds => BoughtAffixIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBuddhaLevelGroupInfo> LevelGroupInfos => LevelGroupInfos_;

	[DebuggerNonUserCode]
	public ProBuddhaUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBuddhaUnitInfo(ProBuddhaUnitInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		NextRefreshTime_ = _1.NextRefreshTime_;
		TodayDailyLevelId_ = _1.TodayDailyLevelId_;
		SupportPoint_ = _1.SupportPoint_;
		BoughtAffixIds_ = _1.BoughtAffixIds_.Clone();
		LevelGroupInfos_ = _1.LevelGroupInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBuddhaUnitInfo Clone()
	{
		return new ProBuddhaUnitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBuddhaUnitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBuddhaUnitInfo _1)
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
		if (NextRefreshTime != _1.NextRefreshTime)
		{
			return false;
		}
		if (TodayDailyLevelId != _1.TodayDailyLevelId)
		{
			return false;
		}
		if (SupportPoint != _1.SupportPoint)
		{
			return false;
		}
		if (!BoughtAffixIds_.Equals(_1.BoughtAffixIds_))
		{
			return false;
		}
		if (!LevelGroupInfos_.Equals(_1.LevelGroupInfos_))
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
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		if (TodayDailyLevelId != 0)
		{
			num ^= TodayDailyLevelId.GetHashCode();
		}
		if (SupportPoint != 0)
		{
			num ^= SupportPoint.GetHashCode();
		}
		num ^= BoughtAffixIds_.GetHashCode();
		num ^= LevelGroupInfos_.GetHashCode();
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
		if (NextRefreshTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(NextRefreshTime);
		}
		if (TodayDailyLevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TodayDailyLevelId);
		}
		if (SupportPoint != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SupportPoint);
		}
		BoughtAffixIds_.WriteTo(_1, _repeated_BoughtAffixIds_codec);
		LevelGroupInfos_.WriteTo(_1, _repeated_LevelGroupInfos_codec);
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
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (TodayDailyLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayDailyLevelId);
		}
		if (SupportPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SupportPoint);
		}
		num += BoughtAffixIds_.CalculateSize(_repeated_BoughtAffixIds_codec);
		num += LevelGroupInfos_.CalculateSize(_repeated_LevelGroupInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBuddhaUnitInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.NextRefreshTime != 0L)
			{
				NextRefreshTime = _1.NextRefreshTime;
			}
			if (_1.TodayDailyLevelId != 0)
			{
				TodayDailyLevelId = _1.TodayDailyLevelId;
			}
			if (_1.SupportPoint != 0)
			{
				SupportPoint = _1.SupportPoint;
			}
			BoughtAffixIds_.Add(_1.BoughtAffixIds_);
			LevelGroupInfos_.Add(_1.LevelGroupInfos_);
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
			case 16u:
				NextRefreshTime = _1.ReadInt64();
				break;
			case 24u:
				TodayDailyLevelId = _1.ReadInt32();
				break;
			case 32u:
				SupportPoint = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				BoughtAffixIds_.AddEntriesFrom(_1, _repeated_BoughtAffixIds_codec);
				break;
			case 50u:
				LevelGroupInfos_.AddEntriesFrom(_1, _repeated_LevelGroupInfos_codec);
				break;
			}
		}
	}
}
