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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public void SetAreaInfo(ConfigDataYunShanAreaInfo p1)
	{
		m_areaInfo = p1;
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
	public ConfigDataYunShanEventInfo(ConfigDataYunShanEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreEventIds_ = p1.PreEventIds_.Clone();
		DisapperEventIds_ = p1.DisapperEventIds_.Clone();
		Area_ = p1.Area_;
		TriggerType_ = p1.TriggerType_;
		Param_ = p1.Param_;
		IsProgress_ = p1.IsProgress_;
		IsMaster_ = p1.IsMaster_;
		Exp_ = p1.Exp_;
		Reward_ = p1.Reward_;
		JoinCharId_ = p1.JoinCharId_;
		QuitCharId_ = p1.QuitCharId_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		BubbleResPath_ = p1.BubbleResPath_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanEventInfo Clone()
	{
		return new ConfigDataYunShanEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanEventInfo p1)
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
		if (!PreEventIds_.Equals(p1.PreEventIds_))
		{
			return false;
		}
		if (!DisapperEventIds_.Equals(p1.DisapperEventIds_))
		{
			return false;
		}
		if (Area != p1.Area)
		{
			return false;
		}
		if (TriggerType != p1.TriggerType)
		{
			return false;
		}
		if (Param != p1.Param)
		{
			return false;
		}
		if (IsProgress != p1.IsProgress)
		{
			return false;
		}
		if (IsMaster != p1.IsMaster)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (JoinCharId != p1.JoinCharId)
		{
			return false;
		}
		if (QuitCharId != p1.QuitCharId)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (BubbleResPath != p1.BubbleResPath)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		PreEventIds_.WriteTo(p1, _repeated_PreEventIds_codec);
		DisapperEventIds_.WriteTo(p1, _repeated_DisapperEventIds_codec);
		if (Area != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Area);
		}
		if (TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)TriggerType);
		}
		if (Param != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Param);
		}
		if (IsProgress)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsProgress);
		}
		if (IsMaster)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsMaster);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Exp);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Reward);
		}
		if (JoinCharId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(JoinCharId);
		}
		if (QuitCharId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(QuitCharId);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(DialogAfterId);
		}
		if (BubbleResPath.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(BubbleResPath);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataYunShanEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (PreEventIds_ == CommonFields.DefaultInts)
		{
			PreEventIds_ = CommonFields.TempInts;
			PreEventIds_.Add(p1.PreEventIds_);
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
			PreEventIds_.Add(p1.PreEventIds_);
		}
		if (DisapperEventIds_ == CommonFields.DefaultInts)
		{
			DisapperEventIds_ = CommonFields.TempInts;
			DisapperEventIds_.Add(p1.DisapperEventIds_);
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
			DisapperEventIds_.Add(p1.DisapperEventIds_);
		}
		if (p1.Area != 0)
		{
			Area = p1.Area;
		}
		if (p1.TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
		{
			TriggerType = p1.TriggerType;
		}
		if (p1.Param != 0)
		{
			Param = p1.Param;
		}
		if (p1.IsProgress)
		{
			IsProgress = p1.IsProgress;
		}
		if (p1.IsMaster)
		{
			IsMaster = p1.IsMaster;
		}
		if (p1.Exp != 0)
		{
			Exp = p1.Exp;
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.JoinCharId != 0)
		{
			JoinCharId = p1.JoinCharId;
		}
		if (p1.QuitCharId != 0)
		{
			QuitCharId = p1.QuitCharId;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.BubbleResPath.Length != 0)
		{
			BubbleResPath = p1.BubbleResPath;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				if (PreEventIds_ == CommonFields.DefaultInts)
				{
					PreEventIds_ = CommonFields.TempInts;
					PreEventIds_.AddEntriesFrom(p1, _repeated_PreEventIds_codec);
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
					PreEventIds_.AddEntriesFrom(p1, _repeated_PreEventIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DisapperEventIds_ == CommonFields.DefaultInts)
				{
					DisapperEventIds_ = CommonFields.TempInts;
					DisapperEventIds_.AddEntriesFrom(p1, _repeated_DisapperEventIds_codec);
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
					DisapperEventIds_.AddEntriesFrom(p1, _repeated_DisapperEventIds_codec);
				}
				break;
			case 40u:
				Area = p1.ReadInt32();
				break;
			case 48u:
				TriggerType_ = (YunShanEventTriggerType)p1.ReadEnum();
				break;
			case 56u:
				Param = p1.ReadInt32();
				break;
			case 64u:
				IsProgress = p1.ReadBool();
				break;
			case 72u:
				IsMaster = p1.ReadBool();
				break;
			case 80u:
				Exp = p1.ReadInt32();
				break;
			case 88u:
				Reward = p1.ReadInt32();
				break;
			case 96u:
				JoinCharId = p1.ReadInt32();
				break;
			case 104u:
				QuitCharId = p1.ReadInt32();
				break;
			case 112u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 120u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 130u:
				BubbleResPath = string.Intern(p1.ReadString());
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
