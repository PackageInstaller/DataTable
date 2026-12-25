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
	public ChatDataSectionNtf(ChatDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		BannedTime_ = p1.BannedTime_;
		BannedReason_ = p1.BannedReason_;
		BannedType_ = p1.BannedType_;
		ChatReportEntries_ = p1.ChatReportEntries_.Clone();
		RecentChatPlayerList_ = p1.RecentChatPlayerList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatDataSectionNtf Clone()
	{
		return new ChatDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatDataSectionNtf p1)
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
		if (BannedTime != p1.BannedTime)
		{
			return false;
		}
		if (BannedReason != p1.BannedReason)
		{
			return false;
		}
		if (BannedType != p1.BannedType)
		{
			return false;
		}
		if (!ChatReportEntries_.Equals(p1.ChatReportEntries_))
		{
			return false;
		}
		if (!RecentChatPlayerList_.Equals(p1.RecentChatPlayerList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (BannedTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(BannedTime);
		}
		if (BannedReason.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BannedReason);
		}
		if (BannedType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BannedType);
		}
		ChatReportEntries_.WriteTo(p1, _repeated_ChatReportEntries_codec);
		RecentChatPlayerList_.WriteTo(p1, _repeated_RecentChatPlayerList_codec);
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
	public void MergeFrom(ChatDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.BannedTime != 0L)
			{
				BannedTime = p1.BannedTime;
			}
			if (p1.BannedReason.Length != 0)
			{
				BannedReason = p1.BannedReason;
			}
			if (p1.BannedType != 0)
			{
				BannedType = p1.BannedType;
			}
			ChatReportEntries_.Add(p1.ChatReportEntries_);
			RecentChatPlayerList_.Add(p1.RecentChatPlayerList_);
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
			case 16u:
				BannedTime = p1.ReadInt64();
				break;
			case 26u:
				BannedReason = p1.ReadString();
				break;
			case 32u:
				BannedType = p1.ReadInt32();
				break;
			case 42u:
				ChatReportEntries_.AddEntriesFrom(p1, _repeated_ChatReportEntries_codec);
				break;
			case 50u:
				RecentChatPlayerList_.AddEntriesFrom(p1, _repeated_RecentChatPlayerList_codec);
				break;
			}
		}
	}
}
