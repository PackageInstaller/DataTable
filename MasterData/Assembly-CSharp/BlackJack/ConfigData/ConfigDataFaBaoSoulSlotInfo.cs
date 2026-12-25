using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoSoulSlotInfo : IMessage<ConfigDataFaBaoSoulSlotInfo>, IMessage, IEquatable<ConfigDataFaBaoSoulSlotInfo>, IDeepCloneable<ConfigDataFaBaoSoulSlotInfo>
{
	public int SlotIndex;

	public ConfigDataFaBaoSoulSlotExtInfo LinboExtInfo;

	public List<ConfigDataFaBaoSoulSlotExtInfo> PointExtInfos = new List<ConfigDataFaBaoSoulSlotExtInfo>();

	private static readonly MessageParser<ConfigDataFaBaoSoulSlotInfo> _parser = new MessageParser<ConfigDataFaBaoSoulSlotInfo>(() => new ConfigDataFaBaoSoulSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SlotTypeFieldNumber = 3;

	private FaBaoSoulType SlotType_;

	public const int ExtSlotInfosFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ExtSlotInfos_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ExtSlotInfos_ = CommonFields.DefaultInts;

	public const int SlotIconFieldNumber = 5;

	private string SlotIcon_ = "";

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoSoulSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoSoulSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FaBaoSoulType SlotType
	{
		get
		{
			return SlotType_;
		}
		set
		{
			SlotType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ExtSlotInfos => ExtSlotInfos_;

	[DebuggerNonUserCode]
	public string SlotIcon
	{
		get
		{
			return SlotIcon_;
		}
		set
		{
			SlotIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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

	public string SlotName => ConfigDataUtils._0024Shb(NameStrKey);

	public int GetPointLevelNum()
	{
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return 0;
		}
		return PointExtInfos.Count;
	}

	public ConfigDataFaBaoSoulSlotExtInfo GetPointLevelInfo(int p1)
	{
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return null;
		}
		p1--;
		if (p1 < 0 || p1 >= PointExtInfos.Count)
		{
			return null;
		}
		return PointExtInfos.get_Item(p1);
	}

	public ConfigDataFaBaoSoulSlotExtInfo GetLinbaoSlotExtInfo()
	{
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return null;
		}
		return LinboExtInfo;
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotInfo(ConfigDataFaBaoSoulSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SlotType_ = p1.SlotType_;
		ExtSlotInfos_ = p1.ExtSlotInfos_.Clone();
		SlotIcon_ = p1.SlotIcon_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotInfo Clone()
	{
		return new ConfigDataFaBaoSoulSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoSoulSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoSoulSlotInfo p1)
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
		if (SlotType != p1.SlotType)
		{
			return false;
		}
		if (!ExtSlotInfos_.Equals(p1.ExtSlotInfos_))
		{
			return false;
		}
		if (SlotIcon != p1.SlotIcon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			num ^= SlotType.GetHashCode();
		}
		num ^= ExtSlotInfos_.GetHashCode();
		if (SlotIcon.Length != 0)
		{
			num ^= SlotIcon.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SlotType);
		}
		ExtSlotInfos_.WriteTo(p1, _repeated_ExtSlotInfos_codec);
		if (SlotIcon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(SlotIcon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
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
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SlotType);
		}
		num += ExtSlotInfos_.CalculateSize(_repeated_ExtSlotInfos_codec);
		if (SlotIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SlotIcon);
		}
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
	public void MergeFrom(ConfigDataFaBaoSoulSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			SlotType = p1.SlotType;
		}
		if (ExtSlotInfos_ == CommonFields.DefaultInts)
		{
			ExtSlotInfos_ = CommonFields.TempInts;
			ExtSlotInfos_.Add(p1.ExtSlotInfos_);
			if (ExtSlotInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtSlotInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtSlotInfos_.Add(p1.ExtSlotInfos_);
		}
		if (p1.SlotIcon.Length != 0)
		{
			SlotIcon = p1.SlotIcon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				SlotType_ = (FaBaoSoulType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ExtSlotInfos_ == CommonFields.DefaultInts)
				{
					ExtSlotInfos_ = CommonFields.TempInts;
					ExtSlotInfos_.AddEntriesFrom(p1, _repeated_ExtSlotInfos_codec);
					if (ExtSlotInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtSlotInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtSlotInfos_.AddEntriesFrom(p1, _repeated_ExtSlotInfos_codec);
				}
				break;
			case 42u:
				SlotIcon = string.Intern(p1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
