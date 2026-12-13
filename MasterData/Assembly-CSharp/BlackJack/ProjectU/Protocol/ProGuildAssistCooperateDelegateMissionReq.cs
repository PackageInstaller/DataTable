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
	public ProGuildAssistCooperateDelegateMissionReq(ProGuildAssistCooperateDelegateMissionReq _1)
		: this()
	{
		MomentSeq_ = _1.MomentSeq_;
		DelegateMissionId_ = _1.DelegateMissionId_;
		AssistCharID_ = _1.AssistCharID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionReq Clone()
	{
		return new ProGuildAssistCooperateDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildAssistCooperateDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildAssistCooperateDelegateMissionReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MomentSeq != _1.MomentSeq)
		{
			return false;
		}
		if (DelegateMissionId != _1.DelegateMissionId)
		{
			return false;
		}
		if (AssistCharID != _1.AssistCharID)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MomentSeq != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(MomentSeq);
		}
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DelegateMissionId);
		}
		if (AssistCharID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AssistCharID);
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
	public void MergeFrom(ProGuildAssistCooperateDelegateMissionReq _1)
	{
		if (_1 != null)
		{
			if (_1.MomentSeq != 0L)
			{
				MomentSeq = _1.MomentSeq;
			}
			if (_1.DelegateMissionId != 0)
			{
				DelegateMissionId = _1.DelegateMissionId;
			}
			if (_1.AssistCharID != 0)
			{
				AssistCharID = _1.AssistCharID;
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
				MomentSeq = _1.ReadUInt64();
				break;
			case 16u:
				DelegateMissionId = _1.ReadInt32();
				break;
			case 24u:
				AssistCharID = _1.ReadInt32();
				break;
			}
		}
	}
}
