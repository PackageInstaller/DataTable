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

	public static ConfigDataBattlePassLevelInfo GetBattlePassLevelInfo(int _1, int _1)
	{
		if (!BattlePassId2LevelInfoMap.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(_1, out var value2))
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
	public ConfigDataBattlePassLevelInfo(ConfigDataBattlePassLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		NormalReward_ = _1.NormalReward_;
		AdvanceReward_ = _1.AdvanceReward_;
		BattlePassId_ = _1.BattlePassId_;
		Price_ = _1.Price_;
		Exp_ = _1.Exp_;
		NextPreviewLevel_ = _1.NextPreviewLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattlePassLevelInfo Clone()
	{
		return new ConfigDataBattlePassLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattlePassLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattlePassLevelInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (NormalReward != _1.NormalReward)
		{
			return false;
		}
		if (AdvanceReward != _1.AdvanceReward)
		{
			return false;
		}
		if (BattlePassId != _1.BattlePassId)
		{
			return false;
		}
		if (Price != _1.Price)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (NextPreviewLevel != _1.NextPreviewLevel)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (NormalReward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NormalReward);
		}
		if (AdvanceReward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AdvanceReward);
		}
		if (BattlePassId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattlePassId);
		}
		if (Price != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Price);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Exp);
		}
		if (NextPreviewLevel != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(NextPreviewLevel);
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
	public void MergeFrom(ConfigDataBattlePassLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.NormalReward != 0)
			{
				NormalReward = _1.NormalReward;
			}
			if (_1.AdvanceReward != 0)
			{
				AdvanceReward = _1.AdvanceReward;
			}
			if (_1.BattlePassId != 0)
			{
				BattlePassId = _1.BattlePassId;
			}
			if (_1.Price != 0)
			{
				Price = _1.Price;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.NextPreviewLevel != 0)
			{
				NextPreviewLevel = _1.NextPreviewLevel;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				NormalReward = _1.ReadInt32();
				break;
			case 40u:
				AdvanceReward = _1.ReadInt32();
				break;
			case 48u:
				BattlePassId = _1.ReadInt32();
				break;
			case 56u:
				Price = _1.ReadInt32();
				break;
			case 64u:
				Exp = _1.ReadInt32();
				break;
			case 72u:
				NextPreviewLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
