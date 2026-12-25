using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouMonsterRefinerSkillInfo : IMessage<ConfigDataXiyouMonsterRefinerSkillInfo>, IMessage, IEquatable<ConfigDataXiyouMonsterRefinerSkillInfo>, IDeepCloneable<ConfigDataXiyouMonsterRefinerSkillInfo>
{
	private static readonly MessageParser<ConfigDataXiyouMonsterRefinerSkillInfo> _parser = new MessageParser<ConfigDataXiyouMonsterRefinerSkillInfo>(() => new ConfigDataXiyouMonsterRefinerSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameStrKeyFieldNumber = 3;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 4;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouMonsterRefinerSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouMonsterRefinerSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouMonsterRefinerSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouMonsterRefinerSkillInfo(ConfigDataXiyouMonsterRefinerSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NameStrKey_ = p1.NameStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouMonsterRefinerSkillInfo Clone()
	{
		return new ConfigDataXiyouMonsterRefinerSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouMonsterRefinerSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouMonsterRefinerSkillInfo p1)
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
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(DescriptionStrKey);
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
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouMonsterRefinerSkillInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = p1.DescriptionStrKey;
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
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 34u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
