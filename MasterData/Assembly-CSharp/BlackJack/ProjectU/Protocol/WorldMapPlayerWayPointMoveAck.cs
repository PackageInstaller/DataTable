using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WorldMapPlayerWayPointMoveAck : IMessage<WorldMapPlayerWayPointMoveAck>, IMessage, IEquatable<WorldMapPlayerWayPointMoveAck>, IDeepCloneable<WorldMapPlayerWayPointMoveAck>
{
	private static readonly MessageParser<WorldMapPlayerWayPointMoveAck> _parser = new MessageParser<WorldMapPlayerWayPointMoveAck>(() => new WorldMapPlayerWayPointMoveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private uint Result_;

	public const int DestinationFieldNumber = 2;

	private int Destination_;

	public const int BattleBeginInfoFieldNumber = 3;

	private ProBattleBeginInfo BattleBeginInfo_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WorldMapPlayerWayPointMoveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Result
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
	public int Destination
	{
		get
		{
			return Destination_;
		}
		set
		{
			Destination_ = value;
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
	public WorldMapPlayerWayPointMoveAck()
	{
	}

	[DebuggerNonUserCode]
	public WorldMapPlayerWayPointMoveAck(WorldMapPlayerWayPointMoveAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Destination_ = p1.Destination_;
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WorldMapPlayerWayPointMoveAck Clone()
	{
		return new WorldMapPlayerWayPointMoveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WorldMapPlayerWayPointMoveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WorldMapPlayerWayPointMoveAck p1)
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
		if (Destination != p1.Destination)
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
		if (Destination != 0)
		{
			num ^= Destination.GetHashCode();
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
			p1.WriteUInt32(Result);
		}
		if (Destination != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Destination);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(26);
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
			num += 1 + CodedOutputStream.ComputeUInt32Size(Result);
		}
		if (Destination != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Destination);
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
	public void MergeFrom(WorldMapPlayerWayPointMoveAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Destination != 0)
		{
			Destination = p1.Destination;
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
				Result = p1.ReadUInt32();
				break;
			case 16u:
				Destination = p1.ReadInt32();
				break;
			case 26u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
