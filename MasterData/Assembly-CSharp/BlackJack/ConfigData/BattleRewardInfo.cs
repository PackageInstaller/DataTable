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
	public BattleRewardInfo(BattleRewardInfo _1)
		: this()
	{
		RewardType_ = _1.RewardType_;
		P1_ = _1.P1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleRewardInfo Clone()
	{
		return new BattleRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RewardType != _1.RewardType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RewardType != BattleAchievementRewardType.BattleAchievementRewardType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)RewardType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(P1);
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
	public void MergeFrom(BattleRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RewardType != BattleAchievementRewardType.BattleAchievementRewardType_None)
			{
				RewardType = _1.RewardType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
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
			case 8u:
				RewardType_ = (BattleAchievementRewardType)_1.ReadEnum();
				break;
			case 16u:
				P1 = _1.ReadInt32();
				break;
			}
		}
	}
}
