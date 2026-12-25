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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public void SetAreaInfo(ConfigDataYunShanAreaInfo p1)
	{
		m_areaInfo = p1;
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
	public ConfigDataYunShanRepeatInfo(ConfigDataYunShanRepeatInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		Area_ = p1.Area_;
		PreUnlockId_ = p1.PreUnlockId_;
		BattleSceneId_ = p1.BattleSceneId_;
		IsLoop_ = p1.IsLoop_;
		SweepItemId_ = p1.SweepItemId_;
		FirstUseEnergy_ = p1.FirstUseEnergy_;
		UseEnergy_ = p1.UseEnergy_;
		FirstDropId_ = p1.FirstDropId_;
		DropId_ = p1.DropId_;
		FirstPlayerExp_ = p1.FirstPlayerExp_;
		PlayerExp_ = p1.PlayerExp_;
		FirstCharExp_ = p1.FirstCharExp_;
		CharExp_ = p1.CharExp_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanRepeatInfo Clone()
	{
		return new ConfigDataYunShanRepeatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanRepeatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanRepeatInfo p1)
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
		if (Area != p1.Area)
		{
			return false;
		}
		if (PreUnlockId != p1.PreUnlockId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (IsLoop != p1.IsLoop)
		{
			return false;
		}
		if (SweepItemId != p1.SweepItemId)
		{
			return false;
		}
		if (FirstUseEnergy != p1.FirstUseEnergy)
		{
			return false;
		}
		if (UseEnergy != p1.UseEnergy)
		{
			return false;
		}
		if (FirstDropId != p1.FirstDropId)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (FirstPlayerExp != p1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (FirstCharExp != p1.FirstCharExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (Area != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Area);
		}
		if (PreUnlockId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PreUnlockId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
		}
		if (IsLoop)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsLoop);
		}
		if (SweepItemId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SweepItemId);
		}
		if (FirstUseEnergy != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FirstUseEnergy);
		}
		if (UseEnergy != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(UseEnergy);
		}
		if (FirstDropId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstDropId);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DropId);
		}
		if (FirstPlayerExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(PlayerExp);
		}
		if (FirstCharExp != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(FirstCharExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CharExp);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataYunShanRepeatInfo p1)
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
			if (p1.Area != 0)
			{
				Area = p1.Area;
			}
			if (p1.PreUnlockId != 0)
			{
				PreUnlockId = p1.PreUnlockId;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.IsLoop)
			{
				IsLoop = p1.IsLoop;
			}
			if (p1.SweepItemId != 0)
			{
				SweepItemId = p1.SweepItemId;
			}
			if (p1.FirstUseEnergy != 0)
			{
				FirstUseEnergy = p1.FirstUseEnergy;
			}
			if (p1.UseEnergy != 0)
			{
				UseEnergy = p1.UseEnergy;
			}
			if (p1.FirstDropId != 0)
			{
				FirstDropId = p1.FirstDropId;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.FirstPlayerExp != 0)
			{
				FirstPlayerExp = p1.FirstPlayerExp;
			}
			if (p1.PlayerExp != 0)
			{
				PlayerExp = p1.PlayerExp;
			}
			if (p1.FirstCharExp != 0)
			{
				FirstCharExp = p1.FirstCharExp;
			}
			if (p1.CharExp != 0)
			{
				CharExp = p1.CharExp;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				Area = p1.ReadInt32();
				break;
			case 40u:
				PreUnlockId = p1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 56u:
				IsLoop = p1.ReadBool();
				break;
			case 64u:
				SweepItemId = p1.ReadInt32();
				break;
			case 72u:
				FirstUseEnergy = p1.ReadInt32();
				break;
			case 80u:
				UseEnergy = p1.ReadInt32();
				break;
			case 88u:
				FirstDropId = p1.ReadInt32();
				break;
			case 96u:
				DropId = p1.ReadInt32();
				break;
			case 104u:
				FirstPlayerExp = p1.ReadInt32();
				break;
			case 112u:
				PlayerExp = p1.ReadInt32();
				break;
			case 120u:
				FirstCharExp = p1.ReadInt32();
				break;
			case 128u:
				CharExp = p1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
