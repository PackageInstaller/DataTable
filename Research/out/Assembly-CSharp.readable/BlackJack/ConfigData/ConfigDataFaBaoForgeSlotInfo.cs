using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoForgeSlotInfo : IMessage<ConfigDataFaBaoForgeSlotInfo>, IMessage, IEquatable<ConfigDataFaBaoForgeSlotInfo>, IDeepCloneable<ConfigDataFaBaoForgeSlotInfo>
{
	public int SlotIndex;

	private static readonly MessageParser<ConfigDataFaBaoForgeSlotInfo> _parser = new MessageParser<ConfigDataFaBaoForgeSlotInfo>(() => new ConfigDataFaBaoForgeSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FaBaoIdFieldNumber = 3;

	private int FaBaoId_;

	public const int PropertiesListFieldNumber = 4;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(34u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int ActiveNeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_ActiveNeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ActiveNeedItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoForgeSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoForgeSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ActiveNeedItems => ActiveNeedItems_;

	[DebuggerNonUserCode]
	public ConfigDataFaBaoForgeSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoForgeSlotInfo(ConfigDataFaBaoForgeSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FaBaoId_ = p1.FaBaoId_;
		PropertiesList_ = p1.PropertiesList_.Clone();
		ActiveNeedItems_ = p1.ActiveNeedItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoForgeSlotInfo Clone()
	{
		return new ConfigDataFaBaoForgeSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoForgeSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoForgeSlotInfo p1)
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
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (!PropertiesList_.Equals(p1.PropertiesList_))
		{
			return false;
		}
		if (!ActiveNeedItems_.Equals(p1.ActiveNeedItems_))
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
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		num ^= ActiveNeedItems_.GetHashCode();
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
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FaBaoId);
		}
		PropertiesList_.WriteTo(p1, _repeated_PropertiesList_codec);
		ActiveNeedItems_.WriteTo(p1, _repeated_ActiveNeedItems_codec);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += ActiveNeedItems_.CalculateSize(_repeated_ActiveNeedItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoForgeSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FaBaoId != 0)
		{
			FaBaoId = p1.FaBaoId;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(p1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(p1.PropertiesList_);
		}
		if (ActiveNeedItems_ == CommonFields.DefaultItemInfos)
		{
			ActiveNeedItems_ = CommonFields.TempItemInfos;
			ActiveNeedItems_.Add(p1.ActiveNeedItems_);
			if (ActiveNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ActiveNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ActiveNeedItems_.Add(p1.ActiveNeedItems_);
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
				FaBaoId = p1.ReadInt32();
				break;
			case 34u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(p1, _repeated_PropertiesList_codec);
				}
				break;
			case 42u:
				if (ActiveNeedItems_ == CommonFields.DefaultItemInfos)
				{
					ActiveNeedItems_ = CommonFields.TempItemInfos;
					ActiveNeedItems_.AddEntriesFrom(p1, _repeated_ActiveNeedItems_codec);
					if (ActiveNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ActiveNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ActiveNeedItems_.AddEntriesFrom(p1, _repeated_ActiveNeedItems_codec);
				}
				break;
			}
		}
	}
}
