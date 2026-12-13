using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryEndInfo : IMessage<ConfigDataCelebrifyStoryEndInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryEndInfo>, IDeepCloneable<ConfigDataCelebrifyStoryEndInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStoryEndInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryEndInfo>(() => new ConfigDataCelebrifyStoryEndInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EndTypeFieldNumber = 3;

	private CelebrifyStoryEndType EndType_;

	public const int EndLevelFieldNumber = 4;

	private int EndLevel_;

	public const int RarityFieldNumber = 5;

	private Rarity Rarity_;

	public const int EndNameFieldNumber = 6;

	private string EndName_ = "";

	public const int PicIdFieldNumber = 7;

	private int PicId_;

	public const int SortIdFieldNumber = 8;

	private int SortId_;

	public const int EndDescStrKeyFieldNumber = 9;

	private string EndDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryEndInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryEndInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CelebrifyStoryEndType EndType
	{
		get
		{
			return EndType_;
		}
		set
		{
			EndType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndLevel
	{
		get
		{
			return EndLevel_;
		}
		set
		{
			EndLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EndName
	{
		get
		{
			return EndName_;
		}
		set
		{
			EndName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PicId
	{
		get
		{
			return PicId_;
		}
		set
		{
			PicId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EndDescStrKey
	{
		get
		{
			return EndDescStrKey_;
		}
		set
		{
			EndDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EndDesc => ConfigDataUtils._0024kGb(EndDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEndInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEndInfo(ConfigDataCelebrifyStoryEndInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EndType_ = _1.EndType_;
		EndLevel_ = _1.EndLevel_;
		Rarity_ = _1.Rarity_;
		EndName_ = _1.EndName_;
		PicId_ = _1.PicId_;
		SortId_ = _1.SortId_;
		EndDescStrKey_ = _1.EndDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEndInfo Clone()
	{
		return new ConfigDataCelebrifyStoryEndInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStoryEndInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryEndInfo _1)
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
		if (EndType != _1.EndType)
		{
			return false;
		}
		if (EndLevel != _1.EndLevel)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (EndName != _1.EndName)
		{
			return false;
		}
		if (PicId != _1.PicId)
		{
			return false;
		}
		if (SortId != _1.SortId)
		{
			return false;
		}
		if (EndDescStrKey != _1.EndDescStrKey)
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
		if (EndType != CelebrifyStoryEndType.CelebrifyStoryEndType_Unknow)
		{
			num ^= EndType.GetHashCode();
		}
		if (EndLevel != 0)
		{
			num ^= EndLevel.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (EndName.Length != 0)
		{
			num ^= EndName.GetHashCode();
		}
		if (PicId != 0)
		{
			num ^= PicId.GetHashCode();
		}
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (EndDescStrKey.Length != 0)
		{
			num ^= EndDescStrKey.GetHashCode();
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
		if (EndType != CelebrifyStoryEndType.CelebrifyStoryEndType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EndType);
		}
		if (EndLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EndLevel);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Rarity);
		}
		if (EndName.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(EndName);
		}
		if (PicId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PicId);
		}
		if (SortId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SortId);
		}
		if (EndDescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(EndDescStrKey);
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
		if (EndType != CelebrifyStoryEndType.CelebrifyStoryEndType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EndType);
		}
		if (EndLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndLevel);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (EndName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndName);
		}
		if (PicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PicId);
		}
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (EndDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryEndInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EndType != CelebrifyStoryEndType.CelebrifyStoryEndType_Unknow)
			{
				EndType = _1.EndType;
			}
			if (_1.EndLevel != 0)
			{
				EndLevel = _1.EndLevel;
			}
			if (_1.Rarity != Rarity.Rarity_None)
			{
				Rarity = _1.Rarity;
			}
			if (_1.EndName.Length != 0)
			{
				EndName = _1.EndName;
			}
			if (_1.PicId != 0)
			{
				PicId = _1.PicId;
			}
			if (_1.SortId != 0)
			{
				SortId = _1.SortId;
			}
			if (_1.EndDescStrKey.Length != 0)
			{
				EndDescStrKey = _1.EndDescStrKey;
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
				EndType_ = (CelebrifyStoryEndType)_1.ReadEnum();
				break;
			case 32u:
				EndLevel = _1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 50u:
				EndName = string.Intern(_1.ReadString());
				break;
			case 56u:
				PicId = _1.ReadInt32();
				break;
			case 64u:
				SortId = _1.ReadInt32();
				break;
			case 74u:
				EndDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
