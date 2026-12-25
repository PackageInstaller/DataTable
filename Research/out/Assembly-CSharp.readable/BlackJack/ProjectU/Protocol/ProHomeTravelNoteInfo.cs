using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelNoteInfo : IMessage<ProHomeTravelNoteInfo>, IMessage, IEquatable<ProHomeTravelNoteInfo>, IDeepCloneable<ProHomeTravelNoteInfo>
{
	private static readonly MessageParser<ProHomeTravelNoteInfo> _parser = new MessageParser<ProHomeTravelNoteInfo>(() => new ProHomeTravelNoteInfo());

	private UnknownFieldSet _unknownFields;

	public const int NoteIdFieldNumber = 1;

	private int NoteId_;

	public const int IsReceiveRewardFieldNumber = 2;

	private bool IsReceiveReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelNoteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(289);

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
	public bool IsReceiveReward
	{
		get
		{
			return IsReceiveReward_;
		}
		set
		{
			IsReceiveReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteInfo(ProHomeTravelNoteInfo p1)
		: this()
	{
		NoteId_ = p1.NoteId_;
		IsReceiveReward_ = p1.IsReceiveReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteInfo Clone()
	{
		return new ProHomeTravelNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelNoteInfo p1)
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
		if (IsReceiveReward != p1.IsReceiveReward)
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
		if (IsReceiveReward)
		{
			num ^= IsReceiveReward.GetHashCode();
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
		if (IsReceiveReward)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsReceiveReward);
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
		if (IsReceiveReward)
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
	public void MergeFrom(ProHomeTravelNoteInfo p1)
	{
		if (p1 != null)
		{
			if (p1.NoteId != 0)
			{
				NoteId = p1.NoteId;
			}
			if (p1.IsReceiveReward)
			{
				IsReceiveReward = p1.IsReceiveReward;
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
				NoteId = p1.ReadInt32();
				break;
			case 16u:
				IsReceiveReward = p1.ReadBool();
				break;
			}
		}
	}
}
