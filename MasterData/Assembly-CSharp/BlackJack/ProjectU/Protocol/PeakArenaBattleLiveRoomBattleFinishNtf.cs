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
	public PeakArenaBattleLiveRoomBattleFinishNtf(PeakArenaBattleLiveRoomBattleFinishNtf p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		WinUserId_ = p1.WinUserId_;
		AttackerInfo_ = ((p1.AttackerInfo_ != null) ? p1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((p1.DefenderInfo_ != null) ? p1.DefenderInfo_.Clone() : null);
		IsGiveUp_ = p1.IsGiveUp_;
		IsForceFinish_ = p1.IsForceFinish_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleFinishNtf Clone()
	{
		return new PeakArenaBattleLiveRoomBattleFinishNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleLiveRoomBattleFinishNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomBattleFinishNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		if (WinUserId != p1.WinUserId)
		{
			return false;
		}
		if (!object.Equals(AttackerInfo, p1.AttackerInfo))
		{
			return false;
		}
		if (!object.Equals(DefenderInfo, p1.DefenderInfo))
		{
			return false;
		}
		if (IsGiveUp != p1.IsGiveUp)
		{
			return false;
		}
		if (IsForceFinish != p1.IsForceFinish)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
		}
		if (WinUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(WinUserId);
		}
		if (AttackerInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(DefenderInfo);
		}
		if (IsGiveUp)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsGiveUp);
		}
		if (IsForceFinish)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsForceFinish);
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
	public void MergeFrom(PeakArenaBattleLiveRoomBattleFinishNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GameSessionId != 0L)
		{
			GameSessionId = p1.GameSessionId;
		}
		if (p1.WinUserId.Length != 0)
		{
			WinUserId = p1.WinUserId;
		}
		if (p1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(p1.AttackerInfo);
		}
		if (p1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(p1.DefenderInfo);
		}
		if (p1.IsGiveUp)
		{
			IsGiveUp = p1.IsGiveUp;
		}
		if (p1.IsForceFinish)
		{
			IsForceFinish = p1.IsForceFinish;
		}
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
				GameSessionId = p1.ReadUInt64();
				break;
			case 18u:
				WinUserId = p1.ReadString();
				break;
			case 26u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				p1.ReadMessage(AttackerInfo_);
				break;
			case 34u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				p1.ReadMessage(DefenderInfo_);
				break;
			case 40u:
				IsGiveUp = p1.ReadBool();
				break;
			case 48u:
				IsForceFinish = p1.ReadBool();
				break;
			}
		}
	}
}
