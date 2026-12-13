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
	public SimulationGameUpgradeTechAck(SimulationGameUpgradeTechAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		TechId_ = _1.TechId_;
		NewLevel_ = _1.NewLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameUpgradeTechAck Clone()
	{
		return new SimulationGameUpgradeTechAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SimulationGameUpgradeTechAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameUpgradeTechAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (TechId != _1.TechId)
		{
			return false;
		}
		if (NewLevel != _1.NewLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (TechId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TechId);
		}
		if (NewLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NewLevel);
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
	public void MergeFrom(SimulationGameUpgradeTechAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.TechId != 0)
			{
				TechId = _1.TechId;
			}
			if (_1.NewLevel != 0)
			{
				NewLevel = _1.NewLevel;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				TechId = _1.ReadInt32();
				break;
			case 32u:
				NewLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
