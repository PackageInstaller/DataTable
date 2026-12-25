using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ManualUnlockCardPoolReq : IMessage<ManualUnlockCardPoolReq>, IMessage, IEquatable<ManualUnlockCardPoolReq>, IDeepCloneable<ManualUnlockCardPoolReq>
{
	private static readonly MessageParser<ManualUnlockCardPoolReq> _parser = new MessageParser<ManualUnlockCardPoolReq>(() => new ManualUnlockCardPoolReq());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	[DebuggerNonUserCode]
	public static MessageParser<ManualUnlockCardPoolReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ManualUnlockCardPoolReq()
	{
	}

	[DebuggerNonUserCode]
	public ManualUnlockCardPoolReq(ManualUnlockCardPoolReq p1)
		: this()
	{
		PoolId_ = p1.PoolId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ManualUnlockCardPoolReq Clone()
	{
		return new ManualUnlockCardPoolReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ManualUnlockCardPoolReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ManualUnlockCardPoolReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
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
		if (PoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PoolId);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ManualUnlockCardPoolReq p1)
	{
		if (p1 != null)
		{
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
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
				PoolId = p1.ReadInt32();
			}
		}
	}
}
