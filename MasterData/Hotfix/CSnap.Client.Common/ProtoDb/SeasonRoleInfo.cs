using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class SeasonRoleInfo : IMessage<SeasonRoleInfo>, IMessage, IEquatable<SeasonRoleInfo>, IDeepCloneable<SeasonRoleInfo>
{
	private static readonly MessageParser<SeasonRoleInfo> _parser = new MessageParser<SeasonRoleInfo>(() => new SeasonRoleInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int BattleTimeFieldNumber = 2;

	private long battleTime_;

	public const int SeasonStatisticsFieldNumber = 3;

	private SeasonStatisticsInfo seasonStatistics_;

	[DebuggerNonUserCode]
	public static MessageParser<SeasonRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleTime
	{
		get
		{
			return battleTime_;
		}
		set
		{
			battleTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SeasonStatisticsInfo SeasonStatistics
	{
		get
		{
			return seasonStatistics_;
		}
		set
		{
			seasonStatistics_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SeasonRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonRoleInfo(SeasonRoleInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		battleTime_ = other.battleTime_;
		seasonStatistics_ = ((other.seasonStatistics_ != null) ? other.seasonStatistics_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonRoleInfo Clone()
	{
		return new SeasonRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (BattleTime != other.BattleTime)
		{
			return false;
		}
		if (!object.Equals(SeasonStatistics, other.SeasonStatistics))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (BattleTime != 0L)
		{
			num ^= BattleTime.GetHashCode();
		}
		if (seasonStatistics_ != null)
		{
			num ^= SeasonStatistics.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoleId);
		}
		if (BattleTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(BattleTime);
		}
		if (seasonStatistics_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(SeasonStatistics);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (BattleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleTime);
		}
		if (seasonStatistics_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SeasonStatistics);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonRoleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.BattleTime != 0L)
		{
			BattleTime = other.BattleTime;
		}
		if (other.seasonStatistics_ != null)
		{
			if (seasonStatistics_ == null)
			{
				SeasonStatistics = new SeasonStatisticsInfo();
			}
			SeasonStatistics.MergeFrom(other.SeasonStatistics);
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				BattleTime = input.ReadInt64();
				break;
			case 26u:
				if (seasonStatistics_ == null)
				{
					SeasonStatistics = new SeasonStatisticsInfo();
				}
				input.ReadMessage(SeasonStatistics);
				break;
			}
		}
	}
}
