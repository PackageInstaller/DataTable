using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RelicBattleRecordGetAck : IMessage<RelicBattleRecordGetAck>, IMessage, IEquatable<RelicBattleRecordGetAck>, IDeepCloneable<RelicBattleRecordGetAck>
{
	private static readonly MessageParser<RelicBattleRecordGetAck> _parser = new MessageParser<RelicBattleRecordGetAck>(() => new RelicBattleRecordGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int RTypeFieldNumber = 3;

	private int RType_;

	public const int CompleteTypeFieldNumber = 4;

	private int CompleteType_;

	public const int TotalUserInfosFieldNumber = 5;

	private static readonly FieldCodec<ProRelicBattleCompletedInfo> _repeated_TotalUserInfos_codec = FieldCodec.ForMessage(42u, ProRelicBattleCompletedInfo.Parser);

	private readonly RepeatedField<ProRelicBattleCompletedInfo> TotalUserInfos_ = new RepeatedField<ProRelicBattleCompletedInfo>();

	public const int CharUserInfosFieldNumber = 6;

	private static readonly FieldCodec<ProRelicBattleCompletedInfo> _repeated_CharUserInfos_codec = FieldCodec.ForMessage(50u, ProRelicBattleCompletedInfo.Parser);

	private readonly RepeatedField<ProRelicBattleCompletedInfo> CharUserInfos_ = new RepeatedField<ProRelicBattleCompletedInfo>();

	public const int SkillUserInfosFieldNumber = 7;

	private static readonly FieldCodec<ProRelicBattleCompletedInfo> _repeated_SkillUserInfos_codec = FieldCodec.ForMessage(58u, ProRelicBattleCompletedInfo.Parser);

	private readonly RepeatedField<ProRelicBattleCompletedInfo> SkillUserInfos_ = new RepeatedField<ProRelicBattleCompletedInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<RelicBattleRecordGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public int RType
	{
		get
		{
			return RType_;
		}
		set
		{
			RType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteType
	{
		get
		{
			return CompleteType_;
		}
		set
		{
			CompleteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProRelicBattleCompletedInfo> TotalUserInfos => TotalUserInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProRelicBattleCompletedInfo> CharUserInfos => CharUserInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProRelicBattleCompletedInfo> SkillUserInfos => SkillUserInfos_;

	[DebuggerNonUserCode]
	public RelicBattleRecordGetAck()
	{
	}

	[DebuggerNonUserCode]
	public RelicBattleRecordGetAck(RelicBattleRecordGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		RType_ = _1.RType_;
		CompleteType_ = _1.CompleteType_;
		TotalUserInfos_ = _1.TotalUserInfos_.Clone();
		CharUserInfos_ = _1.CharUserInfos_.Clone();
		SkillUserInfos_ = _1.SkillUserInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleRecordGetAck Clone()
	{
		return new RelicBattleRecordGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RelicBattleRecordGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleRecordGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (RType != _1.RType)
		{
			return false;
		}
		if (CompleteType != _1.CompleteType)
		{
			return false;
		}
		if (!TotalUserInfos_.Equals(_1.TotalUserInfos_))
		{
			return false;
		}
		if (!CharUserInfos_.Equals(_1.CharUserInfos_))
		{
			return false;
		}
		if (!SkillUserInfos_.Equals(_1.SkillUserInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (RType != 0)
		{
			num ^= RType.GetHashCode();
		}
		if (CompleteType != 0)
		{
			num ^= CompleteType.GetHashCode();
		}
		num ^= TotalUserInfos_.GetHashCode();
		num ^= CharUserInfos_.GetHashCode();
		num ^= SkillUserInfos_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (RType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RType);
		}
		if (CompleteType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CompleteType);
		}
		TotalUserInfos_.WriteTo(_1, _repeated_TotalUserInfos_codec);
		CharUserInfos_.WriteTo(_1, _repeated_CharUserInfos_codec);
		SkillUserInfos_.WriteTo(_1, _repeated_SkillUserInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (RType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RType);
		}
		if (CompleteType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteType);
		}
		num += TotalUserInfos_.CalculateSize(_repeated_TotalUserInfos_codec);
		num += CharUserInfos_.CalculateSize(_repeated_CharUserInfos_codec);
		num += SkillUserInfos_.CalculateSize(_repeated_SkillUserInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RelicBattleRecordGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.RType != 0)
			{
				RType = _1.RType;
			}
			if (_1.CompleteType != 0)
			{
				CompleteType = _1.CompleteType;
			}
			TotalUserInfos_.Add(_1.TotalUserInfos_);
			CharUserInfos_.Add(_1.CharUserInfos_);
			SkillUserInfos_.Add(_1.SkillUserInfos_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				RType = _1.ReadInt32();
				break;
			case 32u:
				CompleteType = _1.ReadInt32();
				break;
			case 42u:
				TotalUserInfos_.AddEntriesFrom(_1, _repeated_TotalUserInfos_codec);
				break;
			case 50u:
				CharUserInfos_.AddEntriesFrom(_1, _repeated_CharUserInfos_codec);
				break;
			case 58u:
				SkillUserInfos_.AddEntriesFrom(_1, _repeated_SkillUserInfos_codec);
				break;
			}
		}
	}
}
