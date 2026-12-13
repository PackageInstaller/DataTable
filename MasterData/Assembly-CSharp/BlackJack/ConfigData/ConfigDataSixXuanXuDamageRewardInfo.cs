using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuDamageRewardInfo : IMessage<ConfigDataSixXuanXuDamageRewardInfo>, IMessage, IEquatable<ConfigDataSixXuanXuDamageRewardInfo>, IDeepCloneable<ConfigDataSixXuanXuDamageRewardInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuDamageRewardInfo> _parser = new MessageParser<ConfigDataSixXuanXuDamageRewardInfo>(() => new ConfigDataSixXuanXuDamageRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int StageIndexFieldNumber = 4;

	private int StageIndex_;

	public const int NeedDamageFieldNumber = 5;

	private int NeedDamage_;

	public const int RewardFieldNumber = 6;

	private int Reward_;

	public const int DamageEvaluateFieldNumber = 7;

	private string DamageEvaluate_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuDamageRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuDamageRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedDamage
	{
		get
		{
			return NeedDamage_;
		}
		set
		{
			NeedDamage_ = value;
		}
	}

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
	public string DamageEvaluate
	{
		get
		{
			return DamageEvaluate_;
		}
		set
		{
			DamageEvaluate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuDamageRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuDamageRewardInfo(ConfigDataSixXuanXuDamageRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		StageIndex_ = _1.StageIndex_;
		NeedDamage_ = _1.NeedDamage_;
		Reward_ = _1.Reward_;
		DamageEvaluate_ = _1.DamageEvaluate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuDamageRewardInfo Clone()
	{
		return new ConfigDataSixXuanXuDamageRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSixXuanXuDamageRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuDamageRewardInfo _1)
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
		if (NeedDamage != _1.NeedDamage)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (DamageEvaluate != _1.DamageEvaluate)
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
		if (NeedDamage != 0)
		{
			num ^= NeedDamage.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (DamageEvaluate.Length != 0)
		{
			num ^= DamageEvaluate.GetHashCode();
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
		if (NeedDamage != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NeedDamage);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Reward);
		}
		if (DamageEvaluate.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DamageEvaluate);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (StageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageIndex);
		}
		if (NeedDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedDamage);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (DamageEvaluate.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DamageEvaluate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuDamageRewardInfo _1)
	{
		if (_1 != null)
		{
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
			if (_1.NeedDamage != 0)
			{
				NeedDamage = _1.NeedDamage;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.DamageEvaluate.Length != 0)
			{
				DamageEvaluate = _1.DamageEvaluate;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				NeedDamage = _1.ReadInt32();
				break;
			case 48u:
				Reward = _1.ReadInt32();
				break;
			case 58u:
				DamageEvaluate = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
