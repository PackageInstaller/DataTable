using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleLiveRoomBattleInfo : IMessage<ProPeakArenaBattleLiveRoomBattleInfo>, IMessage, IEquatable<ProPeakArenaBattleLiveRoomBattleInfo>, IDeepCloneable<ProPeakArenaBattleLiveRoomBattleInfo>
{
	private static readonly MessageParser<ProPeakArenaBattleLiveRoomBattleInfo> _parser = new MessageParser<ProPeakArenaBattleLiveRoomBattleInfo>(() => new ProPeakArenaBattleLiveRoomBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int BattleInitInfoFieldNumber = 2;

	private ProGameSessionInitInfo BattleInitInfo_;

	public const int BattleCommandsFieldNumber = 3;

	private static readonly FieldCodec<ProBattleCommand> _repeated_BattleCommands_codec = FieldCodec.ForMessage(26u, ProBattleCommand.Parser);

	private readonly RepeatedField<ProBattleCommand> BattleCommands_ = new RepeatedField<ProBattleCommand>();

	public const int WinPlayerUserIdFieldNumber = 4;

	private string WinPlayerUserId_ = "";

	public const int FirstHandUserIdFieldNumber = 5;

	private string FirstHandUserId_ = "";

	public const int BORoundStartTimeFieldNumber = 6;

	private long BORoundStartTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleLiveRoomBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(239);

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
	public ProGameSessionInitInfo BattleInitInfo
	{
		get
		{
			return BattleInitInfo_;
		}
		set
		{
			BattleInitInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleCommand> BattleCommands => BattleCommands_;

	[DebuggerNonUserCode]
	public string WinPlayerUserId
	{
		get
		{
			return WinPlayerUserId_;
		}
		set
		{
			WinPlayerUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FirstHandUserId
	{
		get
		{
			return FirstHandUserId_;
		}
		set
		{
			FirstHandUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long BORoundStartTime
	{
		get
		{
			return BORoundStartTime_;
		}
		set
		{
			BORoundStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomBattleInfo(ProPeakArenaBattleLiveRoomBattleInfo _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		BattleInitInfo_ = ((_1.BattleInitInfo_ != null) ? _1.BattleInitInfo_.Clone() : null);
		BattleCommands_ = _1.BattleCommands_.Clone();
		WinPlayerUserId_ = _1.WinPlayerUserId_;
		FirstHandUserId_ = _1.FirstHandUserId_;
		BORoundStartTime_ = _1.BORoundStartTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomBattleInfo Clone()
	{
		return new ProPeakArenaBattleLiveRoomBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleLiveRoomBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleLiveRoomBattleInfo _1)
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
		if (!object.Equals(BattleInitInfo, _1.BattleInitInfo))
		{
			return false;
		}
		if (!BattleCommands_.Equals(_1.BattleCommands_))
		{
			return false;
		}
		if (WinPlayerUserId != _1.WinPlayerUserId)
		{
			return false;
		}
		if (FirstHandUserId != _1.FirstHandUserId)
		{
			return false;
		}
		if (BORoundStartTime != _1.BORoundStartTime)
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
		if (BattleInitInfo_ != null)
		{
			num ^= BattleInitInfo.GetHashCode();
		}
		num ^= BattleCommands_.GetHashCode();
		if (WinPlayerUserId.Length != 0)
		{
			num ^= WinPlayerUserId.GetHashCode();
		}
		if (FirstHandUserId.Length != 0)
		{
			num ^= FirstHandUserId.GetHashCode();
		}
		if (BORoundStartTime != 0L)
		{
			num ^= BORoundStartTime.GetHashCode();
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
		if (BattleInitInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleInitInfo);
		}
		BattleCommands_.WriteTo(_1, _repeated_BattleCommands_codec);
		if (WinPlayerUserId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(WinPlayerUserId);
		}
		if (FirstHandUserId.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(FirstHandUserId);
		}
		if (BORoundStartTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(BORoundStartTime);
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
		if (BattleInitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInitInfo);
		}
		num += BattleCommands_.CalculateSize(_repeated_BattleCommands_codec);
		if (WinPlayerUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinPlayerUserId);
		}
		if (FirstHandUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FirstHandUserId);
		}
		if (BORoundStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BORoundStartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleLiveRoomBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
		}
		if (_1.BattleInitInfo_ != null)
		{
			if (BattleInitInfo_ == null)
			{
				BattleInitInfo_ = new ProGameSessionInitInfo();
			}
			BattleInitInfo.MergeFrom(_1.BattleInitInfo);
		}
		BattleCommands_.Add(_1.BattleCommands_);
		if (_1.WinPlayerUserId.Length != 0)
		{
			WinPlayerUserId = _1.WinPlayerUserId;
		}
		if (_1.FirstHandUserId.Length != 0)
		{
			FirstHandUserId = _1.FirstHandUserId;
		}
		if (_1.BORoundStartTime != 0L)
		{
			BORoundStartTime = _1.BORoundStartTime;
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
				if (BattleInitInfo_ == null)
				{
					BattleInitInfo_ = new ProGameSessionInitInfo();
				}
				_1.ReadMessage(BattleInitInfo_);
				break;
			case 26u:
				BattleCommands_.AddEntriesFrom(_1, _repeated_BattleCommands_codec);
				break;
			case 34u:
				WinPlayerUserId = _1.ReadString();
				break;
			case 42u:
				FirstHandUserId = _1.ReadString();
				break;
			case 48u:
				BORoundStartTime = _1.ReadInt64();
				break;
			}
		}
	}
}
