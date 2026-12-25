using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharImageInfo : IMessage<ConfigDataCharImageInfo>, IMessage, IEquatable<ConfigDataCharImageInfo>, IDeepCloneable<ConfigDataCharImageInfo>
{
	private static readonly MessageParser<ConfigDataCharImageInfo> _parser = new MessageParser<ConfigDataCharImageInfo>(() => new ConfigDataCharImageInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int SpineFieldNumber = 4;

	private string Spine_ = "";

	public const int HeroPaintingFieldNumber = 5;

	private string HeroPainting_ = "";

	public const int ImageFieldNumber = 6;

	private string Image_ = "";

	public const int DirectionFieldNumber = 7;

	private int Direction_;

	public const int BattleDialogScaleFieldNumber = 8;

	private int BattleDialogScale_;

	public const int BattleDialogXOffsetFieldNumber = 9;

	private int BattleDialogXOffset_;

	public const int BattleDialogYOffsetFieldNumber = 10;

	private int BattleDialogYOffset_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharImageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharImageInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string HeroPainting
	{
		get
		{
			return HeroPainting_;
		}
		set
		{
			HeroPainting_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Direction
	{
		get
		{
			return Direction_;
		}
		set
		{
			Direction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleDialogScale
	{
		get
		{
			return BattleDialogScale_;
		}
		set
		{
			BattleDialogScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleDialogXOffset
	{
		get
		{
			return BattleDialogXOffset_;
		}
		set
		{
			BattleDialogXOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleDialogYOffset
	{
		get
		{
			return BattleDialogYOffset_;
		}
		set
		{
			BattleDialogYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharImageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharImageInfo(ConfigDataCharImageInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Spine_ = p1.Spine_;
		HeroPainting_ = p1.HeroPainting_;
		Image_ = p1.Image_;
		Direction_ = p1.Direction_;
		BattleDialogScale_ = p1.BattleDialogScale_;
		BattleDialogXOffset_ = p1.BattleDialogXOffset_;
		BattleDialogYOffset_ = p1.BattleDialogYOffset_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharImageInfo Clone()
	{
		return new ConfigDataCharImageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharImageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharImageInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (HeroPainting != p1.HeroPainting)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (Direction != p1.Direction)
		{
			return false;
		}
		if (BattleDialogScale != p1.BattleDialogScale)
		{
			return false;
		}
		if (BattleDialogXOffset != p1.BattleDialogXOffset)
		{
			return false;
		}
		if (BattleDialogYOffset != p1.BattleDialogYOffset)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (HeroPainting.Length != 0)
		{
			num ^= HeroPainting.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (Direction != 0)
		{
			num ^= Direction.GetHashCode();
		}
		if (BattleDialogScale != 0)
		{
			num ^= BattleDialogScale.GetHashCode();
		}
		if (BattleDialogXOffset != 0)
		{
			num ^= BattleDialogXOffset.GetHashCode();
		}
		if (BattleDialogYOffset != 0)
		{
			num ^= BattleDialogYOffset.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Spine);
		}
		if (HeroPainting.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(HeroPainting);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Image);
		}
		if (Direction != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Direction);
		}
		if (BattleDialogScale != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleDialogScale);
		}
		if (BattleDialogXOffset != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BattleDialogXOffset);
		}
		if (BattleDialogYOffset != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(BattleDialogYOffset);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (HeroPainting.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeroPainting);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (Direction != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Direction);
		}
		if (BattleDialogScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDialogScale);
		}
		if (BattleDialogXOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDialogXOffset);
		}
		if (BattleDialogYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDialogYOffset);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharImageInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Spine.Length != 0)
			{
				Spine = p1.Spine;
			}
			if (p1.HeroPainting.Length != 0)
			{
				HeroPainting = p1.HeroPainting;
			}
			if (p1.Image.Length != 0)
			{
				Image = p1.Image;
			}
			if (p1.Direction != 0)
			{
				Direction = p1.Direction;
			}
			if (p1.BattleDialogScale != 0)
			{
				BattleDialogScale = p1.BattleDialogScale;
			}
			if (p1.BattleDialogXOffset != 0)
			{
				BattleDialogXOffset = p1.BattleDialogXOffset;
			}
			if (p1.BattleDialogYOffset != 0)
			{
				BattleDialogYOffset = p1.BattleDialogYOffset;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 34u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 42u:
				HeroPainting = string.Intern(p1.ReadString());
				break;
			case 50u:
				Image = string.Intern(p1.ReadString());
				break;
			case 56u:
				Direction = p1.ReadInt32();
				break;
			case 64u:
				BattleDialogScale = p1.ReadInt32();
				break;
			case 72u:
				BattleDialogXOffset = p1.ReadInt32();
				break;
			case 80u:
				BattleDialogYOffset = p1.ReadInt32();
				break;
			}
		}
	}
}
