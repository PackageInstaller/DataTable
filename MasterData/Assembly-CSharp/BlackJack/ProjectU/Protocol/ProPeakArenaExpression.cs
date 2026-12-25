using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaExpression : IMessage<ProPeakArenaExpression>, IMessage, IEquatable<ProPeakArenaExpression>, IDeepCloneable<ProPeakArenaExpression>
{
	private static readonly MessageParser<ProPeakArenaExpression> _parser = new MessageParser<ProPeakArenaExpression>(() => new ProPeakArenaExpression());

	private UnknownFieldSet _unknownFields;

	public const int SrcGameUserIdFieldNumber = 1;

	private string SrcGameUserId_ = "";

	public const int TgtGameUserIdFieldNumber = 2;

	private string TgtGameUserId_ = "";

	public const int ExpressionIdFieldNumber = 3;

	private int ExpressionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaExpression> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(231);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string SrcGameUserId
	{
		get
		{
			return SrcGameUserId_;
		}
		set
		{
			SrcGameUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public ProPeakArenaExpression()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaExpression(ProPeakArenaExpression p1)
		: this()
	{
		SrcGameUserId_ = p1.SrcGameUserId_;
		TgtGameUserId_ = p1.TgtGameUserId_;
		ExpressionId_ = p1.ExpressionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaExpression Clone()
	{
		return new ProPeakArenaExpression(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaExpression);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaExpression p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SrcGameUserId != p1.SrcGameUserId)
		{
			return false;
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
		if (SrcGameUserId.Length != 0)
		{
			num ^= SrcGameUserId.GetHashCode();
		}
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
		if (SrcGameUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(SrcGameUserId);
		}
		if (TgtGameUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(TgtGameUserId);
		}
		if (ExpressionId != 0)
		{
			p1.WriteRawTag(24);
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
		if (SrcGameUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SrcGameUserId);
		}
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
	public void MergeFrom(ProPeakArenaExpression p1)
	{
		if (p1 != null)
		{
			if (p1.SrcGameUserId.Length != 0)
			{
				SrcGameUserId = p1.SrcGameUserId;
			}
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
				SrcGameUserId = p1.ReadString();
				break;
			case 18u:
				TgtGameUserId = p1.ReadString();
				break;
			case 24u:
				ExpressionId = p1.ReadInt32();
				break;
			}
		}
	}
}
