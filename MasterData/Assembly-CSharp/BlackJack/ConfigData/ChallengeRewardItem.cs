using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ChallengeRewardItem : IMessage<ChallengeRewardItem>, IMessage, IEquatable<ChallengeRewardItem>, IDeepCloneable<ChallengeRewardItem>
{
	private static readonly MessageParser<ChallengeRewardItem> _parser = new MessageParser<ChallengeRewardItem>(() => new ChallengeRewardItem());

	private UnknownFieldSet _unknownFields;

	public const int AchievementNumFieldNumber = 1;

	private int AchievementNum_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChallengeRewardItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AchievementNum
	{
		get
		{
			return AchievementNum_;
		}
		set
		{
			AchievementNum_ = value;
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
	public ChallengeRewardItem()
	{
	}

	[DebuggerNonUserCode]
	public ChallengeRewardItem(ChallengeRewardItem _1)
		: this()
	{
		AchievementNum_ = _1.AchievementNum_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChallengeRewardItem Clone()
	{
		return new ChallengeRewardItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChallengeRewardItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChallengeRewardItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AchievementNum != _1.AchievementNum)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AchievementNum != 0)
		{
			num ^= AchievementNum.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (AchievementNum != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AchievementNum);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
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
		if (AchievementNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementNum);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChallengeRewardItem _1)
	{
		if (_1 != null)
		{
			if (_1.AchievementNum != 0)
			{
				AchievementNum = _1.AchievementNum;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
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
				AchievementNum = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
