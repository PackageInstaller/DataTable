using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuhunLockMaterialInfo : IMessage<ConfigDataSoulSuhunLockMaterialInfo>, IMessage, IEquatable<ConfigDataSoulSuhunLockMaterialInfo>, IDeepCloneable<ConfigDataSoulSuhunLockMaterialInfo>
{
	private static readonly MessageParser<ConfigDataSoulSuhunLockMaterialInfo> _parser = new MessageParser<ConfigDataSoulSuhunLockMaterialInfo>(() => new ConfigDataSoulSuhunLockMaterialInfo());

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
	public static MessageParser<ConfigDataSoulSuhunLockMaterialInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuhunLockMaterialInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ConfigDataSoulSuhunLockMaterialInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunLockMaterialInfo(ConfigDataSoulSuhunLockMaterialInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Material_ = _1.Material_.Clone();
		DropItemId_ = _1.DropItemId_;
		DropItemCountRatio_ = _1.DropItemCountRatio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunLockMaterialInfo Clone()
	{
		return new ConfigDataSoulSuhunLockMaterialInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulSuhunLockMaterialInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuhunLockMaterialInfo _1)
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
		if (!Material_.Equals(_1.Material_))
		{
			return false;
		}
		if (DropItemId != _1.DropItemId)
		{
			return false;
		}
		if (DropItemCountRatio != _1.DropItemCountRatio)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		Material_.WriteTo(_1, _repeated_Material_codec);
		if (DropItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DropItemId);
		}
		if (DropItemCountRatio != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DropItemCountRatio);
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
	public void MergeFrom(ConfigDataSoulSuhunLockMaterialInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Material_ == CommonFields.DefaultItemInfos)
		{
			Material_ = CommonFields.TempItemInfos;
			Material_.Add(_1.Material_);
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
			Material_.Add(_1.Material_);
		}
		if (_1.DropItemId != 0)
		{
			DropItemId = _1.DropItemId;
		}
		if (_1.DropItemCountRatio != 0)
		{
			DropItemCountRatio = _1.DropItemCountRatio;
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
				if (Material_ == CommonFields.DefaultItemInfos)
				{
					Material_ = CommonFields.TempItemInfos;
					Material_.AddEntriesFrom(_1, _repeated_Material_codec);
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
					Material_.AddEntriesFrom(_1, _repeated_Material_codec);
				}
				break;
			case 32u:
				DropItemId = _1.ReadInt32();
				break;
			case 40u:
				DropItemCountRatio = _1.ReadInt32();
				break;
			}
		}
	}
}
