using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WayPointEventStartAck : IMessage<WayPointEventStartAck>, IMessage, IEquatable<WayPointEventStartAck>, IDeepCloneable<WayPointEventStartAck>
{
	private static readonly MessageParser<WayPointEventStartAck> _parser = new MessageParser<WayPointEventStartAck>(() => new WayPointEventStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WayPointIdFieldNumber = 2;

	private int WayPointId_;

	public const int EventIdFieldNumber = 3;

	private int EventId_;

	public const int SelectIndexFieldNumber = 4;

	private int SelectIndex_;

	public const int BattleBeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BattleBeginInfo_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WayPointEventStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int WayPointId
	{
		get
		{
			return WayPointId_;
		}
		set
		{
			WayPointId_ = value;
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
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BattleBeginInfo
	{
		get
		{
			return BattleBeginInfo_;
		}
		set
		{
			BattleBeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public WayPointEventStartAck()
	{
	}

	[DebuggerNonUserCode]
	public WayPointEventStartAck(WayPointEventStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		WayPointId_ = _1.WayPointId_;
		EventId_ = _1.EventId_;
		SelectIndex_ = _1.SelectIndex_;
		BattleBeginInfo_ = ((_1.BattleBeginInfo_ != null) ? _1.BattleBeginInfo_.Clone() : null);
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WayPointEventStartAck Clone()
	{
		return new WayPointEventStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WayPointEventStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WayPointEventStartAck _1)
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
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (SelectIndex != _1.SelectIndex)
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, _1.BattleBeginInfo))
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
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
		}
		if (BattleBeginInfo_ != null)
		{
			num ^= BattleBeginInfo.GetHashCode();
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
		if (WayPointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(WayPointId);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EventId);
		}
		if (SelectIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SelectIndex);
		}
		if (BattleBeginInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(BattleBeginInfo);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		if (BattleBeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleBeginInfo);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WayPointEventStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.WayPointId != 0)
		{
			WayPointId = _1.WayPointId;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.SelectIndex != 0)
		{
			SelectIndex = _1.SelectIndex;
		}
		if (_1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(_1.BattleBeginInfo);
		}
		Rewards_.Add(_1.Rewards_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				WayPointId = _1.ReadInt32();
				break;
			case 24u:
				EventId = _1.ReadInt32();
				break;
			case 32u:
				SelectIndex = _1.ReadInt32();
				break;
			case 42u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BattleBeginInfo_);
				break;
			case 50u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
