using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterPicture : IMessage<ConfigDataCharacterPicture>, IMessage, IEquatable<ConfigDataCharacterPicture>, IDeepCloneable<ConfigDataCharacterPicture>
{
	private static readonly MessageParser<ConfigDataCharacterPicture> _parser = new MessageParser<ConfigDataCharacterPicture>(() => new ConfigDataCharacterPicture());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ValidSpineFieldNumber = 3;

	private bool ValidSpine_;

	public const int SpineInvertedFieldNumber = 4;

	private int SpineInverted_;

	public const int SpineFieldNumber = 5;

	private string Spine_ = "";

	public const int WishCardSpineScaleFieldNumber = 6;

	private int WishCardSpineScale_;

	public const int CharNameStrKeyFieldNumber = 7;

	private string CharNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterPicture> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterPictureReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool ValidSpine
	{
		get
		{
			return ValidSpine_;
		}
		set
		{
			ValidSpine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpineInverted
	{
		get
		{
			return SpineInverted_;
		}
		set
		{
			SpineInverted_ = value;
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
	public int WishCardSpineScale
	{
		get
		{
			return WishCardSpineScale_;
		}
		set
		{
			WishCardSpineScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CharNameStrKey
	{
		get
		{
			return CharNameStrKey_;
		}
		set
		{
			CharNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CharName => ConfigDataUtils._0024Shb(CharNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterPicture()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPicture(ConfigDataCharacterPicture p1)
		: this()
	{
		ID_ = p1.ID_;
		ValidSpine_ = p1.ValidSpine_;
		SpineInverted_ = p1.SpineInverted_;
		Spine_ = p1.Spine_;
		WishCardSpineScale_ = p1.WishCardSpineScale_;
		CharNameStrKey_ = p1.CharNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPicture Clone()
	{
		return new ConfigDataCharacterPicture(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterPicture);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterPicture p1)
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
		if (ValidSpine != p1.ValidSpine)
		{
			return false;
		}
		if (SpineInverted != p1.SpineInverted)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (WishCardSpineScale != p1.WishCardSpineScale)
		{
			return false;
		}
		if (CharNameStrKey != p1.CharNameStrKey)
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
		if (ValidSpine)
		{
			num ^= ValidSpine.GetHashCode();
		}
		if (SpineInverted != 0)
		{
			num ^= SpineInverted.GetHashCode();
		}
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (WishCardSpineScale != 0)
		{
			num ^= WishCardSpineScale.GetHashCode();
		}
		if (CharNameStrKey.Length != 0)
		{
			num ^= CharNameStrKey.GetHashCode();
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
		if (ValidSpine)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(ValidSpine);
		}
		if (SpineInverted != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpineInverted);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Spine);
		}
		if (WishCardSpineScale != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WishCardSpineScale);
		}
		if (CharNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(CharNameStrKey);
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
		if (ValidSpine)
		{
			num += 2;
		}
		if (SpineInverted != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineInverted);
		}
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (WishCardSpineScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishCardSpineScale);
		}
		if (CharNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterPicture p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ValidSpine)
			{
				ValidSpine = p1.ValidSpine;
			}
			if (p1.SpineInverted != 0)
			{
				SpineInverted = p1.SpineInverted;
			}
			if (p1.Spine.Length != 0)
			{
				Spine = p1.Spine;
			}
			if (p1.WishCardSpineScale != 0)
			{
				WishCardSpineScale = p1.WishCardSpineScale;
			}
			if (p1.CharNameStrKey.Length != 0)
			{
				CharNameStrKey = p1.CharNameStrKey;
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
				ValidSpine = p1.ReadBool();
				break;
			case 32u:
				SpineInverted = p1.ReadInt32();
				break;
			case 42u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 48u:
				WishCardSpineScale = p1.ReadInt32();
				break;
			case 58u:
				CharNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
