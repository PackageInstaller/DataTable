using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class IpRange : IMessage<IpRange>, IMessage, IEquatable<IpRange>, IDeepCloneable<IpRange>
{
	private static readonly MessageParser<IpRange> _parser = new MessageParser<IpRange>(() => new IpRange());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private ulong id_;

	public const int IpStartFieldNumber = 2;

	private string ipStart_ = "";

	public const int IpEndFieldNumber = 3;

	private string ipEnd_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<IpRange> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IpStart
	{
		get
		{
			return ipStart_;
		}
		set
		{
			ipStart_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IpEnd
	{
		get
		{
			return ipEnd_;
		}
		set
		{
			ipEnd_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public IpRange()
	{
	}

	[DebuggerNonUserCode]
	public IpRange(IpRange other)
		: this()
	{
		id_ = other.id_;
		ipStart_ = other.ipStart_;
		ipEnd_ = other.ipEnd_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public IpRange Clone()
	{
		return new IpRange(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as IpRange);
	}

	[DebuggerNonUserCode]
	public bool Equals(IpRange other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (IpStart != other.IpStart)
		{
			return false;
		}
		if (IpEnd != other.IpEnd)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (IpStart.Length != 0)
		{
			num ^= IpStart.GetHashCode();
		}
		if (IpEnd.Length != 0)
		{
			num ^= IpEnd.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Id != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Id);
		}
		if (IpStart.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(IpStart);
		}
		if (IpEnd.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(IpEnd);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Id);
		}
		if (IpStart.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IpStart);
		}
		if (IpEnd.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IpEnd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IpRange other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.IpStart.Length != 0)
			{
				IpStart = other.IpStart;
			}
			if (other.IpEnd.Length != 0)
			{
				IpEnd = other.IpEnd;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Id = input.ReadUInt64();
				break;
			case 18u:
				IpStart = input.ReadString();
				break;
			case 26u:
				IpEnd = input.ReadString();
				break;
			}
		}
	}
}
