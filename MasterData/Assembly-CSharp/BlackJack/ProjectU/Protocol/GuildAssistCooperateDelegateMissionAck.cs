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
	public GuildAssistCooperateDelegateMissionAck(GuildAssistCooperateDelegateMissionAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MomentSeq_ = _1.MomentSeq_;
		DelegateMissionId_ = _1.DelegateMissionId_;
		AssistCharId_ = _1.AssistCharId_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAssistCooperateDelegateMissionAck Clone()
	{
		return new GuildAssistCooperateDelegateMissionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildAssistCooperateDelegateMissionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAssistCooperateDelegateMissionAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (MomentSeq != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(MomentSeq);
		}
		if (AssistCharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AssistCharId);
		}
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DelegateMissionId);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GuildAssistCooperateDelegateMissionAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			Rewards_.Add(_1.Rewards_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				MomentSeq = _1.ReadUInt64();
				break;
			case 24u:
				AssistCharId = _1.ReadInt32();
				break;
			case 32u:
				DelegateMissionId = _1.ReadInt32();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
