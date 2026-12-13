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

	public string CharName => ConfigDataUtils._0024kGb(CharNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterPicture()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPicture(ConfigDataCharacterPicture _1)
		: this()
	{
		ID_ = _1.ID_;
		ValidSpine_ = _1.ValidSpine_;
		SpineInverted_ = _1.SpineInverted_;
		Spine_ = _1.Spine_;
		WishCardSpineScale_ = _1.WishCardSpineScale_;
		CharNameStrKey_ = _1.CharNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPicture Clone()
	{
		return new ConfigDataCharacterPicture(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterPicture);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterPicture _1)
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
		if (ValidSpine != _1.ValidSpine)
		{
			return false;
		}
		if (SpineInverted != _1.SpineInverted)
		{
			return false;
		}
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (WishCardSpineScale != _1.WishCardSpineScale)
		{
			return false;
		}
		if (CharNameStrKey != _1.CharNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ValidSpine)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(ValidSpine);
		}
		if (SpineInverted != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SpineInverted);
		}
		if (Spine.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Spine);
		}
		if (WishCardSpineScale != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(WishCardSpineScale);
		}
		if (CharNameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(CharNameStrKey);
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
	public void MergeFrom(ConfigDataCharacterPicture _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ValidSpine)
			{
				ValidSpine = _1.ValidSpine;
			}
			if (_1.SpineInverted != 0)
			{
				SpineInverted = _1.SpineInverted;
			}
			if (_1.Spine.Length != 0)
			{
				Spine = _1.Spine;
			}
			if (_1.WishCardSpineScale != 0)
			{
				WishCardSpineScale = _1.WishCardSpineScale;
			}
			if (_1.CharNameStrKey.Length != 0)
			{
				CharNameStrKey = _1.CharNameStrKey;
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
				ValidSpine = _1.ReadBool();
				break;
			case 32u:
				SpineInverted = _1.ReadInt32();
				break;
			case 42u:
				Spine = string.Intern(_1.ReadString());
				break;
			case 48u:
				WishCardSpineScale = _1.ReadInt32();
				break;
			case 58u:
				CharNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
