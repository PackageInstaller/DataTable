using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordSouShenCardExtraInfo : IMessage<ProBattleRecordSouShenCardExtraInfo>, IMessage, IEquatable<ProBattleRecordSouShenCardExtraInfo>, IDeepCloneable<ProBattleRecordSouShenCardExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordSouShenCardExtraInfo> _parser = new MessageParser<ProBattleRecordSouShenCardExtraInfo>(() => new ProBattleRecordSouShenCardExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerCardRecordsFieldNumber = 1;

	private static readonly FieldCodec<ProSouShenCardRecord> _repeated_PlayerCardRecords_codec = FieldCodec.ForMessage(10u, ProSouShenCardRecord.Parser);

	private readonly RepeatedField<ProSouShenCardRecord> PlayerCardRecords_ = new RepeatedField<ProSouShenCardRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordSouShenCardExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(353);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenCardRecord> PlayerCardRecords => PlayerCardRecords_;

	[DebuggerNonUserCode]
	public ProBattleRecordSouShenCardExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSouShenCardExtraInfo(ProBattleRecordSouShenCardExtraInfo p1)
		: this()
	{
		PlayerCardRecords_ = p1.PlayerCardRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSouShenCardExtraInfo Clone()
	{
		return new ProBattleRecordSouShenCardExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecordSouShenCardExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordSouShenCardExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PlayerCardRecords_.Equals(p1.PlayerCardRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PlayerCardRecords_.GetHashCode();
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
		PlayerCardRecords_.WriteTo(p1, _repeated_PlayerCardRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PlayerCardRecords_.CalculateSize(_repeated_PlayerCardRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordSouShenCardExtraInfo p1)
	{
		if (p1 != null)
		{
			PlayerCardRecords_.Add(p1.PlayerCardRecords_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PlayerCardRecords_.AddEntriesFrom(p1, _repeated_PlayerCardRecords_codec);
			}
		}
	}
}
