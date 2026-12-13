using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruCompanionLevelInfo : IMessage<ConfigDataJiuruCompanionLevelInfo>, IMessage, IEquatable<ConfigDataJiuruCompanionLevelInfo>, IDeepCloneable<ConfigDataJiuruCompanionLevelInfo>
{
	private static readonly MessageParser<ConfigDataJiuruCompanionLevelInfo> _parser = new MessageParser<ConfigDataJiuruCompanionLevelInfo>(() => new ConfigDataJiuruCompanionLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EnterTypeFieldNumber = 3;

	private JiuruCompanionEnterType EnterType_;

	public const int DifficultyIdFieldNumber = 4;

	private int DifficultyId_;

	public const int BattleSceneIdFieldNumber = 5;

	private int BattleSceneId_;

	public const int CondBufFilterFieldNumber = 6;

	private CondBufFilterType CondBufFilter_;

	public const int CondBufListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CondBufList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> CondBufList_ = CommonFields.DefaultInts;

	public const int AffixListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_AffixList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> AffixList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruCompanionLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruCompanionLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JiuruCompanionEnterType EnterType
	{
		get
		{
			return EnterType_;
		}
		set
		{
			EnterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DifficultyId
	{
		get
		{
			return DifficultyId_;
		}
		set
		{
			DifficultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CondBufFilterType CondBufFilter
	{
		get
		{
			return CondBufFilter_;
		}
		set
		{
			CondBufFilter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CondBufList => CondBufList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixList => AffixList_;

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionLevelInfo(ConfigDataJiuruCompanionLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EnterType_ = _1.EnterType_;
		DifficultyId_ = _1.DifficultyId_;
		BattleSceneId_ = _1.BattleSceneId_;
		CondBufFilter_ = _1.CondBufFilter_;
		CondBufList_ = _1.CondBufList_.Clone();
		AffixList_ = _1.AffixList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionLevelInfo Clone()
	{
		return new ConfigDataJiuruCompanionLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuruCompanionLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruCompanionLevelInfo _1)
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
		if (EnterType != _1.EnterType)
		{
			return false;
		}
		if (DifficultyId != _1.DifficultyId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (CondBufFilter != _1.CondBufFilter)
		{
			return false;
		}
		if (!CondBufList_.Equals(_1.CondBufList_))
		{
			return false;
		}
		if (!AffixList_.Equals(_1.AffixList_))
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
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			num ^= EnterType.GetHashCode();
		}
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			num ^= CondBufFilter.GetHashCode();
		}
		num ^= CondBufList_.GetHashCode();
		num ^= AffixList_.GetHashCode();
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
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EnterType);
		}
		if (DifficultyId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DifficultyId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleSceneId);
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)CondBufFilter);
		}
		CondBufList_.WriteTo(_1, _repeated_CondBufList_codec);
		AffixList_.WriteTo(_1, _repeated_AffixList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EnterType);
		}
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CondBufFilter);
		}
		num += CondBufList_.CalculateSize(_repeated_CondBufList_codec);
		num += AffixList_.CalculateSize(_repeated_AffixList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuruCompanionLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			EnterType = _1.EnterType;
		}
		if (_1.DifficultyId != 0)
		{
			DifficultyId = _1.DifficultyId;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			CondBufFilter = _1.CondBufFilter;
		}
		if (CondBufList_ == CommonFields.DefaultInts)
		{
			CondBufList_ = CommonFields.TempInts;
			CondBufList_.Add(_1.CondBufList_);
			if (CondBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CondBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CondBufList_.Add(_1.CondBufList_);
		}
		if (AffixList_ == CommonFields.DefaultInts)
		{
			AffixList_ = CommonFields.TempInts;
			AffixList_.Add(_1.AffixList_);
			if (AffixList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixList_.Add(_1.AffixList_);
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
				EnterType_ = (JiuruCompanionEnterType)_1.ReadEnum();
				break;
			case 32u:
				DifficultyId = _1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 48u:
				CondBufFilter_ = (CondBufFilterType)_1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (CondBufList_ == CommonFields.DefaultInts)
				{
					CondBufList_ = CommonFields.TempInts;
					CondBufList_.AddEntriesFrom(_1, _repeated_CondBufList_codec);
					if (CondBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CondBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CondBufList_.AddEntriesFrom(_1, _repeated_CondBufList_codec);
				}
				break;
			case 64u:
			case 66u:
				if (AffixList_ == CommonFields.DefaultInts)
				{
					AffixList_ = CommonFields.TempInts;
					AffixList_.AddEntriesFrom(_1, _repeated_AffixList_codec);
					if (AffixList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixList_.AddEntriesFrom(_1, _repeated_AffixList_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
