using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulRedefineInfo : IMessage<ConfigDataSoulRedefineInfo>, IMessage, IEquatable<ConfigDataSoulRedefineInfo>, IDeepCloneable<ConfigDataSoulRedefineInfo>
{
	private static readonly MessageParser<ConfigDataSoulRedefineInfo> _parser = new MessageParser<ConfigDataSoulRedefineInfo>(() => new ConfigDataSoulRedefineInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaterialListFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_MaterialList_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> MaterialList_ = CommonFields.DefaultItemInfos;

	public const int MaxLuckValueFieldNumber = 4;

	private int MaxLuckValue_;

	public const int ChangeLuckValueFieldNumber = 5;

	private int ChangeLuckValue_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulRedefineInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulRedefineInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> MaterialList => MaterialList_;

	[DebuggerNonUserCode]
	public int MaxLuckValue
	{
		get
		{
			return MaxLuckValue_;
		}
		set
		{
			MaxLuckValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChangeLuckValue
	{
		get
		{
			return ChangeLuckValue_;
		}
		set
		{
			ChangeLuckValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRedefineInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRedefineInfo(ConfigDataSoulRedefineInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MaterialList_ = p1.MaterialList_.Clone();
		MaxLuckValue_ = p1.MaxLuckValue_;
		ChangeLuckValue_ = p1.ChangeLuckValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRedefineInfo Clone()
	{
		return new ConfigDataSoulRedefineInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulRedefineInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulRedefineInfo p1)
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
		if (!MaterialList_.Equals(p1.MaterialList_))
		{
			return false;
		}
		if (MaxLuckValue != p1.MaxLuckValue)
		{
			return false;
		}
		if (ChangeLuckValue != p1.ChangeLuckValue)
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
		num ^= MaterialList_.GetHashCode();
		if (MaxLuckValue != 0)
		{
			num ^= MaxLuckValue.GetHashCode();
		}
		if (ChangeLuckValue != 0)
		{
			num ^= ChangeLuckValue.GetHashCode();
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
		MaterialList_.WriteTo(p1, _repeated_MaterialList_codec);
		if (MaxLuckValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxLuckValue);
		}
		if (ChangeLuckValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ChangeLuckValue);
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
		num += MaterialList_.CalculateSize(_repeated_MaterialList_codec);
		if (MaxLuckValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLuckValue);
		}
		if (ChangeLuckValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeLuckValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulRedefineInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (MaterialList_ == CommonFields.DefaultItemInfos)
		{
			MaterialList_ = CommonFields.TempItemInfos;
			MaterialList_.Add(p1.MaterialList_);
			if (MaterialList_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				MaterialList_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			MaterialList_.Add(p1.MaterialList_);
		}
		if (p1.MaxLuckValue != 0)
		{
			MaxLuckValue = p1.MaxLuckValue;
		}
		if (p1.ChangeLuckValue != 0)
		{
			ChangeLuckValue = p1.ChangeLuckValue;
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
				if (MaterialList_ == CommonFields.DefaultItemInfos)
				{
					MaterialList_ = CommonFields.TempItemInfos;
					MaterialList_.AddEntriesFrom(p1, _repeated_MaterialList_codec);
					if (MaterialList_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						MaterialList_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					MaterialList_.AddEntriesFrom(p1, _repeated_MaterialList_codec);
				}
				break;
			case 32u:
				MaxLuckValue = p1.ReadInt32();
				break;
			case 40u:
				ChangeLuckValue = p1.ReadInt32();
				break;
			}
		}
	}
}
