using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectPlaqueStyleInfo : IMessage<ConfigDataSelfBuildSectPlaqueStyleInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectPlaqueStyleInfo>, IDeepCloneable<ConfigDataSelfBuildSectPlaqueStyleInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectPlaqueStyleInfo> _parser = new MessageParser<ConfigDataSelfBuildSectPlaqueStyleInfo>(() => new ConfigDataSelfBuildSectPlaqueStyleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LockedFieldNumber = 3;

	private int Locked_;

	public const int PlaquePathFieldNumber = 4;

	private string PlaquePath_ = "";

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 6;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectPlaqueStyleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectPlaqueStyleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Locked
	{
		get
		{
			return Locked_;
		}
		set
		{
			Locked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PlaquePath
	{
		get
		{
			return PlaquePath_;
		}
		set
		{
			PlaquePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024kGb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectPlaqueStyleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectPlaqueStyleInfo(ConfigDataSelfBuildSectPlaqueStyleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Locked_ = _1.Locked_;
		PlaquePath_ = _1.PlaquePath_;
		DescStrKey_ = _1.DescStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectPlaqueStyleInfo Clone()
	{
		return new ConfigDataSelfBuildSectPlaqueStyleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectPlaqueStyleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectPlaqueStyleInfo _1)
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
		if (Locked != _1.Locked)
		{
			return false;
		}
		if (PlaquePath != _1.PlaquePath)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
		if (Locked != 0)
		{
			num ^= Locked.GetHashCode();
		}
		if (PlaquePath.Length != 0)
		{
			num ^= PlaquePath.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (Locked != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Locked);
		}
		if (PlaquePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(PlaquePath);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(UnlockDescStrKey);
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
		if (Locked != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Locked);
		}
		if (PlaquePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlaquePath);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectPlaqueStyleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Locked != 0)
			{
				Locked = _1.Locked;
			}
			if (_1.PlaquePath.Length != 0)
			{
				PlaquePath = _1.PlaquePath;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = _1.UnlockDescStrKey;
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
				Locked = _1.ReadInt32();
				break;
			case 34u:
				PlaquePath = string.Intern(_1.ReadString());
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
