using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPVPLobbyPlayerSimpleInfo : IMessage<ProPVPLobbyPlayerSimpleInfo>, IMessage, IEquatable<ProPVPLobbyPlayerSimpleInfo>, IDeepCloneable<ProPVPLobbyPlayerSimpleInfo>
{
	private static readonly MessageParser<ProPVPLobbyPlayerSimpleInfo> _parser = new MessageParser<ProPVPLobbyPlayerSimpleInfo>(() => new ProPVPLobbyPlayerSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpleInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpleInfo_;

	public const int GradeFieldNumber = 2;

	private int Grade_;

	public const int AchieveTagIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int StarFieldNumber = 5;

	private int Star_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPVPLobbyPlayerSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(31);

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
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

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
	public ProPVPLobbyPlayerSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyPlayerSimpleInfo(ProPVPLobbyPlayerSimpleInfo _1)
		: this()
	{
		SimpleInfo_ = ((_1.SimpleInfo_ != null) ? _1.SimpleInfo_.Clone() : null);
		Grade_ = _1.Grade_;
		AchieveTagIds_ = _1.AchieveTagIds_.Clone();
		Score_ = _1.Score_;
		Star_ = _1.Star_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyPlayerSimpleInfo Clone()
	{
		return new ProPVPLobbyPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPVPLobbyPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyPlayerSimpleInfo _1)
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
		if (!AchieveTagIds_.Equals(_1.AchieveTagIds_))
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
		num ^= AchieveTagIds_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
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
		AchieveTagIds_.WriteTo(_1, _repeated_AchieveTagIds_codec);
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
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPVPLobbyPlayerSimpleInfo _1)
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
		AchieveTagIds_.Add(_1.AchieveTagIds_);
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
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
			case 26u:
				AchieveTagIds_.AddEntriesFrom(_1, _repeated_AchieveTagIds_codec);
				break;
			case 32u:
				Score = _1.ReadInt32();
				break;
			case 40u:
				Star = _1.ReadInt32();
				break;
			}
		}
	}
}
