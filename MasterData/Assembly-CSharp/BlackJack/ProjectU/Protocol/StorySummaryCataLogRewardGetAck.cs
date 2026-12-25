using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StorySummaryCataLogRewardGetAck : IMessage<StorySummaryCataLogRewardGetAck>, IMessage, IEquatable<StorySummaryCataLogRewardGetAck>, IDeepCloneable<StorySummaryCataLogRewardGetAck>
{
	private static readonly MessageParser<StorySummaryCataLogRewardGetAck> _parser = new MessageParser<StorySummaryCataLogRewardGetAck>(() => new StorySummaryCataLogRewardGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CataLogIdFieldNumber = 2;

	private int CataLogId_;

	public const int PercentFieldNumber = 3;

	private int Percent_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<StorySummaryCataLogRewardGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => StorySummaryReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int CataLogId
	{
		get
		{
			return CataLogId_;
		}
		set
		{
			CataLogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Percent
	{
		get
		{
			return Percent_;
		}
		set
		{
			Percent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public StorySummaryCataLogRewardGetAck()
	{
	}

	[DebuggerNonUserCode]
	public StorySummaryCataLogRewardGetAck(StorySummaryCataLogRewardGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CataLogId_ = p1.CataLogId_;
		Percent_ = p1.Percent_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StorySummaryCataLogRewardGetAck Clone()
	{
		return new StorySummaryCataLogRewardGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StorySummaryCataLogRewardGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(StorySummaryCataLogRewardGetAck p1)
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
		if (CataLogId != p1.CataLogId)
		{
			return false;
		}
		if (Percent != p1.Percent)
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
		if (CataLogId != 0)
		{
			num ^= CataLogId.GetHashCode();
		}
		if (Percent != 0)
		{
			num ^= Percent.GetHashCode();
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
		if (CataLogId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CataLogId);
		}
		if (Percent != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Percent);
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
		if (CataLogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CataLogId);
		}
		if (Percent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Percent);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StorySummaryCataLogRewardGetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CataLogId != 0)
			{
				CataLogId = p1.CataLogId;
			}
			if (p1.Percent != 0)
			{
				Percent = p1.Percent;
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
				CataLogId = p1.ReadInt32();
				break;
			case 24u:
				Percent = p1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
