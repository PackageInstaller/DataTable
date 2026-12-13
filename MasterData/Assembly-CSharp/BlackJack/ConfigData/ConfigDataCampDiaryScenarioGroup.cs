using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampDiaryScenarioGroup : IMessage<ConfigDataCampDiaryScenarioGroup>, IMessage, IEquatable<ConfigDataCampDiaryScenarioGroup>, IDeepCloneable<ConfigDataCampDiaryScenarioGroup>
{
	private static readonly MessageParser<ConfigDataCampDiaryScenarioGroup> _parser = new MessageParser<ConfigDataCampDiaryScenarioGroup>(() => new ConfigDataCampDiaryScenarioGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private static readonly FieldCodec<GroupInfo> _repeated_Group_codec = FieldCodec.ForMessage(26u, GroupInfo.Parser);

	private RepeatedField<GroupInfo> Group_ = CommonFields.DefaultGroupInfos;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int CompleteEventGroupFieldNumber = 5;

	private bool CompleteEventGroup_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampDiaryScenarioGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampDiaryScenarioGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<GroupInfo> Group => Group_;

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
	public bool CompleteEventGroup
	{
		get
		{
			return CompleteEventGroup_;
		}
		set
		{
			CompleteEventGroup_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCampDiaryScenarioGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampDiaryScenarioGroup(ConfigDataCampDiaryScenarioGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		Group_ = _1.Group_.Clone();
		Reward_ = _1.Reward_;
		CompleteEventGroup_ = _1.CompleteEventGroup_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampDiaryScenarioGroup Clone()
	{
		return new ConfigDataCampDiaryScenarioGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCampDiaryScenarioGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampDiaryScenarioGroup _1)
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
		if (!Group_.Equals(_1.Group_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (CompleteEventGroup != _1.CompleteEventGroup)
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
		num ^= Group_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (CompleteEventGroup)
		{
			num ^= CompleteEventGroup.GetHashCode();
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
		Group_.WriteTo(_1, _repeated_Group_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (CompleteEventGroup)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(CompleteEventGroup);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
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
		num += Group_.CalculateSize(_repeated_Group_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (CompleteEventGroup)
		{
			num += 2;
		}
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
	public void MergeFrom(ConfigDataCampDiaryScenarioGroup _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Group_ == CommonFields.DefaultGroupInfos)
		{
			Group_ = CommonFields.TempGroupInfos;
			Group_.Add(_1.Group_);
			if (Group_.Count != 0)
			{
				CommonFields.TempGroupInfos = new RepeatedField<GroupInfo>();
			}
			else
			{
				Group_ = CommonFields.DefaultGroupInfos;
			}
		}
		else
		{
			Group_.Add(_1.Group_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.CompleteEventGroup)
		{
			CompleteEventGroup = _1.CompleteEventGroup;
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
			case 26u:
				if (Group_ == CommonFields.DefaultGroupInfos)
				{
					Group_ = CommonFields.TempGroupInfos;
					Group_.AddEntriesFrom(_1, _repeated_Group_codec);
					if (Group_.Count != 0)
					{
						CommonFields.TempGroupInfos = new RepeatedField<GroupInfo>();
					}
					else
					{
						Group_ = CommonFields.DefaultGroupInfos;
					}
				}
				else
				{
					Group_.AddEntriesFrom(_1, _repeated_Group_codec);
				}
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 40u:
				CompleteEventGroup = _1.ReadBool();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
