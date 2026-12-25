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

	public string Description => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelInfo(ConfigDataGuildBattlePveLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneID_ = p1.BattleSceneID_;
		SuccessDropId_ = p1.SuccessDropId_;
		FailDropId_ = p1.FailDropId_;
		SuccessScore_ = p1.SuccessScore_;
		FailScore_ = p1.FailScore_;
		SuccessAddSweepCount_ = p1.SuccessAddSweepCount_;
		SweepCoin_ = p1.SweepCoin_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattlePveLevelInfo Clone()
	{
		return new ConfigDataGuildBattlePveLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattlePveLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattlePveLevelInfo p1)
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
		if (BattleSceneID != p1.BattleSceneID)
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
		if (SuccessScore != p1.SuccessScore)
		{
			return false;
		}
		if (FailScore != p1.FailScore)
		{
			return false;
		}
		if (SuccessAddSweepCount != p1.SuccessAddSweepCount)
		{
			return false;
		}
		if (SweepCoin != p1.SweepCoin)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BattleSceneID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneID);
		}
		if (SuccessDropId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SuccessDropId);
		}
		if (FailDropId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FailDropId);
		}
		if (SuccessScore != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SuccessScore);
		}
		if (FailScore != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FailScore);
		}
		if (SuccessAddSweepCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SuccessAddSweepCount);
		}
		if (SweepCoin != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SweepCoin);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataGuildBattlePveLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneID != 0)
			{
				BattleSceneID = p1.BattleSceneID;
			}
			if (p1.SuccessDropId != 0)
			{
				SuccessDropId = p1.SuccessDropId;
			}
			if (p1.FailDropId != 0)
			{
				FailDropId = p1.FailDropId;
			}
			if (p1.SuccessScore != 0)
			{
				SuccessScore = p1.SuccessScore;
			}
			if (p1.FailScore != 0)
			{
				FailScore = p1.FailScore;
			}
			if (p1.SuccessAddSweepCount != 0)
			{
				SuccessAddSweepCount = p1.SuccessAddSweepCount;
			}
			if (p1.SweepCoin != 0)
			{
				SweepCoin = p1.SweepCoin;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				BattleSceneID = p1.ReadInt32();
				break;
			case 32u:
				SuccessDropId = p1.ReadInt32();
				break;
			case 40u:
				FailDropId = p1.ReadInt32();
				break;
			case 48u:
				SuccessScore = p1.ReadInt32();
				break;
			case 56u:
				FailScore = p1.ReadInt32();
				break;
			case 64u:
				SuccessAddSweepCount = p1.ReadInt32();
				break;
			case 72u:
				SweepCoin = p1.ReadInt32();
				break;
			case 82u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
