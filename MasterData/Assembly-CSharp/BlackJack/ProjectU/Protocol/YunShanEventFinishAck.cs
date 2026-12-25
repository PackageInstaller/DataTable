using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanEventFinishAck : IMessage<YunShanEventFinishAck>, IMessage, IEquatable<YunShanEventFinishAck>, IDeepCloneable<YunShanEventFinishAck>
{
	private static readonly MessageParser<YunShanEventFinishAck> _parser = new MessageParser<YunShanEventFinishAck>(() => new YunShanEventFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int BattleResultFieldNumber = 4;

	private ProYunShanEventBattleResult BattleResult_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanEventFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ProYunShanEventBattleResult BattleResult
	{
		get
		{
			return BattleResult_;
		}
		set
		{
			BattleResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishAck(YunShanEventFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EventId_ = p1.EventId_;
		Rewards_ = p1.Rewards_.Clone();
		BattleResult_ = ((p1.BattleResult_ != null) ? p1.BattleResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanEventFinishAck Clone()
	{
		return new YunShanEventFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanEventFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanEventFinishAck p1)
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
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!object.Equals(BattleResult, p1.BattleResult))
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
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		if (BattleResult_ != null)
		{
			num ^= BattleResult.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EventId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (BattleResult_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleResult);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (BattleResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanEventFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		Rewards_.Add(p1.Rewards_);
		if (p1.BattleResult_ != null)
		{
			if (BattleResult_ == null)
			{
				BattleResult_ = new ProYunShanEventBattleResult();
			}
			BattleResult.MergeFrom(p1.BattleResult);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				EventId = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 34u:
				if (BattleResult_ == null)
				{
					BattleResult_ = new ProYunShanEventBattleResult();
				}
				p1.ReadMessage(BattleResult_);
				break;
			}
		}
	}
}
