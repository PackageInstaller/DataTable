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
	public ConfigDataGuildBattleDefFormationIndexInfo(ConfigDataGuildBattleDefFormationIndexInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Distance_ = _1.Distance_;
		SuccessScore_ = _1.SuccessScore_;
		FailScore_ = _1.FailScore_;
		SuccessDropId_ = _1.SuccessDropId_;
		FailDropId_ = _1.FailDropId_;
		SuccessAddSweepCount_ = _1.SuccessAddSweepCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleDefFormationIndexInfo Clone()
	{
		return new ConfigDataGuildBattleDefFormationIndexInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattleDefFormationIndexInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleDefFormationIndexInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Distance != _1.Distance)
		{
			return false;
		}
		if (SuccessScore != _1.SuccessScore)
		{
			return false;
		}
		if (FailScore != _1.FailScore)
		{
			return false;
		}
		if (SuccessDropId != _1.SuccessDropId)
		{
			return false;
		}
		if (FailDropId != _1.FailDropId)
		{
			return false;
		}
		if (SuccessAddSweepCount != _1.SuccessAddSweepCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Distance != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Distance);
		}
		if (SuccessScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SuccessScore);
		}
		if (FailScore != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FailScore);
		}
		if (SuccessDropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SuccessDropId);
		}
		if (FailDropId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FailDropId);
		}
		if (SuccessAddSweepCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SuccessAddSweepCount);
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
	public void MergeFrom(ConfigDataGuildBattleDefFormationIndexInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Distance != 0)
			{
				Distance = _1.Distance;
			}
			if (_1.SuccessScore != 0)
			{
				SuccessScore = _1.SuccessScore;
			}
			if (_1.FailScore != 0)
			{
				FailScore = _1.FailScore;
			}
			if (_1.SuccessDropId != 0)
			{
				SuccessDropId = _1.SuccessDropId;
			}
			if (_1.FailDropId != 0)
			{
				FailDropId = _1.FailDropId;
			}
			if (_1.SuccessAddSweepCount != 0)
			{
				SuccessAddSweepCount = _1.SuccessAddSweepCount;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Distance = _1.ReadInt32();
				break;
			case 32u:
				SuccessScore = _1.ReadInt32();
				break;
			case 40u:
				FailScore = _1.ReadInt32();
				break;
			case 48u:
				SuccessDropId = _1.ReadInt32();
				break;
			case 56u:
				FailDropId = _1.ReadInt32();
				break;
			case 64u:
				SuccessAddSweepCount = _1.ReadInt32();
				break;
			}
		}
	}
}
