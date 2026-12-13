using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetHomeTravelNoteFullCollectionRewardReq : IMessage<GetHomeTravelNoteFullCollectionRewardReq>, IMessage, IEquatable<GetHomeTravelNoteFullCollectionRewardReq>, IDeepCloneable<GetHomeTravelNoteFullCollectionRewardReq>
{
	private static readonly MessageParser<GetHomeTravelNoteFullCollectionRewardReq> _parser = new MessageParser<GetHomeTravelNoteFullCollectionRewardReq>(() => new GetHomeTravelNoteFullCollectionRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int NoteIdFieldNumber = 1;

	private int NoteId_;

	[DebuggerNonUserCode]
	public static MessageParser<GetHomeTravelNoteFullCollectionRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int NoteId
	{
		get
		{
			return NoteId_;
		}
		set
		{
			NoteId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetHomeTravelNoteFullCollectionRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GetHomeTravelNoteFullCollectionRewardReq(GetHomeTravelNoteFullCollectionRewardReq _1)
		: this()
	{
		NoteId_ = _1.NoteId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetHomeTravelNoteFullCollectionRewardReq Clone()
	{
		return new GetHomeTravelNoteFullCollectionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetHomeTravelNoteFullCollectionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetHomeTravelNoteFullCollectionRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (NoteId != _1.NoteId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NoteId != 0)
		{
			num ^= NoteId.GetHashCode();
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
		if (NoteId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(NoteId);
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
		if (NoteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoteId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetHomeTravelNoteFullCollectionRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.NoteId != 0)
			{
				NoteId = _1.NoteId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				NoteId = _1.ReadInt32();
			}
		}
	}
}
