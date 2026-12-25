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
	public ProPeakArenaPlayOffMatchupInfo(ProPeakArenaPlayOffMatchupInfo p1)
		: this()
	{
		Round_ = p1.Round_;
		MatchupId_ = p1.MatchupId_;
		PlayerOnLeft_ = ((p1.PlayerOnLeft_ != null) ? p1.PlayerOnLeft_.Clone() : null);
		PlayerOnRight_ = ((p1.PlayerOnRight_ != null) ? p1.PlayerOnRight_.Clone() : null);
		WinnerId_ = p1.WinnerId_;
		BattleInfos_ = p1.BattleInfos_.Clone();
		NextMatchupId_ = p1.NextMatchupId_;
		PrevLeftMatchupId_ = p1.PrevLeftMatchupId_;
		PrevRightMatchupId_ = p1.PrevRightMatchupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffMatchupInfo Clone()
	{
		return new ProPeakArenaPlayOffMatchupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaPlayOffMatchupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayOffMatchupInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (MatchupId != p1.MatchupId)
		{
			return false;
		}
		if (!object.Equals(PlayerOnLeft, p1.PlayerOnLeft))
		{
			return false;
		}
		if (!object.Equals(PlayerOnRight, p1.PlayerOnRight))
		{
			return false;
		}
		if (WinnerId != p1.WinnerId)
		{
			return false;
		}
		if (!BattleInfos_.Equals(p1.BattleInfos_))
		{
			return false;
		}
		if (NextMatchupId != p1.NextMatchupId)
		{
			return false;
		}
		if (PrevLeftMatchupId != p1.PrevLeftMatchupId)
		{
			return false;
		}
		if (PrevRightMatchupId != p1.PrevRightMatchupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Round != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Round);
		}
		if (MatchupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MatchupId);
		}
		if (PlayerOnLeft_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(PlayerOnLeft);
		}
		if (PlayerOnRight_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(PlayerOnRight);
		}
		if (WinnerId.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(WinnerId);
		}
		BattleInfos_.WriteTo(p1, _repeated_BattleInfos_codec);
		if (NextMatchupId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(NextMatchupId);
		}
		if (PrevLeftMatchupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PrevLeftMatchupId);
		}
		if (PrevRightMatchupId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(PrevRightMatchupId);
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
	public void MergeFrom(ProPeakArenaPlayOffMatchupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Round != 0)
		{
			Round = p1.Round;
		}
		if (p1.MatchupId != 0)
		{
			MatchupId = p1.MatchupId;
		}
		if (p1.PlayerOnLeft_ != null)
		{
			if (PlayerOnLeft_ == null)
			{
				PlayerOnLeft_ = new ProPeakArenaPlayOffPlayerInfo();
			}
			PlayerOnLeft.MergeFrom(p1.PlayerOnLeft);
		}
		if (p1.PlayerOnRight_ != null)
		{
			if (PlayerOnRight_ == null)
			{
				PlayerOnRight_ = new ProPeakArenaPlayOffPlayerInfo();
			}
			PlayerOnRight.MergeFrom(p1.PlayerOnRight);
		}
		if (p1.WinnerId.Length != 0)
		{
			WinnerId = p1.WinnerId;
		}
		BattleInfos_.Add(p1.BattleInfos_);
		if (p1.NextMatchupId != 0)
		{
			NextMatchupId = p1.NextMatchupId;
		}
		if (p1.PrevLeftMatchupId != 0)
		{
			PrevLeftMatchupId = p1.PrevLeftMatchupId;
		}
		if (p1.PrevRightMatchupId != 0)
		{
			PrevRightMatchupId = p1.PrevRightMatchupId;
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
				Round = p1.ReadInt32();
				break;
			case 16u:
				MatchupId = p1.ReadInt32();
				break;
			case 26u:
				if (PlayerOnLeft_ == null)
				{
					PlayerOnLeft_ = new ProPeakArenaPlayOffPlayerInfo();
				}
				p1.ReadMessage(PlayerOnLeft_);
				break;
			case 34u:
				if (PlayerOnRight_ == null)
				{
					PlayerOnRight_ = new ProPeakArenaPlayOffPlayerInfo();
				}
				p1.ReadMessage(PlayerOnRight_);
				break;
			case 42u:
				WinnerId = p1.ReadString();
				break;
			case 50u:
				BattleInfos_.AddEntriesFrom(p1, _repeated_BattleInfos_codec);
				break;
			case 56u:
				NextMatchupId = p1.ReadInt32();
				break;
			case 64u:
				PrevLeftMatchupId = p1.ReadInt32();
				break;
			case 72u:
				PrevRightMatchupId = p1.ReadInt32();
				break;
			}
		}
	}
}
