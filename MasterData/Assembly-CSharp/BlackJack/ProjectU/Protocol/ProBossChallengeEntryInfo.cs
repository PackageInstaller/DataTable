using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeEntryInfo : IMessage<ProBossChallengeEntryInfo>, IMessage, IEquatable<ProBossChallengeEntryInfo>, IDeepCloneable<ProBossChallengeEntryInfo>
{
	private static readonly MessageParser<ProBossChallengeEntryInfo> _parser = new MessageParser<ProBossChallengeEntryInfo>(() => new ProBossChallengeEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int HistoryMaxScoreFieldNumber = 2;

	private int HistoryMaxScore_;

	public const int NodeInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBossChallengeNodeInfo> _repeated_NodeInfos_codec = FieldCodec.ForMessage(26u, ProBossChallengeNodeInfo.Parser);

	private readonly RepeatedField<ProBossChallengeNodeInfo> NodeInfos_ = new RepeatedField<ProBossChallengeNodeInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(207);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HistoryMaxScore
	{
		get
		{
			return HistoryMaxScore_;
		}
		set
		{
			HistoryMaxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBossChallengeNodeInfo> NodeInfos => NodeInfos_;

	[DebuggerNonUserCode]
	public ProBossChallengeEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeEntryInfo(ProBossChallengeEntryInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		HistoryMaxScore_ = _1.HistoryMaxScore_;
		NodeInfos_ = _1.NodeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeEntryInfo Clone()
	{
		return new ProBossChallengeEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (HistoryMaxScore != _1.HistoryMaxScore)
		{
			return false;
		}
		if (!NodeInfos_.Equals(_1.NodeInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (HistoryMaxScore != 0)
		{
			num ^= HistoryMaxScore.GetHashCode();
		}
		num ^= NodeInfos_.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (HistoryMaxScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HistoryMaxScore);
		}
		NodeInfos_.WriteTo(_1, _repeated_NodeInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (HistoryMaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryMaxScore);
		}
		num += NodeInfos_.CalculateSize(_repeated_NodeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.HistoryMaxScore != 0)
			{
				HistoryMaxScore = _1.HistoryMaxScore;
			}
			NodeInfos_.Add(_1.NodeInfos_);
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				HistoryMaxScore = _1.ReadInt32();
				break;
			case 26u:
				NodeInfos_.AddEntriesFrom(_1, _repeated_NodeInfos_codec);
				break;
			}
		}
	}
}
