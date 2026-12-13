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
	public ProRelicBattleCompletedInfo(ProRelicBattleCompletedInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		EntryId_ = _1.EntryId_;
		RecordInfos_ = _1.RecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleCompletedInfo Clone()
	{
		return new ProRelicBattleCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRelicBattleCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!RecordInfos_.Equals(_1.RecordInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		RecordInfos_.WriteTo(_1, _repeated_RecordInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProRelicBattleCompletedInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			RecordInfos_.Add(_1.RecordInfos_);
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
				UserId = _1.ReadString();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 26u:
				RecordInfos_.AddEntriesFrom(_1, _repeated_RecordInfos_codec);
				break;
			}
		}
	}
}
