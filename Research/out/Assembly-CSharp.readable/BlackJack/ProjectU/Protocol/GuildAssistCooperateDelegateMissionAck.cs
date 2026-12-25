using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildAssistCooperateDelegateMissionAck : IMessage<GuildAssistCooperateDelegateMissionAck>, IMessage, IEquatable<GuildAssistCooperateDelegateMissionAck>, IDeepCloneable<GuildAssistCooperateDelegateMissionAck>
{
	private static readonly MessageParser<GuildAssistCooperateDelegateMissionAck> _parser = new MessageParser<GuildAssistCooperateDelegateMissionAck>(() => new GuildAssistCooperateDelegateMissionAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MomentSeqFieldNumber = 2;

	private ulong MomentSeq_;

	public const int DelegateMissionIdFieldNumber = 4;

	private int DelegateMissionId_;

	public const int AssistCharIdFieldNumber = 3;

	private int AssistCharId_;

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildAssistCooperateDelegateMissionAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(58);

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
	public GuildAssistCooperateDelegateMissionAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildAssistCooperateDelegateMissionAck(GuildAssistCooperateDelegateMissionAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MomentSeq_ = p1.MomentSeq_;
		DelegateMissionId_ = p1.DelegateMissionId_;
		AssistCharId_ = p1.AssistCharId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAssistCooperateDelegateMissionAck Clone()
	{
		return new GuildAssistCooperateDelegateMissionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildAssistCooperateDelegateMissionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAssistCooperateDelegateMissionAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (MomentSeq != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(MomentSeq);
		}
		if (AssistCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AssistCharId);
		}
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DelegateMissionId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(GuildAssistCooperateDelegateMissionAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				MomentSeq = p1.ReadUInt64();
				break;
			case 24u:
				AssistCharId = p1.ReadInt32();
				break;
			case 32u:
				DelegateMissionId = p1.ReadInt32();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
