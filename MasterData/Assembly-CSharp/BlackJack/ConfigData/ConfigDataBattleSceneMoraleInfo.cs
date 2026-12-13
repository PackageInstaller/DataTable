using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneMoraleInfo : IMessage<ConfigDataBattleSceneMoraleInfo>, IMessage, IEquatable<ConfigDataBattleSceneMoraleInfo>, IDeepCloneable<ConfigDataBattleSceneMoraleInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneMoraleInfo> _parser = new MessageParser<ConfigDataBattleSceneMoraleInfo>(() => new ConfigDataBattleSceneMoraleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int IsFirstConfigFieldNumber = 4;

	private int IsFirstConfig_;

	public const int MoraleTypeFieldNumber = 5;

	private MoraleType MoraleType_;

	public const int InitPointFieldNumber = 6;

	private int InitPoint_;

	public const int MinPointFieldNumber = 7;

	private int MinPoint_;

	public const int MaxPointFieldNumber = 8;

	private int MaxPoint_;

	public const int TurnStartAddPointFieldNumber = 9;

	private int TurnStartAddPoint_;

	public const int TurnEndAddPointFieldNumber = 10;

	private int TurnEndAddPoint_;

	public const int EffectInfoFieldNumber = 11;

	private int EffectInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneMoraleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneMoraleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsFirstConfig
	{
		get
		{
			return IsFirstConfig_;
		}
		set
		{
			IsFirstConfig_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MoraleType MoraleType
	{
		get
		{
			return MoraleType_;
		}
		set
		{
			MoraleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitPoint
	{
		get
		{
			return InitPoint_;
		}
		set
		{
			InitPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinPoint
	{
		get
		{
			return MinPoint_;
		}
		set
		{
			MinPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxPoint
	{
		get
		{
			return MaxPoint_;
		}
		set
		{
			MaxPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnStartAddPoint
	{
		get
		{
			return TurnStartAddPoint_;
		}
		set
		{
			TurnStartAddPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnEndAddPoint
	{
		get
		{
			return TurnEndAddPoint_;
		}
		set
		{
			TurnEndAddPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectInfo
	{
		get
		{
			return EffectInfo_;
		}
		set
		{
			EffectInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneMoraleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneMoraleInfo(ConfigDataBattleSceneMoraleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneId_ = _1.BattleSceneId_;
		IsFirstConfig_ = _1.IsFirstConfig_;
		MoraleType_ = _1.MoraleType_;
		InitPoint_ = _1.InitPoint_;
		MinPoint_ = _1.MinPoint_;
		MaxPoint_ = _1.MaxPoint_;
		TurnStartAddPoint_ = _1.TurnStartAddPoint_;
		TurnEndAddPoint_ = _1.TurnEndAddPoint_;
		EffectInfo_ = _1.EffectInfo_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneMoraleInfo Clone()
	{
		return new ConfigDataBattleSceneMoraleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneMoraleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneMoraleInfo _1)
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
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (IsFirstConfig != _1.IsFirstConfig)
		{
			return false;
		}
		if (MoraleType != _1.MoraleType)
		{
			return false;
		}
		if (InitPoint != _1.InitPoint)
		{
			return false;
		}
		if (MinPoint != _1.MinPoint)
		{
			return false;
		}
		if (MaxPoint != _1.MaxPoint)
		{
			return false;
		}
		if (TurnStartAddPoint != _1.TurnStartAddPoint)
		{
			return false;
		}
		if (TurnEndAddPoint != _1.TurnEndAddPoint)
		{
			return false;
		}
		if (EffectInfo != _1.EffectInfo)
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (IsFirstConfig != 0)
		{
			num ^= IsFirstConfig.GetHashCode();
		}
		if (MoraleType != MoraleType.MoraleType_None)
		{
			num ^= MoraleType.GetHashCode();
		}
		if (InitPoint != 0)
		{
			num ^= InitPoint.GetHashCode();
		}
		if (MinPoint != 0)
		{
			num ^= MinPoint.GetHashCode();
		}
		if (MaxPoint != 0)
		{
			num ^= MaxPoint.GetHashCode();
		}
		if (TurnStartAddPoint != 0)
		{
			num ^= TurnStartAddPoint.GetHashCode();
		}
		if (TurnEndAddPoint != 0)
		{
			num ^= TurnEndAddPoint.GetHashCode();
		}
		if (EffectInfo != 0)
		{
			num ^= EffectInfo.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		if (IsFirstConfig != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(IsFirstConfig);
		}
		if (MoraleType != MoraleType.MoraleType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)MoraleType);
		}
		if (InitPoint != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(InitPoint);
		}
		if (MinPoint != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MinPoint);
		}
		if (MaxPoint != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MaxPoint);
		}
		if (TurnStartAddPoint != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TurnStartAddPoint);
		}
		if (TurnEndAddPoint != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(TurnEndAddPoint);
		}
		if (EffectInfo != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(EffectInfo);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (IsFirstConfig != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsFirstConfig);
		}
		if (MoraleType != MoraleType.MoraleType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MoraleType);
		}
		if (InitPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitPoint);
		}
		if (MinPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinPoint);
		}
		if (MaxPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPoint);
		}
		if (TurnStartAddPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnStartAddPoint);
		}
		if (TurnEndAddPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnEndAddPoint);
		}
		if (EffectInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneMoraleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.IsFirstConfig != 0)
			{
				IsFirstConfig = _1.IsFirstConfig;
			}
			if (_1.MoraleType != MoraleType.MoraleType_None)
			{
				MoraleType = _1.MoraleType;
			}
			if (_1.InitPoint != 0)
			{
				InitPoint = _1.InitPoint;
			}
			if (_1.MinPoint != 0)
			{
				MinPoint = _1.MinPoint;
			}
			if (_1.MaxPoint != 0)
			{
				MaxPoint = _1.MaxPoint;
			}
			if (_1.TurnStartAddPoint != 0)
			{
				TurnStartAddPoint = _1.TurnStartAddPoint;
			}
			if (_1.TurnEndAddPoint != 0)
			{
				TurnEndAddPoint = _1.TurnEndAddPoint;
			}
			if (_1.EffectInfo != 0)
			{
				EffectInfo = _1.EffectInfo;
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
				BattleSceneId = _1.ReadInt32();
				break;
			case 32u:
				IsFirstConfig = _1.ReadInt32();
				break;
			case 40u:
				MoraleType_ = (MoraleType)_1.ReadEnum();
				break;
			case 48u:
				InitPoint = _1.ReadInt32();
				break;
			case 56u:
				MinPoint = _1.ReadInt32();
				break;
			case 64u:
				MaxPoint = _1.ReadInt32();
				break;
			case 72u:
				TurnStartAddPoint = _1.ReadInt32();
				break;
			case 80u:
				TurnEndAddPoint = _1.ReadInt32();
				break;
			case 88u:
				EffectInfo = _1.ReadInt32();
				break;
			}
		}
	}
}
