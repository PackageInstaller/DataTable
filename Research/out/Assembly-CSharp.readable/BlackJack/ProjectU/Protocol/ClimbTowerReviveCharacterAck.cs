using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerReviveCharacterAck : IMessage<ClimbTowerReviveCharacterAck>, IMessage, IEquatable<ClimbTowerReviveCharacterAck>, IDeepCloneable<ClimbTowerReviveCharacterAck>
{
	private static readonly MessageParser<ClimbTowerReviveCharacterAck> _parser = new MessageParser<ClimbTowerReviveCharacterAck>(() => new ClimbTowerReviveCharacterAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerIdFieldNumber = 2;

	private int TowerId_;

	public const int ReviveCharIdFieldNumber = 3;

	private int ReviveCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerReviveCharacterAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(22);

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
	public int ReviveCharId
	{
		get
		{
			return ReviveCharId_;
		}
		set
		{
			ReviveCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerReviveCharacterAck()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerReviveCharacterAck(ClimbTowerReviveCharacterAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TowerId_ = p1.TowerId_;
		ReviveCharId_ = p1.ReviveCharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerReviveCharacterAck Clone()
	{
		return new ClimbTowerReviveCharacterAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerReviveCharacterAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerReviveCharacterAck p1)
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
		if (ReviveCharId != p1.ReviveCharId)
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
		if (ReviveCharId != 0)
		{
			num ^= ReviveCharId.GetHashCode();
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
		if (ReviveCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ReviveCharId);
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
		if (ReviveCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerReviveCharacterAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TowerId != 0)
			{
				TowerId = p1.TowerId;
			}
			if (p1.ReviveCharId != 0)
			{
				ReviveCharId = p1.ReviveCharId;
			}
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
				TowerId = p1.ReadInt32();
				break;
			case 24u:
				ReviveCharId = p1.ReadInt32();
				break;
			}
		}
	}
}
