using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelCharacterTagTextInfo : IMessage<ConfigDataHomeTravelCharacterTagTextInfo>, IMessage, IEquatable<ConfigDataHomeTravelCharacterTagTextInfo>, IDeepCloneable<ConfigDataHomeTravelCharacterTagTextInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelCharacterTagTextInfo> _parser = new MessageParser<ConfigDataHomeTravelCharacterTagTextInfo>(() => new ConfigDataHomeTravelCharacterTagTextInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VisibilityFieldNumber = 3;

	private bool Visibility_;

	public const int TextLocFieldNumber = 4;

	private string TextLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelCharacterTagTextInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelCharacterTagTextInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool Visibility
	{
		get
		{
			return Visibility_;
		}
		set
		{
			Visibility_ = value;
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
	public ConfigDataHomeTravelCharacterTagTextInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterTagTextInfo(ConfigDataHomeTravelCharacterTagTextInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Visibility_ = p1.Visibility_;
		TextLoc_ = p1.TextLoc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterTagTextInfo Clone()
	{
		return new ConfigDataHomeTravelCharacterTagTextInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelCharacterTagTextInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCharacterTagTextInfo p1)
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
		if (Visibility != p1.Visibility)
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
		if (Visibility)
		{
			num ^= Visibility.GetHashCode();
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
		if (Visibility)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Visibility);
		}
		if (TextLoc.Length != 0)
		{
			p1.WriteRawTag(34);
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
		if (Visibility)
		{
			num += 2;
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
	public void MergeFrom(ConfigDataHomeTravelCharacterTagTextInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Visibility)
			{
				Visibility = p1.Visibility;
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
				Visibility = p1.ReadBool();
				break;
			case 34u:
				TextLoc = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
