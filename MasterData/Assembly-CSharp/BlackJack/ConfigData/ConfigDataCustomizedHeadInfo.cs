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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCustomizedHeadInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCustomizedHeadInfo(ConfigDataCustomizedHeadInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		HeadType_ = p1.HeadType_;
		Rarity_ = p1.Rarity_;
		ResourcePath_ = p1.ResourcePath_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCustomizedHeadInfo Clone()
	{
		return new ConfigDataCustomizedHeadInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCustomizedHeadInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCustomizedHeadInfo p1)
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
		if (HeadType != p1.HeadType)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (ResourcePath != p1.ResourcePath)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (HeadType != HeadIconType.HeadIconType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)HeadType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Rarity);
		}
		if (ResourcePath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ResourcePath);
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
	public void MergeFrom(ConfigDataCustomizedHeadInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.HeadType != HeadIconType.HeadIconType_Unknow)
			{
				HeadType = p1.HeadType;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
			}
			if (p1.ResourcePath.Length != 0)
			{
				ResourcePath = p1.ResourcePath;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				HeadType_ = (HeadIconType)p1.ReadEnum();
				break;
			case 32u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 42u:
				ResourcePath = string.Intern(p1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
