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
	public ConfigDataTripodSelectPoolInfo(ConfigDataTripodSelectPoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		CostItemId_ = _1.CostItemId_;
		CostItemPrice_ = _1.CostItemPrice_;
		Groups_ = _1.Groups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodSelectPoolInfo Clone()
	{
		return new ConfigDataTripodSelectPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTripodSelectPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTripodSelectPoolInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (CostItemId != _1.CostItemId)
		{
			return false;
		}
		if (CostItemPrice != _1.CostItemPrice)
		{
			return false;
		}
		if (!Groups_.Equals(_1.Groups_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (CostItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CostItemId);
		}
		if (CostItemPrice != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CostItemPrice);
		}
		Groups_.WriteTo(_1, _repeated_Groups_codec);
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
	public void MergeFrom(ConfigDataTripodSelectPoolInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.CostItemId != 0)
		{
			CostItemId = _1.CostItemId;
		}
		if (_1.CostItemPrice != 0)
		{
			CostItemPrice = _1.CostItemPrice;
		}
		if (Groups_ == CommonFields.DefaultTripodGroupLevelInfos)
		{
			Groups_ = CommonFields.TempTripodGroupLevelInfos;
			Groups_.Add(_1.Groups_);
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
			Groups_.Add(_1.Groups_);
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
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				CostItemId = _1.ReadInt32();
				break;
			case 40u:
				CostItemPrice = _1.ReadInt32();
				break;
			case 50u:
				if (Groups_ == CommonFields.DefaultTripodGroupLevelInfos)
				{
					Groups_ = CommonFields.TempTripodGroupLevelInfos;
					Groups_.AddEntriesFrom(_1, _repeated_Groups_codec);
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
					Groups_.AddEntriesFrom(_1, _repeated_Groups_codec);
				}
				break;
			}
		}
	}
}
