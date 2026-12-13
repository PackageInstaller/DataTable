using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameJoinModeInfo : IMessage<ConfigDataBotGameJoinModeInfo>, IMessage, IEquatable<ConfigDataBotGameJoinModeInfo>, IDeepCloneable<ConfigDataBotGameJoinModeInfo>
{
	private static readonly MessageParser<ConfigDataBotGameJoinModeInfo> _parser = new MessageParser<ConfigDataBotGameJoinModeInfo>(() => new ConfigDataBotGameJoinModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int JoinModeFieldNumber = 3;

	private BotGameJoinModeType JoinMode_;

	public const int ScoreBaseFieldNumber = 4;

	private int ScoreBase_;

	public const int MultieFieldNumber = 5;

	private static readonly FieldCodec<JoinModeRangeInfo> _repeated_Multie_codec = FieldCodec.ForMessage(42u, JoinModeRangeInfo.Parser);

	private RepeatedField<JoinModeRangeInfo> Multie_ = CommonFields.DefaultJoinModeRangeInfos;

	public const int RankTypeFieldNumber = 6;

	private RankingListType RankType_;

	public const int RankP0FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_RankP0_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> RankP0_ = CommonFields.DefaultInts;

	public const int MultiRankTypesFieldNumber = 8;

	private static readonly FieldCodec<RankingListType> _repeated_MultiRankTypes_codec = FieldCodec.ForEnum(66u, (RankingListType result) => (int)result, (int result) => (RankingListType)result);

	private RepeatedField<RankingListType> MultiRankTypes_ = CommonFields.DefaultRankingListTypes;

	public const int ResIdListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ResIdList_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> ResIdList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameJoinModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameJoinModeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BotGameJoinModeType JoinMode
	{
		get
		{
			return JoinMode_;
		}
		set
		{
			JoinMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreBase
	{
		get
		{
			return ScoreBase_;
		}
		set
		{
			ScoreBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<JoinModeRangeInfo> Multie => Multie_;

	[DebuggerNonUserCode]
	public RankingListType RankType
	{
		get
		{
			return RankType_;
		}
		set
		{
			RankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RankP0 => RankP0_;

	[DebuggerNonUserCode]
	public RepeatedField<RankingListType> MultiRankTypes => MultiRankTypes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ResIdList => ResIdList_;

	public IEnumerable<int> GetP0Ranks()
	{
		if (JoinMode == BotGameJoinModeType.BotGameJoinModeType_CliqueChallenge)
		{
			foreach (RankingListType multiRankType in MultiRankTypes)
			{
				yield return (int)multiRankType;
			}
			yield break;
		}
		foreach (int item in RankP0)
		{
			yield return item;
		}
	}

	public int CalcWeight(int _1)
	{
		int num = 0;
		foreach (JoinModeRangeInfo item in Multie)
		{
			if (_1 >= item.Start && _1 <= item.End)
			{
				num = item.Weight;
			}
		}
		if (num == 0 && Multie.Count > 0)
		{
			JoinModeRangeInfo joinModeRangeInfo = Multie.get_Item(Multie.Count - 1);
			if (joinModeRangeInfo.End == -1)
			{
				num = joinModeRangeInfo.Weight;
			}
		}
		return ScoreBase * num;
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeInfo(ConfigDataBotGameJoinModeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		JoinMode_ = _1.JoinMode_;
		ScoreBase_ = _1.ScoreBase_;
		Multie_ = _1.Multie_.Clone();
		RankType_ = _1.RankType_;
		RankP0_ = _1.RankP0_.Clone();
		MultiRankTypes_ = _1.MultiRankTypes_.Clone();
		ResIdList_ = _1.ResIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeInfo Clone()
	{
		return new ConfigDataBotGameJoinModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameJoinModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameJoinModeInfo _1)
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
		if (JoinMode != _1.JoinMode)
		{
			return false;
		}
		if (ScoreBase != _1.ScoreBase)
		{
			return false;
		}
		if (!Multie_.Equals(_1.Multie_))
		{
			return false;
		}
		if (RankType != _1.RankType)
		{
			return false;
		}
		if (!RankP0_.Equals(_1.RankP0_))
		{
			return false;
		}
		if (!MultiRankTypes_.Equals(_1.MultiRankTypes_))
		{
			return false;
		}
		if (!ResIdList_.Equals(_1.ResIdList_))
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
		if (JoinMode != BotGameJoinModeType.BotGameJoinModeType_Unknow)
		{
			num ^= JoinMode.GetHashCode();
		}
		if (ScoreBase != 0)
		{
			num ^= ScoreBase.GetHashCode();
		}
		num ^= Multie_.GetHashCode();
		if (RankType != RankingListType.RankingListType_None)
		{
			num ^= RankType.GetHashCode();
		}
		num ^= RankP0_.GetHashCode();
		num ^= MultiRankTypes_.GetHashCode();
		num ^= ResIdList_.GetHashCode();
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
		if (JoinMode != BotGameJoinModeType.BotGameJoinModeType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)JoinMode);
		}
		if (ScoreBase != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ScoreBase);
		}
		Multie_.WriteTo(_1, _repeated_Multie_codec);
		if (RankType != RankingListType.RankingListType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)RankType);
		}
		RankP0_.WriteTo(_1, _repeated_RankP0_codec);
		MultiRankTypes_.WriteTo(_1, _repeated_MultiRankTypes_codec);
		ResIdList_.WriteTo(_1, _repeated_ResIdList_codec);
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
		if (JoinMode != BotGameJoinModeType.BotGameJoinModeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JoinMode);
		}
		if (ScoreBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreBase);
		}
		num += Multie_.CalculateSize(_repeated_Multie_codec);
		if (RankType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RankType);
		}
		num += RankP0_.CalculateSize(_repeated_RankP0_codec);
		num += MultiRankTypes_.CalculateSize(_repeated_MultiRankTypes_codec);
		num += ResIdList_.CalculateSize(_repeated_ResIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBotGameJoinModeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.JoinMode != BotGameJoinModeType.BotGameJoinModeType_Unknow)
		{
			JoinMode = _1.JoinMode;
		}
		if (_1.ScoreBase != 0)
		{
			ScoreBase = _1.ScoreBase;
		}
		if (Multie_ == CommonFields.DefaultJoinModeRangeInfos)
		{
			Multie_ = CommonFields.TempJoinModeRangeInfos;
			Multie_.Add(_1.Multie_);
			if (Multie_.Count != 0)
			{
				CommonFields.TempJoinModeRangeInfos = new RepeatedField<JoinModeRangeInfo>();
			}
			else
			{
				Multie_ = CommonFields.DefaultJoinModeRangeInfos;
			}
		}
		else
		{
			Multie_.Add(_1.Multie_);
		}
		if (_1.RankType != RankingListType.RankingListType_None)
		{
			RankType = _1.RankType;
		}
		if (RankP0_ == CommonFields.DefaultInts)
		{
			RankP0_ = CommonFields.TempInts;
			RankP0_.Add(_1.RankP0_);
			if (RankP0_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RankP0_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RankP0_.Add(_1.RankP0_);
		}
		if (MultiRankTypes_ == CommonFields.DefaultRankingListTypes)
		{
			MultiRankTypes_ = CommonFields.TempRankingListTypes;
			MultiRankTypes_.Add(_1.MultiRankTypes_);
			if (MultiRankTypes_.Count != 0)
			{
				CommonFields.TempRankingListTypes = new RepeatedField<RankingListType>();
			}
			else
			{
				MultiRankTypes_ = CommonFields.DefaultRankingListTypes;
			}
		}
		else
		{
			MultiRankTypes_.Add(_1.MultiRankTypes_);
		}
		if (ResIdList_ == CommonFields.DefaultInts)
		{
			ResIdList_ = CommonFields.TempInts;
			ResIdList_.Add(_1.ResIdList_);
			if (ResIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ResIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ResIdList_.Add(_1.ResIdList_);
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
				JoinMode_ = (BotGameJoinModeType)_1.ReadEnum();
				break;
			case 32u:
				ScoreBase = _1.ReadInt32();
				break;
			case 42u:
				if (Multie_ == CommonFields.DefaultJoinModeRangeInfos)
				{
					Multie_ = CommonFields.TempJoinModeRangeInfos;
					Multie_.AddEntriesFrom(_1, _repeated_Multie_codec);
					if (Multie_.Count != 0)
					{
						CommonFields.TempJoinModeRangeInfos = new RepeatedField<JoinModeRangeInfo>();
					}
					else
					{
						Multie_ = CommonFields.DefaultJoinModeRangeInfos;
					}
				}
				else
				{
					Multie_.AddEntriesFrom(_1, _repeated_Multie_codec);
				}
				break;
			case 48u:
				RankType_ = (RankingListType)_1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (RankP0_ == CommonFields.DefaultInts)
				{
					RankP0_ = CommonFields.TempInts;
					RankP0_.AddEntriesFrom(_1, _repeated_RankP0_codec);
					if (RankP0_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RankP0_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RankP0_.AddEntriesFrom(_1, _repeated_RankP0_codec);
				}
				break;
			case 64u:
			case 66u:
				if (MultiRankTypes_ == CommonFields.DefaultRankingListTypes)
				{
					MultiRankTypes_ = CommonFields.TempRankingListTypes;
					MultiRankTypes_.AddEntriesFrom(_1, _repeated_MultiRankTypes_codec);
					if (MultiRankTypes_.Count != 0)
					{
						CommonFields.TempRankingListTypes = new RepeatedField<RankingListType>();
					}
					else
					{
						MultiRankTypes_ = CommonFields.DefaultRankingListTypes;
					}
				}
				else
				{
					MultiRankTypes_.AddEntriesFrom(_1, _repeated_MultiRankTypes_codec);
				}
				break;
			case 72u:
			case 74u:
				if (ResIdList_ == CommonFields.DefaultInts)
				{
					ResIdList_ = CommonFields.TempInts;
					ResIdList_.AddEntriesFrom(_1, _repeated_ResIdList_codec);
					if (ResIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ResIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ResIdList_.AddEntriesFrom(_1, _repeated_ResIdList_codec);
				}
				break;
			}
		}
	}
}
