using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoraleEffectItemInfo : IMessage<ConfigDataMoraleEffectItemInfo>, IMessage, IEquatable<ConfigDataMoraleEffectItemInfo>, IDeepCloneable<ConfigDataMoraleEffectItemInfo>
{
	private static readonly MessageParser<ConfigDataMoraleEffectItemInfo> _parser = new MessageParser<ConfigDataMoraleEffectItemInfo>(() => new ConfigDataMoraleEffectItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PointFieldNumber = 3;

	private int Point_;

	public const int ConditionFieldNumber = 4;

	private MoraleCondition Condition_;

	public const int Point2FieldNumber = 5;

	private int Point2_;

	public const int Condition2FieldNumber = 6;

	private MoraleCondition Condition2_;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int DisplayInfoStrKeyFieldNumber = 8;

	private string DisplayInfoStrKey_ = "";

	public const int TitleStrKeyFieldNumber = 9;

	private string TitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoraleEffectItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoraleEffectItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Point
	{
		get
		{
			return Point_;
		}
		set
		{
			Point_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MoraleCondition Condition
	{
		get
		{
			return Condition_;
		}
		set
		{
			Condition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Point2
	{
		get
		{
			return Point2_;
		}
		set
		{
			Point2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MoraleCondition Condition2
	{
		get
		{
			return Condition2_;
		}
		set
		{
			Condition2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DisplayInfoStrKey
	{
		get
		{
			return DisplayInfoStrKey_;
		}
		set
		{
			DisplayInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DisplayInfo => ConfigDataUtils._0024Shb(DisplayInfoStrKey);

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectItemInfo(ConfigDataMoraleEffectItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Point_ = p1.Point_;
		Condition_ = p1.Condition_;
		Point2_ = p1.Point2_;
		Condition2_ = p1.Condition2_;
		Icon_ = p1.Icon_;
		DisplayInfoStrKey_ = p1.DisplayInfoStrKey_;
		TitleStrKey_ = p1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectItemInfo Clone()
	{
		return new ConfigDataMoraleEffectItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoraleEffectItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoraleEffectItemInfo p1)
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
		if (Point != p1.Point)
		{
			return false;
		}
		if (Condition != p1.Condition)
		{
			return false;
		}
		if (Point2 != p1.Point2)
		{
			return false;
		}
		if (Condition2 != p1.Condition2)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (DisplayInfoStrKey != p1.DisplayInfoStrKey)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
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
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (Condition != MoraleCondition.MoraleCondition_None)
		{
			num ^= Condition.GetHashCode();
		}
		if (Point2 != 0)
		{
			num ^= Point2.GetHashCode();
		}
		if (Condition2 != MoraleCondition.MoraleCondition_None)
		{
			num ^= Condition2.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			num ^= DisplayInfoStrKey.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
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
		if (Point != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Point);
		}
		if (Condition != MoraleCondition.MoraleCondition_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Condition);
		}
		if (Point2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Point2);
		}
		if (Condition2 != MoraleCondition.MoraleCondition_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)Condition2);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Icon);
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DisplayInfoStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(TitleStrKey);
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
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (Condition != MoraleCondition.MoraleCondition_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Condition);
		}
		if (Point2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point2);
		}
		if (Condition2 != MoraleCondition.MoraleCondition_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Condition2);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DisplayInfoStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoraleEffectItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Point != 0)
			{
				Point = p1.Point;
			}
			if (p1.Condition != MoraleCondition.MoraleCondition_None)
			{
				Condition = p1.Condition;
			}
			if (p1.Point2 != 0)
			{
				Point2 = p1.Point2;
			}
			if (p1.Condition2 != MoraleCondition.MoraleCondition_None)
			{
				Condition2 = p1.Condition2;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.DisplayInfoStrKey.Length != 0)
			{
				DisplayInfoStrKey = p1.DisplayInfoStrKey;
			}
			if (p1.TitleStrKey.Length != 0)
			{
				TitleStrKey = p1.TitleStrKey;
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
				Point = p1.ReadInt32();
				break;
			case 32u:
				Condition_ = (MoraleCondition)p1.ReadEnum();
				break;
			case 40u:
				Point2 = p1.ReadInt32();
				break;
			case 48u:
				Condition2_ = (MoraleCondition)p1.ReadEnum();
				break;
			case 58u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 66u:
				DisplayInfoStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
