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
	public ProGuildBattleStageRecordInfo(ProGuildBattleStageRecordInfo p1)
		: this()
	{
		Stage_ = p1.Stage_;
		GuildInfos_ = p1.GuildInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleStageRecordInfo Clone()
	{
		return new ProGuildBattleStageRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleStageRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleStageRecordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Stage != p1.Stage)
		{
			return false;
		}
		if (!GuildInfos_.Equals(p1.GuildInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Stage != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Stage);
		}
		GuildInfos_.WriteTo(p1, _repeated_GuildInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGuildBattleStageRecordInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Stage != 0)
			{
				Stage = p1.Stage;
			}
			GuildInfos_.Add(p1.GuildInfos_);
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
				Stage = p1.ReadInt32();
				break;
			case 18u:
				GuildInfos_.AddEntriesFrom(p1, _repeated_GuildInfos_codec);
				break;
			}
		}
	}
}
