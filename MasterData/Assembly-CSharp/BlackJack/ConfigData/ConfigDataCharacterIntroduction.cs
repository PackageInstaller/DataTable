using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterIntroduction : IMessage<ConfigDataCharacterIntroduction>, IMessage, IEquatable<ConfigDataCharacterIntroduction>, IDeepCloneable<ConfigDataCharacterIntroduction>
{
	private static readonly MessageParser<ConfigDataCharacterIntroduction> _parser = new MessageParser<ConfigDataCharacterIntroduction>(() => new ConfigDataCharacterIntroduction());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int VersionTagFieldNumber = 4;

	private int VersionTag_;

	public const int ContentStrKeyFieldNumber = 5;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterIntroduction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterIntroductionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterIntroduction()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterIntroduction(ConfigDataCharacterIntroduction p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		VersionTag_ = p1.VersionTag_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterIntroduction Clone()
	{
		return new ConfigDataCharacterIntroduction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterIntroduction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterIntroduction p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (VersionTag != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(VersionTag);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ContentStrKey);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterIntroduction p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.VersionTag != 0)
			{
				VersionTag = p1.VersionTag;
			}
			if (p1.ContentStrKey.Length != 0)
			{
				ContentStrKey = p1.ContentStrKey;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				VersionTag = p1.ReadInt32();
				break;
			case 42u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
