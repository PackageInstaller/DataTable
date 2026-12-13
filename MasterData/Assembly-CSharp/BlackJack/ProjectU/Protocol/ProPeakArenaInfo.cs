using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaInfo : IMessage<ProPeakArenaInfo>, IMessage, IEquatable<ProPeakArenaInfo>, IDeepCloneable<ProPeakArenaInfo>
{
	private static readonly MessageParser<ProPeakArenaInfo> _parser = new MessageParser<ProPeakArenaInfo>(() => new ProPeakArenaInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int GradeFieldNumber = 2;

	private int Grade_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int WinsFieldNumber = 4;

	private int Wins_;

	public const int PlayOffRankFieldNumber = 5;

	private int PlayOffRank_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Wins
	{
		get
		{
			return Wins_;
		}
		set
		{
			Wins_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayOffRank
	{
		get
		{
			return PlayOffRank_;
		}
		set
		{
			PlayOffRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaInfo(ProPeakArenaInfo _1)
		: this()
	{
		SeasonId_ = _1.SeasonId_;
		Grade_ = _1.Grade_;
		Score_ = _1.Score_;
		Wins_ = _1.Wins_;
		PlayOffRank_ = _1.PlayOffRank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaInfo Clone()
	{
		return new ProPeakArenaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Wins != _1.Wins)
		{
			return false;
		}
		if (PlayOffRank != _1.PlayOffRank)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Wins != 0)
		{
			num ^= Wins.GetHashCode();
		}
		if (PlayOffRank != 0)
		{
			num ^= PlayOffRank.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeasonId);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Grade);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Score);
		}
		if (Wins != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Wins);
		}
		if (PlayOffRank != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PlayOffRank);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Wins != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Wins);
		}
		if (PlayOffRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayOffRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.Wins != 0)
			{
				Wins = _1.Wins;
			}
			if (_1.PlayOffRank != 0)
			{
				PlayOffRank = _1.PlayOffRank;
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
				SeasonId = _1.ReadInt32();
				break;
			case 16u:
				Grade = _1.ReadInt32();
				break;
			case 24u:
				Score = _1.ReadInt32();
				break;
			case 32u:
				Wins = _1.ReadInt32();
				break;
			case 40u:
				PlayOffRank = _1.ReadInt32();
				break;
			}
		}
	}
}
