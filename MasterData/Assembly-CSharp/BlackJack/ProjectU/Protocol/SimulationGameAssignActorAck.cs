using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameAssignActorAck : IMessage<SimulationGameAssignActorAck>, IMessage, IEquatable<SimulationGameAssignActorAck>, IDeepCloneable<SimulationGameAssignActorAck>
{
	private static readonly MessageParser<SimulationGameAssignActorAck> _parser = new MessageParser<SimulationGameAssignActorAck>(() => new SimulationGameAssignActorAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int TuneTitleIdFieldNumber = 3;

	private int TuneTitleId_;

	public const int ActorIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ActorIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ActorIds_ = new RepeatedField<int>();

	public const int AddOrRemoveFieldNumber = 5;

	private bool AddOrRemove_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameAssignActorAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(3);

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
	public SimulationGameAssignActorAck()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameAssignActorAck(SimulationGameAssignActorAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		TuneTitleId_ = _1.TuneTitleId_;
		ActorIds_ = _1.ActorIds_.Clone();
		AddOrRemove_ = _1.AddOrRemove_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameAssignActorAck Clone()
	{
		return new SimulationGameAssignActorAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SimulationGameAssignActorAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameAssignActorAck _1)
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
		if (TuneTitleId != _1.TuneTitleId)
		{
			return false;
		}
		if (!ActorIds_.Equals(_1.ActorIds_))
		{
			return false;
		}
		if (AddOrRemove != _1.AddOrRemove)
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
		if (TuneTitleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TuneTitleId);
		}
		ActorIds_.WriteTo(_1, _repeated_ActorIds_codec);
		if (AddOrRemove)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(AddOrRemove);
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
	public void MergeFrom(SimulationGameAssignActorAck _1)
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
			if (_1.TuneTitleId != 0)
			{
				TuneTitleId = _1.TuneTitleId;
			}
			ActorIds_.Add(_1.ActorIds_);
			if (_1.AddOrRemove)
			{
				AddOrRemove = _1.AddOrRemove;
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
				TuneTitleId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ActorIds_.AddEntriesFrom(_1, _repeated_ActorIds_codec);
				break;
			case 40u:
				AddOrRemove = _1.ReadBool();
				break;
			}
		}
	}
}
