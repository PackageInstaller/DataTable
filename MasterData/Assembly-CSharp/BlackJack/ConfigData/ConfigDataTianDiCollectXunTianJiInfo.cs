using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiCollectXunTianJiInfo : IMessage<ConfigDataTianDiCollectXunTianJiInfo>, IMessage, IEquatable<ConfigDataTianDiCollectXunTianJiInfo>, IDeepCloneable<ConfigDataTianDiCollectXunTianJiInfo>
{
	private static readonly MessageParser<ConfigDataTianDiCollectXunTianJiInfo> _parser = new MessageParser<ConfigDataTianDiCollectXunTianJiInfo>(() => new ConfigDataTianDiCollectXunTianJiInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SectionIconFieldNumber = 3;

	private string SectionIcon_ = "";

	public const int SectionFrameImageFieldNumber = 4;

	private string SectionFrameImage_ = "";

	public const int ChapterNameColorFieldNumber = 5;

	private string ChapterNameColor_ = "";

	public const int SectionNameKeyFieldNumber = 6;

	private string SectionNameKey_ = "";

	public const int ChapterNameKeyFieldNumber = 7;

	private string ChapterNameKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiCollectXunTianJiInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiCollectXunTianJiInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SectionFrameImage
	{
		get
		{
			return SectionFrameImage_;
		}
		set
		{
			SectionFrameImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChapterNameColor
	{
		get
		{
			return ChapterNameColor_;
		}
		set
		{
			ChapterNameColor_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataTianDiCollectXunTianJiInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectXunTianJiInfo(ConfigDataTianDiCollectXunTianJiInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SectionIcon_ = p1.SectionIcon_;
		SectionFrameImage_ = p1.SectionFrameImage_;
		ChapterNameColor_ = p1.ChapterNameColor_;
		SectionNameKey_ = p1.SectionNameKey_;
		ChapterNameKey_ = p1.ChapterNameKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiCollectXunTianJiInfo Clone()
	{
		return new ConfigDataTianDiCollectXunTianJiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiCollectXunTianJiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiCollectXunTianJiInfo p1)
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
		if (SectionFrameImage != p1.SectionFrameImage)
		{
			return false;
		}
		if (ChapterNameColor != p1.ChapterNameColor)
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
		if (SectionFrameImage.Length != 0)
		{
			num ^= SectionFrameImage.GetHashCode();
		}
		if (ChapterNameColor.Length != 0)
		{
			num ^= ChapterNameColor.GetHashCode();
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
		if (SectionFrameImage.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SectionFrameImage);
		}
		if (ChapterNameColor.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ChapterNameColor);
		}
		if (SectionNameKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SectionNameKey);
		}
		if (ChapterNameKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
		if (SectionFrameImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SectionFrameImage);
		}
		if (ChapterNameColor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterNameColor);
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
	public void MergeFrom(ConfigDataTianDiCollectXunTianJiInfo p1)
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
			if (p1.SectionFrameImage.Length != 0)
			{
				SectionFrameImage = p1.SectionFrameImage;
			}
			if (p1.ChapterNameColor.Length != 0)
			{
				ChapterNameColor = p1.ChapterNameColor;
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
				SectionFrameImage = string.Intern(p1.ReadString());
				break;
			case 42u:
				ChapterNameColor = string.Intern(p1.ReadString());
				break;
			case 50u:
				SectionNameKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				ChapterNameKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
