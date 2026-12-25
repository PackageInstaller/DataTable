using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiCollectGodDemonStoryInfo : IMessage<ConfigDataTianDiCollectGodDemonStoryInfo>, IMessage, IEquatable<ConfigDataTianDiCollectGodDemonStoryInfo>, IDeepCloneable<ConfigDataTianDiCollectGodDemonStoryInfo>
{
	private static readonly MessageParser<ConfigDataTianDiCollectGodDemonStoryInfo> _parser = new MessageParser<ConfigDataTianDiCollectGodDemonStoryInfo>(() => new ConfigDataTianDiCollectGodDemonStoryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SectionIconFieldNumber = 3;

	private string SectionIcon_ = "";

	public const int SectionNameKeyFieldNumber = 4;

	private string SectionNameKey_ = "";

	public const int ChapterNameKeyFieldNumber = 5;

	private string ChapterNameKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiCollectGodDemonStoryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiCollectGodDemonStoryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SectionIcon
	{
		get
		{
			return SectionIcon_;
		}
		set
		{
			SectionIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SectionNameKey
	{
		get
		{
			return SectionNameKey_;
		}
		set
		{
			SectionNameKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SectionName => ConfigDataUtils._0024Shb(SectionNameKey);

	[DebuggerNonUserCode]
	public string ChapterNameKey
	{
		get
		{
			return ChapterNameKey_;
		}
		set
		{
			ChapterNameKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChapterName => ConfigDataUtils._0024Shb(ChapterNameKey);

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectGodDemonStoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectGodDemonStoryInfo(ConfigDataTianDiCollectGodDemonStoryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SectionIcon_ = p1.SectionIcon_;
		SectionNameKey_ = p1.SectionNameKey_;
		ChapterNameKey_ = p1.ChapterNameKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectGodDemonStoryInfo Clone()
	{
		return new ConfigDataTianDiCollectGodDemonStoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiCollectGodDemonStoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiCollectGodDemonStoryInfo p1)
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
		if (SectionIcon != p1.SectionIcon)
		{
			return false;
		}
		if (SectionNameKey != p1.SectionNameKey)
		{
			return false;
		}
		if (ChapterNameKey != p1.ChapterNameKey)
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
		if (SectionIcon.Length != 0)
		{
			num ^= SectionIcon.GetHashCode();
		}
		if (SectionNameKey.Length != 0)
		{
			num ^= SectionNameKey.GetHashCode();
		}
		if (ChapterNameKey.Length != 0)
		{
			num ^= ChapterNameKey.GetHashCode();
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
		if (SectionIcon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SectionIcon);
		}
		if (SectionNameKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SectionNameKey);
		}
		if (ChapterNameKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ChapterNameKey);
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
		if (SectionIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SectionIcon);
		}
		if (SectionNameKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SectionNameKey);
		}
		if (ChapterNameKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterNameKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiCollectGodDemonStoryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SectionIcon.Length != 0)
			{
				SectionIcon = p1.SectionIcon;
			}
			if (p1.SectionNameKey.Length != 0)
			{
				SectionNameKey = p1.SectionNameKey;
			}
			if (p1.ChapterNameKey.Length != 0)
			{
				ChapterNameKey = p1.ChapterNameKey;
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
				SectionIcon = string.Intern(p1.ReadString());
				break;
			case 34u:
				SectionNameKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				ChapterNameKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
