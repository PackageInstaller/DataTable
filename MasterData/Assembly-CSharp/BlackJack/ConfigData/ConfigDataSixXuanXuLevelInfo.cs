using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuLevelInfo : IMessage<ConfigDataSixXuanXuLevelInfo>, IMessage, IEquatable<ConfigDataSixXuanXuLevelInfo>, IDeepCloneable<ConfigDataSixXuanXuLevelInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuLevelInfo> _parser = new MessageParser<ConfigDataSixXuanXuLevelInfo>(() => new ConfigDataSixXuanXuLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelGroupIdFieldNumber = 3;

	private int LevelGroupId_;

	public const int LayerFieldNumber = 4;

	private int Layer_;

	public const int LevelTypeFieldNumber = 5;

	private SixXuanXuLevelType LevelType_;

	public const int PreLevelIdFieldNumber = 6;

	private int PreLevelId_;

	public const int UnlockDayAfterActiveStartFieldNumber = 7;

	private int UnlockDayAfterActiveStart_;

	public const int BattleSceneIdFieldNumber = 8;

	private int BattleSceneId_;

	public const int FirstRewardFieldNumber = 9;

	private int FirstReward_;

	public const int MutationIdFieldNumber = 10;

	private int MutationId_;

	public const int BossIconFieldNumber = 11;

	private string BossIcon_ = "";

	public const int MutationDesStrKeyFieldNumber = 12;

	private string MutationDesStrKey_ = "";

	public const int LayerNameStrKeyFieldNumber = 13;

	private string LayerNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelGroupId
	{
		get
		{
			return LevelGroupId_;
		}
		set
		{
			LevelGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Layer
	{
		get
		{
			return Layer_;
		}
		set
		{
			Layer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SixXuanXuLevelType LevelType
	{
		get
		{
			return LevelType_;
		}
		set
		{
			LevelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreLevelId
	{
		get
		{
			return PreLevelId_;
		}
		set
		{
			PreLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockDayAfterActiveStart
	{
		get
		{
			return UnlockDayAfterActiveStart_;
		}
		set
		{
			UnlockDayAfterActiveStart_ = value;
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
	public int FirstReward
	{
		get
		{
			return FirstReward_;
		}
		set
		{
			FirstReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MutationId
	{
		get
		{
			return MutationId_;
		}
		set
		{
			MutationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BossIcon
	{
		get
		{
			return BossIcon_;
		}
		set
		{
			BossIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MutationDesStrKey
	{
		get
		{
			return MutationDesStrKey_;
		}
		set
		{
			MutationDesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MutationDes => ConfigDataUtils._0024Shb(MutationDesStrKey);

	[DebuggerNonUserCode]
	public string LayerNameStrKey
	{
		get
		{
			return LayerNameStrKey_;
		}
		set
		{
			LayerNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LayerName => ConfigDataUtils._0024Shb(LayerNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuLevelInfo(ConfigDataSixXuanXuLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelGroupId_ = p1.LevelGroupId_;
		Layer_ = p1.Layer_;
		LevelType_ = p1.LevelType_;
		PreLevelId_ = p1.PreLevelId_;
		UnlockDayAfterActiveStart_ = p1.UnlockDayAfterActiveStart_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstReward_ = p1.FirstReward_;
		MutationId_ = p1.MutationId_;
		BossIcon_ = p1.BossIcon_;
		MutationDesStrKey_ = p1.MutationDesStrKey_;
		LayerNameStrKey_ = p1.LayerNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuLevelInfo Clone()
	{
		return new ConfigDataSixXuanXuLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSixXuanXuLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuLevelInfo p1)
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
		if (LevelGroupId != p1.LevelGroupId)
		{
			return false;
		}
		if (Layer != p1.Layer)
		{
			return false;
		}
		if (LevelType != p1.LevelType)
		{
			return false;
		}
		if (PreLevelId != p1.PreLevelId)
		{
			return false;
		}
		if (UnlockDayAfterActiveStart != p1.UnlockDayAfterActiveStart)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (FirstReward != p1.FirstReward)
		{
			return false;
		}
		if (MutationId != p1.MutationId)
		{
			return false;
		}
		if (BossIcon != p1.BossIcon)
		{
			return false;
		}
		if (MutationDesStrKey != p1.MutationDesStrKey)
		{
			return false;
		}
		if (LayerNameStrKey != p1.LayerNameStrKey)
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
		if (LevelGroupId != 0)
		{
			num ^= LevelGroupId.GetHashCode();
		}
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
		}
		if (LevelType != SixXuanXuLevelType.SixXuanXuLevelType_Unknow)
		{
			num ^= LevelType.GetHashCode();
		}
		if (PreLevelId != 0)
		{
			num ^= PreLevelId.GetHashCode();
		}
		if (UnlockDayAfterActiveStart != 0)
		{
			num ^= UnlockDayAfterActiveStart.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (FirstReward != 0)
		{
			num ^= FirstReward.GetHashCode();
		}
		if (MutationId != 0)
		{
			num ^= MutationId.GetHashCode();
		}
		if (BossIcon.Length != 0)
		{
			num ^= BossIcon.GetHashCode();
		}
		if (MutationDesStrKey.Length != 0)
		{
			num ^= MutationDesStrKey.GetHashCode();
		}
		if (LayerNameStrKey.Length != 0)
		{
			num ^= LayerNameStrKey.GetHashCode();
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
		if (LevelGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelGroupId);
		}
		if (Layer != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Layer);
		}
		if (LevelType != SixXuanXuLevelType.SixXuanXuLevelType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PreLevelId);
		}
		if (UnlockDayAfterActiveStart != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(UnlockDayAfterActiveStart);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleSceneId);
		}
		if (FirstReward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FirstReward);
		}
		if (MutationId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(MutationId);
		}
		if (BossIcon.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(BossIcon);
		}
		if (MutationDesStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(MutationDesStrKey);
		}
		if (LayerNameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(LayerNameStrKey);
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
		if (LevelGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroupId);
		}
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
		if (LevelType != SixXuanXuLevelType.SixXuanXuLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevelId);
		}
		if (UnlockDayAfterActiveStart != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDayAfterActiveStart);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (FirstReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstReward);
		}
		if (MutationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MutationId);
		}
		if (BossIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BossIcon);
		}
		if (MutationDesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MutationDesStrKey);
		}
		if (LayerNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LayerNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LevelGroupId != 0)
			{
				LevelGroupId = p1.LevelGroupId;
			}
			if (p1.Layer != 0)
			{
				Layer = p1.Layer;
			}
			if (p1.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_Unknow)
			{
				LevelType = p1.LevelType;
			}
			if (p1.PreLevelId != 0)
			{
				PreLevelId = p1.PreLevelId;
			}
			if (p1.UnlockDayAfterActiveStart != 0)
			{
				UnlockDayAfterActiveStart = p1.UnlockDayAfterActiveStart;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.FirstReward != 0)
			{
				FirstReward = p1.FirstReward;
			}
			if (p1.MutationId != 0)
			{
				MutationId = p1.MutationId;
			}
			if (p1.BossIcon.Length != 0)
			{
				BossIcon = p1.BossIcon;
			}
			if (p1.MutationDesStrKey.Length != 0)
			{
				MutationDesStrKey = p1.MutationDesStrKey;
			}
			if (p1.LayerNameStrKey.Length != 0)
			{
				LayerNameStrKey = p1.LayerNameStrKey;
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
				LevelGroupId = p1.ReadInt32();
				break;
			case 32u:
				Layer = p1.ReadInt32();
				break;
			case 40u:
				LevelType_ = (SixXuanXuLevelType)p1.ReadEnum();
				break;
			case 48u:
				PreLevelId = p1.ReadInt32();
				break;
			case 56u:
				UnlockDayAfterActiveStart = p1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 72u:
				FirstReward = p1.ReadInt32();
				break;
			case 80u:
				MutationId = p1.ReadInt32();
				break;
			case 90u:
				BossIcon = string.Intern(p1.ReadString());
				break;
			case 98u:
				MutationDesStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				LayerNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
