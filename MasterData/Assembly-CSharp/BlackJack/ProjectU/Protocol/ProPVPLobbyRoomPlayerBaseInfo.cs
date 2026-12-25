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
	public ProPVPLobbyRoomPlayerBaseInfo(ProPVPLobbyRoomPlayerBaseInfo p1)
		: this()
	{
		AchieveTagIds_ = p1.AchieveTagIds_.Clone();
		BaseInfo_ = ((p1.BaseInfo_ != null) ? p1.BaseInfo_.Clone() : null);
		Grade_ = p1.Grade_;
		IsHost_ = p1.IsHost_;
		Score_ = p1.Score_;
		Star_ = p1.Star_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomPlayerBaseInfo Clone()
	{
		return new ProPVPLobbyRoomPlayerBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPVPLobbyRoomPlayerBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomPlayerBaseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!AchieveTagIds_.Equals(p1.AchieveTagIds_))
		{
			return false;
		}
		if (!object.Equals(BaseInfo, p1.BaseInfo))
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (IsHost != p1.IsHost)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		AchieveTagIds_.WriteTo(p1, _repeated_AchieveTagIds_codec);
		if (BaseInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BaseInfo);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Grade);
		}
		if (IsHost)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsHost);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Star);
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
	public void MergeFrom(ProPVPLobbyRoomPlayerBaseInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		AchieveTagIds_.Add(p1.AchieveTagIds_);
		if (p1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProPlayerSimplestInfo();
			}
			BaseInfo.MergeFrom(p1.BaseInfo);
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		if (p1.IsHost)
		{
			IsHost = p1.IsHost;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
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
			case 8u:
			case 10u:
				AchieveTagIds_.AddEntriesFrom(p1, _repeated_AchieveTagIds_codec);
				break;
			case 18u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(BaseInfo_);
				break;
			case 24u:
				Grade = p1.ReadInt32();
				break;
			case 32u:
				IsHost = p1.ReadBool();
				break;
			case 40u:
				Score = p1.ReadInt32();
				break;
			case 48u:
				Star = p1.ReadInt32();
				break;
			}
		}
	}
}
