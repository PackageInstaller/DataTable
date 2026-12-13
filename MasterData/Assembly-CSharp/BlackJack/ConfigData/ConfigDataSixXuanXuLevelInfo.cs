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

	public string MutationDes => ConfigDataUtils._0024MGb(MutationDesStrKey);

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

	public string LayerName => ConfigDataUtils._0024MGb(LayerNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuLevelInfo(ConfigDataSixXuanXuLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelGroupId_ = _1.LevelGroupId_;
		Layer_ = _1.Layer_;
		LevelType_ = _1.LevelType_;
		PreLevelId_ = _1.PreLevelId_;
		UnlockDayAfterActiveStart_ = _1.UnlockDayAfterActiveStart_;
		BattleSceneId_ = _1.BattleSceneId_;
		FirstReward_ = _1.FirstReward_;
		MutationId_ = _1.MutationId_;
		BossIcon_ = _1.BossIcon_;
		MutationDesStrKey_ = _1.MutationDesStrKey_;
		LayerNameStrKey_ = _1.LayerNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuLevelInfo Clone()
	{
		return new ConfigDataSixXuanXuLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSixXuanXuLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuLevelInfo _1)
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
		if (LevelGroupId != _1.LevelGroupId)
		{
			return false;
		}
		if (Layer != _1.Layer)
		{
			return false;
		}
		if (LevelType != _1.LevelType)
		{
			return false;
		}
		if (PreLevelId != _1.PreLevelId)
		{
			return false;
		}
		if (UnlockDayAfterActiveStart != _1.UnlockDayAfterActiveStart)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (FirstReward != _1.FirstReward)
		{
			return false;
		}
		if (MutationId != _1.MutationId)
		{
			return false;
		}
		if (BossIcon != _1.BossIcon)
		{
			return false;
		}
		if (MutationDesStrKey != _1.MutationDesStrKey)
		{
			return false;
		}
		if (LayerNameStrKey != _1.LayerNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelGroupId);
		}
		if (Layer != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Layer);
		}
		if (LevelType != SixXuanXuLevelType.SixXuanXuLevelType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)LevelType);
		}
		if (PreLevelId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PreLevelId);
		}
		if (UnlockDayAfterActiveStart != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(UnlockDayAfterActiveStart);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleSceneId);
		}
		if (FirstReward != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstReward);
		}
		if (MutationId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(MutationId);
		}
		if (BossIcon.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(BossIcon);
		}
		if (MutationDesStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(MutationDesStrKey);
		}
		if (LayerNameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(LayerNameStrKey);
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
	public void MergeFrom(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.LevelGroupId != 0)
			{
				LevelGroupId = _1.LevelGroupId;
			}
			if (_1.Layer != 0)
			{
				Layer = _1.Layer;
			}
			if (_1.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_Unknow)
			{
				LevelType = _1.LevelType;
			}
			if (_1.PreLevelId != 0)
			{
				PreLevelId = _1.PreLevelId;
			}
			if (_1.UnlockDayAfterActiveStart != 0)
			{
				UnlockDayAfterActiveStart = _1.UnlockDayAfterActiveStart;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
			}
			if (_1.FirstReward != 0)
			{
				FirstReward = _1.FirstReward;
			}
			if (_1.MutationId != 0)
			{
				MutationId = _1.MutationId;
			}
			if (_1.BossIcon.Length != 0)
			{
				BossIcon = _1.BossIcon;
			}
			if (_1.MutationDesStrKey.Length != 0)
			{
				MutationDesStrKey = _1.MutationDesStrKey;
			}
			if (_1.LayerNameStrKey.Length != 0)
			{
				LayerNameStrKey = _1.LayerNameStrKey;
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
				LevelGroupId = _1.ReadInt32();
				break;
			case 32u:
				Layer = _1.ReadInt32();
				break;
			case 40u:
				LevelType_ = (SixXuanXuLevelType)_1.ReadEnum();
				break;
			case 48u:
				PreLevelId = _1.ReadInt32();
				break;
			case 56u:
				UnlockDayAfterActiveStart = _1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 72u:
				FirstReward = _1.ReadInt32();
				break;
			case 80u:
				MutationId = _1.ReadInt32();
				break;
			case 90u:
				BossIcon = string.Intern(_1.ReadString());
				break;
			case 98u:
				MutationDesStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				LayerNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
