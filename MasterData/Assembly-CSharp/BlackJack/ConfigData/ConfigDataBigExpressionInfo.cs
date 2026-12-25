using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBigExpressionInfo : IMessage<ConfigDataBigExpressionInfo>, IMessage, IEquatable<ConfigDataBigExpressionInfo>, IDeepCloneable<ConfigDataBigExpressionInfo>
{
	private static readonly MessageParser<ConfigDataBigExpressionInfo> _parser = new MessageParser<ConfigDataBigExpressionInfo>(() => new ConfigDataBigExpressionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int ExpressionPurposeTypeFieldNumber = 4;

	private ExpressionPurposeType ExpressionPurposeType_;

	public const int IconPathFieldNumber = 5;

	private string IconPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBigExpressionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBigExpressionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ExpressionPurposeType ExpressionPurposeType
	{
		get
		{
			return ExpressionPurposeType_;
		}
		set
		{
			ExpressionPurposeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IconPath
	{
		get
		{
			return IconPath_;
		}
		set
		{
			IconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBigExpressionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBigExpressionInfo(ConfigDataBigExpressionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		ExpressionPurposeType_ = p1.ExpressionPurposeType_;
		IconPath_ = p1.IconPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBigExpressionInfo Clone()
	{
		return new ConfigDataBigExpressionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBigExpressionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBigExpressionInfo p1)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (ExpressionPurposeType != p1.ExpressionPurposeType)
		{
			return false;
		}
		if (IconPath != p1.IconPath)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (ExpressionPurposeType != ExpressionPurposeType.ExpressionPurposeType_Unknow)
		{
			num ^= ExpressionPurposeType.GetHashCode();
		}
		if (IconPath.Length != 0)
		{
			num ^= IconPath.GetHashCode();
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
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (ExpressionPurposeType != ExpressionPurposeType.ExpressionPurposeType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ExpressionPurposeType);
		}
		if (IconPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(IconPath);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (ExpressionPurposeType != ExpressionPurposeType.ExpressionPurposeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ExpressionPurposeType);
		}
		if (IconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBigExpressionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
			}
			if (p1.ExpressionPurposeType != ExpressionPurposeType.ExpressionPurposeType_Unknow)
			{
				ExpressionPurposeType = p1.ExpressionPurposeType;
			}
			if (p1.IconPath.Length != 0)
			{
				IconPath = p1.IconPath;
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
				Group = p1.ReadInt32();
				break;
			case 32u:
				ExpressionPurposeType_ = (ExpressionPurposeType)p1.ReadEnum();
				break;
			case 42u:
				IconPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
