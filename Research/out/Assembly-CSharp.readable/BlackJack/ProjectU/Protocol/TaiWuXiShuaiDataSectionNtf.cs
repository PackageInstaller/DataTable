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
	public TaiWuXiShuaiDataSectionNtf(TaiWuXiShuaiDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Entries_ = p1.Entries_.Clone();
		ServerUtcOffsetHours_ = p1.ServerUtcOffsetHours_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiDataSectionNtf Clone()
	{
		return new TaiWuXiShuaiDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiDataSectionNtf p1)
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
		if (!Entries_.Equals(p1.Entries_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(ServerUtcOffsetHours, p1.ServerUtcOffsetHours))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		Entries_.WriteTo(p1, _repeated_Entries_codec);
		if (ServerUtcOffsetHours != 0.0)
		{
			p1.WriteRawTag(25);
			p1.WriteDouble(ServerUtcOffsetHours);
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
	public void MergeFrom(TaiWuXiShuaiDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			Entries_.Add(p1.Entries_);
			if (p1.ServerUtcOffsetHours != 0.0)
			{
				ServerUtcOffsetHours = p1.ServerUtcOffsetHours;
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
				Entries_.AddEntriesFrom(p1, _repeated_Entries_codec);
				break;
			case 25u:
				ServerUtcOffsetHours = p1.ReadDouble();
				break;
			}
		}
	}
}
