using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleSeasonRecord : IMessage<ProGuildBattleSeasonRecord>, IMessage, IEquatable<ProGuildBattleSeasonRecord>, IDeepCloneable<ProGuildBattleSeasonRecord>
{
	private static readonly MessageParser<ProGuildBattleSeasonRecord> _parser = new MessageParser<ProGuildBattleSeasonRecord>(() => new ProGuildBattleSeasonRecord());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int SeasonStartDateFieldNumber = 2;

	private long SeasonStartDate_;

	public const int GuildInfosFieldNumber = 3;

	private static readonly FieldCodec<ProGuildBattleSeasonRecordGuildInfo> _repeated_GuildInfos_codec = FieldCodec.ForMessage(26u, ProGuildBattleSeasonRecordGuildInfo.Parser);

	private readonly RepeatedField<ProGuildBattleSeasonRecordGuildInfo> GuildInfos_ = new RepeatedField<ProGuildBattleSeasonRecordGuildInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleSeasonRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(271);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SeasonStartDate
	{
		get
		{
			return SeasonStartDate_;
		}
		set
		{
			SeasonStartDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildBattleSeasonRecordGuildInfo> GuildInfos => GuildInfos_;

	[DebuggerNonUserCode]
	public ProGuildBattleSeasonRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleSeasonRecord(ProGuildBattleSeasonRecord _1)
		: this()
	{
		SeasonId_ = _1.SeasonId_;
		SeasonStartDate_ = _1.SeasonStartDate_;
		GuildInfos_ = _1.GuildInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleSeasonRecord Clone()
	{
		return new ProGuildBattleSeasonRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleSeasonRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleSeasonRecord _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (SeasonStartDate != _1.SeasonStartDate)
		{
			return false;
		}
		if (!GuildInfos_.Equals(_1.GuildInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (SeasonStartDate != 0L)
		{
			num ^= SeasonStartDate.GetHashCode();
		}
		num ^= GuildInfos_.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeasonId);
		}
		if (SeasonStartDate != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SeasonStartDate);
		}
		GuildInfos_.WriteTo(_1, _repeated_GuildInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (SeasonStartDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonStartDate);
		}
		num += GuildInfos_.CalculateSize(_repeated_GuildInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleSeasonRecord _1)
	{
		if (_1 != null)
		{
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.SeasonStartDate != 0L)
			{
				SeasonStartDate = _1.SeasonStartDate;
			}
			GuildInfos_.Add(_1.GuildInfos_);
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
				SeasonId = _1.ReadInt32();
				break;
			case 16u:
				SeasonStartDate = _1.ReadInt64();
				break;
			case 26u:
				GuildInfos_.AddEntriesFrom(_1, _repeated_GuildInfos_codec);
				break;
			}
		}
	}
}
