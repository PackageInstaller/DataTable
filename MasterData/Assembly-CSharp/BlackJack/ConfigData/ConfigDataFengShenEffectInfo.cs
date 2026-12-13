using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenEffectInfo : IMessage<ConfigDataFengShenEffectInfo>, IMessage, IEquatable<ConfigDataFengShenEffectInfo>, IDeepCloneable<ConfigDataFengShenEffectInfo>
{
	private static readonly MessageParser<ConfigDataFengShenEffectInfo> _parser = new MessageParser<ConfigDataFengShenEffectInfo>(() => new ConfigDataFengShenEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FuncTypeFieldNumber = 3;

	private FengShenEffectType FuncType_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int P3FieldNumber = 6;

	private int P3_;

	public const int P4FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_P4_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> P4_ = CommonFields.DefaultInts;

	public const int P5FieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_P5_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> P5_ = CommonFields.DefaultInts;

	public const int PropertyValueListFieldNumber = 9;

	private static readonly FieldCodec<FengShenTrainingPropertyInfo> _repeated_PropertyValueList_codec = FieldCodec.ForMessage(74u, FengShenTrainingPropertyInfo.Parser);

	private RepeatedField<FengShenTrainingPropertyInfo> PropertyValueList_ = CommonFields.DefaultFengShenTrainingPropertyInfos;

	public const int EffectNameStrKeyFieldNumber = 10;

	private string EffectNameStrKey_ = "";

	public const int EffectDescStrKeyFieldNumber = 11;

	private string EffectDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FengShenEffectType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> P4 => P4_;

	[DebuggerNonUserCode]
	public RepeatedField<int> P5 => P5_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenTrainingPropertyInfo> PropertyValueList => PropertyValueList_;

	[DebuggerNonUserCode]
	public string EffectNameStrKey
	{
		get
		{
			return EffectNameStrKey_;
		}
		set
		{
			EffectNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectName => ConfigDataUtils._0024kGb(EffectNameStrKey);

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024kGb(EffectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEffectInfo(ConfigDataFengShenEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FuncType_ = _1.FuncType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		P4_ = _1.P4_.Clone();
		P5_ = _1.P5_.Clone();
		PropertyValueList_ = _1.PropertyValueList_.Clone();
		EffectNameStrKey_ = _1.EffectNameStrKey_;
		EffectDescStrKey_ = _1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEffectInfo Clone()
	{
		return new ConfigDataFengShenEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenEffectInfo _1)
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
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		if (!P4_.Equals(_1.P4_))
		{
			return false;
		}
		if (!P5_.Equals(_1.P5_))
		{
			return false;
		}
		if (!PropertyValueList_.Equals(_1.PropertyValueList_))
		{
			return false;
		}
		if (EffectNameStrKey != _1.EffectNameStrKey)
		{
			return false;
		}
		if (EffectDescStrKey != _1.EffectDescStrKey)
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
		if (FuncType != FengShenEffectType.FengShenEffectType_None)
		{
			num ^= FuncType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
		}
		num ^= P4_.GetHashCode();
		num ^= P5_.GetHashCode();
		num ^= PropertyValueList_.GetHashCode();
		if (EffectNameStrKey.Length != 0)
		{
			num ^= EffectNameStrKey.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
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
		if (FuncType != FengShenEffectType.FengShenEffectType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)FuncType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P3);
		}
		P4_.WriteTo(_1, _repeated_P4_codec);
		P5_.WriteTo(_1, _repeated_P5_codec);
		PropertyValueList_.WriteTo(_1, _repeated_PropertyValueList_codec);
		if (EffectNameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(EffectNameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(EffectDescStrKey);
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
		if (FuncType != FengShenEffectType.FengShenEffectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		num += P4_.CalculateSize(_repeated_P4_codec);
		num += P5_.CalculateSize(_repeated_P5_codec);
		num += PropertyValueList_.CalculateSize(_repeated_PropertyValueList_codec);
		if (EffectNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectNameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FuncType != FengShenEffectType.FengShenEffectType_None)
		{
			FuncType = _1.FuncType;
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (_1.P3 != 0)
		{
			P3 = _1.P3;
		}
		if (P4_ == CommonFields.DefaultInts)
		{
			P4_ = CommonFields.TempInts;
			P4_.Add(_1.P4_);
			if (P4_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P4_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P4_.Add(_1.P4_);
		}
		if (P5_ == CommonFields.DefaultInts)
		{
			P5_ = CommonFields.TempInts;
			P5_.Add(_1.P5_);
			if (P5_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P5_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P5_.Add(_1.P5_);
		}
		if (PropertyValueList_ == CommonFields.DefaultFengShenTrainingPropertyInfos)
		{
			PropertyValueList_ = CommonFields.TempFengShenTrainingPropertyInfos;
			PropertyValueList_.Add(_1.PropertyValueList_);
			if (PropertyValueList_.Count != 0)
			{
				CommonFields.TempFengShenTrainingPropertyInfos = new RepeatedField<FengShenTrainingPropertyInfo>();
			}
			else
			{
				PropertyValueList_ = CommonFields.DefaultFengShenTrainingPropertyInfos;
			}
		}
		else
		{
			PropertyValueList_.Add(_1.PropertyValueList_);
		}
		if (_1.EffectNameStrKey.Length != 0)
		{
			EffectNameStrKey = _1.EffectNameStrKey;
		}
		if (_1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = _1.EffectDescStrKey;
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
				FuncType_ = (FengShenEffectType)_1.ReadEnum();
				break;
			case 32u:
				P1 = _1.ReadInt32();
				break;
			case 40u:
				P2 = _1.ReadInt32();
				break;
			case 48u:
				P3 = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (P4_ == CommonFields.DefaultInts)
				{
					P4_ = CommonFields.TempInts;
					P4_.AddEntriesFrom(_1, _repeated_P4_codec);
					if (P4_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P4_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P4_.AddEntriesFrom(_1, _repeated_P4_codec);
				}
				break;
			case 64u:
			case 66u:
				if (P5_ == CommonFields.DefaultInts)
				{
					P5_ = CommonFields.TempInts;
					P5_.AddEntriesFrom(_1, _repeated_P5_codec);
					if (P5_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P5_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P5_.AddEntriesFrom(_1, _repeated_P5_codec);
				}
				break;
			case 74u:
				if (PropertyValueList_ == CommonFields.DefaultFengShenTrainingPropertyInfos)
				{
					PropertyValueList_ = CommonFields.TempFengShenTrainingPropertyInfos;
					PropertyValueList_.AddEntriesFrom(_1, _repeated_PropertyValueList_codec);
					if (PropertyValueList_.Count != 0)
					{
						CommonFields.TempFengShenTrainingPropertyInfos = new RepeatedField<FengShenTrainingPropertyInfo>();
					}
					else
					{
						PropertyValueList_ = CommonFields.DefaultFengShenTrainingPropertyInfos;
					}
				}
				else
				{
					PropertyValueList_.AddEntriesFrom(_1, _repeated_PropertyValueList_codec);
				}
				break;
			case 82u:
				EffectNameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				EffectDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
