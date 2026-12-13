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
	public ProTianDiJourneyMilestoneOfColloect(ProTianDiJourneyMilestoneOfColloect _1)
		: this()
	{
		CollectCount_ = _1.CollectCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfColloect Clone()
	{
		return new ProTianDiJourneyMilestoneOfColloect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneOfColloect);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfColloect _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CollectCount != _1.CollectCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CollectCount != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CollectCount);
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
	public void MergeFrom(ProTianDiJourneyMilestoneOfColloect _1)
	{
		if (_1 != null)
		{
			if (_1.CollectCount != 0)
			{
				CollectCount = _1.CollectCount;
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
				CollectCount = _1.ReadInt32();
			}
		}
	}
}
