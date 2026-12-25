using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonMaterialInfo : IMessage<ConfigDataRefineDemonMaterialInfo>, IMessage, IEquatable<ConfigDataRefineDemonMaterialInfo>, IDeepCloneable<ConfigDataRefineDemonMaterialInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonMaterialInfo> _parser = new MessageParser<ConfigDataRefineDemonMaterialInfo>(() => new ConfigDataRefineDemonMaterialInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private RefineDemonMaterialType Type_;

	public const int UnlockEventFieldNumber = 4;

	private int UnlockEvent_;

	public const int HeadImageFieldNumber = 5;

	private string HeadImage_ = "";

	public const int HeadImage2FieldNumber = 6;

	private string HeadImage2_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonMaterialInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonMaterialInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RefineDemonMaterialType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockEvent
	{
		get
		{
			return UnlockEvent_;
		}
		set
		{
			UnlockEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage
	{
		get
		{
			return HeadImage_;
		}
		set
		{
			HeadImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage2
	{
		get
		{
			return HeadImage2_;
		}
		set
		{
			HeadImage2_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataRefineDemonMaterialInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonMaterialInfo(ConfigDataRefineDemonMaterialInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		UnlockEvent_ = p1.UnlockEvent_;
		HeadImage_ = p1.HeadImage_;
		HeadImage2_ = p1.HeadImage2_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonMaterialInfo Clone()
	{
		return new ConfigDataRefineDemonMaterialInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRefineDemonMaterialInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonMaterialInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (UnlockEvent != p1.UnlockEvent)
		{
			return false;
		}
		if (HeadImage != p1.HeadImage)
		{
			return false;
		}
		if (HeadImage2 != p1.HeadImage2)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (Type != RefineDemonMaterialType.RefineDemonMaterialType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (UnlockEvent != 0)
		{
			num ^= UnlockEvent.GetHashCode();
		}
		if (HeadImage.Length != 0)
		{
			num ^= HeadImage.GetHashCode();
		}
		if (HeadImage2.Length != 0)
		{
			num ^= HeadImage2.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Type != RefineDemonMaterialType.RefineDemonMaterialType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (UnlockEvent != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockEvent);
		}
		if (HeadImage.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(HeadImage);
		}
		if (HeadImage2.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(HeadImage2);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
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
		if (Type != RefineDemonMaterialType.RefineDemonMaterialType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (UnlockEvent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockEvent);
		}
		if (HeadImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage);
		}
		if (HeadImage2.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage2);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonMaterialInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != RefineDemonMaterialType.RefineDemonMaterialType_Unknow)
			{
				Type = p1.Type;
			}
			if (p1.UnlockEvent != 0)
			{
				UnlockEvent = p1.UnlockEvent;
			}
			if (p1.HeadImage.Length != 0)
			{
				HeadImage = p1.HeadImage;
			}
			if (p1.HeadImage2.Length != 0)
			{
				HeadImage2 = p1.HeadImage2;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				Type_ = (RefineDemonMaterialType)p1.ReadEnum();
				break;
			case 32u:
				UnlockEvent = p1.ReadInt32();
				break;
			case 42u:
				HeadImage = string.Intern(p1.ReadString());
				break;
			case 50u:
				HeadImage2 = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
