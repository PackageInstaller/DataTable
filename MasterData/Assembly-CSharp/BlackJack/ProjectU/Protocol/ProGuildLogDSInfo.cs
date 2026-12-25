using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildLogDSInfo : IMessage<ProGuildLogDSInfo>, IMessage, IEquatable<ProGuildLogDSInfo>, IDeepCloneable<ProGuildLogDSInfo>
{
	private static readonly MessageParser<ProGuildLogDSInfo> _parser = new MessageParser<ProGuildLogDSInfo>(() => new ProGuildLogDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int LogInfosFieldNumber = 1;

	private static readonly FieldCodec<ProGuildLogInfo> _repeated_LogInfos_codec = FieldCodec.ForMessage(10u, ProGuildLogInfo.Parser);

	private readonly RepeatedField<ProGuildLogInfo> LogInfos_ = new RepeatedField<ProGuildLogInfo>();

	public const int VersionFieldNumber = 2;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildLogDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildLogInfo> LogInfos => LogInfos_;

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
	public ProGuildLogDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildLogDSInfo(ProGuildLogDSInfo p1)
		: this()
	{
		LogInfos_ = p1.LogInfos_.Clone();
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildLogDSInfo Clone()
	{
		return new ProGuildLogDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildLogDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildLogDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!LogInfos_.Equals(p1.LogInfos_))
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
		num ^= LogInfos_.GetHashCode();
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
		LogInfos_.WriteTo(p1, _repeated_LogInfos_codec);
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
		num += LogInfos_.CalculateSize(_repeated_LogInfos_codec);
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
	public void MergeFrom(ProGuildLogDSInfo p1)
	{
		if (p1 != null)
		{
			LogInfos_.Add(p1.LogInfos_);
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
				LogInfos_.AddEntriesFrom(p1, _repeated_LogInfos_codec);
				break;
			case 16u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
