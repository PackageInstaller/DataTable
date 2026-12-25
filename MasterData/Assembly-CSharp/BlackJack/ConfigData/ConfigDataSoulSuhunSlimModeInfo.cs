using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuhunSlimModeInfo : IMessage<ConfigDataSoulSuhunSlimModeInfo>, IMessage, IEquatable<ConfigDataSoulSuhunSlimModeInfo>, IDeepCloneable<ConfigDataSoulSuhunSlimModeInfo>
{
	private static readonly MessageParser<ConfigDataSoulSuhunSlimModeInfo> _parser = new MessageParser<ConfigDataSoulSuhunSlimModeInfo>(() => new ConfigDataSoulSuhunSlimModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaterialFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_Material_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Material_ = CommonFields.DefaultItemInfos;

	public const int DropItemIdFieldNumber = 4;

	private int DropItemId_;

	public const int DropItemCountRatioFieldNumber = 5;

	private int DropItemCountRatio_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSuhunSlimModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuhunSlimModeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> Material => Material_;

	[DebuggerNonUserCode]
	public int DropItemId
	{
		get
		{
			return DropItemId_;
		}
		set
		{
			DropItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropItemCountRatio
	{
		get
		{
			return DropItemCountRatio_;
		}
		set
		{
			DropItemCountRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunSlimModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunSlimModeInfo(ConfigDataSoulSuhunSlimModeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Material_ = p1.Material_.Clone();
		DropItemId_ = p1.DropItemId_;
		DropItemCountRatio_ = p1.DropItemCountRatio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunSlimModeInfo Clone()
	{
		return new ConfigDataSoulSuhunSlimModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulSuhunSlimModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuhunSlimModeInfo p1)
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
		if (!Material_.Equals(p1.Material_))
		{
			return false;
		}
		if (DropItemId != p1.DropItemId)
		{
			return false;
		}
		if (DropItemCountRatio != p1.DropItemCountRatio)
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
		num ^= Material_.GetHashCode();
		if (DropItemId != 0)
		{
			num ^= DropItemId.GetHashCode();
		}
		if (DropItemCountRatio != 0)
		{
			num ^= DropItemCountRatio.GetHashCode();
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
		Material_.WriteTo(p1, _repeated_Material_codec);
		if (DropItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DropItemId);
		}
		if (DropItemCountRatio != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DropItemCountRatio);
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
		num += Material_.CalculateSize(_repeated_Material_codec);
		if (DropItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropItemId);
		}
		if (DropItemCountRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropItemCountRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSuhunSlimModeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Material_ == CommonFields.DefaultItemInfos)
		{
			Material_ = CommonFields.TempItemInfos;
			Material_.Add(p1.Material_);
			if (Material_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Material_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Material_.Add(p1.Material_);
		}
		if (p1.DropItemId != 0)
		{
			DropItemId = p1.DropItemId;
		}
		if (p1.DropItemCountRatio != 0)
		{
			DropItemCountRatio = p1.DropItemCountRatio;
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
				if (Material_ == CommonFields.DefaultItemInfos)
				{
					Material_ = CommonFields.TempItemInfos;
					Material_.AddEntriesFrom(p1, _repeated_Material_codec);
					if (Material_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Material_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Material_.AddEntriesFrom(p1, _repeated_Material_codec);
				}
				break;
			case 32u:
				DropItemId = p1.ReadInt32();
				break;
			case 40u:
				DropItemCountRatio = p1.ReadInt32();
				break;
			}
		}
	}
}
