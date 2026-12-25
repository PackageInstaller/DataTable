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
	public ProClimbTowerGlobalGameInfo(ProClimbTowerGlobalGameInfo p1)
		: this()
	{
		TowerId_ = p1.TowerId_;
		EventCompletedCountRecord_ = p1.EventCompletedCountRecord_.Clone();
		DailyChallengeCount_ = p1.DailyChallengeCount_;
		UnlockedDifficulty_ = p1.UnlockedDifficulty_;
		FinishCount_ = p1.FinishCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerGlobalGameInfo Clone()
	{
		return new ProClimbTowerGlobalGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerGlobalGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerGlobalGameInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (!EventCompletedCountRecord.Equals(p1.EventCompletedCountRecord))
		{
			return false;
		}
		if (DailyChallengeCount != p1.DailyChallengeCount)
		{
			return false;
		}
		if (UnlockedDifficulty != p1.UnlockedDifficulty)
		{
			return false;
		}
		if (FinishCount != p1.FinishCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TowerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TowerId);
		}
		EventCompletedCountRecord_.WriteTo(p1, _map_EventCompletedCountRecord_codec);
		if (DailyChallengeCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DailyChallengeCount);
		}
		if (UnlockedDifficulty != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockedDifficulty);
		}
		if (FinishCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FinishCount);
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
	public void MergeFrom(ProClimbTowerGlobalGameInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TowerId != 0)
			{
				TowerId = p1.TowerId;
			}
			EventCompletedCountRecord_.Add(p1.EventCompletedCountRecord_);
			if (p1.DailyChallengeCount != 0)
			{
				DailyChallengeCount = p1.DailyChallengeCount;
			}
			if (p1.UnlockedDifficulty != 0)
			{
				UnlockedDifficulty = p1.UnlockedDifficulty;
			}
			if (p1.FinishCount != 0)
			{
				FinishCount = p1.FinishCount;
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
				TowerId = p1.ReadInt32();
				break;
			case 18u:
				EventCompletedCountRecord_.AddEntriesFrom(p1, _map_EventCompletedCountRecord_codec);
				break;
			case 24u:
				DailyChallengeCount = p1.ReadInt32();
				break;
			case 32u:
				UnlockedDifficulty = p1.ReadInt32();
				break;
			case 40u:
				FinishCount = p1.ReadInt32();
				break;
			}
		}
	}
}
