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
	public GetHomeTravelNoteFullCollectionRewardReq(GetHomeTravelNoteFullCollectionRewardReq p1)
		: this()
	{
		NoteId_ = p1.NoteId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetHomeTravelNoteFullCollectionRewardReq Clone()
	{
		return new GetHomeTravelNoteFullCollectionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetHomeTravelNoteFullCollectionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetHomeTravelNoteFullCollectionRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (NoteId != p1.NoteId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (NoteId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(NoteId);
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
	public void MergeFrom(GetHomeTravelNoteFullCollectionRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.NoteId != 0)
			{
				NoteId = p1.NoteId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				NoteId = p1.ReadInt32();
			}
		}
	}
}
