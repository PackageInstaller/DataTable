using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanRepeatInfo : IMessage<ConfigDataYunShanRepeatInfo>, IMessage, IEquatable<ConfigDataYunShanRepeatInfo>, IDeepCloneable<ConfigDataYunShanRepeatInfo>
{
	private ConfigDataYunShanAreaInfo m_areaInfo;

	private static readonly MessageParser<ConfigDataYunShanRepeatInfo> _parser = new MessageParser<ConfigDataYunShanRepeatInfo>(() => new ConfigDataYunShanRepeatInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int AreaFieldNumber = 4;

	private int Area_;

	public const int PreUnlockIdFieldNumber = 5;

	private int PreUnlockId_;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	public const int IsLoopFieldNumber = 7;

	private bool IsLoop_;

	public const int SweepItemIdFieldNumber = 8;

	private int SweepItemId_;

	public const int FirstUseEnergyFieldNumber = 9;

	private int FirstUseEnergy_;

	public const int UseEnergyFieldNumber = 10;

	private int UseEnergy_;

	public const int FirstDropIdFieldNumber = 11;

	private int FirstDropId_;

	public const int DropIdFieldNumber = 12;

	private int DropId_;

	public const int FirstPlayerExpFieldNumber = 13;

	private int FirstPlayerExp_;

	public const int PlayerExpFieldNumber = 14;

	private int PlayerExp_;

	public const int FirstCharExpFieldNumber = 15;

	private int FirstCharExp_;

	public const int CharExpFieldNumber = 16;

	private int CharExp_;

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanRepeatInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanRepeatInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Area
	{
		get
		{
			return Area_;
		}
		set
		{
			Area_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreUnlockId
	{
		get
		{
			return PreUnlockId_;
		}
		set
		{
			PreUnlockId_ = value;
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
	public bool IsLoop
	{
		get
		{
			return IsLoop_;
		}
		set
		{
			IsLoop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepItemId
	{
		get
		{
			return SweepItemId_;
		}
		set
		{
			SweepItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstUseEnergy
	{
		get
		{
			return FirstUseEnergy_;
		}
		set
		{
			FirstUseEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseEnergy
	{
		get
		{
			return UseEnergy_;
		}
		set
		{
			UseEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstDropId
	{
		get
		{
			return FirstDropId_;
		}
		set
		{
			FirstDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExp
	{
		get
		{
			return FirstPlayerExp_;
		}
		set
		{
			FirstPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCharExp
	{
		get
		{
			return FirstCharExp_;
		}
		set
		{
			FirstCharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	public void SetAreaInfo(ConfigDataYunShanAreaInfo _1)
	{
		m_areaInfo = _1;
	}

	public ConfigDataYunShanAreaInfo GetAreaInfo()
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanRepeatInfo();
		return m_areaInfo;
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanRepeatInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanRepeatInfo(ConfigDataYunShanRepeatInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		Area_ = _1.Area_;
		PreUnlockId_ = _1.PreUnlockId_;
		BattleSceneId_ = _1.BattleSceneId_;
		IsLoop_ = _1.IsLoop_;
		SweepItemId_ = _1.SweepItemId_;
		FirstUseEnergy_ = _1.FirstUseEnergy_;
		UseEnergy_ = _1.UseEnergy_;
		FirstDropId_ = _1.FirstDropId_;
		DropId_ = _1.DropId_;
		FirstPlayerExp_ = _1.FirstPlayerExp_;
		PlayerExp_ = _1.PlayerExp_;
		FirstCharExp_ = _1.FirstCharExp_;
		CharExp_ = _1.CharExp_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanRepeatInfo Clone()
	{
		return new ConfigDataYunShanRepeatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataYunShanRepeatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanRepeatInfo _1)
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
		if (Area != _1.Area)
		{
			return false;
		}
		if (PreUnlockId != _1.PreUnlockId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (IsLoop != _1.IsLoop)
		{
			return false;
		}
		if (SweepItemId != _1.SweepItemId)
		{
			return false;
		}
		if (FirstUseEnergy != _1.FirstUseEnergy)
		{
			return false;
		}
		if (UseEnergy != _1.UseEnergy)
		{
			return false;
		}
		if (FirstDropId != _1.FirstDropId)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (FirstPlayerExp != _1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (FirstCharExp != _1.FirstCharExp)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (Area != 0)
		{
			num ^= Area.GetHashCode();
		}
		if (PreUnlockId != 0)
		{
			num ^= PreUnlockId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (IsLoop)
		{
			num ^= IsLoop.GetHashCode();
		}
		if (SweepItemId != 0)
		{
			num ^= SweepItemId.GetHashCode();
		}
		if (FirstUseEnergy != 0)
		{
			num ^= FirstUseEnergy.GetHashCode();
		}
		if (UseEnergy != 0)
		{
			num ^= UseEnergy.GetHashCode();
		}
		if (FirstDropId != 0)
		{
			num ^= FirstDropId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (FirstPlayerExp != 0)
		{
			num ^= FirstPlayerExp.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (FirstCharExp != 0)
		{
			num ^= FirstCharExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Area != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Area);
		}
		if (PreUnlockId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PreUnlockId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
		}
		if (IsLoop)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsLoop);
		}
		if (SweepItemId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SweepItemId);
		}
		if (FirstUseEnergy != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstUseEnergy);
		}
		if (UseEnergy != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(UseEnergy);
		}
		if (FirstDropId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstDropId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DropId);
		}
		if (FirstPlayerExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(PlayerExp);
		}
		if (FirstCharExp != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(FirstCharExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(CharExp);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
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
		if (Area != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Area);
		}
		if (PreUnlockId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreUnlockId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (IsLoop)
		{
			num += 2;
		}
		if (SweepItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepItemId);
		}
		if (FirstUseEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstUseEnergy);
		}
		if (UseEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseEnergy);
		}
		if (FirstDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstDropId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (FirstPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (FirstCharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharExp);
		}
		if (CharExp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataYunShanRepeatInfo _1)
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
			if (_1.Area != 0)
			{
				Area = _1.Area;
			}
			if (_1.PreUnlockId != 0)
			{
				PreUnlockId = _1.PreUnlockId;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.IsLoop)
			{
				IsLoop = _1.IsLoop;
			}
			if (_1.SweepItemId != 0)
			{
				SweepItemId = _1.SweepItemId;
			}
			if (_1.FirstUseEnergy != 0)
			{
				FirstUseEnergy = _1.FirstUseEnergy;
			}
			if (_1.UseEnergy != 0)
			{
				UseEnergy = _1.UseEnergy;
			}
			if (_1.FirstDropId != 0)
			{
				FirstDropId = _1.FirstDropId;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
			}
			if (_1.FirstPlayerExp != 0)
			{
				FirstPlayerExp = _1.FirstPlayerExp;
			}
			if (_1.PlayerExp != 0)
			{
				PlayerExp = _1.PlayerExp;
			}
			if (_1.FirstCharExp != 0)
			{
				FirstCharExp = _1.FirstCharExp;
			}
			if (_1.CharExp != 0)
			{
				CharExp = _1.CharExp;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				Area = _1.ReadInt32();
				break;
			case 40u:
				PreUnlockId = _1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 56u:
				IsLoop = _1.ReadBool();
				break;
			case 64u:
				SweepItemId = _1.ReadInt32();
				break;
			case 72u:
				FirstUseEnergy = _1.ReadInt32();
				break;
			case 80u:
				UseEnergy = _1.ReadInt32();
				break;
			case 88u:
				FirstDropId = _1.ReadInt32();
				break;
			case 96u:
				DropId = _1.ReadInt32();
				break;
			case 104u:
				FirstPlayerExp = _1.ReadInt32();
				break;
			case 112u:
				PlayerExp = _1.ReadInt32();
				break;
			case 120u:
				FirstCharExp = _1.ReadInt32();
				break;
			case 128u:
				CharExp = _1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
