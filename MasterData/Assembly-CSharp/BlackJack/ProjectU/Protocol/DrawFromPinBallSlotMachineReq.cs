using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DrawFromPinBallSlotMachineReq : IMessage<DrawFromPinBallSlotMachineReq>, IMessage, IEquatable<DrawFromPinBallSlotMachineReq>, IDeepCloneable<DrawFromPinBallSlotMachineReq>
{
	private static readonly MessageParser<DrawFromPinBallSlotMachineReq> _parser = new MessageParser<DrawFromPinBallSlotMachineReq>(() => new DrawFromPinBallSlotMachineReq());

	private UnknownFieldSet _unknownFields;

	public const int PinBallSlotMachineIdFieldNumber = 1;

	private int PinBallSlotMachineId_;

	public const int DrawCountFieldNumber = 2;

	private int DrawCount_;

	public const int PrizePoolIdFieldNumber = 3;

	private int PrizePoolId_;

	[DebuggerNonUserCode]
	public static MessageParser<DrawFromPinBallSlotMachineReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RaffleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PinBallSlotMachineId
	{
		get
		{
			return PinBallSlotMachineId_;
		}
		set
		{
			PinBallSlotMachineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DrawCount
	{
		get
		{
			return DrawCount_;
		}
		set
		{
			DrawCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PrizePoolId
	{
		get
		{
			return PrizePoolId_;
		}
		set
		{
			PrizePoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineReq()
	{
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineReq(DrawFromPinBallSlotMachineReq p1)
		: this()
	{
		PinBallSlotMachineId_ = p1.PinBallSlotMachineId_;
		DrawCount_ = p1.DrawCount_;
		PrizePoolId_ = p1.PrizePoolId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineReq Clone()
	{
		return new DrawFromPinBallSlotMachineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DrawFromPinBallSlotMachineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DrawFromPinBallSlotMachineReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PinBallSlotMachineId != p1.PinBallSlotMachineId)
		{
			return false;
		}
		if (DrawCount != p1.DrawCount)
		{
			return false;
		}
		if (PrizePoolId != p1.PrizePoolId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PinBallSlotMachineId != 0)
		{
			num ^= PinBallSlotMachineId.GetHashCode();
		}
		if (DrawCount != 0)
		{
			num ^= DrawCount.GetHashCode();
		}
		if (PrizePoolId != 0)
		{
			num ^= PrizePoolId.GetHashCode();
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
		if (PinBallSlotMachineId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PinBallSlotMachineId);
		}
		if (DrawCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DrawCount);
		}
		if (PrizePoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PrizePoolId);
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
		if (PinBallSlotMachineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PinBallSlotMachineId);
		}
		if (DrawCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DrawCount);
		}
		if (PrizePoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrizePoolId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DrawFromPinBallSlotMachineReq p1)
	{
		if (p1 != null)
		{
			if (p1.PinBallSlotMachineId != 0)
			{
				PinBallSlotMachineId = p1.PinBallSlotMachineId;
			}
			if (p1.DrawCount != 0)
			{
				DrawCount = p1.DrawCount;
			}
			if (p1.PrizePoolId != 0)
			{
				PrizePoolId = p1.PrizePoolId;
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
				PinBallSlotMachineId = p1.ReadInt32();
				break;
			case 16u:
				DrawCount = p1.ReadInt32();
				break;
			case 24u:
				PrizePoolId = p1.ReadInt32();
				break;
			}
		}
	}
}
