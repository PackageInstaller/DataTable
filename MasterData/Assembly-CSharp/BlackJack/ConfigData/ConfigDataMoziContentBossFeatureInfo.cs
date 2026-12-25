using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziContentBossFeatureInfo : IMessage<ConfigDataMoziContentBossFeatureInfo>, IMessage, IEquatable<ConfigDataMoziContentBossFeatureInfo>, IDeepCloneable<ConfigDataMoziContentBossFeatureInfo>
{
	private static readonly MessageParser<ConfigDataMoziContentBossFeatureInfo> _parser = new MessageParser<ConfigDataMoziContentBossFeatureInfo>(() => new ConfigDataMoziContentBossFeatureInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActorSignFieldNumber = 3;

	private ActorSign ActorSign_;

	public const int ContentIdFieldNumber = 4;

	private int ContentId_;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int DamageTypeStrKeyFieldNumber = 6;

	private string DamageTypeStrKey_ = "";

	public const int FeatureNameStrKeyFieldNumber = 7;

	private string FeatureNameStrKey_ = "";

	public const int FeatureDescStrKeyFieldNumber = 8;

	private string FeatureDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziContentBossFeatureInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziContentBossFeatureInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ContentId
	{
		get
		{
			return ContentId_;
		}
		set
		{
			ContentId_ = value;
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
	public string DamageTypeStrKey
	{
		get
		{
			return DamageTypeStrKey_;
		}
		set
		{
			DamageTypeStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DamageType => ConfigDataUtils._0024Shb(DamageTypeStrKey);

	[DebuggerNonUserCode]
	public string FeatureNameStrKey
	{
		get
		{
			return FeatureNameStrKey_;
		}
		set
		{
			FeatureNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FeatureName => ConfigDataUtils._0024Shb(FeatureNameStrKey);

	[DebuggerNonUserCode]
	public string FeatureDescStrKey
	{
		get
		{
			return FeatureDescStrKey_;
		}
		set
		{
			FeatureDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FeatureDesc => ConfigDataUtils._0024Shb(FeatureDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziContentBossFeatureInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContentBossFeatureInfo(ConfigDataMoziContentBossFeatureInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActorSign_ = p1.ActorSign_;
		ContentId_ = p1.ContentId_;
		NameStrKey_ = p1.NameStrKey_;
		DamageTypeStrKey_ = p1.DamageTypeStrKey_;
		FeatureNameStrKey_ = p1.FeatureNameStrKey_;
		FeatureDescStrKey_ = p1.FeatureDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContentBossFeatureInfo Clone()
	{
		return new ConfigDataMoziContentBossFeatureInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziContentBossFeatureInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziContentBossFeatureInfo p1)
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
		if (ActorSign != p1.ActorSign)
		{
			return false;
		}
		if (ContentId != p1.ContentId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DamageTypeStrKey != p1.DamageTypeStrKey)
		{
			return false;
		}
		if (FeatureNameStrKey != p1.FeatureNameStrKey)
		{
			return false;
		}
		if (FeatureDescStrKey != p1.FeatureDescStrKey)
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
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (ContentId != 0)
		{
			num ^= ContentId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DamageTypeStrKey.Length != 0)
		{
			num ^= DamageTypeStrKey.GetHashCode();
		}
		if (FeatureNameStrKey.Length != 0)
		{
			num ^= FeatureNameStrKey.GetHashCode();
		}
		if (FeatureDescStrKey.Length != 0)
		{
			num ^= FeatureDescStrKey.GetHashCode();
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
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActorSign);
		}
		if (ContentId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ContentId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
		}
		if (DamageTypeStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DamageTypeStrKey);
		}
		if (FeatureNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(FeatureNameStrKey);
		}
		if (FeatureDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(FeatureDescStrKey);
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
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		if (ContentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContentId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DamageTypeStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DamageTypeStrKey);
		}
		if (FeatureNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FeatureNameStrKey);
		}
		if (FeatureDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FeatureDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziContentBossFeatureInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ActorSign != ActorSign.ActorSign_Unknow)
			{
				ActorSign = p1.ActorSign;
			}
			if (p1.ContentId != 0)
			{
				ContentId = p1.ContentId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DamageTypeStrKey.Length != 0)
			{
				DamageTypeStrKey = p1.DamageTypeStrKey;
			}
			if (p1.FeatureNameStrKey.Length != 0)
			{
				FeatureNameStrKey = p1.FeatureNameStrKey;
			}
			if (p1.FeatureDescStrKey.Length != 0)
			{
				FeatureDescStrKey = p1.FeatureDescStrKey;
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
				ActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 32u:
				ContentId = p1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DamageTypeStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				FeatureNameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				FeatureDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
