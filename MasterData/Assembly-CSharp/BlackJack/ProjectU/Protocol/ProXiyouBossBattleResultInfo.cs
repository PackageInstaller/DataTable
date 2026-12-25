using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouBossBattleResultInfo : IMessage<ProXiyouBossBattleResultInfo>, IMessage, IEquatable<ProXiyouBossBattleResultInfo>, IDeepCloneable<ProXiyouBossBattleResultInfo>
{
	private static readonly MessageParser<ProXiyouBossBattleResultInfo> _parser = new MessageParser<ProXiyouBossBattleResultInfo>(() => new ProXiyouBossBattleResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameRecordIdFieldNumber = 1;

	private int GameRecordId_;

	public const int IsWinFieldNumber = 2;

	private bool IsWin_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int BattleDamageFieldNumber = 4;

	private int BattleDamage_;

	public const int DamageRewardIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DamageRewardId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> DamageRewardId_ = new RepeatedField<int>();

	public const int AchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouBossBattleResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameRecordId
	{
		get
		{
			return GameRecordId_;
		}
		set
		{
			GameRecordId_ = value;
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
	public int BattleDamage
	{
		get
		{
			return BattleDamage_;
		}
		set
		{
			BattleDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DamageRewardId => DamageRewardId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public ProXiyouBossBattleResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouBossBattleResultInfo(ProXiyouBossBattleResultInfo p1)
		: this()
	{
		GameRecordId_ = p1.GameRecordId_;
		IsWin_ = p1.IsWin_;
		Rewards_ = p1.Rewards_.Clone();
		BattleDamage_ = p1.BattleDamage_;
		DamageRewardId_ = p1.DamageRewardId_.Clone();
		AchievementIds_ = p1.AchievementIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouBossBattleResultInfo Clone()
	{
		return new ProXiyouBossBattleResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouBossBattleResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouBossBattleResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameRecordId != p1.GameRecordId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (BattleDamage != p1.BattleDamage)
		{
			return false;
		}
		if (!DamageRewardId_.Equals(p1.DamageRewardId_))
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameRecordId != 0)
		{
			num ^= GameRecordId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		if (BattleDamage != 0)
		{
			num ^= BattleDamage.GetHashCode();
		}
		num ^= DamageRewardId_.GetHashCode();
		num ^= AchievementIds_.GetHashCode();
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
		if (GameRecordId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameRecordId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsWin);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (BattleDamage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleDamage);
		}
		DamageRewardId_.WriteTo(p1, _repeated_DamageRewardId_codec);
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameRecordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameRecordId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (BattleDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDamage);
		}
		num += DamageRewardId_.CalculateSize(_repeated_DamageRewardId_codec);
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouBossBattleResultInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GameRecordId != 0)
			{
				GameRecordId = p1.GameRecordId;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			Rewards_.Add(p1.Rewards_);
			if (p1.BattleDamage != 0)
			{
				BattleDamage = p1.BattleDamage;
			}
			DamageRewardId_.Add(p1.DamageRewardId_);
			AchievementIds_.Add(p1.AchievementIds_);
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
				GameRecordId = p1.ReadInt32();
				break;
			case 16u:
				IsWin = p1.ReadBool();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 32u:
				BattleDamage = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				DamageRewardId_.AddEntriesFrom(p1, _repeated_DamageRewardId_codec);
				break;
			case 48u:
			case 50u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			}
		}
	}
}
