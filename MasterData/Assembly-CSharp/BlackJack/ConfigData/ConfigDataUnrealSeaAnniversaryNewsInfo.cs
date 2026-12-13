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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Descprition => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryNewsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryNewsInfo(ConfigDataUnrealSeaAnniversaryNewsInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockLevelId_ = _1.UnlockLevelId_;
		DropId_ = _1.DropId_;
		DialogId_ = _1.DialogId_;
		ICON_ = _1.ICON_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryNewsInfo Clone()
	{
		return new ConfigDataUnrealSeaAnniversaryNewsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaAnniversaryNewsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaAnniversaryNewsInfo _1)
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
		if (UnlockLevelId != _1.UnlockLevelId)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (DialogId != _1.DialogId)
		{
			return false;
		}
		if (ICON != _1.ICON)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnlockLevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockLevelId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DropId);
		}
		if (DialogId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DialogId);
		}
		if (ICON.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ICON);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaAnniversaryNewsInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnlockLevelId != 0)
			{
				UnlockLevelId = _1.UnlockLevelId;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
			}
			if (_1.DialogId != 0)
			{
				DialogId = _1.DialogId;
			}
			if (_1.ICON.Length != 0)
			{
				ICON = _1.ICON;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = _1.DescriptionStrKey;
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
				UnlockLevelId = _1.ReadInt32();
				break;
			case 32u:
				DropId = _1.ReadInt32();
				break;
			case 40u:
				DialogId = _1.ReadInt32();
				break;
			case 50u:
				ICON = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
