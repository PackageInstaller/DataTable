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
	public ConfigDataSoulRemakeMaterialInfo(ConfigDataSoulRemakeMaterialInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MaterialList_ = p1.MaterialList_.Clone();
		RedefineMaterial_ = p1.RedefineMaterial_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRemakeMaterialInfo Clone()
	{
		return new ConfigDataSoulRemakeMaterialInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulRemakeMaterialInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulRemakeMaterialInfo p1)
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
		if (!RedefineMaterial_.Equals(p1.RedefineMaterial_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		MaterialList_.WriteTo(p1, _repeated_MaterialList_codec);
		RedefineMaterial_.WriteTo(p1, _repeated_RedefineMaterial_codec);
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
		num += RedefineMaterial_.CalculateSize(_repeated_RedefineMaterial_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulRemakeMaterialInfo p1)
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
		if (RedefineMaterial_ == CommonFields.DefaultItemInfos)
		{
			RedefineMaterial_ = CommonFields.TempItemInfos;
			RedefineMaterial_.Add(p1.RedefineMaterial_);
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
			RedefineMaterial_.Add(p1.RedefineMaterial_);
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
			case 34u:
				if (RedefineMaterial_ == CommonFields.DefaultItemInfos)
				{
					RedefineMaterial_ = CommonFields.TempItemInfos;
					RedefineMaterial_.AddEntriesFrom(p1, _repeated_RedefineMaterial_codec);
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
					RedefineMaterial_.AddEntriesFrom(p1, _repeated_RedefineMaterial_codec);
				}
				break;
			}
		}
	}
}
