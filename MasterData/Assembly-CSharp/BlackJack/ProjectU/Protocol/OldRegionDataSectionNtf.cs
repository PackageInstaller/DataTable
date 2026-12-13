using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OldRegionDataSectionNtf : IMessage<OldRegionDataSectionNtf>, IMessage, IEquatable<OldRegionDataSectionNtf>, IDeepCloneable<OldRegionDataSectionNtf>
{
	private static readonly MessageParser<OldRegionDataSectionNtf> _parser = new MessageParser<OldRegionDataSectionNtf>(() => new OldRegionDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PassedLeveInfosFieldNumber = 2;

	private static readonly FieldCodec<ProOldRegionLevelInfo> _repeated_PassedLeveInfos_codec = FieldCodec.ForMessage(18u, ProOldRegionLevelInfo.Parser);

	private readonly RepeatedField<ProOldRegionLevelInfo> PassedLeveInfos_ = new RepeatedField<ProOldRegionLevelInfo>();

	public const int CopyInfosFieldNumber = 3;

	private static readonly FieldCodec<ProOldRegionCopyInfo> _repeated_CopyInfos_codec = FieldCodec.ForMessage(26u, ProOldRegionCopyInfo.Parser);

	private readonly RepeatedField<ProOldRegionCopyInfo> CopyInfos_ = new RepeatedField<ProOldRegionCopyInfo>();

	public const int HighestInfosFieldNumber = 4;

	private static readonly FieldCodec<ProOldRegionHighestInfo> _repeated_HighestInfos_codec = FieldCodec.ForMessage(34u, ProOldRegionHighestInfo.Parser);

	private readonly RepeatedField<ProOldRegionHighestInfo> HighestInfos_ = new RepeatedField<ProOldRegionHighestInfo>();

	public const int IsHighestInfosInitFieldNumber = 5;

	private bool IsHighestInfosInit_;

	[DebuggerNonUserCode]
	public static MessageParser<OldRegionDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(39);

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
	public RepeatedField<ProOldRegionLevelInfo> PassedLeveInfos => PassedLeveInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProOldRegionCopyInfo> CopyInfos => CopyInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProOldRegionHighestInfo> HighestInfos => HighestInfos_;

	[DebuggerNonUserCode]
	public bool IsHighestInfosInit
	{
		get
		{
			return IsHighestInfosInit_;
		}
		set
		{
			IsHighestInfosInit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OldRegionDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public OldRegionDataSectionNtf(OldRegionDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		PassedLeveInfos_ = _1.PassedLeveInfos_.Clone();
		CopyInfos_ = _1.CopyInfos_.Clone();
		HighestInfos_ = _1.HighestInfos_.Clone();
		IsHighestInfosInit_ = _1.IsHighestInfosInit_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldRegionDataSectionNtf Clone()
	{
		return new OldRegionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OldRegionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldRegionDataSectionNtf _1)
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
		if (!PassedLeveInfos_.Equals(_1.PassedLeveInfos_))
		{
			return false;
		}
		if (!CopyInfos_.Equals(_1.CopyInfos_))
		{
			return false;
		}
		if (!HighestInfos_.Equals(_1.HighestInfos_))
		{
			return false;
		}
		if (IsHighestInfosInit != _1.IsHighestInfosInit)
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
		num ^= PassedLeveInfos_.GetHashCode();
		num ^= CopyInfos_.GetHashCode();
		num ^= HighestInfos_.GetHashCode();
		if (IsHighestInfosInit)
		{
			num ^= IsHighestInfosInit.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		PassedLeveInfos_.WriteTo(_1, _repeated_PassedLeveInfos_codec);
		CopyInfos_.WriteTo(_1, _repeated_CopyInfos_codec);
		HighestInfos_.WriteTo(_1, _repeated_HighestInfos_codec);
		if (IsHighestInfosInit)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsHighestInfosInit);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += PassedLeveInfos_.CalculateSize(_repeated_PassedLeveInfos_codec);
		num += CopyInfos_.CalculateSize(_repeated_CopyInfos_codec);
		num += HighestInfos_.CalculateSize(_repeated_HighestInfos_codec);
		if (IsHighestInfosInit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OldRegionDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			PassedLeveInfos_.Add(_1.PassedLeveInfos_);
			CopyInfos_.Add(_1.CopyInfos_);
			HighestInfos_.Add(_1.HighestInfos_);
			if (_1.IsHighestInfosInit)
			{
				IsHighestInfosInit = _1.IsHighestInfosInit;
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				PassedLeveInfos_.AddEntriesFrom(_1, _repeated_PassedLeveInfos_codec);
				break;
			case 26u:
				CopyInfos_.AddEntriesFrom(_1, _repeated_CopyInfos_codec);
				break;
			case 34u:
				HighestInfos_.AddEntriesFrom(_1, _repeated_HighestInfos_codec);
				break;
			case 40u:
				IsHighestInfosInit = _1.ReadBool();
				break;
			}
		}
	}
}
