using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomePlantBatchSeedAck : IMessage<HomePlantBatchSeedAck>, IMessage, IEquatable<HomePlantBatchSeedAck>, IDeepCloneable<HomePlantBatchSeedAck>
{
	private static readonly MessageParser<HomePlantBatchSeedAck> _parser = new MessageParser<HomePlantBatchSeedAck>(() => new HomePlantBatchSeedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BuildingIdFieldNumber = 2;

	private int BuildingId_;

	public const int SeedIdFieldNumber = 3;

	private int SeedId_;

	public const int PlantInfosFieldNumber = 4;

	private static readonly FieldCodec<ProHomePlantInfo> _repeated_PlantInfos_codec = FieldCodec.ForMessage(34u, ProHomePlantInfo.Parser);

	private readonly RepeatedField<ProHomePlantInfo> PlantInfos_ = new RepeatedField<ProHomePlantInfo>();

	public const int EventsFieldNumber = 5;

	private static readonly FieldCodec<ProHomePlantSeedEventInfo> _repeated_Events_codec = FieldCodec.ForMessage(42u, ProHomePlantSeedEventInfo.Parser);

	private readonly RepeatedField<ProHomePlantSeedEventInfo> Events_ = new RepeatedField<ProHomePlantSeedEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomePlantBatchSeedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(19);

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
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeedId
	{
		get
		{
			return SeedId_;
		}
		set
		{
			SeedId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantInfo> PlantInfos => PlantInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantSeedEventInfo> Events => Events_;

	[DebuggerNonUserCode]
	public HomePlantBatchSeedAck()
	{
	}

	[DebuggerNonUserCode]
	public HomePlantBatchSeedAck(HomePlantBatchSeedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BuildingId_ = p1.BuildingId_;
		SeedId_ = p1.SeedId_;
		PlantInfos_ = p1.PlantInfos_.Clone();
		Events_ = p1.Events_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantBatchSeedAck Clone()
	{
		return new HomePlantBatchSeedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomePlantBatchSeedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantBatchSeedAck p1)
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
		if (BuildingId != p1.BuildingId)
		{
			return false;
		}
		if (SeedId != p1.SeedId)
		{
			return false;
		}
		if (!PlantInfos_.Equals(p1.PlantInfos_))
		{
			return false;
		}
		if (!Events_.Equals(p1.Events_))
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
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
		}
		if (SeedId != 0)
		{
			num ^= SeedId.GetHashCode();
		}
		num ^= PlantInfos_.GetHashCode();
		num ^= Events_.GetHashCode();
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
		if (BuildingId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BuildingId);
		}
		if (SeedId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SeedId);
		}
		PlantInfos_.WriteTo(p1, _repeated_PlantInfos_codec);
		Events_.WriteTo(p1, _repeated_Events_codec);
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
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (SeedId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeedId);
		}
		num += PlantInfos_.CalculateSize(_repeated_PlantInfos_codec);
		num += Events_.CalculateSize(_repeated_Events_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomePlantBatchSeedAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BuildingId != 0)
			{
				BuildingId = p1.BuildingId;
			}
			if (p1.SeedId != 0)
			{
				SeedId = p1.SeedId;
			}
			PlantInfos_.Add(p1.PlantInfos_);
			Events_.Add(p1.Events_);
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
				BuildingId = p1.ReadInt32();
				break;
			case 24u:
				SeedId = p1.ReadInt32();
				break;
			case 34u:
				PlantInfos_.AddEntriesFrom(p1, _repeated_PlantInfos_codec);
				break;
			case 42u:
				Events_.AddEntriesFrom(p1, _repeated_Events_codec);
				break;
			}
		}
	}
}
