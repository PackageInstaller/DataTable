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
	public DrawFromPinBallSlotMachineAck(DrawFromPinBallSlotMachineAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PinBallSlotMachineId_ = _1.PinBallSlotMachineId_;
		DrawResult_ = _1.DrawResult_.Clone();
		ProBagItemInfoList_ = _1.ProBagItemInfoList_.Clone();
		PrizeRecords_ = _1.PrizeRecords_.Clone();
		PrizePoolId_ = _1.PrizePoolId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DrawFromPinBallSlotMachineAck Clone()
	{
		return new DrawFromPinBallSlotMachineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DrawFromPinBallSlotMachineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DrawFromPinBallSlotMachineAck _1)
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
		if (PinBallSlotMachineId != _1.PinBallSlotMachineId)
		{
			return false;
		}
		if (!DrawResult.Equals(_1.DrawResult))
		{
			return false;
		}
		if (!ProBagItemInfoList_.Equals(_1.ProBagItemInfoList_))
		{
			return false;
		}
		if (!PrizeRecords_.Equals(_1.PrizeRecords_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (PinBallSlotMachineId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PinBallSlotMachineId);
		}
		DrawResult_.WriteTo(_1, _map_DrawResult_codec);
		ProBagItemInfoList_.WriteTo(_1, _repeated_ProBagItemInfoList_codec);
		PrizeRecords_.WriteTo(_1, _repeated_PrizeRecords_codec);
		if (PrizePoolId != 0)
		{
			_1.WriteRawTag(48);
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
	public void MergeFrom(DrawFromPinBallSlotMachineAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.PinBallSlotMachineId != 0)
			{
				PinBallSlotMachineId = _1.PinBallSlotMachineId;
			}
			DrawResult_.Add(_1.DrawResult_);
			ProBagItemInfoList_.Add(_1.ProBagItemInfoList_);
			PrizeRecords_.Add(_1.PrizeRecords_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				PinBallSlotMachineId = _1.ReadInt32();
				break;
			case 26u:
				DrawResult_.AddEntriesFrom(_1, _map_DrawResult_codec);
				break;
			case 34u:
				ProBagItemInfoList_.AddEntriesFrom(_1, _repeated_ProBagItemInfoList_codec);
				break;
			case 42u:
				PrizeRecords_.AddEntriesFrom(_1, _repeated_PrizeRecords_codec);
				break;
			case 48u:
				PrizePoolId = _1.ReadInt32();
				break;
			}
		}
	}
}
