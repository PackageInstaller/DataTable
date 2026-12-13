using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleStageRecordInfo : IMessage<ProGuildBattleStageRecordInfo>, IMessage, IEquatable<ProGuildBattleStageRecordInfo>, IDeepCloneable<ProGuildBattleStageRecordInfo>
{
	private static readonly MessageParser<ProGuildBattleStageRecordInfo> _parser = new MessageParser<ProGuildBattleStageRecordInfo>(() => new ProGuildBattleStageRecordInfo());

	private UnknownFieldSet _unknownFields;

	public const int StageFieldNumber = 1;

	private int Stage_;

	public const int GuildInfosFieldNumber = 2;

	private static readonly FieldCodec<ProGuildBattleStageRecordGuildInfo> _repeated_GuildInfos_codec = FieldCodec.ForMessage(18u, ProGuildBattleStageRecordGuildInfo.Parser);

	private readonly RepeatedField<ProGuildBattleStageRecordGuildInfo> GuildInfos_ = new RepeatedField<ProGuildBattleStageRecordGuildInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleStageRecordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(273);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return Stage_;
		}
		set
		{
			Stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildBattleStageRecordGuildInfo> GuildInfos => GuildInfos_;

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordInfo(ProGuildBattleStageRecordInfo _1)
		: this()
	{
		Stage_ = _1.Stage_;
		GuildInfos_ = _1.GuildInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordInfo Clone()
	{
		return new ProGuildBattleStageRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleStageRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleStageRecordInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Stage != _1.Stage)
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
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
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
		if (Stage != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Stage);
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
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		num += GuildInfos_.CalculateSize(_repeated_GuildInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleStageRecordInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Stage != 0)
			{
				Stage = _1.Stage;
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
				Stage = _1.ReadInt32();
				break;
			case 18u:
				GuildInfos_.AddEntriesFrom(_1, _repeated_GuildInfos_codec);
				break;
			}
		}
	}
}
