using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRelicBattleCompletedInfo : IMessage<ProRelicBattleCompletedInfo>, IMessage, IEquatable<ProRelicBattleCompletedInfo>, IDeepCloneable<ProRelicBattleCompletedInfo>
{
	private static readonly MessageParser<ProRelicBattleCompletedInfo> _parser = new MessageParser<ProRelicBattleCompletedInfo>(() => new ProRelicBattleCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int RecordInfosFieldNumber = 3;

	private static readonly FieldCodec<ProRelicBattleLevelRecordInfo> _repeated_RecordInfos_codec = FieldCodec.ForMessage(26u, ProRelicBattleLevelRecordInfo.Parser);

	private readonly RepeatedField<ProRelicBattleLevelRecordInfo> RecordInfos_ = new RepeatedField<ProRelicBattleLevelRecordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRelicBattleCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProRelicBattleLevelRecordInfo> RecordInfos => RecordInfos_;

	[DebuggerNonUserCode]
	public ProRelicBattleCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRelicBattleCompletedInfo(ProRelicBattleCompletedInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		EntryId_ = p1.EntryId_;
		RecordInfos_ = p1.RecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleCompletedInfo Clone()
	{
		return new ProRelicBattleCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRelicBattleCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!RecordInfos_.Equals(p1.RecordInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		num ^= RecordInfos_.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		RecordInfos_.WriteTo(p1, _repeated_RecordInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		num += RecordInfos_.CalculateSize(_repeated_RecordInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRelicBattleCompletedInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			RecordInfos_.Add(p1.RecordInfos_);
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
				UserId = p1.ReadString();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 26u:
				RecordInfos_.AddEntriesFrom(p1, _repeated_RecordInfos_codec);
				break;
			}
		}
	}
}
