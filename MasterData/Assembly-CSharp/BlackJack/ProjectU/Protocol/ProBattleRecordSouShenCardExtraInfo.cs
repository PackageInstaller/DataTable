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
	public ProBattleRecordSouShenCardExtraInfo(ProBattleRecordSouShenCardExtraInfo _1)
		: this()
	{
		PlayerCardRecords_ = _1.PlayerCardRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSouShenCardExtraInfo Clone()
	{
		return new ProBattleRecordSouShenCardExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleRecordSouShenCardExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordSouShenCardExtraInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!PlayerCardRecords_.Equals(_1.PlayerCardRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		PlayerCardRecords_.WriteTo(_1, _repeated_PlayerCardRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProBattleRecordSouShenCardExtraInfo _1)
	{
		if (_1 != null)
		{
			PlayerCardRecords_.Add(_1.PlayerCardRecords_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				PlayerCardRecords_.AddEntriesFrom(_1, _repeated_PlayerCardRecords_codec);
			}
		}
	}
}
