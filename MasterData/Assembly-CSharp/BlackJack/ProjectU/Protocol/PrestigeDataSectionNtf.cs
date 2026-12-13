using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PrestigeDataSectionNtf : IMessage<PrestigeDataSectionNtf>, IMessage, IEquatable<PrestigeDataSectionNtf>, IDeepCloneable<PrestigeDataSectionNtf>
{
	private static readonly MessageParser<PrestigeDataSectionNtf> _parser = new MessageParser<PrestigeDataSectionNtf>(() => new PrestigeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int DistrictPrestigeInfoFieldNumber = 2;

	private static readonly FieldCodec<ProDistrictPrestigeInfo> _repeated_DistrictPrestigeInfo_codec = FieldCodec.ForMessage(18u, ProDistrictPrestigeInfo.Parser);

	private readonly RepeatedField<ProDistrictPrestigeInfo> DistrictPrestigeInfo_ = new RepeatedField<ProDistrictPrestigeInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PrestigeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(10);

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
	public RepeatedField<ProDistrictPrestigeInfo> DistrictPrestigeInfo => DistrictPrestigeInfo_;

	[DebuggerNonUserCode]
	public PrestigeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public PrestigeDataSectionNtf(PrestigeDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		DistrictPrestigeInfo_ = _1.DistrictPrestigeInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PrestigeDataSectionNtf Clone()
	{
		return new PrestigeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PrestigeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PrestigeDataSectionNtf _1)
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
		if (!DistrictPrestigeInfo_.Equals(_1.DistrictPrestigeInfo_))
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
		num ^= DistrictPrestigeInfo_.GetHashCode();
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
		DistrictPrestigeInfo_.WriteTo(_1, _repeated_DistrictPrestigeInfo_codec);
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
		num += DistrictPrestigeInfo_.CalculateSize(_repeated_DistrictPrestigeInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PrestigeDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			DistrictPrestigeInfo_.Add(_1.DistrictPrestigeInfo_);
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
				DistrictPrestigeInfo_.AddEntriesFrom(_1, _repeated_DistrictPrestigeInfo_codec);
				break;
			}
		}
	}
}
