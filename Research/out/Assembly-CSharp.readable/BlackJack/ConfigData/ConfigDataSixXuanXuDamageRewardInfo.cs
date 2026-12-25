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
	public ConfigDataSixXuanXuDamageRewardInfo(ConfigDataSixXuanXuDamageRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		StageIndex_ = p1.StageIndex_;
		NeedDamage_ = p1.NeedDamage_;
		Reward_ = p1.Reward_;
		DamageEvaluate_ = p1.DamageEvaluate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuDamageRewardInfo Clone()
	{
		return new ConfigDataSixXuanXuDamageRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSixXuanXuDamageRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuDamageRewardInfo p1)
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
		if (StageIndex != p1.StageIndex)
		{
			return false;
		}
		if (NeedDamage != p1.NeedDamage)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (DamageEvaluate != p1.DamageEvaluate)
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
		if (StageIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StageIndex);
		}
		if (NeedDamage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NeedDamage);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Reward);
		}
		if (DamageEvaluate.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DamageEvaluate);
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
	public void MergeFrom(ConfigDataSixXuanXuDamageRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.StageIndex != 0)
			{
				StageIndex = p1.StageIndex;
			}
			if (p1.NeedDamage != 0)
			{
				NeedDamage = p1.NeedDamage;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.DamageEvaluate.Length != 0)
			{
				DamageEvaluate = p1.DamageEvaluate;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 32u:
				StageIndex = p1.ReadInt32();
				break;
			case 40u:
				NeedDamage = p1.ReadInt32();
				break;
			case 48u:
				Reward = p1.ReadInt32();
				break;
			case 58u:
				DamageEvaluate = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
