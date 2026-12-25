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
	public ConfigDataDivineWeaponInfo(ConfigDataDivineWeaponInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockWeaponEnhanceLevel_ = p1.UnlockWeaponEnhanceLevel_;
		Achievements_ = p1.Achievements_.Clone();
		EnhanceGroups_ = p1.EnhanceGroups_.Clone();
		SkillUnitId_ = p1.SkillUnitId_;
		IsFake_ = p1.IsFake_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponInfo Clone()
	{
		return new ConfigDataDivineWeaponInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDivineWeaponInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponInfo p1)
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
		if (UnlockWeaponEnhanceLevel != p1.UnlockWeaponEnhanceLevel)
		{
			return false;
		}
		if (!Achievements_.Equals(p1.Achievements_))
		{
			return false;
		}
		if (!EnhanceGroups_.Equals(p1.EnhanceGroups_))
		{
			return false;
		}
		if (SkillUnitId != p1.SkillUnitId)
		{
			return false;
		}
		if (IsFake != p1.IsFake)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (UnlockWeaponEnhanceLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockWeaponEnhanceLevel);
		}
		Achievements_.WriteTo(p1, _repeated_Achievements_codec);
		EnhanceGroups_.WriteTo(p1, _repeated_EnhanceGroups_codec);
		if (SkillUnitId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SkillUnitId);
		}
		if (IsFake)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsFake);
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
	public void MergeFrom(ConfigDataDivineWeaponInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockWeaponEnhanceLevel != 0)
		{
			UnlockWeaponEnhanceLevel = p1.UnlockWeaponEnhanceLevel;
		}
		if (Achievements_ == CommonFields.DefaultInts)
		{
			Achievements_ = CommonFields.TempInts;
			Achievements_.Add(p1.Achievements_);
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
			Achievements_.Add(p1.Achievements_);
		}
		if (EnhanceGroups_ == CommonFields.DefaultInts)
		{
			EnhanceGroups_ = CommonFields.TempInts;
			EnhanceGroups_.Add(p1.EnhanceGroups_);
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
			EnhanceGroups_.Add(p1.EnhanceGroups_);
		}
		if (p1.SkillUnitId != 0)
		{
			SkillUnitId = p1.SkillUnitId;
		}
		if (p1.IsFake)
		{
			IsFake = p1.IsFake;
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
				UnlockWeaponEnhanceLevel = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Achievements_ == CommonFields.DefaultInts)
				{
					Achievements_ = CommonFields.TempInts;
					Achievements_.AddEntriesFrom(p1, _repeated_Achievements_codec);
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
					Achievements_.AddEntriesFrom(p1, _repeated_Achievements_codec);
				}
				break;
			case 40u:
			case 42u:
				if (EnhanceGroups_ == CommonFields.DefaultInts)
				{
					EnhanceGroups_ = CommonFields.TempInts;
					EnhanceGroups_.AddEntriesFrom(p1, _repeated_EnhanceGroups_codec);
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
					EnhanceGroups_.AddEntriesFrom(p1, _repeated_EnhanceGroups_codec);
				}
				break;
			case 48u:
				SkillUnitId = p1.ReadInt32();
				break;
			case 56u:
				IsFake = p1.ReadBool();
				break;
			}
		}
	}
}
