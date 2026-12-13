using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattlePveLevelInfo : IMessage<ConfigDataGuildBattlePveLevelInfo>, IMessage, IEquatable<ConfigDataGuildBattlePveLevelInfo>, IDeepCloneable<ConfigDataGuildBattlePveLevelInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattlePveLevelInfo> _parser = new MessageParser<ConfigDataGuildBattlePveLevelInfo>(() => new ConfigDataGuildBattlePveLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIDFieldNumber = 3;

	private int BattleSceneID_;

	public const int SuccessDropIdFieldNumber = 4;

	private int SuccessDropId_;

	public const int FailDropIdFieldNumber = 5;

	private int FailDropId_;

	public const int SuccessScoreFieldNumber = 6;

	private int SuccessScore_;

	public const int FailScoreFieldNumber = 7;

	private int FailScore_;

	public const int SuccessAddSweepCountFieldNumber = 8;

	private int SuccessAddSweepCount_;

	public const int SweepCoinFieldNumber = 9;

	private int SweepCoin_;

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattlePveLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattlePveLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSceneID
	{
		get
		{
			return BattleSceneID_;
		}
		set
		{
			BattleSceneID_ = value;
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
	public int SweepCoin
	{
		get
		{
			return SweepCoin_;
		}
		set
		{
			SweepCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelInfo(ConfigDataGuildBattlePveLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneID_ = _1.BattleSceneID_;
		SuccessDropId_ = _1.SuccessDropId_;
		FailDropId_ = _1.FailDropId_;
		SuccessScore_ = _1.SuccessScore_;
		FailScore_ = _1.FailScore_;
		SuccessAddSweepCount_ = _1.SuccessAddSweepCount_;
		SweepCoin_ = _1.SweepCoin_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelInfo Clone()
	{
		return new ConfigDataGuildBattlePveLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattlePveLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattlePveLevelInfo _1)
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
		if (BattleSceneID != _1.BattleSceneID)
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
		if (SuccessScore != _1.SuccessScore)
		{
			return false;
		}
		if (FailScore != _1.FailScore)
		{
			return false;
		}
		if (SuccessAddSweepCount != _1.SuccessAddSweepCount)
		{
			return false;
		}
		if (SweepCoin != _1.SweepCoin)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (BattleSceneID != 0)
		{
			num ^= BattleSceneID.GetHashCode();
		}
		if (SuccessDropId != 0)
		{
			num ^= SuccessDropId.GetHashCode();
		}
		if (FailDropId != 0)
		{
			num ^= FailDropId.GetHashCode();
		}
		if (SuccessScore != 0)
		{
			num ^= SuccessScore.GetHashCode();
		}
		if (FailScore != 0)
		{
			num ^= FailScore.GetHashCode();
		}
		if (SuccessAddSweepCount != 0)
		{
			num ^= SuccessAddSweepCount.GetHashCode();
		}
		if (SweepCoin != 0)
		{
			num ^= SweepCoin.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (BattleSceneID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneID);
		}
		if (SuccessDropId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SuccessDropId);
		}
		if (FailDropId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FailDropId);
		}
		if (SuccessScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SuccessScore);
		}
		if (FailScore != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FailScore);
		}
		if (SuccessAddSweepCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SuccessAddSweepCount);
		}
		if (SweepCoin != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SweepCoin);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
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
		if (BattleSceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneID);
		}
		if (SuccessDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessDropId);
		}
		if (FailDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailDropId);
		}
		if (SuccessScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessScore);
		}
		if (FailScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailScore);
		}
		if (SuccessAddSweepCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessAddSweepCount);
		}
		if (SweepCoin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepCoin);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattlePveLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneID != 0)
			{
				BattleSceneID = _1.BattleSceneID;
			}
			if (_1.SuccessDropId != 0)
			{
				SuccessDropId = _1.SuccessDropId;
			}
			if (_1.FailDropId != 0)
			{
				FailDropId = _1.FailDropId;
			}
			if (_1.SuccessScore != 0)
			{
				SuccessScore = _1.SuccessScore;
			}
			if (_1.FailScore != 0)
			{
				FailScore = _1.FailScore;
			}
			if (_1.SuccessAddSweepCount != 0)
			{
				SuccessAddSweepCount = _1.SuccessAddSweepCount;
			}
			if (_1.SweepCoin != 0)
			{
				SweepCoin = _1.SweepCoin;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				BattleSceneID = _1.ReadInt32();
				break;
			case 32u:
				SuccessDropId = _1.ReadInt32();
				break;
			case 40u:
				FailDropId = _1.ReadInt32();
				break;
			case 48u:
				SuccessScore = _1.ReadInt32();
				break;
			case 56u:
				FailScore = _1.ReadInt32();
				break;
			case 64u:
				SuccessAddSweepCount = _1.ReadInt32();
				break;
			case 72u:
				SweepCoin = _1.ReadInt32();
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
