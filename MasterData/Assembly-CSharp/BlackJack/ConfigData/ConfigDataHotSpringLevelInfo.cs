using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHotSpringLevelInfo : IMessage<ConfigDataHotSpringLevelInfo>, IMessage, IEquatable<ConfigDataHotSpringLevelInfo>, IDeepCloneable<ConfigDataHotSpringLevelInfo>
{
	private int m_nextLevelId;

	private static readonly MessageParser<ConfigDataHotSpringLevelInfo> _parser = new MessageParser<ConfigDataHotSpringLevelInfo>(() => new ConfigDataHotSpringLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreIdFieldNumber = 3;

	private int PreId_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int PassSocreFieldNumber = 5;

	private int PassSocre_;

	public const int SpringFestivalLevelFieldNumber = 6;

	private int SpringFestivalLevel_;

	public const int RandomRoleCountFieldNumber = 7;

	private int RandomRoleCount_;

	public const int RolesFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Roles_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Roles_ = CommonFields.DefaultInts;

	public const int WeightsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_Weights_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> Weights_ = CommonFields.DefaultInts;

	public const int LevelMapIdFieldNumber = 10;

	private int LevelMapId_;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public const int UnlockConditionDescStrKeyFieldNumber = 12;

	private string UnlockConditionDescStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHotSpringLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHotSpringLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreId
	{
		get
		{
			return PreId_;
		}
		set
		{
			PreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public int PassSocre
	{
		get
		{
			return PassSocre_;
		}
		set
		{
			PassSocre_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpringFestivalLevel
	{
		get
		{
			return SpringFestivalLevel_;
		}
		set
		{
			SpringFestivalLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomRoleCount
	{
		get
		{
			return RandomRoleCount_;
		}
		set
		{
			RandomRoleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Roles => Roles_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Weights => Weights_;

	[DebuggerNonUserCode]
	public int LevelMapId
	{
		get
		{
			return LevelMapId_;
		}
		set
		{
			LevelMapId_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string UnlockConditionDescStrKey
	{
		get
		{
			return UnlockConditionDescStrKey_;
		}
		set
		{
			UnlockConditionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockConditionDesc => ConfigDataUtils._0024MGb(UnlockConditionDescStrKey);

	public void SetNextLevelId(int _1)
	{
		m_nextLevelId = _1;
	}

	public int GetNextLevelId()
	{
		ConfigDataLoader.Instance.GetAllConfigDataHotSpringLevelInfo();
		return m_nextLevelId;
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelInfo(ConfigDataHotSpringLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PreId_ = _1.PreId_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		PassSocre_ = _1.PassSocre_;
		SpringFestivalLevel_ = _1.SpringFestivalLevel_;
		RandomRoleCount_ = _1.RandomRoleCount_;
		Roles_ = _1.Roles_.Clone();
		Weights_ = _1.Weights_.Clone();
		LevelMapId_ = _1.LevelMapId_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockConditionDescStrKey_ = _1.UnlockConditionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelInfo Clone()
	{
		return new ConfigDataHotSpringLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHotSpringLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringLevelInfo _1)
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
		if (PreId != _1.PreId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (PassSocre != _1.PassSocre)
		{
			return false;
		}
		if (SpringFestivalLevel != _1.SpringFestivalLevel)
		{
			return false;
		}
		if (RandomRoleCount != _1.RandomRoleCount)
		{
			return false;
		}
		if (!Roles_.Equals(_1.Roles_))
		{
			return false;
		}
		if (!Weights_.Equals(_1.Weights_))
		{
			return false;
		}
		if (LevelMapId != _1.LevelMapId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockConditionDescStrKey != _1.UnlockConditionDescStrKey)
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
		if (PreId != 0)
		{
			num ^= PreId.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (PassSocre != 0)
		{
			num ^= PassSocre.GetHashCode();
		}
		if (SpringFestivalLevel != 0)
		{
			num ^= SpringFestivalLevel.GetHashCode();
		}
		if (RandomRoleCount != 0)
		{
			num ^= RandomRoleCount.GetHashCode();
		}
		num ^= Roles_.GetHashCode();
		num ^= Weights_.GetHashCode();
		if (LevelMapId != 0)
		{
			num ^= LevelMapId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockConditionDescStrKey.Length != 0)
		{
			num ^= UnlockConditionDescStrKey.GetHashCode();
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
		if (PreId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreId);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		if (PassSocre != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PassSocre);
		}
		if (SpringFestivalLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SpringFestivalLevel);
		}
		if (RandomRoleCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RandomRoleCount);
		}
		Roles_.WriteTo(_1, _repeated_Roles_codec);
		Weights_.WriteTo(_1, _repeated_Weights_codec);
		if (LevelMapId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(LevelMapId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
		}
		if (UnlockConditionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(UnlockConditionDescStrKey);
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
		if (PreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreId);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (PassSocre != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassSocre);
		}
		if (SpringFestivalLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpringFestivalLevel);
		}
		if (RandomRoleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomRoleCount);
		}
		num += Roles_.CalculateSize(_repeated_Roles_codec);
		num += Weights_.CalculateSize(_repeated_Weights_codec);
		if (LevelMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelMapId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockConditionDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockConditionDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHotSpringLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PreId != 0)
		{
			PreId = _1.PreId;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (_1.PassSocre != 0)
		{
			PassSocre = _1.PassSocre;
		}
		if (_1.SpringFestivalLevel != 0)
		{
			SpringFestivalLevel = _1.SpringFestivalLevel;
		}
		if (_1.RandomRoleCount != 0)
		{
			RandomRoleCount = _1.RandomRoleCount;
		}
		if (Roles_ == CommonFields.DefaultInts)
		{
			Roles_ = CommonFields.TempInts;
			Roles_.Add(_1.Roles_);
			if (Roles_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Roles_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Roles_.Add(_1.Roles_);
		}
		if (Weights_ == CommonFields.DefaultInts)
		{
			Weights_ = CommonFields.TempInts;
			Weights_.Add(_1.Weights_);
			if (Weights_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Weights_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Weights_.Add(_1.Weights_);
		}
		if (_1.LevelMapId != 0)
		{
			LevelMapId = _1.LevelMapId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockConditionDescStrKey.Length != 0)
		{
			UnlockConditionDescStrKey = _1.UnlockConditionDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				PreId = _1.ReadInt32();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
				PassSocre = _1.ReadInt32();
				break;
			case 48u:
				SpringFestivalLevel = _1.ReadInt32();
				break;
			case 56u:
				RandomRoleCount = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (Roles_ == CommonFields.DefaultInts)
				{
					Roles_ = CommonFields.TempInts;
					Roles_.AddEntriesFrom(_1, _repeated_Roles_codec);
					if (Roles_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Roles_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Roles_.AddEntriesFrom(_1, _repeated_Roles_codec);
				}
				break;
			case 72u:
			case 74u:
				if (Weights_ == CommonFields.DefaultInts)
				{
					Weights_ = CommonFields.TempInts;
					Weights_.AddEntriesFrom(_1, _repeated_Weights_codec);
					if (Weights_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Weights_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Weights_.AddEntriesFrom(_1, _repeated_Weights_codec);
				}
				break;
			case 80u:
				LevelMapId = _1.ReadInt32();
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				UnlockConditionDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
