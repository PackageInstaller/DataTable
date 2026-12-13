using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EightDiagramDataSectionNtf : IMessage<EightDiagramDataSectionNtf>, IMessage, IEquatable<EightDiagramDataSectionNtf>, IDeepCloneable<EightDiagramDataSectionNtf>
{
	private static readonly MessageParser<EightDiagramDataSectionNtf> _parser = new MessageParser<EightDiagramDataSectionNtf>(() => new EightDiagramDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int FightRecordsFieldNumber = 2;

	private static readonly FieldCodec<ProEightDiagramFightRecord> _repeated_FightRecords_codec = FieldCodec.ForMessage(18u, ProEightDiagramFightRecord.Parser);

	private readonly RepeatedField<ProEightDiagramFightRecord> FightRecords_ = new RepeatedField<ProEightDiagramFightRecord>();

	public const int RewardInfosFieldNumber = 3;

	private static readonly FieldCodec<ProEightDiagramRewardInfo> _repeated_RewardInfos_codec = FieldCodec.ForMessage(26u, ProEightDiagramRewardInfo.Parser);

	private readonly RepeatedField<ProEightDiagramRewardInfo> RewardInfos_ = new RepeatedField<ProEightDiagramRewardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<EightDiagramDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(85);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProEightDiagramFightRecord> FightRecords => FightRecords_;

	[DebuggerNonUserCode]
	public RepeatedField<ProEightDiagramRewardInfo> RewardInfos => RewardInfos_;

	[DebuggerNonUserCode]
	public EightDiagramDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public EightDiagramDataSectionNtf(EightDiagramDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		FightRecords_ = _1.FightRecords_.Clone();
		RewardInfos_ = _1.RewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EightDiagramDataSectionNtf Clone()
	{
		return new EightDiagramDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EightDiagramDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(EightDiagramDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!FightRecords_.Equals(_1.FightRecords_))
		{
			return false;
		}
		if (!RewardInfos_.Equals(_1.RewardInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= FightRecords_.GetHashCode();
		num ^= RewardInfos_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		FightRecords_.WriteTo(_1, _repeated_FightRecords_codec);
		RewardInfos_.WriteTo(_1, _repeated_RewardInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += FightRecords_.CalculateSize(_repeated_FightRecords_codec);
		num += RewardInfos_.CalculateSize(_repeated_RewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EightDiagramDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			FightRecords_.Add(_1.FightRecords_);
			RewardInfos_.Add(_1.RewardInfos_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				FightRecords_.AddEntriesFrom(_1, _repeated_FightRecords_codec);
				break;
			case 26u:
				RewardInfos_.AddEntriesFrom(_1, _repeated_RewardInfos_codec);
				break;
			}
		}
	}
}
