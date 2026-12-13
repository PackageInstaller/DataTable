using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleStageRecordGuildInfo : IMessage<ProGuildBattleStageRecordGuildInfo>, IMessage, IEquatable<ProGuildBattleStageRecordGuildInfo>, IDeepCloneable<ProGuildBattleStageRecordGuildInfo>
{
	private static readonly MessageParser<ProGuildBattleStageRecordGuildInfo> _parser = new MessageParser<ProGuildBattleStageRecordGuildInfo>(() => new ProGuildBattleStageRecordGuildInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int GuildNameFieldNumber = 2;

	private string GuildName_ = "";

	public const int ChairmanFieldNumber = 3;

	private ProPlayerSimplestInfo Chairman_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int DistanceFieldNumber = 5;

	private int Distance_;

	public const int LastDistanceFieldNumber = 6;

	private int LastDistance_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleStageRecordGuildInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(272);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return GuildName_;
		}
		set
		{
			GuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo Chairman
	{
		get
		{
			return Chairman_;
		}
		set
		{
			Chairman_ = value;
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
	public int Distance
	{
		get
		{
			return Distance_;
		}
		set
		{
			Distance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastDistance
	{
		get
		{
			return LastDistance_;
		}
		set
		{
			LastDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordGuildInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordGuildInfo(ProGuildBattleStageRecordGuildInfo _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		GuildName_ = _1.GuildName_;
		Chairman_ = ((_1.Chairman_ != null) ? _1.Chairman_.Clone() : null);
		Score_ = _1.Score_;
		Distance_ = _1.Distance_;
		LastDistance_ = _1.LastDistance_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordGuildInfo Clone()
	{
		return new ProGuildBattleStageRecordGuildInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleStageRecordGuildInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleStageRecordGuildInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (GuildName != _1.GuildName)
		{
			return false;
		}
		if (!object.Equals(Chairman, _1.Chairman))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Distance != _1.Distance)
		{
			return false;
		}
		if (LastDistance != _1.LastDistance)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (Chairman_ != null)
		{
			num ^= Chairman.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Distance != 0)
		{
			num ^= Distance.GetHashCode();
		}
		if (LastDistance != 0)
		{
			num ^= LastDistance.GetHashCode();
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
		}
		if (GuildName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(GuildName);
		}
		if (Chairman_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Chairman);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Score);
		}
		if (Distance != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Distance);
		}
		if (LastDistance != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LastDistance);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (Chairman_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Chairman);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Distance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Distance);
		}
		if (LastDistance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastDistance);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleStageRecordGuildInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GuildId != 0L)
		{
			GuildId = _1.GuildId;
		}
		if (_1.GuildName.Length != 0)
		{
			GuildName = _1.GuildName;
		}
		if (_1.Chairman_ != null)
		{
			if (Chairman_ == null)
			{
				Chairman_ = new ProPlayerSimplestInfo();
			}
			Chairman.MergeFrom(_1.Chairman);
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.Distance != 0)
		{
			Distance = _1.Distance;
		}
		if (_1.LastDistance != 0)
		{
			LastDistance = _1.LastDistance;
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
				GuildId = _1.ReadUInt64();
				break;
			case 18u:
				GuildName = _1.ReadString();
				break;
			case 26u:
				if (Chairman_ == null)
				{
					Chairman_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(Chairman_);
				break;
			case 32u:
				Score = _1.ReadInt32();
				break;
			case 40u:
				Distance = _1.ReadInt32();
				break;
			case 48u:
				LastDistance = _1.ReadInt32();
				break;
			}
		}
	}
}
