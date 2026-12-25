using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuTalismanInfo : IMessage<ConfigDataSixXuanXuTalismanInfo>, IMessage, IEquatable<ConfigDataSixXuanXuTalismanInfo>, IDeepCloneable<ConfigDataSixXuanXuTalismanInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuTalismanInfo> _parser = new MessageParser<ConfigDataSixXuanXuTalismanInfo>(() => new ConfigDataSixXuanXuTalismanInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<SixXuanXuCondition> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(34u, SixXuanXuCondition.Parser);

	private RepeatedField<SixXuanXuCondition> UnlockConditions_ = CommonFields.DefaultSixXuanXuConditions;

	public const int BattleEffectIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleEffectIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BattleEffectIdList_ = CommonFields.DefaultInts;

	public const int TaskIdFieldNumber = 6;

	private int TaskId_;

	public const int IsDeriveTalismanFieldNumber = 7;

	private bool IsDeriveTalisman_;

	public const int DeriveTalismanFieldNumber = 8;

	private int DeriveTalisman_;

	public const int DisableOthersFieldNumber = 9;

	private bool DisableOthers_;

	public const int WeightFieldNumber = 10;

	private int Weight_;

	public const int RarityFieldNumber = 11;

	private Rarity Rarity_;

	public const int IconFieldNumber = 12;

	private string Icon_ = "";

	public const int ShowCountFieldNumber = 13;

	private bool ShowCount_;

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 15;

	private string DescStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 16;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuTalismanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuTalismanInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SixXuanXuCondition> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleEffectIdList => BattleEffectIdList_;

	[DebuggerNonUserCode]
	public int TaskId
	{
		get
		{
			return TaskId_;
		}
		set
		{
			TaskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDeriveTalisman
	{
		get
		{
			return IsDeriveTalisman_;
		}
		set
		{
			IsDeriveTalisman_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeriveTalisman
	{
		get
		{
			return DeriveTalisman_;
		}
		set
		{
			DeriveTalisman_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DisableOthers
	{
		get
		{
			return DisableOthers_;
		}
		set
		{
			DisableOthers_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool ShowCount
	{
		get
		{
			return ShowCount_;
		}
		set
		{
			ShowCount_ = value;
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

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanInfo(ConfigDataSixXuanXuTalismanInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		BattleEffectIdList_ = p1.BattleEffectIdList_.Clone();
		TaskId_ = p1.TaskId_;
		IsDeriveTalisman_ = p1.IsDeriveTalisman_;
		DeriveTalisman_ = p1.DeriveTalisman_;
		DisableOthers_ = p1.DisableOthers_;
		Weight_ = p1.Weight_;
		Rarity_ = p1.Rarity_;
		Icon_ = p1.Icon_;
		ShowCount_ = p1.ShowCount_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanInfo Clone()
	{
		return new ConfigDataSixXuanXuTalismanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSixXuanXuTalismanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuTalismanInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (!BattleEffectIdList_.Equals(p1.BattleEffectIdList_))
		{
			return false;
		}
		if (TaskId != p1.TaskId)
		{
			return false;
		}
		if (IsDeriveTalisman != p1.IsDeriveTalisman)
		{
			return false;
		}
		if (DeriveTalisman != p1.DeriveTalisman)
		{
			return false;
		}
		if (DisableOthers != p1.DisableOthers)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (ShowCount != p1.ShowCount)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		num ^= BattleEffectIdList_.GetHashCode();
		if (TaskId != 0)
		{
			num ^= TaskId.GetHashCode();
		}
		if (IsDeriveTalisman)
		{
			num ^= IsDeriveTalisman.GetHashCode();
		}
		if (DeriveTalisman != 0)
		{
			num ^= DeriveTalisman.GetHashCode();
		}
		if (DisableOthers)
		{
			num ^= DisableOthers.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (ShowCount)
		{
			num ^= ShowCount.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		BattleEffectIdList_.WriteTo(p1, _repeated_BattleEffectIdList_codec);
		if (TaskId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TaskId);
		}
		if (IsDeriveTalisman)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsDeriveTalisman);
		}
		if (DeriveTalisman != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DeriveTalisman);
		}
		if (DisableOthers)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(DisableOthers);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Weight);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)Rarity);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(Icon);
		}
		if (ShowCount)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(ShowCount);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(UnlockDescStrKey);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += BattleEffectIdList_.CalculateSize(_repeated_BattleEffectIdList_codec);
		if (TaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskId);
		}
		if (IsDeriveTalisman)
		{
			num += 2;
		}
		if (DeriveTalisman != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeriveTalisman);
		}
		if (DisableOthers)
		{
			num += 2;
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (ShowCount)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuTalismanInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (UnlockConditions_ == CommonFields.DefaultSixXuanXuConditions)
		{
			UnlockConditions_ = CommonFields.TempSixXuanXuConditions;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempSixXuanXuConditions = new RepeatedField<SixXuanXuCondition>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultSixXuanXuConditions;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (BattleEffectIdList_ == CommonFields.DefaultInts)
		{
			BattleEffectIdList_ = CommonFields.TempInts;
			BattleEffectIdList_.Add(p1.BattleEffectIdList_);
			if (BattleEffectIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleEffectIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleEffectIdList_.Add(p1.BattleEffectIdList_);
		}
		if (p1.TaskId != 0)
		{
			TaskId = p1.TaskId;
		}
		if (p1.IsDeriveTalisman)
		{
			IsDeriveTalisman = p1.IsDeriveTalisman;
		}
		if (p1.DeriveTalisman != 0)
		{
			DeriveTalisman = p1.DeriveTalisman;
		}
		if (p1.DisableOthers)
		{
			DisableOthers = p1.DisableOthers;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.ShowCount)
		{
			ShowCount = p1.ShowCount;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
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
				GroupId = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultSixXuanXuConditions)
				{
					UnlockConditions_ = CommonFields.TempSixXuanXuConditions;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempSixXuanXuConditions = new RepeatedField<SixXuanXuCondition>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultSixXuanXuConditions;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
			case 42u:
				if (BattleEffectIdList_ == CommonFields.DefaultInts)
				{
					BattleEffectIdList_ = CommonFields.TempInts;
					BattleEffectIdList_.AddEntriesFrom(p1, _repeated_BattleEffectIdList_codec);
					if (BattleEffectIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleEffectIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleEffectIdList_.AddEntriesFrom(p1, _repeated_BattleEffectIdList_codec);
				}
				break;
			case 48u:
				TaskId = p1.ReadInt32();
				break;
			case 56u:
				IsDeriveTalisman = p1.ReadBool();
				break;
			case 64u:
				DeriveTalisman = p1.ReadInt32();
				break;
			case 72u:
				DisableOthers = p1.ReadBool();
				break;
			case 80u:
				Weight = p1.ReadInt32();
				break;
			case 88u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 98u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 104u:
				ShowCount = p1.ReadBool();
				break;
			case 114u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
