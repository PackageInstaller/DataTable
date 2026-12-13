using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonOrderInfo : IMessage<ConfigDataRefineDemonOrderInfo>, IMessage, IEquatable<ConfigDataRefineDemonOrderInfo>, IDeepCloneable<ConfigDataRefineDemonOrderInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonOrderInfo> _parser = new MessageParser<ConfigDataRefineDemonOrderInfo>(() => new ConfigDataRefineDemonOrderInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsCondOrderFieldNumber = 3;

	private bool IsCondOrder_;

	public const int ExistMilliSecondsFieldNumber = 4;

	private int ExistMilliSeconds_;

	public const int LeftTimeRewardsFieldNumber = 5;

	private static readonly FieldCodec<LeftTime2ScoreRate> _repeated_LeftTimeRewards_codec = FieldCodec.ForMessage(42u, LeftTime2ScoreRate.Parser);

	private RepeatedField<LeftTime2ScoreRate> LeftTimeRewards_ = CommonFields.DefaultLeftTime2ScoreRates;

	public const int FinishScoreFieldNumber = 6;

	private int FinishScore_;

	public const int RandomRecipesFieldNumber = 7;

	private int RandomRecipes_;

	public const int FixRecipeFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_FixRecipe_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> FixRecipe_ = CommonFields.DefaultInts;

	public const int UnlockCondFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_UnlockCond_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> UnlockCond_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonOrderInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonOrderInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsCondOrder
	{
		get
		{
			return IsCondOrder_;
		}
		set
		{
			IsCondOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExistMilliSeconds
	{
		get
		{
			return ExistMilliSeconds_;
		}
		set
		{
			ExistMilliSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<LeftTime2ScoreRate> LeftTimeRewards => LeftTimeRewards_;

	[DebuggerNonUserCode]
	public int FinishScore
	{
		get
		{
			return FinishScore_;
		}
		set
		{
			FinishScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomRecipes
	{
		get
		{
			return RandomRecipes_;
		}
		set
		{
			RandomRecipes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FixRecipe => FixRecipe_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderInfo(ConfigDataRefineDemonOrderInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsCondOrder_ = _1.IsCondOrder_;
		ExistMilliSeconds_ = _1.ExistMilliSeconds_;
		LeftTimeRewards_ = _1.LeftTimeRewards_.Clone();
		FinishScore_ = _1.FinishScore_;
		RandomRecipes_ = _1.RandomRecipes_;
		FixRecipe_ = _1.FixRecipe_.Clone();
		UnlockCond_ = _1.UnlockCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderInfo Clone()
	{
		return new ConfigDataRefineDemonOrderInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRefineDemonOrderInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonOrderInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (IsCondOrder != _1.IsCondOrder)
		{
			return false;
		}
		if (ExistMilliSeconds != _1.ExistMilliSeconds)
		{
			return false;
		}
		if (!LeftTimeRewards_.Equals(_1.LeftTimeRewards_))
		{
			return false;
		}
		if (FinishScore != _1.FinishScore)
		{
			return false;
		}
		if (RandomRecipes != _1.RandomRecipes)
		{
			return false;
		}
		if (!FixRecipe_.Equals(_1.FixRecipe_))
		{
			return false;
		}
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (IsCondOrder)
		{
			num ^= IsCondOrder.GetHashCode();
		}
		if (ExistMilliSeconds != 0)
		{
			num ^= ExistMilliSeconds.GetHashCode();
		}
		num ^= LeftTimeRewards_.GetHashCode();
		if (FinishScore != 0)
		{
			num ^= FinishScore.GetHashCode();
		}
		if (RandomRecipes != 0)
		{
			num ^= RandomRecipes.GetHashCode();
		}
		num ^= FixRecipe_.GetHashCode();
		num ^= UnlockCond_.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (IsCondOrder)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsCondOrder);
		}
		if (ExistMilliSeconds != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExistMilliSeconds);
		}
		LeftTimeRewards_.WriteTo(_1, _repeated_LeftTimeRewards_codec);
		if (FinishScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FinishScore);
		}
		if (RandomRecipes != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RandomRecipes);
		}
		FixRecipe_.WriteTo(_1, _repeated_FixRecipe_codec);
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (IsCondOrder)
		{
			num += 2;
		}
		if (ExistMilliSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExistMilliSeconds);
		}
		num += LeftTimeRewards_.CalculateSize(_repeated_LeftTimeRewards_codec);
		if (FinishScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishScore);
		}
		if (RandomRecipes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomRecipes);
		}
		num += FixRecipe_.CalculateSize(_repeated_FixRecipe_codec);
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonOrderInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsCondOrder)
		{
			IsCondOrder = _1.IsCondOrder;
		}
		if (_1.ExistMilliSeconds != 0)
		{
			ExistMilliSeconds = _1.ExistMilliSeconds;
		}
		if (LeftTimeRewards_ == CommonFields.DefaultLeftTime2ScoreRates)
		{
			LeftTimeRewards_ = CommonFields.TempLeftTime2ScoreRates;
			LeftTimeRewards_.Add(_1.LeftTimeRewards_);
			if (LeftTimeRewards_.Count != 0)
			{
				CommonFields.TempLeftTime2ScoreRates = new RepeatedField<LeftTime2ScoreRate>();
			}
			else
			{
				LeftTimeRewards_ = CommonFields.DefaultLeftTime2ScoreRates;
			}
		}
		else
		{
			LeftTimeRewards_.Add(_1.LeftTimeRewards_);
		}
		if (_1.FinishScore != 0)
		{
			FinishScore = _1.FinishScore;
		}
		if (_1.RandomRecipes != 0)
		{
			RandomRecipes = _1.RandomRecipes;
		}
		if (FixRecipe_ == CommonFields.DefaultInts)
		{
			FixRecipe_ = CommonFields.TempInts;
			FixRecipe_.Add(_1.FixRecipe_);
			if (FixRecipe_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FixRecipe_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FixRecipe_.Add(_1.FixRecipe_);
		}
		if (UnlockCond_ == CommonFields.DefaultInts)
		{
			UnlockCond_ = CommonFields.TempInts;
			UnlockCond_.Add(_1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockCond_.Add(_1.UnlockCond_);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				IsCondOrder = _1.ReadBool();
				break;
			case 32u:
				ExistMilliSeconds = _1.ReadInt32();
				break;
			case 42u:
				if (LeftTimeRewards_ == CommonFields.DefaultLeftTime2ScoreRates)
				{
					LeftTimeRewards_ = CommonFields.TempLeftTime2ScoreRates;
					LeftTimeRewards_.AddEntriesFrom(_1, _repeated_LeftTimeRewards_codec);
					if (LeftTimeRewards_.Count != 0)
					{
						CommonFields.TempLeftTime2ScoreRates = new RepeatedField<LeftTime2ScoreRate>();
					}
					else
					{
						LeftTimeRewards_ = CommonFields.DefaultLeftTime2ScoreRates;
					}
				}
				else
				{
					LeftTimeRewards_.AddEntriesFrom(_1, _repeated_LeftTimeRewards_codec);
				}
				break;
			case 48u:
				FinishScore = _1.ReadInt32();
				break;
			case 56u:
				RandomRecipes = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (FixRecipe_ == CommonFields.DefaultInts)
				{
					FixRecipe_ = CommonFields.TempInts;
					FixRecipe_.AddEntriesFrom(_1, _repeated_FixRecipe_codec);
					if (FixRecipe_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FixRecipe_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FixRecipe_.AddEntriesFrom(_1, _repeated_FixRecipe_codec);
				}
				break;
			case 72u:
			case 74u:
				if (UnlockCond_ == CommonFields.DefaultInts)
				{
					UnlockCond_ = CommonFields.TempInts;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			}
		}
	}
}
