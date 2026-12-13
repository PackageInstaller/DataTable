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
	public ProPrizeRecord(ProPrizeRecord _1)
		: this()
	{
		Id_ = _1.Id_;
		GetTime_ = _1.GetTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPrizeRecord Clone()
	{
		return new ProPrizeRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPrizeRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPrizeRecord _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (GetTime != _1.GetTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (GetTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(GetTime);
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
	public void MergeFrom(ProPrizeRecord _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.GetTime != 0L)
			{
				GetTime = _1.GetTime;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 16u:
				GetTime = _1.ReadInt64();
				break;
			}
		}
	}
}
