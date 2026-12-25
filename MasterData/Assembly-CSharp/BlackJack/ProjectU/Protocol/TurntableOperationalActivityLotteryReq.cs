using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TurntableOperationalActivityLotteryReq : IMessage<TurntableOperationalActivityLotteryReq>, IMessage, IEquatable<TurntableOperationalActivityLotteryReq>, IDeepCloneable<TurntableOperationalActivityLotteryReq>
{
	private static readonly MessageParser<TurntableOperationalActivityLotteryReq> _parser = new MessageParser<TurntableOperationalActivityLotteryReq>(() => new TurntableOperationalActivityLotteryReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<TurntableOperationalActivityLotteryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TurntableOperationalActivityLotteryReq()
	{
	}

	[DebuggerNonUserCode]
	public TurntableOperationalActivityLotteryReq(TurntableOperationalActivityLotteryReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TurntableOperationalActivityLotteryReq Clone()
	{
		return new TurntableOperationalActivityLotteryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TurntableOperationalActivityLotteryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TurntableOperationalActivityLotteryReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TurntableOperationalActivityLotteryReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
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
				ActivityId = p1.ReadInt32();
			}
		}
	}
}
