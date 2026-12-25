using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProgressRewardDataSectionNtf : IMessage<ProgressRewardDataSectionNtf>, IMessage, IEquatable<ProgressRewardDataSectionNtf>, IDeepCloneable<ProgressRewardDataSectionNtf>
{
	private static readonly MessageParser<ProgressRewardDataSectionNtf> _parser = new MessageParser<ProgressRewardDataSectionNtf>(() => new ProgressRewardDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ProgressRewardInfosFieldNumber = 2;

	private static readonly FieldCodec<ProProgressRewardInfo> _repeated_ProgressRewardInfos_codec = FieldCodec.ForMessage(18u, ProProgressRewardInfo.Parser);

	private readonly RepeatedField<ProProgressRewardInfo> ProgressRewardInfos_ = new RepeatedField<ProProgressRewardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProgressRewardDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(67);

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
	public RepeatedField<ProProgressRewardInfo> ProgressRewardInfos => ProgressRewardInfos_;

	[DebuggerNonUserCode]
	public ProgressRewardDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ProgressRewardDataSectionNtf(ProgressRewardDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		ProgressRewardInfos_ = p1.ProgressRewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProgressRewardDataSectionNtf Clone()
	{
		return new ProgressRewardDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProgressRewardDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProgressRewardDataSectionNtf p1)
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
		if (!ProgressRewardInfos_.Equals(p1.ProgressRewardInfos_))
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
		num ^= ProgressRewardInfos_.GetHashCode();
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
		ProgressRewardInfos_.WriteTo(p1, _repeated_ProgressRewardInfos_codec);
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
		num += ProgressRewardInfos_.CalculateSize(_repeated_ProgressRewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProgressRewardDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			ProgressRewardInfos_.Add(p1.ProgressRewardInfos_);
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
				ProgressRewardInfos_.AddEntriesFrom(p1, _repeated_ProgressRewardInfos_codec);
				break;
			}
		}
	}
}
