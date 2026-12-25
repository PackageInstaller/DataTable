using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DustOfTimeRecycleCharacterFragmentsReq : IMessage<DustOfTimeRecycleCharacterFragmentsReq>, IMessage, IEquatable<DustOfTimeRecycleCharacterFragmentsReq>, IDeepCloneable<DustOfTimeRecycleCharacterFragmentsReq>
{
	private static readonly MessageParser<DustOfTimeRecycleCharacterFragmentsReq> _parser = new MessageParser<DustOfTimeRecycleCharacterFragmentsReq>(() => new DustOfTimeRecycleCharacterFragmentsReq());

	private UnknownFieldSet _unknownFields;

	public const int FragmentIdFieldNumber = 1;

	private int FragmentId_;

	public const int BatchCountFieldNumber = 2;

	private int BatchCount_;

	[DebuggerNonUserCode]
	public static MessageParser<DustOfTimeRecycleCharacterFragmentsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FragmentId
	{
		get
		{
			return FragmentId_;
		}
		set
		{
			FragmentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BatchCount
	{
		get
		{
			return BatchCount_;
		}
		set
		{
			BatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DustOfTimeRecycleCharacterFragmentsReq()
	{
	}

	[DebuggerNonUserCode]
	public DustOfTimeRecycleCharacterFragmentsReq(DustOfTimeRecycleCharacterFragmentsReq p1)
		: this()
	{
		FragmentId_ = p1.FragmentId_;
		BatchCount_ = p1.BatchCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DustOfTimeRecycleCharacterFragmentsReq Clone()
	{
		return new DustOfTimeRecycleCharacterFragmentsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DustOfTimeRecycleCharacterFragmentsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DustOfTimeRecycleCharacterFragmentsReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FragmentId != p1.FragmentId)
		{
			return false;
		}
		if (BatchCount != p1.BatchCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FragmentId != 0)
		{
			num ^= FragmentId.GetHashCode();
		}
		if (BatchCount != 0)
		{
			num ^= BatchCount.GetHashCode();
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
		if (FragmentId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FragmentId);
		}
		if (BatchCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BatchCount);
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
		if (FragmentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FragmentId);
		}
		if (BatchCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BatchCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DustOfTimeRecycleCharacterFragmentsReq p1)
	{
		if (p1 != null)
		{
			if (p1.FragmentId != 0)
			{
				FragmentId = p1.FragmentId;
			}
			if (p1.BatchCount != 0)
			{
				BatchCount = p1.BatchCount;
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
				FragmentId = p1.ReadInt32();
				break;
			case 16u:
				BatchCount = p1.ReadInt32();
				break;
			}
		}
	}
}
