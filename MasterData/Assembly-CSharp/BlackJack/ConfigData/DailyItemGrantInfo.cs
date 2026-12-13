using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DailyItemGrantInfo : IMessage<DailyItemGrantInfo>, IMessage, IEquatable<DailyItemGrantInfo>, IDeepCloneable<DailyItemGrantInfo>
{
	private static readonly MessageParser<DailyItemGrantInfo> _parser = new MessageParser<DailyItemGrantInfo>(() => new DailyItemGrantInfo());

	private UnknownFieldSet _unknownFields;

	public const int TimePointFieldNumber = 1;

	private int TimePoint_;

	public const int YaoChenFieldNumber = 2;

	private int YaoChen_;

	[DebuggerNonUserCode]
	public static MessageParser<DailyItemGrantInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(72);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TimePoint
	{
		get
		{
			return TimePoint_;
		}
		set
		{
			TimePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int YaoChen
	{
		get
		{
			return YaoChen_;
		}
		set
		{
			YaoChen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DailyItemGrantInfo()
	{
	}

	[DebuggerNonUserCode]
	public DailyItemGrantInfo(DailyItemGrantInfo _1)
		: this()
	{
		TimePoint_ = _1.TimePoint_;
		YaoChen_ = _1.YaoChen_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DailyItemGrantInfo Clone()
	{
		return new DailyItemGrantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DailyItemGrantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(DailyItemGrantInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TimePoint != _1.TimePoint)
		{
			return false;
		}
		if (YaoChen != _1.YaoChen)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TimePoint != 0)
		{
			num ^= TimePoint.GetHashCode();
		}
		if (YaoChen != 0)
		{
			num ^= YaoChen.GetHashCode();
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
		if (TimePoint != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TimePoint);
		}
		if (YaoChen != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(YaoChen);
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
		if (TimePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimePoint);
		}
		if (YaoChen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YaoChen);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DailyItemGrantInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TimePoint != 0)
			{
				TimePoint = _1.TimePoint;
			}
			if (_1.YaoChen != 0)
			{
				YaoChen = _1.YaoChen;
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
			case 8u:
				TimePoint = _1.ReadInt32();
				break;
			case 16u:
				YaoChen = _1.ReadInt32();
				break;
			}
		}
	}
}
