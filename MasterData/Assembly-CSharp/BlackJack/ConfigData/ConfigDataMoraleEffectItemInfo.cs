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

	public string DisplayInfo => ConfigDataUtils._0024kGb(DisplayInfoStrKey);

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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectItemInfo(ConfigDataMoraleEffectItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Point_ = _1.Point_;
		Condition_ = _1.Condition_;
		Point2_ = _1.Point2_;
		Condition2_ = _1.Condition2_;
		Icon_ = _1.Icon_;
		DisplayInfoStrKey_ = _1.DisplayInfoStrKey_;
		TitleStrKey_ = _1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectItemInfo Clone()
	{
		return new ConfigDataMoraleEffectItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoraleEffectItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoraleEffectItemInfo _1)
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
		if (Point != _1.Point)
		{
			return false;
		}
		if (Condition != _1.Condition)
		{
			return false;
		}
		if (Point2 != _1.Point2)
		{
			return false;
		}
		if (Condition2 != _1.Condition2)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (DisplayInfoStrKey != _1.DisplayInfoStrKey)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Point != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Point);
		}
		if (Condition != MoraleCondition.MoraleCondition_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Condition);
		}
		if (Point2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Point2);
		}
		if (Condition2 != MoraleCondition.MoraleCondition_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)Condition2);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (DisplayInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DisplayInfoStrKey);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(TitleStrKey);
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
	public void MergeFrom(ConfigDataMoraleEffectItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Point != 0)
			{
				Point = _1.Point;
			}
			if (_1.Condition != MoraleCondition.MoraleCondition_None)
			{
				Condition = _1.Condition;
			}
			if (_1.Point2 != 0)
			{
				Point2 = _1.Point2;
			}
			if (_1.Condition2 != MoraleCondition.MoraleCondition_None)
			{
				Condition2 = _1.Condition2;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.DisplayInfoStrKey.Length != 0)
			{
				DisplayInfoStrKey = _1.DisplayInfoStrKey;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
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
			case 24u:
				Point = _1.ReadInt32();
				break;
			case 32u:
				Condition_ = (MoraleCondition)_1.ReadEnum();
				break;
			case 40u:
				Point2 = _1.ReadInt32();
				break;
			case 48u:
				Condition2_ = (MoraleCondition)_1.ReadEnum();
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				DisplayInfoStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
