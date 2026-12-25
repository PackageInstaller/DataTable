using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaXiYouItem : IMessage<ConfigDataUnrealSeaXiYouItem>, IMessage, IEquatable<ConfigDataUnrealSeaXiYouItem>, IDeepCloneable<ConfigDataUnrealSeaXiYouItem>
{
	private static readonly MessageParser<ConfigDataUnrealSeaXiYouItem> _parser = new MessageParser<ConfigDataUnrealSeaXiYouItem>(() => new ConfigDataUnrealSeaXiYouItem());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemTypeFieldNumber = 3;

	private UnrealSeaXiYouItemType ItemType_;

	public const int IconFieldNumber = 4;

	private string Icon_ = "";

	public const int SpineFieldNumber = 5;

	private string Spine_ = "";

	public const int SoundFieldNumber = 6;

	private string Sound_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaXiYouItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaXiYouItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public UnrealSeaXiYouItemType ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Sound
	{
		get
		{
			return Sound_;
		}
		set
		{
			Sound_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataUnrealSeaXiYouItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouItem(ConfigDataUnrealSeaXiYouItem p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemType_ = p1.ItemType_;
		Icon_ = p1.Icon_;
		Spine_ = p1.Spine_;
		Sound_ = p1.Sound_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouItem Clone()
	{
		return new ConfigDataUnrealSeaXiYouItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaXiYouItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaXiYouItem p1)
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
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (Sound != p1.Sound)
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
		if (ItemType != UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Unknow)
		{
			num ^= ItemType.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (Sound.Length != 0)
		{
			num ^= Sound.GetHashCode();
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
		if (ItemType != UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ItemType);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Icon);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Spine);
		}
		if (Sound.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Sound);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
		if (ItemType != UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (Sound.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sound);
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
	public void MergeFrom(ConfigDataUnrealSeaXiYouItem p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ItemType != UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Unknow)
			{
				ItemType = p1.ItemType;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.Spine.Length != 0)
			{
				Spine = p1.Spine;
			}
			if (p1.Sound.Length != 0)
			{
				Sound = p1.Sound;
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
				ItemType_ = (UnrealSeaXiYouItemType)p1.ReadEnum();
				break;
			case 34u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 42u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 50u:
				Sound = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
