using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDistrictInfo : IMessage<ConfigDataDistrictInfo>, IMessage, IEquatable<ConfigDataDistrictInfo>, IDeepCloneable<ConfigDataDistrictInfo>
{
	private static readonly MessageParser<ConfigDataDistrictInfo> _parser = new MessageParser<ConfigDataDistrictInfo>(() => new ConfigDataDistrictInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChasmIdFieldNumber = 3;

	private int ChasmId_;

	public const int DistrictSortIdFieldNumber = 4;

	private int DistrictSortId_;

	public const int IconPathFieldNumber = 5;

	private string IconPath_ = "";

	public const int NamePathFieldNumber = 6;

	private string NamePath_ = "";

	public const int OpenIDFieldNumber = 7;

	private int OpenID_;

	public const int BackgroundPathFieldNumber = 8;

	private string BackgroundPath_ = "";

	public const int HasPrestigeFieldNumber = 9;

	private bool HasPrestige_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDistrictInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDistrictInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DistrictSortId
	{
		get
		{
			return DistrictSortId_;
		}
		set
		{
			DistrictSortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IconPath
	{
		get
		{
			return IconPath_;
		}
		set
		{
			IconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NamePath
	{
		get
		{
			return NamePath_;
		}
		set
		{
			NamePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OpenID
	{
		get
		{
			return OpenID_;
		}
		set
		{
			OpenID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BackgroundPath
	{
		get
		{
			return BackgroundPath_;
		}
		set
		{
			BackgroundPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HasPrestige
	{
		get
		{
			return HasPrestige_;
		}
		set
		{
			HasPrestige_ = value;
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDistrictInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDistrictInfo(ConfigDataDistrictInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChasmId_ = p1.ChasmId_;
		DistrictSortId_ = p1.DistrictSortId_;
		IconPath_ = p1.IconPath_;
		NamePath_ = p1.NamePath_;
		OpenID_ = p1.OpenID_;
		BackgroundPath_ = p1.BackgroundPath_;
		HasPrestige_ = p1.HasPrestige_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDistrictInfo Clone()
	{
		return new ConfigDataDistrictInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDistrictInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDistrictInfo p1)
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
		if (ChasmId != p1.ChasmId)
		{
			return false;
		}
		if (DistrictSortId != p1.DistrictSortId)
		{
			return false;
		}
		if (IconPath != p1.IconPath)
		{
			return false;
		}
		if (NamePath != p1.NamePath)
		{
			return false;
		}
		if (OpenID != p1.OpenID)
		{
			return false;
		}
		if (BackgroundPath != p1.BackgroundPath)
		{
			return false;
		}
		if (HasPrestige != p1.HasPrestige)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
		}
		if (DistrictSortId != 0)
		{
			num ^= DistrictSortId.GetHashCode();
		}
		if (IconPath.Length != 0)
		{
			num ^= IconPath.GetHashCode();
		}
		if (NamePath.Length != 0)
		{
			num ^= NamePath.GetHashCode();
		}
		if (OpenID != 0)
		{
			num ^= OpenID.GetHashCode();
		}
		if (BackgroundPath.Length != 0)
		{
			num ^= BackgroundPath.GetHashCode();
		}
		if (HasPrestige)
		{
			num ^= HasPrestige.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (ChasmId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChasmId);
		}
		if (DistrictSortId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DistrictSortId);
		}
		if (IconPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(IconPath);
		}
		if (NamePath.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NamePath);
		}
		if (OpenID != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(OpenID);
		}
		if (BackgroundPath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(BackgroundPath);
		}
		if (HasPrestige)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(HasPrestige);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescStrKey);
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
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
		}
		if (DistrictSortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DistrictSortId);
		}
		if (IconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconPath);
		}
		if (NamePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NamePath);
		}
		if (OpenID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenID);
		}
		if (BackgroundPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackgroundPath);
		}
		if (HasPrestige)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDistrictInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ChasmId != 0)
			{
				ChasmId = p1.ChasmId;
			}
			if (p1.DistrictSortId != 0)
			{
				DistrictSortId = p1.DistrictSortId;
			}
			if (p1.IconPath.Length != 0)
			{
				IconPath = p1.IconPath;
			}
			if (p1.NamePath.Length != 0)
			{
				NamePath = p1.NamePath;
			}
			if (p1.OpenID != 0)
			{
				OpenID = p1.OpenID;
			}
			if (p1.BackgroundPath.Length != 0)
			{
				BackgroundPath = p1.BackgroundPath;
			}
			if (p1.HasPrestige)
			{
				HasPrestige = p1.HasPrestige;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				ChasmId = p1.ReadInt32();
				break;
			case 32u:
				DistrictSortId = p1.ReadInt32();
				break;
			case 42u:
				IconPath = string.Intern(p1.ReadString());
				break;
			case 50u:
				NamePath = string.Intern(p1.ReadString());
				break;
			case 56u:
				OpenID = p1.ReadInt32();
				break;
			case 66u:
				BackgroundPath = string.Intern(p1.ReadString());
				break;
			case 72u:
				HasPrestige = p1.ReadBool();
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
