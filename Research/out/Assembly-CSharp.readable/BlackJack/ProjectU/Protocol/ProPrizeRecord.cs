using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPrizeRecord : IMessage<ProPrizeRecord>, IMessage, IEquatable<ProPrizeRecord>, IDeepCloneable<ProPrizeRecord>
{
	private static readonly MessageParser<ProPrizeRecord> _parser = new MessageParser<ProPrizeRecord>(() => new ProPrizeRecord());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int GetTimeFieldNumber = 2;

	private long GetTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPrizeRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(317);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GetTime
	{
		get
		{
			return GetTime_;
		}
		set
		{
			GetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPrizeRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProPrizeRecord(ProPrizeRecord p1)
		: this()
	{
		Id_ = p1.Id_;
		GetTime_ = p1.GetTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPrizeRecord Clone()
	{
		return new ProPrizeRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPrizeRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPrizeRecord p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (GetTime != p1.GetTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (GetTime != 0L)
		{
			num ^= GetTime.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (GetTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(GetTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (GetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GetTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPrizeRecord p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.GetTime != 0L)
			{
				GetTime = p1.GetTime;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				GetTime = p1.ReadInt64();
				break;
			}
		}
	}
}
