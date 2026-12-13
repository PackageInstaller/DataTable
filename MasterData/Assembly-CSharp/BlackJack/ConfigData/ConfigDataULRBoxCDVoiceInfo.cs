using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataULRBoxCDVoiceInfo : IMessage<ConfigDataULRBoxCDVoiceInfo>, IMessage, IEquatable<ConfigDataULRBoxCDVoiceInfo>, IDeepCloneable<ConfigDataULRBoxCDVoiceInfo>
{
	private static readonly MessageParser<ConfigDataULRBoxCDVoiceInfo> _parser = new MessageParser<ConfigDataULRBoxCDVoiceInfo>(() => new ConfigDataULRBoxCDVoiceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VoiceTypeFieldNumber = 3;

	private ULRBoxCDVoiceType VoiceType_;

	public const int VoiceAssetFieldNumber = 4;

	private string VoiceAsset_ = "";

	public const int VoiceLengthFieldNumber = 5;

	private int VoiceLength_;

	public const int TitleStrKeyFieldNumber = 6;

	private string TitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataULRBoxCDVoiceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataULRBoxCDVoiceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ULRBoxCDVoiceType VoiceType
	{
		get
		{
			return VoiceType_;
		}
		set
		{
			VoiceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string VoiceAsset
	{
		get
		{
			return VoiceAsset_;
		}
		set
		{
			VoiceAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int VoiceLength
	{
		get
		{
			return VoiceLength_;
		}
		set
		{
			VoiceLength_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCDVoiceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCDVoiceInfo(ConfigDataULRBoxCDVoiceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VoiceType_ = _1.VoiceType_;
		VoiceAsset_ = _1.VoiceAsset_;
		VoiceLength_ = _1.VoiceLength_;
		TitleStrKey_ = _1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCDVoiceInfo Clone()
	{
		return new ConfigDataULRBoxCDVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataULRBoxCDVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxCDVoiceInfo _1)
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
		if (VoiceType != _1.VoiceType)
		{
			return false;
		}
		if (VoiceAsset != _1.VoiceAsset)
		{
			return false;
		}
		if (VoiceLength != _1.VoiceLength)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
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
		if (VoiceType != ULRBoxCDVoiceType.ULRBoxCDVoiceType_Unknow)
		{
			num ^= VoiceType.GetHashCode();
		}
		if (VoiceAsset.Length != 0)
		{
			num ^= VoiceAsset.GetHashCode();
		}
		if (VoiceLength != 0)
		{
			num ^= VoiceLength.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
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
		if (VoiceType != ULRBoxCDVoiceType.ULRBoxCDVoiceType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)VoiceType);
		}
		if (VoiceAsset.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(VoiceAsset);
		}
		if (VoiceLength != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(VoiceLength);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TitleStrKey);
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
		if (VoiceType != ULRBoxCDVoiceType.ULRBoxCDVoiceType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)VoiceType);
		}
		if (VoiceAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VoiceAsset);
		}
		if (VoiceLength != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoiceLength);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataULRBoxCDVoiceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.VoiceType != ULRBoxCDVoiceType.ULRBoxCDVoiceType_Unknow)
			{
				VoiceType = _1.VoiceType;
			}
			if (_1.VoiceAsset.Length != 0)
			{
				VoiceAsset = _1.VoiceAsset;
			}
			if (_1.VoiceLength != 0)
			{
				VoiceLength = _1.VoiceLength;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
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
			case 24u:
				VoiceType_ = (ULRBoxCDVoiceType)_1.ReadEnum();
				break;
			case 34u:
				VoiceAsset = string.Intern(_1.ReadString());
				break;
			case 40u:
				VoiceLength = _1.ReadInt32();
				break;
			case 50u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
