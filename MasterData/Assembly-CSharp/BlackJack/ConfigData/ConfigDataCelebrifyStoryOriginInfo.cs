using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryOriginInfo : IMessage<ConfigDataCelebrifyStoryOriginInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryOriginInfo>, IDeepCloneable<ConfigDataCelebrifyStoryOriginInfo>
{
	private static Dictionary<int, List<ConfigDataCelebrifyStoryOriginInfo>> s_groupInfos = new Dictionary<int, List<ConfigDataCelebrifyStoryOriginInfo>>();

	private static readonly MessageParser<ConfigDataCelebrifyStoryOriginInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryOriginInfo>(() => new ConfigDataCelebrifyStoryOriginInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIDFieldNumber = 3;

	private int GroupID_;

	public const int UnlockConditionsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UnlockConditions_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> UnlockConditions_ = CommonFields.DefaultInts;

	public const int OriginEffectIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_OriginEffectIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> OriginEffectIds_ = CommonFields.DefaultInts;

	public const int OrginPointsFieldNumber = 6;

	private int OrginPoints_;

	public const int ConflictIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ConflictIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ConflictIds_ = CommonFields.DefaultInts;

	public const int RarityFieldNumber = 8;

	private Rarity Rarity_;

	public const int DiffGroupFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_DiffGroup_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> DiffGroup_ = CommonFields.DefaultInts;

	public const int OriginNameStrKeyFieldNumber = 10;

	private string OriginNameStrKey_ = "";

	public const int OriginDescStrKeyFieldNumber = 11;

	private string OriginDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryOriginInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryOriginInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupID
	{
		get
		{
			return GroupID_;
		}
		set
		{
			GroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OriginEffectIds => OriginEffectIds_;

	[DebuggerNonUserCode]
	public int OrginPoints
	{
		get
		{
			return OrginPoints_;
		}
		set
		{
			OrginPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ConflictIds => ConflictIds_;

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
	public RepeatedField<int> DiffGroup => DiffGroup_;

	[DebuggerNonUserCode]
	public string OriginNameStrKey
	{
		get
		{
			return OriginNameStrKey_;
		}
		set
		{
			OriginNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string OriginName => ConfigDataUtils._0024MGb(OriginNameStrKey);

	[DebuggerNonUserCode]
	public string OriginDescStrKey
	{
		get
		{
			return OriginDescStrKey_;
		}
		set
		{
			OriginDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string OriginDesc => ConfigDataUtils._0024MGb(OriginDescStrKey);

	public static void RegistInfo(ConfigDataCelebrifyStoryOriginInfo _1)
	{
		if (!s_groupInfos.TryGetValue(_1.GroupID, out var value))
		{
			value = new List<ConfigDataCelebrifyStoryOriginInfo>();
			s_groupInfos.set_Item(_1.GroupID, value);
		}
		value.Add(_1);
		value.Sort((ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo, ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2) => configDataCelebrifyStoryOriginInfo.ID - configDataCelebrifyStoryOriginInfo2.ID);
	}

	public static List<ConfigDataCelebrifyStoryOriginInfo> GetAllByGroup(int _1)
	{
		if (!s_groupInfos.TryGetValue(_1, out var value))
		{
			return new List<ConfigDataCelebrifyStoryOriginInfo>();
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryOriginInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryOriginInfo(ConfigDataCelebrifyStoryOriginInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupID_ = _1.GroupID_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		OriginEffectIds_ = _1.OriginEffectIds_.Clone();
		OrginPoints_ = _1.OrginPoints_;
		ConflictIds_ = _1.ConflictIds_.Clone();
		Rarity_ = _1.Rarity_;
		DiffGroup_ = _1.DiffGroup_.Clone();
		OriginNameStrKey_ = _1.OriginNameStrKey_;
		OriginDescStrKey_ = _1.OriginDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryOriginInfo Clone()
	{
		return new ConfigDataCelebrifyStoryOriginInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStoryOriginInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryOriginInfo _1)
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
		if (GroupID != _1.GroupID)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (!OriginEffectIds_.Equals(_1.OriginEffectIds_))
		{
			return false;
		}
		if (OrginPoints != _1.OrginPoints)
		{
			return false;
		}
		if (!ConflictIds_.Equals(_1.ConflictIds_))
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (!DiffGroup_.Equals(_1.DiffGroup_))
		{
			return false;
		}
		if (OriginNameStrKey != _1.OriginNameStrKey)
		{
			return false;
		}
		if (OriginDescStrKey != _1.OriginDescStrKey)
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
		if (GroupID != 0)
		{
			num ^= GroupID.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		num ^= OriginEffectIds_.GetHashCode();
		if (OrginPoints != 0)
		{
			num ^= OrginPoints.GetHashCode();
		}
		num ^= ConflictIds_.GetHashCode();
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		num ^= DiffGroup_.GetHashCode();
		if (OriginNameStrKey.Length != 0)
		{
			num ^= OriginNameStrKey.GetHashCode();
		}
		if (OriginDescStrKey.Length != 0)
		{
			num ^= OriginDescStrKey.GetHashCode();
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
		if (GroupID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupID);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		OriginEffectIds_.WriteTo(_1, _repeated_OriginEffectIds_codec);
		if (OrginPoints != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(OrginPoints);
		}
		ConflictIds_.WriteTo(_1, _repeated_ConflictIds_codec);
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)Rarity);
		}
		DiffGroup_.WriteTo(_1, _repeated_DiffGroup_codec);
		if (OriginNameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(OriginNameStrKey);
		}
		if (OriginDescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(OriginDescStrKey);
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
		if (GroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupID);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += OriginEffectIds_.CalculateSize(_repeated_OriginEffectIds_codec);
		if (OrginPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrginPoints);
		}
		num += ConflictIds_.CalculateSize(_repeated_ConflictIds_codec);
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		num += DiffGroup_.CalculateSize(_repeated_DiffGroup_codec);
		if (OriginNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OriginNameStrKey);
		}
		if (OriginDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OriginDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryOriginInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupID != 0)
		{
			GroupID = _1.GroupID;
		}
		if (UnlockConditions_ == CommonFields.DefaultInts)
		{
			UnlockConditions_ = CommonFields.TempInts;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (OriginEffectIds_ == CommonFields.DefaultInts)
		{
			OriginEffectIds_ = CommonFields.TempInts;
			OriginEffectIds_.Add(_1.OriginEffectIds_);
			if (OriginEffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OriginEffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OriginEffectIds_.Add(_1.OriginEffectIds_);
		}
		if (_1.OrginPoints != 0)
		{
			OrginPoints = _1.OrginPoints;
		}
		if (ConflictIds_ == CommonFields.DefaultInts)
		{
			ConflictIds_ = CommonFields.TempInts;
			ConflictIds_.Add(_1.ConflictIds_);
			if (ConflictIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ConflictIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ConflictIds_.Add(_1.ConflictIds_);
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (DiffGroup_ == CommonFields.DefaultInts)
		{
			DiffGroup_ = CommonFields.TempInts;
			DiffGroup_.Add(_1.DiffGroup_);
			if (DiffGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DiffGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DiffGroup_.Add(_1.DiffGroup_);
		}
		if (_1.OriginNameStrKey.Length != 0)
		{
			OriginNameStrKey = _1.OriginNameStrKey;
		}
		if (_1.OriginDescStrKey.Length != 0)
		{
			OriginDescStrKey = _1.OriginDescStrKey;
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
				GroupID = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (UnlockConditions_ == CommonFields.DefaultInts)
				{
					UnlockConditions_ = CommonFields.TempInts;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 40u:
			case 42u:
				if (OriginEffectIds_ == CommonFields.DefaultInts)
				{
					OriginEffectIds_ = CommonFields.TempInts;
					OriginEffectIds_.AddEntriesFrom(_1, _repeated_OriginEffectIds_codec);
					if (OriginEffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OriginEffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OriginEffectIds_.AddEntriesFrom(_1, _repeated_OriginEffectIds_codec);
				}
				break;
			case 48u:
				OrginPoints = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ConflictIds_ == CommonFields.DefaultInts)
				{
					ConflictIds_ = CommonFields.TempInts;
					ConflictIds_.AddEntriesFrom(_1, _repeated_ConflictIds_codec);
					if (ConflictIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ConflictIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ConflictIds_.AddEntriesFrom(_1, _repeated_ConflictIds_codec);
				}
				break;
			case 64u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 72u:
			case 74u:
				if (DiffGroup_ == CommonFields.DefaultInts)
				{
					DiffGroup_ = CommonFields.TempInts;
					DiffGroup_.AddEntriesFrom(_1, _repeated_DiffGroup_codec);
					if (DiffGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DiffGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DiffGroup_.AddEntriesFrom(_1, _repeated_DiffGroup_codec);
				}
				break;
			case 82u:
				OriginNameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				OriginDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
