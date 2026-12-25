using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildAssistCooperateDelegateMissionReq : IMessage<ProGuildAssistCooperateDelegateMissionReq>, IMessage, IEquatable<ProGuildAssistCooperateDelegateMissionReq>, IDeepCloneable<ProGuildAssistCooperateDelegateMissionReq>
{
	private static readonly MessageParser<ProGuildAssistCooperateDelegateMissionReq> _parser = new MessageParser<ProGuildAssistCooperateDelegateMissionReq>(() => new ProGuildAssistCooperateDelegateMissionReq());

	private UnknownFieldSet _unknownFields;

	public const int MomentSeqFieldNumber = 1;

	private ulong MomentSeq_;

	public const int DelegateMissionIdFieldNumber = 2;

	private int DelegateMissionId_;

	public const int AssistCharIDFieldNumber = 3;

	private int AssistCharID_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildAssistCooperateDelegateMissionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(110);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong MomentSeq
	{
		get
		{
			return MomentSeq_;
		}
		set
		{
			MomentSeq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistCharID
	{
		get
		{
			return AssistCharID_;
		}
		set
		{
			AssistCharID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionReq()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionReq(ProGuildAssistCooperateDelegateMissionReq p1)
		: this()
	{
		MomentSeq_ = p1.MomentSeq_;
		DelegateMissionId_ = p1.DelegateMissionId_;
		AssistCharID_ = p1.AssistCharID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionReq Clone()
	{
		return new ProGuildAssistCooperateDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildAssistCooperateDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildAssistCooperateDelegateMissionReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MomentSeq != p1.MomentSeq)
		{
			return false;
		}
		if (DelegateMissionId != p1.DelegateMissionId)
		{
			return false;
		}
		if (AssistCharID != p1.AssistCharID)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MomentSeq != 0L)
		{
			num ^= MomentSeq.GetHashCode();
		}
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
		}
		if (AssistCharID != 0)
		{
			num ^= AssistCharID.GetHashCode();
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
		if (MomentSeq != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(MomentSeq);
		}
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DelegateMissionId);
		}
		if (AssistCharID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AssistCharID);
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
		if (MomentSeq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MomentSeq);
		}
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (AssistCharID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistCharID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildAssistCooperateDelegateMissionReq p1)
	{
		if (p1 != null)
		{
			if (p1.MomentSeq != 0L)
			{
				MomentSeq = p1.MomentSeq;
			}
			if (p1.DelegateMissionId != 0)
			{
				DelegateMissionId = p1.DelegateMissionId;
			}
			if (p1.AssistCharID != 0)
			{
				AssistCharID = p1.AssistCharID;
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
				MomentSeq = p1.ReadUInt64();
				break;
			case 16u:
				DelegateMissionId = p1.ReadInt32();
				break;
			case 24u:
				AssistCharID = p1.ReadInt32();
				break;
			}
		}
	}
}
