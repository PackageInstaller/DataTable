using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildActivityDSInfo : IMessage<ProGuildActivityDSInfo>, IMessage, IEquatable<ProGuildActivityDSInfo>, IDeepCloneable<ProGuildActivityDSInfo>
{
	private static readonly MessageParser<ProGuildActivityDSInfo> _parser = new MessageParser<ProGuildActivityDSInfo>(() => new ProGuildActivityDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityInfosFieldNumber = 1;

	private static readonly FieldCodec<ProGuildActivityInfo> _repeated_ActivityInfos_codec = FieldCodec.ForMessage(10u, ProGuildActivityInfo.Parser);

	private readonly RepeatedField<ProGuildActivityInfo> ActivityInfos_ = new RepeatedField<ProGuildActivityInfo>();

	public const int LastSuccessExpeditionLevelIdFieldNumber = 2;

	private int LastSuccessExpeditionLevelId_;

	public const int VersionFieldNumber = 3;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildActivityDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildActivityInfo> ActivityInfos => ActivityInfos_;

	[DebuggerNonUserCode]
	public int LastSuccessExpeditionLevelId
	{
		get
		{
			return LastSuccessExpeditionLevelId_;
		}
		set
		{
			LastSuccessExpeditionLevelId_ = value;
		}
	}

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
	public ProGuildActivityDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildActivityDSInfo(ProGuildActivityDSInfo p1)
		: this()
	{
		ActivityInfos_ = p1.ActivityInfos_.Clone();
		LastSuccessExpeditionLevelId_ = p1.LastSuccessExpeditionLevelId_;
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildActivityDSInfo Clone()
	{
		return new ProGuildActivityDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildActivityDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildActivityDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ActivityInfos_.Equals(p1.ActivityInfos_))
		{
			return false;
		}
		if (LastSuccessExpeditionLevelId != p1.LastSuccessExpeditionLevelId)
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
		num ^= ActivityInfos_.GetHashCode();
		if (LastSuccessExpeditionLevelId != 0)
		{
			num ^= LastSuccessExpeditionLevelId.GetHashCode();
		}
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
		ActivityInfos_.WriteTo(p1, _repeated_ActivityInfos_codec);
		if (LastSuccessExpeditionLevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LastSuccessExpeditionLevelId);
		}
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
		num += ActivityInfos_.CalculateSize(_repeated_ActivityInfos_codec);
		if (LastSuccessExpeditionLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastSuccessExpeditionLevelId);
		}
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
	public void MergeFrom(ProGuildActivityDSInfo p1)
	{
		if (p1 != null)
		{
			ActivityInfos_.Add(p1.ActivityInfos_);
			if (p1.LastSuccessExpeditionLevelId != 0)
			{
				LastSuccessExpeditionLevelId = p1.LastSuccessExpeditionLevelId;
			}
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
				ActivityInfos_.AddEntriesFrom(p1, _repeated_ActivityInfos_codec);
				break;
			case 16u:
				LastSuccessExpeditionLevelId = p1.ReadInt32();
				break;
			case 24u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
