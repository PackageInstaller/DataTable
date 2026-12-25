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
	public ConfigDataBattleSceneMoraleInfo(ConfigDataBattleSceneMoraleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		IsFirstConfig_ = p1.IsFirstConfig_;
		MoraleType_ = p1.MoraleType_;
		InitPoint_ = p1.InitPoint_;
		MinPoint_ = p1.MinPoint_;
		MaxPoint_ = p1.MaxPoint_;
		TurnStartAddPoint_ = p1.TurnStartAddPoint_;
		TurnEndAddPoint_ = p1.TurnEndAddPoint_;
		EffectInfo_ = p1.EffectInfo_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneMoraleInfo Clone()
	{
		return new ConfigDataBattleSceneMoraleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleSceneMoraleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneMoraleInfo p1)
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
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (IsFirstConfig != p1.IsFirstConfig)
		{
			return false;
		}
		if (MoraleType != p1.MoraleType)
		{
			return false;
		}
		if (InitPoint != p1.InitPoint)
		{
			return false;
		}
		if (MinPoint != p1.MinPoint)
		{
			return false;
		}
		if (MaxPoint != p1.MaxPoint)
		{
			return false;
		}
		if (TurnStartAddPoint != p1.TurnStartAddPoint)
		{
			return false;
		}
		if (TurnEndAddPoint != p1.TurnEndAddPoint)
		{
			return false;
		}
		if (EffectInfo != p1.EffectInfo)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		if (IsFirstConfig != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(IsFirstConfig);
		}
		if (MoraleType != MoraleType.MoraleType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)MoraleType);
		}
		if (InitPoint != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(InitPoint);
		}
		if (MinPoint != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MinPoint);
		}
		if (MaxPoint != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MaxPoint);
		}
		if (TurnStartAddPoint != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TurnStartAddPoint);
		}
		if (TurnEndAddPoint != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(TurnEndAddPoint);
		}
		if (EffectInfo != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(EffectInfo);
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
	public void MergeFrom(ConfigDataBattleSceneMoraleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.IsFirstConfig != 0)
			{
				IsFirstConfig = p1.IsFirstConfig;
			}
			if (p1.MoraleType != MoraleType.MoraleType_None)
			{
				MoraleType = p1.MoraleType;
			}
			if (p1.InitPoint != 0)
			{
				InitPoint = p1.InitPoint;
			}
			if (p1.MinPoint != 0)
			{
				MinPoint = p1.MinPoint;
			}
			if (p1.MaxPoint != 0)
			{
				MaxPoint = p1.MaxPoint;
			}
			if (p1.TurnStartAddPoint != 0)
			{
				TurnStartAddPoint = p1.TurnStartAddPoint;
			}
			if (p1.TurnEndAddPoint != 0)
			{
				TurnEndAddPoint = p1.TurnEndAddPoint;
			}
			if (p1.EffectInfo != 0)
			{
				EffectInfo = p1.EffectInfo;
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
				BattleSceneId = p1.ReadInt32();
				break;
			case 32u:
				IsFirstConfig = p1.ReadInt32();
				break;
			case 40u:
				MoraleType_ = (MoraleType)p1.ReadEnum();
				break;
			case 48u:
				InitPoint = p1.ReadInt32();
				break;
			case 56u:
				MinPoint = p1.ReadInt32();
				break;
			case 64u:
				MaxPoint = p1.ReadInt32();
				break;
			case 72u:
				TurnStartAddPoint = p1.ReadInt32();
				break;
			case 80u:
				TurnEndAddPoint = p1.ReadInt32();
				break;
			case 88u:
				EffectInfo = p1.ReadInt32();
				break;
			}
		}
	}
}
