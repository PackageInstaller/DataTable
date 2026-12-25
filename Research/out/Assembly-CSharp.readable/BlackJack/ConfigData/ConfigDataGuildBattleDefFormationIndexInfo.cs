using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattleDefFormationIndexInfo : IMessage<ConfigDataGuildBattleDefFormationIndexInfo>, IMessage, IEquatable<ConfigDataGuildBattleDefFormationIndexInfo>, IDeepCloneable<ConfigDataGuildBattleDefFormationIndexInfo>
{
	public int BalanceDistance;

	private static readonly MessageParser<ConfigDataGuildBattleDefFormationIndexInfo> _parser = new MessageParser<ConfigDataGuildBattleDefFormationIndexInfo>(() => new ConfigDataGuildBattleDefFormationIndexInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DistanceFieldNumber = 3;

	private int Distance_;

	public const int SuccessScoreFieldNumber = 4;

	private int SuccessScore_;

	public const int FailScoreFieldNumber = 5;

	private int FailScore_;

	public const int SuccessDropIdFieldNumber = 6;

	private int SuccessDropId_;

	public const int FailDropIdFieldNumber = 7;

	private int FailDropId_;

	public const int SuccessAddSweepCountFieldNumber = 8;

	private int SuccessAddSweepCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattleDefFormationIndexInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattleDefFormationIndexInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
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
	public int SuccessScore
	{
		get
		{
			return SuccessScore_;
		}
		set
		{
			SuccessScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailScore
	{
		get
		{
			return FailScore_;
		}
		set
		{
			FailScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuccessDropId
	{
		get
		{
			return SuccessDropId_;
		}
		set
		{
			SuccessDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailDropId
	{
		get
		{
			return FailDropId_;
		}
		set
		{
			FailDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuccessAddSweepCount
	{
		get
		{
			return SuccessAddSweepCount_;
		}
		set
		{
			SuccessAddSweepCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleDefFormationIndexInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleDefFormationIndexInfo(ConfigDataGuildBattleDefFormationIndexInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Distance_ = p1.Distance_;
		SuccessScore_ = p1.SuccessScore_;
		FailScore_ = p1.FailScore_;
		SuccessDropId_ = p1.SuccessDropId_;
		FailDropId_ = p1.FailDropId_;
		SuccessAddSweepCount_ = p1.SuccessAddSweepCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleDefFormationIndexInfo Clone()
	{
		return new ConfigDataGuildBattleDefFormationIndexInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattleDefFormationIndexInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleDefFormationIndexInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Distance != p1.Distance)
		{
			return false;
		}
		if (SuccessScore != p1.SuccessScore)
		{
			return false;
		}
		if (FailScore != p1.FailScore)
		{
			return false;
		}
		if (SuccessDropId != p1.SuccessDropId)
		{
			return false;
		}
		if (FailDropId != p1.FailDropId)
		{
			return false;
		}
		if (SuccessAddSweepCount != p1.SuccessAddSweepCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Distance != 0)
		{
			num ^= Distance.GetHashCode();
		}
		if (SuccessScore != 0)
		{
			num ^= SuccessScore.GetHashCode();
		}
		if (FailScore != 0)
		{
			num ^= FailScore.GetHashCode();
		}
		if (SuccessDropId != 0)
		{
			num ^= SuccessDropId.GetHashCode();
		}
		if (FailDropId != 0)
		{
			num ^= FailDropId.GetHashCode();
		}
		if (SuccessAddSweepCount != 0)
		{
			num ^= SuccessAddSweepCount.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Distance != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Distance);
		}
		if (SuccessScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SuccessScore);
		}
		if (FailScore != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FailScore);
		}
		if (SuccessDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SuccessDropId);
		}
		if (FailDropId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FailDropId);
		}
		if (SuccessAddSweepCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SuccessAddSweepCount);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Distance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Distance);
		}
		if (SuccessScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessScore);
		}
		if (FailScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailScore);
		}
		if (SuccessDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessDropId);
		}
		if (FailDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailDropId);
		}
		if (SuccessAddSweepCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessAddSweepCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattleDefFormationIndexInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Distance != 0)
			{
				Distance = p1.Distance;
			}
			if (p1.SuccessScore != 0)
			{
				SuccessScore = p1.SuccessScore;
			}
			if (p1.FailScore != 0)
			{
				FailScore = p1.FailScore;
			}
			if (p1.SuccessDropId != 0)
			{
				SuccessDropId = p1.SuccessDropId;
			}
			if (p1.FailDropId != 0)
			{
				FailDropId = p1.FailDropId;
			}
			if (p1.SuccessAddSweepCount != 0)
			{
				SuccessAddSweepCount = p1.SuccessAddSweepCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Distance = p1.ReadInt32();
				break;
			case 32u:
				SuccessScore = p1.ReadInt32();
				break;
			case 40u:
				FailScore = p1.ReadInt32();
				break;
			case 48u:
				SuccessDropId = p1.ReadInt32();
				break;
			case 56u:
				FailDropId = p1.ReadInt32();
				break;
			case 64u:
				SuccessAddSweepCount = p1.ReadInt32();
				break;
			}
		}
	}
}
