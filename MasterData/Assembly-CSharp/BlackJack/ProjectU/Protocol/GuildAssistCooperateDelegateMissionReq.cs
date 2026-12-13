using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildAssistCooperateDelegateMissionReq : IMessage<GuildAssistCooperateDelegateMissionReq>, IMessage, IEquatable<GuildAssistCooperateDelegateMissionReq>, IDeepCloneable<GuildAssistCooperateDelegateMissionReq>
{
	private static readonly MessageParser<GuildAssistCooperateDelegateMissionReq> _parser = new MessageParser<GuildAssistCooperateDelegateMissionReq>(() => new GuildAssistCooperateDelegateMissionReq());

	private UnknownFieldSet _unknownFields;

	public const int MomentSeqFieldNumber = 1;

	private ulong MomentSeq_;

	public const int DelegateMissionIdFieldNumber = 2;

	private int DelegateMissionId_;

	public const int AssistCharIdFieldNumber = 3;

	private int AssistCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildAssistCooperateDelegateMissionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(57);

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
	public int AssistCharId
	{
		get
		{
			return AssistCharId_;
		}
		set
		{
			AssistCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildAssistCooperateDelegateMissionReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildAssistCooperateDelegateMissionReq(GuildAssistCooperateDelegateMissionReq _1)
		: this()
	{
		MomentSeq_ = _1.MomentSeq_;
		DelegateMissionId_ = _1.DelegateMissionId_;
		AssistCharId_ = _1.AssistCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAssistCooperateDelegateMissionReq Clone()
	{
		return new GuildAssistCooperateDelegateMissionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildAssistCooperateDelegateMissionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAssistCooperateDelegateMissionReq _1)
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
		if (AssistCharId != _1.AssistCharId)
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
		if (AssistCharId != 0)
		{
			num ^= AssistCharId.GetHashCode();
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
		if (AssistCharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AssistCharId);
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
		if (AssistCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildAssistCooperateDelegateMissionReq _1)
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
			if (_1.AssistCharId != 0)
			{
				AssistCharId = _1.AssistCharId;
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
				AssistCharId = _1.ReadInt32();
				break;
			}
		}
	}
}
