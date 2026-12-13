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
	public ConfigDataAudioBundleMapInfo(ConfigDataAudioBundleMapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SheetName_ = _1.SheetName_;
		BundleName_ = _1.BundleName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAudioBundleMapInfo Clone()
	{
		return new ConfigDataAudioBundleMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAudioBundleMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAudioBundleMapInfo _1)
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
		if (SheetName != _1.SheetName)
		{
			return false;
		}
		if (BundleName != _1.BundleName)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SheetName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SheetName);
		}
		if (BundleName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(BundleName);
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
	public void MergeFrom(ConfigDataAudioBundleMapInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SheetName.Length != 0)
			{
				SheetName = _1.SheetName;
			}
			if (_1.BundleName.Length != 0)
			{
				BundleName = _1.BundleName;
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
			case 26u:
				SheetName = string.Intern(_1.ReadString());
				break;
			case 34u:
				BundleName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
