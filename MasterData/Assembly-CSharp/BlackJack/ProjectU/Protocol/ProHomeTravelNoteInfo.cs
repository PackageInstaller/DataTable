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
	public ProHomeTravelNoteInfo(ProHomeTravelNoteInfo _1)
		: this()
	{
		NoteId_ = _1.NoteId_;
		IsReceiveReward_ = _1.IsReceiveReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelNoteInfo Clone()
	{
		return new ProHomeTravelNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeTravelNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelNoteInfo _1)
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
		if (IsReceiveReward != _1.IsReceiveReward)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (NoteId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(NoteId);
		}
		if (IsReceiveReward)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsReceiveReward);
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
	public void MergeFrom(ProHomeTravelNoteInfo _1)
	{
		if (_1 != null)
		{
			if (_1.NoteId != 0)
			{
				NoteId = _1.NoteId;
			}
			if (_1.IsReceiveReward)
			{
				IsReceiveReward = _1.IsReceiveReward;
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
				NoteId = _1.ReadInt32();
				break;
			case 16u:
				IsReceiveReward = _1.ReadBool();
				break;
			}
		}
	}
}
