using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiIGradeInfo : IMessage<ConfigDataTaiWuXiShuaiIGradeInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiIGradeInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiIGradeInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiIGradeInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiIGradeInfo>(() => new ConfigDataTaiWuXiShuaiIGradeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DisplayColorFieldNumber = 3;

	private string DisplayColor_ = "";

	public const int GradeNameStrKeyFieldNumber = 4;

	private string GradeNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiIGradeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiIGradeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DisplayColor
	{
		get
		{
			return DisplayColor_;
		}
		set
		{
			DisplayColor_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GradeNameStrKey
	{
		get
		{
			return GradeNameStrKey_;
		}
		set
		{
			GradeNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GradeName => ConfigDataUtils._0024Shb(GradeNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIGradeInfo(ConfigDataTaiWuXiShuaiIGradeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DisplayColor_ = p1.DisplayColor_;
		GradeNameStrKey_ = p1.GradeNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIGradeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiIGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiIGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiIGradeInfo p1)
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
		if (DisplayColor != p1.DisplayColor)
		{
			return false;
		}
		if (GradeNameStrKey != p1.GradeNameStrKey)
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
		if (DisplayColor.Length != 0)
		{
			num ^= DisplayColor.GetHashCode();
		}
		if (GradeNameStrKey.Length != 0)
		{
			num ^= GradeNameStrKey.GetHashCode();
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
		if (DisplayColor.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(DisplayColor);
		}
		if (GradeNameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(GradeNameStrKey);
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
		if (DisplayColor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DisplayColor);
		}
		if (GradeNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GradeNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiIGradeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DisplayColor.Length != 0)
			{
				DisplayColor = p1.DisplayColor;
			}
			if (p1.GradeNameStrKey.Length != 0)
			{
				GradeNameStrKey = p1.GradeNameStrKey;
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
				DisplayColor = string.Intern(p1.ReadString());
				break;
			case 34u:
				GradeNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
