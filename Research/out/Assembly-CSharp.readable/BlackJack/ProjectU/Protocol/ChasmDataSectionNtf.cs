using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChasmDataSectionNtf : IMessage<ChasmDataSectionNtf>, IMessage, IEquatable<ChasmDataSectionNtf>, IDeepCloneable<ChasmDataSectionNtf>
{
	private static readonly MessageParser<ChasmDataSectionNtf> _parser = new MessageParser<ChasmDataSectionNtf>(() => new ChasmDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ChasmInfosFieldNumber = 2;

	private static readonly MapField<int, ProSelfChasmInfo>.Codec _map_ChasmInfos_codec = new MapField<int, ProSelfChasmInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProSelfChasmInfo.Parser), 18u);

	private readonly MapField<int, ProSelfChasmInfo> ChasmInfos_ = new MapField<int, ProSelfChasmInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ChasmDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(38);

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
	public MapField<int, ProSelfChasmInfo> ChasmInfos => ChasmInfos_;

	[DebuggerNonUserCode]
	public ChasmDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChasmDataSectionNtf(ChasmDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		ChasmInfos_ = p1.ChasmInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmDataSectionNtf Clone()
	{
		return new ChasmDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChasmDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmDataSectionNtf p1)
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
		if (!ChasmInfos.Equals(p1.ChasmInfos))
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
		num ^= ChasmInfos.GetHashCode();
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
		ChasmInfos_.WriteTo(p1, _map_ChasmInfos_codec);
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
		num += ChasmInfos_.CalculateSize(_map_ChasmInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChasmDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			ChasmInfos_.Add(p1.ChasmInfos_);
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
				ChasmInfos_.AddEntriesFrom(p1, _map_ChasmInfos_codec);
				break;
			}
		}
	}
}
