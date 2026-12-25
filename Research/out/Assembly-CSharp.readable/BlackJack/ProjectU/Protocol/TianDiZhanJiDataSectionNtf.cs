using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiZhanJiDataSectionNtf : IMessage<TianDiZhanJiDataSectionNtf>, IMessage, IEquatable<TianDiZhanJiDataSectionNtf>, IDeepCloneable<TianDiZhanJiDataSectionNtf>
{
	private static readonly MessageParser<TianDiZhanJiDataSectionNtf> _parser = new MessageParser<TianDiZhanJiDataSectionNtf>(() => new TianDiZhanJiDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PickAffixIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_PickAffixIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> PickAffixIds_ = new RepeatedField<int>();

	public const int EntryInfosFieldNumber = 3;

	private static readonly FieldCodec<ProTianDiZhanJiEntryInfo> _repeated_EntryInfos_codec = FieldCodec.ForMessage(26u, ProTianDiZhanJiEntryInfo.Parser);

	private readonly RepeatedField<ProTianDiZhanJiEntryInfo> EntryInfos_ = new RepeatedField<ProTianDiZhanJiEntryInfo>();

	public const int ChallengeLevelInfosFieldNumber = 4;

	private static readonly FieldCodec<ProTianDiZhanJiChallengeLevelInfo> _repeated_ChallengeLevelInfos_codec = FieldCodec.ForMessage(34u, ProTianDiZhanJiChallengeLevelInfo.Parser);

	private readonly RepeatedField<ProTianDiZhanJiChallengeLevelInfo> ChallengeLevelInfos_ = new RepeatedField<ProTianDiZhanJiChallengeLevelInfo>();

	public const int ReceivedRewardIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ReceivedRewardIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> ReceivedRewardIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<TianDiZhanJiDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(59);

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
	public RepeatedField<int> PickAffixIds => PickAffixIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiZhanJiEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiZhanJiChallengeLevelInfo> ChallengeLevelInfos => ChallengeLevelInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedRewardIds => ReceivedRewardIds_;

	[DebuggerNonUserCode]
	public TianDiZhanJiDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiDataSectionNtf(TianDiZhanJiDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PickAffixIds_ = p1.PickAffixIds_.Clone();
		EntryInfos_ = p1.EntryInfos_.Clone();
		ChallengeLevelInfos_ = p1.ChallengeLevelInfos_.Clone();
		ReceivedRewardIds_ = p1.ReceivedRewardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiDataSectionNtf Clone()
	{
		return new TianDiZhanJiDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiZhanJiDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiZhanJiDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!PickAffixIds_.Equals(p1.PickAffixIds_))
		{
			return false;
		}
		if (!EntryInfos_.Equals(p1.EntryInfos_))
		{
			return false;
		}
		if (!ChallengeLevelInfos_.Equals(p1.ChallengeLevelInfos_))
		{
			return false;
		}
		if (!ReceivedRewardIds_.Equals(p1.ReceivedRewardIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= PickAffixIds_.GetHashCode();
		num ^= EntryInfos_.GetHashCode();
		num ^= ChallengeLevelInfos_.GetHashCode();
		num ^= ReceivedRewardIds_.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		PickAffixIds_.WriteTo(p1, _repeated_PickAffixIds_codec);
		EntryInfos_.WriteTo(p1, _repeated_EntryInfos_codec);
		ChallengeLevelInfos_.WriteTo(p1, _repeated_ChallengeLevelInfos_codec);
		ReceivedRewardIds_.WriteTo(p1, _repeated_ReceivedRewardIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += PickAffixIds_.CalculateSize(_repeated_PickAffixIds_codec);
		num += EntryInfos_.CalculateSize(_repeated_EntryInfos_codec);
		num += ChallengeLevelInfos_.CalculateSize(_repeated_ChallengeLevelInfos_codec);
		num += ReceivedRewardIds_.CalculateSize(_repeated_ReceivedRewardIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TianDiZhanJiDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			PickAffixIds_.Add(p1.PickAffixIds_);
			EntryInfos_.Add(p1.EntryInfos_);
			ChallengeLevelInfos_.Add(p1.ChallengeLevelInfos_);
			ReceivedRewardIds_.Add(p1.ReceivedRewardIds_);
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
				Version = p1.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PickAffixIds_.AddEntriesFrom(p1, _repeated_PickAffixIds_codec);
				break;
			case 26u:
				EntryInfos_.AddEntriesFrom(p1, _repeated_EntryInfos_codec);
				break;
			case 34u:
				ChallengeLevelInfos_.AddEntriesFrom(p1, _repeated_ChallengeLevelInfos_codec);
				break;
			case 40u:
			case 42u:
				ReceivedRewardIds_.AddEntriesFrom(p1, _repeated_ReceivedRewardIds_codec);
				break;
			}
		}
	}
}
