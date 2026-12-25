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
	public ProPeakArenaReportPlayerSimpleInfo(ProPeakArenaReportPlayerSimpleInfo p1)
		: this()
	{
		SimpleInfo_ = ((p1.SimpleInfo_ != null) ? p1.SimpleInfo_.Clone() : null);
		Grade_ = p1.Grade_;
		Score_ = p1.Score_;
		TotalDamage_ = p1.TotalDamage_;
		Star_ = p1.Star_;
		MatchWinCount_ = p1.MatchWinCount_;
		AchieveTagIds_ = p1.AchieveTagIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo Clone()
	{
		return new ProPeakArenaReportPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaReportPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaReportPlayerSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpleInfo, p1.SimpleInfo))
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (TotalDamage != p1.TotalDamage)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (MatchWinCount != p1.MatchWinCount)
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(p1.AchieveTagIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SimpleInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SimpleInfo);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Grade);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		if (TotalDamage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TotalDamage);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Star);
		}
		if (MatchWinCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MatchWinCount);
		}
		AchieveTagIds_.WriteTo(p1, _repeated_AchieveTagIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPeakArenaReportPlayerSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProPlayerSimplestInfo();
			}
			SimpleInfo.MergeFrom(p1.SimpleInfo);
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.TotalDamage != 0)
		{
			TotalDamage = p1.TotalDamage;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		if (p1.MatchWinCount != 0)
		{
			MatchWinCount = p1.MatchWinCount;
		}
		AchieveTagIds_.Add(p1.AchieveTagIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(SimpleInfo_);
				break;
			case 16u:
				Grade = p1.ReadInt32();
				break;
			case 24u:
				Score = p1.ReadInt32();
				break;
			case 32u:
				TotalDamage = p1.ReadInt32();
				break;
			case 40u:
				Star = p1.ReadInt32();
				break;
			case 48u:
				MatchWinCount = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				AchieveTagIds_.AddEntriesFrom(p1, _repeated_AchieveTagIds_codec);
				break;
			}
		}
	}
}
