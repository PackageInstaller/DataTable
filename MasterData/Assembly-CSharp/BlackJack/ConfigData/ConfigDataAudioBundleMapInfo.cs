using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAudioBundleMapInfo : IMessage<ConfigDataAudioBundleMapInfo>, IMessage, IEquatable<ConfigDataAudioBundleMapInfo>, IDeepCloneable<ConfigDataAudioBundleMapInfo>
{
	private static readonly MessageParser<ConfigDataAudioBundleMapInfo> _parser = new MessageParser<ConfigDataAudioBundleMapInfo>(() => new ConfigDataAudioBundleMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SheetNameFieldNumber = 3;

	private string SheetName_ = "";

	public const int BundleNameFieldNumber = 4;

	private string BundleName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAudioBundleMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAudioBundleMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SheetName
	{
		get
		{
			return SheetName_;
		}
		set
		{
			SheetName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BundleName
	{
		get
		{
			return BundleName_;
		}
		set
		{
			BundleName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAudioBundleMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAudioBundleMapInfo(ConfigDataAudioBundleMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SheetName_ = p1.SheetName_;
		BundleName_ = p1.BundleName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAudioBundleMapInfo Clone()
	{
		return new ConfigDataAudioBundleMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAudioBundleMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAudioBundleMapInfo p1)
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
		if (SheetName != p1.SheetName)
		{
			return false;
		}
		if (BundleName != p1.BundleName)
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
		if (SheetName.Length != 0)
		{
			num ^= SheetName.GetHashCode();
		}
		if (BundleName.Length != 0)
		{
			num ^= BundleName.GetHashCode();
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
		if (SheetName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SheetName);
		}
		if (BundleName.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(BundleName);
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
		if (SheetName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SheetName);
		}
		if (BundleName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BundleName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAudioBundleMapInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SheetName.Length != 0)
			{
				SheetName = p1.SheetName;
			}
			if (p1.BundleName.Length != 0)
			{
				BundleName = p1.BundleName;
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
			case 26u:
				SheetName = string.Intern(p1.ReadString());
				break;
			case 34u:
				BundleName = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
