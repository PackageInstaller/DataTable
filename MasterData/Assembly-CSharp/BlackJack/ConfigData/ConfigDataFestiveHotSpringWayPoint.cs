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
	public ConfigDataFestiveHotSpringWayPoint(ConfigDataFestiveHotSpringWayPoint _1)
		: this()
	{
		ID_ = _1.ID_;
		WayPointName_ = _1.WayPointName_;
		IsSwim_ = _1.IsSwim_;
		DefaultAnimation_ = _1.DefaultAnimation_;
		NextWayPoint_ = _1.NextWayPoint_;
		IsStart_ = _1.IsStart_;
		IsEnd_ = _1.IsEnd_;
		IsSpecial_ = _1.IsSpecial_;
		StayTime_ = _1.StayTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringWayPoint Clone()
	{
		return new ConfigDataFestiveHotSpringWayPoint(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFestiveHotSpringWayPoint);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpringWayPoint _1)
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
		if (WayPointName != _1.WayPointName)
		{
			return false;
		}
		if (IsSwim != _1.IsSwim)
		{
			return false;
		}
		if (DefaultAnimation != _1.DefaultAnimation)
		{
			return false;
		}
		if (NextWayPoint != _1.NextWayPoint)
		{
			return false;
		}
		if (IsStart != _1.IsStart)
		{
			return false;
		}
		if (IsEnd != _1.IsEnd)
		{
			return false;
		}
		if (IsSpecial != _1.IsSpecial)
		{
			return false;
		}
		if (StayTime != _1.StayTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (WayPointName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(WayPointName);
		}
		if (IsSwim)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSwim);
		}
		if (DefaultAnimation.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DefaultAnimation);
		}
		if (NextWayPoint != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NextWayPoint);
		}
		if (IsStart)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsStart);
		}
		if (IsEnd)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsEnd);
		}
		if (IsSpecial)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsSpecial);
		}
		if (StayTime != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(StayTime);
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
	public void MergeFrom(ConfigDataFestiveHotSpringWayPoint _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.WayPointName.Length != 0)
			{
				WayPointName = _1.WayPointName;
			}
			if (_1.IsSwim)
			{
				IsSwim = _1.IsSwim;
			}
			if (_1.DefaultAnimation.Length != 0)
			{
				DefaultAnimation = _1.DefaultAnimation;
			}
			if (_1.NextWayPoint != 0)
			{
				NextWayPoint = _1.NextWayPoint;
			}
			if (_1.IsStart)
			{
				IsStart = _1.IsStart;
			}
			if (_1.IsEnd)
			{
				IsEnd = _1.IsEnd;
			}
			if (_1.IsSpecial)
			{
				IsSpecial = _1.IsSpecial;
			}
			if (_1.StayTime != 0)
			{
				StayTime = _1.StayTime;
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
				WayPointName = string.Intern(_1.ReadString());
				break;
			case 32u:
				IsSwim = _1.ReadBool();
				break;
			case 42u:
				DefaultAnimation = string.Intern(_1.ReadString());
				break;
			case 48u:
				NextWayPoint = _1.ReadInt32();
				break;
			case 56u:
				IsStart = _1.ReadBool();
				break;
			case 64u:
				IsEnd = _1.ReadBool();
				break;
			case 72u:
				IsSpecial = _1.ReadBool();
				break;
			case 80u:
				StayTime = _1.ReadInt32();
				break;
			}
		}
	}
}
