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
	public ChasmDataSectionNtf(ChasmDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		ChasmInfos_ = _1.ChasmInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmDataSectionNtf Clone()
	{
		return new ChasmDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChasmDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmDataSectionNtf _1)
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
		if (!ChasmInfos.Equals(_1.ChasmInfos))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		ChasmInfos_.WriteTo(_1, _map_ChasmInfos_codec);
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
		num += ChasmInfos_.CalculateSize(_map_ChasmInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChasmDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			ChasmInfos_.Add(_1.ChasmInfos_);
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
				ChasmInfos_.AddEntriesFrom(_1, _map_ChasmInfos_codec);
				break;
			}
		}
	}
}
