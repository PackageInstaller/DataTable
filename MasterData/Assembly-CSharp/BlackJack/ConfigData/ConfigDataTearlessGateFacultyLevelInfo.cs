using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateFacultyLevelInfo : IMessage<ConfigDataTearlessGateFacultyLevelInfo>, IMessage, IEquatable<ConfigDataTearlessGateFacultyLevelInfo>, IDeepCloneable<ConfigDataTearlessGateFacultyLevelInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateFacultyLevelInfo> _parser = new MessageParser<ConfigDataTearlessGateFacultyLevelInfo>(() => new ConfigDataTearlessGateFacultyLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FacultyIdFieldNumber = 3;

	private int FacultyId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int UnlockFacultyLevelFieldNumber = 5;

	private int UnlockFacultyLevel_;

	public const int UnlockCondsFieldNumber = 6;

	private static readonly FieldCodec<KeyValueInfo> _repeated_UnlockConds_codec = FieldCodec.ForMessage(50u, KeyValueInfo.Parser);

	private RepeatedField<KeyValueInfo> UnlockConds_ = CommonFields.DefaultKeyValueInfos;

	public const int NeedItemsFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int EffectIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int ItemStateNameFieldNumber = 9;

	private string ItemStateName_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateFacultyLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateFacultyLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FacultyId
	{
		get
		{
			return FacultyId_;
		}
		set
		{
			FacultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockFacultyLevel
	{
		get
		{
			return UnlockFacultyLevel_;
		}
		set
		{
			UnlockFacultyLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<KeyValueInfo> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectIds => EffectIds_;

	[DebuggerNonUserCode]
	public string ItemStateName
	{
		get
		{
			return ItemStateName_;
		}
		set
		{
			ItemStateName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFacultyLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFacultyLevelInfo(ConfigDataTearlessGateFacultyLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FacultyId_ = _1.FacultyId_;
		Level_ = _1.Level_;
		UnlockFacultyLevel_ = _1.UnlockFacultyLevel_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		NeedItems_ = _1.NeedItems_.Clone();
		EffectIds_ = _1.EffectIds_.Clone();
		ItemStateName_ = _1.ItemStateName_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFacultyLevelInfo Clone()
	{
		return new ConfigDataTearlessGateFacultyLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateFacultyLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateFacultyLevelInfo _1)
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
		if (FacultyId != _1.FacultyId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (UnlockFacultyLevel != _1.UnlockFacultyLevel)
		{
			return false;
		}
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (!EffectIds_.Equals(_1.EffectIds_))
		{
			return false;
		}
		if (ItemStateName != _1.ItemStateName)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (FacultyId != 0)
		{
			num ^= FacultyId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (UnlockFacultyLevel != 0)
		{
			num ^= UnlockFacultyLevel.GetHashCode();
		}
		num ^= UnlockConds_.GetHashCode();
		num ^= NeedItems_.GetHashCode();
		num ^= EffectIds_.GetHashCode();
		if (ItemStateName.Length != 0)
		{
			num ^= ItemStateName.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (FacultyId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FacultyId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (UnlockFacultyLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockFacultyLevel);
		}
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		EffectIds_.WriteTo(_1, _repeated_EffectIds_codec);
		if (ItemStateName.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(ItemStateName);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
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
		if (FacultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FacultyId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (UnlockFacultyLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockFacultyLevel);
		}
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
		if (ItemStateName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemStateName);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FacultyId != 0)
		{
			FacultyId = _1.FacultyId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.UnlockFacultyLevel != 0)
		{
			UnlockFacultyLevel = _1.UnlockFacultyLevel;
		}
		if (UnlockConds_ == CommonFields.DefaultKeyValueInfos)
		{
			UnlockConds_ = CommonFields.TempKeyValueInfos;
			UnlockConds_.Add(_1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempKeyValueInfos = new RepeatedField<KeyValueInfo>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultKeyValueInfos;
			}
		}
		else
		{
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(_1.NeedItems_);
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(_1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(_1.EffectIds_);
		}
		if (_1.ItemStateName.Length != 0)
		{
			ItemStateName = _1.ItemStateName;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				FacultyId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				UnlockFacultyLevel = _1.ReadInt32();
				break;
			case 50u:
				if (UnlockConds_ == CommonFields.DefaultKeyValueInfos)
				{
					UnlockConds_ = CommonFields.TempKeyValueInfos;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempKeyValueInfos = new RepeatedField<KeyValueInfo>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultKeyValueInfos;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 58u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 64u:
			case 66u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(_1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(_1, _repeated_EffectIds_codec);
				}
				break;
			case 74u:
				ItemStateName = string.Intern(_1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
