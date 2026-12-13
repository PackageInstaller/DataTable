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
	public ServerCreateTimeSettleDownNtf(ServerCreateTimeSettleDownNtf _1)
		: this()
	{
		CreateTime_ = _1.CreateTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ServerCreateTimeSettleDownNtf Clone()
	{
		return new ServerCreateTimeSettleDownNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ServerCreateTimeSettleDownNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ServerCreateTimeSettleDownNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CreateTime != _1.CreateTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CreateTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(CreateTime);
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
	public void MergeFrom(ServerCreateTimeSettleDownNtf _1)
	{
		if (_1 != null)
		{
			if (_1.CreateTime != 0L)
			{
				CreateTime = _1.CreateTime;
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
				CreateTime = _1.ReadInt64();
			}
		}
	}
}
