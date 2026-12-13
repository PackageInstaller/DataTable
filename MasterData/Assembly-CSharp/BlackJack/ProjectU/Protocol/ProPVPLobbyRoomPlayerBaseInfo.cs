using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPVPLobbyRoomPlayerBaseInfo : IMessage<ProPVPLobbyRoomPlayerBaseInfo>, IMessage, IEquatable<ProPVPLobbyRoomPlayerBaseInfo>, IDeepCloneable<ProPVPLobbyRoomPlayerBaseInfo>
{
	private static readonly MessageParser<ProPVPLobbyRoomPlayerBaseInfo> _parser = new MessageParser<ProPVPLobbyRoomPlayerBaseInfo>(() => new ProPVPLobbyRoomPlayerBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int AchieveTagIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	public const int BaseInfoFieldNumber = 2;

	private ProPlayerSimplestInfo BaseInfo_;

	public const int GradeFieldNumber = 3;

	private int Grade_;

	public const int IsHostFieldNumber = 4;

	private bool IsHost_;

	public const int ScoreFieldNumber = 5;

	private int Score_;

	public const int StarFieldNumber = 6;

	private int Star_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPVPLobbyRoomPlayerBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo BaseInfo
	{
		get
		{
			return BaseInfo_;
		}
		set
		{
			BaseInfo_ = value;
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
	public bool IsHost
	{
		get
		{
			return IsHost_;
		}
		set
		{
			IsHost_ = value;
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
	public ProPVPLobbyRoomPlayerBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomPlayerBaseInfo(ProPVPLobbyRoomPlayerBaseInfo _1)
		: this()
	{
		AchieveTagIds_ = _1.AchieveTagIds_.Clone();
		BaseInfo_ = ((_1.BaseInfo_ != null) ? _1.BaseInfo_.Clone() : null);
		Grade_ = _1.Grade_;
		IsHost_ = _1.IsHost_;
		Score_ = _1.Score_;
		Star_ = _1.Star_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomPlayerBaseInfo Clone()
	{
		return new ProPVPLobbyRoomPlayerBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPVPLobbyRoomPlayerBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomPlayerBaseInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!AchieveTagIds_.Equals(_1.AchieveTagIds_))
		{
			return false;
		}
		if (!object.Equals(BaseInfo, _1.BaseInfo))
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (IsHost != _1.IsHost)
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
		num ^= AchieveTagIds_.GetHashCode();
		if (BaseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (IsHost)
		{
			num ^= IsHost.GetHashCode();
		}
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
		AchieveTagIds_.WriteTo(_1, _repeated_AchieveTagIds_codec);
		if (BaseInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BaseInfo);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Grade);
		}
		if (IsHost)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsHost);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(48);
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
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		if (BaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (IsHost)
		{
			num += 2;
		}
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
	public void MergeFrom(ProPVPLobbyRoomPlayerBaseInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		AchieveTagIds_.Add(_1.AchieveTagIds_);
		if (_1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProPlayerSimplestInfo();
			}
			BaseInfo.MergeFrom(_1.BaseInfo);
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
		}
		if (_1.IsHost)
		{
			IsHost = _1.IsHost;
		}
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
			case 8u:
			case 10u:
				AchieveTagIds_.AddEntriesFrom(_1, _repeated_AchieveTagIds_codec);
				break;
			case 18u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(BaseInfo_);
				break;
			case 24u:
				Grade = _1.ReadInt32();
				break;
			case 32u:
				IsHost = _1.ReadBool();
				break;
			case 40u:
				Score = _1.ReadInt32();
				break;
			case 48u:
				Star = _1.ReadInt32();
				break;
			}
		}
	}
}
