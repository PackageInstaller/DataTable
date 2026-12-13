using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCustomizedHeadInfo : IMessage<ConfigDataCustomizedHeadInfo>, IMessage, IEquatable<ConfigDataCustomizedHeadInfo>, IDeepCloneable<ConfigDataCustomizedHeadInfo>
{
	private static readonly MessageParser<ConfigDataCustomizedHeadInfo> _parser = new MessageParser<ConfigDataCustomizedHeadInfo>(() => new ConfigDataCustomizedHeadInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HeadTypeFieldNumber = 3;

	private HeadIconType HeadType_;

	public const int RarityFieldNumber = 4;

	private Rarity Rarity_;

	public const int ResourcePathFieldNumber = 5;

	private string ResourcePath_ = "";

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCustomizedHeadInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCustomizedHeadInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HeadIconType HeadType
	{
		get
		{
			return HeadType_;
		}
		set
		{
			HeadType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResourcePath
	{
		get
		{
			return ResourcePath_;
		}
		set
		{
			ResourcePath_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCustomizedHeadInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCustomizedHeadInfo(ConfigDataCustomizedHeadInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		HeadType_ = _1.HeadType_;
		Rarity_ = _1.Rarity_;
		ResourcePath_ = _1.ResourcePath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCustomizedHeadInfo Clone()
	{
		return new ConfigDataCustomizedHeadInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCustomizedHeadInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCustomizedHeadInfo _1)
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
		if (HeadType != _1.HeadType)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (ResourcePath != _1.ResourcePath)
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
		if (HeadType != HeadIconType.HeadIconType_Unknow)
		{
			num ^= HeadType.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (ResourcePath.Length != 0)
		{
			num ^= ResourcePath.GetHashCode();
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
		if (HeadType != HeadIconType.HeadIconType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)HeadType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Rarity);
		}
		if (ResourcePath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(ResourcePath);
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
		if (HeadType != HeadIconType.HeadIconType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HeadType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (ResourcePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourcePath);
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
	public void MergeFrom(ConfigDataCustomizedHeadInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.HeadType != HeadIconType.HeadIconType_Unknow)
			{
				HeadType = _1.HeadType;
			}
			if (_1.Rarity != Rarity.Rarity_None)
			{
				Rarity = _1.Rarity;
			}
			if (_1.ResourcePath.Length != 0)
			{
				ResourcePath = _1.ResourcePath;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				HeadType_ = (HeadIconType)_1.ReadEnum();
				break;
			case 32u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 42u:
				ResourcePath = string.Intern(_1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
