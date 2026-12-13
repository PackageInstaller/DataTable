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
	public ProGuildActivityDSInfo(ProGuildActivityDSInfo _1)
		: this()
	{
		ActivityInfos_ = _1.ActivityInfos_.Clone();
		LastSuccessExpeditionLevelId_ = _1.LastSuccessExpeditionLevelId_;
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildActivityDSInfo Clone()
	{
		return new ProGuildActivityDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildActivityDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildActivityDSInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ActivityInfos_.Equals(_1.ActivityInfos_))
		{
			return false;
		}
		if (LastSuccessExpeditionLevelId != _1.LastSuccessExpeditionLevelId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		ActivityInfos_.WriteTo(_1, _repeated_ActivityInfos_codec);
		if (LastSuccessExpeditionLevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LastSuccessExpeditionLevelId);
		}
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
	public void MergeFrom(ProGuildActivityDSInfo _1)
	{
		if (_1 != null)
		{
			ActivityInfos_.Add(_1.ActivityInfos_);
			if (_1.LastSuccessExpeditionLevelId != 0)
			{
				LastSuccessExpeditionLevelId = _1.LastSuccessExpeditionLevelId;
			}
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
				ActivityInfos_.AddEntriesFrom(_1, _repeated_ActivityInfos_codec);
				break;
			case 16u:
				LastSuccessExpeditionLevelId = _1.ReadInt32();
				break;
			case 24u:
				Version = _1.ReadInt32();
				break;
			}
		}
	}
}
