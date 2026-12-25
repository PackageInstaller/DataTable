using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StarShiftDataSectionNtf : IMessage<StarShiftDataSectionNtf>, IMessage, IEquatable<StarShiftDataSectionNtf>, IDeepCloneable<StarShiftDataSectionNtf>
{
	private static readonly MessageParser<StarShiftDataSectionNtf> _parser = new MessageParser<StarShiftDataSectionNtf>(() => new StarShiftDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int InitializedFieldNumber = 2;

	private bool Initialized_;

	public const int CanGetReturnMaterialsFieldNumber = 3;

	private bool CanGetReturnMaterials_;

	public const int CultivateInfosFieldNumber = 4;

	private static readonly FieldCodec<ProActorSignCultivateInfo> _repeated_CultivateInfos_codec = FieldCodec.ForMessage(34u, ProActorSignCultivateInfo.Parser);

	private readonly RepeatedField<ProActorSignCultivateInfo> CultivateInfos_ = new RepeatedField<ProActorSignCultivateInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<StarShiftDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(77);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Initialized
	{
		get
		{
			return Initialized_;
		}
		set
		{
			Initialized_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanGetReturnMaterials
	{
		get
		{
			return CanGetReturnMaterials_;
		}
		set
		{
			CanGetReturnMaterials_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProActorSignCultivateInfo> CultivateInfos => CultivateInfos_;

	[DebuggerNonUserCode]
	public StarShiftDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public StarShiftDataSectionNtf(StarShiftDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Initialized_ = p1.Initialized_;
		CanGetReturnMaterials_ = p1.CanGetReturnMaterials_;
		CultivateInfos_ = p1.CultivateInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StarShiftDataSectionNtf Clone()
	{
		return new StarShiftDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StarShiftDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(StarShiftDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (Initialized != p1.Initialized)
		{
			return false;
		}
		if (CanGetReturnMaterials != p1.CanGetReturnMaterials)
		{
			return false;
		}
		if (!CultivateInfos_.Equals(p1.CultivateInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (Initialized)
		{
			num ^= Initialized.GetHashCode();
		}
		if (CanGetReturnMaterials)
		{
			num ^= CanGetReturnMaterials.GetHashCode();
		}
		num ^= CultivateInfos_.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (Initialized)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Initialized);
		}
		if (CanGetReturnMaterials)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(CanGetReturnMaterials);
		}
		CultivateInfos_.WriteTo(p1, _repeated_CultivateInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (Initialized)
		{
			num += 2;
		}
		if (CanGetReturnMaterials)
		{
			num += 2;
		}
		num += CultivateInfos_.CalculateSize(_repeated_CultivateInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StarShiftDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.Initialized)
			{
				Initialized = p1.Initialized;
			}
			if (p1.CanGetReturnMaterials)
			{
				CanGetReturnMaterials = p1.CanGetReturnMaterials;
			}
			CultivateInfos_.Add(p1.CultivateInfos_);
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
				Version = p1.ReadUInt32();
				break;
			case 16u:
				Initialized = p1.ReadBool();
				break;
			case 24u:
				CanGetReturnMaterials = p1.ReadBool();
				break;
			case 34u:
				CultivateInfos_.AddEntriesFrom(p1, _repeated_CultivateInfos_codec);
				break;
			}
		}
	}
}
