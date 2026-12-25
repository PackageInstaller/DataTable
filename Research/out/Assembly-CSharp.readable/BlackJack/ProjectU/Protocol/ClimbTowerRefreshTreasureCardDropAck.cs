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
	public ClimbTowerRefreshTreasureCardDropAck(ClimbTowerRefreshTreasureCardDropAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TowerId_ = p1.TowerId_;
		NewEventInfo_ = ((p1.NewEventInfo_ != null) ? p1.NewEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerRefreshTreasureCardDropAck Clone()
	{
		return new ClimbTowerRefreshTreasureCardDropAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerRefreshTreasureCardDropAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerRefreshTreasureCardDropAck p1)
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
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (!object.Equals(NewEventInfo, p1.NewEventInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TowerId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TowerId);
		}
		if (NewEventInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(NewEventInfo);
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
	public void MergeFrom(ClimbTowerRefreshTreasureCardDropAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TowerId != 0)
		{
			TowerId = p1.TowerId;
		}
		if (p1.NewEventInfo_ != null)
		{
			if (NewEventInfo_ == null)
			{
				NewEventInfo_ = new ProClimbTowerEventInfo();
			}
			NewEventInfo.MergeFrom(p1.NewEventInfo);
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
				TowerId = p1.ReadInt32();
				break;
			case 26u:
				if (NewEventInfo_ == null)
				{
					NewEventInfo_ = new ProClimbTowerEventInfo();
				}
				p1.ReadMessage(NewEventInfo_);
				break;
			}
		}
	}
}
