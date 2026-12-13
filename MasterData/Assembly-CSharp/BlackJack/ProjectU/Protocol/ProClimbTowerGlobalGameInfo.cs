using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerGlobalGameInfo : IMessage<ProClimbTowerGlobalGameInfo>, IMessage, IEquatable<ProClimbTowerGlobalGameInfo>, IDeepCloneable<ProClimbTowerGlobalGameInfo>
{
	private static readonly MessageParser<ProClimbTowerGlobalGameInfo> _parser = new MessageParser<ProClimbTowerGlobalGameInfo>(() => new ProClimbTowerGlobalGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int EventCompletedCountRecordFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_EventCompletedCountRecord_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> EventCompletedCountRecord_ = new MapField<int, int>();

	public const int DailyChallengeCountFieldNumber = 3;

	private int DailyChallengeCount_;

	public const int UnlockedDifficultyFieldNumber = 4;

	private int UnlockedDifficulty_;

	public const int FinishCountFieldNumber = 5;

	private int FinishCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerGlobalGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(218);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> EventCompletedCountRecord => EventCompletedCountRecord_;

	[DebuggerNonUserCode]
	public int DailyChallengeCount
	{
		get
		{
			return DailyChallengeCount_;
		}
		set
		{
			DailyChallengeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockedDifficulty
	{
		get
		{
			return UnlockedDifficulty_;
		}
		set
		{
			UnlockedDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FinishCount
	{
		get
		{
			return FinishCount_;
		}
		set
		{
			FinishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerGlobalGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerGlobalGameInfo(ProClimbTowerGlobalGameInfo _1)
		: this()
	{
		TowerId_ = _1.TowerId_;
		EventCompletedCountRecord_ = _1.EventCompletedCountRecord_.Clone();
		DailyChallengeCount_ = _1.DailyChallengeCount_;
		UnlockedDifficulty_ = _1.UnlockedDifficulty_;
		FinishCount_ = _1.FinishCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerGlobalGameInfo Clone()
	{
		return new ProClimbTowerGlobalGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerGlobalGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerGlobalGameInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (!EventCompletedCountRecord.Equals(_1.EventCompletedCountRecord))
		{
			return false;
		}
		if (DailyChallengeCount != _1.DailyChallengeCount)
		{
			return false;
		}
		if (UnlockedDifficulty != _1.UnlockedDifficulty)
		{
			return false;
		}
		if (FinishCount != _1.FinishCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		num ^= EventCompletedCountRecord.GetHashCode();
		if (DailyChallengeCount != 0)
		{
			num ^= DailyChallengeCount.GetHashCode();
		}
		if (UnlockedDifficulty != 0)
		{
			num ^= UnlockedDifficulty.GetHashCode();
		}
		if (FinishCount != 0)
		{
			num ^= FinishCount.GetHashCode();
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
		if (TowerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TowerId);
		}
		EventCompletedCountRecord_.WriteTo(_1, _map_EventCompletedCountRecord_codec);
		if (DailyChallengeCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DailyChallengeCount);
		}
		if (UnlockedDifficulty != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockedDifficulty);
		}
		if (FinishCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FinishCount);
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
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		num += EventCompletedCountRecord_.CalculateSize(_map_EventCompletedCountRecord_codec);
		if (DailyChallengeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyChallengeCount);
		}
		if (UnlockedDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockedDifficulty);
		}
		if (FinishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerGlobalGameInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TowerId != 0)
			{
				TowerId = _1.TowerId;
			}
			EventCompletedCountRecord_.Add(_1.EventCompletedCountRecord_);
			if (_1.DailyChallengeCount != 0)
			{
				DailyChallengeCount = _1.DailyChallengeCount;
			}
			if (_1.UnlockedDifficulty != 0)
			{
				UnlockedDifficulty = _1.UnlockedDifficulty;
			}
			if (_1.FinishCount != 0)
			{
				FinishCount = _1.FinishCount;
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
				TowerId = _1.ReadInt32();
				break;
			case 18u:
				EventCompletedCountRecord_.AddEntriesFrom(_1, _map_EventCompletedCountRecord_codec);
				break;
			case 24u:
				DailyChallengeCount = _1.ReadInt32();
				break;
			case 32u:
				UnlockedDifficulty = _1.ReadInt32();
				break;
			case 40u:
				FinishCount = _1.ReadInt32();
				break;
			}
		}
	}
}
