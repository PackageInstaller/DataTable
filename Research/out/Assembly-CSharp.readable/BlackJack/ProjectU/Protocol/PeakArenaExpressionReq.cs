using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaExpressionReq : IMessage<PeakArenaExpressionReq>, IMessage, IEquatable<PeakArenaExpressionReq>, IDeepCloneable<PeakArenaExpressionReq>
{
	private static readonly MessageParser<PeakArenaExpressionReq> _parser = new MessageParser<PeakArenaExpressionReq>(() => new PeakArenaExpressionReq());

	private UnknownFieldSet _unknownFields;

	public const int TgtGameUserIdFieldNumber = 1;

	private string TgtGameUserId_ = "";

	public const int ExpressionIdFieldNumber = 2;

	private int ExpressionId_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaExpressionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string TgtGameUserId
	{
		get
		{
			return TgtGameUserId_;
		}
		set
		{
			TgtGameUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ExpressionId
	{
		get
		{
			return ExpressionId_;
		}
		set
		{
			ExpressionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionReq(PeakArenaExpressionReq p1)
		: this()
	{
		TgtGameUserId_ = p1.TgtGameUserId_;
		ExpressionId_ = p1.ExpressionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionReq Clone()
	{
		return new PeakArenaExpressionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaExpressionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaExpressionReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TgtGameUserId != p1.TgtGameUserId)
		{
			return false;
		}
		if (ExpressionId != p1.ExpressionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TgtGameUserId.Length != 0)
		{
			num ^= TgtGameUserId.GetHashCode();
		}
		if (ExpressionId != 0)
		{
			num ^= ExpressionId.GetHashCode();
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
		if (TgtGameUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(TgtGameUserId);
		}
		if (ExpressionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ExpressionId);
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
		if (TgtGameUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TgtGameUserId);
		}
		if (ExpressionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpressionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaExpressionReq p1)
	{
		if (p1 != null)
		{
			if (p1.TgtGameUserId.Length != 0)
			{
				TgtGameUserId = p1.TgtGameUserId;
			}
			if (p1.ExpressionId != 0)
			{
				ExpressionId = p1.ExpressionId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				TgtGameUserId = p1.ReadString();
				break;
			case 16u:
				ExpressionId = p1.ReadInt32();
				break;
			}
		}
	}
}
