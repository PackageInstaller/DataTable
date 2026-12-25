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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionLevelInfo(ConfigDataJiuruCompanionLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EnterType_ = p1.EnterType_;
		DifficultyId_ = p1.DifficultyId_;
		BattleSceneId_ = p1.BattleSceneId_;
		CondBufFilter_ = p1.CondBufFilter_;
		CondBufList_ = p1.CondBufList_.Clone();
		AffixList_ = p1.AffixList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionLevelInfo Clone()
	{
		return new ConfigDataJiuruCompanionLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuruCompanionLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruCompanionLevelInfo p1)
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
		if (EnterType != p1.EnterType)
		{
			return false;
		}
		if (DifficultyId != p1.DifficultyId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (CondBufFilter != p1.CondBufFilter)
		{
			return false;
		}
		if (!CondBufList_.Equals(p1.CondBufList_))
		{
			return false;
		}
		if (!AffixList_.Equals(p1.AffixList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EnterType);
		}
		if (DifficultyId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DifficultyId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleSceneId);
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)CondBufFilter);
		}
		CondBufList_.WriteTo(p1, _repeated_CondBufList_codec);
		AffixList_.WriteTo(p1, _repeated_AffixList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
	public void MergeFrom(ConfigDataJiuruCompanionLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EnterType != JiuruCompanionEnterType.JiuruCompanionEnterType_Unknow)
		{
			EnterType = p1.EnterType;
		}
		if (p1.DifficultyId != 0)
		{
			DifficultyId = p1.DifficultyId;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			CondBufFilter = p1.CondBufFilter;
		}
		if (CondBufList_ == CommonFields.DefaultInts)
		{
			CondBufList_ = CommonFields.TempInts;
			CondBufList_.Add(p1.CondBufList_);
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
			CondBufList_.Add(p1.CondBufList_);
		}
		if (AffixList_ == CommonFields.DefaultInts)
		{
			AffixList_ = CommonFields.TempInts;
			AffixList_.Add(p1.AffixList_);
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
			AffixList_.Add(p1.AffixList_);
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
				EnterType_ = (JiuruCompanionEnterType)p1.ReadEnum();
				break;
			case 32u:
				DifficultyId = p1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 48u:
				CondBufFilter_ = (CondBufFilterType)p1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (CondBufList_ == CommonFields.DefaultInts)
				{
					CondBufList_ = CommonFields.TempInts;
					CondBufList_.AddEntriesFrom(p1, _repeated_CondBufList_codec);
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
					CondBufList_.AddEntriesFrom(p1, _repeated_CondBufList_codec);
				}
				break;
			case 64u:
			case 66u:
				if (AffixList_ == CommonFields.DefaultInts)
				{
					AffixList_ = CommonFields.TempInts;
					AffixList_.AddEntriesFrom(p1, _repeated_AffixList_codec);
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
					AffixList_.AddEntriesFrom(p1, _repeated_AffixList_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
