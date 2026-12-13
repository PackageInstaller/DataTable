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
	public RelicBattleHisEntryGetRankReq(RelicBattleHisEntryGetRankReq _1)
		: this()
	{
		EntryIds_ = _1.EntryIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleHisEntryGetRankReq Clone()
	{
		return new RelicBattleHisEntryGetRankReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RelicBattleHisEntryGetRankReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleHisEntryGetRankReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!EntryIds_.Equals(_1.EntryIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		EntryIds_.WriteTo(_1, _repeated_EntryIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(RelicBattleHisEntryGetRankReq _1)
	{
		if (_1 != null)
		{
			EntryIds_.Add(_1.EntryIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 16 && num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				EntryIds_.AddEntriesFrom(_1, _repeated_EntryIds_codec);
			}
		}
	}
}
