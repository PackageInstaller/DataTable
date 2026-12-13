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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouItem(ConfigDataUnrealSeaXiYouItem _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemType_ = _1.ItemType_;
		Icon_ = _1.Icon_;
		Spine_ = _1.Spine_;
		Sound_ = _1.Sound_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouItem Clone()
	{
		return new ConfigDataUnrealSeaXiYouItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaXiYouItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaXiYouItem _1)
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
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (Sound != _1.Sound)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ItemType != UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ItemType);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Icon);
		}
		if (Spine.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Spine);
		}
		if (Sound.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Sound);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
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
	public void MergeFrom(ConfigDataUnrealSeaXiYouItem _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ItemType != UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Unknow)
			{
				ItemType = _1.ItemType;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.Spine.Length != 0)
			{
				Spine = _1.Spine;
			}
			if (_1.Sound.Length != 0)
			{
				Sound = _1.Sound;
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
				ItemType_ = (UnrealSeaXiYouItemType)_1.ReadEnum();
				break;
			case 34u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 42u:
				Spine = string.Intern(_1.ReadString());
				break;
			case 50u:
				Sound = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
