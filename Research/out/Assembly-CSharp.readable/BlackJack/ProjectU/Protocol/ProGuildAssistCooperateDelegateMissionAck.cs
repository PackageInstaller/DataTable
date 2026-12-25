using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildAssistCooperateDelegateMissionAck : IMessage<ProGuildAssistCooperateDelegateMissionAck>, IMessage, IEquatable<ProGuildAssistCooperateDelegateMissionAck>, IDeepCloneable<ProGuildAssistCooperateDelegateMissionAck>
{
	private static readonly MessageParser<ProGuildAssistCooperateDelegateMissionAck> _parser = new MessageParser<ProGuildAssistCooperateDelegateMissionAck>(() => new ProGuildAssistCooperateDelegateMissionAck());

	private UnknownFieldSet _unknownFields;

	public const int MomentSeqFieldNumber = 1;

	private ulong MomentSeq_;

	public const int DelegateMissionIdFieldNumber = 2;

	private int DelegateMissionId_;

	public const int AssistCharIdFieldNumber = 3;

	private int AssistCharId_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildAssistCooperateDelegateMissionAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(111);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionAck()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionAck(ProGuildAssistCooperateDelegateMissionAck p1)
		: this()
	{
		MomentSeq_ = p1.MomentSeq_;
		DelegateMissionId_ = p1.DelegateMissionId_;
		AssistCharId_ = p1.AssistCharId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildAssistCooperateDelegateMissionAck Clone()
	{
		return new ProGuildAssistCooperateDelegateMissionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildAssistCooperateDelegateMissionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildAssistCooperateDelegateMissionAck p1)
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
		if (AssistCharId != p1.AssistCharId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (AssistCharId != 0)
		{
			num ^= AssistCharId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (AssistCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AssistCharId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		if (AssistCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistCharId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildAssistCooperateDelegateMissionAck p1)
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
			if (p1.AssistCharId != 0)
			{
				AssistCharId = p1.AssistCharId;
			}
			Rewards_.Add(p1.Rewards_);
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
				AssistCharId = p1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
