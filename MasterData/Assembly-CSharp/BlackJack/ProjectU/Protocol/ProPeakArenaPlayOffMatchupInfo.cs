using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPlayOffMatchupInfo : IMessage<ProPeakArenaPlayOffMatchupInfo>, IMessage, IEquatable<ProPeakArenaPlayOffMatchupInfo>, IDeepCloneable<ProPeakArenaPlayOffMatchupInfo>
{
	private static readonly MessageParser<ProPeakArenaPlayOffMatchupInfo> _parser = new MessageParser<ProPeakArenaPlayOffMatchupInfo>(() => new ProPeakArenaPlayOffMatchupInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int MatchupIdFieldNumber = 2;

	private int MatchupId_;

	public const int PlayerOnLeftFieldNumber = 3;

	private ProPeakArenaPlayOffPlayerInfo PlayerOnLeft_;

	public const int PlayerOnRightFieldNumber = 4;

	private ProPeakArenaPlayOffPlayerInfo PlayerOnRight_;

	public const int WinnerIdFieldNumber = 5;

	private string WinnerId_ = "";

	public const int BattleInfosFieldNumber = 6;

	private static readonly FieldCodec<ProPeakArenaPlayOffBattleInfo> _repeated_BattleInfos_codec = FieldCodec.ForMessage(50u, ProPeakArenaPlayOffBattleInfo.Parser);

	private readonly RepeatedField<ProPeakArenaPlayOffBattleInfo> BattleInfos_ = new RepeatedField<ProPeakArenaPlayOffBattleInfo>();

	public const int NextMatchupIdFieldNumber = 7;

	private int NextMatchupId_;

	public const int PrevLeftMatchupIdFieldNumber = 8;

	private int PrevLeftMatchupId_;

	public const int PrevRightMatchupIdFieldNumber = 9;

	private int PrevRightMatchupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPlayOffMatchupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(237);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MatchupId
	{
		get
		{
			return MatchupId_;
		}
		set
		{
			MatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffPlayerInfo PlayerOnLeft
	{
		get
		{
			return PlayerOnLeft_;
		}
		set
		{
			PlayerOnLeft_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffPlayerInfo PlayerOnRight
	{
		get
		{
			return PlayerOnRight_;
		}
		set
		{
			PlayerOnRight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WinnerId
	{
		get
		{
			return WinnerId_;
		}
		set
		{
			WinnerId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaPlayOffBattleInfo> BattleInfos => BattleInfos_;

	[DebuggerNonUserCode]
	public int NextMatchupId
	{
		get
		{
			return NextMatchupId_;
		}
		set
		{
			NextMatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PrevLeftMatchupId
	{
		get
		{
			return PrevLeftMatchupId_;
		}
		set
		{
			PrevLeftMatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PrevRightMatchupId
	{
		get
		{
			return PrevRightMatchupId_;
		}
		set
		{
			PrevRightMatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffMatchupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffMatchupInfo(ProPeakArenaPlayOffMatchupInfo _1)
		: this()
	{
		Round_ = _1.Round_;
		MatchupId_ = _1.MatchupId_;
		PlayerOnLeft_ = ((_1.PlayerOnLeft_ != null) ? _1.PlayerOnLeft_.Clone() : null);
		PlayerOnRight_ = ((_1.PlayerOnRight_ != null) ? _1.PlayerOnRight_.Clone() : null);
		WinnerId_ = _1.WinnerId_;
		BattleInfos_ = _1.BattleInfos_.Clone();
		NextMatchupId_ = _1.NextMatchupId_;
		PrevLeftMatchupId_ = _1.PrevLeftMatchupId_;
		PrevRightMatchupId_ = _1.PrevRightMatchupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffMatchupInfo Clone()
	{
		return new ProPeakArenaPlayOffMatchupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPlayOffMatchupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayOffMatchupInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (MatchupId != _1.MatchupId)
		{
			return false;
		}
		if (!object.Equals(PlayerOnLeft, _1.PlayerOnLeft))
		{
			return false;
		}
		if (!object.Equals(PlayerOnRight, _1.PlayerOnRight))
		{
			return false;
		}
		if (WinnerId != _1.WinnerId)
		{
			return false;
		}
		if (!BattleInfos_.Equals(_1.BattleInfos_))
		{
			return false;
		}
		if (NextMatchupId != _1.NextMatchupId)
		{
			return false;
		}
		if (PrevLeftMatchupId != _1.PrevLeftMatchupId)
		{
			return false;
		}
		if (PrevRightMatchupId != _1.PrevRightMatchupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (MatchupId != 0)
		{
			num ^= MatchupId.GetHashCode();
		}
		if (PlayerOnLeft_ != null)
		{
			num ^= PlayerOnLeft.GetHashCode();
		}
		if (PlayerOnRight_ != null)
		{
			num ^= PlayerOnRight.GetHashCode();
		}
		if (WinnerId.Length != 0)
		{
			num ^= WinnerId.GetHashCode();
		}
		num ^= BattleInfos_.GetHashCode();
		if (NextMatchupId != 0)
		{
			num ^= NextMatchupId.GetHashCode();
		}
		if (PrevLeftMatchupId != 0)
		{
			num ^= PrevLeftMatchupId.GetHashCode();
		}
		if (PrevRightMatchupId != 0)
		{
			num ^= PrevRightMatchupId.GetHashCode();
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
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (MatchupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MatchupId);
		}
		if (PlayerOnLeft_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(PlayerOnLeft);
		}
		if (PlayerOnRight_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(PlayerOnRight);
		}
		if (WinnerId.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(WinnerId);
		}
		BattleInfos_.WriteTo(_1, _repeated_BattleInfos_codec);
		if (NextMatchupId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(NextMatchupId);
		}
		if (PrevLeftMatchupId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(PrevLeftMatchupId);
		}
		if (PrevRightMatchupId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(PrevRightMatchupId);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (MatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchupId);
		}
		if (PlayerOnLeft_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlayerOnLeft);
		}
		if (PlayerOnRight_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlayerOnRight);
		}
		if (WinnerId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinnerId);
		}
		num += BattleInfos_.CalculateSize(_repeated_BattleInfos_codec);
		if (NextMatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextMatchupId);
		}
		if (PrevLeftMatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrevLeftMatchupId);
		}
		if (PrevRightMatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrevRightMatchupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPlayOffMatchupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Round != 0)
		{
			Round = _1.Round;
		}
		if (_1.MatchupId != 0)
		{
			MatchupId = _1.MatchupId;
		}
		if (_1.PlayerOnLeft_ != null)
		{
			if (PlayerOnLeft_ == null)
			{
				PlayerOnLeft_ = new ProPeakArenaPlayOffPlayerInfo();
			}
			PlayerOnLeft.MergeFrom(_1.PlayerOnLeft);
		}
		if (_1.PlayerOnRight_ != null)
		{
			if (PlayerOnRight_ == null)
			{
				PlayerOnRight_ = new ProPeakArenaPlayOffPlayerInfo();
			}
			PlayerOnRight.MergeFrom(_1.PlayerOnRight);
		}
		if (_1.WinnerId.Length != 0)
		{
			WinnerId = _1.WinnerId;
		}
		BattleInfos_.Add(_1.BattleInfos_);
		if (_1.NextMatchupId != 0)
		{
			NextMatchupId = _1.NextMatchupId;
		}
		if (_1.PrevLeftMatchupId != 0)
		{
			PrevLeftMatchupId = _1.PrevLeftMatchupId;
		}
		if (_1.PrevRightMatchupId != 0)
		{
			PrevRightMatchupId = _1.PrevRightMatchupId;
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
				Round = _1.ReadInt32();
				break;
			case 16u:
				MatchupId = _1.ReadInt32();
				break;
			case 26u:
				if (PlayerOnLeft_ == null)
				{
					PlayerOnLeft_ = new ProPeakArenaPlayOffPlayerInfo();
				}
				_1.ReadMessage(PlayerOnLeft_);
				break;
			case 34u:
				if (PlayerOnRight_ == null)
				{
					PlayerOnRight_ = new ProPeakArenaPlayOffPlayerInfo();
				}
				_1.ReadMessage(PlayerOnRight_);
				break;
			case 42u:
				WinnerId = _1.ReadString();
				break;
			case 50u:
				BattleInfos_.AddEntriesFrom(_1, _repeated_BattleInfos_codec);
				break;
			case 56u:
				NextMatchupId = _1.ReadInt32();
				break;
			case 64u:
				PrevLeftMatchupId = _1.ReadInt32();
				break;
			case 72u:
				PrevRightMatchupId = _1.ReadInt32();
				break;
			}
		}
	}
}
