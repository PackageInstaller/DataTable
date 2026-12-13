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
	public ConfigDataShareActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShareActivityInfo(ConfigDataShareActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		StaticImage_ = _1.StaticImage_;
		PublicizeImage_ = _1.PublicizeImage_;
		CardPoolInfoId_ = _1.CardPoolInfoId_;
		VedioId_ = _1.VedioId_;
		ShareRewardMailTemplateId_ = _1.ShareRewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShareActivityInfo Clone()
	{
		return new ConfigDataShareActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShareActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShareActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (StaticImage != _1.StaticImage)
		{
			return false;
		}
		if (PublicizeImage != _1.PublicizeImage)
		{
			return false;
		}
		if (CardPoolInfoId != _1.CardPoolInfoId)
		{
			return false;
		}
		if (VedioId != _1.VedioId)
		{
			return false;
		}
		if (ShareRewardMailTemplateId != _1.ShareRewardMailTemplateId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (StaticImage.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StaticImage);
		}
		if (PublicizeImage.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(PublicizeImage);
		}
		if (CardPoolInfoId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CardPoolInfoId);
		}
		if (VedioId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(VedioId);
		}
		if (ShareRewardMailTemplateId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ShareRewardMailTemplateId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShareActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.StaticImage.Length != 0)
			{
				StaticImage = _1.StaticImage;
			}
			if (_1.PublicizeImage.Length != 0)
			{
				PublicizeImage = _1.PublicizeImage;
			}
			if (_1.CardPoolInfoId != 0)
			{
				CardPoolInfoId = _1.CardPoolInfoId;
			}
			if (_1.VedioId != 0)
			{
				VedioId = _1.VedioId;
			}
			if (_1.ShareRewardMailTemplateId != 0)
			{
				ShareRewardMailTemplateId = _1.ShareRewardMailTemplateId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				StaticImage = string.Intern(_1.ReadString());
				break;
			case 42u:
				PublicizeImage = string.Intern(_1.ReadString());
				break;
			case 48u:
				CardPoolInfoId = _1.ReadInt32();
				break;
			case 56u:
				VedioId = _1.ReadInt32();
				break;
			case 64u:
				ShareRewardMailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
