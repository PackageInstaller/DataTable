using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomBattleFinishNtf : IMessage<PeakArenaBattleLiveRoomBattleFinishNtf>, IMessage, IEquatable<PeakArenaBattleLiveRoomBattleFinishNtf>, IDeepCloneable<PeakArenaBattleLiveRoomBattleFinishNtf>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomBattleFinishNtf> _parser = new MessageParser<PeakArenaBattleLiveRoomBattleFinishNtf>(() => new PeakArenaBattleLiveRoomBattleFinishNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int WinUserIdFieldNumber = 2;

	private string WinUserId_ = "";

	public const int AttackerInfoFieldNumber = 3;

	private ProPeakArenaReportPlayerSimpleInfo AttackerInfo_;

	public const int DefenderInfoFieldNumber = 4;

	private ProPeakArenaReportPlayerSimpleInfo DefenderInfo_;

	public const int IsGiveUpFieldNumber = 5;

	private bool IsGiveUp_;

	public const int IsForceFinishFieldNumber = 6;

	private bool IsForceFinish_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomBattleFinishNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(59);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WinUserId
	{
		get
		{
			return WinUserId_;
		}
		set
		{
			WinUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo AttackerInfo
	{
		get
		{
			return AttackerInfo_;
		}
		set
		{
			AttackerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo DefenderInfo
	{
		get
		{
			return DefenderInfo_;
		}
		set
		{
			DefenderInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGiveUp
	{
		get
		{
			return IsGiveUp_;
		}
		set
		{
			IsGiveUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsForceFinish
	{
		get
		{
			return IsForceFinish_;
		}
		set
		{
			IsForceFinish_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleFinishNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleFinishNtf(PeakArenaBattleLiveRoomBattleFinishNtf _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		WinUserId_ = _1.WinUserId_;
		AttackerInfo_ = ((_1.AttackerInfo_ != null) ? _1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((_1.DefenderInfo_ != null) ? _1.DefenderInfo_.Clone() : null);
		IsGiveUp_ = _1.IsGiveUp_;
		IsForceFinish_ = _1.IsForceFinish_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleFinishNtf Clone()
	{
		return new PeakArenaBattleLiveRoomBattleFinishNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBattleLiveRoomBattleFinishNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomBattleFinishNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (WinUserId != _1.WinUserId)
		{
			return false;
		}
		if (!object.Equals(AttackerInfo, _1.AttackerInfo))
		{
			return false;
		}
		if (!object.Equals(DefenderInfo, _1.DefenderInfo))
		{
			return false;
		}
		if (IsGiveUp != _1.IsGiveUp)
		{
			return false;
		}
		if (IsForceFinish != _1.IsForceFinish)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		if (WinUserId.Length != 0)
		{
			num ^= WinUserId.GetHashCode();
		}
		if (AttackerInfo_ != null)
		{
			num ^= AttackerInfo.GetHashCode();
		}
		if (DefenderInfo_ != null)
		{
			num ^= DefenderInfo.GetHashCode();
		}
		if (IsGiveUp)
		{
			num ^= IsGiveUp.GetHashCode();
		}
		if (IsForceFinish)
		{
			num ^= IsForceFinish.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
		}
		if (WinUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(WinUserId);
		}
		if (AttackerInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(DefenderInfo);
		}
		if (IsGiveUp)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsGiveUp);
		}
		if (IsForceFinish)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsForceFinish);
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
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (WinUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinUserId);
		}
		if (AttackerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderInfo);
		}
		if (IsGiveUp)
		{
			num += 2;
		}
		if (IsForceFinish)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomBattleFinishNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
		}
		if (_1.WinUserId.Length != 0)
		{
			WinUserId = _1.WinUserId;
		}
		if (_1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(_1.AttackerInfo);
		}
		if (_1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(_1.DefenderInfo);
		}
		if (_1.IsGiveUp)
		{
			IsGiveUp = _1.IsGiveUp;
		}
		if (_1.IsForceFinish)
		{
			IsForceFinish = _1.IsForceFinish;
		}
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
				GameSessionId = _1.ReadUInt64();
				break;
			case 18u:
				WinUserId = _1.ReadString();
				break;
			case 26u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				_1.ReadMessage(AttackerInfo_);
				break;
			case 34u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				_1.ReadMessage(DefenderInfo_);
				break;
			case 40u:
				IsGiveUp = _1.ReadBool();
				break;
			case 48u:
				IsForceFinish = _1.ReadBool();
				break;
			}
		}
	}
}
