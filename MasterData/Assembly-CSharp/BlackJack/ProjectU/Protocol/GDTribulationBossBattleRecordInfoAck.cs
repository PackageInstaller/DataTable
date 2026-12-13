using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationBossBattleRecordInfoAck : IMessage<GDTribulationBossBattleRecordInfoAck>, IMessage, IEquatable<GDTribulationBossBattleRecordInfoAck>, IDeepCloneable<GDTribulationBossBattleRecordInfoAck>
{
	private static readonly MessageParser<GDTribulationBossBattleRecordInfoAck> _parser = new MessageParser<GDTribulationBossBattleRecordInfoAck>(() => new GDTribulationBossBattleRecordInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_UserId_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> UserId_ = new RepeatedField<string>();

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int ChallengeLevelIdFieldNumber = 4;

	private int ChallengeLevelId_;

	public const int RecordInfosFieldNumber = 5;

	private static readonly FieldCodec<ProGDTribulationBossBattleCompletedInfo> _repeated_RecordInfos_codec = FieldCodec.ForMessage(42u, ProGDTribulationBossBattleCompletedInfo.Parser);

	private readonly RepeatedField<ProGDTribulationBossBattleCompletedInfo> RecordInfos_ = new RepeatedField<ProGDTribulationBossBattleCompletedInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationBossBattleRecordInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(32);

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
	public RepeatedField<string> UserId => UserId_;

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
	public int ChallengeLevelId
	{
		get
		{
			return ChallengeLevelId_;
		}
		set
		{
			ChallengeLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGDTribulationBossBattleCompletedInfo> RecordInfos => RecordInfos_;

	[DebuggerNonUserCode]
	public GDTribulationBossBattleRecordInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleRecordInfoAck(GDTribulationBossBattleRecordInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_.Clone();
		EntryId_ = _1.EntryId_;
		ChallengeLevelId_ = _1.ChallengeLevelId_;
		RecordInfos_ = _1.RecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleRecordInfoAck Clone()
	{
		return new GDTribulationBossBattleRecordInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationBossBattleRecordInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationBossBattleRecordInfoAck _1)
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
		if (!UserId_.Equals(_1.UserId_))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (ChallengeLevelId != _1.ChallengeLevelId)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= UserId_.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ChallengeLevelId != 0)
		{
			num ^= ChallengeLevelId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		UserId_.WriteTo(_1, _repeated_UserId_codec);
		if (EntryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryId);
		}
		if (ChallengeLevelId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChallengeLevelId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += UserId_.CalculateSize(_repeated_UserId_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ChallengeLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeLevelId);
		}
		num += RecordInfos_.CalculateSize(_repeated_RecordInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationBossBattleRecordInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			UserId_.Add(_1.UserId_);
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.ChallengeLevelId != 0)
			{
				ChallengeLevelId = _1.ChallengeLevelId;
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				UserId_.AddEntriesFrom(_1, _repeated_UserId_codec);
				break;
			case 24u:
				EntryId = _1.ReadInt32();
				break;
			case 32u:
				ChallengeLevelId = _1.ReadInt32();
				break;
			case 42u:
				RecordInfos_.AddEntriesFrom(_1, _repeated_RecordInfos_codec);
				break;
			}
		}
	}
}
