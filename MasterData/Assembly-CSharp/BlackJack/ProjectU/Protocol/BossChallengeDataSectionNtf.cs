using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BossChallengeDataSectionNtf : IMessage<BossChallengeDataSectionNtf>, IMessage, IEquatable<BossChallengeDataSectionNtf>, IDeepCloneable<BossChallengeDataSectionNtf>
{
	private static readonly MessageParser<BossChallengeDataSectionNtf> _parser = new MessageParser<BossChallengeDataSectionNtf>(() => new BossChallengeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntryInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBossChallengeEntryInfo> _repeated_EntryInfos_codec = FieldCodec.ForMessage(18u, ProBossChallengeEntryInfo.Parser);

	private readonly RepeatedField<ProBossChallengeEntryInfo> EntryInfos_ = new RepeatedField<ProBossChallengeEntryInfo>();

	public const int ClearedLevelIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ClearedLevelIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ClearedLevelIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BossChallengeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(44);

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
	public RepeatedField<ProBossChallengeEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ClearedLevelIds => ClearedLevelIds_;

	[DebuggerNonUserCode]
	public BossChallengeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BossChallengeDataSectionNtf(BossChallengeDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		EntryInfos_ = _1.EntryInfos_.Clone();
		ClearedLevelIds_ = _1.ClearedLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeDataSectionNtf Clone()
	{
		return new BossChallengeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BossChallengeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeDataSectionNtf _1)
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
		if (!EntryInfos_.Equals(_1.EntryInfos_))
		{
			return false;
		}
		if (!ClearedLevelIds_.Equals(_1.ClearedLevelIds_))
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
		num ^= EntryInfos_.GetHashCode();
		num ^= ClearedLevelIds_.GetHashCode();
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
		EntryInfos_.WriteTo(_1, _repeated_EntryInfos_codec);
		ClearedLevelIds_.WriteTo(_1, _repeated_ClearedLevelIds_codec);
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
		num += EntryInfos_.CalculateSize(_repeated_EntryInfos_codec);
		num += ClearedLevelIds_.CalculateSize(_repeated_ClearedLevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BossChallengeDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			EntryInfos_.Add(_1.EntryInfos_);
			ClearedLevelIds_.Add(_1.ClearedLevelIds_);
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
				EntryInfos_.AddEntriesFrom(_1, _repeated_EntryInfos_codec);
				break;
			case 24u:
			case 26u:
				ClearedLevelIds_.AddEntriesFrom(_1, _repeated_ClearedLevelIds_codec);
				break;
			}
		}
	}
}
