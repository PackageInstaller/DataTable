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
	public WayPointEventStartAck(WayPointEventStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		WayPointId_ = p1.WayPointId_;
		EventId_ = p1.EventId_;
		SelectIndex_ = p1.SelectIndex_;
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WayPointEventStartAck Clone()
	{
		return new WayPointEventStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WayPointEventStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WayPointEventStartAck p1)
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
		if (WayPointId != p1.WayPointId)
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (SelectIndex != p1.SelectIndex)
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, p1.BattleBeginInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (WayPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(WayPointId);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EventId);
		}
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SelectIndex);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(BattleBeginInfo);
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
	public void MergeFrom(WayPointEventStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.WayPointId != 0)
		{
			WayPointId = p1.WayPointId;
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.SelectIndex != 0)
		{
			SelectIndex = p1.SelectIndex;
		}
		if (p1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(p1.BattleBeginInfo);
		}
		Rewards_.Add(p1.Rewards_);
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
				WayPointId = p1.ReadInt32();
				break;
			case 24u:
				EventId = p1.ReadInt32();
				break;
			case 32u:
				SelectIndex = p1.ReadInt32();
				break;
			case 42u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			case 50u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
