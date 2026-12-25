using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTripodSelectPoolInfo : IMessage<ConfigDataTripodSelectPoolInfo>, IMessage, IEquatable<ConfigDataTripodSelectPoolInfo>, IDeepCloneable<ConfigDataTripodSelectPoolInfo>
{
	private static readonly MessageParser<ConfigDataTripodSelectPoolInfo> _parser = new MessageParser<ConfigDataTripodSelectPoolInfo>(() => new ConfigDataTripodSelectPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int CostItemIdFieldNumber = 4;

	private int CostItemId_;

	public const int CostItemPriceFieldNumber = 5;

	private int CostItemPrice_;

	public const int GroupsFieldNumber = 6;

	private static readonly FieldCodec<TripodGroupLevelInfo> _repeated_Groups_codec = FieldCodec.ForMessage(50u, TripodGroupLevelInfo.Parser);

	private RepeatedField<TripodGroupLevelInfo> Groups_ = CommonFields.DefaultTripodGroupLevelInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTripodSelectPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTripodSelectPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CostItemId
	{
		get
		{
			return CostItemId_;
		}
		set
		{
			CostItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostItemPrice
	{
		get
		{
			return CostItemPrice_;
		}
		set
		{
			CostItemPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TripodGroupLevelInfo> Groups => Groups_;

	[DebuggerNonUserCode]
	public ConfigDataTripodSelectPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodSelectPoolInfo(ConfigDataTripodSelectPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		CostItemId_ = p1.CostItemId_;
		CostItemPrice_ = p1.CostItemPrice_;
		Groups_ = p1.Groups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodSelectPoolInfo Clone()
	{
		return new ConfigDataTripodSelectPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTripodSelectPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTripodSelectPoolInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (CostItemId != p1.CostItemId)
		{
			return false;
		}
		if (CostItemPrice != p1.CostItemPrice)
		{
			return false;
		}
		if (!Groups_.Equals(p1.Groups_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (CostItemId != 0)
		{
			num ^= CostItemId.GetHashCode();
		}
		if (CostItemPrice != 0)
		{
			num ^= CostItemPrice.GetHashCode();
		}
		num ^= Groups_.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (CostItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CostItemId);
		}
		if (CostItemPrice != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CostItemPrice);
		}
		Groups_.WriteTo(p1, _repeated_Groups_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (CostItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostItemId);
		}
		if (CostItemPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostItemPrice);
		}
		num += Groups_.CalculateSize(_repeated_Groups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTripodSelectPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (p1.CostItemId != 0)
		{
			CostItemId = p1.CostItemId;
		}
		if (p1.CostItemPrice != 0)
		{
			CostItemPrice = p1.CostItemPrice;
		}
		if (Groups_ == CommonFields.DefaultTripodGroupLevelInfos)
		{
			Groups_ = CommonFields.TempTripodGroupLevelInfos;
			Groups_.Add(p1.Groups_);
			if (Groups_.Count != 0)
			{
				CommonFields.TempTripodGroupLevelInfos = new RepeatedField<TripodGroupLevelInfo>();
			}
			else
			{
				Groups_ = CommonFields.DefaultTripodGroupLevelInfos;
			}
		}
		else
		{
			Groups_.Add(p1.Groups_);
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				CostItemId = p1.ReadInt32();
				break;
			case 40u:
				CostItemPrice = p1.ReadInt32();
				break;
			case 50u:
				if (Groups_ == CommonFields.DefaultTripodGroupLevelInfos)
				{
					Groups_ = CommonFields.TempTripodGroupLevelInfos;
					Groups_.AddEntriesFrom(p1, _repeated_Groups_codec);
					if (Groups_.Count != 0)
					{
						CommonFields.TempTripodGroupLevelInfos = new RepeatedField<TripodGroupLevelInfo>();
					}
					else
					{
						Groups_ = CommonFields.DefaultTripodGroupLevelInfos;
					}
				}
				else
				{
					Groups_.AddEntriesFrom(p1, _repeated_Groups_codec);
				}
				break;
			}
		}
	}
}
