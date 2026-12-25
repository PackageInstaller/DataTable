using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameAssignActorReq : IMessage<SimulationGameAssignActorReq>, IMessage, IEquatable<SimulationGameAssignActorReq>, IDeepCloneable<SimulationGameAssignActorReq>
{
	private static readonly MessageParser<SimulationGameAssignActorReq> _parser = new MessageParser<SimulationGameAssignActorReq>(() => new SimulationGameAssignActorReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int TuneTitleIdFieldNumber = 2;

	private int TuneTitleId_;

	public const int ActorIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ActorIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ActorIds_ = new RepeatedField<int>();

	public const int AddOrRemoveFieldNumber = 4;

	private bool AddOrRemove_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameAssignActorReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int TuneTitleId
	{
		get
		{
			return TuneTitleId_;
		}
		set
		{
			TuneTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActorIds => ActorIds_;

	[DebuggerNonUserCode]
	public bool AddOrRemove
	{
		get
		{
			return AddOrRemove_;
		}
		set
		{
			AddOrRemove_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SimulationGameAssignActorReq()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameAssignActorReq(SimulationGameAssignActorReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		TuneTitleId_ = p1.TuneTitleId_;
		ActorIds_ = p1.ActorIds_.Clone();
		AddOrRemove_ = p1.AddOrRemove_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameAssignActorReq Clone()
	{
		return new SimulationGameAssignActorReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameAssignActorReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameAssignActorReq p1)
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
		if (TuneTitleId != p1.TuneTitleId)
		{
			return false;
		}
		if (!ActorIds_.Equals(p1.ActorIds_))
		{
			return false;
		}
		if (AddOrRemove != p1.AddOrRemove)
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
		if (TuneTitleId != 0)
		{
			num ^= TuneTitleId.GetHashCode();
		}
		num ^= ActorIds_.GetHashCode();
		if (AddOrRemove)
		{
			num ^= AddOrRemove.GetHashCode();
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
		if (TuneTitleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TuneTitleId);
		}
		ActorIds_.WriteTo(p1, _repeated_ActorIds_codec);
		if (AddOrRemove)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(AddOrRemove);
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
		if (TuneTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TuneTitleId);
		}
		num += ActorIds_.CalculateSize(_repeated_ActorIds_codec);
		if (AddOrRemove)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameAssignActorReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.TuneTitleId != 0)
			{
				TuneTitleId = p1.TuneTitleId;
			}
			ActorIds_.Add(p1.ActorIds_);
			if (p1.AddOrRemove)
			{
				AddOrRemove = p1.AddOrRemove;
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
				TuneTitleId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ActorIds_.AddEntriesFrom(p1, _repeated_ActorIds_codec);
				break;
			case 32u:
				AddOrRemove = p1.ReadBool();
				break;
			}
		}
	}
}
