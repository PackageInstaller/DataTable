using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public sealed class ServerDisconnectNtf : IMessage<ServerDisconnectNtf>, IMessage, IEquatable<ServerDisconnectNtf>, IDeepCloneable<ServerDisconnectNtf>
{
	private static readonly MessageParser<ServerDisconnectNtf> _parser = new MessageParser<ServerDisconnectNtf>(() => new ServerDisconnectNtf());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int ErrorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<ServerDisconnectNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginByAuthTokenAckReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return ErrorCode_;
		}
		set
		{
			ErrorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ServerDisconnectNtf()
	{
	}

	[DebuggerNonUserCode]
	public ServerDisconnectNtf(ServerDisconnectNtf p1)
		: this()
	{
		ErrorCode_ = p1.ErrorCode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ServerDisconnectNtf Clone()
	{
		return new ServerDisconnectNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ServerDisconnectNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ServerDisconnectNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ErrorCode != p1.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ErrorCode);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ServerDisconnectNtf p1)
	{
		if (p1 != null)
		{
			if (p1.ErrorCode != 0)
			{
				ErrorCode = p1.ErrorCode;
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
				ErrorCode = p1.ReadInt32();
			}
		}
	}
}
