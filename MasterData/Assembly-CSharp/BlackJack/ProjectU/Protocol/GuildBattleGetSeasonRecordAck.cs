using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleGetSeasonRecordAck : IMessage<GuildBattleGetSeasonRecordAck>, IMessage, IEquatable<GuildBattleGetSeasonRecordAck>, IDeepCloneable<GuildBattleGetSeasonRecordAck>
{
	private static readonly MessageParser<GuildBattleGetSeasonRecordAck> _parser = new MessageParser<GuildBattleGetSeasonRecordAck>(() => new GuildBattleGetSeasonRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RecordsFieldNumber = 2;

	private static readonly FieldCodec<ProGuildBattleSeasonRecord> _repeated_Records_codec = FieldCodec.ForMessage(18u, ProGuildBattleSeasonRecord.Parser);

	private readonly RepeatedField<ProGuildBattleSeasonRecord> Records_ = new RepeatedField<ProGuildBattleSeasonRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleGetSeasonRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(33);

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
	public RepeatedField<ProGuildBattleSeasonRecord> Records => Records_;

	[DebuggerNonUserCode]
	public GuildBattleGetSeasonRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleGetSeasonRecordAck(GuildBattleGetSeasonRecordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Records_ = _1.Records_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleGetSeasonRecordAck Clone()
	{
		return new GuildBattleGetSeasonRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleGetSeasonRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleGetSeasonRecordAck _1)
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
		if (!Records_.Equals(_1.Records_))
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
		num ^= Records_.GetHashCode();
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
		Records_.WriteTo(_1, _repeated_Records_codec);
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
		num += Records_.CalculateSize(_repeated_Records_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleGetSeasonRecordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Records_.Add(_1.Records_);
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
				Records_.AddEntriesFrom(_1, _repeated_Records_codec);
				break;
			}
		}
	}
}
