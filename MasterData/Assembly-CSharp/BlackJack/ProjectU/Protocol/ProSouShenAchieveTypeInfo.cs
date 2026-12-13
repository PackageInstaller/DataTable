using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenAchieveTypeInfo : IMessage<ProSouShenAchieveTypeInfo>, IMessage, IEquatable<ProSouShenAchieveTypeInfo>, IDeepCloneable<ProSouShenAchieveTypeInfo>
{
	private static readonly MessageParser<ProSouShenAchieveTypeInfo> _parser = new MessageParser<ProSouShenAchieveTypeInfo>(() => new ProSouShenAchieveTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int AchieveTypeFieldNumber = 1;

	private int AchieveType_;

	public const int AchievementPointFieldNumber = 2;

	private int AchievementPoint_;

	public const int IsRewardGainedFieldNumber = 3;

	private bool IsRewardGained_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenAchieveTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(43);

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
	public int AchievementPoint
	{
		get
		{
			return AchievementPoint_;
		}
		set
		{
			AchievementPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRewardGained
	{
		get
		{
			return IsRewardGained_;
		}
		set
		{
			IsRewardGained_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenAchieveTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenAchieveTypeInfo(ProSouShenAchieveTypeInfo _1)
		: this()
	{
		AchieveType_ = _1.AchieveType_;
		AchievementPoint_ = _1.AchievementPoint_;
		IsRewardGained_ = _1.IsRewardGained_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenAchieveTypeInfo Clone()
	{
		return new ProSouShenAchieveTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenAchieveTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenAchieveTypeInfo _1)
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
		if (AchievementPoint != _1.AchievementPoint)
		{
			return false;
		}
		if (IsRewardGained != _1.IsRewardGained)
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
		if (AchievementPoint != 0)
		{
			num ^= AchievementPoint.GetHashCode();
		}
		if (IsRewardGained)
		{
			num ^= IsRewardGained.GetHashCode();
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
		if (AchievementPoint != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AchievementPoint);
		}
		if (IsRewardGained)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsRewardGained);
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
		if (AchievementPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementPoint);
		}
		if (IsRewardGained)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenAchieveTypeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.AchieveType != 0)
			{
				AchieveType = _1.AchieveType;
			}
			if (_1.AchievementPoint != 0)
			{
				AchievementPoint = _1.AchievementPoint;
			}
			if (_1.IsRewardGained)
			{
				IsRewardGained = _1.IsRewardGained;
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
				AchieveType = _1.ReadInt32();
				break;
			case 16u:
				AchievementPoint = _1.ReadInt32();
				break;
			case 24u:
				IsRewardGained = _1.ReadBool();
				break;
			}
		}
	}
}
