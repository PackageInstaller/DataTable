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
	public ConfigDataBattleActorShieldInfo(ConfigDataBattleActorShieldInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InitHp_ = _1.InitHp_;
		HpMax_ = _1.HpMax_;
		RestoreInterval_ = _1.RestoreInterval_;
		AttachBufIdOnRestore_ = _1.AttachBufIdOnRestore_.Clone();
		AttachBufIdOnBroken_ = _1.AttachBufIdOnBroken_.Clone();
		DisperseBufCategorySetId_ = _1.DisperseBufCategorySetId_;
		ShieldHpAddByHpMaxPercent_ = _1.ShieldHpAddByHpMaxPercent_;
		HpWhenBattleBegin_ = _1.HpWhenBattleBegin_;
		ShieldType_ = _1.ShieldType_;
		FixedDamage_ = _1.FixedDamage_;
		ImmuneAbsoluteDamage_ = _1.ImmuneAbsoluteDamage_;
		ImmuneBufDamage_ = _1.ImmuneBufDamage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorShieldInfo Clone()
	{
		return new ConfigDataBattleActorShieldInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleActorShieldInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleActorShieldInfo _1)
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
		if (InitHp != _1.InitHp)
		{
			return false;
		}
		if (HpMax != _1.HpMax)
		{
			return false;
		}
		if (RestoreInterval != _1.RestoreInterval)
		{
			return false;
		}
		if (!AttachBufIdOnRestore_.Equals(_1.AttachBufIdOnRestore_))
		{
			return false;
		}
		if (!AttachBufIdOnBroken_.Equals(_1.AttachBufIdOnBroken_))
		{
			return false;
		}
		if (DisperseBufCategorySetId != _1.DisperseBufCategorySetId)
		{
			return false;
		}
		if (ShieldHpAddByHpMaxPercent != _1.ShieldHpAddByHpMaxPercent)
		{
			return false;
		}
		if (HpWhenBattleBegin != _1.HpWhenBattleBegin)
		{
			return false;
		}
		if (ShieldType != _1.ShieldType)
		{
			return false;
		}
		if (FixedDamage != _1.FixedDamage)
		{
			return false;
		}
		if (ImmuneAbsoluteDamage != _1.ImmuneAbsoluteDamage)
		{
			return false;
		}
		if (ImmuneBufDamage != _1.ImmuneBufDamage)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (InitHp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InitHp);
		}
		if (HpMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HpMax);
		}
		if (RestoreInterval != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RestoreInterval);
		}
		AttachBufIdOnRestore_.WriteTo(_1, _repeated_AttachBufIdOnRestore_codec);
		AttachBufIdOnBroken_.WriteTo(_1, _repeated_AttachBufIdOnBroken_codec);
		if (DisperseBufCategorySetId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DisperseBufCategorySetId);
		}
		if (ShieldHpAddByHpMaxPercent != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ShieldHpAddByHpMaxPercent);
		}
		if (HpWhenBattleBegin != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(HpWhenBattleBegin);
		}
		if (ShieldType != ShieldType.ShieldType_HpShield)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)ShieldType);
		}
		if (FixedDamage != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(FixedDamage);
		}
		if (ImmuneAbsoluteDamage != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ImmuneAbsoluteDamage);
		}
		if (ImmuneBufDamage != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(ImmuneBufDamage);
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
	public void MergeFrom(ConfigDataBattleActorShieldInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.InitHp != 0)
		{
			InitHp = _1.InitHp;
		}
		if (_1.HpMax != 0)
		{
			HpMax = _1.HpMax;
		}
		if (_1.RestoreInterval != 0)
		{
			RestoreInterval = _1.RestoreInterval;
		}
		if (AttachBufIdOnRestore_ == CommonFields.DefaultInts)
		{
			AttachBufIdOnRestore_ = CommonFields.TempInts;
			AttachBufIdOnRestore_.Add(_1.AttachBufIdOnRestore_);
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
			AttachBufIdOnRestore_.Add(_1.AttachBufIdOnRestore_);
		}
		if (AttachBufIdOnBroken_ == CommonFields.DefaultInts)
		{
			AttachBufIdOnBroken_ = CommonFields.TempInts;
			AttachBufIdOnBroken_.Add(_1.AttachBufIdOnBroken_);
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
			AttachBufIdOnBroken_.Add(_1.AttachBufIdOnBroken_);
		}
		if (_1.DisperseBufCategorySetId != 0)
		{
			DisperseBufCategorySetId = _1.DisperseBufCategorySetId;
		}
		if (_1.ShieldHpAddByHpMaxPercent != 0)
		{
			ShieldHpAddByHpMaxPercent = _1.ShieldHpAddByHpMaxPercent;
		}
		if (_1.HpWhenBattleBegin != 0)
		{
			HpWhenBattleBegin = _1.HpWhenBattleBegin;
		}
		if (_1.ShieldType != ShieldType.ShieldType_HpShield)
		{
			ShieldType = _1.ShieldType;
		}
		if (_1.FixedDamage != 0)
		{
			FixedDamage = _1.FixedDamage;
		}
		if (_1.ImmuneAbsoluteDamage != 0)
		{
			ImmuneAbsoluteDamage = _1.ImmuneAbsoluteDamage;
		}
		if (_1.ImmuneBufDamage != 0)
		{
			ImmuneBufDamage = _1.ImmuneBufDamage;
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
				InitHp = _1.ReadInt32();
				break;
			case 32u:
				HpMax = _1.ReadInt32();
				break;
			case 40u:
				RestoreInterval = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (AttachBufIdOnRestore_ == CommonFields.DefaultInts)
				{
					AttachBufIdOnRestore_ = CommonFields.TempInts;
					AttachBufIdOnRestore_.AddEntriesFrom(_1, _repeated_AttachBufIdOnRestore_codec);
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
					AttachBufIdOnRestore_.AddEntriesFrom(_1, _repeated_AttachBufIdOnRestore_codec);
				}
				break;
			case 56u:
			case 58u:
				if (AttachBufIdOnBroken_ == CommonFields.DefaultInts)
				{
					AttachBufIdOnBroken_ = CommonFields.TempInts;
					AttachBufIdOnBroken_.AddEntriesFrom(_1, _repeated_AttachBufIdOnBroken_codec);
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
					AttachBufIdOnBroken_.AddEntriesFrom(_1, _repeated_AttachBufIdOnBroken_codec);
				}
				break;
			case 64u:
				DisperseBufCategorySetId = _1.ReadInt32();
				break;
			case 72u:
				ShieldHpAddByHpMaxPercent = _1.ReadInt32();
				break;
			case 80u:
				HpWhenBattleBegin = _1.ReadInt32();
				break;
			case 88u:
				ShieldType_ = (ShieldType)_1.ReadEnum();
				break;
			case 96u:
				FixedDamage = _1.ReadInt32();
				break;
			case 104u:
				ImmuneAbsoluteDamage = _1.ReadInt32();
				break;
			case 112u:
				ImmuneBufDamage = _1.ReadInt32();
				break;
			}
		}
	}
}
