using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDivineWeaponInfo : IMessage<ConfigDataDivineWeaponInfo>, IMessage, IEquatable<ConfigDataDivineWeaponInfo>, IDeepCloneable<ConfigDataDivineWeaponInfo>
{
	public Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> EnhanceGroupInfoDic = new Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>>();

	private static readonly MessageParser<ConfigDataDivineWeaponInfo> _parser = new MessageParser<ConfigDataDivineWeaponInfo>(() => new ConfigDataDivineWeaponInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockWeaponEnhanceLevelFieldNumber = 3;

	private int UnlockWeaponEnhanceLevel_;

	public const int AchievementsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Achievements_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Achievements_ = CommonFields.DefaultInts;

	public const int EnhanceGroupsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EnhanceGroups_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EnhanceGroups_ = CommonFields.DefaultInts;

	public const int SkillUnitIdFieldNumber = 6;

	private int SkillUnitId_;

	public const int IsFakeFieldNumber = 7;

	private bool IsFake_;

	public int WeaponGrade { get; set; }

	public ConfigDataDivineWeaponEnhanceUnitInfo SkillUnitInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDivineWeaponInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDivineWeaponInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockWeaponEnhanceLevel
	{
		get
		{
			return UnlockWeaponEnhanceLevel_;
		}
		set
		{
			UnlockWeaponEnhanceLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Achievements => Achievements_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EnhanceGroups => EnhanceGroups_;

	[DebuggerNonUserCode]
	public int SkillUnitId
	{
		get
		{
			return SkillUnitId_;
		}
		set
		{
			SkillUnitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFake
	{
		get
		{
			return IsFake_;
		}
		set
		{
			IsFake_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponInfo(ConfigDataDivineWeaponInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockWeaponEnhanceLevel_ = _1.UnlockWeaponEnhanceLevel_;
		Achievements_ = _1.Achievements_.Clone();
		EnhanceGroups_ = _1.EnhanceGroups_.Clone();
		SkillUnitId_ = _1.SkillUnitId_;
		IsFake_ = _1.IsFake_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponInfo Clone()
	{
		return new ConfigDataDivineWeaponInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDivineWeaponInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponInfo _1)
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
		if (UnlockWeaponEnhanceLevel != _1.UnlockWeaponEnhanceLevel)
		{
			return false;
		}
		if (!Achievements_.Equals(_1.Achievements_))
		{
			return false;
		}
		if (!EnhanceGroups_.Equals(_1.EnhanceGroups_))
		{
			return false;
		}
		if (SkillUnitId != _1.SkillUnitId)
		{
			return false;
		}
		if (IsFake != _1.IsFake)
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
		if (UnlockWeaponEnhanceLevel != 0)
		{
			num ^= UnlockWeaponEnhanceLevel.GetHashCode();
		}
		num ^= Achievements_.GetHashCode();
		num ^= EnhanceGroups_.GetHashCode();
		if (SkillUnitId != 0)
		{
			num ^= SkillUnitId.GetHashCode();
		}
		if (IsFake)
		{
			num ^= IsFake.GetHashCode();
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
		if (UnlockWeaponEnhanceLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockWeaponEnhanceLevel);
		}
		Achievements_.WriteTo(_1, _repeated_Achievements_codec);
		EnhanceGroups_.WriteTo(_1, _repeated_EnhanceGroups_codec);
		if (SkillUnitId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SkillUnitId);
		}
		if (IsFake)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsFake);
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
		if (UnlockWeaponEnhanceLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockWeaponEnhanceLevel);
		}
		num += Achievements_.CalculateSize(_repeated_Achievements_codec);
		num += EnhanceGroups_.CalculateSize(_repeated_EnhanceGroups_codec);
		if (SkillUnitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillUnitId);
		}
		if (IsFake)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDivineWeaponInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UnlockWeaponEnhanceLevel != 0)
		{
			UnlockWeaponEnhanceLevel = _1.UnlockWeaponEnhanceLevel;
		}
		if (Achievements_ == CommonFields.DefaultInts)
		{
			Achievements_ = CommonFields.TempInts;
			Achievements_.Add(_1.Achievements_);
			if (Achievements_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Achievements_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Achievements_.Add(_1.Achievements_);
		}
		if (EnhanceGroups_ == CommonFields.DefaultInts)
		{
			EnhanceGroups_ = CommonFields.TempInts;
			EnhanceGroups_.Add(_1.EnhanceGroups_);
			if (EnhanceGroups_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnhanceGroups_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnhanceGroups_.Add(_1.EnhanceGroups_);
		}
		if (_1.SkillUnitId != 0)
		{
			SkillUnitId = _1.SkillUnitId;
		}
		if (_1.IsFake)
		{
			IsFake = _1.IsFake;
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
				UnlockWeaponEnhanceLevel = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Achievements_ == CommonFields.DefaultInts)
				{
					Achievements_ = CommonFields.TempInts;
					Achievements_.AddEntriesFrom(_1, _repeated_Achievements_codec);
					if (Achievements_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Achievements_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Achievements_.AddEntriesFrom(_1, _repeated_Achievements_codec);
				}
				break;
			case 40u:
			case 42u:
				if (EnhanceGroups_ == CommonFields.DefaultInts)
				{
					EnhanceGroups_ = CommonFields.TempInts;
					EnhanceGroups_.AddEntriesFrom(_1, _repeated_EnhanceGroups_codec);
					if (EnhanceGroups_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnhanceGroups_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnhanceGroups_.AddEntriesFrom(_1, _repeated_EnhanceGroups_codec);
				}
				break;
			case 48u:
				SkillUnitId = _1.ReadInt32();
				break;
			case 56u:
				IsFake = _1.ReadBool();
				break;
			}
		}
	}
}
