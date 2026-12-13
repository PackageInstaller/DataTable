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

	public string SlotName => ConfigDataUtils._0024kGb(NameStrKey);

	public int GetPointLevelNum()
	{
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return 0;
		}
		return PointExtInfos.Count;
	}

	public ConfigDataFaBaoSoulSlotExtInfo GetPointLevelInfo(int _1)
	{
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return null;
		}
		_1--;
		if (_1 < 0 || _1 >= PointExtInfos.Count)
		{
			return null;
		}
		return PointExtInfos.get_Item(_1);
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
	public ConfigDataFaBaoSoulSlotInfo(ConfigDataFaBaoSoulSlotInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SlotType_ = _1.SlotType_;
		ExtSlotInfos_ = _1.ExtSlotInfos_.Clone();
		SlotIcon_ = _1.SlotIcon_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSoulSlotInfo Clone()
	{
		return new ConfigDataFaBaoSoulSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoSoulSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoSoulSlotInfo _1)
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
		if (SlotType != _1.SlotType)
		{
			return false;
		}
		if (!ExtSlotInfos_.Equals(_1.ExtSlotInfos_))
		{
			return false;
		}
		if (SlotIcon != _1.SlotIcon)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SlotType);
		}
		ExtSlotInfos_.WriteTo(_1, _repeated_ExtSlotInfos_codec);
		if (SlotIcon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(SlotIcon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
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
	public void MergeFrom(ConfigDataFaBaoSoulSlotInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SlotType != FaBaoSoulType.FaBaoSoulType_Unknow)
		{
			SlotType = _1.SlotType;
		}
		if (ExtSlotInfos_ == CommonFields.DefaultInts)
		{
			ExtSlotInfos_ = CommonFields.TempInts;
			ExtSlotInfos_.Add(_1.ExtSlotInfos_);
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
			ExtSlotInfos_.Add(_1.ExtSlotInfos_);
		}
		if (_1.SlotIcon.Length != 0)
		{
			SlotIcon = _1.SlotIcon;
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
				SlotType_ = (FaBaoSoulType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ExtSlotInfos_ == CommonFields.DefaultInts)
				{
					ExtSlotInfos_ = CommonFields.TempInts;
					ExtSlotInfos_.AddEntriesFrom(_1, _repeated_ExtSlotInfos_codec);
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
					ExtSlotInfos_.AddEntriesFrom(_1, _repeated_ExtSlotInfos_codec);
				}
				break;
			case 42u:
				SlotIcon = string.Intern(_1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
