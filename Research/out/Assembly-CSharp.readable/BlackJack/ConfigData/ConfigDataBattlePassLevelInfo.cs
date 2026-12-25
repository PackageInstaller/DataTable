using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattlePassLevelInfo : IMessage<ConfigDataBattlePassLevelInfo>, IMessage, IEquatable<ConfigDataBattlePassLevelInfo>, IDeepCloneable<ConfigDataBattlePassLevelInfo>
{
	public static Dictionary<int, Dictionary<int, ConfigDataBattlePassLevelInfo>> BattlePassId2LevelInfoMap = new Dictionary<int, Dictionary<int, ConfigDataBattlePassLevelInfo>>();

	private static readonly MessageParser<ConfigDataBattlePassLevelInfo> _parser = new MessageParser<ConfigDataBattlePassLevelInfo>(() => new ConfigDataBattlePassLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int NormalRewardFieldNumber = 4;

	private int NormalReward_;

	public const int AdvanceRewardFieldNumber = 5;

	private int AdvanceReward_;

	public const int BattlePassIdFieldNumber = 6;

	private int BattlePassId_;

	public const int PriceFieldNumber = 7;

	private int Price_;

	public const int ExpFieldNumber = 8;

	private int Exp_;

	public const int NextPreviewLevelFieldNumber = 9;

	private int NextPreviewLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattlePassLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattlePassLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalReward
	{
		get
		{
			return NormalReward_;
		}
		set
		{
			NormalReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AdvanceReward
	{
		get
		{
			return AdvanceReward_;
		}
		set
		{
			AdvanceReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePassId
	{
		get
		{
			return BattlePassId_;
		}
		set
		{
			BattlePassId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Price
	{
		get
		{
			return Price_;
		}
		set
		{
			Price_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextPreviewLevel
	{
		get
		{
			return NextPreviewLevel_;
		}
		set
		{
			NextPreviewLevel_ = value;
		}
	}

	public static ConfigDataBattlePassLevelInfo GetBattlePassLevelInfo(int p1, int p2)
	{
		if (!BattlePassId2LevelInfoMap.TryGetValue(p1, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			return null;
		}
		return value2;
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassLevelInfo(ConfigDataBattlePassLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		NormalReward_ = p1.NormalReward_;
		AdvanceReward_ = p1.AdvanceReward_;
		BattlePassId_ = p1.BattlePassId_;
		Price_ = p1.Price_;
		Exp_ = p1.Exp_;
		NextPreviewLevel_ = p1.NextPreviewLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassLevelInfo Clone()
	{
		return new ConfigDataBattlePassLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattlePassLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattlePassLevelInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (NormalReward != p1.NormalReward)
		{
			return false;
		}
		if (AdvanceReward != p1.AdvanceReward)
		{
			return false;
		}
		if (BattlePassId != p1.BattlePassId)
		{
			return false;
		}
		if (Price != p1.Price)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (NextPreviewLevel != p1.NextPreviewLevel)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (NormalReward != 0)
		{
			num ^= NormalReward.GetHashCode();
		}
		if (AdvanceReward != 0)
		{
			num ^= AdvanceReward.GetHashCode();
		}
		if (BattlePassId != 0)
		{
			num ^= BattlePassId.GetHashCode();
		}
		if (Price != 0)
		{
			num ^= Price.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (NextPreviewLevel != 0)
		{
			num ^= NextPreviewLevel.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (NormalReward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NormalReward);
		}
		if (AdvanceReward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AdvanceReward);
		}
		if (BattlePassId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattlePassId);
		}
		if (Price != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Price);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Exp);
		}
		if (NextPreviewLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(NextPreviewLevel);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (NormalReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalReward);
		}
		if (AdvanceReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AdvanceReward);
		}
		if (BattlePassId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePassId);
		}
		if (Price != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Price);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (NextPreviewLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextPreviewLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattlePassLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.NormalReward != 0)
			{
				NormalReward = p1.NormalReward;
			}
			if (p1.AdvanceReward != 0)
			{
				AdvanceReward = p1.AdvanceReward;
			}
			if (p1.BattlePassId != 0)
			{
				BattlePassId = p1.BattlePassId;
			}
			if (p1.Price != 0)
			{
				Price = p1.Price;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.NextPreviewLevel != 0)
			{
				NextPreviewLevel = p1.NextPreviewLevel;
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
				Level = p1.ReadInt32();
				break;
			case 32u:
				NormalReward = p1.ReadInt32();
				break;
			case 40u:
				AdvanceReward = p1.ReadInt32();
				break;
			case 48u:
				BattlePassId = p1.ReadInt32();
				break;
			case 56u:
				Price = p1.ReadInt32();
				break;
			case 64u:
				Exp = p1.ReadInt32();
				break;
			case 72u:
				NextPreviewLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
