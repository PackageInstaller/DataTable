using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameRecruitActorAck : IMessage<SimulationGameRecruitActorAck>, IMessage, IEquatable<SimulationGameRecruitActorAck>, IDeepCloneable<SimulationGameRecruitActorAck>
{
	private static readonly MessageParser<SimulationGameRecruitActorAck> _parser = new MessageParser<SimulationGameRecruitActorAck>(() => new SimulationGameRecruitActorAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int NewActorIdFieldNumber = 3;

	private int NewActorId_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameRecruitActorAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewActorId
	{
		get
		{
			return NewActorId_;
		}
		set
		{
			NewActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SimulationGameRecruitActorAck()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameRecruitActorAck(SimulationGameRecruitActorAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		NewActorId_ = p1.NewActorId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameRecruitActorAck Clone()
	{
		return new SimulationGameRecruitActorAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameRecruitActorAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameRecruitActorAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (NewActorId != p1.NewActorId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (NewActorId != 0)
		{
			num ^= NewActorId.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (NewActorId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NewActorId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (NewActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewActorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameRecruitActorAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.NewActorId != 0)
			{
				NewActorId = p1.NewActorId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				NewActorId = p1.ReadInt32();
				break;
			}
		}
	}
}
