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
	public ProTaiWuXiShuaiCaptureSessionInfo(ProTaiWuXiShuaiCaptureSessionInfo _1)
		: this()
	{
		SessionId_ = _1.SessionId_;
		EntryId_ = _1.EntryId_;
		MapId_ = _1.MapId_;
		CatchNodeId_ = _1.CatchNodeId_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		State_ = _1.State_;
		GridInfos_ = _1.GridInfos_.Clone();
		UsedToolInfos_ = _1.UsedToolInfos_.Clone();
		SettledGridIndex_ = _1.SettledGridIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureSessionInfo Clone()
	{
		return new ProTaiWuXiShuaiCaptureSessionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiCaptureSessionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCaptureSessionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SessionId != _1.SessionId)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (CatchNodeId != _1.CatchNodeId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (State != _1.State)
		{
			return false;
		}
		if (!GridInfos_.Equals(_1.GridInfos_))
		{
			return false;
		}
		if (!UsedToolInfos_.Equals(_1.UsedToolInfos_))
		{
			return false;
		}
		if (SettledGridIndex != _1.SettledGridIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(SessionId);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MapId);
		}
		if (CatchNodeId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CatchNodeId);
		}
		if (StartTime != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartTime);
		}
		if (EndTime != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EndTime);
		}
		if (State != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(State);
		}
		GridInfos_.WriteTo(_1, _repeated_GridInfos_codec);
		UsedToolInfos_.WriteTo(_1, _repeated_UsedToolInfos_codec);
		if (SettledGridIndex != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SettledGridIndex);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTaiWuXiShuaiCaptureSessionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SessionId != 0L)
			{
				SessionId = _1.SessionId;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.MapId != 0)
			{
				MapId = _1.MapId;
			}
			if (_1.CatchNodeId != 0)
			{
				CatchNodeId = _1.CatchNodeId;
			}
			if (_1.StartTime != 0)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0)
			{
				EndTime = _1.EndTime;
			}
			if (_1.State != 0)
			{
				State = _1.State;
			}
			GridInfos_.Add(_1.GridInfos_);
			UsedToolInfos_.Add(_1.UsedToolInfos_);
			if (_1.SettledGridIndex != 0)
			{
				SettledGridIndex = _1.SettledGridIndex;
			}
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
				SessionId = _1.ReadInt64();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				MapId = _1.ReadInt32();
				break;
			case 32u:
				CatchNodeId = _1.ReadInt32();
				break;
			case 40u:
				StartTime = _1.ReadInt32();
				break;
			case 48u:
				EndTime = _1.ReadInt32();
				break;
			case 56u:
				State = _1.ReadInt32();
				break;
			case 66u:
				GridInfos_.AddEntriesFrom(_1, _repeated_GridInfos_codec);
				break;
			case 74u:
				UsedToolInfos_.AddEntriesFrom(_1, _repeated_UsedToolInfos_codec);
				break;
			case 80u:
				SettledGridIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
