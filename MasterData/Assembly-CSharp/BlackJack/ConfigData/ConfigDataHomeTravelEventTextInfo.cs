using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelEventTextInfo : IMessage<ConfigDataHomeTravelEventTextInfo>, IMessage, IEquatable<ConfigDataHomeTravelEventTextInfo>, IDeepCloneable<ConfigDataHomeTravelEventTextInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelEventTextInfo> _parser = new MessageParser<ConfigDataHomeTravelEventTextInfo>(() => new ConfigDataHomeTravelEventTextInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconIDFieldNumber = 3;

	private int IconID_;

	public const int DropFieldNumber = 4;

	private int Drop_;

	public const int Drop1FieldNumber = 5;

	private int Drop1_;

	public const int Drop2FieldNumber = 6;

	private int Drop2_;

	public const int Drop3FieldNumber = 7;

	private int Drop3_;

	public const int TextLocFieldNumber = 8;

	private string TextLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelEventTextInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelEventTextInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IconID
	{
		get
		{
			return IconID_;
		}
		set
		{
			IconID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Drop
	{
		get
		{
			return Drop_;
		}
		set
		{
			Drop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Drop1
	{
		get
		{
			return Drop1_;
		}
		set
		{
			Drop1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Drop2
	{
		get
		{
			return Drop2_;
		}
		set
		{
			Drop2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Drop3
	{
		get
		{
			return Drop3_;
		}
		set
		{
			Drop3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TextLoc
	{
		get
		{
			return TextLoc_;
		}
		set
		{
			TextLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Text => ConfigDataUtils._0024Shb(TextLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventTextInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventTextInfo(ConfigDataHomeTravelEventTextInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IconID_ = p1.IconID_;
		Drop_ = p1.Drop_;
		Drop1_ = p1.Drop1_;
		Drop2_ = p1.Drop2_;
		Drop3_ = p1.Drop3_;
		TextLoc_ = p1.TextLoc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventTextInfo Clone()
	{
		return new ConfigDataHomeTravelEventTextInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelEventTextInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelEventTextInfo p1)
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
		if (IconID != p1.IconID)
		{
			return false;
		}
		if (Drop != p1.Drop)
		{
			return false;
		}
		if (Drop1 != p1.Drop1)
		{
			return false;
		}
		if (Drop2 != p1.Drop2)
		{
			return false;
		}
		if (Drop3 != p1.Drop3)
		{
			return false;
		}
		if (TextLoc != p1.TextLoc)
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
		if (IconID != 0)
		{
			num ^= IconID.GetHashCode();
		}
		if (Drop != 0)
		{
			num ^= Drop.GetHashCode();
		}
		if (Drop1 != 0)
		{
			num ^= Drop1.GetHashCode();
		}
		if (Drop2 != 0)
		{
			num ^= Drop2.GetHashCode();
		}
		if (Drop3 != 0)
		{
			num ^= Drop3.GetHashCode();
		}
		if (TextLoc.Length != 0)
		{
			num ^= TextLoc.GetHashCode();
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
		if (IconID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(IconID);
		}
		if (Drop != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Drop);
		}
		if (Drop1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Drop1);
		}
		if (Drop2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Drop2);
		}
		if (Drop3 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Drop3);
		}
		if (TextLoc.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(TextLoc);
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
		if (IconID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IconID);
		}
		if (Drop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Drop);
		}
		if (Drop1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Drop1);
		}
		if (Drop2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Drop2);
		}
		if (Drop3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Drop3);
		}
		if (TextLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TextLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelEventTextInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.IconID != 0)
			{
				IconID = p1.IconID;
			}
			if (p1.Drop != 0)
			{
				Drop = p1.Drop;
			}
			if (p1.Drop1 != 0)
			{
				Drop1 = p1.Drop1;
			}
			if (p1.Drop2 != 0)
			{
				Drop2 = p1.Drop2;
			}
			if (p1.Drop3 != 0)
			{
				Drop3 = p1.Drop3;
			}
			if (p1.TextLoc.Length != 0)
			{
				TextLoc = p1.TextLoc;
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
				IconID = p1.ReadInt32();
				break;
			case 32u:
				Drop = p1.ReadInt32();
				break;
			case 40u:
				Drop1 = p1.ReadInt32();
				break;
			case 48u:
				Drop2 = p1.ReadInt32();
				break;
			case 56u:
				Drop3 = p1.ReadInt32();
				break;
			case 66u:
				TextLoc = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
