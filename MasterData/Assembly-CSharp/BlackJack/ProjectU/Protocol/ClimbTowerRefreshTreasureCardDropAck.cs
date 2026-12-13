using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerRefreshTreasureCardDropAck : IMessage<ClimbTowerRefreshTreasureCardDropAck>, IMessage, IEquatable<ClimbTowerRefreshTreasureCardDropAck>, IDeepCloneable<ClimbTowerRefreshTreasureCardDropAck>
{
	private static readonly MessageParser<ClimbTowerRefreshTreasureCardDropAck> _parser = new MessageParser<ClimbTowerRefreshTreasureCardDropAck>(() => new ClimbTowerRefreshTreasureCardDropAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerIdFieldNumber = 2;

	private int TowerId_;

	public const int NewEventInfoFieldNumber = 3;

	private ProClimbTowerEventInfo NewEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerRefreshTreasureCardDropAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerEventInfo NewEventInfo
	{
		get
		{
			return NewEventInfo_;
		}
		set
		{
			NewEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropAck()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropAck(ClimbTowerRefreshTreasureCardDropAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TowerId_ = _1.TowerId_;
		NewEventInfo_ = ((_1.NewEventInfo_ != null) ? _1.NewEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropAck Clone()
	{
		return new ClimbTowerRefreshTreasureCardDropAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerRefreshTreasureCardDropAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerRefreshTreasureCardDropAck _1)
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
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (!object.Equals(NewEventInfo, _1.NewEventInfo))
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
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		if (NewEventInfo_ != null)
		{
			num ^= NewEventInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TowerId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TowerId);
		}
		if (NewEventInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(NewEventInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		if (NewEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NewEventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerRefreshTreasureCardDropAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TowerId != 0)
		{
			TowerId = _1.TowerId;
		}
		if (_1.NewEventInfo_ != null)
		{
			if (NewEventInfo_ == null)
			{
				NewEventInfo_ = new ProClimbTowerEventInfo();
			}
			NewEventInfo.MergeFrom(_1.NewEventInfo);
		}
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
				TowerId = _1.ReadInt32();
				break;
			case 26u:
				if (NewEventInfo_ == null)
				{
					NewEventInfo_ = new ProClimbTowerEventInfo();
				}
				_1.ReadMessage(NewEventInfo_);
				break;
			}
		}
	}
}
