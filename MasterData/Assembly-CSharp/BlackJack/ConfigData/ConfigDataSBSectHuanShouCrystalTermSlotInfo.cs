using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalTermSlotInfo : IMessage<ConfigDataSBSectHuanShouCrystalTermSlotInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalTermSlotInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalTermSlotInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalTermSlotInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalTermSlotInfo>(() => new ConfigDataSBSectHuanShouCrystalTermSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TermGroupListFieldNumber = 3;

	private static readonly FieldCodec<SBSectHuanShouCrystalTermGroupType> _repeated_TermGroupList_codec = FieldCodec.ForEnum(26u, (SBSectHuanShouCrystalTermGroupType result) => (int)result, (int result) => (SBSectHuanShouCrystalTermGroupType)result);

	private RepeatedField<SBSectHuanShouCrystalTermGroupType> TermGroupList_ = CommonFields.DefaultSBSectHuanShouCrystalTermGroupTypes;

	public const int ReforgeCostFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_ReforgeCost_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ReforgeCost_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalTermSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalTermSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SBSectHuanShouCrystalTermGroupType> TermGroupList => TermGroupList_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ReforgeCost => ReforgeCost_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermSlotInfo(ConfigDataSBSectHuanShouCrystalTermSlotInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TermGroupList_ = _1.TermGroupList_.Clone();
		ReforgeCost_ = _1.ReforgeCost_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermSlotInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalTermSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalTermSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalTermSlotInfo _1)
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
		if (!TermGroupList_.Equals(_1.TermGroupList_))
		{
			return false;
		}
		if (!ReforgeCost_.Equals(_1.ReforgeCost_))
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
		num ^= TermGroupList_.GetHashCode();
		num ^= ReforgeCost_.GetHashCode();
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
		TermGroupList_.WriteTo(_1, _repeated_TermGroupList_codec);
		ReforgeCost_.WriteTo(_1, _repeated_ReforgeCost_codec);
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
		num += TermGroupList_.CalculateSize(_repeated_TermGroupList_codec);
		num += ReforgeCost_.CalculateSize(_repeated_ReforgeCost_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalTermSlotInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (TermGroupList_ == CommonFields.DefaultSBSectHuanShouCrystalTermGroupTypes)
		{
			TermGroupList_ = CommonFields.TempSBSectHuanShouCrystalTermGroupTypes;
			TermGroupList_.Add(_1.TermGroupList_);
			if (TermGroupList_.Count != 0)
			{
				CommonFields.TempSBSectHuanShouCrystalTermGroupTypes = new RepeatedField<SBSectHuanShouCrystalTermGroupType>();
			}
			else
			{
				TermGroupList_ = CommonFields.DefaultSBSectHuanShouCrystalTermGroupTypes;
			}
		}
		else
		{
			TermGroupList_.Add(_1.TermGroupList_);
		}
		if (ReforgeCost_ == CommonFields.DefaultItemInfos)
		{
			ReforgeCost_ = CommonFields.TempItemInfos;
			ReforgeCost_.Add(_1.ReforgeCost_);
			if (ReforgeCost_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ReforgeCost_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ReforgeCost_.Add(_1.ReforgeCost_);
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
				if (TermGroupList_ == CommonFields.DefaultSBSectHuanShouCrystalTermGroupTypes)
				{
					TermGroupList_ = CommonFields.TempSBSectHuanShouCrystalTermGroupTypes;
					TermGroupList_.AddEntriesFrom(_1, _repeated_TermGroupList_codec);
					if (TermGroupList_.Count != 0)
					{
						CommonFields.TempSBSectHuanShouCrystalTermGroupTypes = new RepeatedField<SBSectHuanShouCrystalTermGroupType>();
					}
					else
					{
						TermGroupList_ = CommonFields.DefaultSBSectHuanShouCrystalTermGroupTypes;
					}
				}
				else
				{
					TermGroupList_.AddEntriesFrom(_1, _repeated_TermGroupList_codec);
				}
				break;
			case 34u:
				if (ReforgeCost_ == CommonFields.DefaultItemInfos)
				{
					ReforgeCost_ = CommonFields.TempItemInfos;
					ReforgeCost_.AddEntriesFrom(_1, _repeated_ReforgeCost_codec);
					if (ReforgeCost_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ReforgeCost_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ReforgeCost_.AddEntriesFrom(_1, _repeated_ReforgeCost_codec);
				}
				break;
			}
		}
	}
}
