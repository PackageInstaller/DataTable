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
	public ProSouShenAchieveTypeInfo(ProSouShenAchieveTypeInfo p1)
		: this()
	{
		AchieveType_ = p1.AchieveType_;
		AchievementPoint_ = p1.AchievementPoint_;
		IsRewardGained_ = p1.IsRewardGained_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenAchieveTypeInfo Clone()
	{
		return new ProSouShenAchieveTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenAchieveTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenAchieveTypeInfo p1)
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
		if (AchievementPoint != p1.AchievementPoint)
		{
			return false;
		}
		if (IsRewardGained != p1.IsRewardGained)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AchieveType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AchieveType);
		}
		if (AchievementPoint != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AchievementPoint);
		}
		if (IsRewardGained)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsRewardGained);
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
	public void MergeFrom(ProSouShenAchieveTypeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.AchieveType != 0)
			{
				AchieveType = p1.AchieveType;
			}
			if (p1.AchievementPoint != 0)
			{
				AchievementPoint = p1.AchievementPoint;
			}
			if (p1.IsRewardGained)
			{
				IsRewardGained = p1.IsRewardGained;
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
				AchieveType = p1.ReadInt32();
				break;
			case 16u:
				AchievementPoint = p1.ReadInt32();
				break;
			case 24u:
				IsRewardGained = p1.ReadBool();
				break;
			}
		}
	}
}
