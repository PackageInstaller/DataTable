using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShenlinjindanInfo : IMessage<ConfigDataShenlinjindanInfo>, IMessage, IEquatable<ConfigDataShenlinjindanInfo>, IDeepCloneable<ConfigDataShenlinjindanInfo>
{
	private static readonly MessageParser<ConfigDataShenlinjindanInfo> _parser = new MessageParser<ConfigDataShenlinjindanInfo>(() => new ConfigDataShenlinjindanInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UseConditionsFieldNumber = 3;

	private static readonly FieldCodec<ShenlinjindanUseCondInfo> _repeated_UseConditions_codec = FieldCodec.ForMessage(26u, ShenlinjindanUseCondInfo.Parser);

	private RepeatedField<ShenlinjindanUseCondInfo> UseConditions_ = CommonFields.DefaultShenlinjindanUseCondInfos;

	public const int TemplateIdFieldNumber = 4;

	private int TemplateId_;

	public const int StoreItemIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_StoreItemId_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> StoreItemId_ = CommonFields.DefaultInts;

	public ConfigDataShenlinjindanTemplateInfo TemplateInfo { get; set; }

	public int NeedPlayerLevel => TemplateInfo.NeedPlayerLevel;

	public int CharLevel => TemplateInfo.CharLevel;

	public int InnerPowerMainLevel => TemplateInfo.InnerPowerMainLevel;

	public int WeaponEnhanceLevel => TemplateInfo.WeaponEnhanceLevel;

	public int EquipEnhanceLevel => TemplateInfo.EquipEnhanceLevel;

	public List<int> StargazingStarLevel => TemplateInfo.StargazingStarLevel;

	public List<int> StargazingBigStarLevel => TemplateInfo.StargazingBigStarLevel;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShenlinjindanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShenlinjindanInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ShenlinjindanUseCondInfo> UseConditions => UseConditions_;

	[DebuggerNonUserCode]
	public int TemplateId
	{
		get
		{
			return TemplateId_;
		}
		set
		{
			TemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> StoreItemId => StoreItemId_;

	public bool IsCommon()
	{
		return UseConditions.Count == 0;
	}

	public bool IsSpecificForCharacter(int _1)
	{
		if (UseConditions.Count == 0)
		{
			return false;
		}
		foreach (ShenlinjindanUseCondInfo useCondition in UseConditions)
		{
			if (useCondition.CondType == ShenlinjindanUseCondType.ShenlinjindanUseCondType_Character && useCondition.P1 == _1)
			{
				return true;
			}
		}
		return false;
	}

	public int GetSpecificCharacter()
	{
		if (UseConditions.Count == 0)
		{
			return 0;
		}
		foreach (ShenlinjindanUseCondInfo useCondition in UseConditions)
		{
			if (useCondition.CondType == ShenlinjindanUseCondType.ShenlinjindanUseCondType_Character)
			{
				return useCondition.P1;
			}
		}
		return 0;
	}

	public bool IsSpecificForActorSign(ActorSign _1)
	{
		if (UseConditions.Count == 0)
		{
			return false;
		}
		foreach (ShenlinjindanUseCondInfo useCondition in UseConditions)
		{
			if (useCondition.CondType == ShenlinjindanUseCondType.ShenlinjindanUseCondType_ActorSign && useCondition.P1 == (int)_1)
			{
				return true;
			}
		}
		return false;
	}

	public int GetSpecificActorSign()
	{
		if (UseConditions.Count == 0)
		{
			return 0;
		}
		foreach (ShenlinjindanUseCondInfo useCondition in UseConditions)
		{
			if (useCondition.CondType == ShenlinjindanUseCondType.ShenlinjindanUseCondType_ActorSign)
			{
				return useCondition.P1;
			}
		}
		return 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanInfo(ConfigDataShenlinjindanInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UseConditions_ = _1.UseConditions_.Clone();
		TemplateId_ = _1.TemplateId_;
		StoreItemId_ = _1.StoreItemId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanInfo Clone()
	{
		return new ConfigDataShenlinjindanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShenlinjindanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShenlinjindanInfo _1)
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
		if (!UseConditions_.Equals(_1.UseConditions_))
		{
			return false;
		}
		if (TemplateId != _1.TemplateId)
		{
			return false;
		}
		if (!StoreItemId_.Equals(_1.StoreItemId_))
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
		num ^= UseConditions_.GetHashCode();
		if (TemplateId != 0)
		{
			num ^= TemplateId.GetHashCode();
		}
		num ^= StoreItemId_.GetHashCode();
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
		UseConditions_.WriteTo(_1, _repeated_UseConditions_codec);
		if (TemplateId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TemplateId);
		}
		StoreItemId_.WriteTo(_1, _repeated_StoreItemId_codec);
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
		num += UseConditions_.CalculateSize(_repeated_UseConditions_codec);
		if (TemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TemplateId);
		}
		num += StoreItemId_.CalculateSize(_repeated_StoreItemId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShenlinjindanInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UseConditions_ == CommonFields.DefaultShenlinjindanUseCondInfos)
		{
			UseConditions_ = CommonFields.TempShenlinjindanUseCondInfos;
			UseConditions_.Add(_1.UseConditions_);
			if (UseConditions_.Count != 0)
			{
				CommonFields.TempShenlinjindanUseCondInfos = new RepeatedField<ShenlinjindanUseCondInfo>();
			}
			else
			{
				UseConditions_ = CommonFields.DefaultShenlinjindanUseCondInfos;
			}
		}
		else
		{
			UseConditions_.Add(_1.UseConditions_);
		}
		if (_1.TemplateId != 0)
		{
			TemplateId = _1.TemplateId;
		}
		if (StoreItemId_ == CommonFields.DefaultInts)
		{
			StoreItemId_ = CommonFields.TempInts;
			StoreItemId_.Add(_1.StoreItemId_);
			if (StoreItemId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StoreItemId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StoreItemId_.Add(_1.StoreItemId_);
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
			case 26u:
				if (UseConditions_ == CommonFields.DefaultShenlinjindanUseCondInfos)
				{
					UseConditions_ = CommonFields.TempShenlinjindanUseCondInfos;
					UseConditions_.AddEntriesFrom(_1, _repeated_UseConditions_codec);
					if (UseConditions_.Count != 0)
					{
						CommonFields.TempShenlinjindanUseCondInfos = new RepeatedField<ShenlinjindanUseCondInfo>();
					}
					else
					{
						UseConditions_ = CommonFields.DefaultShenlinjindanUseCondInfos;
					}
				}
				else
				{
					UseConditions_.AddEntriesFrom(_1, _repeated_UseConditions_codec);
				}
				break;
			case 32u:
				TemplateId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (StoreItemId_ == CommonFields.DefaultInts)
				{
					StoreItemId_ = CommonFields.TempInts;
					StoreItemId_.AddEntriesFrom(_1, _repeated_StoreItemId_codec);
					if (StoreItemId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StoreItemId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StoreItemId_.AddEntriesFrom(_1, _repeated_StoreItemId_codec);
				}
				break;
			}
		}
	}
}
