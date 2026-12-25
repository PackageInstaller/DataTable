using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleActorShieldInfo : IMessage<ConfigDataBattleActorShieldInfo>, IMessage, IEquatable<ConfigDataBattleActorShieldInfo>, IDeepCloneable<ConfigDataBattleActorShieldInfo>
{
	private static readonly MessageParser<ConfigDataBattleActorShieldInfo> _parser = new MessageParser<ConfigDataBattleActorShieldInfo>(() => new ConfigDataBattleActorShieldInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitHpFieldNumber = 3;

	private int InitHp_;

	public const int HpMaxFieldNumber = 4;

	private int HpMax_;

	public const int RestoreIntervalFieldNumber = 5;

	private int RestoreInterval_;

	public const int AttachBufIdOnRestoreFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AttachBufIdOnRestore_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> AttachBufIdOnRestore_ = CommonFields.DefaultInts;

	public const int AttachBufIdOnBrokenFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AttachBufIdOnBroken_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> AttachBufIdOnBroken_ = CommonFields.DefaultInts;

	public const int DisperseBufCategorySetIdFieldNumber = 8;

	private int DisperseBufCategorySetId_;

	public const int ShieldHpAddByHpMaxPercentFieldNumber = 9;

	private int ShieldHpAddByHpMaxPercent_;

	public const int HpWhenBattleBeginFieldNumber = 10;

	private int HpWhenBattleBegin_;

	public const int ShieldTypeFieldNumber = 11;

	private ShieldType ShieldType_;

	public const int FixedDamageFieldNumber = 12;

	private int FixedDamage_;

	public const int ImmuneAbsoluteDamageFieldNumber = 13;

	private int ImmuneAbsoluteDamage_;

	public const int ImmuneBufDamageFieldNumber = 14;

	private int ImmuneBufDamage_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleActorShieldInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleActorShieldInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InitHp
	{
		get
		{
			return InitHp_;
		}
		set
		{
			InitHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpMax
	{
		get
		{
			return HpMax_;
		}
		set
		{
			HpMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RestoreInterval
	{
		get
		{
			return RestoreInterval_;
		}
		set
		{
			RestoreInterval_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AttachBufIdOnRestore => AttachBufIdOnRestore_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttachBufIdOnBroken => AttachBufIdOnBroken_;

	[DebuggerNonUserCode]
	public int DisperseBufCategorySetId
	{
		get
		{
			return DisperseBufCategorySetId_;
		}
		set
		{
			DisperseBufCategorySetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShieldHpAddByHpMaxPercent
	{
		get
		{
			return ShieldHpAddByHpMaxPercent_;
		}
		set
		{
			ShieldHpAddByHpMaxPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpWhenBattleBegin
	{
		get
		{
			return HpWhenBattleBegin_;
		}
		set
		{
			HpWhenBattleBegin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShieldType ShieldType
	{
		get
		{
			return ShieldType_;
		}
		set
		{
			ShieldType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FixedDamage
	{
		get
		{
			return FixedDamage_;
		}
		set
		{
			FixedDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ImmuneAbsoluteDamage
	{
		get
		{
			return ImmuneAbsoluteDamage_;
		}
		set
		{
			ImmuneAbsoluteDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ImmuneBufDamage
	{
		get
		{
			return ImmuneBufDamage_;
		}
		set
		{
			ImmuneBufDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorShieldInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorShieldInfo(ConfigDataBattleActorShieldInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitHp_ = p1.InitHp_;
		HpMax_ = p1.HpMax_;
		RestoreInterval_ = p1.RestoreInterval_;
		AttachBufIdOnRestore_ = p1.AttachBufIdOnRestore_.Clone();
		AttachBufIdOnBroken_ = p1.AttachBufIdOnBroken_.Clone();
		DisperseBufCategorySetId_ = p1.DisperseBufCategorySetId_;
		ShieldHpAddByHpMaxPercent_ = p1.ShieldHpAddByHpMaxPercent_;
		HpWhenBattleBegin_ = p1.HpWhenBattleBegin_;
		ShieldType_ = p1.ShieldType_;
		FixedDamage_ = p1.FixedDamage_;
		ImmuneAbsoluteDamage_ = p1.ImmuneAbsoluteDamage_;
		ImmuneBufDamage_ = p1.ImmuneBufDamage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorShieldInfo Clone()
	{
		return new ConfigDataBattleActorShieldInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleActorShieldInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleActorShieldInfo p1)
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
		if (InitHp != p1.InitHp)
		{
			return false;
		}
		if (HpMax != p1.HpMax)
		{
			return false;
		}
		if (RestoreInterval != p1.RestoreInterval)
		{
			return false;
		}
		if (!AttachBufIdOnRestore_.Equals(p1.AttachBufIdOnRestore_))
		{
			return false;
		}
		if (!AttachBufIdOnBroken_.Equals(p1.AttachBufIdOnBroken_))
		{
			return false;
		}
		if (DisperseBufCategorySetId != p1.DisperseBufCategorySetId)
		{
			return false;
		}
		if (ShieldHpAddByHpMaxPercent != p1.ShieldHpAddByHpMaxPercent)
		{
			return false;
		}
		if (HpWhenBattleBegin != p1.HpWhenBattleBegin)
		{
			return false;
		}
		if (ShieldType != p1.ShieldType)
		{
			return false;
		}
		if (FixedDamage != p1.FixedDamage)
		{
			return false;
		}
		if (ImmuneAbsoluteDamage != p1.ImmuneAbsoluteDamage)
		{
			return false;
		}
		if (ImmuneBufDamage != p1.ImmuneBufDamage)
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
		if (InitHp != 0)
		{
			num ^= InitHp.GetHashCode();
		}
		if (HpMax != 0)
		{
			num ^= HpMax.GetHashCode();
		}
		if (RestoreInterval != 0)
		{
			num ^= RestoreInterval.GetHashCode();
		}
		num ^= AttachBufIdOnRestore_.GetHashCode();
		num ^= AttachBufIdOnBroken_.GetHashCode();
		if (DisperseBufCategorySetId != 0)
		{
			num ^= DisperseBufCategorySetId.GetHashCode();
		}
		if (ShieldHpAddByHpMaxPercent != 0)
		{
			num ^= ShieldHpAddByHpMaxPercent.GetHashCode();
		}
		if (HpWhenBattleBegin != 0)
		{
			num ^= HpWhenBattleBegin.GetHashCode();
		}
		if (ShieldType != ShieldType.ShieldType_HpShield)
		{
			num ^= ShieldType.GetHashCode();
		}
		if (FixedDamage != 0)
		{
			num ^= FixedDamage.GetHashCode();
		}
		if (ImmuneAbsoluteDamage != 0)
		{
			num ^= ImmuneAbsoluteDamage.GetHashCode();
		}
		if (ImmuneBufDamage != 0)
		{
			num ^= ImmuneBufDamage.GetHashCode();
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
		if (InitHp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InitHp);
		}
		if (HpMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HpMax);
		}
		if (RestoreInterval != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RestoreInterval);
		}
		AttachBufIdOnRestore_.WriteTo(p1, _repeated_AttachBufIdOnRestore_codec);
		AttachBufIdOnBroken_.WriteTo(p1, _repeated_AttachBufIdOnBroken_codec);
		if (DisperseBufCategorySetId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DisperseBufCategorySetId);
		}
		if (ShieldHpAddByHpMaxPercent != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ShieldHpAddByHpMaxPercent);
		}
		if (HpWhenBattleBegin != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(HpWhenBattleBegin);
		}
		if (ShieldType != ShieldType.ShieldType_HpShield)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)ShieldType);
		}
		if (FixedDamage != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(FixedDamage);
		}
		if (ImmuneAbsoluteDamage != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(ImmuneAbsoluteDamage);
		}
		if (ImmuneBufDamage != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(ImmuneBufDamage);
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
		if (InitHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitHp);
		}
		if (HpMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpMax);
		}
		if (RestoreInterval != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RestoreInterval);
		}
		num += AttachBufIdOnRestore_.CalculateSize(_repeated_AttachBufIdOnRestore_codec);
		num += AttachBufIdOnBroken_.CalculateSize(_repeated_AttachBufIdOnBroken_codec);
		if (DisperseBufCategorySetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisperseBufCategorySetId);
		}
		if (ShieldHpAddByHpMaxPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldHpAddByHpMaxPercent);
		}
		if (HpWhenBattleBegin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpWhenBattleBegin);
		}
		if (ShieldType != ShieldType.ShieldType_HpShield)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShieldType);
		}
		if (FixedDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FixedDamage);
		}
		if (ImmuneAbsoluteDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ImmuneAbsoluteDamage);
		}
		if (ImmuneBufDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ImmuneBufDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleActorShieldInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.InitHp != 0)
		{
			InitHp = p1.InitHp;
		}
		if (p1.HpMax != 0)
		{
			HpMax = p1.HpMax;
		}
		if (p1.RestoreInterval != 0)
		{
			RestoreInterval = p1.RestoreInterval;
		}
		if (AttachBufIdOnRestore_ == CommonFields.DefaultInts)
		{
			AttachBufIdOnRestore_ = CommonFields.TempInts;
			AttachBufIdOnRestore_.Add(p1.AttachBufIdOnRestore_);
			if (AttachBufIdOnRestore_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttachBufIdOnRestore_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttachBufIdOnRestore_.Add(p1.AttachBufIdOnRestore_);
		}
		if (AttachBufIdOnBroken_ == CommonFields.DefaultInts)
		{
			AttachBufIdOnBroken_ = CommonFields.TempInts;
			AttachBufIdOnBroken_.Add(p1.AttachBufIdOnBroken_);
			if (AttachBufIdOnBroken_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttachBufIdOnBroken_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttachBufIdOnBroken_.Add(p1.AttachBufIdOnBroken_);
		}
		if (p1.DisperseBufCategorySetId != 0)
		{
			DisperseBufCategorySetId = p1.DisperseBufCategorySetId;
		}
		if (p1.ShieldHpAddByHpMaxPercent != 0)
		{
			ShieldHpAddByHpMaxPercent = p1.ShieldHpAddByHpMaxPercent;
		}
		if (p1.HpWhenBattleBegin != 0)
		{
			HpWhenBattleBegin = p1.HpWhenBattleBegin;
		}
		if (p1.ShieldType != ShieldType.ShieldType_HpShield)
		{
			ShieldType = p1.ShieldType;
		}
		if (p1.FixedDamage != 0)
		{
			FixedDamage = p1.FixedDamage;
		}
		if (p1.ImmuneAbsoluteDamage != 0)
		{
			ImmuneAbsoluteDamage = p1.ImmuneAbsoluteDamage;
		}
		if (p1.ImmuneBufDamage != 0)
		{
			ImmuneBufDamage = p1.ImmuneBufDamage;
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
				InitHp = p1.ReadInt32();
				break;
			case 32u:
				HpMax = p1.ReadInt32();
				break;
			case 40u:
				RestoreInterval = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (AttachBufIdOnRestore_ == CommonFields.DefaultInts)
				{
					AttachBufIdOnRestore_ = CommonFields.TempInts;
					AttachBufIdOnRestore_.AddEntriesFrom(p1, _repeated_AttachBufIdOnRestore_codec);
					if (AttachBufIdOnRestore_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttachBufIdOnRestore_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttachBufIdOnRestore_.AddEntriesFrom(p1, _repeated_AttachBufIdOnRestore_codec);
				}
				break;
			case 56u:
			case 58u:
				if (AttachBufIdOnBroken_ == CommonFields.DefaultInts)
				{
					AttachBufIdOnBroken_ = CommonFields.TempInts;
					AttachBufIdOnBroken_.AddEntriesFrom(p1, _repeated_AttachBufIdOnBroken_codec);
					if (AttachBufIdOnBroken_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttachBufIdOnBroken_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttachBufIdOnBroken_.AddEntriesFrom(p1, _repeated_AttachBufIdOnBroken_codec);
				}
				break;
			case 64u:
				DisperseBufCategorySetId = p1.ReadInt32();
				break;
			case 72u:
				ShieldHpAddByHpMaxPercent = p1.ReadInt32();
				break;
			case 80u:
				HpWhenBattleBegin = p1.ReadInt32();
				break;
			case 88u:
				ShieldType_ = (ShieldType)p1.ReadEnum();
				break;
			case 96u:
				FixedDamage = p1.ReadInt32();
				break;
			case 104u:
				ImmuneAbsoluteDamage = p1.ReadInt32();
				break;
			case 112u:
				ImmuneBufDamage = p1.ReadInt32();
				break;
			}
		}
	}
}
