using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaAffixEffectGroupInfo : IMessage<ConfigDataBuddhaAffixEffectGroupInfo>, IMessage, IEquatable<ConfigDataBuddhaAffixEffectGroupInfo>, IDeepCloneable<ConfigDataBuddhaAffixEffectGroupInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaAffixEffectGroupInfo> _parser = new MessageParser<ConfigDataBuddhaAffixEffectGroupInfo>(() => new ConfigDataBuddhaAffixEffectGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufBgImageFieldNumber = 3;

	private string BufBgImage_ = "";

	public const int BufSelectBgImageFieldNumber = 4;

	private string BufSelectBgImage_ = "";

	public const int DebufBgImageFieldNumber = 5;

	private string DebufBgImage_ = "";

	public const int DebufSelectBgImageFieldNumber = 6;

	private string DebufSelectBgImage_ = "";

	public const int BufPrefixBgImageFieldNumber = 7;

	private string BufPrefixBgImage_ = "";

	public const int BufSuffixSelectBgImageFieldNumber = 8;

	private string BufSuffixSelectBgImage_ = "";

	public const int DebufPrefixBgImageFieldNumber = 9;

	private string DebufPrefixBgImage_ = "";

	public const int DebufSuffixSelectBgImageFieldNumber = 10;

	private string DebufSuffixSelectBgImage_ = "";

	public const int HiddenBgImageFieldNumber = 11;

	private string HiddenBgImage_ = "";

	public const int HiddenImageFieldNumber = 12;

	private string HiddenImage_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaAffixEffectGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaAffixEffectGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BufBgImage
	{
		get
		{
			return BufBgImage_;
		}
		set
		{
			BufBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BufSelectBgImage
	{
		get
		{
			return BufSelectBgImage_;
		}
		set
		{
			BufSelectBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DebufBgImage
	{
		get
		{
			return DebufBgImage_;
		}
		set
		{
			DebufBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DebufSelectBgImage
	{
		get
		{
			return DebufSelectBgImage_;
		}
		set
		{
			DebufSelectBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BufPrefixBgImage
	{
		get
		{
			return BufPrefixBgImage_;
		}
		set
		{
			BufPrefixBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BufSuffixSelectBgImage
	{
		get
		{
			return BufSuffixSelectBgImage_;
		}
		set
		{
			BufSuffixSelectBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DebufPrefixBgImage
	{
		get
		{
			return DebufPrefixBgImage_;
		}
		set
		{
			DebufPrefixBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DebufSuffixSelectBgImage
	{
		get
		{
			return DebufSuffixSelectBgImage_;
		}
		set
		{
			DebufSuffixSelectBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HiddenBgImage
	{
		get
		{
			return HiddenBgImage_;
		}
		set
		{
			HiddenBgImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HiddenImage
	{
		get
		{
			return HiddenImage_;
		}
		set
		{
			HiddenImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixEffectGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixEffectGroupInfo(ConfigDataBuddhaAffixEffectGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufBgImage_ = p1.BufBgImage_;
		BufSelectBgImage_ = p1.BufSelectBgImage_;
		DebufBgImage_ = p1.DebufBgImage_;
		DebufSelectBgImage_ = p1.DebufSelectBgImage_;
		BufPrefixBgImage_ = p1.BufPrefixBgImage_;
		BufSuffixSelectBgImage_ = p1.BufSuffixSelectBgImage_;
		DebufPrefixBgImage_ = p1.DebufPrefixBgImage_;
		DebufSuffixSelectBgImage_ = p1.DebufSuffixSelectBgImage_;
		HiddenBgImage_ = p1.HiddenBgImage_;
		HiddenImage_ = p1.HiddenImage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixEffectGroupInfo Clone()
	{
		return new ConfigDataBuddhaAffixEffectGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaAffixEffectGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaAffixEffectGroupInfo p1)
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
		if (BufBgImage != p1.BufBgImage)
		{
			return false;
		}
		if (BufSelectBgImage != p1.BufSelectBgImage)
		{
			return false;
		}
		if (DebufBgImage != p1.DebufBgImage)
		{
			return false;
		}
		if (DebufSelectBgImage != p1.DebufSelectBgImage)
		{
			return false;
		}
		if (BufPrefixBgImage != p1.BufPrefixBgImage)
		{
			return false;
		}
		if (BufSuffixSelectBgImage != p1.BufSuffixSelectBgImage)
		{
			return false;
		}
		if (DebufPrefixBgImage != p1.DebufPrefixBgImage)
		{
			return false;
		}
		if (DebufSuffixSelectBgImage != p1.DebufSuffixSelectBgImage)
		{
			return false;
		}
		if (HiddenBgImage != p1.HiddenBgImage)
		{
			return false;
		}
		if (HiddenImage != p1.HiddenImage)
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
		if (BufBgImage.Length != 0)
		{
			num ^= BufBgImage.GetHashCode();
		}
		if (BufSelectBgImage.Length != 0)
		{
			num ^= BufSelectBgImage.GetHashCode();
		}
		if (DebufBgImage.Length != 0)
		{
			num ^= DebufBgImage.GetHashCode();
		}
		if (DebufSelectBgImage.Length != 0)
		{
			num ^= DebufSelectBgImage.GetHashCode();
		}
		if (BufPrefixBgImage.Length != 0)
		{
			num ^= BufPrefixBgImage.GetHashCode();
		}
		if (BufSuffixSelectBgImage.Length != 0)
		{
			num ^= BufSuffixSelectBgImage.GetHashCode();
		}
		if (DebufPrefixBgImage.Length != 0)
		{
			num ^= DebufPrefixBgImage.GetHashCode();
		}
		if (DebufSuffixSelectBgImage.Length != 0)
		{
			num ^= DebufSuffixSelectBgImage.GetHashCode();
		}
		if (HiddenBgImage.Length != 0)
		{
			num ^= HiddenBgImage.GetHashCode();
		}
		if (HiddenImage.Length != 0)
		{
			num ^= HiddenImage.GetHashCode();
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
		if (BufBgImage.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BufBgImage);
		}
		if (BufSelectBgImage.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(BufSelectBgImage);
		}
		if (DebufBgImage.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DebufBgImage);
		}
		if (DebufSelectBgImage.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DebufSelectBgImage);
		}
		if (BufPrefixBgImage.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(BufPrefixBgImage);
		}
		if (BufSuffixSelectBgImage.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(BufSuffixSelectBgImage);
		}
		if (DebufPrefixBgImage.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(DebufPrefixBgImage);
		}
		if (DebufSuffixSelectBgImage.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DebufSuffixSelectBgImage);
		}
		if (HiddenBgImage.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(HiddenBgImage);
		}
		if (HiddenImage.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(HiddenImage);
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
		if (BufBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BufBgImage);
		}
		if (BufSelectBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BufSelectBgImage);
		}
		if (DebufBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DebufBgImage);
		}
		if (DebufSelectBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DebufSelectBgImage);
		}
		if (BufPrefixBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BufPrefixBgImage);
		}
		if (BufSuffixSelectBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BufSuffixSelectBgImage);
		}
		if (DebufPrefixBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DebufPrefixBgImage);
		}
		if (DebufSuffixSelectBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DebufSuffixSelectBgImage);
		}
		if (HiddenBgImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HiddenBgImage);
		}
		if (HiddenImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HiddenImage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaAffixEffectGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BufBgImage.Length != 0)
			{
				BufBgImage = p1.BufBgImage;
			}
			if (p1.BufSelectBgImage.Length != 0)
			{
				BufSelectBgImage = p1.BufSelectBgImage;
			}
			if (p1.DebufBgImage.Length != 0)
			{
				DebufBgImage = p1.DebufBgImage;
			}
			if (p1.DebufSelectBgImage.Length != 0)
			{
				DebufSelectBgImage = p1.DebufSelectBgImage;
			}
			if (p1.BufPrefixBgImage.Length != 0)
			{
				BufPrefixBgImage = p1.BufPrefixBgImage;
			}
			if (p1.BufSuffixSelectBgImage.Length != 0)
			{
				BufSuffixSelectBgImage = p1.BufSuffixSelectBgImage;
			}
			if (p1.DebufPrefixBgImage.Length != 0)
			{
				DebufPrefixBgImage = p1.DebufPrefixBgImage;
			}
			if (p1.DebufSuffixSelectBgImage.Length != 0)
			{
				DebufSuffixSelectBgImage = p1.DebufSuffixSelectBgImage;
			}
			if (p1.HiddenBgImage.Length != 0)
			{
				HiddenBgImage = p1.HiddenBgImage;
			}
			if (p1.HiddenImage.Length != 0)
			{
				HiddenImage = p1.HiddenImage;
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
				BufBgImage = string.Intern(p1.ReadString());
				break;
			case 34u:
				BufSelectBgImage = string.Intern(p1.ReadString());
				break;
			case 42u:
				DebufBgImage = string.Intern(p1.ReadString());
				break;
			case 50u:
				DebufSelectBgImage = string.Intern(p1.ReadString());
				break;
			case 58u:
				BufPrefixBgImage = string.Intern(p1.ReadString());
				break;
			case 66u:
				BufSuffixSelectBgImage = string.Intern(p1.ReadString());
				break;
			case 74u:
				DebufPrefixBgImage = string.Intern(p1.ReadString());
				break;
			case 82u:
				DebufSuffixSelectBgImage = string.Intern(p1.ReadString());
				break;
			case 90u:
				HiddenBgImage = string.Intern(p1.ReadString());
				break;
			case 98u:
				HiddenImage = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
