using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaAchieveTagInfo : IMessage<ConfigDataPeakArenaAchieveTagInfo>, IMessage, IEquatable<ConfigDataPeakArenaAchieveTagInfo>, IDeepCloneable<ConfigDataPeakArenaAchieveTagInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaAchieveTagInfo> _parser = new MessageParser<ConfigDataPeakArenaAchieveTagInfo>(() => new ConfigDataPeakArenaAchieveTagInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TagImageFieldNumber = 3;

	private string TagImage_ = "";

	public const int OutlineColorFieldNumber = 4;

	private string OutlineColor_ = "";

	public const int TagContentStrKeyFieldNumber = 5;

	private string TagContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaAchieveTagInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaAchieveTagInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string TagImage
	{
		get
		{
			return TagImage_;
		}
		set
		{
			TagImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OutlineColor
	{
		get
		{
			return OutlineColor_;
		}
		set
		{
			OutlineColor_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TagContentStrKey
	{
		get
		{
			return TagContentStrKey_;
		}
		set
		{
			TagContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TagContent => ConfigDataUtils._0024Shb(TagContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveTagInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveTagInfo(ConfigDataPeakArenaAchieveTagInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TagImage_ = p1.TagImage_;
		OutlineColor_ = p1.OutlineColor_;
		TagContentStrKey_ = p1.TagContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaAchieveTagInfo Clone()
	{
		return new ConfigDataPeakArenaAchieveTagInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaAchieveTagInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaAchieveTagInfo p1)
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
		if (TagImage != p1.TagImage)
		{
			return false;
		}
		if (OutlineColor != p1.OutlineColor)
		{
			return false;
		}
		if (TagContentStrKey != p1.TagContentStrKey)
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
		if (TagImage.Length != 0)
		{
			num ^= TagImage.GetHashCode();
		}
		if (OutlineColor.Length != 0)
		{
			num ^= OutlineColor.GetHashCode();
		}
		if (TagContentStrKey.Length != 0)
		{
			num ^= TagContentStrKey.GetHashCode();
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
		if (TagImage.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(TagImage);
		}
		if (OutlineColor.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(OutlineColor);
		}
		if (TagContentStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(TagContentStrKey);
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
		if (TagImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TagImage);
		}
		if (OutlineColor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OutlineColor);
		}
		if (TagContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TagContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaAchieveTagInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TagImage.Length != 0)
			{
				TagImage = p1.TagImage;
			}
			if (p1.OutlineColor.Length != 0)
			{
				OutlineColor = p1.OutlineColor;
			}
			if (p1.TagContentStrKey.Length != 0)
			{
				TagContentStrKey = p1.TagContentStrKey;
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
				TagImage = string.Intern(p1.ReadString());
				break;
			case 34u:
				OutlineColor = string.Intern(p1.ReadString());
				break;
			case 42u:
				TagContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
