using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeBuildingPlantInfoUpdateNtf : IMessage<HomeBuildingPlantInfoUpdateNtf>, IMessage, IEquatable<HomeBuildingPlantInfoUpdateNtf>, IDeepCloneable<HomeBuildingPlantInfoUpdateNtf>
{
	private static readonly MessageParser<HomeBuildingPlantInfoUpdateNtf> _parser = new MessageParser<HomeBuildingPlantInfoUpdateNtf>(() => new HomeBuildingPlantInfoUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int PlantInfosFieldNumber = 1;

	private static readonly FieldCodec<ProHomePlantInfo> _repeated_PlantInfos_codec = FieldCodec.ForMessage(10u, ProHomePlantInfo.Parser);

	private readonly RepeatedField<ProHomePlantInfo> PlantInfos_ = new RepeatedField<ProHomePlantInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeBuildingPlantInfoUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantInfo> PlantInfos => PlantInfos_;

	[DebuggerNonUserCode]
	public HomeBuildingPlantInfoUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeBuildingPlantInfoUpdateNtf(HomeBuildingPlantInfoUpdateNtf p1)
		: this()
	{
		PlantInfos_ = p1.PlantInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeBuildingPlantInfoUpdateNtf Clone()
	{
		return new HomeBuildingPlantInfoUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeBuildingPlantInfoUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeBuildingPlantInfoUpdateNtf p1)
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PlantInfos_.GetHashCode();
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeBuildingPlantInfoUpdateNtf p1)
	{
		if (p1 != null)
		{
			PlantInfos_.Add(p1.PlantInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PlantInfos_.AddEntriesFrom(p1, _repeated_PlantInfos_codec);
			}
		}
	}
}
