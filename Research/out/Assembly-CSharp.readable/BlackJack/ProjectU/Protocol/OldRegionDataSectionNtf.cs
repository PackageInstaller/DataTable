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
	public OldRegionDataSectionNtf(OldRegionDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PassedLeveInfos_ = p1.PassedLeveInfos_.Clone();
		CopyInfos_ = p1.CopyInfos_.Clone();
		HighestInfos_ = p1.HighestInfos_.Clone();
		IsHighestInfosInit_ = p1.IsHighestInfosInit_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldRegionDataSectionNtf Clone()
	{
		return new OldRegionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OldRegionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldRegionDataSectionNtf p1)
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
		if (!PassedLeveInfos_.Equals(p1.PassedLeveInfos_))
		{
			return false;
		}
		if (!CopyInfos_.Equals(p1.CopyInfos_))
		{
			return false;
		}
		if (!HighestInfos_.Equals(p1.HighestInfos_))
		{
			return false;
		}
		if (IsHighestInfosInit != p1.IsHighestInfosInit)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		PassedLeveInfos_.WriteTo(p1, _repeated_PassedLeveInfos_codec);
		CopyInfos_.WriteTo(p1, _repeated_CopyInfos_codec);
		HighestInfos_.WriteTo(p1, _repeated_HighestInfos_codec);
		if (IsHighestInfosInit)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsHighestInfosInit);
		}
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
	public void MergeFrom(OldRegionDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			PassedLeveInfos_.Add(p1.PassedLeveInfos_);
			CopyInfos_.Add(p1.CopyInfos_);
			HighestInfos_.Add(p1.HighestInfos_);
			if (p1.IsHighestInfosInit)
			{
				IsHighestInfosInit = p1.IsHighestInfosInit;
			}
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
			case 18u:
				PassedLeveInfos_.AddEntriesFrom(p1, _repeated_PassedLeveInfos_codec);
				break;
			case 26u:
				CopyInfos_.AddEntriesFrom(p1, _repeated_CopyInfos_codec);
				break;
			case 34u:
				HighestInfos_.AddEntriesFrom(p1, _repeated_HighestInfos_codec);
				break;
			case 40u:
				IsHighestInfosInit = p1.ReadBool();
				break;
			}
		}
	}
}
