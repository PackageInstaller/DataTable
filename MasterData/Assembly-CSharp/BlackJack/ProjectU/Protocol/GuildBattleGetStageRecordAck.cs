using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleGetStageRecordAck : IMessage<GuildBattleGetStageRecordAck>, IMessage, IEquatable<GuildBattleGetStageRecordAck>, IDeepCloneable<GuildBattleGetStageRecordAck>
{
	private static readonly MessageParser<GuildBattleGetStageRecordAck> _parser = new MessageParser<GuildBattleGetStageRecordAck>(() => new GuildBattleGetStageRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RecordsFieldNumber = 2;

	private static readonly FieldCodec<ProGuildBattleStageRecordInfo> _repeated_Records_codec = FieldCodec.ForMessage(18u, ProGuildBattleStageRecordInfo.Parser);

	private readonly RepeatedField<ProGuildBattleStageRecordInfo> Records_ = new RepeatedField<ProGuildBattleStageRecordInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleGetStageRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(35);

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
	public RepeatedField<ProGuildBattleStageRecordInfo> Records => Records_;

	[DebuggerNonUserCode]
	public GuildBattleGetStageRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleGetStageRecordAck(GuildBattleGetStageRecordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Records_ = p1.Records_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleGetStageRecordAck Clone()
	{
		return new GuildBattleGetStageRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleGetStageRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleGetStageRecordAck p1)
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
	public void MergeFrom(GuildBattleGetStageRecordAck p1)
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
