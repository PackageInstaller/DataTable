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

	public string SectionName => ConfigDataUtils._0024kGb(SectionNameKey);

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

	public string ChapterName => ConfigDataUtils._0024kGb(ChapterNameKey);

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectGodDemonStoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectGodDemonStoryInfo(ConfigDataTianDiCollectGodDemonStoryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SectionIcon_ = _1.SectionIcon_;
		SectionNameKey_ = _1.SectionNameKey_;
		ChapterNameKey_ = _1.ChapterNameKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectGodDemonStoryInfo Clone()
	{
		return new ConfigDataTianDiCollectGodDemonStoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiCollectGodDemonStoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiCollectGodDemonStoryInfo _1)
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
		if (SectionIcon != _1.SectionIcon)
		{
			return false;
		}
		if (SectionNameKey != _1.SectionNameKey)
		{
			return false;
		}
		if (ChapterNameKey != _1.ChapterNameKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SectionIcon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SectionIcon);
		}
		if (SectionNameKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(SectionNameKey);
		}
		if (ChapterNameKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(ChapterNameKey);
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
	public void MergeFrom(ConfigDataTianDiCollectGodDemonStoryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SectionIcon.Length != 0)
			{
				SectionIcon = _1.SectionIcon;
			}
			if (_1.SectionNameKey.Length != 0)
			{
				SectionNameKey = _1.SectionNameKey;
			}
			if (_1.ChapterNameKey.Length != 0)
			{
				ChapterNameKey = _1.ChapterNameKey;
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
			case 26u:
				SectionIcon = string.Intern(_1.ReadString());
				break;
			case 34u:
				SectionNameKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				ChapterNameKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
