using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatDataSectionNtf : IMessage<ChatDataSectionNtf>, IMessage, IEquatable<ChatDataSectionNtf>, IDeepCloneable<ChatDataSectionNtf>
{
	private static readonly MessageParser<ChatDataSectionNtf> _parser = new MessageParser<ChatDataSectionNtf>(() => new ChatDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int BannedTimeFieldNumber = 2;

	private long BannedTime_;

	public const int BannedReasonFieldNumber = 3;

	private string BannedReason_ = "";

	public const int BannedTypeFieldNumber = 4;

	private int BannedType_;

	public const int ChatReportEntriesFieldNumber = 5;

	private static readonly FieldCodec<ProChatReportEntry> _repeated_ChatReportEntries_codec = FieldCodec.ForMessage(42u, ProChatReportEntry.Parser);

	private readonly RepeatedField<ProChatReportEntry> ChatReportEntries_ = new RepeatedField<ProChatReportEntry>();

	public const int RecentChatPlayerListFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_RecentChatPlayerList_codec = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> RecentChatPlayerList_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ChatDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(7);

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
	public long BannedTime
	{
		get
		{
			return BannedTime_;
		}
		set
		{
			BannedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BannedReason
	{
		get
		{
			return BannedReason_;
		}
		set
		{
			BannedReason_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BannedType
	{
		get
		{
			return BannedType_;
		}
		set
		{
			BannedType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProChatReportEntry> ChatReportEntries => ChatReportEntries_;

	[DebuggerNonUserCode]
	public RepeatedField<string> RecentChatPlayerList => RecentChatPlayerList_;

	[DebuggerNonUserCode]
	public ChatDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChatDataSectionNtf(ChatDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		BannedTime_ = _1.BannedTime_;
		BannedReason_ = _1.BannedReason_;
		BannedType_ = _1.BannedType_;
		ChatReportEntries_ = _1.ChatReportEntries_.Clone();
		RecentChatPlayerList_ = _1.RecentChatPlayerList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatDataSectionNtf Clone()
	{
		return new ChatDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChatDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatDataSectionNtf _1)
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
		if (BannedTime != _1.BannedTime)
		{
			return false;
		}
		if (BannedReason != _1.BannedReason)
		{
			return false;
		}
		if (BannedType != _1.BannedType)
		{
			return false;
		}
		if (!ChatReportEntries_.Equals(_1.ChatReportEntries_))
		{
			return false;
		}
		if (!RecentChatPlayerList_.Equals(_1.RecentChatPlayerList_))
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
		if (BannedTime != 0L)
		{
			num ^= BannedTime.GetHashCode();
		}
		if (BannedReason.Length != 0)
		{
			num ^= BannedReason.GetHashCode();
		}
		if (BannedType != 0)
		{
			num ^= BannedType.GetHashCode();
		}
		num ^= ChatReportEntries_.GetHashCode();
		num ^= RecentChatPlayerList_.GetHashCode();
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
		if (BannedTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(BannedTime);
		}
		if (BannedReason.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(BannedReason);
		}
		if (BannedType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BannedType);
		}
		ChatReportEntries_.WriteTo(_1, _repeated_ChatReportEntries_codec);
		RecentChatPlayerList_.WriteTo(_1, _repeated_RecentChatPlayerList_codec);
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
		if (BannedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BannedTime);
		}
		if (BannedReason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BannedReason);
		}
		if (BannedType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BannedType);
		}
		num += ChatReportEntries_.CalculateSize(_repeated_ChatReportEntries_codec);
		num += RecentChatPlayerList_.CalculateSize(_repeated_RecentChatPlayerList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.BannedTime != 0L)
			{
				BannedTime = _1.BannedTime;
			}
			if (_1.BannedReason.Length != 0)
			{
				BannedReason = _1.BannedReason;
			}
			if (_1.BannedType != 0)
			{
				BannedType = _1.BannedType;
			}
			ChatReportEntries_.Add(_1.ChatReportEntries_);
			RecentChatPlayerList_.Add(_1.RecentChatPlayerList_);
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
			case 16u:
				BannedTime = _1.ReadInt64();
				break;
			case 26u:
				BannedReason = _1.ReadString();
				break;
			case 32u:
				BannedType = _1.ReadInt32();
				break;
			case 42u:
				ChatReportEntries_.AddEntriesFrom(_1, _repeated_ChatReportEntries_codec);
				break;
			case 50u:
				RecentChatPlayerList_.AddEntriesFrom(_1, _repeated_RecentChatPlayerList_codec);
				break;
			}
		}
	}
}
