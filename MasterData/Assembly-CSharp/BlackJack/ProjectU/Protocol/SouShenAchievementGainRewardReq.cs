using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenAchievementGainRewardReq : IMessage<SouShenAchievementGainRewardReq>, IMessage, IEquatable<SouShenAchievementGainRewardReq>, IDeepCloneable<SouShenAchievementGainRewardReq>
{
	private static readonly MessageParser<SouShenAchievementGainRewardReq> _parser = new MessageParser<SouShenAchievementGainRewardReq>(() => new SouShenAchievementGainRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int AchieveTypeFieldNumber = 1;

	private int AchieveType_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenAchievementGainRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AchieveType
	{
		get
		{
			return AchieveType_;
		}
		set
		{
			AchieveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenAchievementGainRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenAchievementGainRewardReq(SouShenAchievementGainRewardReq p1)
		: this()
	{
		AchieveType_ = p1.AchieveType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenAchievementGainRewardReq Clone()
	{
		return new SouShenAchievementGainRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenAchievementGainRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenAchievementGainRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AchieveType != p1.AchieveType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AchieveType != 0)
		{
			num ^= AchieveType.GetHashCode();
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
		if (AchieveType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AchieveType);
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
		if (AchieveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchieveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenAchievementGainRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.AchieveType != 0)
			{
				AchieveType = p1.AchieveType;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				AchieveType = p1.ReadInt32();
			}
		}
	}
}
