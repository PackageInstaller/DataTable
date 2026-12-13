using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeSceneCustsomizePosInfo : IMessage<ConfigDataHomeSceneCustsomizePosInfo>, IMessage, IEquatable<ConfigDataHomeSceneCustsomizePosInfo>, IDeepCloneable<ConfigDataHomeSceneCustsomizePosInfo>
{
	private static readonly MessageParser<ConfigDataHomeSceneCustsomizePosInfo> _parser = new MessageParser<ConfigDataHomeSceneCustsomizePosInfo>(() => new ConfigDataHomeSceneCustsomizePosInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ObjectTypeFieldNumber = 3;

	private HomeSceneCustsomizeObjectType ObjectType_;

	public const int ObjectShowIndexFieldNumber = 4;

	private int ObjectShowIndex_;

	public const int EffectIdFieldNumber = 5;

	private int EffectId_;

	public const int ActionListFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_ActionList_codec = FieldCodec.ForString(50u);

	private RepeatedField<string> ActionList_ = CommonFields.DefaultStrings;

	public const int InteractActionListFieldNumber = 7;

	private static readonly FieldCodec<string> _repeated_InteractActionList_codec = FieldCodec.ForString(58u);

	private RepeatedField<string> InteractActionList_ = CommonFields.DefaultStrings;

	public const int GiftRefreshTypeFieldNumber = 8;

	private HomeSceneGiftRefreshType GiftRefreshType_;

	public const int GiftRewardFieldNumber = 9;

	private int GiftReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeSceneCustsomizePosInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeSceneCustsomizePosInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HomeSceneCustsomizeObjectType ObjectType
	{
		get
		{
			return ObjectType_;
		}
		set
		{
			ObjectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ObjectShowIndex
	{
		get
		{
			return ObjectShowIndex_;
		}
		set
		{
			ObjectShowIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectId
	{
		get
		{
			return EffectId_;
		}
		set
		{
			EffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> ActionList => ActionList_;

	[DebuggerNonUserCode]
	public RepeatedField<string> InteractActionList => InteractActionList_;

	[DebuggerNonUserCode]
	public HomeSceneGiftRefreshType GiftRefreshType
	{
		get
		{
			return GiftRefreshType_;
		}
		set
		{
			GiftRefreshType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftReward
	{
		get
		{
			return GiftReward_;
		}
		set
		{
			GiftReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizePosInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizePosInfo(ConfigDataHomeSceneCustsomizePosInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ObjectType_ = _1.ObjectType_;
		ObjectShowIndex_ = _1.ObjectShowIndex_;
		EffectId_ = _1.EffectId_;
		ActionList_ = _1.ActionList_.Clone();
		InteractActionList_ = _1.InteractActionList_.Clone();
		GiftRefreshType_ = _1.GiftRefreshType_;
		GiftReward_ = _1.GiftReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizePosInfo Clone()
	{
		return new ConfigDataHomeSceneCustsomizePosInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeSceneCustsomizePosInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSceneCustsomizePosInfo _1)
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
		if (ObjectType != _1.ObjectType)
		{
			return false;
		}
		if (ObjectShowIndex != _1.ObjectShowIndex)
		{
			return false;
		}
		if (EffectId != _1.EffectId)
		{
			return false;
		}
		if (!ActionList_.Equals(_1.ActionList_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(_1.InteractActionList_))
		{
			return false;
		}
		if (GiftRefreshType != _1.GiftRefreshType)
		{
			return false;
		}
		if (GiftReward != _1.GiftReward)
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
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			num ^= ObjectType.GetHashCode();
		}
		if (ObjectShowIndex != 0)
		{
			num ^= ObjectShowIndex.GetHashCode();
		}
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		num ^= ActionList_.GetHashCode();
		num ^= InteractActionList_.GetHashCode();
		if (GiftRefreshType != HomeSceneGiftRefreshType.HomeSceneGiftRefreshType_NoGift)
		{
			num ^= GiftRefreshType.GetHashCode();
		}
		if (GiftReward != 0)
		{
			num ^= GiftReward.GetHashCode();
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
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ObjectType);
		}
		if (ObjectShowIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ObjectShowIndex);
		}
		if (EffectId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EffectId);
		}
		ActionList_.WriteTo(_1, _repeated_ActionList_codec);
		InteractActionList_.WriteTo(_1, _repeated_InteractActionList_codec);
		if (GiftRefreshType != HomeSceneGiftRefreshType.HomeSceneGiftRefreshType_NoGift)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)GiftRefreshType);
		}
		if (GiftReward != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(GiftReward);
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
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ObjectType);
		}
		if (ObjectShowIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ObjectShowIndex);
		}
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		num += ActionList_.CalculateSize(_repeated_ActionList_codec);
		num += InteractActionList_.CalculateSize(_repeated_InteractActionList_codec);
		if (GiftRefreshType != HomeSceneGiftRefreshType.HomeSceneGiftRefreshType_NoGift)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiftRefreshType);
		}
		if (GiftReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeSceneCustsomizePosInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			ObjectType = _1.ObjectType;
		}
		if (_1.ObjectShowIndex != 0)
		{
			ObjectShowIndex = _1.ObjectShowIndex;
		}
		if (_1.EffectId != 0)
		{
			EffectId = _1.EffectId;
		}
		if (ActionList_ == CommonFields.DefaultStrings)
		{
			ActionList_ = CommonFields.TempStrings;
			ActionList_.Add(_1.ActionList_);
			if (ActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				ActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			ActionList_.Add(_1.ActionList_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(_1.InteractActionList_);
			if (InteractActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				InteractActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			InteractActionList_.Add(_1.InteractActionList_);
		}
		if (_1.GiftRefreshType != HomeSceneGiftRefreshType.HomeSceneGiftRefreshType_NoGift)
		{
			GiftRefreshType = _1.GiftRefreshType;
		}
		if (_1.GiftReward != 0)
		{
			GiftReward = _1.GiftReward;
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
				ObjectType_ = (HomeSceneCustsomizeObjectType)_1.ReadEnum();
				break;
			case 32u:
				ObjectShowIndex = _1.ReadInt32();
				break;
			case 40u:
				EffectId = _1.ReadInt32();
				break;
			case 50u:
				if (ActionList_ == CommonFields.DefaultStrings)
				{
					ActionList_ = CommonFields.TempStrings;
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
					if (ActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						ActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
				}
				break;
			case 58u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
					if (InteractActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						InteractActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
				}
				break;
			case 64u:
				GiftRefreshType_ = (HomeSceneGiftRefreshType)_1.ReadEnum();
				break;
			case 72u:
				GiftReward = _1.ReadInt32();
				break;
			}
		}
	}
}
