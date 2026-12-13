using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateRandomStoreInitRuleInfo : IMessage<ConfigDataTearlessGateRandomStoreInitRuleInfo>, IMessage, IEquatable<ConfigDataTearlessGateRandomStoreInitRuleInfo>, IDeepCloneable<ConfigDataTearlessGateRandomStoreInitRuleInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateRandomStoreInitRuleInfo> _parser = new MessageParser<ConfigDataTearlessGateRandomStoreInitRuleInfo>(() => new ConfigDataTearlessGateRandomStoreInitRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Groups_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Groups_ = CommonFields.DefaultInts;

	public const int FacultyExtendGroupFieldNumber = 4;

	private int FacultyExtendGroup_;

	public const int CanRefreshShopFieldNumber = 5;

	private bool CanRefreshShop_;

	public const int RefreshPricesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RefreshPrices_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RefreshPrices_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateRandomStoreInitRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateRandomStoreInitRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Groups => Groups_;

	[DebuggerNonUserCode]
	public int FacultyExtendGroup
	{
		get
		{
			return FacultyExtendGroup_;
		}
		set
		{
			FacultyExtendGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanRefreshShop
	{
		get
		{
			return CanRefreshShop_;
		}
		set
		{
			CanRefreshShop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RefreshPrices => RefreshPrices_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TITLE => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreInitRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreInitRuleInfo(ConfigDataTearlessGateRandomStoreInitRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Groups_ = _1.Groups_.Clone();
		FacultyExtendGroup_ = _1.FacultyExtendGroup_;
		CanRefreshShop_ = _1.CanRefreshShop_;
		RefreshPrices_ = _1.RefreshPrices_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreInitRuleInfo Clone()
	{
		return new ConfigDataTearlessGateRandomStoreInitRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateRandomStoreInitRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateRandomStoreInitRuleInfo _1)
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
		if (!Groups_.Equals(_1.Groups_))
		{
			return false;
		}
		if (FacultyExtendGroup != _1.FacultyExtendGroup)
		{
			return false;
		}
		if (CanRefreshShop != _1.CanRefreshShop)
		{
			return false;
		}
		if (!RefreshPrices_.Equals(_1.RefreshPrices_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		num ^= Groups_.GetHashCode();
		if (FacultyExtendGroup != 0)
		{
			num ^= FacultyExtendGroup.GetHashCode();
		}
		if (CanRefreshShop)
		{
			num ^= CanRefreshShop.GetHashCode();
		}
		num ^= RefreshPrices_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		Groups_.WriteTo(_1, _repeated_Groups_codec);
		if (FacultyExtendGroup != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FacultyExtendGroup);
		}
		if (CanRefreshShop)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(CanRefreshShop);
		}
		RefreshPrices_.WriteTo(_1, _repeated_RefreshPrices_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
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
		num += Groups_.CalculateSize(_repeated_Groups_codec);
		if (FacultyExtendGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FacultyExtendGroup);
		}
		if (CanRefreshShop)
		{
			num += 2;
		}
		num += RefreshPrices_.CalculateSize(_repeated_RefreshPrices_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateRandomStoreInitRuleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Groups_ == CommonFields.DefaultInts)
		{
			Groups_ = CommonFields.TempInts;
			Groups_.Add(_1.Groups_);
			if (Groups_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Groups_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Groups_.Add(_1.Groups_);
		}
		if (_1.FacultyExtendGroup != 0)
		{
			FacultyExtendGroup = _1.FacultyExtendGroup;
		}
		if (_1.CanRefreshShop)
		{
			CanRefreshShop = _1.CanRefreshShop;
		}
		if (RefreshPrices_ == CommonFields.DefaultInts)
		{
			RefreshPrices_ = CommonFields.TempInts;
			RefreshPrices_.Add(_1.RefreshPrices_);
			if (RefreshPrices_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RefreshPrices_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RefreshPrices_.Add(_1.RefreshPrices_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				if (Groups_ == CommonFields.DefaultInts)
				{
					Groups_ = CommonFields.TempInts;
					Groups_.AddEntriesFrom(_1, _repeated_Groups_codec);
					if (Groups_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Groups_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Groups_.AddEntriesFrom(_1, _repeated_Groups_codec);
				}
				break;
			case 32u:
				FacultyExtendGroup = _1.ReadInt32();
				break;
			case 40u:
				CanRefreshShop = _1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (RefreshPrices_ == CommonFields.DefaultInts)
				{
					RefreshPrices_ = CommonFields.TempInts;
					RefreshPrices_.AddEntriesFrom(_1, _repeated_RefreshPrices_codec);
					if (RefreshPrices_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RefreshPrices_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RefreshPrices_.AddEntriesFrom(_1, _repeated_RefreshPrices_codec);
				}
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
