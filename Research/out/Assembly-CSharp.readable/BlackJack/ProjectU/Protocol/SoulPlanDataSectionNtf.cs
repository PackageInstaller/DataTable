using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulPlanDataSectionNtf : IMessage<SoulPlanDataSectionNtf>, IMessage, IEquatable<SoulPlanDataSectionNtf>, IDeepCloneable<SoulPlanDataSectionNtf>
{
	private static readonly MessageParser<SoulPlanDataSectionNtf> _parser = new MessageParser<SoulPlanDataSectionNtf>(() => new SoulPlanDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int SoulPlanInfosFieldNumber = 2;

	private static readonly FieldCodec<ProSoulPlanInfo> _repeated_SoulPlanInfos_codec = FieldCodec.ForMessage(18u, ProSoulPlanInfo.Parser);

	private readonly RepeatedField<ProSoulPlanInfo> SoulPlanInfos_ = new RepeatedField<ProSoulPlanInfo>();

	public const int FilterPlanInfosFieldNumber = 3;

	private static readonly FieldCodec<ProSoulFilterPlanInfo> _repeated_FilterPlanInfos_codec = FieldCodec.ForMessage(26u, ProSoulFilterPlanInfo.Parser);

	private readonly RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos_ = new RepeatedField<ProSoulFilterPlanInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulPlanDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(41);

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
	public RepeatedField<ProSoulPlanInfo> SoulPlanInfos => SoulPlanInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos => FilterPlanInfos_;

	[DebuggerNonUserCode]
	public SoulPlanDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SoulPlanDataSectionNtf(SoulPlanDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		SoulPlanInfos_ = p1.SoulPlanInfos_.Clone();
		FilterPlanInfos_ = p1.FilterPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanDataSectionNtf Clone()
	{
		return new SoulPlanDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulPlanDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanDataSectionNtf p1)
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
		if (!SoulPlanInfos_.Equals(p1.SoulPlanInfos_))
		{
			return false;
		}
		if (!FilterPlanInfos_.Equals(p1.FilterPlanInfos_))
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
		num ^= SoulPlanInfos_.GetHashCode();
		num ^= FilterPlanInfos_.GetHashCode();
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
		SoulPlanInfos_.WriteTo(p1, _repeated_SoulPlanInfos_codec);
		FilterPlanInfos_.WriteTo(p1, _repeated_FilterPlanInfos_codec);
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
		num += SoulPlanInfos_.CalculateSize(_repeated_SoulPlanInfos_codec);
		num += FilterPlanInfos_.CalculateSize(_repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulPlanDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			SoulPlanInfos_.Add(p1.SoulPlanInfos_);
			FilterPlanInfos_.Add(p1.FilterPlanInfos_);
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
				SoulPlanInfos_.AddEntriesFrom(p1, _repeated_SoulPlanInfos_codec);
				break;
			case 26u:
				FilterPlanInfos_.AddEntriesFrom(p1, _repeated_FilterPlanInfos_codec);
				break;
			}
		}
	}
}
