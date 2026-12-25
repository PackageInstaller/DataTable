using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneOfColloect : IMessage<ProTianDiJourneyMilestoneOfColloect>, IMessage, IEquatable<ProTianDiJourneyMilestoneOfColloect>, IDeepCloneable<ProTianDiJourneyMilestoneOfColloect>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneOfColloect> _parser = new MessageParser<ProTianDiJourneyMilestoneOfColloect>(() => new ProTianDiJourneyMilestoneOfColloect());

	private UnknownFieldSet _unknownFields;

	public const int CollectCountFieldNumber = 1;

	private int CollectCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneOfColloect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CollectCount
	{
		get
		{
			return CollectCount_;
		}
		set
		{
			CollectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfColloect()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfColloect(ProTianDiJourneyMilestoneOfColloect p1)
		: this()
	{
		CollectCount_ = p1.CollectCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfColloect Clone()
	{
		return new ProTianDiJourneyMilestoneOfColloect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneOfColloect);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfColloect p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CollectCount != p1.CollectCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CollectCount != 0)
		{
			num ^= CollectCount.GetHashCode();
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
		if (CollectCount != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CollectCount);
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
		if (CollectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CollectCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneOfColloect p1)
	{
		if (p1 != null)
		{
			if (p1.CollectCount != 0)
			{
				CollectCount = p1.CollectCount;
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
				CollectCount = p1.ReadInt32();
			}
		}
	}
}
