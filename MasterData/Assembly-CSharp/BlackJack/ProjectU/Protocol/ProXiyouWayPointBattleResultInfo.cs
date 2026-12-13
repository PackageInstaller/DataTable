using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouWayPointBattleResultInfo : IMessage<ProXiyouWayPointBattleResultInfo>, IMessage, IEquatable<ProXiyouWayPointBattleResultInfo>, IDeepCloneable<ProXiyouWayPointBattleResultInfo>
{
	private static readonly MessageParser<ProXiyouWayPointBattleResultInfo> _parser = new MessageParser<ProXiyouWayPointBattleResultInfo>(() => new ProXiyouWayPointBattleResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int IsWinFieldNumber = 2;

	private bool IsWin_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int MosterRefinerCurHpFieldNumber = 5;

	private int MosterRefinerCurHp_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouWayPointBattleResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public int MosterRefinerCurHp
	{
		get
		{
			return MosterRefinerCurHp_;
		}
		set
		{
			MosterRefinerCurHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointBattleResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointBattleResultInfo(ProXiyouWayPointBattleResultInfo _1)
		: this()
	{
		EventId_ = _1.EventId_;
		IsWin_ = _1.IsWin_;
		Rewards_ = _1.Rewards_.Clone();
		AchievementIds_ = _1.AchievementIds_.Clone();
		MosterRefinerCurHp_ = _1.MosterRefinerCurHp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointBattleResultInfo Clone()
	{
		return new ProXiyouWayPointBattleResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouWayPointBattleResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouWayPointBattleResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!AchievementIds_.Equals(_1.AchievementIds_))
		{
			return false;
		}
		if (MosterRefinerCurHp != _1.MosterRefinerCurHp)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= AchievementIds_.GetHashCode();
		if (MosterRefinerCurHp != 0)
		{
			num ^= MosterRefinerCurHp.GetHashCode();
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
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsWin);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		if (MosterRefinerCurHp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MosterRefinerCurHp);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		if (MosterRefinerCurHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MosterRefinerCurHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouWayPointBattleResultInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			Rewards_.Add(_1.Rewards_);
			AchievementIds_.Add(_1.AchievementIds_);
			if (_1.MosterRefinerCurHp != 0)
			{
				MosterRefinerCurHp = _1.MosterRefinerCurHp;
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
				EventId = _1.ReadInt32();
				break;
			case 16u:
				IsWin = _1.ReadBool();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 32u:
			case 34u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 40u:
				MosterRefinerCurHp = _1.ReadInt32();
				break;
			}
		}
	}
}
