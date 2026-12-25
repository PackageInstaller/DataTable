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
	public ConfigDataHomeSceneCustsomizePosInfo(ConfigDataHomeSceneCustsomizePosInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ObjectType_ = p1.ObjectType_;
		ObjectShowIndex_ = p1.ObjectShowIndex_;
		EffectId_ = p1.EffectId_;
		ActionList_ = p1.ActionList_.Clone();
		InteractActionList_ = p1.InteractActionList_.Clone();
		GiftRefreshType_ = p1.GiftRefreshType_;
		GiftReward_ = p1.GiftReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizePosInfo Clone()
	{
		return new ConfigDataHomeSceneCustsomizePosInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeSceneCustsomizePosInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSceneCustsomizePosInfo p1)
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
		if (ObjectType != p1.ObjectType)
		{
			return false;
		}
		if (ObjectShowIndex != p1.ObjectShowIndex)
		{
			return false;
		}
		if (EffectId != p1.EffectId)
		{
			return false;
		}
		if (!ActionList_.Equals(p1.ActionList_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(p1.InteractActionList_))
		{
			return false;
		}
		if (GiftRefreshType != p1.GiftRefreshType)
		{
			return false;
		}
		if (GiftReward != p1.GiftReward)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ObjectType);
		}
		if (ObjectShowIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ObjectShowIndex);
		}
		if (EffectId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EffectId);
		}
		ActionList_.WriteTo(p1, _repeated_ActionList_codec);
		InteractActionList_.WriteTo(p1, _repeated_InteractActionList_codec);
		if (GiftRefreshType != HomeSceneGiftRefreshType.HomeSceneGiftRefreshType_NoGift)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)GiftRefreshType);
		}
		if (GiftReward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(GiftReward);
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
	public void MergeFrom(ConfigDataHomeSceneCustsomizePosInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			ObjectType = p1.ObjectType;
		}
		if (p1.ObjectShowIndex != 0)
		{
			ObjectShowIndex = p1.ObjectShowIndex;
		}
		if (p1.EffectId != 0)
		{
			EffectId = p1.EffectId;
		}
		if (ActionList_ == CommonFields.DefaultStrings)
		{
			ActionList_ = CommonFields.TempStrings;
			ActionList_.Add(p1.ActionList_);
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
			ActionList_.Add(p1.ActionList_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(p1.InteractActionList_);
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
			InteractActionList_.Add(p1.InteractActionList_);
		}
		if (p1.GiftRefreshType != HomeSceneGiftRefreshType.HomeSceneGiftRefreshType_NoGift)
		{
			GiftRefreshType = p1.GiftRefreshType;
		}
		if (p1.GiftReward != 0)
		{
			GiftReward = p1.GiftReward;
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
				ObjectType_ = (HomeSceneCustsomizeObjectType)p1.ReadEnum();
				break;
			case 32u:
				ObjectShowIndex = p1.ReadInt32();
				break;
			case 40u:
				EffectId = p1.ReadInt32();
				break;
			case 50u:
				if (ActionList_ == CommonFields.DefaultStrings)
				{
					ActionList_ = CommonFields.TempStrings;
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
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
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
				}
				break;
			case 58u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(p1, _repeated_InteractActionList_codec);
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
					InteractActionList_.AddEntriesFrom(p1, _repeated_InteractActionList_codec);
				}
				break;
			case 64u:
				GiftRefreshType_ = (HomeSceneGiftRefreshType)p1.ReadEnum();
				break;
			case 72u:
				GiftReward = p1.ReadInt32();
				break;
			}
		}
	}
}
