using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOldWorldClassicWeeklyRewardInfo : IMessage<ConfigDataOldWorldClassicWeeklyRewardInfo>, IMessage, IEquatable<ConfigDataOldWorldClassicWeeklyRewardInfo>, IDeepCloneable<ConfigDataOldWorldClassicWeeklyRewardInfo>
{
	private static readonly MessageParser<ConfigDataOldWorldClassicWeeklyRewardInfo> _parser = new MessageParser<ConfigDataOldWorldClassicWeeklyRewardInfo>(() => new ConfigDataOldWorldClassicWeeklyRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TreasureBoxFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_TreasureBox_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> TreasureBox_ = CommonFields.DefaultInts;

	public const int TreasureBoxEnergyCostFieldNumber = 4;

	private int TreasureBoxEnergyCost_;

	public const int TreasureBoxPlayerExpFieldNumber = 5;

	private int TreasureBoxPlayerExp_;

	public const int CurrencyListFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_CurrencyList_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> CurrencyList_ = CommonFields.DefaultItemInfos;

	public const int ConsumeEnergyFieldNumber = 7;

	private int ConsumeEnergy_;

	public const int PlayerExpFieldNumber = 8;

	private int PlayerExp_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOldWorldClassicWeeklyRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOldWorldClassicWeeklyRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureBox => TreasureBox_;

	[DebuggerNonUserCode]
	public int TreasureBoxEnergyCost
	{
		get
		{
			return TreasureBoxEnergyCost_;
		}
		set
		{
			TreasureBoxEnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TreasureBoxPlayerExp
	{
		get
		{
			return TreasureBoxPlayerExp_;
		}
		set
		{
			TreasureBoxPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> CurrencyList => CurrencyList_;

	[DebuggerNonUserCode]
	public int ConsumeEnergy
	{
		get
		{
			return ConsumeEnergy_;
		}
		set
		{
			ConsumeEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataOldWorldClassicWeeklyRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOldWorldClassicWeeklyRewardInfo(ConfigDataOldWorldClassicWeeklyRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TreasureBox_ = p1.TreasureBox_.Clone();
		TreasureBoxEnergyCost_ = p1.TreasureBoxEnergyCost_;
		TreasureBoxPlayerExp_ = p1.TreasureBoxPlayerExp_;
		CurrencyList_ = p1.CurrencyList_.Clone();
		ConsumeEnergy_ = p1.ConsumeEnergy_;
		PlayerExp_ = p1.PlayerExp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOldWorldClassicWeeklyRewardInfo Clone()
	{
		return new ConfigDataOldWorldClassicWeeklyRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOldWorldClassicWeeklyRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOldWorldClassicWeeklyRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!TreasureBox_.Equals(p1.TreasureBox_))
		{
			return false;
		}
		if (TreasureBoxEnergyCost != p1.TreasureBoxEnergyCost)
		{
			return false;
		}
		if (TreasureBoxPlayerExp != p1.TreasureBoxPlayerExp)
		{
			return false;
		}
		if (!CurrencyList_.Equals(p1.CurrencyList_))
		{
			return false;
		}
		if (ConsumeEnergy != p1.ConsumeEnergy)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= TreasureBox_.GetHashCode();
		if (TreasureBoxEnergyCost != 0)
		{
			num ^= TreasureBoxEnergyCost.GetHashCode();
		}
		if (TreasureBoxPlayerExp != 0)
		{
			num ^= TreasureBoxPlayerExp.GetHashCode();
		}
		num ^= CurrencyList_.GetHashCode();
		if (ConsumeEnergy != 0)
		{
			num ^= ConsumeEnergy.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		TreasureBox_.WriteTo(p1, _repeated_TreasureBox_codec);
		if (TreasureBoxEnergyCost != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TreasureBoxEnergyCost);
		}
		if (TreasureBoxPlayerExp != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TreasureBoxPlayerExp);
		}
		CurrencyList_.WriteTo(p1, _repeated_CurrencyList_codec);
		if (ConsumeEnergy != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ConsumeEnergy);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PlayerExp);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += TreasureBox_.CalculateSize(_repeated_TreasureBox_codec);
		if (TreasureBoxEnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureBoxEnergyCost);
		}
		if (TreasureBoxPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureBoxPlayerExp);
		}
		num += CurrencyList_.CalculateSize(_repeated_CurrencyList_codec);
		if (ConsumeEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeEnergy);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOldWorldClassicWeeklyRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (TreasureBox_ == CommonFields.DefaultInts)
		{
			TreasureBox_ = CommonFields.TempInts;
			TreasureBox_.Add(p1.TreasureBox_);
			if (TreasureBox_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TreasureBox_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TreasureBox_.Add(p1.TreasureBox_);
		}
		if (p1.TreasureBoxEnergyCost != 0)
		{
			TreasureBoxEnergyCost = p1.TreasureBoxEnergyCost;
		}
		if (p1.TreasureBoxPlayerExp != 0)
		{
			TreasureBoxPlayerExp = p1.TreasureBoxPlayerExp;
		}
		if (CurrencyList_ == CommonFields.DefaultItemInfos)
		{
			CurrencyList_ = CommonFields.TempItemInfos;
			CurrencyList_.Add(p1.CurrencyList_);
			if (CurrencyList_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				CurrencyList_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			CurrencyList_.Add(p1.CurrencyList_);
		}
		if (p1.ConsumeEnergy != 0)
		{
			ConsumeEnergy = p1.ConsumeEnergy;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (TreasureBox_ == CommonFields.DefaultInts)
				{
					TreasureBox_ = CommonFields.TempInts;
					TreasureBox_.AddEntriesFrom(p1, _repeated_TreasureBox_codec);
					if (TreasureBox_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TreasureBox_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TreasureBox_.AddEntriesFrom(p1, _repeated_TreasureBox_codec);
				}
				break;
			case 32u:
				TreasureBoxEnergyCost = p1.ReadInt32();
				break;
			case 40u:
				TreasureBoxPlayerExp = p1.ReadInt32();
				break;
			case 50u:
				if (CurrencyList_ == CommonFields.DefaultItemInfos)
				{
					CurrencyList_ = CommonFields.TempItemInfos;
					CurrencyList_.AddEntriesFrom(p1, _repeated_CurrencyList_codec);
					if (CurrencyList_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						CurrencyList_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					CurrencyList_.AddEntriesFrom(p1, _repeated_CurrencyList_codec);
				}
				break;
			case 56u:
				ConsumeEnergy = p1.ReadInt32();
				break;
			case 64u:
				PlayerExp = p1.ReadInt32();
				break;
			}
		}
	}
}
