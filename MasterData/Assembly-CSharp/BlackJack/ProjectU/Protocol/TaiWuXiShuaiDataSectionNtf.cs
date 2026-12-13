using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiDataSectionNtf : IMessage<TaiWuXiShuaiDataSectionNtf>, IMessage, IEquatable<TaiWuXiShuaiDataSectionNtf>, IDeepCloneable<TaiWuXiShuaiDataSectionNtf>
{
	private static readonly MessageParser<TaiWuXiShuaiDataSectionNtf> _parser = new MessageParser<TaiWuXiShuaiDataSectionNtf>(() => new TaiWuXiShuaiDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntriesFieldNumber = 2;

	private static readonly FieldCodec<ProTaiWuXiShuaiEntryInfo> _repeated_Entries_codec = FieldCodec.ForMessage(18u, ProTaiWuXiShuaiEntryInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiEntryInfo> Entries_ = new RepeatedField<ProTaiWuXiShuaiEntryInfo>();

	public const int ServerUtcOffsetHoursFieldNumber = 3;

	private double ServerUtcOffsetHours_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(109);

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
	public RepeatedField<ProTaiWuXiShuaiEntryInfo> Entries => Entries_;

	[DebuggerNonUserCode]
	public double ServerUtcOffsetHours
	{
		get
		{
			return ServerUtcOffsetHours_;
		}
		set
		{
			ServerUtcOffsetHours_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiDataSectionNtf(TaiWuXiShuaiDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Entries_ = _1.Entries_.Clone();
		ServerUtcOffsetHours_ = _1.ServerUtcOffsetHours_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiDataSectionNtf Clone()
	{
		return new TaiWuXiShuaiDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiDataSectionNtf _1)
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
		if (!Entries_.Equals(_1.Entries_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(ServerUtcOffsetHours, _1.ServerUtcOffsetHours))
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
		num ^= Entries_.GetHashCode();
		if (ServerUtcOffsetHours != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(ServerUtcOffsetHours);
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
		Entries_.WriteTo(_1, _repeated_Entries_codec);
		if (ServerUtcOffsetHours != 0.0)
		{
			_1.WriteRawTag(25);
			_1.WriteDouble(ServerUtcOffsetHours);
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
		num += Entries_.CalculateSize(_repeated_Entries_codec);
		if (ServerUtcOffsetHours != 0.0)
		{
			num += 9;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			Entries_.Add(_1.Entries_);
			if (_1.ServerUtcOffsetHours != 0.0)
			{
				ServerUtcOffsetHours = _1.ServerUtcOffsetHours;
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
				Entries_.AddEntriesFrom(_1, _repeated_Entries_codec);
				break;
			case 25u:
				ServerUtcOffsetHours = _1.ReadDouble();
				break;
			}
		}
	}
}
