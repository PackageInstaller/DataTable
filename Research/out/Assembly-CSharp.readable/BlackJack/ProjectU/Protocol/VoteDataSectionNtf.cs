using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoteDataSectionNtf : IMessage<VoteDataSectionNtf>, IMessage, IEquatable<VoteDataSectionNtf>, IDeepCloneable<VoteDataSectionNtf>
{
	private static readonly MessageParser<VoteDataSectionNtf> _parser = new MessageParser<VoteDataSectionNtf>(() => new VoteDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int VoteInfosFieldNumber = 2;

	private static readonly FieldCodec<ProVoteEntryInfo> _repeated_VoteInfos_codec = FieldCodec.ForMessage(18u, ProVoteEntryInfo.Parser);

	private readonly RepeatedField<ProVoteEntryInfo> VoteInfos_ = new RepeatedField<ProVoteEntryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<VoteDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(97);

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
	public RepeatedField<ProVoteEntryInfo> VoteInfos => VoteInfos_;

	[DebuggerNonUserCode]
	public VoteDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public VoteDataSectionNtf(VoteDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		VoteInfos_ = p1.VoteInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoteDataSectionNtf Clone()
	{
		return new VoteDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as VoteDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoteDataSectionNtf p1)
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
		if (!VoteInfos_.Equals(p1.VoteInfos_))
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
		num ^= VoteInfos_.GetHashCode();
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
		VoteInfos_.WriteTo(p1, _repeated_VoteInfos_codec);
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
		num += VoteInfos_.CalculateSize(_repeated_VoteInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VoteDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			VoteInfos_.Add(p1.VoteInfos_);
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
				VoteInfos_.AddEntriesFrom(p1, _repeated_VoteInfos_codec);
				break;
			}
		}
	}
}
