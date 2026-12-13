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

	public string Text => ConfigDataUtils._0024MGb(TextLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterTagTextInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterTagTextInfo(ConfigDataHomeTravelCharacterTagTextInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Visibility_ = _1.Visibility_;
		TextLoc_ = _1.TextLoc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterTagTextInfo Clone()
	{
		return new ConfigDataHomeTravelCharacterTagTextInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelCharacterTagTextInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCharacterTagTextInfo _1)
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
		if (Visibility != _1.Visibility)
		{
			return false;
		}
		if (TextLoc != _1.TextLoc)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Visibility)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Visibility);
		}
		if (TextLoc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(TextLoc);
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
	public void MergeFrom(ConfigDataHomeTravelCharacterTagTextInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Visibility)
			{
				Visibility = _1.Visibility;
			}
			if (_1.TextLoc.Length != 0)
			{
				TextLoc = _1.TextLoc;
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
				Visibility = _1.ReadBool();
				break;
			case 34u:
				TextLoc = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
