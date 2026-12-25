using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataZocInfo : IMessage<ConfigDataZocInfo>, IMessage, IEquatable<ConfigDataZocInfo>, IDeepCloneable<ConfigDataZocInfo>
{
	private static readonly MessageParser<ConfigDataZocInfo> _parser = new MessageParser<ConfigDataZocInfo>(() => new ConfigDataZocInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private ZocType Type_;

	public const int DescribeFieldNumber = 4;

	private string Describe_ = "";

	public const int ValidTargetFilterIdFieldNumber = 5;

	private int ValidTargetFilterId_;

	public const int CostAddForValidTargetFieldNumber = 6;

	private int CostAddForValidTarget_;

	public const int ParamsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataZocInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataZocInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ZocType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Describe
	{
		get
		{
			return Describe_;
		}
		set
		{
			Describe_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ValidTargetFilterId
	{
		get
		{
			return ValidTargetFilterId_;
		}
		set
		{
			ValidTargetFilterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostAddForValidTarget
	{
		get
		{
			return CostAddForValidTarget_;
		}
		set
		{
			CostAddForValidTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public ConfigDataZocInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataZocInfo(ConfigDataZocInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Describe_ = p1.Describe_;
		ValidTargetFilterId_ = p1.ValidTargetFilterId_;
		CostAddForValidTarget_ = p1.CostAddForValidTarget_;
		Params_ = p1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataZocInfo Clone()
	{
		return new ConfigDataZocInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataZocInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataZocInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (Describe != p1.Describe)
		{
			return false;
		}
		if (ValidTargetFilterId != p1.ValidTargetFilterId)
		{
			return false;
		}
		if (CostAddForValidTarget != p1.CostAddForValidTarget)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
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
		if (Type != ZocType.ZocType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (Describe.Length != 0)
		{
			num ^= Describe.GetHashCode();
		}
		if (ValidTargetFilterId != 0)
		{
			num ^= ValidTargetFilterId.GetHashCode();
		}
		if (CostAddForValidTarget != 0)
		{
			num ^= CostAddForValidTarget.GetHashCode();
		}
		num ^= Params_.GetHashCode();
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
		if (Type != ZocType.ZocType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (Describe.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Describe);
		}
		if (ValidTargetFilterId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ValidTargetFilterId);
		}
		if (CostAddForValidTarget != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CostAddForValidTarget);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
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
		if (Type != ZocType.ZocType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Describe.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Describe);
		}
		if (ValidTargetFilterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ValidTargetFilterId);
		}
		if (CostAddForValidTarget != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostAddForValidTarget);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataZocInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != ZocType.ZocType_None)
		{
			Type = p1.Type;
		}
		if (p1.Describe.Length != 0)
		{
			Describe = p1.Describe;
		}
		if (p1.ValidTargetFilterId != 0)
		{
			ValidTargetFilterId = p1.ValidTargetFilterId;
		}
		if (p1.CostAddForValidTarget != 0)
		{
			CostAddForValidTarget = p1.CostAddForValidTarget;
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(p1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Params_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Params_.Add(p1.Params_);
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
				Type_ = (ZocType)p1.ReadEnum();
				break;
			case 34u:
				Describe = string.Intern(p1.ReadString());
				break;
			case 40u:
				ValidTargetFilterId = p1.ReadInt32();
				break;
			case 48u:
				CostAddForValidTarget = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Params_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				}
				break;
			}
		}
	}
}
