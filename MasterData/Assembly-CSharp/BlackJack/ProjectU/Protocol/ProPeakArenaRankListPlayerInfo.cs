using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaRankListPlayerInfo : IMessage<ProPeakArenaRankListPlayerInfo>, IMessage, IEquatable<ProPeakArenaRankListPlayerInfo>, IDeepCloneable<ProPeakArenaRankListPlayerInfo>
{
	private static readonly MessageParser<ProPeakArenaRankListPlayerInfo> _parser = new MessageParser<ProPeakArenaRankListPlayerInfo>(() => new ProPeakArenaRankListPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string Name_ = "";

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int HeadIconFieldNumber = 3;

	private long HeadIcon_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int StarFieldNumber = 5;

	private int Star_;

	public const int GradeFieldNumber = 6;

	private int Grade_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaRankListPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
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
	public ProPeakArenaRankListPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaRankListPlayerInfo(ProPeakArenaRankListPlayerInfo _1)
		: this()
	{
		Name_ = _1.Name_;
		Level_ = _1.Level_;
		HeadIcon_ = _1.HeadIcon_;
		Score_ = _1.Score_;
		Star_ = _1.Star_;
		Grade_ = _1.Grade_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaRankListPlayerInfo Clone()
	{
		return new ProPeakArenaRankListPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaRankListPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaRankListPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Name);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(HeadIcon);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Star);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(48);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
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
	public void MergeFrom(ProPeakArenaRankListPlayerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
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
				Name = _1.ReadString();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				HeadIcon = _1.ReadInt64();
				break;
			case 32u:
				Score = _1.ReadInt32();
				break;
			case 40u:
				Star = _1.ReadInt32();
				break;
			case 48u:
				Grade = _1.ReadInt32();
				break;
			}
		}
	}
}
