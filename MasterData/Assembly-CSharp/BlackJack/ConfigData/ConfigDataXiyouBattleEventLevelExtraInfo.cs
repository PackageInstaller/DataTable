using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouBattleEventLevelExtraInfo : IMessage<ConfigDataXiyouBattleEventLevelExtraInfo>, IMessage, IEquatable<ConfigDataXiyouBattleEventLevelExtraInfo>, IDeepCloneable<ConfigDataXiyouBattleEventLevelExtraInfo>
{
	private static readonly MessageParser<ConfigDataXiyouBattleEventLevelExtraInfo> _parser = new MessageParser<ConfigDataXiyouBattleEventLevelExtraInfo>(() => new ConfigDataXiyouBattleEventLevelExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackBattleAssistIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AttackBattleAssistIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AttackBattleAssistIdList_ = CommonFields.DefaultInts;

	public const int DefendBattleAssistIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DefendBattleAssistIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DefendBattleAssistIdList_ = CommonFields.DefaultInts;

	public const int EventTriggerIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EventTriggerIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EventTriggerIdList_ = CommonFields.DefaultInts;

	public const int BattleSceneIdFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BattleSceneId_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> BattleSceneId_ = CommonFields.DefaultInts;

	public const int XiyouWayPointLevelFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_XiyouWayPointLevel_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> XiyouWayPointLevel_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouBattleEventLevelExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouBattleEventLevelExtraInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AttackBattleAssistIdList => AttackBattleAssistIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendBattleAssistIdList => DefendBattleAssistIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EventTriggerIdList => EventTriggerIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleSceneId => BattleSceneId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> XiyouWayPointLevel => XiyouWayPointLevel_;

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
	public ConfigDataXiyouBattleEventLevelExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouBattleEventLevelExtraInfo(ConfigDataXiyouBattleEventLevelExtraInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AttackBattleAssistIdList_ = p1.AttackBattleAssistIdList_.Clone();
		DefendBattleAssistIdList_ = p1.DefendBattleAssistIdList_.Clone();
		EventTriggerIdList_ = p1.EventTriggerIdList_.Clone();
		BattleSceneId_ = p1.BattleSceneId_.Clone();
		XiyouWayPointLevel_ = p1.XiyouWayPointLevel_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouBattleEventLevelExtraInfo Clone()
	{
		return new ConfigDataXiyouBattleEventLevelExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouBattleEventLevelExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouBattleEventLevelExtraInfo p1)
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
		if (!AttackBattleAssistIdList_.Equals(p1.AttackBattleAssistIdList_))
		{
			return false;
		}
		if (!DefendBattleAssistIdList_.Equals(p1.DefendBattleAssistIdList_))
		{
			return false;
		}
		if (!EventTriggerIdList_.Equals(p1.EventTriggerIdList_))
		{
			return false;
		}
		if (!BattleSceneId_.Equals(p1.BattleSceneId_))
		{
			return false;
		}
		if (!XiyouWayPointLevel_.Equals(p1.XiyouWayPointLevel_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= AttackBattleAssistIdList_.GetHashCode();
		num ^= DefendBattleAssistIdList_.GetHashCode();
		num ^= EventTriggerIdList_.GetHashCode();
		num ^= BattleSceneId_.GetHashCode();
		num ^= XiyouWayPointLevel_.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		AttackBattleAssistIdList_.WriteTo(p1, _repeated_AttackBattleAssistIdList_codec);
		DefendBattleAssistIdList_.WriteTo(p1, _repeated_DefendBattleAssistIdList_codec);
		EventTriggerIdList_.WriteTo(p1, _repeated_EventTriggerIdList_codec);
		BattleSceneId_.WriteTo(p1, _repeated_BattleSceneId_codec);
		XiyouWayPointLevel_.WriteTo(p1, _repeated_XiyouWayPointLevel_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescStrKey);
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
		num += AttackBattleAssistIdList_.CalculateSize(_repeated_AttackBattleAssistIdList_codec);
		num += DefendBattleAssistIdList_.CalculateSize(_repeated_DefendBattleAssistIdList_codec);
		num += EventTriggerIdList_.CalculateSize(_repeated_EventTriggerIdList_codec);
		num += BattleSceneId_.CalculateSize(_repeated_BattleSceneId_codec);
		num += XiyouWayPointLevel_.CalculateSize(_repeated_XiyouWayPointLevel_codec);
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
	public void MergeFrom(ConfigDataXiyouBattleEventLevelExtraInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AttackBattleAssistIdList_ == CommonFields.DefaultInts)
		{
			AttackBattleAssistIdList_ = CommonFields.TempInts;
			AttackBattleAssistIdList_.Add(p1.AttackBattleAssistIdList_);
			if (AttackBattleAssistIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackBattleAssistIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackBattleAssistIdList_.Add(p1.AttackBattleAssistIdList_);
		}
		if (DefendBattleAssistIdList_ == CommonFields.DefaultInts)
		{
			DefendBattleAssistIdList_ = CommonFields.TempInts;
			DefendBattleAssistIdList_.Add(p1.DefendBattleAssistIdList_);
			if (DefendBattleAssistIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendBattleAssistIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendBattleAssistIdList_.Add(p1.DefendBattleAssistIdList_);
		}
		if (EventTriggerIdList_ == CommonFields.DefaultInts)
		{
			EventTriggerIdList_ = CommonFields.TempInts;
			EventTriggerIdList_.Add(p1.EventTriggerIdList_);
			if (EventTriggerIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventTriggerIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventTriggerIdList_.Add(p1.EventTriggerIdList_);
		}
		if (BattleSceneId_ == CommonFields.DefaultInts)
		{
			BattleSceneId_ = CommonFields.TempInts;
			BattleSceneId_.Add(p1.BattleSceneId_);
			if (BattleSceneId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleSceneId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleSceneId_.Add(p1.BattleSceneId_);
		}
		if (XiyouWayPointLevel_ == CommonFields.DefaultInts)
		{
			XiyouWayPointLevel_ = CommonFields.TempInts;
			XiyouWayPointLevel_.Add(p1.XiyouWayPointLevel_);
			if (XiyouWayPointLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				XiyouWayPointLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			XiyouWayPointLevel_.Add(p1.XiyouWayPointLevel_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				if (AttackBattleAssistIdList_ == CommonFields.DefaultInts)
				{
					AttackBattleAssistIdList_ = CommonFields.TempInts;
					AttackBattleAssistIdList_.AddEntriesFrom(p1, _repeated_AttackBattleAssistIdList_codec);
					if (AttackBattleAssistIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackBattleAssistIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackBattleAssistIdList_.AddEntriesFrom(p1, _repeated_AttackBattleAssistIdList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DefendBattleAssistIdList_ == CommonFields.DefaultInts)
				{
					DefendBattleAssistIdList_ = CommonFields.TempInts;
					DefendBattleAssistIdList_.AddEntriesFrom(p1, _repeated_DefendBattleAssistIdList_codec);
					if (DefendBattleAssistIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendBattleAssistIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendBattleAssistIdList_.AddEntriesFrom(p1, _repeated_DefendBattleAssistIdList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (EventTriggerIdList_ == CommonFields.DefaultInts)
				{
					EventTriggerIdList_ = CommonFields.TempInts;
					EventTriggerIdList_.AddEntriesFrom(p1, _repeated_EventTriggerIdList_codec);
					if (EventTriggerIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventTriggerIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventTriggerIdList_.AddEntriesFrom(p1, _repeated_EventTriggerIdList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (BattleSceneId_ == CommonFields.DefaultInts)
				{
					BattleSceneId_ = CommonFields.TempInts;
					BattleSceneId_.AddEntriesFrom(p1, _repeated_BattleSceneId_codec);
					if (BattleSceneId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleSceneId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleSceneId_.AddEntriesFrom(p1, _repeated_BattleSceneId_codec);
				}
				break;
			case 56u:
			case 58u:
				if (XiyouWayPointLevel_ == CommonFields.DefaultInts)
				{
					XiyouWayPointLevel_ = CommonFields.TempInts;
					XiyouWayPointLevel_.AddEntriesFrom(p1, _repeated_XiyouWayPointLevel_codec);
					if (XiyouWayPointLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						XiyouWayPointLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					XiyouWayPointLevel_.AddEntriesFrom(p1, _repeated_XiyouWayPointLevel_codec);
				}
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
