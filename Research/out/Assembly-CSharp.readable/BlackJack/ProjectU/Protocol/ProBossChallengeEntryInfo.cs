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
	public ProBossChallengeEntryInfo(ProBossChallengeEntryInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		HistoryMaxScore_ = p1.HistoryMaxScore_;
		NodeInfos_ = p1.NodeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeEntryInfo Clone()
	{
		return new ProBossChallengeEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBossChallengeEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (HistoryMaxScore != p1.HistoryMaxScore)
		{
			return false;
		}
		if (!NodeInfos_.Equals(p1.NodeInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (HistoryMaxScore != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HistoryMaxScore);
		}
		NodeInfos_.WriteTo(p1, _repeated_NodeInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBossChallengeEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.HistoryMaxScore != 0)
			{
				HistoryMaxScore = p1.HistoryMaxScore;
			}
			NodeInfos_.Add(p1.NodeInfos_);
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				HistoryMaxScore = p1.ReadInt32();
				break;
			case 26u:
				NodeInfos_.AddEntriesFrom(p1, _repeated_NodeInfos_codec);
				break;
			}
		}
	}
}
