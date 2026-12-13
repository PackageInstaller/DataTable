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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string DamageType => ConfigDataUtils._0024kGb(DamageTypeStrKey);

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

	public string FeatureName => ConfigDataUtils._0024kGb(FeatureNameStrKey);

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

	public string FeatureDesc => ConfigDataUtils._0024kGb(FeatureDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziContentBossFeatureInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContentBossFeatureInfo(ConfigDataMoziContentBossFeatureInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActorSign_ = _1.ActorSign_;
		ContentId_ = _1.ContentId_;
		NameStrKey_ = _1.NameStrKey_;
		DamageTypeStrKey_ = _1.DamageTypeStrKey_;
		FeatureNameStrKey_ = _1.FeatureNameStrKey_;
		FeatureDescStrKey_ = _1.FeatureDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContentBossFeatureInfo Clone()
	{
		return new ConfigDataMoziContentBossFeatureInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziContentBossFeatureInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziContentBossFeatureInfo _1)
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
		if (ActorSign != _1.ActorSign)
		{
			return false;
		}
		if (ContentId != _1.ContentId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DamageTypeStrKey != _1.DamageTypeStrKey)
		{
			return false;
		}
		if (FeatureNameStrKey != _1.FeatureNameStrKey)
		{
			return false;
		}
		if (FeatureDescStrKey != _1.FeatureDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActorSign);
		}
		if (ContentId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ContentId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
		}
		if (DamageTypeStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DamageTypeStrKey);
		}
		if (FeatureNameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(FeatureNameStrKey);
		}
		if (FeatureDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(FeatureDescStrKey);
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
	public void MergeFrom(ConfigDataMoziContentBossFeatureInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActorSign != ActorSign.ActorSign_Unknow)
			{
				ActorSign = _1.ActorSign;
			}
			if (_1.ContentId != 0)
			{
				ContentId = _1.ContentId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DamageTypeStrKey.Length != 0)
			{
				DamageTypeStrKey = _1.DamageTypeStrKey;
			}
			if (_1.FeatureNameStrKey.Length != 0)
			{
				FeatureNameStrKey = _1.FeatureNameStrKey;
			}
			if (_1.FeatureDescStrKey.Length != 0)
			{
				FeatureDescStrKey = _1.FeatureDescStrKey;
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
				ActorSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 32u:
				ContentId = _1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				DamageTypeStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				FeatureNameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				FeatureDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
