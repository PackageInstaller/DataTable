using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaReportPlayerSimpleInfo : IMessage<ProPeakArenaReportPlayerSimpleInfo>, IMessage, IEquatable<ProPeakArenaReportPlayerSimpleInfo>, IDeepCloneable<ProPeakArenaReportPlayerSimpleInfo>
{
	private static readonly MessageParser<ProPeakArenaReportPlayerSimpleInfo> _parser = new MessageParser<ProPeakArenaReportPlayerSimpleInfo>(() => new ProPeakArenaReportPlayerSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpleInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpleInfo_;

	public const int GradeFieldNumber = 2;

	private int Grade_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int TotalDamageFieldNumber = 4;

	private int TotalDamage_;

	public const int StarFieldNumber = 5;

	private int Star_;

	public const int MatchWinCountFieldNumber = 6;

	private int MatchWinCount_;

	public const int AchieveTagIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaReportPlayerSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(177);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo SimpleInfo
	{
		get
		{
			return SimpleInfo_;
		}
		set
		{
			SimpleInfo_ = value;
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
	public int TotalDamage
	{
		get
		{
			return TotalDamage_;
		}
		set
		{
			TotalDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MatchWinCount
	{
		get
		{
			return MatchWinCount_;
		}
		set
		{
			MatchWinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo(ProPeakArenaReportPlayerSimpleInfo _1)
		: this()
	{
		SimpleInfo_ = ((_1.SimpleInfo_ != null) ? _1.SimpleInfo_.Clone() : null);
		Grade_ = _1.Grade_;
		Score_ = _1.Score_;
		TotalDamage_ = _1.TotalDamage_;
		Star_ = _1.Star_;
		MatchWinCount_ = _1.MatchWinCount_;
		AchieveTagIds_ = _1.AchieveTagIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo Clone()
	{
		return new ProPeakArenaReportPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaReportPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaReportPlayerSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpleInfo, _1.SimpleInfo))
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
		if (TotalDamage != _1.TotalDamage)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (MatchWinCount != _1.MatchWinCount)
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(_1.AchieveTagIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SimpleInfo_ != null)
		{
			num ^= SimpleInfo.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (TotalDamage != 0)
		{
			num ^= TotalDamage.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (MatchWinCount != 0)
		{
			num ^= MatchWinCount.GetHashCode();
		}
		num ^= AchieveTagIds_.GetHashCode();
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
		if (SimpleInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SimpleInfo);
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
		if (TotalDamage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalDamage);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Star);
		}
		if (MatchWinCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MatchWinCount);
		}
		AchieveTagIds_.WriteTo(_1, _repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpleInfo);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (TotalDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDamage);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (MatchWinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchWinCount);
		}
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaReportPlayerSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProPlayerSimplestInfo();
			}
			SimpleInfo.MergeFrom(_1.SimpleInfo);
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.TotalDamage != 0)
		{
			TotalDamage = _1.TotalDamage;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
		}
		if (_1.MatchWinCount != 0)
		{
			MatchWinCount = _1.MatchWinCount;
		}
		AchieveTagIds_.Add(_1.AchieveTagIds_);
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
			case 10u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(SimpleInfo_);
				break;
			case 16u:
				Grade = _1.ReadInt32();
				break;
			case 24u:
				Score = _1.ReadInt32();
				break;
			case 32u:
				TotalDamage = _1.ReadInt32();
				break;
			case 40u:
				Star = _1.ReadInt32();
				break;
			case 48u:
				MatchWinCount = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				AchieveTagIds_.AddEntriesFrom(_1, _repeated_AchieveTagIds_codec);
				break;
			}
		}
	}
}
