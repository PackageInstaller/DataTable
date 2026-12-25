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
	public ProMachinePrizePool(ProMachinePrizePool p1)
		: this()
	{
		Id_ = p1.Id_;
		AlreadyGetGrandPrizeIdAndCount_ = p1.AlreadyGetGrandPrizeIdAndCount_.Clone();
		AlreadyGetNormalPrizeIdAndCount_ = p1.AlreadyGetNormalPrizeIdAndCount_.Clone();
		PrizeRecords_ = p1.PrizeRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMachinePrizePool Clone()
	{
		return new ProMachinePrizePool(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMachinePrizePool);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMachinePrizePool p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!AlreadyGetGrandPrizeIdAndCount.Equals(p1.AlreadyGetGrandPrizeIdAndCount))
		{
			return false;
		}
		if (!AlreadyGetNormalPrizeIdAndCount.Equals(p1.AlreadyGetNormalPrizeIdAndCount))
		{
			return false;
		}
		if (!PrizeRecords_.Equals(p1.PrizeRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		AlreadyGetGrandPrizeIdAndCount_.WriteTo(p1, _map_AlreadyGetGrandPrizeIdAndCount_codec);
		AlreadyGetNormalPrizeIdAndCount_.WriteTo(p1, _map_AlreadyGetNormalPrizeIdAndCount_codec);
		PrizeRecords_.WriteTo(p1, _repeated_PrizeRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProMachinePrizePool p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			AlreadyGetGrandPrizeIdAndCount_.Add(p1.AlreadyGetGrandPrizeIdAndCount_);
			AlreadyGetNormalPrizeIdAndCount_.Add(p1.AlreadyGetNormalPrizeIdAndCount_);
			PrizeRecords_.Add(p1.PrizeRecords_);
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
				Id = p1.ReadInt32();
				break;
			case 18u:
				AlreadyGetGrandPrizeIdAndCount_.AddEntriesFrom(p1, _map_AlreadyGetGrandPrizeIdAndCount_codec);
				break;
			case 26u:
				AlreadyGetNormalPrizeIdAndCount_.AddEntriesFrom(p1, _map_AlreadyGetNormalPrizeIdAndCount_codec);
				break;
			case 34u:
				PrizeRecords_.AddEntriesFrom(p1, _repeated_PrizeRecords_codec);
				break;
			}
		}
	}
}
