using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaAnniversaryNewsInfo : IMessage<ConfigDataUnrealSeaAnniversaryNewsInfo>, IMessage, IEquatable<ConfigDataUnrealSeaAnniversaryNewsInfo>, IDeepCloneable<ConfigDataUnrealSeaAnniversaryNewsInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaAnniversaryNewsInfo> _parser = new MessageParser<ConfigDataUnrealSeaAnniversaryNewsInfo>(() => new ConfigDataUnrealSeaAnniversaryNewsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockLevelIdFieldNumber = 3;

	private int UnlockLevelId_;

	public const int DropIdFieldNumber = 4;

	private int DropId_;

	public const int DialogIdFieldNumber = 5;

	private int DialogId_;

	public const int ICONFieldNumber = 6;

	private string ICON_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 8;

	private string DescriptionStrKey_ = "";

	public ConfigDataUnrealSeaAnniversaryExtInfo Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaAnniversaryNewsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaAnniversaryNewsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockLevelId
	{
		get
		{
			return UnlockLevelId_;
		}
		set
		{
			UnlockLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ICON
	{
		get
		{
			return ICON_;
		}
		set
		{
			ICON_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Descprition => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryNewsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryNewsInfo(ConfigDataUnrealSeaAnniversaryNewsInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockLevelId_ = p1.UnlockLevelId_;
		DropId_ = p1.DropId_;
		DialogId_ = p1.DialogId_;
		ICON_ = p1.ICON_;
		NameStrKey_ = p1.NameStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryNewsInfo Clone()
	{
		return new ConfigDataUnrealSeaAnniversaryNewsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaAnniversaryNewsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaAnniversaryNewsInfo p1)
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
		if (UnlockLevelId != p1.UnlockLevelId)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (DialogId != p1.DialogId)
		{
			return false;
		}
		if (ICON != p1.ICON)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (UnlockLevelId != 0)
		{
			num ^= UnlockLevelId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
		}
		if (ICON.Length != 0)
		{
			num ^= ICON.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (UnlockLevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockLevelId);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DropId);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DialogId);
		}
		if (ICON.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ICON);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescriptionStrKey);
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
		if (UnlockLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockLevelId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
		}
		if (ICON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ICON);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaAnniversaryNewsInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UnlockLevelId != 0)
			{
				UnlockLevelId = p1.UnlockLevelId;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.DialogId != 0)
			{
				DialogId = p1.DialogId;
			}
			if (p1.ICON.Length != 0)
			{
				ICON = p1.ICON;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = p1.DescriptionStrKey;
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
				UnlockLevelId = p1.ReadInt32();
				break;
			case 32u:
				DropId = p1.ReadInt32();
				break;
			case 40u:
				DialogId = p1.ReadInt32();
				break;
			case 50u:
				ICON = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
