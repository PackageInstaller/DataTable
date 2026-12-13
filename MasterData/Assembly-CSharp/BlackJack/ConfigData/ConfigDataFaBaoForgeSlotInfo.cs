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
	public ConfigDataFaBaoForgeSlotInfo(ConfigDataFaBaoForgeSlotInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FaBaoId_ = _1.FaBaoId_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		ActiveNeedItems_ = _1.ActiveNeedItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoForgeSlotInfo Clone()
	{
		return new ConfigDataFaBaoForgeSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoForgeSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoForgeSlotInfo _1)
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
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (!ActiveNeedItems_.Equals(_1.ActiveNeedItems_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FaBaoId);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		ActiveNeedItems_.WriteTo(_1, _repeated_ActiveNeedItems_codec);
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
	public void MergeFrom(ConfigDataFaBaoForgeSlotInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FaBaoId != 0)
		{
			FaBaoId = _1.FaBaoId;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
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
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (ActiveNeedItems_ == CommonFields.DefaultItemInfos)
		{
			ActiveNeedItems_ = CommonFields.TempItemInfos;
			ActiveNeedItems_.Add(_1.ActiveNeedItems_);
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
			ActiveNeedItems_.Add(_1.ActiveNeedItems_);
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
				FaBaoId = _1.ReadInt32();
				break;
			case 34u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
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
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 42u:
				if (ActiveNeedItems_ == CommonFields.DefaultItemInfos)
				{
					ActiveNeedItems_ = CommonFields.TempItemInfos;
					ActiveNeedItems_.AddEntriesFrom(_1, _repeated_ActiveNeedItems_codec);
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
					ActiveNeedItems_.AddEntriesFrom(_1, _repeated_ActiveNeedItems_codec);
				}
				break;
			}
		}
	}
}
