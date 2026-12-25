using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldRunStartAck : IMessage<MajorBattleFieldRunStartAck>, IMessage, IEquatable<MajorBattleFieldRunStartAck>, IDeepCloneable<MajorBattleFieldRunStartAck>
{
	private static readonly MessageParser<MajorBattleFieldRunStartAck> _parser = new MessageParser<MajorBattleFieldRunStartAck>(() => new MajorBattleFieldRunStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int CommanderCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CommanderCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CommanderCharIds_ = new RepeatedField<int>();

	public const int DeputyCharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DeputyCharIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> DeputyCharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldRunStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(9);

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
	public RepeatedField<int> CommanderCharIds => CommanderCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DeputyCharIds => DeputyCharIds_;

	[DebuggerNonUserCode]
	public MajorBattleFieldRunStartAck()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldRunStartAck(MajorBattleFieldRunStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		CommanderCharIds_ = p1.CommanderCharIds_.Clone();
		DeputyCharIds_ = p1.DeputyCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldRunStartAck Clone()
	{
		return new MajorBattleFieldRunStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldRunStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldRunStartAck p1)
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
		if (!CommanderCharIds_.Equals(p1.CommanderCharIds_))
		{
			return false;
		}
		if (!DeputyCharIds_.Equals(p1.DeputyCharIds_))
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
		num ^= CommanderCharIds_.GetHashCode();
		num ^= DeputyCharIds_.GetHashCode();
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
		CommanderCharIds_.WriteTo(p1, _repeated_CommanderCharIds_codec);
		DeputyCharIds_.WriteTo(p1, _repeated_DeputyCharIds_codec);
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
		num += CommanderCharIds_.CalculateSize(_repeated_CommanderCharIds_codec);
		num += DeputyCharIds_.CalculateSize(_repeated_DeputyCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldRunStartAck p1)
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
			CommanderCharIds_.Add(p1.CommanderCharIds_);
			DeputyCharIds_.Add(p1.DeputyCharIds_);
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
			case 26u:
				CommanderCharIds_.AddEntriesFrom(p1, _repeated_CommanderCharIds_codec);
				break;
			case 32u:
			case 34u:
				DeputyCharIds_.AddEntriesFrom(p1, _repeated_DeputyCharIds_codec);
				break;
			}
		}
	}
}
