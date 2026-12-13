using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerForceArcaneSkillInfo : IMessage<ConfigDataInnerForceArcaneSkillInfo>, IMessage, IEquatable<ConfigDataInnerForceArcaneSkillInfo>, IDeepCloneable<ConfigDataInnerForceArcaneSkillInfo>
{
	private static readonly MessageParser<ConfigDataInnerForceArcaneSkillInfo> _parser = new MessageParser<ConfigDataInnerForceArcaneSkillInfo>(() => new ConfigDataInnerForceArcaneSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SkillIdFieldNumber = 3;

	private int SkillId_;

	public const int CharacterIdFieldNumber = 4;

	private int CharacterId_;

	public const int IsActiveFieldNumber = 5;

	private bool IsActive_;

	public const int Skill1FieldNumber = 6;

	private int Skill1_;

	public const int IsActive1FieldNumber = 7;

	private bool IsActive1_;

	public const int NeedProperties1FieldNumber = 8;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_NeedProperties1_codec = FieldCodec.ForMessage(66u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> NeedProperties1_ = CommonFields.DefaultCommonPropertyInfos;

	public const int NeedInnerForcePoint1FieldNumber = 9;

	private int NeedInnerForcePoint1_;

	public const int SkillMaterials1FieldNumber = 10;

	private static readonly FieldCodec<ItemInfo> _repeated_SkillMaterials1_codec = FieldCodec.ForMessage(82u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> SkillMaterials1_ = CommonFields.DefaultItemInfos;

	public const int Skill2FieldNumber = 11;

	private int Skill2_;

	public const int IsActive2FieldNumber = 12;

	private bool IsActive2_;

	public const int NeedProperties2FieldNumber = 13;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_NeedProperties2_codec = FieldCodec.ForMessage(106u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> NeedProperties2_ = CommonFields.DefaultCommonPropertyInfos;

	public const int SkillMaterials2FieldNumber = 14;

	private static readonly FieldCodec<ItemInfo> _repeated_SkillMaterials2_codec = FieldCodec.ForMessage(114u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> SkillMaterials2_ = CommonFields.DefaultItemInfos;

	public int OriginalSkillId
	{
		get
		{
			if (SkillId != 0)
			{
				return SkillId;
			}
			return ID;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerForceArcaneSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerForceArcaneSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActive
	{
		get
		{
			return IsActive_;
		}
		set
		{
			IsActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Skill1
	{
		get
		{
			return Skill1_;
		}
		set
		{
			Skill1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActive1
	{
		get
		{
			return IsActive1_;
		}
		set
		{
			IsActive1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> NeedProperties1 => NeedProperties1_;

	[DebuggerNonUserCode]
	public int NeedInnerForcePoint1
	{
		get
		{
			return NeedInnerForcePoint1_;
		}
		set
		{
			NeedInnerForcePoint1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> SkillMaterials1 => SkillMaterials1_;

	[DebuggerNonUserCode]
	public int Skill2
	{
		get
		{
			return Skill2_;
		}
		set
		{
			Skill2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActive2
	{
		get
		{
			return IsActive2_;
		}
		set
		{
			IsActive2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> NeedProperties2 => NeedProperties2_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> SkillMaterials2 => SkillMaterials2_;

	[DebuggerNonUserCode]
	public ConfigDataInnerForceArcaneSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceArcaneSkillInfo(ConfigDataInnerForceArcaneSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SkillId_ = _1.SkillId_;
		CharacterId_ = _1.CharacterId_;
		IsActive_ = _1.IsActive_;
		Skill1_ = _1.Skill1_;
		IsActive1_ = _1.IsActive1_;
		NeedProperties1_ = _1.NeedProperties1_.Clone();
		NeedInnerForcePoint1_ = _1.NeedInnerForcePoint1_;
		SkillMaterials1_ = _1.SkillMaterials1_.Clone();
		Skill2_ = _1.Skill2_;
		IsActive2_ = _1.IsActive2_;
		NeedProperties2_ = _1.NeedProperties2_.Clone();
		SkillMaterials2_ = _1.SkillMaterials2_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceArcaneSkillInfo Clone()
	{
		return new ConfigDataInnerForceArcaneSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInnerForceArcaneSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerForceArcaneSkillInfo _1)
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
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (IsActive != _1.IsActive)
		{
			return false;
		}
		if (Skill1 != _1.Skill1)
		{
			return false;
		}
		if (IsActive1 != _1.IsActive1)
		{
			return false;
		}
		if (!NeedProperties1_.Equals(_1.NeedProperties1_))
		{
			return false;
		}
		if (NeedInnerForcePoint1 != _1.NeedInnerForcePoint1)
		{
			return false;
		}
		if (!SkillMaterials1_.Equals(_1.SkillMaterials1_))
		{
			return false;
		}
		if (Skill2 != _1.Skill2)
		{
			return false;
		}
		if (IsActive2 != _1.IsActive2)
		{
			return false;
		}
		if (!NeedProperties2_.Equals(_1.NeedProperties2_))
		{
			return false;
		}
		if (!SkillMaterials2_.Equals(_1.SkillMaterials2_))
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (Skill1 != 0)
		{
			num ^= Skill1.GetHashCode();
		}
		if (IsActive1)
		{
			num ^= IsActive1.GetHashCode();
		}
		num ^= NeedProperties1_.GetHashCode();
		if (NeedInnerForcePoint1 != 0)
		{
			num ^= NeedInnerForcePoint1.GetHashCode();
		}
		num ^= SkillMaterials1_.GetHashCode();
		if (Skill2 != 0)
		{
			num ^= Skill2.GetHashCode();
		}
		if (IsActive2)
		{
			num ^= IsActive2.GetHashCode();
		}
		num ^= NeedProperties2_.GetHashCode();
		num ^= SkillMaterials2_.GetHashCode();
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
		if (SkillId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillId);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharacterId);
		}
		if (IsActive)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsActive);
		}
		if (Skill1 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Skill1);
		}
		if (IsActive1)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsActive1);
		}
		NeedProperties1_.WriteTo(_1, _repeated_NeedProperties1_codec);
		if (NeedInnerForcePoint1 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(NeedInnerForcePoint1);
		}
		SkillMaterials1_.WriteTo(_1, _repeated_SkillMaterials1_codec);
		if (Skill2 != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Skill2);
		}
		if (IsActive2)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(IsActive2);
		}
		NeedProperties2_.WriteTo(_1, _repeated_NeedProperties2_codec);
		SkillMaterials2_.WriteTo(_1, _repeated_SkillMaterials2_codec);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (IsActive)
		{
			num += 2;
		}
		if (Skill1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Skill1);
		}
		if (IsActive1)
		{
			num += 2;
		}
		num += NeedProperties1_.CalculateSize(_repeated_NeedProperties1_codec);
		if (NeedInnerForcePoint1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedInnerForcePoint1);
		}
		num += SkillMaterials1_.CalculateSize(_repeated_SkillMaterials1_codec);
		if (Skill2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Skill2);
		}
		if (IsActive2)
		{
			num += 2;
		}
		num += NeedProperties2_.CalculateSize(_repeated_NeedProperties2_codec);
		num += SkillMaterials2_.CalculateSize(_repeated_SkillMaterials2_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerForceArcaneSkillInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SkillId != 0)
		{
			SkillId = _1.SkillId;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (_1.IsActive)
		{
			IsActive = _1.IsActive;
		}
		if (_1.Skill1 != 0)
		{
			Skill1 = _1.Skill1;
		}
		if (_1.IsActive1)
		{
			IsActive1 = _1.IsActive1;
		}
		if (NeedProperties1_ == CommonFields.DefaultCommonPropertyInfos)
		{
			NeedProperties1_ = CommonFields.TempCommonPropertyInfos;
			NeedProperties1_.Add(_1.NeedProperties1_);
			if (NeedProperties1_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				NeedProperties1_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			NeedProperties1_.Add(_1.NeedProperties1_);
		}
		if (_1.NeedInnerForcePoint1 != 0)
		{
			NeedInnerForcePoint1 = _1.NeedInnerForcePoint1;
		}
		if (SkillMaterials1_ == CommonFields.DefaultItemInfos)
		{
			SkillMaterials1_ = CommonFields.TempItemInfos;
			SkillMaterials1_.Add(_1.SkillMaterials1_);
			if (SkillMaterials1_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				SkillMaterials1_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			SkillMaterials1_.Add(_1.SkillMaterials1_);
		}
		if (_1.Skill2 != 0)
		{
			Skill2 = _1.Skill2;
		}
		if (_1.IsActive2)
		{
			IsActive2 = _1.IsActive2;
		}
		if (NeedProperties2_ == CommonFields.DefaultCommonPropertyInfos)
		{
			NeedProperties2_ = CommonFields.TempCommonPropertyInfos;
			NeedProperties2_.Add(_1.NeedProperties2_);
			if (NeedProperties2_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				NeedProperties2_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			NeedProperties2_.Add(_1.NeedProperties2_);
		}
		if (SkillMaterials2_ == CommonFields.DefaultItemInfos)
		{
			SkillMaterials2_ = CommonFields.TempItemInfos;
			SkillMaterials2_.Add(_1.SkillMaterials2_);
			if (SkillMaterials2_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				SkillMaterials2_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			SkillMaterials2_.Add(_1.SkillMaterials2_);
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
				SkillId = _1.ReadInt32();
				break;
			case 32u:
				CharacterId = _1.ReadInt32();
				break;
			case 40u:
				IsActive = _1.ReadBool();
				break;
			case 48u:
				Skill1 = _1.ReadInt32();
				break;
			case 56u:
				IsActive1 = _1.ReadBool();
				break;
			case 66u:
				if (NeedProperties1_ == CommonFields.DefaultCommonPropertyInfos)
				{
					NeedProperties1_ = CommonFields.TempCommonPropertyInfos;
					NeedProperties1_.AddEntriesFrom(_1, _repeated_NeedProperties1_codec);
					if (NeedProperties1_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						NeedProperties1_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					NeedProperties1_.AddEntriesFrom(_1, _repeated_NeedProperties1_codec);
				}
				break;
			case 72u:
				NeedInnerForcePoint1 = _1.ReadInt32();
				break;
			case 82u:
				if (SkillMaterials1_ == CommonFields.DefaultItemInfos)
				{
					SkillMaterials1_ = CommonFields.TempItemInfos;
					SkillMaterials1_.AddEntriesFrom(_1, _repeated_SkillMaterials1_codec);
					if (SkillMaterials1_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						SkillMaterials1_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					SkillMaterials1_.AddEntriesFrom(_1, _repeated_SkillMaterials1_codec);
				}
				break;
			case 88u:
				Skill2 = _1.ReadInt32();
				break;
			case 96u:
				IsActive2 = _1.ReadBool();
				break;
			case 106u:
				if (NeedProperties2_ == CommonFields.DefaultCommonPropertyInfos)
				{
					NeedProperties2_ = CommonFields.TempCommonPropertyInfos;
					NeedProperties2_.AddEntriesFrom(_1, _repeated_NeedProperties2_codec);
					if (NeedProperties2_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						NeedProperties2_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					NeedProperties2_.AddEntriesFrom(_1, _repeated_NeedProperties2_codec);
				}
				break;
			case 114u:
				if (SkillMaterials2_ == CommonFields.DefaultItemInfos)
				{
					SkillMaterials2_ = CommonFields.TempItemInfos;
					SkillMaterials2_.AddEntriesFrom(_1, _repeated_SkillMaterials2_codec);
					if (SkillMaterials2_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						SkillMaterials2_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					SkillMaterials2_.AddEntriesFrom(_1, _repeated_SkillMaterials2_codec);
				}
				break;
			}
		}
	}
}
