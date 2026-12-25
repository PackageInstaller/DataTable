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
	public RelicBattleRecordGetAck(RelicBattleRecordGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		RType_ = p1.RType_;
		CompleteType_ = p1.CompleteType_;
		TotalUserInfos_ = p1.TotalUserInfos_.Clone();
		CharUserInfos_ = p1.CharUserInfos_.Clone();
		SkillUserInfos_ = p1.SkillUserInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleRecordGetAck Clone()
	{
		return new RelicBattleRecordGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RelicBattleRecordGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleRecordGetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (RType != p1.RType)
		{
			return false;
		}
		if (CompleteType != p1.CompleteType)
		{
			return false;
		}
		if (!TotalUserInfos_.Equals(p1.TotalUserInfos_))
		{
			return false;
		}
		if (!CharUserInfos_.Equals(p1.CharUserInfos_))
		{
			return false;
		}
		if (!SkillUserInfos_.Equals(p1.SkillUserInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (RType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RType);
		}
		if (CompleteType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CompleteType);
		}
		TotalUserInfos_.WriteTo(p1, _repeated_TotalUserInfos_codec);
		CharUserInfos_.WriteTo(p1, _repeated_CharUserInfos_codec);
		SkillUserInfos_.WriteTo(p1, _repeated_SkillUserInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(RelicBattleRecordGetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.RType != 0)
			{
				RType = p1.RType;
			}
			if (p1.CompleteType != 0)
			{
				CompleteType = p1.CompleteType;
			}
			TotalUserInfos_.Add(p1.TotalUserInfos_);
			CharUserInfos_.Add(p1.CharUserInfos_);
			SkillUserInfos_.Add(p1.SkillUserInfos_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				RType = p1.ReadInt32();
				break;
			case 32u:
				CompleteType = p1.ReadInt32();
				break;
			case 42u:
				TotalUserInfos_.AddEntriesFrom(p1, _repeated_TotalUserInfos_codec);
				break;
			case 50u:
				CharUserInfos_.AddEntriesFrom(p1, _repeated_CharUserInfos_codec);
				break;
			case 58u:
				SkillUserInfos_.AddEntriesFrom(p1, _repeated_SkillUserInfos_codec);
				break;
			}
		}
	}
}
