using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMonthCard : IMessage<ProMonthCard>, IMessage, IEquatable<ProMonthCard>, IDeepCloneable<ProMonthCard>
{
	private static readonly MessageParser<ProMonthCard> _parser = new MessageParser<ProMonthCard>(() => new ProMonthCard());

	private UnknownFieldSet _unknownFields;

	public const int MonthCardIdFieldNumber = 1;

	private int MonthCardId_;

	public const int ExpiredTimeFieldNumber = 2;

	private long ExpiredTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMonthCard> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(181);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MonthCardId
	{
		get
		{
			return MonthCardId_;
		}
		set
		{
			MonthCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpiredTime
	{
		get
		{
			return ExpiredTime_;
		}
		set
		{
			ExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMonthCard()
	{
	}

	[DebuggerNonUserCode]
	public ProMonthCard(ProMonthCard p1)
		: this()
	{
		MonthCardId_ = p1.MonthCardId_;
		ExpiredTime_ = p1.ExpiredTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMonthCard Clone()
	{
		return new ProMonthCard(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMonthCard);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMonthCard p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MonthCardId != p1.MonthCardId)
		{
			return false;
		}
		if (ExpiredTime != p1.ExpiredTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MonthCardId != 0)
		{
			num ^= MonthCardId.GetHashCode();
		}
		if (ExpiredTime != 0L)
		{
			num ^= ExpiredTime.GetHashCode();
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
		if (MonthCardId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MonthCardId);
		}
		if (ExpiredTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(ExpiredTime);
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
		if (MonthCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonthCardId);
		}
		if (ExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiredTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMonthCard p1)
	{
		if (p1 != null)
		{
			if (p1.MonthCardId != 0)
			{
				MonthCardId = p1.MonthCardId;
			}
			if (p1.ExpiredTime != 0L)
			{
				ExpiredTime = p1.ExpiredTime;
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
			case 8u:
				MonthCardId = p1.ReadInt32();
				break;
			case 16u:
				ExpiredTime = p1.ReadInt64();
				break;
			}
		}
	}
}
