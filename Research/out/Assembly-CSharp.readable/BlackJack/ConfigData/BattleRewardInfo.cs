using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleRewardInfo : IMessage<BattleRewardInfo>, IMessage, IEquatable<BattleRewardInfo>, IDeepCloneable<BattleRewardInfo>
{
	private static readonly MessageParser<BattleRewardInfo> _parser = new MessageParser<BattleRewardInfo>(() => new BattleRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int RewardTypeFieldNumber = 1;

	private BattleAchievementRewardType RewardType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public BattleAchievementRewardType RewardType
	{
		get
		{
			return RewardType_;
		}
		set
		{
			RewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleRewardInfo(BattleRewardInfo p1)
		: this()
	{
		RewardType_ = p1.RewardType_;
		P1_ = p1.P1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleRewardInfo Clone()
	{
		return new BattleRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RewardType != p1.RewardType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RewardType != BattleAchievementRewardType.BattleAchievementRewardType_None)
		{
			num ^= RewardType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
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
		if (RewardType != BattleAchievementRewardType.BattleAchievementRewardType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)RewardType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(P1);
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
		if (RewardType != BattleAchievementRewardType.BattleAchievementRewardType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RewardType != BattleAchievementRewardType.BattleAchievementRewardType_None)
			{
				RewardType = p1.RewardType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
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
			case 8u:
				RewardType_ = (BattleAchievementRewardType)p1.ReadEnum();
				break;
			case 16u:
				P1 = p1.ReadInt32();
				break;
			}
		}
	}
}
