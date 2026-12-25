using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameUpgradeTechAck : IMessage<SimulationGameUpgradeTechAck>, IMessage, IEquatable<SimulationGameUpgradeTechAck>, IDeepCloneable<SimulationGameUpgradeTechAck>
{
	private static readonly MessageParser<SimulationGameUpgradeTechAck> _parser = new MessageParser<SimulationGameUpgradeTechAck>(() => new SimulationGameUpgradeTechAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int TechIdFieldNumber = 3;

	private int TechId_;

	public const int NewLevelFieldNumber = 4;

	private int NewLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameUpgradeTechAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(7);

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
	public int TechId
	{
		get
		{
			return TechId_;
		}
		set
		{
			TechId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewLevel
	{
		get
		{
			return NewLevel_;
		}
		set
		{
			NewLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SimulationGameUpgradeTechAck()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameUpgradeTechAck(SimulationGameUpgradeTechAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		TechId_ = p1.TechId_;
		NewLevel_ = p1.NewLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameUpgradeTechAck Clone()
	{
		return new SimulationGameUpgradeTechAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameUpgradeTechAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameUpgradeTechAck p1)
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
		if (TechId != p1.TechId)
		{
			return false;
		}
		if (NewLevel != p1.NewLevel)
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
		if (TechId != 0)
		{
			num ^= TechId.GetHashCode();
		}
		if (NewLevel != 0)
		{
			num ^= NewLevel.GetHashCode();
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
		if (TechId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TechId);
		}
		if (NewLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NewLevel);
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
		if (TechId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechId);
		}
		if (NewLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameUpgradeTechAck p1)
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
			if (p1.TechId != 0)
			{
				TechId = p1.TechId;
			}
			if (p1.NewLevel != 0)
			{
				NewLevel = p1.NewLevel;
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
				TechId = p1.ReadInt32();
				break;
			case 32u:
				NewLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
