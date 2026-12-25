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
	public GuildBattleGetSeasonRecordAck(GuildBattleGetSeasonRecordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Records_ = p1.Records_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleGetSeasonRecordAck Clone()
	{
		return new GuildBattleGetSeasonRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleGetSeasonRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleGetSeasonRecordAck p1)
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
		if (!Records_.Equals(p1.Records_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		Records_.WriteTo(p1, _repeated_Records_codec);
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
		num += Records_.CalculateSize(_repeated_Records_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleGetSeasonRecordAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Records_.Add(p1.Records_);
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
				Records_.AddEntriesFrom(p1, _repeated_Records_codec);
				break;
			}
		}
	}
}
