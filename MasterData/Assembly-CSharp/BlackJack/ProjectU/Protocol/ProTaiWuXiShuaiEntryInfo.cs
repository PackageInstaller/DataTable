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
	public ProTaiWuXiShuaiEntryInfo(ProTaiWuXiShuaiEntryInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		CricketLuck_ = _1.CricketLuck_;
		CricketUidSeed_ = _1.CricketUidSeed_;
		CatchNodeStates_ = _1.CatchNodeStates_.Clone();
		CricketInfos_ = _1.CricketInfos_.Clone();
		HandbookInfos_ = _1.HandbookInfos_.Clone();
		HandbookRewardOfNum_ = _1.HandbookRewardOfNum_;
		PassedMasterNodeIds_ = _1.PassedMasterNodeIds_.Clone();
		ReceivedTreasureNodeIds_ = _1.ReceivedTreasureNodeIds_.Clone();
		ToolInfos_ = _1.ToolInfos_.Clone();
		CurCaptureSeason_ = ((_1.CurCaptureSeason_ != null) ? _1.CurCaptureSeason_.Clone() : null);
		CommonCricketUids_ = _1.CommonCricketUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiEntryInfo Clone()
	{
		return new ProTaiWuXiShuaiEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiEntryInfo _1)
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
		if (CricketLuck != _1.CricketLuck)
		{
			return false;
		}
		if (CricketUidSeed != _1.CricketUidSeed)
		{
			return false;
		}
		if (!CatchNodeStates_.Equals(_1.CatchNodeStates_))
		{
			return false;
		}
		if (!CricketInfos_.Equals(_1.CricketInfos_))
		{
			return false;
		}
		if (!HandbookInfos_.Equals(_1.HandbookInfos_))
		{
			return false;
		}
		if (HandbookRewardOfNum != _1.HandbookRewardOfNum)
		{
			return false;
		}
		if (!PassedMasterNodeIds_.Equals(_1.PassedMasterNodeIds_))
		{
			return false;
		}
		if (!ReceivedTreasureNodeIds_.Equals(_1.ReceivedTreasureNodeIds_))
		{
			return false;
		}
		if (!ToolInfos_.Equals(_1.ToolInfos_))
		{
			return false;
		}
		if (!object.Equals(CurCaptureSeason, _1.CurCaptureSeason))
		{
			return false;
		}
		if (!CommonCricketUids_.Equals(_1.CommonCricketUids_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (CricketLuck != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CricketLuck);
		}
		if (CricketUidSeed != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(CricketUidSeed);
		}
		CatchNodeStates_.WriteTo(_1, _repeated_CatchNodeStates_codec);
		CricketInfos_.WriteTo(_1, _repeated_CricketInfos_codec);
		HandbookInfos_.WriteTo(_1, _repeated_HandbookInfos_codec);
		if (HandbookRewardOfNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HandbookRewardOfNum);
		}
		PassedMasterNodeIds_.WriteTo(_1, _repeated_PassedMasterNodeIds_codec);
		ReceivedTreasureNodeIds_.WriteTo(_1, _repeated_ReceivedTreasureNodeIds_codec);
		ToolInfos_.WriteTo(_1, _repeated_ToolInfos_codec);
		if (CurCaptureSeason_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(CurCaptureSeason);
		}
		CommonCricketUids_.WriteTo(_1, _repeated_CommonCricketUids_codec);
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
	public void MergeFrom(ProTaiWuXiShuaiEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.CricketLuck != 0)
		{
			CricketLuck = _1.CricketLuck;
		}
		if (_1.CricketUidSeed != 0L)
		{
			CricketUidSeed = _1.CricketUidSeed;
		}
		CatchNodeStates_.Add(_1.CatchNodeStates_);
		CricketInfos_.Add(_1.CricketInfos_);
		HandbookInfos_.Add(_1.HandbookInfos_);
		if (_1.HandbookRewardOfNum != 0)
		{
			HandbookRewardOfNum = _1.HandbookRewardOfNum;
		}
		PassedMasterNodeIds_.Add(_1.PassedMasterNodeIds_);
		ReceivedTreasureNodeIds_.Add(_1.ReceivedTreasureNodeIds_);
		ToolInfos_.Add(_1.ToolInfos_);
		if (_1.CurCaptureSeason_ != null)
		{
			if (CurCaptureSeason_ == null)
			{
				CurCaptureSeason_ = new ProTaiWuXiShuaiCaptureSessionInfo();
			}
			CurCaptureSeason.MergeFrom(_1.CurCaptureSeason);
		}
		CommonCricketUids_.Add(_1.CommonCricketUids_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CricketLuck = _1.ReadInt32();
				break;
			case 24u:
				CricketUidSeed = _1.ReadInt64();
				break;
			case 34u:
				CatchNodeStates_.AddEntriesFrom(_1, _repeated_CatchNodeStates_codec);
				break;
			case 42u:
				CricketInfos_.AddEntriesFrom(_1, _repeated_CricketInfos_codec);
				break;
			case 50u:
				HandbookInfos_.AddEntriesFrom(_1, _repeated_HandbookInfos_codec);
				break;
			case 56u:
				HandbookRewardOfNum = _1.ReadInt32();
				break;
			case 66u:
				PassedMasterNodeIds_.AddEntriesFrom(_1, _repeated_PassedMasterNodeIds_codec);
				break;
			case 72u:
			case 74u:
				ReceivedTreasureNodeIds_.AddEntriesFrom(_1, _repeated_ReceivedTreasureNodeIds_codec);
				break;
			case 82u:
				ToolInfos_.AddEntriesFrom(_1, _repeated_ToolInfos_codec);
				break;
			case 90u:
				if (CurCaptureSeason_ == null)
				{
					CurCaptureSeason_ = new ProTaiWuXiShuaiCaptureSessionInfo();
				}
				_1.ReadMessage(CurCaptureSeason_);
				break;
			case 96u:
			case 98u:
				CommonCricketUids_.AddEntriesFrom(_1, _repeated_CommonCricketUids_codec);
				break;
			}
		}
	}
}
