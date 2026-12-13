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
	public StarShiftDataSectionNtf(StarShiftDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Initialized_ = _1.Initialized_;
		CanGetReturnMaterials_ = _1.CanGetReturnMaterials_;
		CultivateInfos_ = _1.CultivateInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StarShiftDataSectionNtf Clone()
	{
		return new StarShiftDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as StarShiftDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(StarShiftDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (Initialized != _1.Initialized)
		{
			return false;
		}
		if (CanGetReturnMaterials != _1.CanGetReturnMaterials)
		{
			return false;
		}
		if (!CultivateInfos_.Equals(_1.CultivateInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (Initialized)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Initialized);
		}
		if (CanGetReturnMaterials)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(CanGetReturnMaterials);
		}
		CultivateInfos_.WriteTo(_1, _repeated_CultivateInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(StarShiftDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.Initialized)
			{
				Initialized = _1.Initialized;
			}
			if (_1.CanGetReturnMaterials)
			{
				CanGetReturnMaterials = _1.CanGetReturnMaterials;
			}
			CultivateInfos_.Add(_1.CultivateInfos_);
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
				Version = _1.ReadUInt32();
				break;
			case 16u:
				Initialized = _1.ReadBool();
				break;
			case 24u:
				CanGetReturnMaterials = _1.ReadBool();
				break;
			case 34u:
				CultivateInfos_.AddEntriesFrom(_1, _repeated_CultivateInfos_codec);
				break;
			}
		}
	}
}
