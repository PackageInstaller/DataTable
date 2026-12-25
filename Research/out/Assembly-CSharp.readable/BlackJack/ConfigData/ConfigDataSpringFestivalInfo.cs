using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpringFestivalInfo : IMessage<ConfigDataSpringFestivalInfo>, IMessage, IEquatable<ConfigDataSpringFestivalInfo>, IDeepCloneable<ConfigDataSpringFestivalInfo>
{
	private static readonly MessageParser<ConfigDataSpringFestivalInfo> _parser = new MessageParser<ConfigDataSpringFestivalInfo>(() => new ConfigDataSpringFestivalInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UITaskNameFieldNumber = 3;

	private string UITaskName_ = "";

	public const int PrayerRewardsFieldNumber = 4;

	private int PrayerRewards_;

	public const int DecorateBoxNeedFestiveValueFieldNumber = 5;

	private int DecorateBoxNeedFestiveValue_;

	public const int DecorateBoxFieldNumber = 6;

	private int DecorateBox_;

	public const int PlayLionDanceCountFieldNumber = 7;

	private int PlayLionDanceCount_;

	public const int PlayMakeMoneyCountFieldNumber = 8;

	private int PlayMakeMoneyCount_;

	public const int WordsAuspiciousReceiveWordLimitFieldNumber = 9;

	private int WordsAuspiciousReceiveWordLimit_;

	public const int WordsAuspiciousGiveWordLimitFieldNumber = 10;

	private int WordsAuspiciousGiveWordLimit_;

	public const int WordsAuspiciousHasWord4GiveLimitFieldNumber = 11;

	private int WordsAuspiciousHasWord4GiveLimit_;

	public const int WordsAuspiciousConfirmWordDropFieldNumber = 12;

	private int WordsAuspiciousConfirmWordDrop_;

	public const int WordsAuspiciousGiveWordDropFieldNumber = 13;

	private int WordsAuspiciousGiveWordDrop_;

	public const int WordsAuspiciousSystemGiveWordCountFieldNumber = 14;

	private int WordsAuspiciousSystemGiveWordCount_;

	public const int WordsAuspiciousShowPetFieldNumber = 15;

	private int WordsAuspiciousShowPet_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpringFestivalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpringFestivalInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UITaskName
	{
		get
		{
			return UITaskName_;
		}
		set
		{
			UITaskName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PrayerRewards
	{
		get
		{
			return PrayerRewards_;
		}
		set
		{
			PrayerRewards_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecorateBoxNeedFestiveValue
	{
		get
		{
			return DecorateBoxNeedFestiveValue_;
		}
		set
		{
			DecorateBoxNeedFestiveValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecorateBox
	{
		get
		{
			return DecorateBox_;
		}
		set
		{
			DecorateBox_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayLionDanceCount
	{
		get
		{
			return PlayLionDanceCount_;
		}
		set
		{
			PlayLionDanceCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayMakeMoneyCount
	{
		get
		{
			return PlayMakeMoneyCount_;
		}
		set
		{
			PlayMakeMoneyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousReceiveWordLimit
	{
		get
		{
			return WordsAuspiciousReceiveWordLimit_;
		}
		set
		{
			WordsAuspiciousReceiveWordLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousGiveWordLimit
	{
		get
		{
			return WordsAuspiciousGiveWordLimit_;
		}
		set
		{
			WordsAuspiciousGiveWordLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousHasWord4GiveLimit
	{
		get
		{
			return WordsAuspiciousHasWord4GiveLimit_;
		}
		set
		{
			WordsAuspiciousHasWord4GiveLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousConfirmWordDrop
	{
		get
		{
			return WordsAuspiciousConfirmWordDrop_;
		}
		set
		{
			WordsAuspiciousConfirmWordDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousGiveWordDrop
	{
		get
		{
			return WordsAuspiciousGiveWordDrop_;
		}
		set
		{
			WordsAuspiciousGiveWordDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousSystemGiveWordCount
	{
		get
		{
			return WordsAuspiciousSystemGiveWordCount_;
		}
		set
		{
			WordsAuspiciousSystemGiveWordCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordsAuspiciousShowPet
	{
		get
		{
			return WordsAuspiciousShowPet_;
		}
		set
		{
			WordsAuspiciousShowPet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalInfo(ConfigDataSpringFestivalInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UITaskName_ = p1.UITaskName_;
		PrayerRewards_ = p1.PrayerRewards_;
		DecorateBoxNeedFestiveValue_ = p1.DecorateBoxNeedFestiveValue_;
		DecorateBox_ = p1.DecorateBox_;
		PlayLionDanceCount_ = p1.PlayLionDanceCount_;
		PlayMakeMoneyCount_ = p1.PlayMakeMoneyCount_;
		WordsAuspiciousReceiveWordLimit_ = p1.WordsAuspiciousReceiveWordLimit_;
		WordsAuspiciousGiveWordLimit_ = p1.WordsAuspiciousGiveWordLimit_;
		WordsAuspiciousHasWord4GiveLimit_ = p1.WordsAuspiciousHasWord4GiveLimit_;
		WordsAuspiciousConfirmWordDrop_ = p1.WordsAuspiciousConfirmWordDrop_;
		WordsAuspiciousGiveWordDrop_ = p1.WordsAuspiciousGiveWordDrop_;
		WordsAuspiciousSystemGiveWordCount_ = p1.WordsAuspiciousSystemGiveWordCount_;
		WordsAuspiciousShowPet_ = p1.WordsAuspiciousShowPet_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalInfo Clone()
	{
		return new ConfigDataSpringFestivalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpringFestivalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (UITaskName != p1.UITaskName)
		{
			return false;
		}
		if (PrayerRewards != p1.PrayerRewards)
		{
			return false;
		}
		if (DecorateBoxNeedFestiveValue != p1.DecorateBoxNeedFestiveValue)
		{
			return false;
		}
		if (DecorateBox != p1.DecorateBox)
		{
			return false;
		}
		if (PlayLionDanceCount != p1.PlayLionDanceCount)
		{
			return false;
		}
		if (PlayMakeMoneyCount != p1.PlayMakeMoneyCount)
		{
			return false;
		}
		if (WordsAuspiciousReceiveWordLimit != p1.WordsAuspiciousReceiveWordLimit)
		{
			return false;
		}
		if (WordsAuspiciousGiveWordLimit != p1.WordsAuspiciousGiveWordLimit)
		{
			return false;
		}
		if (WordsAuspiciousHasWord4GiveLimit != p1.WordsAuspiciousHasWord4GiveLimit)
		{
			return false;
		}
		if (WordsAuspiciousConfirmWordDrop != p1.WordsAuspiciousConfirmWordDrop)
		{
			return false;
		}
		if (WordsAuspiciousGiveWordDrop != p1.WordsAuspiciousGiveWordDrop)
		{
			return false;
		}
		if (WordsAuspiciousSystemGiveWordCount != p1.WordsAuspiciousSystemGiveWordCount)
		{
			return false;
		}
		if (WordsAuspiciousShowPet != p1.WordsAuspiciousShowPet)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (UITaskName.Length != 0)
		{
			num ^= UITaskName.GetHashCode();
		}
		if (PrayerRewards != 0)
		{
			num ^= PrayerRewards.GetHashCode();
		}
		if (DecorateBoxNeedFestiveValue != 0)
		{
			num ^= DecorateBoxNeedFestiveValue.GetHashCode();
		}
		if (DecorateBox != 0)
		{
			num ^= DecorateBox.GetHashCode();
		}
		if (PlayLionDanceCount != 0)
		{
			num ^= PlayLionDanceCount.GetHashCode();
		}
		if (PlayMakeMoneyCount != 0)
		{
			num ^= PlayMakeMoneyCount.GetHashCode();
		}
		if (WordsAuspiciousReceiveWordLimit != 0)
		{
			num ^= WordsAuspiciousReceiveWordLimit.GetHashCode();
		}
		if (WordsAuspiciousGiveWordLimit != 0)
		{
			num ^= WordsAuspiciousGiveWordLimit.GetHashCode();
		}
		if (WordsAuspiciousHasWord4GiveLimit != 0)
		{
			num ^= WordsAuspiciousHasWord4GiveLimit.GetHashCode();
		}
		if (WordsAuspiciousConfirmWordDrop != 0)
		{
			num ^= WordsAuspiciousConfirmWordDrop.GetHashCode();
		}
		if (WordsAuspiciousGiveWordDrop != 0)
		{
			num ^= WordsAuspiciousGiveWordDrop.GetHashCode();
		}
		if (WordsAuspiciousSystemGiveWordCount != 0)
		{
			num ^= WordsAuspiciousSystemGiveWordCount.GetHashCode();
		}
		if (WordsAuspiciousShowPet != 0)
		{
			num ^= WordsAuspiciousShowPet.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (UITaskName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(UITaskName);
		}
		if (PrayerRewards != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PrayerRewards);
		}
		if (DecorateBoxNeedFestiveValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DecorateBoxNeedFestiveValue);
		}
		if (DecorateBox != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DecorateBox);
		}
		if (PlayLionDanceCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PlayLionDanceCount);
		}
		if (PlayMakeMoneyCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PlayMakeMoneyCount);
		}
		if (WordsAuspiciousReceiveWordLimit != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(WordsAuspiciousReceiveWordLimit);
		}
		if (WordsAuspiciousGiveWordLimit != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(WordsAuspiciousGiveWordLimit);
		}
		if (WordsAuspiciousHasWord4GiveLimit != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(WordsAuspiciousHasWord4GiveLimit);
		}
		if (WordsAuspiciousConfirmWordDrop != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(WordsAuspiciousConfirmWordDrop);
		}
		if (WordsAuspiciousGiveWordDrop != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(WordsAuspiciousGiveWordDrop);
		}
		if (WordsAuspiciousSystemGiveWordCount != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(WordsAuspiciousSystemGiveWordCount);
		}
		if (WordsAuspiciousShowPet != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(WordsAuspiciousShowPet);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (UITaskName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UITaskName);
		}
		if (PrayerRewards != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrayerRewards);
		}
		if (DecorateBoxNeedFestiveValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecorateBoxNeedFestiveValue);
		}
		if (DecorateBox != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecorateBox);
		}
		if (PlayLionDanceCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayLionDanceCount);
		}
		if (PlayMakeMoneyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayMakeMoneyCount);
		}
		if (WordsAuspiciousReceiveWordLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousReceiveWordLimit);
		}
		if (WordsAuspiciousGiveWordLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousGiveWordLimit);
		}
		if (WordsAuspiciousHasWord4GiveLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousHasWord4GiveLimit);
		}
		if (WordsAuspiciousConfirmWordDrop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousConfirmWordDrop);
		}
		if (WordsAuspiciousGiveWordDrop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousGiveWordDrop);
		}
		if (WordsAuspiciousSystemGiveWordCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousSystemGiveWordCount);
		}
		if (WordsAuspiciousShowPet != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordsAuspiciousShowPet);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpringFestivalInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UITaskName.Length != 0)
			{
				UITaskName = p1.UITaskName;
			}
			if (p1.PrayerRewards != 0)
			{
				PrayerRewards = p1.PrayerRewards;
			}
			if (p1.DecorateBoxNeedFestiveValue != 0)
			{
				DecorateBoxNeedFestiveValue = p1.DecorateBoxNeedFestiveValue;
			}
			if (p1.DecorateBox != 0)
			{
				DecorateBox = p1.DecorateBox;
			}
			if (p1.PlayLionDanceCount != 0)
			{
				PlayLionDanceCount = p1.PlayLionDanceCount;
			}
			if (p1.PlayMakeMoneyCount != 0)
			{
				PlayMakeMoneyCount = p1.PlayMakeMoneyCount;
			}
			if (p1.WordsAuspiciousReceiveWordLimit != 0)
			{
				WordsAuspiciousReceiveWordLimit = p1.WordsAuspiciousReceiveWordLimit;
			}
			if (p1.WordsAuspiciousGiveWordLimit != 0)
			{
				WordsAuspiciousGiveWordLimit = p1.WordsAuspiciousGiveWordLimit;
			}
			if (p1.WordsAuspiciousHasWord4GiveLimit != 0)
			{
				WordsAuspiciousHasWord4GiveLimit = p1.WordsAuspiciousHasWord4GiveLimit;
			}
			if (p1.WordsAuspiciousConfirmWordDrop != 0)
			{
				WordsAuspiciousConfirmWordDrop = p1.WordsAuspiciousConfirmWordDrop;
			}
			if (p1.WordsAuspiciousGiveWordDrop != 0)
			{
				WordsAuspiciousGiveWordDrop = p1.WordsAuspiciousGiveWordDrop;
			}
			if (p1.WordsAuspiciousSystemGiveWordCount != 0)
			{
				WordsAuspiciousSystemGiveWordCount = p1.WordsAuspiciousSystemGiveWordCount;
			}
			if (p1.WordsAuspiciousShowPet != 0)
			{
				WordsAuspiciousShowPet = p1.WordsAuspiciousShowPet;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				UITaskName = string.Intern(p1.ReadString());
				break;
			case 32u:
				PrayerRewards = p1.ReadInt32();
				break;
			case 40u:
				DecorateBoxNeedFestiveValue = p1.ReadInt32();
				break;
			case 48u:
				DecorateBox = p1.ReadInt32();
				break;
			case 56u:
				PlayLionDanceCount = p1.ReadInt32();
				break;
			case 64u:
				PlayMakeMoneyCount = p1.ReadInt32();
				break;
			case 72u:
				WordsAuspiciousReceiveWordLimit = p1.ReadInt32();
				break;
			case 80u:
				WordsAuspiciousGiveWordLimit = p1.ReadInt32();
				break;
			case 88u:
				WordsAuspiciousHasWord4GiveLimit = p1.ReadInt32();
				break;
			case 96u:
				WordsAuspiciousConfirmWordDrop = p1.ReadInt32();
				break;
			case 104u:
				WordsAuspiciousGiveWordDrop = p1.ReadInt32();
				break;
			case 112u:
				WordsAuspiciousSystemGiveWordCount = p1.ReadInt32();
				break;
			case 120u:
				WordsAuspiciousShowPet = p1.ReadInt32();
				break;
			}
		}
	}
}
