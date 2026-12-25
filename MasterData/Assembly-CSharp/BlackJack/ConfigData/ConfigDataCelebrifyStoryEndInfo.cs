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

	public string EndDesc => ConfigDataUtils._0024Shb(EndDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEndInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEndInfo(ConfigDataCelebrifyStoryEndInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EndType_ = p1.EndType_;
		EndLevel_ = p1.EndLevel_;
		Rarity_ = p1.Rarity_;
		EndName_ = p1.EndName_;
		PicId_ = p1.PicId_;
		SortId_ = p1.SortId_;
		EndDescStrKey_ = p1.EndDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryEndInfo Clone()
	{
		return new ConfigDataCelebrifyStoryEndInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCelebrifyStoryEndInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryEndInfo p1)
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
		if (EndType != p1.EndType)
		{
			return false;
		}
		if (EndLevel != p1.EndLevel)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (EndName != p1.EndName)
		{
			return false;
		}
		if (PicId != p1.PicId)
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (EndDescStrKey != p1.EndDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EndType != CelebrifyStoryEndType.CelebrifyStoryEndType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EndType);
		}
		if (EndLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EndLevel);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Rarity);
		}
		if (EndName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(EndName);
		}
		if (PicId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PicId);
		}
		if (SortId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SortId);
		}
		if (EndDescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(EndDescStrKey);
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
	public void MergeFrom(ConfigDataCelebrifyStoryEndInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EndType != CelebrifyStoryEndType.CelebrifyStoryEndType_Unknow)
			{
				EndType = p1.EndType;
			}
			if (p1.EndLevel != 0)
			{
				EndLevel = p1.EndLevel;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
			}
			if (p1.EndName.Length != 0)
			{
				EndName = p1.EndName;
			}
			if (p1.PicId != 0)
			{
				PicId = p1.PicId;
			}
			if (p1.SortId != 0)
			{
				SortId = p1.SortId;
			}
			if (p1.EndDescStrKey.Length != 0)
			{
				EndDescStrKey = p1.EndDescStrKey;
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
			case 24u:
				EndType_ = (CelebrifyStoryEndType)p1.ReadEnum();
				break;
			case 32u:
				EndLevel = p1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 50u:
				EndName = string.Intern(p1.ReadString());
				break;
			case 56u:
				PicId = p1.ReadInt32();
				break;
			case 64u:
				SortId = p1.ReadInt32();
				break;
			case 74u:
				EndDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
