using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMachinePrizePool : IMessage<ProMachinePrizePool>, IMessage, IEquatable<ProMachinePrizePool>, IDeepCloneable<ProMachinePrizePool>
{
	private static readonly MessageParser<ProMachinePrizePool> _parser = new MessageParser<ProMachinePrizePool>(() => new ProMachinePrizePool());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int AlreadyGetGrandPrizeIdAndCountFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_AlreadyGetGrandPrizeIdAndCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> AlreadyGetGrandPrizeIdAndCount_ = new MapField<int, int>();

	public const int AlreadyGetNormalPrizeIdAndCountFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_AlreadyGetNormalPrizeIdAndCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> AlreadyGetNormalPrizeIdAndCount_ = new MapField<int, int>();

	public const int PrizeRecordsFieldNumber = 4;

	private static readonly FieldCodec<ProPrizeRecord> _repeated_PrizeRecords_codec = FieldCodec.ForMessage(34u, ProPrizeRecord.Parser);

	private readonly RepeatedField<ProPrizeRecord> PrizeRecords_ = new RepeatedField<ProPrizeRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMachinePrizePool> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(318);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> AlreadyGetGrandPrizeIdAndCount => AlreadyGetGrandPrizeIdAndCount_;

	[DebuggerNonUserCode]
	public MapField<int, int> AlreadyGetNormalPrizeIdAndCount => AlreadyGetNormalPrizeIdAndCount_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPrizeRecord> PrizeRecords => PrizeRecords_;

	[DebuggerNonUserCode]
	public ProMachinePrizePool()
	{
	}

	[DebuggerNonUserCode]
	public ProMachinePrizePool(ProMachinePrizePool _1)
		: this()
	{
		Id_ = _1.Id_;
		AlreadyGetGrandPrizeIdAndCount_ = _1.AlreadyGetGrandPrizeIdAndCount_.Clone();
		AlreadyGetNormalPrizeIdAndCount_ = _1.AlreadyGetNormalPrizeIdAndCount_.Clone();
		PrizeRecords_ = _1.PrizeRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMachinePrizePool Clone()
	{
		return new ProMachinePrizePool(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMachinePrizePool);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMachinePrizePool _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!AlreadyGetGrandPrizeIdAndCount.Equals(_1.AlreadyGetGrandPrizeIdAndCount))
		{
			return false;
		}
		if (!AlreadyGetNormalPrizeIdAndCount.Equals(_1.AlreadyGetNormalPrizeIdAndCount))
		{
			return false;
		}
		if (!PrizeRecords_.Equals(_1.PrizeRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= AlreadyGetGrandPrizeIdAndCount.GetHashCode();
		num ^= AlreadyGetNormalPrizeIdAndCount.GetHashCode();
		num ^= PrizeRecords_.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		AlreadyGetGrandPrizeIdAndCount_.WriteTo(_1, _map_AlreadyGetGrandPrizeIdAndCount_codec);
		AlreadyGetNormalPrizeIdAndCount_.WriteTo(_1, _map_AlreadyGetNormalPrizeIdAndCount_codec);
		PrizeRecords_.WriteTo(_1, _repeated_PrizeRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += AlreadyGetGrandPrizeIdAndCount_.CalculateSize(_map_AlreadyGetGrandPrizeIdAndCount_codec);
		num += AlreadyGetNormalPrizeIdAndCount_.CalculateSize(_map_AlreadyGetNormalPrizeIdAndCount_codec);
		num += PrizeRecords_.CalculateSize(_repeated_PrizeRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMachinePrizePool _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			AlreadyGetGrandPrizeIdAndCount_.Add(_1.AlreadyGetGrandPrizeIdAndCount_);
			AlreadyGetNormalPrizeIdAndCount_.Add(_1.AlreadyGetNormalPrizeIdAndCount_);
			PrizeRecords_.Add(_1.PrizeRecords_);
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
				Id = _1.ReadInt32();
				break;
			case 18u:
				AlreadyGetGrandPrizeIdAndCount_.AddEntriesFrom(_1, _map_AlreadyGetGrandPrizeIdAndCount_codec);
				break;
			case 26u:
				AlreadyGetNormalPrizeIdAndCount_.AddEntriesFrom(_1, _map_AlreadyGetNormalPrizeIdAndCount_codec);
				break;
			case 34u:
				PrizeRecords_.AddEntriesFrom(_1, _repeated_PrizeRecords_codec);
				break;
			}
		}
	}
}
