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
	public ProHomeBuildingPlantInfo(ProHomeBuildingPlantInfo _1)
		: this()
	{
		PlantInfos_ = _1.PlantInfos_.Clone();
		SeedEvents_ = _1.SeedEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingPlantInfo Clone()
	{
		return new ProHomeBuildingPlantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeBuildingPlantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeBuildingPlantInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!PlantInfos_.Equals(_1.PlantInfos_))
		{
			return false;
		}
		if (!SeedEvents_.Equals(_1.SeedEvents_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		PlantInfos_.WriteTo(_1, _repeated_PlantInfos_codec);
		SeedEvents_.WriteTo(_1, _repeated_SeedEvents_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProHomeBuildingPlantInfo _1)
	{
		if (_1 != null)
		{
			PlantInfos_.Add(_1.PlantInfos_);
			SeedEvents_.Add(_1.SeedEvents_);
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
			case 10u:
				PlantInfos_.AddEntriesFrom(_1, _repeated_PlantInfos_codec);
				break;
			case 18u:
				SeedEvents_.AddEntriesFrom(_1, _repeated_SeedEvents_codec);
				break;
			}
		}
	}
}
