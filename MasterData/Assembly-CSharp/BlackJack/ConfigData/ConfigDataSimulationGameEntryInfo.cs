using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameEntryInfo : IMessage<ConfigDataSimulationGameEntryInfo>, IMessage, IEquatable<ConfigDataSimulationGameEntryInfo>, IDeepCloneable<ConfigDataSimulationGameEntryInfo>
{
	private static readonly MessageParser<ConfigDataSimulationGameEntryInfo> _parser = new MessageParser<ConfigDataSimulationGameEntryInfo>(() => new ConfigDataSimulationGameEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaxDaysFieldNumber = 3;

	private int MaxDays_;

	public const int FameGroupIdFieldNumber = 4;

	private int FameGroupId_;

	public const int HallTechIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_HallTechIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> HallTechIds_ = CommonFields.DefaultInts;

	public const int TuneTitleIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_TuneTitleIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> TuneTitleIds_ = CommonFields.DefaultInts;

	public const int ActorIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ActorIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ActorIds_ = CommonFields.DefaultInts;

	public const int RecuritFeesFieldNumber = 8;

	private static readonly FieldCodec<RecuritFeeInfo> _repeated_RecuritFees_codec = FieldCodec.ForMessage(66u, RecuritFeeInfo.Parser);

	private RepeatedField<RecuritFeeInfo> RecuritFees_ = CommonFields.DefaultRecuritFeeInfos;

	public const int CommentIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_CommentIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> CommentIds_ = CommonFields.DefaultInts;

	public const int GiftHeadIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_GiftHeadIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> GiftHeadIds_ = CommonFields.DefaultInts;

	public const int TaskIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_TaskIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> TaskIds_ = CommonFields.DefaultInts;

	public const int UnlockBuildingFieldNumber = 12;

	private static readonly FieldCodec<SGUnLockCond> _repeated_UnlockBuilding_codec = FieldCodec.ForMessage(98u, SGUnLockCond.Parser);

	private RepeatedField<SGUnLockCond> UnlockBuilding_ = CommonFields.DefaultSGUnLockConds;

	public const int UnlockCommentFieldNumber = 13;

	private static readonly FieldCodec<SGUnLockCond> _repeated_UnlockComment_codec = FieldCodec.ForMessage(106u, SGUnLockCond.Parser);

	private RepeatedField<SGUnLockCond> UnlockComment_ = CommonFields.DefaultSGUnLockConds;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MaxDays
	{
		get
		{
			return MaxDays_;
		}
		set
		{
			MaxDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FameGroupId
	{
		get
		{
			return FameGroupId_;
		}
		set
		{
			FameGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HallTechIds => HallTechIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TuneTitleIds => TuneTitleIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActorIds => ActorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<RecuritFeeInfo> RecuritFees => RecuritFees_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CommentIds => CommentIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GiftHeadIds => GiftHeadIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TaskIds => TaskIds_;

	[DebuggerNonUserCode]
	public RepeatedField<SGUnLockCond> UnlockBuilding => UnlockBuilding_;

	[DebuggerNonUserCode]
	public RepeatedField<SGUnLockCond> UnlockComment => UnlockComment_;

	public int GetRecruitCost(int _1)
	{
		int result = 0;
		foreach (RecuritFeeInfo recuritFee in RecuritFees)
		{
			if (_1 >= recuritFee.Times)
			{
				result = recuritFee.InCome;
				continue;
			}
			break;
		}
		return result;
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameEntryInfo(ConfigDataSimulationGameEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MaxDays_ = _1.MaxDays_;
		FameGroupId_ = _1.FameGroupId_;
		HallTechIds_ = _1.HallTechIds_.Clone();
		TuneTitleIds_ = _1.TuneTitleIds_.Clone();
		ActorIds_ = _1.ActorIds_.Clone();
		RecuritFees_ = _1.RecuritFees_.Clone();
		CommentIds_ = _1.CommentIds_.Clone();
		GiftHeadIds_ = _1.GiftHeadIds_.Clone();
		TaskIds_ = _1.TaskIds_.Clone();
		UnlockBuilding_ = _1.UnlockBuilding_.Clone();
		UnlockComment_ = _1.UnlockComment_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameEntryInfo Clone()
	{
		return new ConfigDataSimulationGameEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSimulationGameEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameEntryInfo _1)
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
		if (MaxDays != _1.MaxDays)
		{
			return false;
		}
		if (FameGroupId != _1.FameGroupId)
		{
			return false;
		}
		if (!HallTechIds_.Equals(_1.HallTechIds_))
		{
			return false;
		}
		if (!TuneTitleIds_.Equals(_1.TuneTitleIds_))
		{
			return false;
		}
		if (!ActorIds_.Equals(_1.ActorIds_))
		{
			return false;
		}
		if (!RecuritFees_.Equals(_1.RecuritFees_))
		{
			return false;
		}
		if (!CommentIds_.Equals(_1.CommentIds_))
		{
			return false;
		}
		if (!GiftHeadIds_.Equals(_1.GiftHeadIds_))
		{
			return false;
		}
		if (!TaskIds_.Equals(_1.TaskIds_))
		{
			return false;
		}
		if (!UnlockBuilding_.Equals(_1.UnlockBuilding_))
		{
			return false;
		}
		if (!UnlockComment_.Equals(_1.UnlockComment_))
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
		if (MaxDays != 0)
		{
			num ^= MaxDays.GetHashCode();
		}
		if (FameGroupId != 0)
		{
			num ^= FameGroupId.GetHashCode();
		}
		num ^= HallTechIds_.GetHashCode();
		num ^= TuneTitleIds_.GetHashCode();
		num ^= ActorIds_.GetHashCode();
		num ^= RecuritFees_.GetHashCode();
		num ^= CommentIds_.GetHashCode();
		num ^= GiftHeadIds_.GetHashCode();
		num ^= TaskIds_.GetHashCode();
		num ^= UnlockBuilding_.GetHashCode();
		num ^= UnlockComment_.GetHashCode();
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
		if (MaxDays != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaxDays);
		}
		if (FameGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FameGroupId);
		}
		HallTechIds_.WriteTo(_1, _repeated_HallTechIds_codec);
		TuneTitleIds_.WriteTo(_1, _repeated_TuneTitleIds_codec);
		ActorIds_.WriteTo(_1, _repeated_ActorIds_codec);
		RecuritFees_.WriteTo(_1, _repeated_RecuritFees_codec);
		CommentIds_.WriteTo(_1, _repeated_CommentIds_codec);
		GiftHeadIds_.WriteTo(_1, _repeated_GiftHeadIds_codec);
		TaskIds_.WriteTo(_1, _repeated_TaskIds_codec);
		UnlockBuilding_.WriteTo(_1, _repeated_UnlockBuilding_codec);
		UnlockComment_.WriteTo(_1, _repeated_UnlockComment_codec);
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
		if (MaxDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDays);
		}
		if (FameGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FameGroupId);
		}
		num += HallTechIds_.CalculateSize(_repeated_HallTechIds_codec);
		num += TuneTitleIds_.CalculateSize(_repeated_TuneTitleIds_codec);
		num += ActorIds_.CalculateSize(_repeated_ActorIds_codec);
		num += RecuritFees_.CalculateSize(_repeated_RecuritFees_codec);
		num += CommentIds_.CalculateSize(_repeated_CommentIds_codec);
		num += GiftHeadIds_.CalculateSize(_repeated_GiftHeadIds_codec);
		num += TaskIds_.CalculateSize(_repeated_TaskIds_codec);
		num += UnlockBuilding_.CalculateSize(_repeated_UnlockBuilding_codec);
		num += UnlockComment_.CalculateSize(_repeated_UnlockComment_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSimulationGameEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MaxDays != 0)
		{
			MaxDays = _1.MaxDays;
		}
		if (_1.FameGroupId != 0)
		{
			FameGroupId = _1.FameGroupId;
		}
		if (HallTechIds_ == CommonFields.DefaultInts)
		{
			HallTechIds_ = CommonFields.TempInts;
			HallTechIds_.Add(_1.HallTechIds_);
			if (HallTechIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HallTechIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HallTechIds_.Add(_1.HallTechIds_);
		}
		if (TuneTitleIds_ == CommonFields.DefaultInts)
		{
			TuneTitleIds_ = CommonFields.TempInts;
			TuneTitleIds_.Add(_1.TuneTitleIds_);
			if (TuneTitleIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TuneTitleIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TuneTitleIds_.Add(_1.TuneTitleIds_);
		}
		if (ActorIds_ == CommonFields.DefaultInts)
		{
			ActorIds_ = CommonFields.TempInts;
			ActorIds_.Add(_1.ActorIds_);
			if (ActorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActorIds_.Add(_1.ActorIds_);
		}
		if (RecuritFees_ == CommonFields.DefaultRecuritFeeInfos)
		{
			RecuritFees_ = CommonFields.TempRecuritFeeInfos;
			RecuritFees_.Add(_1.RecuritFees_);
			if (RecuritFees_.Count != 0)
			{
				CommonFields.TempRecuritFeeInfos = new RepeatedField<RecuritFeeInfo>();
			}
			else
			{
				RecuritFees_ = CommonFields.DefaultRecuritFeeInfos;
			}
		}
		else
		{
			RecuritFees_.Add(_1.RecuritFees_);
		}
		if (CommentIds_ == CommonFields.DefaultInts)
		{
			CommentIds_ = CommonFields.TempInts;
			CommentIds_.Add(_1.CommentIds_);
			if (CommentIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CommentIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CommentIds_.Add(_1.CommentIds_);
		}
		if (GiftHeadIds_ == CommonFields.DefaultInts)
		{
			GiftHeadIds_ = CommonFields.TempInts;
			GiftHeadIds_.Add(_1.GiftHeadIds_);
			if (GiftHeadIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GiftHeadIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GiftHeadIds_.Add(_1.GiftHeadIds_);
		}
		if (TaskIds_ == CommonFields.DefaultInts)
		{
			TaskIds_ = CommonFields.TempInts;
			TaskIds_.Add(_1.TaskIds_);
			if (TaskIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TaskIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TaskIds_.Add(_1.TaskIds_);
		}
		if (UnlockBuilding_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockBuilding_ = CommonFields.TempSGUnLockConds;
			UnlockBuilding_.Add(_1.UnlockBuilding_);
			if (UnlockBuilding_.Count != 0)
			{
				CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
			}
			else
			{
				UnlockBuilding_ = CommonFields.DefaultSGUnLockConds;
			}
		}
		else
		{
			UnlockBuilding_.Add(_1.UnlockBuilding_);
		}
		if (UnlockComment_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockComment_ = CommonFields.TempSGUnLockConds;
			UnlockComment_.Add(_1.UnlockComment_);
			if (UnlockComment_.Count != 0)
			{
				CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
			}
			else
			{
				UnlockComment_ = CommonFields.DefaultSGUnLockConds;
			}
		}
		else
		{
			UnlockComment_.Add(_1.UnlockComment_);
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
				MaxDays = _1.ReadInt32();
				break;
			case 32u:
				FameGroupId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (HallTechIds_ == CommonFields.DefaultInts)
				{
					HallTechIds_ = CommonFields.TempInts;
					HallTechIds_.AddEntriesFrom(_1, _repeated_HallTechIds_codec);
					if (HallTechIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HallTechIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HallTechIds_.AddEntriesFrom(_1, _repeated_HallTechIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (TuneTitleIds_ == CommonFields.DefaultInts)
				{
					TuneTitleIds_ = CommonFields.TempInts;
					TuneTitleIds_.AddEntriesFrom(_1, _repeated_TuneTitleIds_codec);
					if (TuneTitleIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TuneTitleIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TuneTitleIds_.AddEntriesFrom(_1, _repeated_TuneTitleIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (ActorIds_ == CommonFields.DefaultInts)
				{
					ActorIds_ = CommonFields.TempInts;
					ActorIds_.AddEntriesFrom(_1, _repeated_ActorIds_codec);
					if (ActorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActorIds_.AddEntriesFrom(_1, _repeated_ActorIds_codec);
				}
				break;
			case 66u:
				if (RecuritFees_ == CommonFields.DefaultRecuritFeeInfos)
				{
					RecuritFees_ = CommonFields.TempRecuritFeeInfos;
					RecuritFees_.AddEntriesFrom(_1, _repeated_RecuritFees_codec);
					if (RecuritFees_.Count != 0)
					{
						CommonFields.TempRecuritFeeInfos = new RepeatedField<RecuritFeeInfo>();
					}
					else
					{
						RecuritFees_ = CommonFields.DefaultRecuritFeeInfos;
					}
				}
				else
				{
					RecuritFees_.AddEntriesFrom(_1, _repeated_RecuritFees_codec);
				}
				break;
			case 72u:
			case 74u:
				if (CommentIds_ == CommonFields.DefaultInts)
				{
					CommentIds_ = CommonFields.TempInts;
					CommentIds_.AddEntriesFrom(_1, _repeated_CommentIds_codec);
					if (CommentIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CommentIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CommentIds_.AddEntriesFrom(_1, _repeated_CommentIds_codec);
				}
				break;
			case 80u:
			case 82u:
				if (GiftHeadIds_ == CommonFields.DefaultInts)
				{
					GiftHeadIds_ = CommonFields.TempInts;
					GiftHeadIds_.AddEntriesFrom(_1, _repeated_GiftHeadIds_codec);
					if (GiftHeadIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GiftHeadIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GiftHeadIds_.AddEntriesFrom(_1, _repeated_GiftHeadIds_codec);
				}
				break;
			case 88u:
			case 90u:
				if (TaskIds_ == CommonFields.DefaultInts)
				{
					TaskIds_ = CommonFields.TempInts;
					TaskIds_.AddEntriesFrom(_1, _repeated_TaskIds_codec);
					if (TaskIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TaskIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TaskIds_.AddEntriesFrom(_1, _repeated_TaskIds_codec);
				}
				break;
			case 98u:
				if (UnlockBuilding_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockBuilding_ = CommonFields.TempSGUnLockConds;
					UnlockBuilding_.AddEntriesFrom(_1, _repeated_UnlockBuilding_codec);
					if (UnlockBuilding_.Count != 0)
					{
						CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
					}
					else
					{
						UnlockBuilding_ = CommonFields.DefaultSGUnLockConds;
					}
				}
				else
				{
					UnlockBuilding_.AddEntriesFrom(_1, _repeated_UnlockBuilding_codec);
				}
				break;
			case 106u:
				if (UnlockComment_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockComment_ = CommonFields.TempSGUnLockConds;
					UnlockComment_.AddEntriesFrom(_1, _repeated_UnlockComment_codec);
					if (UnlockComment_.Count != 0)
					{
						CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
					}
					else
					{
						UnlockComment_ = CommonFields.DefaultSGUnLockConds;
					}
				}
				else
				{
					UnlockComment_.AddEntriesFrom(_1, _repeated_UnlockComment_codec);
				}
				break;
			}
		}
	}
}
