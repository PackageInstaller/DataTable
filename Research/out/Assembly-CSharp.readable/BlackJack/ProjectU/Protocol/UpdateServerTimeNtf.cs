using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UpdateServerTimeNtf : IMessage<UpdateServerTimeNtf>, IMessage, IEquatable<UpdateServerTimeNtf>, IDeepCloneable<UpdateServerTimeNtf>
{
	private static readonly MessageParser<UpdateServerTimeNtf> _parser = new MessageParser<UpdateServerTimeNtf>(() => new UpdateServerTimeNtf());

	private UnknownFieldSet _unknownFields;

	public const int ServerTimeFieldNumber = 1;

	private long ServerTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UpdateServerTimeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long ServerTime
	{
		get
		{
			return ServerTime_;
		}
		set
		{
			ServerTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UpdateServerTimeNtf()
	{
	}

	[DebuggerNonUserCode]
	public UpdateServerTimeNtf(UpdateServerTimeNtf p1)
		: this()
	{
		ServerTime_ = p1.ServerTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UpdateServerTimeNtf Clone()
	{
		return new UpdateServerTimeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UpdateServerTimeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(UpdateServerTimeNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ServerTime != p1.ServerTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ServerTime != 0L)
		{
			num ^= ServerTime.GetHashCode();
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
		if (ServerTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(ServerTime);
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
		if (ServerTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UpdateServerTimeNtf p1)
	{
		if (p1 != null)
		{
			if (p1.ServerTime != 0L)
			{
				ServerTime = p1.ServerTime;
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
				ServerTime = p1.ReadInt64();
			}
		}
	}
}
