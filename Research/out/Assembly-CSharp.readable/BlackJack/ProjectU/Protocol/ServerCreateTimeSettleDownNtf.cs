using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ServerCreateTimeSettleDownNtf : IMessage<ServerCreateTimeSettleDownNtf>, IMessage, IEquatable<ServerCreateTimeSettleDownNtf>, IDeepCloneable<ServerCreateTimeSettleDownNtf>
{
	private static readonly MessageParser<ServerCreateTimeSettleDownNtf> _parser = new MessageParser<ServerCreateTimeSettleDownNtf>(() => new ServerCreateTimeSettleDownNtf());

	private UnknownFieldSet _unknownFields;

	public const int CreateTimeFieldNumber = 1;

	private long CreateTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ServerCreateTimeSettleDownNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BasicReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long CreateTime
	{
		get
		{
			return CreateTime_;
		}
		set
		{
			CreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ServerCreateTimeSettleDownNtf()
	{
	}

	[DebuggerNonUserCode]
	public ServerCreateTimeSettleDownNtf(ServerCreateTimeSettleDownNtf p1)
		: this()
	{
		CreateTime_ = p1.CreateTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ServerCreateTimeSettleDownNtf Clone()
	{
		return new ServerCreateTimeSettleDownNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ServerCreateTimeSettleDownNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ServerCreateTimeSettleDownNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CreateTime != p1.CreateTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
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
		if (CreateTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(CreateTime);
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
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ServerCreateTimeSettleDownNtf p1)
	{
		if (p1 != null)
		{
			if (p1.CreateTime != 0L)
			{
				CreateTime = p1.CreateTime;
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
				CreateTime = p1.ReadInt64();
			}
		}
	}
}
