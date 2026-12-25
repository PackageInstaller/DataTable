using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiCaptureSessionInfo : IMessage<ProTaiWuXiShuaiCaptureSessionInfo>, IMessage, IEquatable<ProTaiWuXiShuaiCaptureSessionInfo>, IDeepCloneable<ProTaiWuXiShuaiCaptureSessionInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiCaptureSessionInfo> _parser = new MessageParser<ProTaiWuXiShuaiCaptureSessionInfo>(() => new ProTaiWuXiShuaiCaptureSessionInfo());

	private UnknownFieldSet _unknownFields;

	public const int SessionIdFieldNumber = 1;

	private long SessionId_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int CatchNodeIdFieldNumber = 4;

	private int CatchNodeId_;

	public const int StartTimeFieldNumber = 5;

	private int StartTime_;

	public const int EndTimeFieldNumber = 6;

	private int EndTime_;

	public const int StateFieldNumber = 7;

	private int State_;

	public const int GridInfosFieldNumber = 8;

	private static readonly FieldCodec<ProTaiWuXiShuaiCaptureGridInfo> _repeated_GridInfos_codec = FieldCodec.ForMessage(66u, ProTaiWuXiShuaiCaptureGridInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiCaptureGridInfo> GridInfos_ = new RepeatedField<ProTaiWuXiShuaiCaptureGridInfo>();

	public const int UsedToolInfosFieldNumber = 9;

	private static readonly FieldCodec<ProTaiWuXiShuaiCaptureToolUseInfo> _repeated_UsedToolInfos_codec = FieldCodec.ForMessage(74u, ProTaiWuXiShuaiCaptureToolUseInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiCaptureToolUseInfo> UsedToolInfos_ = new RepeatedField<ProTaiWuXiShuaiCaptureToolUseInfo>();

	public const int SettledGridIndexFieldNumber = 10;

	private int SettledGridIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiCaptureSessionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long SessionId
	{
		get
		{
			return SessionId_;
		}
		set
		{
			SessionId_ = value;
		}
	}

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
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CatchNodeId
	{
		get
		{
			return CatchNodeId_;
		}
		set
		{
			CatchNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiCaptureGridInfo> GridInfos => GridInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiCaptureToolUseInfo> UsedToolInfos => UsedToolInfos_;

	[DebuggerNonUserCode]
	public int SettledGridIndex
	{
		get
		{
			return SettledGridIndex_;
		}
		set
		{
			SettledGridIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureSessionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureSessionInfo(ProTaiWuXiShuaiCaptureSessionInfo p1)
		: this()
	{
		SessionId_ = p1.SessionId_;
		EntryId_ = p1.EntryId_;
		MapId_ = p1.MapId_;
		CatchNodeId_ = p1.CatchNodeId_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		State_ = p1.State_;
		GridInfos_ = p1.GridInfos_.Clone();
		UsedToolInfos_ = p1.UsedToolInfos_.Clone();
		SettledGridIndex_ = p1.SettledGridIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureSessionInfo Clone()
	{
		return new ProTaiWuXiShuaiCaptureSessionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiCaptureSessionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCaptureSessionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SessionId != p1.SessionId)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (CatchNodeId != p1.CatchNodeId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (State != p1.State)
		{
			return false;
		}
		if (!GridInfos_.Equals(p1.GridInfos_))
		{
			return false;
		}
		if (!UsedToolInfos_.Equals(p1.UsedToolInfos_))
		{
			return false;
		}
		if (SettledGridIndex != p1.SettledGridIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SessionId != 0L)
		{
			num ^= SessionId.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (CatchNodeId != 0)
		{
			num ^= CatchNodeId.GetHashCode();
		}
		if (StartTime != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		num ^= GridInfos_.GetHashCode();
		num ^= UsedToolInfos_.GetHashCode();
		if (SettledGridIndex != 0)
		{
			num ^= SettledGridIndex.GetHashCode();
		}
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
		if (SessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(SessionId);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapId);
		}
		if (CatchNodeId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CatchNodeId);
		}
		if (StartTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StartTime);
		}
		if (EndTime != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EndTime);
		}
		if (State != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(State);
		}
		GridInfos_.WriteTo(p1, _repeated_GridInfos_codec);
		UsedToolInfos_.WriteTo(p1, _repeated_UsedToolInfos_codec);
		if (SettledGridIndex != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SettledGridIndex);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SessionId);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (CatchNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CatchNodeId);
		}
		if (StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTime);
		}
		if (EndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTime);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		num += GridInfos_.CalculateSize(_repeated_GridInfos_codec);
		num += UsedToolInfos_.CalculateSize(_repeated_UsedToolInfos_codec);
		if (SettledGridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SettledGridIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiCaptureSessionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SessionId != 0L)
			{
				SessionId = p1.SessionId;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.MapId != 0)
			{
				MapId = p1.MapId;
			}
			if (p1.CatchNodeId != 0)
			{
				CatchNodeId = p1.CatchNodeId;
			}
			if (p1.StartTime != 0)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0)
			{
				EndTime = p1.EndTime;
			}
			if (p1.State != 0)
			{
				State = p1.State;
			}
			GridInfos_.Add(p1.GridInfos_);
			UsedToolInfos_.Add(p1.UsedToolInfos_);
			if (p1.SettledGridIndex != 0)
			{
				SettledGridIndex = p1.SettledGridIndex;
			}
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
				SessionId = p1.ReadInt64();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				MapId = p1.ReadInt32();
				break;
			case 32u:
				CatchNodeId = p1.ReadInt32();
				break;
			case 40u:
				StartTime = p1.ReadInt32();
				break;
			case 48u:
				EndTime = p1.ReadInt32();
				break;
			case 56u:
				State = p1.ReadInt32();
				break;
			case 66u:
				GridInfos_.AddEntriesFrom(p1, _repeated_GridInfos_codec);
				break;
			case 74u:
				UsedToolInfos_.AddEntriesFrom(p1, _repeated_UsedToolInfos_codec);
				break;
			case 80u:
				SettledGridIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
