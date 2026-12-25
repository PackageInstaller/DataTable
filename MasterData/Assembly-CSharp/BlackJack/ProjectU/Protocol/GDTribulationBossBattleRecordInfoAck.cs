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
	public GDTribulationBossBattleRecordInfoAck(GDTribulationBossBattleRecordInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_.Clone();
		EntryId_ = p1.EntryId_;
		ChallengeLevelId_ = p1.ChallengeLevelId_;
		RecordInfos_ = p1.RecordInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleRecordInfoAck Clone()
	{
		return new GDTribulationBossBattleRecordInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationBossBattleRecordInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationBossBattleRecordInfoAck p1)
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
		if (!UserId_.Equals(p1.UserId_))
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (ChallengeLevelId != p1.ChallengeLevelId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		UserId_.WriteTo(p1, _repeated_UserId_codec);
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (ChallengeLevelId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChallengeLevelId);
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
	public void MergeFrom(GDTribulationBossBattleRecordInfoAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			UserId_.Add(p1.UserId_);
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.ChallengeLevelId != 0)
			{
				ChallengeLevelId = p1.ChallengeLevelId;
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				UserId_.AddEntriesFrom(p1, _repeated_UserId_codec);
				break;
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				ChallengeLevelId = p1.ReadInt32();
				break;
			case 42u:
				RecordInfos_.AddEntriesFrom(p1, _repeated_RecordInfos_codec);
				break;
			}
		}
	}
}
