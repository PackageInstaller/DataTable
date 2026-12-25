using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomDropRewardInfo : IMessage<ConfigDataRandomDropRewardInfo>, IMessage, IEquatable<ConfigDataRandomDropRewardInfo>, IDeepCloneable<ConfigDataRandomDropRewardInfo>
{
	private static readonly MessageParser<ConfigDataRandomDropRewardInfo> _parser = new MessageParser<ConfigDataRandomDropRewardInfo>(() => new ConfigDataRandomDropRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DropTypeFieldNumber = 3;

	private DropType DropType_;

	public const int ShowItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_ShowItems_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ShowItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomDropRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomDropRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DropType DropType
	{
		get
		{
			return DropType_;
		}
		set
		{
			DropType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ShowItems => ShowItems_;

	[DebuggerNonUserCode]
	public ConfigDataRandomDropRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomDropRewardInfo(ConfigDataRandomDropRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DropType_ = p1.DropType_;
		ShowItems_ = p1.ShowItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomDropRewardInfo Clone()
	{
		return new ConfigDataRandomDropRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomDropRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomDropRewardInfo p1)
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
		if (DropType != p1.DropType)
		{
			return false;
		}
		if (!ShowItems_.Equals(p1.ShowItems_))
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
		if (DropType != DropType.DropType_Unknow)
		{
			num ^= DropType.GetHashCode();
		}
		num ^= ShowItems_.GetHashCode();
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
		if (DropType != DropType.DropType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)DropType);
		}
		ShowItems_.WriteTo(p1, _repeated_ShowItems_codec);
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
		if (DropType != DropType.DropType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DropType);
		}
		num += ShowItems_.CalculateSize(_repeated_ShowItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomDropRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.DropType != DropType.DropType_Unknow)
		{
			DropType = p1.DropType;
		}
		if (ShowItems_ == CommonFields.DefaultItemInfos)
		{
			ShowItems_ = CommonFields.TempItemInfos;
			ShowItems_.Add(p1.ShowItems_);
			if (ShowItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ShowItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ShowItems_.Add(p1.ShowItems_);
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
				DropType_ = (DropType)p1.ReadEnum();
				break;
			case 34u:
				if (ShowItems_ == CommonFields.DefaultItemInfos)
				{
					ShowItems_ = CommonFields.TempItemInfos;
					ShowItems_.AddEntriesFrom(p1, _repeated_ShowItems_codec);
					if (ShowItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ShowItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ShowItems_.AddEntriesFrom(p1, _repeated_ShowItems_codec);
				}
				break;
			}
		}
	}
}
