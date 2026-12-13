using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaSeasonRefreshNtf : IMessage<ArenaSeasonRefreshNtf>, IMessage, IEquatable<ArenaSeasonRefreshNtf>, IDeepCloneable<ArenaSeasonRefreshNtf>
{
	private static readonly MessageParser<ArenaSeasonRefreshNtf> _parser = new MessageParser<ArenaSeasonRefreshNtf>(() => new ArenaSeasonRefreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int NextMapIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_NextMapIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> NextMapIds_ = new RepeatedField<int>();

	public const int SeasonIdFieldNumber = 2;

	private int SeasonId_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int ArenaPointFieldNumber = 4;

	private int ArenaPoint_;

	public const int IsRoundRobinFieldNumber = 5;

	private bool IsRoundRobin_;

	public const int RoundFieldNumber = 6;

	private int Round_;

	public const int HistoryInfoFieldNumber = 7;

	private ProArenaHistoryInfo HistoryInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaSeasonRefreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> NextMapIds => NextMapIds_;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaPoint
	{
		get
		{
			return ArenaPoint_;
		}
		set
		{
			ArenaPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRoundRobin
	{
		get
		{
			return IsRoundRobin_;
		}
		set
		{
			IsRoundRobin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaHistoryInfo HistoryInfo
	{
		get
		{
			return HistoryInfo_;
		}
		set
		{
			HistoryInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaSeasonRefreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public ArenaSeasonRefreshNtf(ArenaSeasonRefreshNtf _1)
		: this()
	{
		NextMapIds_ = _1.NextMapIds_.Clone();
		SeasonId_ = _1.SeasonId_;
		Level_ = _1.Level_;
		ArenaPoint_ = _1.ArenaPoint_;
		IsRoundRobin_ = _1.IsRoundRobin_;
		Round_ = _1.Round_;
		HistoryInfo_ = ((_1.HistoryInfo_ != null) ? _1.HistoryInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSeasonRefreshNtf Clone()
	{
		return new ArenaSeasonRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaSeasonRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSeasonRefreshNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!NextMapIds_.Equals(_1.NextMapIds_))
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (ArenaPoint != _1.ArenaPoint)
		{
			return false;
		}
		if (IsRoundRobin != _1.IsRoundRobin)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (!object.Equals(HistoryInfo, _1.HistoryInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NextMapIds_.GetHashCode();
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (ArenaPoint != 0)
		{
			num ^= ArenaPoint.GetHashCode();
		}
		if (IsRoundRobin)
		{
			num ^= IsRoundRobin.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (HistoryInfo_ != null)
		{
			num ^= HistoryInfo.GetHashCode();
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
		NextMapIds_.WriteTo(_1, _repeated_NextMapIds_codec);
		if (SeasonId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SeasonId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (ArenaPoint != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ArenaPoint);
		}
		if (IsRoundRobin)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsRoundRobin);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Round);
		}
		if (HistoryInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(HistoryInfo);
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
		num += NextMapIds_.CalculateSize(_repeated_NextMapIds_codec);
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (ArenaPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaPoint);
		}
		if (IsRoundRobin)
		{
			num += 2;
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (HistoryInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HistoryInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaSeasonRefreshNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		NextMapIds_.Add(_1.NextMapIds_);
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.ArenaPoint != 0)
		{
			ArenaPoint = _1.ArenaPoint;
		}
		if (_1.IsRoundRobin)
		{
			IsRoundRobin = _1.IsRoundRobin;
		}
		if (_1.Round != 0)
		{
			Round = _1.Round;
		}
		if (_1.HistoryInfo_ != null)
		{
			if (HistoryInfo_ == null)
			{
				HistoryInfo_ = new ProArenaHistoryInfo();
			}
			HistoryInfo.MergeFrom(_1.HistoryInfo);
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
			case 10u:
				NextMapIds_.AddEntriesFrom(_1, _repeated_NextMapIds_codec);
				break;
			case 16u:
				SeasonId = _1.ReadInt32();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
				ArenaPoint = _1.ReadInt32();
				break;
			case 40u:
				IsRoundRobin = _1.ReadBool();
				break;
			case 48u:
				Round = _1.ReadInt32();
				break;
			case 58u:
				if (HistoryInfo_ == null)
				{
					HistoryInfo_ = new ProArenaHistoryInfo();
				}
				_1.ReadMessage(HistoryInfo_);
				break;
			}
		}
	}
}
