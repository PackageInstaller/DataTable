using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFestiveHotSpringWayPoint : IMessage<ConfigDataFestiveHotSpringWayPoint>, IMessage, IEquatable<ConfigDataFestiveHotSpringWayPoint>, IDeepCloneable<ConfigDataFestiveHotSpringWayPoint>
{
	private static readonly MessageParser<ConfigDataFestiveHotSpringWayPoint> _parser = new MessageParser<ConfigDataFestiveHotSpringWayPoint>(() => new ConfigDataFestiveHotSpringWayPoint());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WayPointNameFieldNumber = 3;

	private string WayPointName_ = "";

	public const int IsSwimFieldNumber = 4;

	private bool IsSwim_;

	public const int DefaultAnimationFieldNumber = 5;

	private string DefaultAnimation_ = "";

	public const int NextWayPointFieldNumber = 6;

	private int NextWayPoint_;

	public const int IsStartFieldNumber = 7;

	private bool IsStart_;

	public const int IsEndFieldNumber = 8;

	private bool IsEnd_;

	public const int IsSpecialFieldNumber = 9;

	private bool IsSpecial_;

	public const int StayTimeFieldNumber = 10;

	private int StayTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFestiveHotSpringWayPoint> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFestiveHotSpringWayPointReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string WayPointName
	{
		get
		{
			return WayPointName_;
		}
		set
		{
			WayPointName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsSwim
	{
		get
		{
			return IsSwim_;
		}
		set
		{
			IsSwim_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DefaultAnimation
	{
		get
		{
			return DefaultAnimation_;
		}
		set
		{
			DefaultAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NextWayPoint
	{
		get
		{
			return NextWayPoint_;
		}
		set
		{
			NextWayPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsStart
	{
		get
		{
			return IsStart_;
		}
		set
		{
			IsStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEnd
	{
		get
		{
			return IsEnd_;
		}
		set
		{
			IsEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSpecial
	{
		get
		{
			return IsSpecial_;
		}
		set
		{
			IsSpecial_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StayTime
	{
		get
		{
			return StayTime_;
		}
		set
		{
			StayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringWayPoint()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringWayPoint(ConfigDataFestiveHotSpringWayPoint p1)
		: this()
	{
		ID_ = p1.ID_;
		WayPointName_ = p1.WayPointName_;
		IsSwim_ = p1.IsSwim_;
		DefaultAnimation_ = p1.DefaultAnimation_;
		NextWayPoint_ = p1.NextWayPoint_;
		IsStart_ = p1.IsStart_;
		IsEnd_ = p1.IsEnd_;
		IsSpecial_ = p1.IsSpecial_;
		StayTime_ = p1.StayTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringWayPoint Clone()
	{
		return new ConfigDataFestiveHotSpringWayPoint(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFestiveHotSpringWayPoint);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpringWayPoint p1)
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
		if (WayPointName != p1.WayPointName)
		{
			return false;
		}
		if (IsSwim != p1.IsSwim)
		{
			return false;
		}
		if (DefaultAnimation != p1.DefaultAnimation)
		{
			return false;
		}
		if (NextWayPoint != p1.NextWayPoint)
		{
			return false;
		}
		if (IsStart != p1.IsStart)
		{
			return false;
		}
		if (IsEnd != p1.IsEnd)
		{
			return false;
		}
		if (IsSpecial != p1.IsSpecial)
		{
			return false;
		}
		if (StayTime != p1.StayTime)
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
		if (WayPointName.Length != 0)
		{
			num ^= WayPointName.GetHashCode();
		}
		if (IsSwim)
		{
			num ^= IsSwim.GetHashCode();
		}
		if (DefaultAnimation.Length != 0)
		{
			num ^= DefaultAnimation.GetHashCode();
		}
		if (NextWayPoint != 0)
		{
			num ^= NextWayPoint.GetHashCode();
		}
		if (IsStart)
		{
			num ^= IsStart.GetHashCode();
		}
		if (IsEnd)
		{
			num ^= IsEnd.GetHashCode();
		}
		if (IsSpecial)
		{
			num ^= IsSpecial.GetHashCode();
		}
		if (StayTime != 0)
		{
			num ^= StayTime.GetHashCode();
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
		if (WayPointName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(WayPointName);
		}
		if (IsSwim)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsSwim);
		}
		if (DefaultAnimation.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DefaultAnimation);
		}
		if (NextWayPoint != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NextWayPoint);
		}
		if (IsStart)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsStart);
		}
		if (IsEnd)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsEnd);
		}
		if (IsSpecial)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsSpecial);
		}
		if (StayTime != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(StayTime);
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
		if (WayPointName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WayPointName);
		}
		if (IsSwim)
		{
			num += 2;
		}
		if (DefaultAnimation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefaultAnimation);
		}
		if (NextWayPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextWayPoint);
		}
		if (IsStart)
		{
			num += 2;
		}
		if (IsEnd)
		{
			num += 2;
		}
		if (IsSpecial)
		{
			num += 2;
		}
		if (StayTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StayTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFestiveHotSpringWayPoint p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.WayPointName.Length != 0)
			{
				WayPointName = p1.WayPointName;
			}
			if (p1.IsSwim)
			{
				IsSwim = p1.IsSwim;
			}
			if (p1.DefaultAnimation.Length != 0)
			{
				DefaultAnimation = p1.DefaultAnimation;
			}
			if (p1.NextWayPoint != 0)
			{
				NextWayPoint = p1.NextWayPoint;
			}
			if (p1.IsStart)
			{
				IsStart = p1.IsStart;
			}
			if (p1.IsEnd)
			{
				IsEnd = p1.IsEnd;
			}
			if (p1.IsSpecial)
			{
				IsSpecial = p1.IsSpecial;
			}
			if (p1.StayTime != 0)
			{
				StayTime = p1.StayTime;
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
				WayPointName = string.Intern(p1.ReadString());
				break;
			case 32u:
				IsSwim = p1.ReadBool();
				break;
			case 42u:
				DefaultAnimation = string.Intern(p1.ReadString());
				break;
			case 48u:
				NextWayPoint = p1.ReadInt32();
				break;
			case 56u:
				IsStart = p1.ReadBool();
				break;
			case 64u:
				IsEnd = p1.ReadBool();
				break;
			case 72u:
				IsSpecial = p1.ReadBool();
				break;
			case 80u:
				StayTime = p1.ReadInt32();
				break;
			}
		}
	}
}
