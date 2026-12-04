using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class RankData : IMessage<RankData>, IMessage, IEquatable<RankData>, IDeepCloneable<RankData>
{
	private static readonly MessageParser<RankData> _parser = new MessageParser<RankData>(() => new RankData());

	private UnknownFieldSet _unknownFields;

	public const int TimeStampFieldNumber = 1;

	private long timeStamp_;

	public const int DataIdFieldNumber = 2;

	private long dataId_;

	public const int ScoreFieldNumber = 3;

	private long score_;

	public const int RankTypeFieldNumber = 4;

	private int rankType_;

	public const int DataTypeFieldNumber = 5;

	private int dataType_;

	public const int UserDataFieldNumber = 6;

	private RankUserData userData_;

	public const int GuildDataFieldNumber = 7;

	private RankGuildData guildData_;

	public const int RoleDataFieldNumber = 8;

	private RankRoleData roleData_;

	public const int IsRobotFieldNumber = 11;

	private bool isRobot_;

	[DebuggerNonUserCode]
	public static MessageParser<RankData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long TimeStamp
	{
		get
		{
			return timeStamp_;
		}
		set
		{
			timeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long DataId
	{
		get
		{
			return dataId_;
		}
		set
		{
			dataId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankType
	{
		get
		{
			return rankType_;
		}
		set
		{
			rankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DataType
	{
		get
		{
			return dataType_;
		}
		set
		{
			dataType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankUserData UserData
	{
		get
		{
			return userData_;
		}
		set
		{
			userData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankGuildData GuildData
	{
		get
		{
			return guildData_;
		}
		set
		{
			guildData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankRoleData RoleData
	{
		get
		{
			return roleData_;
		}
		set
		{
			roleData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRobot
	{
		get
		{
			return isRobot_;
		}
		set
		{
			isRobot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankData()
	{
	}

	[DebuggerNonUserCode]
	public RankData(RankData other)
		: this()
	{
		timeStamp_ = other.timeStamp_;
		dataId_ = other.dataId_;
		score_ = other.score_;
		rankType_ = other.rankType_;
		dataType_ = other.dataType_;
		userData_ = ((other.userData_ != null) ? other.userData_.Clone() : null);
		guildData_ = ((other.guildData_ != null) ? other.guildData_.Clone() : null);
		roleData_ = ((other.roleData_ != null) ? other.roleData_.Clone() : null);
		isRobot_ = other.isRobot_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankData Clone()
	{
		return new RankData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RankData);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimeStamp != other.TimeStamp)
		{
			return false;
		}
		if (DataId != other.DataId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (RankType != other.RankType)
		{
			return false;
		}
		if (DataType != other.DataType)
		{
			return false;
		}
		if (!object.Equals(UserData, other.UserData))
		{
			return false;
		}
		if (!object.Equals(GuildData, other.GuildData))
		{
			return false;
		}
		if (!object.Equals(RoleData, other.RoleData))
		{
			return false;
		}
		if (IsRobot != other.IsRobot)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TimeStamp != 0L)
		{
			num ^= TimeStamp.GetHashCode();
		}
		if (DataId != 0L)
		{
			num ^= DataId.GetHashCode();
		}
		if (Score != 0L)
		{
			num ^= Score.GetHashCode();
		}
		if (RankType != 0)
		{
			num ^= RankType.GetHashCode();
		}
		if (DataType != 0)
		{
			num ^= DataType.GetHashCode();
		}
		if (userData_ != null)
		{
			num ^= UserData.GetHashCode();
		}
		if (guildData_ != null)
		{
			num ^= GuildData.GetHashCode();
		}
		if (roleData_ != null)
		{
			num ^= RoleData.GetHashCode();
		}
		if (IsRobot)
		{
			num ^= IsRobot.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (TimeStamp != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(TimeStamp);
		}
		if (DataId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(DataId);
		}
		if (Score != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Score);
		}
		if (RankType != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(RankType);
		}
		if (DataType != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(DataType);
		}
		if (userData_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(UserData);
		}
		if (guildData_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(GuildData);
		}
		if (roleData_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(RoleData);
		}
		if (IsRobot)
		{
			output.WriteRawTag(88);
			output.WriteBool(IsRobot);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TimeStamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimeStamp);
		}
		if (DataId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DataId);
		}
		if (Score != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Score);
		}
		if (RankType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankType);
		}
		if (DataType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DataType);
		}
		if (userData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserData);
		}
		if (guildData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildData);
		}
		if (roleData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleData);
		}
		if (IsRobot)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TimeStamp != 0L)
		{
			TimeStamp = other.TimeStamp;
		}
		if (other.DataId != 0L)
		{
			DataId = other.DataId;
		}
		if (other.Score != 0L)
		{
			Score = other.Score;
		}
		if (other.RankType != 0)
		{
			RankType = other.RankType;
		}
		if (other.DataType != 0)
		{
			DataType = other.DataType;
		}
		if (other.userData_ != null)
		{
			if (userData_ == null)
			{
				UserData = new RankUserData();
			}
			UserData.MergeFrom(other.UserData);
		}
		if (other.guildData_ != null)
		{
			if (guildData_ == null)
			{
				GuildData = new RankGuildData();
			}
			GuildData.MergeFrom(other.GuildData);
		}
		if (other.roleData_ != null)
		{
			if (roleData_ == null)
			{
				RoleData = new RankRoleData();
			}
			RoleData.MergeFrom(other.RoleData);
		}
		if (other.IsRobot)
		{
			IsRobot = other.IsRobot;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				TimeStamp = input.ReadInt64();
				break;
			case 16u:
				DataId = input.ReadInt64();
				break;
			case 24u:
				Score = input.ReadInt64();
				break;
			case 32u:
				RankType = input.ReadInt32();
				break;
			case 40u:
				DataType = input.ReadInt32();
				break;
			case 50u:
				if (userData_ == null)
				{
					UserData = new RankUserData();
				}
				input.ReadMessage(UserData);
				break;
			case 58u:
				if (guildData_ == null)
				{
					GuildData = new RankGuildData();
				}
				input.ReadMessage(GuildData);
				break;
			case 66u:
				if (roleData_ == null)
				{
					RoleData = new RankRoleData();
				}
				input.ReadMessage(RoleData);
				break;
			case 88u:
				IsRobot = input.ReadBool();
				break;
			}
		}
	}
}
