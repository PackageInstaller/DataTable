using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbyssReappearLevelInfo : IMessage<ProAbyssReappearLevelInfo>, IMessage, IEquatable<ProAbyssReappearLevelInfo>, IDeepCloneable<ProAbyssReappearLevelInfo>
{
	private static readonly MessageParser<ProAbyssReappearLevelInfo> _parser = new MessageParser<ProAbyssReappearLevelInfo>(() => new ProAbyssReappearLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int TopDamageFieldNumber = 2;

	private int TopDamage_;

	public const int RewardRelatedValueFieldNumber = 3;

	private int RewardRelatedValue_;

	public const int ClaimedTopRewardIndexFieldNumber = 4;

	private int ClaimedTopRewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAbyssReappearLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(384);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TopDamage
	{
		get
		{
			return TopDamage_;
		}
		set
		{
			TopDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardRelatedValue
	{
		get
		{
			return RewardRelatedValue_;
		}
		set
		{
			RewardRelatedValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClaimedTopRewardIndex
	{
		get
		{
			return ClaimedTopRewardIndex_;
		}
		set
		{
			ClaimedTopRewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelInfo(ProAbyssReappearLevelInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		TopDamage_ = p1.TopDamage_;
		RewardRelatedValue_ = p1.RewardRelatedValue_;
		ClaimedTopRewardIndex_ = p1.ClaimedTopRewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelInfo Clone()
	{
		return new ProAbyssReappearLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbyssReappearLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbyssReappearLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (TopDamage != p1.TopDamage)
		{
			return false;
		}
		if (RewardRelatedValue != p1.RewardRelatedValue)
		{
			return false;
		}
		if (ClaimedTopRewardIndex != p1.ClaimedTopRewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (TopDamage != 0)
		{
			num ^= TopDamage.GetHashCode();
		}
		if (RewardRelatedValue != 0)
		{
			num ^= RewardRelatedValue.GetHashCode();
		}
		if (ClaimedTopRewardIndex != 0)
		{
			num ^= ClaimedTopRewardIndex.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (TopDamage != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TopDamage);
		}
		if (RewardRelatedValue != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RewardRelatedValue);
		}
		if (ClaimedTopRewardIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ClaimedTopRewardIndex);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (TopDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopDamage);
		}
		if (RewardRelatedValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardRelatedValue);
		}
		if (ClaimedTopRewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClaimedTopRewardIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbyssReappearLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.TopDamage != 0)
			{
				TopDamage = p1.TopDamage;
			}
			if (p1.RewardRelatedValue != 0)
			{
				RewardRelatedValue = p1.RewardRelatedValue;
			}
			if (p1.ClaimedTopRewardIndex != 0)
			{
				ClaimedTopRewardIndex = p1.ClaimedTopRewardIndex;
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				TopDamage = p1.ReadInt32();
				break;
			case 24u:
				RewardRelatedValue = p1.ReadInt32();
				break;
			case 32u:
				ClaimedTopRewardIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
