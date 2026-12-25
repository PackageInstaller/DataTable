using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class StargazingLevelRewardInfo : IMessage<StargazingLevelRewardInfo>, IMessage, IEquatable<StargazingLevelRewardInfo>, IDeepCloneable<StargazingLevelRewardInfo>
{
	private static readonly MessageParser<StargazingLevelRewardInfo> _parser = new MessageParser<StargazingLevelRewardInfo>(() => new StargazingLevelRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int TotalLevelFieldNumber = 1;

	private int TotalLevel_;

	public const int RewardDropIdFieldNumber = 2;

	private int RewardDropId_;

	[DebuggerNonUserCode]
	public static MessageParser<StargazingLevelRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(207);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TotalLevel
	{
		get
		{
			return TotalLevel_;
		}
		set
		{
			TotalLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StargazingLevelRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public StargazingLevelRewardInfo(StargazingLevelRewardInfo p1)
		: this()
	{
		TotalLevel_ = p1.TotalLevel_;
		RewardDropId_ = p1.RewardDropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StargazingLevelRewardInfo Clone()
	{
		return new StargazingLevelRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StargazingLevelRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(StargazingLevelRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TotalLevel != p1.TotalLevel)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TotalLevel != 0)
		{
			num ^= TotalLevel.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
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
		if (TotalLevel != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TotalLevel);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardDropId);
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
		if (TotalLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLevel);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StargazingLevelRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TotalLevel != 0)
			{
				TotalLevel = p1.TotalLevel;
			}
			if (p1.RewardDropId != 0)
			{
				RewardDropId = p1.RewardDropId;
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
				TotalLevel = p1.ReadInt32();
				break;
			case 16u:
				RewardDropId = p1.ReadInt32();
				break;
			}
		}
	}
}
