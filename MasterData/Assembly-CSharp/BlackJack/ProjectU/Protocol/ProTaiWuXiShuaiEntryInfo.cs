using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiEntryInfo : IMessage<ProTaiWuXiShuaiEntryInfo>, IMessage, IEquatable<ProTaiWuXiShuaiEntryInfo>, IDeepCloneable<ProTaiWuXiShuaiEntryInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiEntryInfo> _parser = new MessageParser<ProTaiWuXiShuaiEntryInfo>(() => new ProTaiWuXiShuaiEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CricketLuckFieldNumber = 2;

	private int CricketLuck_;

	public const int CricketUidSeedFieldNumber = 3;

	private long CricketUidSeed_;

	public const int CatchNodeStatesFieldNumber = 4;

	private static readonly FieldCodec<ProTaiWuXiShuaiCatchNodeState> _repeated_CatchNodeStates_codec = FieldCodec.ForMessage(34u, ProTaiWuXiShuaiCatchNodeState.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiCatchNodeState> CatchNodeStates_ = new RepeatedField<ProTaiWuXiShuaiCatchNodeState>();

	public const int CricketInfosFieldNumber = 5;

	private static readonly FieldCodec<ProTaiWuXiShuaiCricketInfo> _repeated_CricketInfos_codec = FieldCodec.ForMessage(42u, ProTaiWuXiShuaiCricketInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiCricketInfo> CricketInfos_ = new RepeatedField<ProTaiWuXiShuaiCricketInfo>();

	public const int HandbookInfosFieldNumber = 6;

	private static readonly FieldCodec<ProTaiWuXiShuaiHandbookInfo> _repeated_HandbookInfos_codec = FieldCodec.ForMessage(50u, ProTaiWuXiShuaiHandbookInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiHandbookInfo> HandbookInfos_ = new RepeatedField<ProTaiWuXiShuaiHandbookInfo>();

	public const int HandbookRewardOfNumFieldNumber = 7;

	private int HandbookRewardOfNum_;

	public const int PassedMasterNodeIdsFieldNumber = 8;

	private static readonly FieldCodec<ProTaiWuXiShuaiMasterNodeState> _repeated_PassedMasterNodeIds_codec = FieldCodec.ForMessage(66u, ProTaiWuXiShuaiMasterNodeState.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiMasterNodeState> PassedMasterNodeIds_ = new RepeatedField<ProTaiWuXiShuaiMasterNodeState>();

	public const int ReceivedTreasureNodeIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ReceivedTreasureNodeIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> ReceivedTreasureNodeIds_ = new RepeatedField<int>();

	public const int ToolInfosFieldNumber = 10;

	private static readonly FieldCodec<ProTaiWuXiShuaiToolInfo> _repeated_ToolInfos_codec = FieldCodec.ForMessage(82u, ProTaiWuXiShuaiToolInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiToolInfo> ToolInfos_ = new RepeatedField<ProTaiWuXiShuaiToolInfo>();

	public const int CurCaptureSeasonFieldNumber = 11;

	private ProTaiWuXiShuaiCaptureSessionInfo CurCaptureSeason_;

	public const int CommonCricketUidsFieldNumber = 12;

	private static readonly FieldCodec<long> _repeated_CommonCricketUids_codec = FieldCodec.ForInt64(98u);

	private readonly RepeatedField<long> CommonCricketUids_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int CricketLuck
	{
		get
		{
			return CricketLuck_;
		}
		set
		{
			CricketLuck_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CricketUidSeed
	{
		get
		{
			return CricketUidSeed_;
		}
		set
		{
			CricketUidSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiCatchNodeState> CatchNodeStates => CatchNodeStates_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiCricketInfo> CricketInfos => CricketInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiHandbookInfo> HandbookInfos => HandbookInfos_;

	[DebuggerNonUserCode]
	public int HandbookRewardOfNum
	{
		get
		{
			return HandbookRewardOfNum_;
		}
		set
		{
			HandbookRewardOfNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiMasterNodeState> PassedMasterNodeIds => PassedMasterNodeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedTreasureNodeIds => ReceivedTreasureNodeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiToolInfo> ToolInfos => ToolInfos_;

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureSessionInfo CurCaptureSeason
	{
		get
		{
			return CurCaptureSeason_;
		}
		set
		{
			CurCaptureSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> CommonCricketUids => CommonCricketUids_;

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiEntryInfo(ProTaiWuXiShuaiEntryInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		CricketLuck_ = p1.CricketLuck_;
		CricketUidSeed_ = p1.CricketUidSeed_;
		CatchNodeStates_ = p1.CatchNodeStates_.Clone();
		CricketInfos_ = p1.CricketInfos_.Clone();
		HandbookInfos_ = p1.HandbookInfos_.Clone();
		HandbookRewardOfNum_ = p1.HandbookRewardOfNum_;
		PassedMasterNodeIds_ = p1.PassedMasterNodeIds_.Clone();
		ReceivedTreasureNodeIds_ = p1.ReceivedTreasureNodeIds_.Clone();
		ToolInfos_ = p1.ToolInfos_.Clone();
		CurCaptureSeason_ = ((p1.CurCaptureSeason_ != null) ? p1.CurCaptureSeason_.Clone() : null);
		CommonCricketUids_ = p1.CommonCricketUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiEntryInfo Clone()
	{
		return new ProTaiWuXiShuaiEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiEntryInfo p1)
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
		if (CricketLuck != p1.CricketLuck)
		{
			return false;
		}
		if (CricketUidSeed != p1.CricketUidSeed)
		{
			return false;
		}
		if (!CatchNodeStates_.Equals(p1.CatchNodeStates_))
		{
			return false;
		}
		if (!CricketInfos_.Equals(p1.CricketInfos_))
		{
			return false;
		}
		if (!HandbookInfos_.Equals(p1.HandbookInfos_))
		{
			return false;
		}
		if (HandbookRewardOfNum != p1.HandbookRewardOfNum)
		{
			return false;
		}
		if (!PassedMasterNodeIds_.Equals(p1.PassedMasterNodeIds_))
		{
			return false;
		}
		if (!ReceivedTreasureNodeIds_.Equals(p1.ReceivedTreasureNodeIds_))
		{
			return false;
		}
		if (!ToolInfos_.Equals(p1.ToolInfos_))
		{
			return false;
		}
		if (!object.Equals(CurCaptureSeason, p1.CurCaptureSeason))
		{
			return false;
		}
		if (!CommonCricketUids_.Equals(p1.CommonCricketUids_))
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
		if (CricketLuck != 0)
		{
			num ^= CricketLuck.GetHashCode();
		}
		if (CricketUidSeed != 0L)
		{
			num ^= CricketUidSeed.GetHashCode();
		}
		num ^= CatchNodeStates_.GetHashCode();
		num ^= CricketInfos_.GetHashCode();
		num ^= HandbookInfos_.GetHashCode();
		if (HandbookRewardOfNum != 0)
		{
			num ^= HandbookRewardOfNum.GetHashCode();
		}
		num ^= PassedMasterNodeIds_.GetHashCode();
		num ^= ReceivedTreasureNodeIds_.GetHashCode();
		num ^= ToolInfos_.GetHashCode();
		if (CurCaptureSeason_ != null)
		{
			num ^= CurCaptureSeason.GetHashCode();
		}
		num ^= CommonCricketUids_.GetHashCode();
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
		if (CricketLuck != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CricketLuck);
		}
		if (CricketUidSeed != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(CricketUidSeed);
		}
		CatchNodeStates_.WriteTo(p1, _repeated_CatchNodeStates_codec);
		CricketInfos_.WriteTo(p1, _repeated_CricketInfos_codec);
		HandbookInfos_.WriteTo(p1, _repeated_HandbookInfos_codec);
		if (HandbookRewardOfNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HandbookRewardOfNum);
		}
		PassedMasterNodeIds_.WriteTo(p1, _repeated_PassedMasterNodeIds_codec);
		ReceivedTreasureNodeIds_.WriteTo(p1, _repeated_ReceivedTreasureNodeIds_codec);
		ToolInfos_.WriteTo(p1, _repeated_ToolInfos_codec);
		if (CurCaptureSeason_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(CurCaptureSeason);
		}
		CommonCricketUids_.WriteTo(p1, _repeated_CommonCricketUids_codec);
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
		if (CricketLuck != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketLuck);
		}
		if (CricketUidSeed != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CricketUidSeed);
		}
		num += CatchNodeStates_.CalculateSize(_repeated_CatchNodeStates_codec);
		num += CricketInfos_.CalculateSize(_repeated_CricketInfos_codec);
		num += HandbookInfos_.CalculateSize(_repeated_HandbookInfos_codec);
		if (HandbookRewardOfNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandbookRewardOfNum);
		}
		num += PassedMasterNodeIds_.CalculateSize(_repeated_PassedMasterNodeIds_codec);
		num += ReceivedTreasureNodeIds_.CalculateSize(_repeated_ReceivedTreasureNodeIds_codec);
		num += ToolInfos_.CalculateSize(_repeated_ToolInfos_codec);
		if (CurCaptureSeason_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurCaptureSeason);
		}
		num += CommonCricketUids_.CalculateSize(_repeated_CommonCricketUids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.CricketLuck != 0)
		{
			CricketLuck = p1.CricketLuck;
		}
		if (p1.CricketUidSeed != 0L)
		{
			CricketUidSeed = p1.CricketUidSeed;
		}
		CatchNodeStates_.Add(p1.CatchNodeStates_);
		CricketInfos_.Add(p1.CricketInfos_);
		HandbookInfos_.Add(p1.HandbookInfos_);
		if (p1.HandbookRewardOfNum != 0)
		{
			HandbookRewardOfNum = p1.HandbookRewardOfNum;
		}
		PassedMasterNodeIds_.Add(p1.PassedMasterNodeIds_);
		ReceivedTreasureNodeIds_.Add(p1.ReceivedTreasureNodeIds_);
		ToolInfos_.Add(p1.ToolInfos_);
		if (p1.CurCaptureSeason_ != null)
		{
			if (CurCaptureSeason_ == null)
			{
				CurCaptureSeason_ = new ProTaiWuXiShuaiCaptureSessionInfo();
			}
			CurCaptureSeason.MergeFrom(p1.CurCaptureSeason);
		}
		CommonCricketUids_.Add(p1.CommonCricketUids_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				CricketLuck = p1.ReadInt32();
				break;
			case 24u:
				CricketUidSeed = p1.ReadInt64();
				break;
			case 34u:
				CatchNodeStates_.AddEntriesFrom(p1, _repeated_CatchNodeStates_codec);
				break;
			case 42u:
				CricketInfos_.AddEntriesFrom(p1, _repeated_CricketInfos_codec);
				break;
			case 50u:
				HandbookInfos_.AddEntriesFrom(p1, _repeated_HandbookInfos_codec);
				break;
			case 56u:
				HandbookRewardOfNum = p1.ReadInt32();
				break;
			case 66u:
				PassedMasterNodeIds_.AddEntriesFrom(p1, _repeated_PassedMasterNodeIds_codec);
				break;
			case 72u:
			case 74u:
				ReceivedTreasureNodeIds_.AddEntriesFrom(p1, _repeated_ReceivedTreasureNodeIds_codec);
				break;
			case 82u:
				ToolInfos_.AddEntriesFrom(p1, _repeated_ToolInfos_codec);
				break;
			case 90u:
				if (CurCaptureSeason_ == null)
				{
					CurCaptureSeason_ = new ProTaiWuXiShuaiCaptureSessionInfo();
				}
				p1.ReadMessage(CurCaptureSeason_);
				break;
			case 96u:
			case 98u:
				CommonCricketUids_.AddEntriesFrom(p1, _repeated_CommonCricketUids_codec);
				break;
			}
		}
	}
}
