using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanRepeatBattleSweepAck : IMessage<YunShanRepeatBattleSweepAck>, IMessage, IEquatable<YunShanRepeatBattleSweepAck>, IDeepCloneable<YunShanRepeatBattleSweepAck>
{
	private static readonly MessageParser<YunShanRepeatBattleSweepAck> _parser = new MessageParser<YunShanRepeatBattleSweepAck>(() => new YunShanRepeatBattleSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RepeatIdFieldNumber = 2;

	private int RepeatId_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<YunShanRepeatBattleSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(21);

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
	public int RepeatId
	{
		get
		{
			return RepeatId_;
		}
		set
		{
			RepeatId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public YunShanRepeatBattleSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleSweepAck(YunShanRepeatBattleSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RepeatId_ = p1.RepeatId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanRepeatBattleSweepAck Clone()
	{
		return new YunShanRepeatBattleSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanRepeatBattleSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanRepeatBattleSweepAck p1)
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
		if (RepeatId != p1.RepeatId)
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
		if (RepeatId != 0)
		{
			num ^= RepeatId.GetHashCode();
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
		if (RepeatId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RepeatId);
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
		if (RepeatId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RepeatId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanRepeatBattleSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.RepeatId != 0)
			{
				RepeatId = p1.RepeatId;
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
				RepeatId = p1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
