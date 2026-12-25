using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenBattleResultInfo : IMessage<ProSouShenBattleResultInfo>, IMessage, IEquatable<ProSouShenBattleResultInfo>, IDeepCloneable<ProSouShenBattleResultInfo>
{
	private static readonly MessageParser<ProSouShenBattleResultInfo> _parser = new MessageParser<ProSouShenBattleResultInfo>(() => new ProSouShenBattleResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int FromGuildHallFieldNumber = 1;

	private bool FromGuildHall_;

	public const int Param1FieldNumber = 2;

	private int Param1_;

	public const int Param2FieldNumber = 3;

	private int Param2_;

	public const int IsWinFieldNumber = 4;

	private bool IsWin_;

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RollCardIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RollCardIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> RollCardIds_ = new RepeatedField<int>();

	public const int BattleDamageFieldNumber = 7;

	private int BattleDamage_;

	public const int DamageRewardsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_DamageRewards_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> DamageRewards_ = new RepeatedField<int>();

	public const int GainAchievementIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_GainAchievementIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> GainAchievementIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenBattleResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool FromGuildHall
	{
		get
		{
			return FromGuildHall_;
		}
		set
		{
			FromGuildHall_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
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
	public RepeatedField<int> RollCardIds => RollCardIds_;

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
	public RepeatedField<int> DamageRewards => DamageRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GainAchievementIds => GainAchievementIds_;

	[DebuggerNonUserCode]
	public ProSouShenBattleResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenBattleResultInfo(ProSouShenBattleResultInfo p1)
		: this()
	{
		FromGuildHall_ = p1.FromGuildHall_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		IsWin_ = p1.IsWin_;
		Rewards_ = p1.Rewards_.Clone();
		RollCardIds_ = p1.RollCardIds_.Clone();
		BattleDamage_ = p1.BattleDamage_;
		DamageRewards_ = p1.DamageRewards_.Clone();
		GainAchievementIds_ = p1.GainAchievementIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenBattleResultInfo Clone()
	{
		return new ProSouShenBattleResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenBattleResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenBattleResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FromGuildHall != p1.FromGuildHall)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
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
		if (!RollCardIds_.Equals(p1.RollCardIds_))
		{
			return false;
		}
		if (BattleDamage != p1.BattleDamage)
		{
			return false;
		}
		if (!DamageRewards_.Equals(p1.DamageRewards_))
		{
			return false;
		}
		if (!GainAchievementIds_.Equals(p1.GainAchievementIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FromGuildHall)
		{
			num ^= FromGuildHall.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= RollCardIds_.GetHashCode();
		if (BattleDamage != 0)
		{
			num ^= BattleDamage.GetHashCode();
		}
		num ^= DamageRewards_.GetHashCode();
		num ^= GainAchievementIds_.GetHashCode();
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
		if (FromGuildHall)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(FromGuildHall);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Param2);
		}
		if (IsWin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsWin);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		RollCardIds_.WriteTo(p1, _repeated_RollCardIds_codec);
		if (BattleDamage != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleDamage);
		}
		DamageRewards_.WriteTo(p1, _repeated_DamageRewards_codec);
		GainAchievementIds_.WriteTo(p1, _repeated_GainAchievementIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FromGuildHall)
		{
			num += 2;
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += RollCardIds_.CalculateSize(_repeated_RollCardIds_codec);
		if (BattleDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDamage);
		}
		num += DamageRewards_.CalculateSize(_repeated_DamageRewards_codec);
		num += GainAchievementIds_.CalculateSize(_repeated_GainAchievementIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenBattleResultInfo p1)
	{
		if (p1 != null)
		{
			if (p1.FromGuildHall)
			{
				FromGuildHall = p1.FromGuildHall;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
			}
			if (p1.Param2 != 0)
			{
				Param2 = p1.Param2;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			Rewards_.Add(p1.Rewards_);
			RollCardIds_.Add(p1.RollCardIds_);
			if (p1.BattleDamage != 0)
			{
				BattleDamage = p1.BattleDamage;
			}
			DamageRewards_.Add(p1.DamageRewards_);
			GainAchievementIds_.Add(p1.GainAchievementIds_);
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
				FromGuildHall = p1.ReadBool();
				break;
			case 16u:
				Param1 = p1.ReadInt32();
				break;
			case 24u:
				Param2 = p1.ReadInt32();
				break;
			case 32u:
				IsWin = p1.ReadBool();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 48u:
			case 50u:
				RollCardIds_.AddEntriesFrom(p1, _repeated_RollCardIds_codec);
				break;
			case 56u:
				BattleDamage = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				DamageRewards_.AddEntriesFrom(p1, _repeated_DamageRewards_codec);
				break;
			case 72u:
			case 74u:
				GainAchievementIds_.AddEntriesFrom(p1, _repeated_GainAchievementIds_codec);
				break;
			}
		}
	}
}
