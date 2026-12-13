using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationCreditRewardInfo : IMessage<ConfigDataGDTribulationCreditRewardInfo>, IMessage, IEquatable<ConfigDataGDTribulationCreditRewardInfo>, IDeepCloneable<ConfigDataGDTribulationCreditRewardInfo>
{
	private static Dictionary<int, List<ConfigDataGDTribulationCreditRewardInfo>> s_groupInfo = new Dictionary<int, List<ConfigDataGDTribulationCreditRewardInfo>>();

	private static readonly MessageParser<ConfigDataGDTribulationCreditRewardInfo> _parser = new MessageParser<ConfigDataGDTribulationCreditRewardInfo>(() => new ConfigDataGDTribulationCreditRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int StageIndexFieldNumber = 4;

	private int StageIndex_;

	public const int StageCreditFieldNumber = 5;

	private int StageCredit_;

	public const int DropIdFieldNumber = 6;

	private int DropId_;

	public const int ResidentCompensationFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ResidentCompensation_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ResidentCompensation_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationCreditRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationCreditRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StageIndex
	{
		get
		{
			return StageIndex_;
		}
		set
		{
			StageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageCredit
	{
		get
		{
			return StageCredit_;
		}
		set
		{
			StageCredit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ResidentCompensation => ResidentCompensation_;

	public static void RegistOneCreditReward(ConfigDataGDTribulationCreditRewardInfo _1)
	{
		if (_1 != null)
		{
			if (!s_groupInfo.TryGetValue(_1.GroupId, out var value))
			{
				value = new List<ConfigDataGDTribulationCreditRewardInfo>();
				s_groupInfo.set_Item(_1.GroupId, value);
			}
			value.Add(_1);
			value.Sort((ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo, ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo2) => configDataGDTribulationCreditRewardInfo.StageIndex - configDataGDTribulationCreditRewardInfo2.StageIndex);
		}
	}

	public static ConfigDataGDTribulationCreditRewardInfo GetCreditRewardInfo(int _1, int _1)
	{
		if (!s_groupInfo.TryGetValue(_1, out var value))
		{
			return null;
		}
		foreach (ConfigDataGDTribulationCreditRewardInfo item in value)
		{
			if (item.StageIndex == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static IEnumerable<ConfigDataGDTribulationCreditRewardInfo> GetCreditRewards(int _1)
	{
		if (!s_groupInfo.TryGetValue(_1, out var value))
		{
			yield break;
		}
		foreach (ConfigDataGDTribulationCreditRewardInfo item in value)
		{
			yield return item;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationCreditRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationCreditRewardInfo(ConfigDataGDTribulationCreditRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		StageIndex_ = _1.StageIndex_;
		StageCredit_ = _1.StageCredit_;
		DropId_ = _1.DropId_;
		ResidentCompensation_ = _1.ResidentCompensation_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationCreditRewardInfo Clone()
	{
		return new ConfigDataGDTribulationCreditRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationCreditRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationCreditRewardInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (StageIndex != _1.StageIndex)
		{
			return false;
		}
		if (StageCredit != _1.StageCredit)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (!ResidentCompensation_.Equals(_1.ResidentCompensation_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (StageIndex != 0)
		{
			num ^= StageIndex.GetHashCode();
		}
		if (StageCredit != 0)
		{
			num ^= StageCredit.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		num ^= ResidentCompensation_.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (StageIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StageIndex);
		}
		if (StageCredit != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StageCredit);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DropId);
		}
		ResidentCompensation_.WriteTo(_1, _repeated_ResidentCompensation_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (StageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageIndex);
		}
		if (StageCredit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageCredit);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		num += ResidentCompensation_.CalculateSize(_repeated_ResidentCompensation_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationCreditRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.StageIndex != 0)
		{
			StageIndex = _1.StageIndex;
		}
		if (_1.StageCredit != 0)
		{
			StageCredit = _1.StageCredit;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (ResidentCompensation_ == CommonFields.DefaultInts)
		{
			ResidentCompensation_ = CommonFields.TempInts;
			ResidentCompensation_.Add(_1.ResidentCompensation_);
			if (ResidentCompensation_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ResidentCompensation_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ResidentCompensation_.Add(_1.ResidentCompensation_);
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				StageIndex = _1.ReadInt32();
				break;
			case 40u:
				StageCredit = _1.ReadInt32();
				break;
			case 48u:
				DropId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ResidentCompensation_ == CommonFields.DefaultInts)
				{
					ResidentCompensation_ = CommonFields.TempInts;
					ResidentCompensation_.AddEntriesFrom(_1, _repeated_ResidentCompensation_codec);
					if (ResidentCompensation_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ResidentCompensation_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ResidentCompensation_.AddEntriesFrom(_1, _repeated_ResidentCompensation_codec);
				}
				break;
			}
		}
	}
}
