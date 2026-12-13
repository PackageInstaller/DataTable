using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowHeadlinesItemInfo : IMessage<ConfigDataBackFlowHeadlinesItemInfo>, IMessage, IEquatable<ConfigDataBackFlowHeadlinesItemInfo>, IDeepCloneable<ConfigDataBackFlowHeadlinesItemInfo>
{
	private static readonly MessageParser<ConfigDataBackFlowHeadlinesItemInfo> _parser = new MessageParser<ConfigDataBackFlowHeadlinesItemInfo>(() => new ConfigDataBackFlowHeadlinesItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DisableFieldNumber = 3;

	private bool Disable_;

	public const int IsMainFieldNumber = 4;

	private bool IsMain_;

	public const int PriorityFieldNumber = 5;

	private int Priority_;

	public const int GameFunctionTypeFieldNumber = 6;

	private GameFunctionType GameFunctionType_;

	public const int OperationalActivityParmsFieldNumber = 7;

	private static readonly FieldCodec<ActivityParam> _repeated_OperationalActivityParms_codec = FieldCodec.ForMessage(58u, ActivityParam.Parser);

	private RepeatedField<ActivityParam> OperationalActivityParms_ = CommonFields.DefaultActivityParams;

	public const int ConditionsForRecommendFieldNumber = 8;

	private static readonly FieldCodec<ConditionInfo> _repeated_ConditionsForRecommend_codec = FieldCodec.ForMessage(66u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ConditionsForRecommend_ = CommonFields.DefaultConditionInfos;

	public const int ConditionsForOpenFieldNumber = 9;

	private static readonly FieldCodec<ConditionInfo> _repeated_ConditionsForOpen_codec = FieldCodec.ForMessage(74u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ConditionsForOpen_ = CommonFields.DefaultConditionInfos;

	public const int RewardFieldNumber = 10;

	private int Reward_;

	public const int BGImageFieldNumber = 11;

	private string BGImage_ = "";

	public const int DropItemsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_DropItems_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> DropItems_ = CommonFields.DefaultInts;

	public const int PlayTitleKeyFieldNumber = 13;

	private string PlayTitleKey_ = "";

	public const int PlayDescKeyFieldNumber = 14;

	private string PlayDescKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowHeadlinesItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowHeadlinesItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool Disable
	{
		get
		{
			return Disable_;
		}
		set
		{
			Disable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMain
	{
		get
		{
			return IsMain_;
		}
		set
		{
			IsMain_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActivityParam> OperationalActivityParms => OperationalActivityParms_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ConditionsForRecommend => ConditionsForRecommend_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ConditionsForOpen => ConditionsForOpen_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGImage
	{
		get
		{
			return BGImage_;
		}
		set
		{
			BGImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DropItems => DropItems_;

	[DebuggerNonUserCode]
	public string PlayTitleKey
	{
		get
		{
			return PlayTitleKey_;
		}
		set
		{
			PlayTitleKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PlayTitle => ConfigDataUtils._0024kGb(PlayTitleKey);

	[DebuggerNonUserCode]
	public string PlayDescKey
	{
		get
		{
			return PlayDescKey_;
		}
		set
		{
			PlayDescKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PlayDesc => ConfigDataUtils._0024kGb(PlayDescKey);

	[DebuggerNonUserCode]
	public ConfigDataBackFlowHeadlinesItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowHeadlinesItemInfo(ConfigDataBackFlowHeadlinesItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Disable_ = _1.Disable_;
		IsMain_ = _1.IsMain_;
		Priority_ = _1.Priority_;
		GameFunctionType_ = _1.GameFunctionType_;
		OperationalActivityParms_ = _1.OperationalActivityParms_.Clone();
		ConditionsForRecommend_ = _1.ConditionsForRecommend_.Clone();
		ConditionsForOpen_ = _1.ConditionsForOpen_.Clone();
		Reward_ = _1.Reward_;
		BGImage_ = _1.BGImage_;
		DropItems_ = _1.DropItems_.Clone();
		PlayTitleKey_ = _1.PlayTitleKey_;
		PlayDescKey_ = _1.PlayDescKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowHeadlinesItemInfo Clone()
	{
		return new ConfigDataBackFlowHeadlinesItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBackFlowHeadlinesItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowHeadlinesItemInfo _1)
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
		if (Disable != _1.Disable)
		{
			return false;
		}
		if (IsMain != _1.IsMain)
		{
			return false;
		}
		if (Priority != _1.Priority)
		{
			return false;
		}
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (!OperationalActivityParms_.Equals(_1.OperationalActivityParms_))
		{
			return false;
		}
		if (!ConditionsForRecommend_.Equals(_1.ConditionsForRecommend_))
		{
			return false;
		}
		if (!ConditionsForOpen_.Equals(_1.ConditionsForOpen_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (BGImage != _1.BGImage)
		{
			return false;
		}
		if (!DropItems_.Equals(_1.DropItems_))
		{
			return false;
		}
		if (PlayTitleKey != _1.PlayTitleKey)
		{
			return false;
		}
		if (PlayDescKey != _1.PlayDescKey)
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
		if (Disable)
		{
			num ^= Disable.GetHashCode();
		}
		if (IsMain)
		{
			num ^= IsMain.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		num ^= OperationalActivityParms_.GetHashCode();
		num ^= ConditionsForRecommend_.GetHashCode();
		num ^= ConditionsForOpen_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (BGImage.Length != 0)
		{
			num ^= BGImage.GetHashCode();
		}
		num ^= DropItems_.GetHashCode();
		if (PlayTitleKey.Length != 0)
		{
			num ^= PlayTitleKey.GetHashCode();
		}
		if (PlayDescKey.Length != 0)
		{
			num ^= PlayDescKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Disable)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Disable);
		}
		if (IsMain)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsMain);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Priority);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)GameFunctionType);
		}
		OperationalActivityParms_.WriteTo(_1, _repeated_OperationalActivityParms_codec);
		ConditionsForRecommend_.WriteTo(_1, _repeated_ConditionsForRecommend_codec);
		ConditionsForOpen_.WriteTo(_1, _repeated_ConditionsForOpen_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Reward);
		}
		if (BGImage.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(BGImage);
		}
		DropItems_.WriteTo(_1, _repeated_DropItems_codec);
		if (PlayTitleKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(PlayTitleKey);
		}
		if (PlayDescKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(PlayDescKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Disable)
		{
			num += 2;
		}
		if (IsMain)
		{
			num += 2;
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunctionType);
		}
		num += OperationalActivityParms_.CalculateSize(_repeated_OperationalActivityParms_codec);
		num += ConditionsForRecommend_.CalculateSize(_repeated_ConditionsForRecommend_codec);
		num += ConditionsForOpen_.CalculateSize(_repeated_ConditionsForOpen_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (BGImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGImage);
		}
		num += DropItems_.CalculateSize(_repeated_DropItems_codec);
		if (PlayTitleKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayTitleKey);
		}
		if (PlayDescKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayDescKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowHeadlinesItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Disable)
		{
			Disable = _1.Disable;
		}
		if (_1.IsMain)
		{
			IsMain = _1.IsMain;
		}
		if (_1.Priority != 0)
		{
			Priority = _1.Priority;
		}
		if (_1.GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			GameFunctionType = _1.GameFunctionType;
		}
		if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
		{
			OperationalActivityParms_ = CommonFields.TempActivityParams;
			OperationalActivityParms_.Add(_1.OperationalActivityParms_);
			if (OperationalActivityParms_.Count != 0)
			{
				CommonFields.TempActivityParams = new RepeatedField<ActivityParam>();
			}
			else
			{
				OperationalActivityParms_ = CommonFields.DefaultActivityParams;
			}
		}
		else
		{
			OperationalActivityParms_.Add(_1.OperationalActivityParms_);
		}
		if (ConditionsForRecommend_ == CommonFields.DefaultConditionInfos)
		{
			ConditionsForRecommend_ = CommonFields.TempConditionInfos;
			ConditionsForRecommend_.Add(_1.ConditionsForRecommend_);
			if (ConditionsForRecommend_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				ConditionsForRecommend_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			ConditionsForRecommend_.Add(_1.ConditionsForRecommend_);
		}
		if (ConditionsForOpen_ == CommonFields.DefaultConditionInfos)
		{
			ConditionsForOpen_ = CommonFields.TempConditionInfos;
			ConditionsForOpen_.Add(_1.ConditionsForOpen_);
			if (ConditionsForOpen_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				ConditionsForOpen_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			ConditionsForOpen_.Add(_1.ConditionsForOpen_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.BGImage.Length != 0)
		{
			BGImage = _1.BGImage;
		}
		if (DropItems_ == CommonFields.DefaultInts)
		{
			DropItems_ = CommonFields.TempInts;
			DropItems_.Add(_1.DropItems_);
			if (DropItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropItems_.Add(_1.DropItems_);
		}
		if (_1.PlayTitleKey.Length != 0)
		{
			PlayTitleKey = _1.PlayTitleKey;
		}
		if (_1.PlayDescKey.Length != 0)
		{
			PlayDescKey = _1.PlayDescKey;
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
				Disable = _1.ReadBool();
				break;
			case 32u:
				IsMain = _1.ReadBool();
				break;
			case 40u:
				Priority = _1.ReadInt32();
				break;
			case 48u:
				GameFunctionType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 58u:
				if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
				{
					OperationalActivityParms_ = CommonFields.TempActivityParams;
					OperationalActivityParms_.AddEntriesFrom(_1, _repeated_OperationalActivityParms_codec);
					if (OperationalActivityParms_.Count != 0)
					{
						CommonFields.TempActivityParams = new RepeatedField<ActivityParam>();
					}
					else
					{
						OperationalActivityParms_ = CommonFields.DefaultActivityParams;
					}
				}
				else
				{
					OperationalActivityParms_.AddEntriesFrom(_1, _repeated_OperationalActivityParms_codec);
				}
				break;
			case 66u:
				if (ConditionsForRecommend_ == CommonFields.DefaultConditionInfos)
				{
					ConditionsForRecommend_ = CommonFields.TempConditionInfos;
					ConditionsForRecommend_.AddEntriesFrom(_1, _repeated_ConditionsForRecommend_codec);
					if (ConditionsForRecommend_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						ConditionsForRecommend_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					ConditionsForRecommend_.AddEntriesFrom(_1, _repeated_ConditionsForRecommend_codec);
				}
				break;
			case 74u:
				if (ConditionsForOpen_ == CommonFields.DefaultConditionInfos)
				{
					ConditionsForOpen_ = CommonFields.TempConditionInfos;
					ConditionsForOpen_.AddEntriesFrom(_1, _repeated_ConditionsForOpen_codec);
					if (ConditionsForOpen_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						ConditionsForOpen_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					ConditionsForOpen_.AddEntriesFrom(_1, _repeated_ConditionsForOpen_codec);
				}
				break;
			case 80u:
				Reward = _1.ReadInt32();
				break;
			case 90u:
				BGImage = string.Intern(_1.ReadString());
				break;
			case 96u:
			case 98u:
				if (DropItems_ == CommonFields.DefaultInts)
				{
					DropItems_ = CommonFields.TempInts;
					DropItems_.AddEntriesFrom(_1, _repeated_DropItems_codec);
					if (DropItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropItems_.AddEntriesFrom(_1, _repeated_DropItems_codec);
				}
				break;
			case 106u:
				PlayTitleKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				PlayDescKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
