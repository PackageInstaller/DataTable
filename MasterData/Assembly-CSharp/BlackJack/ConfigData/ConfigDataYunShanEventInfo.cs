using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanEventInfo : IMessage<ConfigDataYunShanEventInfo>, IMessage, IEquatable<ConfigDataYunShanEventInfo>, IDeepCloneable<ConfigDataYunShanEventInfo>
{
	private ConfigDataYunShanAreaInfo m_areaInfo;

	private static readonly MessageParser<ConfigDataYunShanEventInfo> _parser = new MessageParser<ConfigDataYunShanEventInfo>(() => new ConfigDataYunShanEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreEventIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PreEventIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PreEventIds_ = CommonFields.DefaultInts;

	public const int DisapperEventIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DisapperEventIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DisapperEventIds_ = CommonFields.DefaultInts;

	public const int AreaFieldNumber = 5;

	private int Area_;

	public const int TriggerTypeFieldNumber = 6;

	private YunShanEventTriggerType TriggerType_;

	public const int ParamFieldNumber = 7;

	private int Param_;

	public const int IsProgressFieldNumber = 8;

	private bool IsProgress_;

	public const int IsMasterFieldNumber = 9;

	private bool IsMaster_;

	public const int ExpFieldNumber = 10;

	private int Exp_;

	public const int RewardFieldNumber = 11;

	private int Reward_;

	public const int JoinCharIdFieldNumber = 12;

	private int JoinCharId_;

	public const int QuitCharIdFieldNumber = 13;

	private int QuitCharId_;

	public const int DialogBeforeIdFieldNumber = 14;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 15;

	private int DialogAfterId_;

	public const int BubbleResPathFieldNumber = 16;

	private string BubbleResPath_ = "";

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PreEventIds => PreEventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DisapperEventIds => DisapperEventIds_;

	[DebuggerNonUserCode]
	public int Area
	{
		get
		{
			return Area_;
		}
		set
		{
			Area_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanEventTriggerType TriggerType
	{
		get
		{
			return TriggerType_;
		}
		set
		{
			TriggerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param
	{
		get
		{
			return Param_;
		}
		set
		{
			Param_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsProgress
	{
		get
		{
			return IsProgress_;
		}
		set
		{
			IsProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMaster
	{
		get
		{
			return IsMaster_;
		}
		set
		{
			IsMaster_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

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
	public int JoinCharId
	{
		get
		{
			return JoinCharId_;
		}
		set
		{
			JoinCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int QuitCharId
	{
		get
		{
			return QuitCharId_;
		}
		set
		{
			QuitCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BubbleResPath
	{
		get
		{
			return BubbleResPath_;
		}
		set
		{
			BubbleResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	public void SetAreaInfo(ConfigDataYunShanAreaInfo _1)
	{
		m_areaInfo = _1;
	}

	public ConfigDataYunShanAreaInfo GetAreaInfo()
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo();
		return m_areaInfo;
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEventInfo(ConfigDataYunShanEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PreEventIds_ = _1.PreEventIds_.Clone();
		DisapperEventIds_ = _1.DisapperEventIds_.Clone();
		Area_ = _1.Area_;
		TriggerType_ = _1.TriggerType_;
		Param_ = _1.Param_;
		IsProgress_ = _1.IsProgress_;
		IsMaster_ = _1.IsMaster_;
		Exp_ = _1.Exp_;
		Reward_ = _1.Reward_;
		JoinCharId_ = _1.JoinCharId_;
		QuitCharId_ = _1.QuitCharId_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		BubbleResPath_ = _1.BubbleResPath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEventInfo Clone()
	{
		return new ConfigDataYunShanEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataYunShanEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanEventInfo _1)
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
		if (!PreEventIds_.Equals(_1.PreEventIds_))
		{
			return false;
		}
		if (!DisapperEventIds_.Equals(_1.DisapperEventIds_))
		{
			return false;
		}
		if (Area != _1.Area)
		{
			return false;
		}
		if (TriggerType != _1.TriggerType)
		{
			return false;
		}
		if (Param != _1.Param)
		{
			return false;
		}
		if (IsProgress != _1.IsProgress)
		{
			return false;
		}
		if (IsMaster != _1.IsMaster)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (JoinCharId != _1.JoinCharId)
		{
			return false;
		}
		if (QuitCharId != _1.QuitCharId)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (BubbleResPath != _1.BubbleResPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		num ^= PreEventIds_.GetHashCode();
		num ^= DisapperEventIds_.GetHashCode();
		if (Area != 0)
		{
			num ^= Area.GetHashCode();
		}
		if (TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			num ^= TriggerType.GetHashCode();
		}
		if (Param != 0)
		{
			num ^= Param.GetHashCode();
		}
		if (IsProgress)
		{
			num ^= IsProgress.GetHashCode();
		}
		if (IsMaster)
		{
			num ^= IsMaster.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (JoinCharId != 0)
		{
			num ^= JoinCharId.GetHashCode();
		}
		if (QuitCharId != 0)
		{
			num ^= QuitCharId.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (BubbleResPath.Length != 0)
		{
			num ^= BubbleResPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		PreEventIds_.WriteTo(_1, _repeated_PreEventIds_codec);
		DisapperEventIds_.WriteTo(_1, _repeated_DisapperEventIds_codec);
		if (Area != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Area);
		}
		if (TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)TriggerType);
		}
		if (Param != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Param);
		}
		if (IsProgress)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsProgress);
		}
		if (IsMaster)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsMaster);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Exp);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Reward);
		}
		if (JoinCharId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(JoinCharId);
		}
		if (QuitCharId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(QuitCharId);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(DialogAfterId);
		}
		if (BubbleResPath.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(BubbleResPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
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
		num += PreEventIds_.CalculateSize(_repeated_PreEventIds_codec);
		num += DisapperEventIds_.CalculateSize(_repeated_DisapperEventIds_codec);
		if (Area != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Area);
		}
		if (TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TriggerType);
		}
		if (Param != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param);
		}
		if (IsProgress)
		{
			num += 2;
		}
		if (IsMaster)
		{
			num += 2;
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (JoinCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinCharId);
		}
		if (QuitCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuitCharId);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (BubbleResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BubbleResPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataYunShanEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PreEventIds_ == CommonFields.DefaultInts)
		{
			PreEventIds_ = CommonFields.TempInts;
			PreEventIds_.Add(_1.PreEventIds_);
			if (PreEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreEventIds_.Add(_1.PreEventIds_);
		}
		if (DisapperEventIds_ == CommonFields.DefaultInts)
		{
			DisapperEventIds_ = CommonFields.TempInts;
			DisapperEventIds_.Add(_1.DisapperEventIds_);
			if (DisapperEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisapperEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisapperEventIds_.Add(_1.DisapperEventIds_);
		}
		if (_1.Area != 0)
		{
			Area = _1.Area;
		}
		if (_1.TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			TriggerType = _1.TriggerType;
		}
		if (_1.Param != 0)
		{
			Param = _1.Param;
		}
		if (_1.IsProgress)
		{
			IsProgress = _1.IsProgress;
		}
		if (_1.IsMaster)
		{
			IsMaster = _1.IsMaster;
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.JoinCharId != 0)
		{
			JoinCharId = _1.JoinCharId;
		}
		if (_1.QuitCharId != 0)
		{
			QuitCharId = _1.QuitCharId;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.BubbleResPath.Length != 0)
		{
			BubbleResPath = _1.BubbleResPath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				if (PreEventIds_ == CommonFields.DefaultInts)
				{
					PreEventIds_ = CommonFields.TempInts;
					PreEventIds_.AddEntriesFrom(_1, _repeated_PreEventIds_codec);
					if (PreEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreEventIds_.AddEntriesFrom(_1, _repeated_PreEventIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DisapperEventIds_ == CommonFields.DefaultInts)
				{
					DisapperEventIds_ = CommonFields.TempInts;
					DisapperEventIds_.AddEntriesFrom(_1, _repeated_DisapperEventIds_codec);
					if (DisapperEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisapperEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisapperEventIds_.AddEntriesFrom(_1, _repeated_DisapperEventIds_codec);
				}
				break;
			case 40u:
				Area = _1.ReadInt32();
				break;
			case 48u:
				TriggerType_ = (YunShanEventTriggerType)_1.ReadEnum();
				break;
			case 56u:
				Param = _1.ReadInt32();
				break;
			case 64u:
				IsProgress = _1.ReadBool();
				break;
			case 72u:
				IsMaster = _1.ReadBool();
				break;
			case 80u:
				Exp = _1.ReadInt32();
				break;
			case 88u:
				Reward = _1.ReadInt32();
				break;
			case 96u:
				JoinCharId = _1.ReadInt32();
				break;
			case 104u:
				QuitCharId = _1.ReadInt32();
				break;
			case 112u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 120u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 130u:
				BubbleResPath = string.Intern(_1.ReadString());
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
