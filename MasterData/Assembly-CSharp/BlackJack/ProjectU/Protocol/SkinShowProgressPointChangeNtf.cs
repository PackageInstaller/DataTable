using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SkinShowProgressPointChangeNtf : IMessage<SkinShowProgressPointChangeNtf>, IMessage, IEquatable<SkinShowProgressPointChangeNtf>, IDeepCloneable<SkinShowProgressPointChangeNtf>
{
	private static readonly MessageParser<SkinShowProgressPointChangeNtf> _parser = new MessageParser<SkinShowProgressPointChangeNtf>(() => new SkinShowProgressPointChangeNtf());

	private UnknownFieldSet _unknownFields;

	public const int PointFieldNumber = 1;

	private long Point_;

	[DebuggerNonUserCode]
	public static MessageParser<SkinShowProgressPointChangeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long Point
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
	public SkinShowProgressPointChangeNtf()
	{
	}

	[DebuggerNonUserCode]
	public SkinShowProgressPointChangeNtf(SkinShowProgressPointChangeNtf _1)
		: this()
	{
		Point_ = _1.Point_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SkinShowProgressPointChangeNtf Clone()
	{
		return new SkinShowProgressPointChangeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SkinShowProgressPointChangeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SkinShowProgressPointChangeNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Point != _1.Point)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Point != 0L)
		{
			num ^= Point.GetHashCode();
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
		if (Point != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(Point);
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
		if (Point != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Point);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SkinShowProgressPointChangeNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Point != 0L)
			{
				Point = _1.Point;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Point = _1.ReadInt64();
			}
		}
	}
}
