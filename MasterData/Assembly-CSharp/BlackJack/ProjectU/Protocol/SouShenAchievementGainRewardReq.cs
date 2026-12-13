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
	public SouShenAchievementGainRewardReq(SouShenAchievementGainRewardReq _1)
		: this()
	{
		AchieveType_ = _1.AchieveType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenAchievementGainRewardReq Clone()
	{
		return new SouShenAchievementGainRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenAchievementGainRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenAchievementGainRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AchieveType != _1.AchieveType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AchieveType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AchieveType);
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
	public void MergeFrom(SouShenAchievementGainRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.AchieveType != 0)
			{
				AchieveType = _1.AchieveType;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AchieveType = _1.ReadInt32();
			}
		}
	}
}
