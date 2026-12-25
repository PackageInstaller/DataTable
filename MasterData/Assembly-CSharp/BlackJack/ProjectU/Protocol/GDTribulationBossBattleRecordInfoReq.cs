using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationBossBattleRecordInfoReq : IMessage<GDTribulationBossBattleRecordInfoReq>, IMessage, IEquatable<GDTribulationBossBattleRecordInfoReq>, IDeepCloneable<GDTribulationBossBattleRecordInfoReq>
{
	private static readonly MessageParser<GDTribulationBossBattleRecordInfoReq> _parser = new MessageParser<GDTribulationBossBattleRecordInfoReq>(() => new GDTribulationBossBattleRecordInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_UserId_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> UserId_ = new RepeatedField<string>();

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int ChallengeLevelIdFieldNumber = 4;

	private int ChallengeLevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationBossBattleRecordInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GDTribulationBossBattleRecordInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleRecordInfoReq(GDTribulationBossBattleRecordInfoReq p1)
		: this()
	{
		UserId_ = p1.UserId_.Clone();
		EntryId_ = p1.EntryId_;
		ChallengeLevelId_ = p1.ChallengeLevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationBossBattleRecordInfoReq Clone()
	{
		return new GDTribulationBossBattleRecordInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationBossBattleRecordInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationBossBattleRecordInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserId_.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ChallengeLevelId != 0)
		{
			num ^= ChallengeLevelId.GetHashCode();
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += UserId_.CalculateSize(_repeated_UserId_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ChallengeLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeLevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationBossBattleRecordInfoReq p1)
	{
		if (p1 != null)
		{
			UserId_.Add(p1.UserId_);
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.ChallengeLevelId != 0)
			{
				ChallengeLevelId = p1.ChallengeLevelId;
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
			case 18u:
				UserId_.AddEntriesFrom(p1, _repeated_UserId_codec);
				break;
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				ChallengeLevelId = p1.ReadInt32();
				break;
			}
		}
	}
}
