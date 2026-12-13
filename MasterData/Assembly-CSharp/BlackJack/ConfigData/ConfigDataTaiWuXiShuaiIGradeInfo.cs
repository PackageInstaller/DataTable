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

	public string GradeName => ConfigDataUtils._0024MGb(GradeNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIGradeInfo(ConfigDataTaiWuXiShuaiIGradeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DisplayColor_ = _1.DisplayColor_;
		GradeNameStrKey_ = _1.GradeNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIGradeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiIGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiIGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiIGradeInfo _1)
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
		if (DisplayColor != _1.DisplayColor)
		{
			return false;
		}
		if (GradeNameStrKey != _1.GradeNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (DisplayColor.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(DisplayColor);
		}
		if (GradeNameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(GradeNameStrKey);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiIGradeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.DisplayColor.Length != 0)
			{
				DisplayColor = _1.DisplayColor;
			}
			if (_1.GradeNameStrKey.Length != 0)
			{
				GradeNameStrKey = _1.GradeNameStrKey;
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
				DisplayColor = string.Intern(_1.ReadString());
				break;
			case 34u:
				GradeNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
