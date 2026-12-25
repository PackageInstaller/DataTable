using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMomentDSInfo : IMessage<ProGuildMomentDSInfo>, IMessage, IEquatable<ProGuildMomentDSInfo>, IDeepCloneable<ProGuildMomentDSInfo>
{
	private static readonly MessageParser<ProGuildMomentDSInfo> _parser = new MessageParser<ProGuildMomentDSInfo>(() => new ProGuildMomentDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int MomentInfosFieldNumber = 1;

	private static readonly FieldCodec<ProGuildMomentInfo> _repeated_MomentInfos_codec = FieldCodec.ForMessage(10u, ProGuildMomentInfo.Parser);

	private readonly RepeatedField<ProGuildMomentInfo> MomentInfos_ = new RepeatedField<ProGuildMomentInfo>();

	public const int VersionFieldNumber = 2;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMomentDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildMomentInfo> MomentInfos => MomentInfos_;

	[DebuggerNonUserCode]
	public int Version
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
	public ProGuildMomentDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMomentDSInfo(ProGuildMomentDSInfo p1)
		: this()
	{
		MomentInfos_ = p1.MomentInfos_.Clone();
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMomentDSInfo Clone()
	{
		return new ProGuildMomentDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMomentDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMomentDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!MomentInfos_.Equals(p1.MomentInfos_))
		{
			return false;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MomentInfos_.GetHashCode();
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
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
		MomentInfos_.WriteTo(p1, _repeated_MomentInfos_codec);
		if (Version != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Version);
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
		num += MomentInfos_.CalculateSize(_repeated_MomentInfos_codec);
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildMomentDSInfo p1)
	{
		if (p1 != null)
		{
			MomentInfos_.Add(p1.MomentInfos_);
			if (p1.Version != 0)
			{
				Version = p1.Version;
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
			case 10u:
				MomentInfos_.AddEntriesFrom(p1, _repeated_MomentInfos_codec);
				break;
			case 16u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
