using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMissionDSInfo : IMessage<ProGuildMissionDSInfo>, IMessage, IEquatable<ProGuildMissionDSInfo>, IDeepCloneable<ProGuildMissionDSInfo>
{
	private static readonly MessageParser<ProGuildMissionDSInfo> _parser = new MessageParser<ProGuildMissionDSInfo>(() => new ProGuildMissionDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int MissionInfosFieldNumber = 1;

	private static readonly FieldCodec<ProGuildMissionInfo> _repeated_MissionInfos_codec = FieldCodec.ForMessage(10u, ProGuildMissionInfo.Parser);

	private readonly RepeatedField<ProGuildMissionInfo> MissionInfos_ = new RepeatedField<ProGuildMissionInfo>();

	public const int VersionFieldNumber = 3;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMissionDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildMissionInfo> MissionInfos => MissionInfos_;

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
	public ProGuildMissionDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMissionDSInfo(ProGuildMissionDSInfo p1)
		: this()
	{
		MissionInfos_ = p1.MissionInfos_.Clone();
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMissionDSInfo Clone()
	{
		return new ProGuildMissionDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMissionDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMissionDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!MissionInfos_.Equals(p1.MissionInfos_))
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
		num ^= MissionInfos_.GetHashCode();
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
		MissionInfos_.WriteTo(p1, _repeated_MissionInfos_codec);
		if (Version != 0)
		{
			p1.WriteRawTag(24);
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
		num += MissionInfos_.CalculateSize(_repeated_MissionInfos_codec);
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
	public void MergeFrom(ProGuildMissionDSInfo p1)
	{
		if (p1 != null)
		{
			MissionInfos_.Add(p1.MissionInfos_);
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
				MissionInfos_.AddEntriesFrom(p1, _repeated_MissionInfos_codec);
				break;
			case 24u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
