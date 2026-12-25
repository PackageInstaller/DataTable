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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string UnlockConditionDesc => ConfigDataUtils._0024Shb(UnlockConditionDescStrKey);

	public void SetNextLevelId(int p1)
	{
		m_nextLevelId = p1;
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
	public ConfigDataHotSpringLevelInfo(ConfigDataHotSpringLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreId_ = p1.PreId_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		PassSocre_ = p1.PassSocre_;
		SpringFestivalLevel_ = p1.SpringFestivalLevel_;
		RandomRoleCount_ = p1.RandomRoleCount_;
		Roles_ = p1.Roles_.Clone();
		Weights_ = p1.Weights_.Clone();
		LevelMapId_ = p1.LevelMapId_;
		NameStrKey_ = p1.NameStrKey_;
		UnlockConditionDescStrKey_ = p1.UnlockConditionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelInfo Clone()
	{
		return new ConfigDataHotSpringLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHotSpringLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringLevelInfo p1)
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
		if (PreId != p1.PreId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (PassSocre != p1.PassSocre)
		{
			return false;
		}
		if (SpringFestivalLevel != p1.SpringFestivalLevel)
		{
			return false;
		}
		if (RandomRoleCount != p1.RandomRoleCount)
		{
			return false;
		}
		if (!Roles_.Equals(p1.Roles_))
		{
			return false;
		}
		if (!Weights_.Equals(p1.Weights_))
		{
			return false;
		}
		if (LevelMapId != p1.LevelMapId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnlockConditionDescStrKey != p1.UnlockConditionDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PreId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PreId);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (PassSocre != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PassSocre);
		}
		if (SpringFestivalLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SpringFestivalLevel);
		}
		if (RandomRoleCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RandomRoleCount);
		}
		Roles_.WriteTo(p1, _repeated_Roles_codec);
		Weights_.WriteTo(p1, _repeated_Weights_codec);
		if (LevelMapId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(LevelMapId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
		}
		if (UnlockConditionDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(UnlockConditionDescStrKey);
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
	public void MergeFrom(ConfigDataHotSpringLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PreId != 0)
		{
			PreId = p1.PreId;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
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
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (p1.PassSocre != 0)
		{
			PassSocre = p1.PassSocre;
		}
		if (p1.SpringFestivalLevel != 0)
		{
			SpringFestivalLevel = p1.SpringFestivalLevel;
		}
		if (p1.RandomRoleCount != 0)
		{
			RandomRoleCount = p1.RandomRoleCount;
		}
		if (Roles_ == CommonFields.DefaultInts)
		{
			Roles_ = CommonFields.TempInts;
			Roles_.Add(p1.Roles_);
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
			Roles_.Add(p1.Roles_);
		}
		if (Weights_ == CommonFields.DefaultInts)
		{
			Weights_ = CommonFields.TempInts;
			Weights_.Add(p1.Weights_);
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
			Weights_.Add(p1.Weights_);
		}
		if (p1.LevelMapId != 0)
		{
			LevelMapId = p1.LevelMapId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.UnlockConditionDescStrKey.Length != 0)
		{
			UnlockConditionDescStrKey = p1.UnlockConditionDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				PreId = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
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
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
				PassSocre = p1.ReadInt32();
				break;
			case 48u:
				SpringFestivalLevel = p1.ReadInt32();
				break;
			case 56u:
				RandomRoleCount = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (Roles_ == CommonFields.DefaultInts)
				{
					Roles_ = CommonFields.TempInts;
					Roles_.AddEntriesFrom(p1, _repeated_Roles_codec);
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
					Roles_.AddEntriesFrom(p1, _repeated_Roles_codec);
				}
				break;
			case 72u:
			case 74u:
				if (Weights_ == CommonFields.DefaultInts)
				{
					Weights_ = CommonFields.TempInts;
					Weights_.AddEntriesFrom(p1, _repeated_Weights_codec);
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
					Weights_.AddEntriesFrom(p1, _repeated_Weights_codec);
				}
				break;
			case 80u:
				LevelMapId = p1.ReadInt32();
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				UnlockConditionDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
