using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RelicBattleHisEntryGetRankReq : IMessage<RelicBattleHisEntryGetRankReq>, IMessage, IEquatable<RelicBattleHisEntryGetRankReq>, IDeepCloneable<RelicBattleHisEntryGetRankReq>
{
	private static readonly MessageParser<RelicBattleHisEntryGetRankReq> _parser = new MessageParser<RelicBattleHisEntryGetRankReq>(() => new RelicBattleHisEntryGetRankReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_EntryIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> EntryIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<RelicBattleHisEntryGetRankReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> EntryIds => EntryIds_;

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankReq()
	{
	}

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankReq(RelicBattleHisEntryGetRankReq p1)
		: this()
	{
		EntryIds_ = p1.EntryIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankReq Clone()
	{
		return new RelicBattleHisEntryGetRankReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RelicBattleHisEntryGetRankReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleHisEntryGetRankReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!EntryIds_.Equals(p1.EntryIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EntryIds_.GetHashCode();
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
		EntryIds_.WriteTo(p1, _repeated_EntryIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EntryIds_.CalculateSize(_repeated_EntryIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RelicBattleHisEntryGetRankReq p1)
	{
		if (p1 != null)
		{
			EntryIds_.Add(p1.EntryIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 16 && num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				EntryIds_.AddEntriesFrom(p1, _repeated_EntryIds_codec);
			}
		}
	}
}
