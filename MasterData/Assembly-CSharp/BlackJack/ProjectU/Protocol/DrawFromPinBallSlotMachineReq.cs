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
	public DrawFromPinBallSlotMachineReq(DrawFromPinBallSlotMachineReq _1)
		: this()
	{
		PinBallSlotMachineId_ = _1.PinBallSlotMachineId_;
		DrawCount_ = _1.DrawCount_;
		PrizePoolId_ = _1.PrizePoolId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineReq Clone()
	{
		return new DrawFromPinBallSlotMachineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DrawFromPinBallSlotMachineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DrawFromPinBallSlotMachineReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PinBallSlotMachineId != _1.PinBallSlotMachineId)
		{
			return false;
		}
		if (DrawCount != _1.DrawCount)
		{
			return false;
		}
		if (PrizePoolId != _1.PrizePoolId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PinBallSlotMachineId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PinBallSlotMachineId);
		}
		if (DrawCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DrawCount);
		}
		if (PrizePoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PrizePoolId);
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
	public void MergeFrom(DrawFromPinBallSlotMachineReq _1)
	{
		if (_1 != null)
		{
			if (_1.PinBallSlotMachineId != 0)
			{
				PinBallSlotMachineId = _1.PinBallSlotMachineId;
			}
			if (_1.DrawCount != 0)
			{
				DrawCount = _1.DrawCount;
			}
			if (_1.PrizePoolId != 0)
			{
				PrizePoolId = _1.PrizePoolId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				PinBallSlotMachineId = _1.ReadInt32();
				break;
			case 16u:
				DrawCount = _1.ReadInt32();
				break;
			case 24u:
				PrizePoolId = _1.ReadInt32();
				break;
			}
		}
	}
}
