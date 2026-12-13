using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulRemakeMaterialInfo : IMessage<ConfigDataSoulRemakeMaterialInfo>, IMessage, IEquatable<ConfigDataSoulRemakeMaterialInfo>, IDeepCloneable<ConfigDataSoulRemakeMaterialInfo>
{
	private static readonly MessageParser<ConfigDataSoulRemakeMaterialInfo> _parser = new MessageParser<ConfigDataSoulRemakeMaterialInfo>(() => new ConfigDataSoulRemakeMaterialInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaterialListFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_MaterialList_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> MaterialList_ = CommonFields.DefaultItemInfos;

	public const int RedefineMaterialFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_RedefineMaterial_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> RedefineMaterial_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulRemakeMaterialInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulRemakeMaterialInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> RedefineMaterial => RedefineMaterial_;

	[DebuggerNonUserCode]
	public ConfigDataSoulRemakeMaterialInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRemakeMaterialInfo(ConfigDataSoulRemakeMaterialInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MaterialList_ = _1.MaterialList_.Clone();
		RedefineMaterial_ = _1.RedefineMaterial_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRemakeMaterialInfo Clone()
	{
		return new ConfigDataSoulRemakeMaterialInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulRemakeMaterialInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulRemakeMaterialInfo _1)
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
		if (!MaterialList_.Equals(_1.MaterialList_))
		{
			return false;
		}
		if (!RedefineMaterial_.Equals(_1.RedefineMaterial_))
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
		num ^= MaterialList_.GetHashCode();
		num ^= RedefineMaterial_.GetHashCode();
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
		MaterialList_.WriteTo(_1, _repeated_MaterialList_codec);
		RedefineMaterial_.WriteTo(_1, _repeated_RedefineMaterial_codec);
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
		num += MaterialList_.CalculateSize(_repeated_MaterialList_codec);
		num += RedefineMaterial_.CalculateSize(_repeated_RedefineMaterial_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulRemakeMaterialInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MaterialList_ == CommonFields.DefaultItemInfos)
		{
			MaterialList_ = CommonFields.TempItemInfos;
			MaterialList_.Add(_1.MaterialList_);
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
			MaterialList_.Add(_1.MaterialList_);
		}
		if (RedefineMaterial_ == CommonFields.DefaultItemInfos)
		{
			RedefineMaterial_ = CommonFields.TempItemInfos;
			RedefineMaterial_.Add(_1.RedefineMaterial_);
			if (RedefineMaterial_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				RedefineMaterial_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			RedefineMaterial_.Add(_1.RedefineMaterial_);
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
				if (MaterialList_ == CommonFields.DefaultItemInfos)
				{
					MaterialList_ = CommonFields.TempItemInfos;
					MaterialList_.AddEntriesFrom(_1, _repeated_MaterialList_codec);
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
					MaterialList_.AddEntriesFrom(_1, _repeated_MaterialList_codec);
				}
				break;
			case 34u:
				if (RedefineMaterial_ == CommonFields.DefaultItemInfos)
				{
					RedefineMaterial_ = CommonFields.TempItemInfos;
					RedefineMaterial_.AddEntriesFrom(_1, _repeated_RedefineMaterial_codec);
					if (RedefineMaterial_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						RedefineMaterial_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					RedefineMaterial_.AddEntriesFrom(_1, _repeated_RedefineMaterial_codec);
				}
				break;
			}
		}
	}
}
