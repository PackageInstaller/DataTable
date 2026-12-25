using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameUpgradeTechReq : IMessage<SimulationGameUpgradeTechReq>, IMessage, IEquatable<SimulationGameUpgradeTechReq>, IDeepCloneable<SimulationGameUpgradeTechReq>
{
	private static readonly MessageParser<SimulationGameUpgradeTechReq> _parser = new MessageParser<SimulationGameUpgradeTechReq>(() => new SimulationGameUpgradeTechReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int TechIdFieldNumber = 2;

	private int TechId_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameUpgradeTechReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SimulationGameUpgradeTechReq()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameUpgradeTechReq(SimulationGameUpgradeTechReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		TechId_ = p1.TechId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameUpgradeTechReq Clone()
	{
		return new SimulationGameUpgradeTechReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameUpgradeTechReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameUpgradeTechReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (TechId != p1.TechId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (TechId != 0)
		{
			num ^= TechId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (TechId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TechId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (TechId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameUpgradeTechReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.TechId != 0)
			{
				TechId = p1.TechId;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				TechId = p1.ReadInt32();
				break;
			}
		}
	}
}
