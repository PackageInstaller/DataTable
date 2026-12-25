using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeBuildingPlantInfo : IMessage<ProHomeBuildingPlantInfo>, IMessage, IEquatable<ProHomeBuildingPlantInfo>, IDeepCloneable<ProHomeBuildingPlantInfo>
{
	private static readonly MessageParser<ProHomeBuildingPlantInfo> _parser = new MessageParser<ProHomeBuildingPlantInfo>(() => new ProHomeBuildingPlantInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlantInfosFieldNumber = 1;

	private static readonly FieldCodec<ProHomePlantInfo> _repeated_PlantInfos_codec = FieldCodec.ForMessage(10u, ProHomePlantInfo.Parser);

	private readonly RepeatedField<ProHomePlantInfo> PlantInfos_ = new RepeatedField<ProHomePlantInfo>();

	public const int SeedEventsFieldNumber = 2;

	private static readonly FieldCodec<ProHomePlantSeedEventInfo> _repeated_SeedEvents_codec = FieldCodec.ForMessage(18u, ProHomePlantSeedEventInfo.Parser);

	private readonly RepeatedField<ProHomePlantSeedEventInfo> SeedEvents_ = new RepeatedField<ProHomePlantSeedEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeBuildingPlantInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(279);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantInfo> PlantInfos => PlantInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantSeedEventInfo> SeedEvents => SeedEvents_;

	[DebuggerNonUserCode]
	public ProHomeBuildingPlantInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingPlantInfo(ProHomeBuildingPlantInfo p1)
		: this()
	{
		PlantInfos_ = p1.PlantInfos_.Clone();
		SeedEvents_ = p1.SeedEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingPlantInfo Clone()
	{
		return new ProHomeBuildingPlantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeBuildingPlantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeBuildingPlantInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PlantInfos_.Equals(p1.PlantInfos_))
		{
			return false;
		}
		if (!SeedEvents_.Equals(p1.SeedEvents_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PlantInfos_.GetHashCode();
		num ^= SeedEvents_.GetHashCode();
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
		PlantInfos_.WriteTo(p1, _repeated_PlantInfos_codec);
		SeedEvents_.WriteTo(p1, _repeated_SeedEvents_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PlantInfos_.CalculateSize(_repeated_PlantInfos_codec);
		num += SeedEvents_.CalculateSize(_repeated_SeedEvents_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeBuildingPlantInfo p1)
	{
		if (p1 != null)
		{
			PlantInfos_.Add(p1.PlantInfos_);
			SeedEvents_.Add(p1.SeedEvents_);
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
			case 10u:
				PlantInfos_.AddEntriesFrom(p1, _repeated_PlantInfos_codec);
				break;
			case 18u:
				SeedEvents_.AddEntriesFrom(p1, _repeated_SeedEvents_codec);
				break;
			}
		}
	}
}
