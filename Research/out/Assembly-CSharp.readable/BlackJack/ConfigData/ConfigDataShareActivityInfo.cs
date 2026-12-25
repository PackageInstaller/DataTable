using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShareActivityInfo : IMessage<ConfigDataShareActivityInfo>, IMessage, IEquatable<ConfigDataShareActivityInfo>, IDeepCloneable<ConfigDataShareActivityInfo>
{
	private static readonly MessageParser<ConfigDataShareActivityInfo> _parser = new MessageParser<ConfigDataShareActivityInfo>(() => new ConfigDataShareActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int StaticImageFieldNumber = 4;

	private string StaticImage_ = "";

	public const int PublicizeImageFieldNumber = 5;

	private string PublicizeImage_ = "";

	public const int CardPoolInfoIdFieldNumber = 6;

	private int CardPoolInfoId_;

	public const int VedioIdFieldNumber = 7;

	private int VedioId_;

	public const int ShareRewardMailTemplateIdFieldNumber = 8;

	private int ShareRewardMailTemplateId_;

	public const int JumpTypeFieldNumber = 9;

	private ShareActivityJumpType JumpType_;

	public const int JumpParamFieldNumber = 10;

	private int JumpParam_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShareActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShareActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string StaticImage
	{
		get
		{
			return StaticImage_;
		}
		set
		{
			StaticImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PublicizeImage
	{
		get
		{
			return PublicizeImage_;
		}
		set
		{
			PublicizeImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CardPoolInfoId
	{
		get
		{
			return CardPoolInfoId_;
		}
		set
		{
			CardPoolInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VedioId
	{
		get
		{
			return VedioId_;
		}
		set
		{
			VedioId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShareRewardMailTemplateId
	{
		get
		{
			return ShareRewardMailTemplateId_;
		}
		set
		{
			ShareRewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShareActivityJumpType JumpType
	{
		get
		{
			return JumpType_;
		}
		set
		{
			JumpType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JumpParam
	{
		get
		{
			return JumpParam_;
		}
		set
		{
			JumpParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataShareActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShareActivityInfo(ConfigDataShareActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		StaticImage_ = p1.StaticImage_;
		PublicizeImage_ = p1.PublicizeImage_;
		CardPoolInfoId_ = p1.CardPoolInfoId_;
		VedioId_ = p1.VedioId_;
		ShareRewardMailTemplateId_ = p1.ShareRewardMailTemplateId_;
		JumpType_ = p1.JumpType_;
		JumpParam_ = p1.JumpParam_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShareActivityInfo Clone()
	{
		return new ConfigDataShareActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShareActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShareActivityInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (StaticImage != p1.StaticImage)
		{
			return false;
		}
		if (PublicizeImage != p1.PublicizeImage)
		{
			return false;
		}
		if (CardPoolInfoId != p1.CardPoolInfoId)
		{
			return false;
		}
		if (VedioId != p1.VedioId)
		{
			return false;
		}
		if (ShareRewardMailTemplateId != p1.ShareRewardMailTemplateId)
		{
			return false;
		}
		if (JumpType != p1.JumpType)
		{
			return false;
		}
		if (JumpParam != p1.JumpParam)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (StaticImage.Length != 0)
		{
			num ^= StaticImage.GetHashCode();
		}
		if (PublicizeImage.Length != 0)
		{
			num ^= PublicizeImage.GetHashCode();
		}
		if (CardPoolInfoId != 0)
		{
			num ^= CardPoolInfoId.GetHashCode();
		}
		if (VedioId != 0)
		{
			num ^= VedioId.GetHashCode();
		}
		if (ShareRewardMailTemplateId != 0)
		{
			num ^= ShareRewardMailTemplateId.GetHashCode();
		}
		if (JumpType != ShareActivityJumpType.ShareActivityJumpType_Legacy)
		{
			num ^= JumpType.GetHashCode();
		}
		if (JumpParam != 0)
		{
			num ^= JumpParam.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (StaticImage.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StaticImage);
		}
		if (PublicizeImage.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(PublicizeImage);
		}
		if (CardPoolInfoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CardPoolInfoId);
		}
		if (VedioId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(VedioId);
		}
		if (ShareRewardMailTemplateId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ShareRewardMailTemplateId);
		}
		if (JumpType != ShareActivityJumpType.ShareActivityJumpType_Legacy)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)JumpType);
		}
		if (JumpParam != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(JumpParam);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (StaticImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StaticImage);
		}
		if (PublicizeImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PublicizeImage);
		}
		if (CardPoolInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolInfoId);
		}
		if (VedioId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VedioId);
		}
		if (ShareRewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShareRewardMailTemplateId);
		}
		if (JumpType != ShareActivityJumpType.ShareActivityJumpType_Legacy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JumpType);
		}
		if (JumpParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JumpParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShareActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.StaticImage.Length != 0)
			{
				StaticImage = p1.StaticImage;
			}
			if (p1.PublicizeImage.Length != 0)
			{
				PublicizeImage = p1.PublicizeImage;
			}
			if (p1.CardPoolInfoId != 0)
			{
				CardPoolInfoId = p1.CardPoolInfoId;
			}
			if (p1.VedioId != 0)
			{
				VedioId = p1.VedioId;
			}
			if (p1.ShareRewardMailTemplateId != 0)
			{
				ShareRewardMailTemplateId = p1.ShareRewardMailTemplateId;
			}
			if (p1.JumpType != ShareActivityJumpType.ShareActivityJumpType_Legacy)
			{
				JumpType = p1.JumpType;
			}
			if (p1.JumpParam != 0)
			{
				JumpParam = p1.JumpParam;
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
				Name = string.Intern(p1.ReadString());
				break;
			case 34u:
				StaticImage = string.Intern(p1.ReadString());
				break;
			case 42u:
				PublicizeImage = string.Intern(p1.ReadString());
				break;
			case 48u:
				CardPoolInfoId = p1.ReadInt32();
				break;
			case 56u:
				VedioId = p1.ReadInt32();
				break;
			case 64u:
				ShareRewardMailTemplateId = p1.ReadInt32();
				break;
			case 72u:
				JumpType_ = (ShareActivityJumpType)p1.ReadEnum();
				break;
			case 80u:
				JumpParam = p1.ReadInt32();
				break;
			}
		}
	}
}
