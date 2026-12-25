using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DrawFromPinBallSlotMachineAck : IMessage<DrawFromPinBallSlotMachineAck>, IMessage, IEquatable<DrawFromPinBallSlotMachineAck>, IDeepCloneable<DrawFromPinBallSlotMachineAck>
{
	private static readonly MessageParser<DrawFromPinBallSlotMachineAck> _parser = new MessageParser<DrawFromPinBallSlotMachineAck>(() => new DrawFromPinBallSlotMachineAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PinBallSlotMachineIdFieldNumber = 2;

	private int PinBallSlotMachineId_;

	public const int DrawResultFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_DrawResult_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> DrawResult_ = new MapField<int, int>();

	public const int ProBagItemInfoListFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ProBagItemInfoList_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ProBagItemInfoList_ = new RepeatedField<ProBagItemInfo>();

	public const int PrizeRecordsFieldNumber = 5;

	private static readonly FieldCodec<ProPrizeRecord> _repeated_PrizeRecords_codec = FieldCodec.ForMessage(42u, ProPrizeRecord.Parser);

	private readonly RepeatedField<ProPrizeRecord> PrizeRecords_ = new RepeatedField<ProPrizeRecord>();

	public const int PrizePoolIdFieldNumber = 6;

	private int PrizePoolId_;

	[DebuggerNonUserCode]
	public static MessageParser<DrawFromPinBallSlotMachineAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RaffleReflection.Descriptor.MessageTypes.get_Item(1);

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
	public MapField<int, int> DrawResult => DrawResult_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ProBagItemInfoList => ProBagItemInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPrizeRecord> PrizeRecords => PrizeRecords_;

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
	public DrawFromPinBallSlotMachineAck()
	{
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineAck(DrawFromPinBallSlotMachineAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PinBallSlotMachineId_ = p1.PinBallSlotMachineId_;
		DrawResult_ = p1.DrawResult_.Clone();
		ProBagItemInfoList_ = p1.ProBagItemInfoList_.Clone();
		PrizeRecords_ = p1.PrizeRecords_.Clone();
		PrizePoolId_ = p1.PrizePoolId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineAck Clone()
	{
		return new DrawFromPinBallSlotMachineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DrawFromPinBallSlotMachineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DrawFromPinBallSlotMachineAck p1)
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
		if (PinBallSlotMachineId != p1.PinBallSlotMachineId)
		{
			return false;
		}
		if (!DrawResult.Equals(p1.DrawResult))
		{
			return false;
		}
		if (!ProBagItemInfoList_.Equals(p1.ProBagItemInfoList_))
		{
			return false;
		}
		if (!PrizeRecords_.Equals(p1.PrizeRecords_))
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (PinBallSlotMachineId != 0)
		{
			num ^= PinBallSlotMachineId.GetHashCode();
		}
		num ^= DrawResult.GetHashCode();
		num ^= ProBagItemInfoList_.GetHashCode();
		num ^= PrizeRecords_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PinBallSlotMachineId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PinBallSlotMachineId);
		}
		DrawResult_.WriteTo(p1, _map_DrawResult_codec);
		ProBagItemInfoList_.WriteTo(p1, _repeated_ProBagItemInfoList_codec);
		PrizeRecords_.WriteTo(p1, _repeated_PrizeRecords_codec);
		if (PrizePoolId != 0)
		{
			p1.WriteRawTag(48);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (PinBallSlotMachineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PinBallSlotMachineId);
		}
		num += DrawResult_.CalculateSize(_map_DrawResult_codec);
		num += ProBagItemInfoList_.CalculateSize(_repeated_ProBagItemInfoList_codec);
		num += PrizeRecords_.CalculateSize(_repeated_PrizeRecords_codec);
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
	public void MergeFrom(DrawFromPinBallSlotMachineAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PinBallSlotMachineId != 0)
			{
				PinBallSlotMachineId = p1.PinBallSlotMachineId;
			}
			DrawResult_.Add(p1.DrawResult_);
			ProBagItemInfoList_.Add(p1.ProBagItemInfoList_);
			PrizeRecords_.Add(p1.PrizeRecords_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				PinBallSlotMachineId = p1.ReadInt32();
				break;
			case 26u:
				DrawResult_.AddEntriesFrom(p1, _map_DrawResult_codec);
				break;
			case 34u:
				ProBagItemInfoList_.AddEntriesFrom(p1, _repeated_ProBagItemInfoList_codec);
				break;
			case 42u:
				PrizeRecords_.AddEntriesFrom(p1, _repeated_PrizeRecords_codec);
				break;
			case 48u:
				PrizePoolId = p1.ReadInt32();
				break;
			}
		}
	}
}
