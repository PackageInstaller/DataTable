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
	public SkinShowProgressPointChangeNtf(SkinShowProgressPointChangeNtf p1)
		: this()
	{
		Point_ = p1.Point_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SkinShowProgressPointChangeNtf Clone()
	{
		return new SkinShowProgressPointChangeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SkinShowProgressPointChangeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SkinShowProgressPointChangeNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Point != p1.Point)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Point != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(Point);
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
	public void MergeFrom(SkinShowProgressPointChangeNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Point != 0L)
			{
				Point = p1.Point;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Point = p1.ReadInt64();
			}
		}
	}
}
