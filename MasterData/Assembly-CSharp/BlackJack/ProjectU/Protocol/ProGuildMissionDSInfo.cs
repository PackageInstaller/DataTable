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
	public ProGuildMissionDSInfo(ProGuildMissionDSInfo _1)
		: this()
	{
		MissionInfos_ = _1.MissionInfos_.Clone();
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMissionDSInfo Clone()
	{
		return new ProGuildMissionDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildMissionDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMissionDSInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!MissionInfos_.Equals(_1.MissionInfos_))
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		MissionInfos_.WriteTo(_1, _repeated_MissionInfos_codec);
		if (Version != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Version);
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
	public void MergeFrom(ProGuildMissionDSInfo _1)
	{
		if (_1 != null)
		{
			MissionInfos_.Add(_1.MissionInfos_);
			if (_1.Version != 0)
			{
				Version = _1.Version;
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
			case 10u:
				MissionInfos_.AddEntriesFrom(_1, _repeated_MissionInfos_codec);
				break;
			case 24u:
				Version = _1.ReadInt32();
				break;
			}
		}
	}
}
