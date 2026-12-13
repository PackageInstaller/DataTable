using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaRankListUserSummary : IMessage<ProPeakArenaRankListUserSummary>, IMessage, IEquatable<ProPeakArenaRankListUserSummary>, IDeepCloneable<ProPeakArenaRankListUserSummary>
{
	private static readonly MessageParser<ProPeakArenaRankListUserSummary> _parser = new MessageParser<ProPeakArenaRankListUserSummary>(() => new ProPeakArenaRankListUserSummary());

	private UnknownFieldSet _unknownFields;

	public const int UserSummaryFieldNumber = 1;

	private ProUserSummary UserSummary_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int GradeFieldNumber = 4;

	private int Grade_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaRankListUserSummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary UserSummary
	{
		get
		{
			return UserSummary_;
		}
		set
		{
			UserSummary_ = value;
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
	public ProPeakArenaRankListUserSummary()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaRankListUserSummary(ProPeakArenaRankListUserSummary _1)
		: this()
	{
		UserSummary_ = ((_1.UserSummary_ != null) ? _1.UserSummary_.Clone() : null);
		Score_ = _1.Score_;
		Star_ = _1.Star_;
		Grade_ = _1.Grade_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaRankListUserSummary Clone()
	{
		return new ProPeakArenaRankListUserSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaRankListUserSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaRankListUserSummary _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(UserSummary, _1.UserSummary))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserSummary_ != null)
		{
			num ^= UserSummary.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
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
		if (UserSummary_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(UserSummary);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Star);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Grade);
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
		if (UserSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSummary);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaRankListUserSummary _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserSummary_ != null)
		{
			if (UserSummary_ == null)
			{
				UserSummary_ = new ProUserSummary();
			}
			UserSummary.MergeFrom(_1.UserSummary);
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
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
			case 10u:
				if (UserSummary_ == null)
				{
					UserSummary_ = new ProUserSummary();
				}
				_1.ReadMessage(UserSummary_);
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			case 24u:
				Star = _1.ReadInt32();
				break;
			case 32u:
				Grade = _1.ReadInt32();
				break;
			}
		}
	}
}
