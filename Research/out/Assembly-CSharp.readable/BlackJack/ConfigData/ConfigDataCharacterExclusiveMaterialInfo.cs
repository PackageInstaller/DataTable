using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterExclusiveMaterialInfo : IMessage<ConfigDataCharacterExclusiveMaterialInfo>, IMessage, IEquatable<ConfigDataCharacterExclusiveMaterialInfo>, IDeepCloneable<ConfigDataCharacterExclusiveMaterialInfo>
{
	private static readonly MessageParser<ConfigDataCharacterExclusiveMaterialInfo> _parser = new MessageParser<ConfigDataCharacterExclusiveMaterialInfo>(() => new ConfigDataCharacterExclusiveMaterialInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InnerPowerMaterialIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InnerPowerMaterialId_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InnerPowerMaterialId_ = CommonFields.DefaultInts;

	public const int DivineWeaponMaterialIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DivineWeaponMaterialId_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DivineWeaponMaterialId_ = CommonFields.DefaultInts;

	public const int InnerForceMaterialIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_InnerForceMaterialId_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> InnerForceMaterialId_ = CommonFields.DefaultInts;

	public const int ArcaneSkillMaterialIdFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ArcaneSkillMaterialId_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ArcaneSkillMaterialId_ = CommonFields.DefaultInts;

	public const int StarCrystalAttackSSRFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_StarCrystalAttackSSR_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> StarCrystalAttackSSR_ = CommonFields.DefaultInts;

	public const int StarCrystalDefendSSRFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_StarCrystalDefendSSR_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> StarCrystalDefendSSR_ = CommonFields.DefaultInts;

	public const int StarCrystalHpSSRFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_StarCrystalHpSSR_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> StarCrystalHpSSR_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterExclusiveMaterialInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterExclusiveMaterialInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InnerPowerMaterialId => InnerPowerMaterialId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DivineWeaponMaterialId => DivineWeaponMaterialId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InnerForceMaterialId => InnerForceMaterialId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ArcaneSkillMaterialId => ArcaneSkillMaterialId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StarCrystalAttackSSR => StarCrystalAttackSSR_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StarCrystalDefendSSR => StarCrystalDefendSSR_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StarCrystalHpSSR => StarCrystalHpSSR_;

	[DebuggerNonUserCode]
	public ConfigDataCharacterExclusiveMaterialInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterExclusiveMaterialInfo(ConfigDataCharacterExclusiveMaterialInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InnerPowerMaterialId_ = p1.InnerPowerMaterialId_.Clone();
		DivineWeaponMaterialId_ = p1.DivineWeaponMaterialId_.Clone();
		InnerForceMaterialId_ = p1.InnerForceMaterialId_.Clone();
		ArcaneSkillMaterialId_ = p1.ArcaneSkillMaterialId_.Clone();
		StarCrystalAttackSSR_ = p1.StarCrystalAttackSSR_.Clone();
		StarCrystalDefendSSR_ = p1.StarCrystalDefendSSR_.Clone();
		StarCrystalHpSSR_ = p1.StarCrystalHpSSR_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterExclusiveMaterialInfo Clone()
	{
		return new ConfigDataCharacterExclusiveMaterialInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterExclusiveMaterialInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterExclusiveMaterialInfo p1)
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
		if (!InnerPowerMaterialId_.Equals(p1.InnerPowerMaterialId_))
		{
			return false;
		}
		if (!DivineWeaponMaterialId_.Equals(p1.DivineWeaponMaterialId_))
		{
			return false;
		}
		if (!InnerForceMaterialId_.Equals(p1.InnerForceMaterialId_))
		{
			return false;
		}
		if (!ArcaneSkillMaterialId_.Equals(p1.ArcaneSkillMaterialId_))
		{
			return false;
		}
		if (!StarCrystalAttackSSR_.Equals(p1.StarCrystalAttackSSR_))
		{
			return false;
		}
		if (!StarCrystalDefendSSR_.Equals(p1.StarCrystalDefendSSR_))
		{
			return false;
		}
		if (!StarCrystalHpSSR_.Equals(p1.StarCrystalHpSSR_))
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
		num ^= InnerPowerMaterialId_.GetHashCode();
		num ^= DivineWeaponMaterialId_.GetHashCode();
		num ^= InnerForceMaterialId_.GetHashCode();
		num ^= ArcaneSkillMaterialId_.GetHashCode();
		num ^= StarCrystalAttackSSR_.GetHashCode();
		num ^= StarCrystalDefendSSR_.GetHashCode();
		num ^= StarCrystalHpSSR_.GetHashCode();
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
		InnerPowerMaterialId_.WriteTo(p1, _repeated_InnerPowerMaterialId_codec);
		DivineWeaponMaterialId_.WriteTo(p1, _repeated_DivineWeaponMaterialId_codec);
		InnerForceMaterialId_.WriteTo(p1, _repeated_InnerForceMaterialId_codec);
		ArcaneSkillMaterialId_.WriteTo(p1, _repeated_ArcaneSkillMaterialId_codec);
		StarCrystalAttackSSR_.WriteTo(p1, _repeated_StarCrystalAttackSSR_codec);
		StarCrystalDefendSSR_.WriteTo(p1, _repeated_StarCrystalDefendSSR_codec);
		StarCrystalHpSSR_.WriteTo(p1, _repeated_StarCrystalHpSSR_codec);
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
		num += InnerPowerMaterialId_.CalculateSize(_repeated_InnerPowerMaterialId_codec);
		num += DivineWeaponMaterialId_.CalculateSize(_repeated_DivineWeaponMaterialId_codec);
		num += InnerForceMaterialId_.CalculateSize(_repeated_InnerForceMaterialId_codec);
		num += ArcaneSkillMaterialId_.CalculateSize(_repeated_ArcaneSkillMaterialId_codec);
		num += StarCrystalAttackSSR_.CalculateSize(_repeated_StarCrystalAttackSSR_codec);
		num += StarCrystalDefendSSR_.CalculateSize(_repeated_StarCrystalDefendSSR_codec);
		num += StarCrystalHpSSR_.CalculateSize(_repeated_StarCrystalHpSSR_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterExclusiveMaterialInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InnerPowerMaterialId_ == CommonFields.DefaultInts)
		{
			InnerPowerMaterialId_ = CommonFields.TempInts;
			InnerPowerMaterialId_.Add(p1.InnerPowerMaterialId_);
			if (InnerPowerMaterialId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerPowerMaterialId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerPowerMaterialId_.Add(p1.InnerPowerMaterialId_);
		}
		if (DivineWeaponMaterialId_ == CommonFields.DefaultInts)
		{
			DivineWeaponMaterialId_ = CommonFields.TempInts;
			DivineWeaponMaterialId_.Add(p1.DivineWeaponMaterialId_);
			if (DivineWeaponMaterialId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DivineWeaponMaterialId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DivineWeaponMaterialId_.Add(p1.DivineWeaponMaterialId_);
		}
		if (InnerForceMaterialId_ == CommonFields.DefaultInts)
		{
			InnerForceMaterialId_ = CommonFields.TempInts;
			InnerForceMaterialId_.Add(p1.InnerForceMaterialId_);
			if (InnerForceMaterialId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerForceMaterialId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerForceMaterialId_.Add(p1.InnerForceMaterialId_);
		}
		if (ArcaneSkillMaterialId_ == CommonFields.DefaultInts)
		{
			ArcaneSkillMaterialId_ = CommonFields.TempInts;
			ArcaneSkillMaterialId_.Add(p1.ArcaneSkillMaterialId_);
			if (ArcaneSkillMaterialId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ArcaneSkillMaterialId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ArcaneSkillMaterialId_.Add(p1.ArcaneSkillMaterialId_);
		}
		if (StarCrystalAttackSSR_ == CommonFields.DefaultInts)
		{
			StarCrystalAttackSSR_ = CommonFields.TempInts;
			StarCrystalAttackSSR_.Add(p1.StarCrystalAttackSSR_);
			if (StarCrystalAttackSSR_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StarCrystalAttackSSR_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StarCrystalAttackSSR_.Add(p1.StarCrystalAttackSSR_);
		}
		if (StarCrystalDefendSSR_ == CommonFields.DefaultInts)
		{
			StarCrystalDefendSSR_ = CommonFields.TempInts;
			StarCrystalDefendSSR_.Add(p1.StarCrystalDefendSSR_);
			if (StarCrystalDefendSSR_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StarCrystalDefendSSR_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StarCrystalDefendSSR_.Add(p1.StarCrystalDefendSSR_);
		}
		if (StarCrystalHpSSR_ == CommonFields.DefaultInts)
		{
			StarCrystalHpSSR_ = CommonFields.TempInts;
			StarCrystalHpSSR_.Add(p1.StarCrystalHpSSR_);
			if (StarCrystalHpSSR_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StarCrystalHpSSR_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StarCrystalHpSSR_.Add(p1.StarCrystalHpSSR_);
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
			case 26u:
				if (InnerPowerMaterialId_ == CommonFields.DefaultInts)
				{
					InnerPowerMaterialId_ = CommonFields.TempInts;
					InnerPowerMaterialId_.AddEntriesFrom(p1, _repeated_InnerPowerMaterialId_codec);
					if (InnerPowerMaterialId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerPowerMaterialId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerPowerMaterialId_.AddEntriesFrom(p1, _repeated_InnerPowerMaterialId_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DivineWeaponMaterialId_ == CommonFields.DefaultInts)
				{
					DivineWeaponMaterialId_ = CommonFields.TempInts;
					DivineWeaponMaterialId_.AddEntriesFrom(p1, _repeated_DivineWeaponMaterialId_codec);
					if (DivineWeaponMaterialId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DivineWeaponMaterialId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DivineWeaponMaterialId_.AddEntriesFrom(p1, _repeated_DivineWeaponMaterialId_codec);
				}
				break;
			case 40u:
			case 42u:
				if (InnerForceMaterialId_ == CommonFields.DefaultInts)
				{
					InnerForceMaterialId_ = CommonFields.TempInts;
					InnerForceMaterialId_.AddEntriesFrom(p1, _repeated_InnerForceMaterialId_codec);
					if (InnerForceMaterialId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerForceMaterialId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerForceMaterialId_.AddEntriesFrom(p1, _repeated_InnerForceMaterialId_codec);
				}
				break;
			case 48u:
			case 50u:
				if (ArcaneSkillMaterialId_ == CommonFields.DefaultInts)
				{
					ArcaneSkillMaterialId_ = CommonFields.TempInts;
					ArcaneSkillMaterialId_.AddEntriesFrom(p1, _repeated_ArcaneSkillMaterialId_codec);
					if (ArcaneSkillMaterialId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ArcaneSkillMaterialId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ArcaneSkillMaterialId_.AddEntriesFrom(p1, _repeated_ArcaneSkillMaterialId_codec);
				}
				break;
			case 56u:
			case 58u:
				if (StarCrystalAttackSSR_ == CommonFields.DefaultInts)
				{
					StarCrystalAttackSSR_ = CommonFields.TempInts;
					StarCrystalAttackSSR_.AddEntriesFrom(p1, _repeated_StarCrystalAttackSSR_codec);
					if (StarCrystalAttackSSR_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StarCrystalAttackSSR_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StarCrystalAttackSSR_.AddEntriesFrom(p1, _repeated_StarCrystalAttackSSR_codec);
				}
				break;
			case 64u:
			case 66u:
				if (StarCrystalDefendSSR_ == CommonFields.DefaultInts)
				{
					StarCrystalDefendSSR_ = CommonFields.TempInts;
					StarCrystalDefendSSR_.AddEntriesFrom(p1, _repeated_StarCrystalDefendSSR_codec);
					if (StarCrystalDefendSSR_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StarCrystalDefendSSR_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StarCrystalDefendSSR_.AddEntriesFrom(p1, _repeated_StarCrystalDefendSSR_codec);
				}
				break;
			case 72u:
			case 74u:
				if (StarCrystalHpSSR_ == CommonFields.DefaultInts)
				{
					StarCrystalHpSSR_ = CommonFields.TempInts;
					StarCrystalHpSSR_.AddEntriesFrom(p1, _repeated_StarCrystalHpSSR_codec);
					if (StarCrystalHpSSR_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StarCrystalHpSSR_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StarCrystalHpSSR_.AddEntriesFrom(p1, _repeated_StarCrystalHpSSR_codec);
				}
				break;
			}
		}
	}
}
