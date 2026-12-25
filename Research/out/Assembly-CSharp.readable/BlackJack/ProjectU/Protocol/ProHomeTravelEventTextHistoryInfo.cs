using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelEventTextHistoryInfo : IMessage<ProHomeTravelEventTextHistoryInfo>, IMessage, IEquatable<ProHomeTravelEventTextHistoryInfo>, IDeepCloneable<ProHomeTravelEventTextHistoryInfo>
{
	private static readonly MessageParser<ProHomeTravelEventTextHistoryInfo> _parser = new MessageParser<ProHomeTravelEventTextHistoryInfo>(() => new ProHomeTravelEventTextHistoryInfo());

	private UnknownFieldSet _unknownFields;

	public const int TextIdFieldNumber = 1;

	private int TextId_;

	public const int RewardFieldNumber = 2;

	private static readonly FieldCodec<ProItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(18u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> Reward_ = new RepeatedField<ProItemInfo>();

	public const int AchievementIdFieldNumber = 3;

	private int AchievementId_;

	public const int IsNewAchievementFieldNumber = 4;

	private bool IsNewAchievement_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelEventTextHistoryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(292);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TextId
	{
		get
		{
			return TextId_;
		}
		set
		{
			TextId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public int AchievementId
	{
		get
		{
			return AchievementId_;
		}
		set
		{
			AchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNewAchievement
	{
		get
		{
			return IsNewAchievement_;
		}
		set
		{
			IsNewAchievement_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextHistoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextHistoryInfo(ProHomeTravelEventTextHistoryInfo p1)
		: this()
	{
		TextId_ = p1.TextId_;
		Reward_ = p1.Reward_.Clone();
		AchievementId_ = p1.AchievementId_;
		IsNewAchievement_ = p1.IsNewAchievement_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelEventTextHistoryInfo Clone()
	{
		return new ProHomeTravelEventTextHistoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelEventTextHistoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelEventTextHistoryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TextId != p1.TextId)
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
		{
			return false;
		}
		if (AchievementId != p1.AchievementId)
		{
			return false;
		}
		if (IsNewAchievement != p1.IsNewAchievement)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TextId != 0)
		{
			num ^= TextId.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
		}
		if (IsNewAchievement)
		{
			num ^= IsNewAchievement.GetHashCode();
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
		if (TextId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TextId);
		}
		Reward_.WriteTo(p1, _repeated_Reward_codec);
		if (AchievementId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AchievementId);
		}
		if (IsNewAchievement)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsNewAchievement);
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
		if (TextId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TextId);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		if (IsNewAchievement)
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
	public void MergeFrom(ProHomeTravelEventTextHistoryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TextId != 0)
			{
				TextId = p1.TextId;
			}
			Reward_.Add(p1.Reward_);
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
			}
			if (p1.IsNewAchievement)
			{
				IsNewAchievement = p1.IsNewAchievement;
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
				TextId = p1.ReadInt32();
				break;
			case 18u:
				Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				break;
			case 24u:
				AchievementId = p1.ReadInt32();
				break;
			case 32u:
				IsNewAchievement = p1.ReadBool();
				break;
			}
		}
	}
}
